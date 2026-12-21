using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace WinMD.Services;

/// <summary>
/// Local crash diagnostics. Partner Center reports WinMD crashes as "Uncategorized" with no stack, so the app
/// writes its own report to <c>%LOCALAPPDATA%\WinMD\logs</c> (Store build: the package's LocalFolder\logs).
/// Nothing is ever sent: the user is told on the next start and decides whether to attach the file to a
/// GitHub issue.
/// <para>
/// Two mechanisms:
/// <list type="bullet">
/// <item>Managed exceptions that would end the app (AppDomain, XAML, unobserved tasks) are written with their
/// stack, the app version and the Windows build.</item>
/// <item>A session marker records the startup stage. Native crashes and hangs never reach a .NET handler; if the
/// marker is still there on the next start, the previous run ended abnormally and the last stage tells how far
/// it got (for example "before the preview initialised").</item>
/// </list>
/// Exception messages can contain file paths (FileNotFoundException and similar), so every path in a message is
/// replaced with <c>&lt;path&gt;</c>; document text is never written.
/// </para>
/// </summary>
public static class CrashLog
{
    private const int MaxReports = 10;

    // Store build: the package's own LocalFolder, a real path that File Explorer can open. A packaged app's
    // writes to %LOCALAPPDATA% are redirected into the package, so that path would not exist for Explorer.
    private static readonly string Dir = ResolveDir();

    private static readonly string MarkerPath = Path.Combine(Dir, "session.txt");
    private static readonly object Gate = new();
    private static string? _webView2;
    private static DateTime _sessionStart;
    private static Exception? _lastReported;
    private static int _reportsThisRun;
    private const int MaxReportsPerRun = 3;

    public static string Folder => Dir;

    /// <summary>App version from &lt;Version&gt; in WinMD.csproj (same source as the About box).</summary>
    public static string AppVersion => typeof(CrashLog).Assembly.GetName().Version?.ToString(3) ?? "?";

    /// <summary>
    /// Call first thing at startup. Returns a note about the previous run if it ended abnormally
    /// (marker left behind), then starts a new marker for this run.
    /// </summary>
    public static string? BeginSession()
    {
        string? previous = null;
        try
        {
            Directory.CreateDirectory(Dir);
            if (File.Exists(MarkerPath))
            {
                previous = File.ReadAllText(MarkerPath);
                // An exit while the app was fully running may be a Windows shutdown with WinMD open, so it is
                // logged but not announced; an exit during startup is a real failure to start.
                var kind = previous.StartsWith("stage: running", StringComparison.Ordinal)
                    ? "unexpected-exit-running" : "unexpected-exit-startup";
                WriteReport(kind, "The previous run ended without closing normally "
                    + "(native crash, hang, forced close or power loss). Last recorded state:"
                    + Environment.NewLine + previous);
            }
            _sessionStart = DateTime.Now;
            Stage("starting");
        }
        catch { /* diagnostics must never stop the app */ }

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Write("AppDomain.UnhandledException", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) =>
            Write("TaskScheduler.UnobservedTaskException", e.Exception);

        return previous;
    }

    /// <summary>Records how far startup got; the last value survives a native crash.</summary>
    public static void Stage(string stage)
    {
        try
        {
            File.WriteAllText(MarkerPath,
                $"stage: {stage}{Environment.NewLine}"
                + $"session started: {_sessionStart:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}"
                + $"stage time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}"
                + Environment_());
        }
        catch { }
    }

    /// <summary>Normal exit: no marker means the next start finds nothing to report.</summary>
    public static void EndSession()
    {
        try { File.Delete(MarkerPath); } catch { }
    }

    /// <summary>
    /// Writes an exception report. Safe to call from any thread, never throws.
    /// <para>
    /// Whether the process then ends is not known here: an exception rethrown from a timer tick fails fast, but
    /// one from an async void continuation was seen (2026-12-14) to leave WinUI running. So the session marker is
    /// kept; if the process does end, the next start also finds the marker.
    /// </para>
    /// </summary>
    public static void Write(string source, Exception? ex)
    {
        lock (Gate)
        {
            // The same exception often reaches more than one handler; a loop of errors must not fill the disk.
            if (ex is not null && ReferenceEquals(ex, _lastReported))
                return;
            if (_reportsThisRun >= MaxReportsPerRun)
                return;
            _lastReported = ex;
            _reportsThisRun++;
        }
        var sb = new StringBuilder();
        sb.Append("source: ").AppendLine(source);
        AppendException(sb, ex, 0);
        WriteReport("crash", sb.ToString());
    }

