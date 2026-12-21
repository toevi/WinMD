using Microsoft.UI.Xaml;

namespace WinMD;

public partial class App : Application
{
    public static Window? MainWindow { get; private set; }

    /// <summary>Współdzielony ViewModel (singleton) — źródło stanu edytora dla całej aplikacji.</summary>
    public static WinMD.ViewModels.EditorViewModel? ViewModel { get; private set; }

    /// <summary>Serwis Markdown — używany także przez okno Pomocy.</summary>
    public static WinMD.Services.IMarkdownService? Markdown { get; private set; }

    // Crash reports newer than this were not shown to the user yet.
    private static DateTime _crashReportsSince;

    public App()
    {
        // Before anything else, so a crash during startup is still recorded.
        _crashReportsSince = LastCrashNoticeTime();
        WinMD.Services.CrashLog.BeginSession();
        UnhandledException += (_, e) =>
            WinMD.Services.CrashLog.Write("Application.UnhandledException", e.Exception);
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        WinMD.Services.CrashLog.Stage("OnLaunched: creating services");
        // Composition root (prosty, ręczny — bez kontenera DI).
        var settings = new WinMD.Services.JsonSettings();
        var markdown = new WinMD.Services.MarkdownService();
        Markdown = markdown;
        var files = new WinMD.Platforms.Windows.WindowsFileService();
        var pdf = new WinMD.Platforms.Windows.WindowsPdfExporter();

        WinMD.Services.CrashLog.Stage("OnLaunched: creating the main window");
        var window = new MainWindow();           // MainWindow implementuje IUiService
        ViewModel = new WinMD.ViewModels.EditorViewModel(files, markdown, pdf, window, settings);
        window.Initialize(ViewModel);            // DataContext + podpięcie zdarzeń + motyw
        MainWindow = window;

        // Skojarzenie plików .md + ewentualne otwarcie pliku z argumentu wiersza poleceń.
        // The Store (MSIX) build declares the association in Package.appxmanifest; registry writes
        // from a package would be virtualized anyway.
        if (!IsPackaged)
            WinMD.Platforms.Windows.FileAssociation.EnsureRegistered();
        WinMD.Platforms.Windows.UnsavedChangesGuard.Attach(window);

        WinMD.Services.CrashLog.Stage("OnLaunched: activating the window");
        window.Activate();
        window.Closed += (_, _) => WinMD.Services.CrashLog.EndSession();
        WinMD.Services.CrashLog.Stage("running");

        _ = TryOpenFromCommandLineAsync();
        _ = ShowCrashNoticeAsync(window);
        TestCrashIfRequested(window);
    }

    private static async System.Threading.Tasks.Task ShowCrashNoticeAsync(MainWindow window)
    {
        if (WinMD.Services.CrashLog.ReportsSince(_crashReportsSince).Count == 0)
        {
            // No crash to report: this start may ask for a Store rating instead (never both at once).
            // WINMD_TEST_RATE=1 shows it at once in any build (developer test; nothing is counted).
            if (Environment.GetEnvironmentVariable("WINMD_TEST_RATE") == "1"
                || (IsPackaged && WinMD.Services.RatePrompt.CountLaunchAndShouldAsk()))
                await window.AskForRatingAsync();
            return;
        }
        SaveCrashNoticeTime();
        await window.OfferCrashReportAsync(_crashReportsSince);
    }

    private static string NoticeFile => System.IO.Path.Combine(WinMD.Services.CrashLog.Folder, "notified.dat");

    private static DateTime LastCrashNoticeTime()
    {
        try
        {
            if (System.IO.File.Exists(NoticeFile))
                return System.IO.File.GetLastWriteTime(NoticeFile);
        }
        catch { }
        return DateTime.MinValue;
    }

    private static void SaveCrashNoticeTime()
    {
        try { System.IO.File.WriteAllText(NoticeFile, DateTime.Now.ToString("O")); } catch { }
    }

    /// <summary>
    /// Developer test of the crash report, two seconds after start. Environment variable WINMD_TEST_CRASH:
    /// <c>async</c> throws in an async void method (the usual path of a UI-thread exception), <c>timer</c> throws in
    /// a timer tick, <c>native</c> ends the process without any .NET handler (like a native crash).
    /// </summary>
    private static void TestCrashIfRequested(MainWindow window)
    {
        var mode = Environment.GetEnvironmentVariable("WINMD_TEST_CRASH");
        if (string.IsNullOrEmpty(mode))
            return;
        var timer = window.CreateTimer(TimeSpan.FromSeconds(2), () =>
        {
            switch (mode)
            {
                case "native":
                    Environment.FailFast("WINMD_TEST_CRASH=native");
                    break;
                case "async":
                    ThrowLaterAsync();
                    break;
                default:
                    throw new InvalidOperationException(@"WINMD_TEST_CRASH=timer, test path C:\Users\someone\secret.md");
            }
        });
        timer.Start();
    }

    private static async void ThrowLaterAsync()
    {
        await System.Threading.Tasks.Task.Delay(100);
        throw new InvalidOperationException(@"WINMD_TEST_CRASH=async, test path C:\Users\someone\secret.md");
    }

    /// <summary>True when running from an MSIX package (Microsoft Store build).</summary>
    public static bool IsPackaged
    {
        get { int n = 0; return GetCurrentPackageFullName(ref n, IntPtr.Zero) != 15700; } // APPMODEL_ERROR_NO_PACKAGE
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll")]
    private static extern int GetCurrentPackageFullName(ref int length, IntPtr name);

    /// <summary>Otwiera plik .md przekazany jako argument (dwuklik / „Otwórz za pomocą").</summary>
    private static async System.Threading.Tasks.Task TryOpenFromCommandLineAsync()
    {
        // Packaged apps opened from Explorer get a file activation, not a command-line argument.
        var activation = Microsoft.Windows.AppLifecycle.AppInstance.GetCurrent().GetActivatedEventArgs();
        if (activation.Data is global::Windows.ApplicationModel.Activation.IFileActivatedEventArgs fileArgs)
        {
            var file = fileArgs.Files.Select(f => f.Path).FirstOrDefault(p => !string.IsNullOrEmpty(p));
            if (file is not null && ViewModel is not null)
                await ViewModel.OpenFromExternalAsync(file);
            return;
        }

        var args = Environment.GetCommandLineArgs();
        var path = args.Skip(1).FirstOrDefault(a =>
            a.EndsWith(".md", StringComparison.OrdinalIgnoreCase) ||
            a.EndsWith(".markdown", StringComparison.OrdinalIgnoreCase));
        if (path is not null && ViewModel is not null)
            await ViewModel.OpenFromExternalAsync(path);
    }
}
