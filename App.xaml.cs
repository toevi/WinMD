using Microsoft.UI.Xaml;

namespace WinMD;

public partial class App : Application
{
    public static Window? MainWindow { get; private set; }

    /// <summary>Współdzielony ViewModel (singleton) — źródło stanu edytora dla całej aplikacji.</summary>
    public static WinMD.ViewModels.EditorViewModel? ViewModel { get; private set; }

    /// <summary>Serwis Markdown — używany także przez okno Pomocy.</summary>
    public static WinMD.Services.IMarkdownService? Markdown { get; private set; }

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        // Composition root (prosty, ręczny — bez kontenera DI).
        var settings = new WinMD.Services.JsonSettings();
        var markdown = new WinMD.Services.MarkdownService();
        Markdown = markdown;
        var files = new WinMD.Platforms.Windows.WindowsFileService();
        var pdf = new WinMD.Platforms.Windows.WindowsPdfExporter();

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

        window.Activate();

        _ = TryOpenFromCommandLineAsync();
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