    /// <summary>
    /// Reports worth telling the user about, newer than <paramref name="since"/>, newest first: exception reports
    /// and failed starts. Unexpected exits while running stay in the folder only.
    /// </summary>
    public static IReadOnlyList<string> ReportsSince(DateTime since)
    {
        try
        {
            if (!Directory.Exists(Dir))
                return Array.Empty<string>();
            return new DirectoryInfo(Dir).GetFiles("*.txt")
                .Where(f => (f.Name.StartsWith("crash-", StringComparison.Ordinal)
                             || f.Name.StartsWith("unexpected-exit-startup-", StringComparison.Ordinal))
                            && f.LastWriteTime > since)
                .OrderByDescending(f => f.LastWriteTime)
                .Select(f => f.FullName)
                .ToList();
        }
        catch { return Array.Empty<string>(); }
    }

    private static void WriteReport(string kind, string body)
    {
        lock (Gate)
        {
            try
            {
                Directory.CreateDirectory(Dir);
                var name = $"{kind}-{DateTime.Now:yyyyMMdd-HHmmss}.txt";
                var text = new StringBuilder()
                    .AppendLine("WinMD crash report (saved on this computer; sent only if you choose to)")
                    .Append("time: ").AppendLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"))
                    .Append(Environment_())
                    .AppendLine()
                    .Append(body)
                    .ToString();
                File.WriteAllText(Path.Combine(Dir, name), text);
                Prune();
            }
            catch { }
        }
    }

    private static string Environment_()
    {
        var sb = new StringBuilder();
        sb.Append("app version: ").AppendLine(AppVersion);
        sb.Append("store package: ").AppendLine(IsPackaged() ? "yes" : "no");
        sb.Append("windows: ").Append(Environment.OSVersion.Version).Append(' ')
          .AppendLine(RuntimeInformation.OSArchitecture.ToString());
        sb.Append("process: ").AppendLine(RuntimeInformation.ProcessArchitecture.ToString());
        sb.Append(".net: ").AppendLine(RuntimeInformation.FrameworkDescription);
        sb.Append("webview2: ").AppendLine(_webView2 ??= WebView2Version());
        return sb.ToString();
    }

    private static string WebView2Version()
    {
        try { return Microsoft.Web.WebView2.Core.CoreWebView2Environment.GetAvailableBrowserVersionString() ?? "none"; }
        catch (Exception ex) { return "not available (" + ex.GetType().Name + ")"; }
    }

    private static void AppendException(StringBuilder sb, Exception? ex, int depth)
    {
        if (ex is null)
        {
            sb.AppendLine("exception: (none)");
            return;
        }
        var indent = new string(' ', depth * 2);
        sb.Append(indent).Append("exception: ").AppendLine(ex.GetType().FullName);
        sb.Append(indent).Append("hresult: 0x").AppendLine(ex.HResult.ToString("X8"));
        sb.Append(indent).Append("message: ").AppendLine(Redact(ex.Message));
        sb.Append(indent).AppendLine("stack:");
        sb.AppendLine(ex.StackTrace ?? "(none)");

        if (depth >= 5)
            return;
        if (ex is AggregateException agg)
            foreach (var inner in agg.InnerExceptions)
                AppendException(sb, inner, depth + 1);
        else if (ex.InnerException is not null)
            AppendException(sb, ex.InnerException, depth + 1);
    }

    // Drive paths, UNC paths and file: URIs; covers the user's document and folder names.
    private static readonly Regex PathPattern = new(
        @"(?i)(file:/+[^\s""']+|[a-z]:\\[^""'<>|\r\n]*|\\\\[^""'<>|\r\n]+)", RegexOptions.Compiled);

    internal static string Redact(string? message)
        => string.IsNullOrEmpty(message) ? "(empty)" : PathPattern.Replace(message, "<path>");

    private static void Prune()
    {
        try
        {
            foreach (var old in new DirectoryInfo(Dir).GetFiles("*.txt")
                         .Where(f => f.Name != "session.txt")
                         .OrderByDescending(f => f.LastWriteTime)
                         .Skip(MaxReports))
                old.Delete();
        }
        catch { }
    }

    private static string ResolveDir()
    {
        try
        {
            if (IsPackaged())
                return Path.Combine(global::Windows.Storage.ApplicationData.Current.LocalFolder.Path, "logs");
        }
        catch { }
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WinMD", "logs");
    }

    private static bool IsPackaged()
    {
        int n = 0;
        return GetCurrentPackageFullName(ref n, IntPtr.Zero) != 15700; // APPMODEL_ERROR_NO_PACKAGE
    }

    [DllImport("kernel32.dll")]
    private static extern int GetCurrentPackageFullName(ref int length, IntPtr name);
}
