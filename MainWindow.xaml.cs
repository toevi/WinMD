using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.Web.WebView2.Core;
using WinMD.Platforms.Windows;
using WinMD.Services;
using WinMD.ViewModels;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.System;

namespace WinMD;

public sealed partial class MainWindow : Window, IUiService
{
    private EditorViewModel _vm = null!;
    private bool _suppressSelectionSync;

    public MainWindow()
    {
        InitializeComponent();

        // Ikona w belce okna (i na pasku zadań).
        AppWindow.SetIcon(System.IO.Path.Combine(
            System.AppContext.BaseDirectory, "icon.ico"));

        // Start zmaksymalizowany — naturalny tryb edytora na desktopie.
        if (AppWindow.Presenter is OverlappedPresenter presenter)
            presenter.Maximize();
    }

    /// <summary>Podpina ViewModel (DataContext), zdarzenia, motyw, skróty i pierwszy render podglądu.</summary>
    public void Initialize(EditorViewModel vm)
    {
        _vm = vm;
        Root.DataContext = vm;

        vm.SelectionRequested += OnSelectionRequested;
        vm.FocusFindRequested += OnFocusFindRequested;
        vm.PreviewHtmlChanged += OnPreviewHtmlChanged;
        vm.PropertyChanged += OnVmPropertyChanged;

        MarkdownEditor.SelectionChanged += OnEditorSelectionChanged;

        // Domyślnie WinUI maluje zaznaczenie prawie niewidocznym kolorem, gdy TextBox nie ma
        // fokusu — przez to trafienie wyszukiwania jest niewidoczne podczas pisania w polu
        // szukania. Ustawiamy wyraźny bursztyn (jak <mark> w podglądzie).
        var matchHighlight = new Microsoft.UI.Xaml.Media.SolidColorBrush(
            Windows.UI.Color.FromArgb(0xFF, 0xFF, 0xD5, 0x4F));
        MarkdownEditor.SelectionHighlightColorWhenNotFocused = matchHighlight;

        ApplyTheme(vm.IsDarkTheme);
        Title = "WinMD";
        SetupKeyboardShortcuts();
        SetupFileDrop();
    }

    // ───────────────────────── Drag & drop of files onto the window ─────────────────────────

    private static readonly string[] DroppableExtensions = { ".md", ".markdown", ".txt" };

    private static bool IsDroppable(string path) =>
        DroppableExtensions.Contains(System.IO.Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// A file dropped anywhere on the window opens like File > Open. handledEventsToo: the editor
    /// TextBox marks drag events handled itself (it only takes text), so it would swallow files.
    /// The preview (WebView2) never raises XAML drag events - it reports drops through the page script.
    /// </summary>
    private void SetupFileDrop()
    {
        Root.AllowDrop = true;
        MarkdownEditor.AllowDrop = true;
        Root.AddHandler(UIElement.DragOverEvent, new DragEventHandler(OnFileDragOver), true);
        Root.AddHandler(UIElement.DropEvent, new DragEventHandler(OnFileDrop), true);
    }

    private void OnFileDragOver(object sender, DragEventArgs e)
    {
        if (!e.DataView.Contains(StandardDataFormats.StorageItems))
            return;
        e.AcceptedOperation = DataPackageOperation.Copy;
        e.DragUIOverride.Caption = "Open";
        e.Handled = true;
    }

    private async void OnFileDrop(object sender, DragEventArgs e)
    {
        if (!e.DataView.Contains(StandardDataFormats.StorageItems))
            return;
        e.Handled = true;
        var deferral = e.GetDeferral();
        IReadOnlyList<Windows.Storage.IStorageItem> items;
        try { items = await e.DataView.GetStorageItemsAsync(); }
        finally { deferral.Complete(); }
        await OpenDroppedAsync(items.Select(i => i.Path));
    }

    private async Task OpenDroppedAsync(IEnumerable<string> paths)
    {
        var path = paths.FirstOrDefault(p => !string.IsNullOrEmpty(p) && IsDroppable(p));
        if (path is not null)
            await _vm.OpenFromExternalAsync(path);
        else
            Toast("Only .md, .markdown and .txt files can be opened");
    }

    private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorViewModel.Title))
            Title = _vm.Title;
        else if (e.PropertyName == nameof(EditorViewModel.IsPreviewMode) && !_vm.IsPreviewMode)
            ClosePreviewFind();
        else if (e.PropertyName == nameof(EditorViewModel.EditorText))
            ShowViewModelText();
    }

    /// <summary>
    /// Shows text changed by the ViewModel itself. OnSelectionRequested does this too, but nobody asks for a
    /// selection when a replacement leaves no match: the editor kept the old text and the next typed letter
    /// wrote it back over the replacement. While typing, both texts are already equal and nothing happens.
    /// </summary>
    private void ShowViewModelText()
    {
        if (EditorViewModel.ToLf(MarkdownEditor.Text) == _vm.EditorText)
            return;
        _suppressSelectionSync = true;
        int caret = MarkdownEditor.SelectionStart;
        MarkdownEditor.Text = _vm.EditorText;
        MarkdownEditor.Select(Math.Min(caret, MarkdownEditor.Text.Length), 0);
        _suppressSelectionSync = false;
    }

    // ───────────────────────── Edytor: tekst i zaznaczenie ─────────────────────────

    private void OnMarkdownEditorTextChanged(object sender, TextChangedEventArgs e)
    {
        // W WinUI3 klasyczny {Binding TwoWay} na TextBox.Text aktualizuje source dopiero
        // po LostFocus — przepychamy ręcznie na każde TextChanged.
        // The TextBox stores line breaks as a lone '\r'; the ViewModel keeps LF (same length, same offsets).
        if (_vm is null) return;
        var text = EditorViewModel.ToLf(MarkdownEditor.Text);
        if (text == _vm.EditorText) return;
        _vm.EditorText = text;
    }

    // ───────────────────────── Pasek formatowania ─────────────────────────

    private void OnFormatClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { Tag: string kind })
            ApplyFormat(kind);
    }

    /// <summary>
    /// Stosuje formatowanie czytając ŻYWĄ pozycję kursora/zaznaczenia prosto z TextBox,
    /// zamiast ufać stanowi VM (który bywa nadpisany zerem przez spóźnione SelectionChanged).
    /// </summary>
    private void ApplyFormat(string kind)
    {
        _vm.SelectionStart = MarkdownEditor.SelectionStart;
        _vm.SelectionLength = MarkdownEditor.SelectionLength;
        _vm.ApplyFormatCommand.Execute(kind);
    }

    // ───────────────────────── Edytor: zaznaczenie ─────────────────────────

    private void OnEditorSelectionChanged(object sender, RoutedEventArgs e)
    {
        if (_suppressSelectionSync)
            return;
        _vm.SelectionStart = MarkdownEditor.SelectionStart;
        _vm.SelectionLength = MarkdownEditor.SelectionLength;
    }

    private void OnSelectionRequested(int start, int length)
    {
        DispatcherQueue.TryEnqueueGuarded(() =>
        {
            // Suppress od razu — ustawienie Text też resetuje kursor i odpala SelectionChanged.
            _suppressSelectionSync = true;

            // Compare without the line-break difference, or every selection would reset the text (and scroll).
            if (EditorViewModel.ToLf(MarkdownEditor.Text) != _vm.EditorText)
                MarkdownEditor.Text = _vm.EditorText;

            int textLength = MarkdownEditor.Text?.Length ?? 0;
            int safeStart = Math.Clamp(start, 0, textLength);
            int safeLength = Math.Clamp(length, 0, textLength - safeStart);
            MarkdownEditor.Select(safeStart, safeLength);

            _suppressSelectionSync = false;

            // Ręcznie synchronizujemy — SelectionChanged był wytłumiony przez cały blok.
            _vm.SelectionStart = safeStart;
            _vm.SelectionLength = safeLength;

            // Wyszukiwanie: TextBox przewija do zaznaczenia i pokazuje podświetlenie tylko
            // gdy ma fokus.
            if (_vm.IsFindVisible && safeLength > 0)
            {
                if (_focusEditorAfterSelect)
                {
                    // Nawigacja (strzałki/F3/Enter) — focus edytora i tam zostajemy.
                    _focusEditorAfterSelect = false;
                    MarkdownEditor.Focus(FocusState.Programmatic);
                }
                else
                {
                    // Live przy pisaniu — focus edytora przewija/podświetla, potem oddajemy
                    // fokus polu szukania (przewinięcie zostaje), żeby można było dalej pisać.
                    MarkdownEditor.Focus(FocusState.Programmatic);
                    DispatcherQueue.TryEnqueueGuarded(() => FindBox.Focus(FocusState.Programmatic));
                }

                // The TextBox scrolls to the selection only if it keeps focus long enough; during live search focus
                // goes straight back to the find box and the match stayed off-screen. Scroll explicitly (issue #3).
                DispatcherQueue.TryEnqueueGuarded(() => BringEditorSelectionIntoView(safeStart));
            }
        });
    }

    private ScrollViewer? _editorScroller;

    /// <summary>Scrolls the editor so that the character at <paramref name="index"/> is visible.</summary>
    private void BringEditorSelectionIntoView(int index)
    {
        _editorScroller ??= FindDescendant<ScrollViewer>(MarkdownEditor);
        if (_editorScroller is null)
            return;

        var textLength = MarkdownEditor.Text?.Length ?? 0;
        if (textLength == 0)
            return;
        Rect rect;
        try { rect = MarkdownEditor.GetRectFromCharacterIndex(Math.Clamp(index, 0, textLength - 1), false); }
        catch (ArgumentException) { return; }

        // rect is in text coordinates (from the top of the whole text, not of the visible part); checked on
        // 2026-12-17: a match above the viewport has a small positive Top. Visible = inside [offset, offset+viewport].
        double viewport = _editorScroller.ViewportHeight;
        double offset = _editorScroller.VerticalOffset;
        if (rect.Top >= offset && rect.Bottom <= offset + viewport)
            return;
        double target = rect.Top - viewport / 3;
        _editorScroller.ChangeView(null, Math.Max(0, target), null, disableAnimation: true);
    }

    private static T? FindDescendant<T>(DependencyObject root) where T : DependencyObject
    {
        int count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
            if (child is T match)
                return match;
            if (FindDescendant<T>(child) is { } deeper)
                return deeper;
        }
        return null;
    }

    private void OnToggleReplace(object sender, RoutedEventArgs e)
    {
        if (_vm.IsReplaceVisible)
            _vm.IsReplaceVisible = false;
        else
            _vm.ShowReplaceCommand.Execute(null);
    }

    /// <summary>Ustawiana przed nawigacją po trafieniach — każe sfocusować edytor po zaznaczeniu.</summary>
    private bool _focusEditorAfterSelect;

    private void OnFindNext(object sender, RoutedEventArgs e) => NavigateFind(true);
    private void OnFindPrevious(object sender, RoutedEventArgs e) => NavigateFind(false);

    private void NavigateFind(bool forward)
    {
        _focusEditorAfterSelect = true;
        if (forward)
            _vm.FindNextCommand.Execute(null);
        else
            _vm.FindPreviousCommand.Execute(null);
    }

    private void OnFindBoxKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            e.Handled = true;
            NavigateFind(!IsShiftDown());
        }
    }

    private static bool IsShiftDown() =>
        Microsoft.UI.Input.InputKeyboardSource
            .GetKeyStateForCurrentThread(VirtualKey.Shift)
            .HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);

    private void OnFocusFindRequested() => DispatcherQueue.TryEnqueueGuarded(() => FindBox.Focus(FocusState.Programmatic));

    // ───────────────────────── Podgląd (WebView2) ─────────────────────────

    private bool _previewInitialized;

    private async void OnPreviewHtmlChanged(string html)
    {
        var core = await EnsurePreviewCoreAsync();
        core?.NavigateToString(html ?? string.Empty);
    }

    private async Task<CoreWebView2?> EnsurePreviewCoreAsync()
    {
        try { await PreviewWeb.EnsureCoreWebView2Async(); }
        catch { return null; }

        var core = PreviewWeb.CoreWebView2;
        if (!_previewInitialized)
        {
            _previewInitialized = true;
            // WebView2 przechwytuje Ctrl+F, F3, Esc — wyłączamy skróty Edge'a i
            // wstrzykujemy bridge który postMessage-uje je do hosta.
            core.Settings.AreBrowserAcceleratorKeysEnabled = false;
            core.WebMessageReceived += OnPreviewWebMessageReceived;
            // Also before the first render, so a file dropped on a blank preview is not opened by the browser.
            try { await core.AddScriptToExecuteOnDocumentCreatedAsync(PreviewKeyBridgeScript); } catch { }
            core.NavigationCompleted += async (_, e) =>
            {
                if (e.IsSuccess)
                    await core.ExecuteScriptAsync(PreviewKeyBridgeScript);
            };
        }
        return core;
    }

    // Bridge: WebView2 keydown → postMessage → host (skróty klawiszowe podglądu)
    private void OnPreviewWebMessageReceived(CoreWebView2 sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        string? message;
        try { message = e.TryGetWebMessageAsString(); } catch { return; }

        // A file dropped on the preview: the page sends the File objects, WebView2 hands us their paths.
        if (message == "drop-files")
        {
            var paths = e.AdditionalObjects?.OfType<CoreWebView2File>().Select(f => f.Path).ToList() ?? new List<string>();
            DispatcherQueue.TryEnqueueGuarded(() => _ = OpenDroppedAsync(paths));
            return;
        }

        DispatcherQueue.TryEnqueueGuarded(() =>
        {
            switch (message)
            {
                case "ctrl+f":  OpenPreviewFind();                   break;
                case "f3":      _ = PreviewFindStepAsync(true);      break;
                case "shift+f3":_ = PreviewFindStepAsync(false);     break;
                case "escape":
                    if (PreviewFindBar.Visibility == Visibility.Visible)
                        ClosePreviewFind();
                    break;
            }
        });
    }

    private const string PreviewKeyBridgeScript = @"
(function(){
  if (window.__wmdKeyBridge) return;
  window.__wmdKeyBridge = true;
  window.addEventListener('keydown', function(e) {
    if (e.ctrlKey && e.key === 'f') {
      window.chrome.webview.postMessage('ctrl+f'); e.preventDefault();
    } else if (e.key === 'F3' && !e.shiftKey) {
      window.chrome.webview.postMessage('f3');      e.preventDefault();
    } else if (e.key === 'F3' && e.shiftKey) {
      window.chrome.webview.postMessage('shift+f3'); e.preventDefault();
    } else if (e.key === 'Escape') {
      window.chrome.webview.postMessage('escape');  e.preventDefault();
    }
  }, true);
  // Dropped files: stop the browser from navigating to the file and pass it to the host instead.
  function hasFiles(e) { return e.dataTransfer && Array.prototype.indexOf.call(e.dataTransfer.types, 'Files') >= 0; }
  window.addEventListener('dragover', function(e) {
    if (hasFiles(e)) { e.preventDefault(); e.dataTransfer.dropEffect = 'copy'; }
  }, true);
  window.addEventListener('drop', function(e) {
    if (!hasFiles(e)) return;
    e.preventDefault();
    if (e.dataTransfer.files.length)
      window.chrome.webview.postMessageWithAdditionalObjects('drop-files', e.dataTransfer.files);
  }, true);
})();
";

    // ───────────────────────── Implementacja IUiService ─────────────────────────

    public async Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            PrimaryButtonText = accept,
            CloseButtonText = cancel,
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Root.XamlRoot,
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }

    public async Task AlertAsync(string title, string message, string ok = "OK")
    {
        var dialog = new ContentDialog
        {
            Title = title,
            Content = message,
            CloseButtonText = ok,
            XamlRoot = Root.XamlRoot,
        };
        await dialog.ShowAsync();
    }

    public async Task<string?> PromptAsync(string title, string message, string accept, string cancel, string initialValue)
    {
        var input = new TextBox { Text = initialValue, SelectionStart = initialValue?.Length ?? 0 };
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(input);

        var dialog = new ContentDialog
        {
            Title = title,
            Content = panel,
            PrimaryButtonText = accept,
            CloseButtonText = cancel,
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Root.XamlRoot,
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary ? input.Text : null;
    }

    public async Task<string?> ChooseAsync(string title, string cancel, params string[] options)
    {
        var list = new ListView { ItemsSource = options, SelectionMode = ListViewSelectionMode.Single, SelectedIndex = 0 };
        var dialog = new ContentDialog
        {
            Title = title,
            Content = list,
            PrimaryButtonText = "OK",
            CloseButtonText = cancel,
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Root.XamlRoot,
        };
        return await dialog.ShowAsync() == ContentDialogResult.Primary && list.SelectedItem is string s ? s : null;
    }

    public void Toast(string message)
    {
        DispatcherQueue.TryEnqueueGuarded(async () =>
        {
            if (Root.XamlRoot is null)
                return;

            var border = new Border
            {
                Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["PrimaryBrush"],
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16, 10, 16, 10),
                Child = new TextBlock { Text = message, Foreground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White) },
            };
            var popup = new Microsoft.UI.Xaml.Controls.Primitives.Popup
            {
                XamlRoot = Root.XamlRoot,
                Child = border,
            };
            border.Loaded += (_, _) =>
            {
                popup.HorizontalOffset = (Root.XamlRoot.Size.Width - border.ActualWidth) / 2;
                popup.VerticalOffset = Root.XamlRoot.Size.Height - border.ActualHeight - 56;
            };
            popup.IsOpen = true;
            await Task.Delay(1800);
            popup.IsOpen = false;
        });
    }

    public void ApplyTheme(bool dark)
    {
        if (Root is FrameworkElement fe)
            fe.RequestedTheme = dark ? ElementTheme.Dark : ElementTheme.Light;
    }

    public void GoToHelp()
    {
        var help = new HelpWindow(_vm.IsDarkTheme);
        help.Activate();
    }

    // ───────────────────────── Crash reports ─────────────────────────

    /// <summary>
    /// After a crash, tells the user once that a report was saved locally. Nothing is sent: the user can open
    /// the folder and attach the file to a GitHub issue.
    /// </summary>
    public async Task OfferCrashReportAsync(DateTime since)
    {
        var reports = WinMD.Services.CrashLog.ReportsSince(since);
        if (reports.Count == 0)
            return;

        // The dialog needs a XamlRoot, which exists only after the first layout pass.
        for (int i = 0; i < 50 && Root.XamlRoot is null; i++)
            await Task.Delay(100);
        if (Root.XamlRoot is null)
            return;

        var newest = reports[0];
        var body = new StackPanel { Spacing = 8, MaxWidth = 400 };
        body.Children.Add(new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Text = "Last time WinMD hit an error or did not start properly. A short report was saved on this computer: "
                 + "the app version, the Windows version and where in the code it stopped. It contains no text "
                 + "or names of your documents, and nothing has been sent.\n\n"
                 + "To help fix it, send the report: by email (no account needed) or as a bug report on GitHub. "
                 + "You see the message before it goes, and the report is also copied to the clipboard.",
        });
        var folderLink = new HyperlinkButton { Content = "Open the reports folder", Padding = new Thickness(0) };
        folderLink.Click += (_, _) => OpenCrashFolder();
        body.Children.Add(folderLink);

        var dialog = new ContentDialog
        {
            Title = "WinMD ran into a problem",
            Content = body,
            PrimaryButtonText = "Send by email",
            SecondaryButtonText = "Report on GitHub",
            CloseButtonText = "Close",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Root.XamlRoot,
            RequestedTheme = _vm.IsDarkTheme ? ElementTheme.Dark : ElementTheme.Light,
        };
        var result = await dialog.ShowAsync();
        if (result == ContentDialogResult.None)
            return;

        string report;
        try { report = await System.IO.File.ReadAllTextAsync(newest); }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException) { OpenCrashFolder(); return; }

        // The full text goes to the clipboard: a mail client or the browser may cut a long link short.
        var package = new DataPackage();
        package.SetText(report);
        Clipboard.SetContent(package);

        var subject = "WinMD crash report " + WinMD.Services.CrashLog.AppVersion;
        if (result == ContentDialogResult.Primary)
        {
            // mailto links over ~2000 characters are dropped by some mail clients; the clipboard has the rest.
            var text = Shorten(report, 1400, "\n[...] The full report is in the clipboard and in the reports folder.");
            var mail = "mailto:" + CrashReportEmail + "?subject=" + Uri.EscapeDataString(subject)
                     + "&body=" + Uri.EscapeDataString(text);
            await global::Windows.System.Launcher.LaunchUriAsync(new Uri(mail));
            // The launch reports success even when the mail app opens without a draft (not set up, asks for an
            // update), so say how to send it by hand.
            await AlertAsync("Send the report",
                "Your email app should open a new message to " + CrashReportEmail + " with the report. "
                + "If it did not, write to that address from any email and paste the report with Ctrl+V: "
                + "it is in the clipboard. Thank you!");
        }
        else
        {
            var text = "**What were you doing when it happened?** (optional)\n\n\n**Report** (" + System.IO.Path.GetFileName(newest)
                     + "):\n```\n" + Shorten(report, 5000, "\n[...] cut; the full file is in the reports folder.") + "\n```\n";
            _ = global::Windows.System.Launcher.LaunchUriAsync(new Uri("https://github.com/toevi/WinMD/issues/new?title="
                + Uri.EscapeDataString(subject) + "&body=" + Uri.EscapeDataString(text)));
        }
    }

    /// <summary>
    /// Opens WinMD's license and the third-party notices in the default text editor. Falls back to the copy on
    /// GitHub if the files are missing (for example a developer build run from an odd folder).
    /// </summary>
    private static void OpenLicenses(string repo)
    {
        var dir = AppContext.BaseDirectory;
        var opened = false;
        foreach (var name in new[] { "THIRD-PARTY-NOTICES.txt", "LICENSE" })
        {
            var path = System.IO.Path.Combine(dir, name);
            if (!System.IO.File.Exists(path))
                continue;
            try
            {
                // LICENSE has no extension, so open it with Notepad explicitly; the .txt goes to the default editor.
                System.Diagnostics.Process.Start(name == "LICENSE"
                    ? new System.Diagnostics.ProcessStartInfo("notepad.exe") { ArgumentList = { path }, UseShellExecute = false }
                    : new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
                opened = true;
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException) { }
        }
        if (!opened)
            _ = global::Windows.System.Launcher.LaunchUriAsync(new Uri(repo + "/blob/master/THIRD-PARTY-NOTICES.txt"));
    }

    /// <summary>
    /// Store build only, chosen by <see cref="WinMD.Services.RatePrompt"/>: asks once for a rating, a few seconds
    /// after start so it does not get in the way of opening a file.
    /// </summary>
    public async Task AskForRatingAsync()
    {
        await Task.Delay(TimeSpan.FromSeconds(3));
        if (Root.XamlRoot is null)
            return;
        var dialog = new ContentDialog
        {
            Title = "Do you like WinMD?",
            Content = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 380,
                Text = "WinMD is free and made by one person. A rating in the Microsoft Store helps other people find it "
                     + "and takes a few seconds. If something does not work well, write to " + CrashReportEmail
                     + ": that is the quickest way to get it fixed.",
            },
            PrimaryButtonText = "Rate WinMD",
            SecondaryButtonText = "Later",
            CloseButtonText = "No thanks",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = Root.XamlRoot,
            RequestedTheme = _vm.IsDarkTheme ? ElementTheme.Dark : ElementTheme.Light,
        };
        ContentDialogResult result;
        try { result = await dialog.ShowAsync(); }
        catch (Exception ex) when (ex is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            return; // another dialog is already open: ask on a later start
        }
        WinMD.Services.RatePrompt.Answered(finished: result != ContentDialogResult.Secondary);
        if (result == ContentDialogResult.Primary)
            _ = global::Windows.System.Launcher.LaunchUriAsync(new Uri("ms-windows-store://review/?ProductId=9P8C7S5SD3VP"));
    }

    /// <summary>Public address for crash reports sent by the user (also on tmfgroup.dev).</summary>
    private const string CrashReportEmail = "toevi@tmfgroup.dev";

    private static string Shorten(string text, int max, string note)
        => text.Length <= max ? text : text[..max] + note;

    private static void OpenCrashFolder()
    {
        try
        {
            System.IO.Directory.CreateDirectory(WinMD.Services.CrashLog.Folder);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "explorer.exe",
                ArgumentList = { WinMD.Services.CrashLog.Folder },
                UseShellExecute = false,
            });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or System.IO.IOException or UnauthorizedAccessException)
        {
            // Nothing else to do: the folder path is also listed in Help.
        }
    }

    // ───────────────────────── O programie ─────────────────────────

    private async void OnAboutClick(object sender, RoutedEventArgs e)
    {
        var brandColor = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["PrimaryBrush"];

        var panel = new StackPanel { Spacing = 4, HorizontalAlignment = HorizontalAlignment.Center, MinWidth = 280 };

        // Ikona aplikacji — PNG 512px dekodowany do 144px (ostry na ekranach hi-DPI), wyświetlany 72px
        try
        {
            var iconPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "appicon.png");
            if (System.IO.File.Exists(iconPath))
            {
                var bmp = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage
                {
                    DecodePixelType = Microsoft.UI.Xaml.Media.Imaging.DecodePixelType.Logical,
                    DecodePixelWidth = 72,
                    DecodePixelHeight = 72,
                    UriSource = new Uri(iconPath),
                };
                panel.Children.Add(new Image
                {
                    Source = bmp,
                    Width = 72,
                    Height = 72,
                    Margin = new Thickness(0, 4, 0, 8),
                });
            }
        }
        catch { /* brak ikony — pomijamy */ }

        panel.Children.Add(new TextBlock
        {
            Text = "WinMD",
            FontSize = 24,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            HorizontalAlignment = HorizontalAlignment.Center,
        });
        panel.Children.Add(new TextBlock
        {
            Text = "Markdown editor and reader for Windows",
            FontSize = 13,
            Opacity = 0.7,
            HorizontalAlignment = HorizontalAlignment.Center,
        });
        panel.Children.Add(new TextBlock
        {
            // Taken from <Version> in WinMD.csproj, so About never lags behind a release.
            Text = "Version " + (typeof(App).Assembly.GetName().Version?.ToString(3) ?? "?"),
            FontSize = 12,
            Opacity = 0.55,
            Margin = new Thickness(0, 2, 0, 10),
            HorizontalAlignment = HorizontalAlignment.Center,
        });

        panel.Children.Add(new Border
        {
            Height = 1,
            Background = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["FormatButtonBorderBrush"],
            Margin = new Thickness(0, 0, 0, 10),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        });

        var dev = new TextBlock { HorizontalAlignment = HorizontalAlignment.Center, FontSize = 14 };
        dev.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = "Developer  ", Foreground = brandColor, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold });
        dev.Inlines.Add(new Microsoft.UI.Xaml.Documents.Run { Text = "Tomek Masłowski / tmfgroup" });
        panel.Children.Add(dev);

        // Developer website listing all tmfgroup apps.
        panel.Children.Add(new HyperlinkButton
        {
            Content = "tmfgroup.dev · all our apps",
            NavigateUri = new Uri("https://tmfgroup.dev"),
            FontSize = 12,
            Padding = new Thickness(6, 2, 6, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
        });

        panel.Children.Add(new TextBlock
        {
            Text = "© 2026  ·  Free and open source (MIT)",
            FontSize = 12,
            Opacity = 0.55,
            Margin = new Thickness(0, 2, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Center,
        });

        panel.Children.Add(new TextBlock
        {
            Text = "WinMD is free: no paid version, no in-app purchases, no ads, no account, and no donations. "
                 + "It does not collect or send any data. It is a hobby project, so there is no guaranteed support.",
            FontSize = 12,
            Opacity = 0.75,
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            MaxWidth = 300,
            Margin = new Thickness(0, 10, 0, 4),
            HorizontalAlignment = HorizontalAlignment.Center,
        });

        const string repo = "https://github.com/toevi/WinMD";
        var links = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        foreach (var (label, url) in new[]
                 {
                     ("Source code", repo),
                     ("Report a bug", repo + "/issues"),
                     ("Privacy", repo + "/blob/master/PRIVACY.md"),
                 })
        {
            links.Children.Add(new HyperlinkButton { Content = label, NavigateUri = new Uri(url), FontSize = 12, Padding = new Thickness(6, 2, 6, 2) });
        }
        panel.Children.Add(links);

        // License texts installed with the app (LICENSE, THIRD-PARTY-NOTICES.txt): opened locally, so they work
        // offline and always match the installed build.
        var licensesLink = new HyperlinkButton
        {
            Content = "Licenses",
            FontSize = 12,
            Padding = new Thickness(6, 2, 6, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        licensesLink.Click += (_, _) => OpenLicenses(repo);
        panel.Children.Add(licensesLink);

        // Local crash reports (nothing is sent); see CrashLog.
        var crashLink = new HyperlinkButton
        {
            Content = "Crash reports folder",
            FontSize = 12,
            Padding = new Thickness(6, 2, 6, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        crashLink.Click += (_, _) => OpenCrashFolder();
        panel.Children.Add(crashLink);

        // Recruiting testers for the Android version (AndroidMD, closed testing on Google Play).
        panel.Children.Add(new TextBlock
        {
            Text = "WinMD for Android (AndroidMD) is in testing on Google Play and needs testers. "
                 + "On Linux it is LinMD (beta).",
            FontSize = 12,
            Opacity = 0.75,
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            MaxWidth = 300,
            Margin = new Thickness(0, 10, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Center,
        });
        panel.Children.Add(new HyperlinkButton
        {
            Content = "Become an Android tester",
            NavigateUri = new Uri("mailto:tomek.maselko@gmail.com?subject=AndroidMD"),
            FontSize = 12,
            Padding = new Thickness(6, 2, 6, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
        });
        panel.Children.Add(new HyperlinkButton
        {
            Content = "LinMD for Linux",
            NavigateUri = new Uri("https://github.com/toevi/LinMD-Linux-Releases/releases/latest"),
            FontSize = 12,
            Padding = new Thickness(6, 2, 6, 2),
            HorizontalAlignment = HorizontalAlignment.Center,
        });

        // Store build only: the Start menu tile does not accept dropped files, this shortcut does.
        if (App.IsPackaged)
        {
            var shortcutStatus = new TextBlock
            {
                FontSize = 12, Opacity = 0.7, TextWrapping = TextWrapping.Wrap, MaxWidth = 280,
                TextAlignment = TextAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center,
                Text = "A desktop shortcut you can drop .md files onto.",
            };
            var shortcutButton = new Button
            {
                Content = "Create desktop shortcut",
                Margin = new Thickness(0, 14, 0, 4),
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            shortcutButton.Click += (_, _) =>
            {
                try
                {
                    WinMD.Platforms.Windows.DesktopShortcut.Create();
                    shortcutStatus.Text = "Shortcut created on the desktop.";
                }
                catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException or COMException)
                {
                    shortcutStatus.Text = "Could not create the shortcut. Check that the app execution alias "
                        + "\"winmd.exe\" is on in Settings > Apps > Advanced app settings.";
                }
            };
            panel.Children.Add(shortcutButton);
            panel.Children.Add(shortcutStatus);
        }

        var dialog = new ContentDialog
        {
            Content = panel,
            CloseButtonText = "Close",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = Root.XamlRoot,
            RequestedTheme = _vm.IsDarkTheme ? ElementTheme.Dark : ElementTheme.Light,
        };
        await dialog.ShowAsync();
    }

    public async Task ShareFileAsync(string path, string title)
    {
        // Systemowy arkusz udostępniania Windows (jak share na Androidzie). W aplikacji unpackaged
        // nie ma DataTransferManager.GetForCurrentView(), więc pobieramy instancję przez interop
        // (IDataTransferManagerInterop) powiązaną z uchwytem okna (HWND).
        try
        {
            var file = await Windows.Storage.StorageFile.GetFileFromPathAsync(path);

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var interop = DataTransferManager.As<IDataTransferManagerInterop>();
            var dtmIid = _dtmIid;
            var managerPtr = interop.GetForWindow(hwnd, ref dtmIid);
            var manager = WinRT.MarshalInterface<DataTransferManager>.FromAbi(managerPtr);

            TypedEventHandler<DataTransferManager, DataRequestedEventArgs>? handler = null;
            handler = (sender, args) =>
            {
                var data = args.Request.Data;
                data.Properties.Title = title;
                data.SetStorageItems(new[] { file });
                sender.DataRequested -= handler; // jednorazowo — nie zostawiamy wiszącego subskrybenta
            };
            manager.DataRequested += handler;

            interop.ShowShareUIForWindow(hwnd);
        }
        catch (Exception)
        {
            // Gdyby arkusz nie był dostępny — awaryjnie pokaż plik w Eksploratorze.
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"/select,\"{path}\"",
                    UseShellExecute = true,
                });
                Toast("Saved: " + System.IO.Path.GetFileName(path));
            }
            catch
            {
                Toast("Saved to " + path);
            }
        }
    }

    // IDataTransferManagerInterop — pozwala uzyskać DataTransferManager dla okna desktop (unpackaged).
    [System.Runtime.InteropServices.ComImport]
    [System.Runtime.InteropServices.Guid("3A3DCD6C-3EAB-43DC-BCDE-45671CE800C8")]
    [System.Runtime.InteropServices.InterfaceType(
        System.Runtime.InteropServices.ComInterfaceType.InterfaceIsIUnknown)]
    private interface IDataTransferManagerInterop
    {
        IntPtr GetForWindow(
            [System.Runtime.InteropServices.In] IntPtr appWindow,
            [System.Runtime.InteropServices.In] ref Guid riid);
        void ShowShareUIForWindow([System.Runtime.InteropServices.In] IntPtr appWindow);
    }

    // IID_IDataTransferManager
    private static readonly Guid _dtmIid =
        new(0xa5caee9b, 0x8708, 0x49d1, 0x8d, 0x36, 0x67, 0xd2, 0x5a, 0x8d, 0xa0, 0x0c);

    public ITimerLite CreateTimer(TimeSpan interval, Action onTick)
    {
        var timer = DispatcherQueue.CreateTimer();
        timer.Interval = interval;
        timer.IsRepeating = false;
        timer.Tick += (_, _) => WinMD.Platforms.Windows.CrashGuard.Run(onTick, "DispatcherQueueTimer.Tick");
        return new TimerLite(timer);
    }

    private sealed class TimerLite(Microsoft.UI.Dispatching.DispatcherQueueTimer timer) : ITimerLite
    {
        public void Start() => timer.Start();
        public void Stop() => timer.Stop();
    }

    // ───────────────────────── Skróty klawiszowe ─────────────────────────

    private void SetupKeyboardShortcuts()
    {
        void Add(VirtualKey key, VirtualKeyModifiers mods, Action action)
        {
            var acc = new KeyboardAccelerator { Key = key, Modifiers = mods };
            acc.Invoked += (_, args) => { args.Handled = true; action(); };
            Root.KeyboardAccelerators.Add(acc);
        }

        const VirtualKeyModifiers ctrl = VirtualKeyModifiers.Control;
        const VirtualKeyModifiers shift = VirtualKeyModifiers.Shift;
        const VirtualKeyModifiers none = VirtualKeyModifiers.None;

        Add(VirtualKey.N, ctrl, () => _vm.NewCommand.Execute(null));
        Add(VirtualKey.O, ctrl, () => _vm.OpenCommand.Execute(null));
        Add(VirtualKey.S, ctrl, () => _vm.SaveCommand.Execute(null));
        Add(VirtualKey.P, ctrl, () => _vm.ExportPdfCommand.Execute(null));
        Add(VirtualKey.B, ctrl, () => { if (!_vm.IsPreviewMode) ApplyFormat("bold"); });
        Add(VirtualKey.I, ctrl, () => { if (!_vm.IsPreviewMode) ApplyFormat("italic"); });
        Add(VirtualKey.E, ctrl, () => { if (_vm.IsPreviewMode) _vm.GoToEditCommand.Execute(null); else _vm.GoToPreviewCommand.Execute(null); });
        Add(VirtualKey.F, ctrl, () => { if (_vm.IsPreviewMode) OpenPreviewFind(); else _vm.ShowFindCommand.Execute(null); });
        Add(VirtualKey.H, ctrl, () => { if (!_vm.IsPreviewMode) _vm.ShowReplaceCommand.Execute(null); });
        Add(VirtualKey.F3, none, () => FindStep(true));
        Add(VirtualKey.F3, shift, () => FindStep(false));
        Add(VirtualKey.Escape, none, OnEscape);
        Add(VirtualKey.F1, none, () => _vm.GoToHelpCommand.Execute(null));
    }

    private void FindStep(bool forward)
    {
        if (_vm.IsPreviewMode)
            _ = PreviewFindStepAsync(forward);
        else
            NavigateFind(forward);
    }

    private void OnEscape()
    {
        if (_vm.IsPreviewMode)
        {
            if (PreviewFindBar.Visibility == Visibility.Visible)
                ClosePreviewFind();
        }
        else if (_vm.IsFindVisible)
        {
            _vm.CloseFindCommand.Execute(null);
        }
    }

    private void OnFindButtonClick(object sender, RoutedEventArgs e)
    {
        if (_vm.IsPreviewMode)
            OpenPreviewFind();
        else
            _vm.ShowFindCommand.Execute(null);
    }

    // ───────────────────────── Find w podglądzie (JS na WebView2) ─────────────────────────

    private void OpenPreviewFind()
    {
        PreviewFindBar.Visibility = Visibility.Visible;
        PreviewFindBox.Focus(FocusState.Programmatic);
        _ = RunPreviewFindAsync();
    }

    private void ClosePreviewFind()
    {
        PreviewFindBar.Visibility = Visibility.Collapsed;
        PreviewFindBox.Text = string.Empty;
        PreviewFindCount.Text = string.Empty;
        _ = ClearPreviewFindAsync();
    }

    private async void OnPreviewFindTextChanged(object sender, TextChangedEventArgs e) => await RunPreviewFindAsync();
    private async void OnPreviewFindNext(object sender, RoutedEventArgs e) => await PreviewFindStepAsync(true);
    private async void OnPreviewFindPrevious(object sender, RoutedEventArgs e) => await PreviewFindStepAsync(false);
    private void OnPreviewCloseFind(object sender, RoutedEventArgs e) => ClosePreviewFind();

    private async Task RunPreviewFindAsync()
    {
        var core = await EnsurePreviewCoreAsync();
        if (core is null)
            return;
        var term = PreviewFindBox.Text ?? string.Empty;
        if (string.IsNullOrEmpty(term))
        {
            await core.ExecuteScriptAsync(PreviewFindScript + "window.__wmdFind.clear();");
            PreviewFindCount.Text = string.Empty;
            return;
        }
        var json = await core.ExecuteScriptAsync(
            PreviewFindScript + "window.__wmdFind.search(" + System.Text.Json.JsonSerializer.Serialize(term) + ");");
        UpdatePreviewCount(json);
    }

    private async Task PreviewFindStepAsync(bool forward)
    {
        var core = await EnsurePreviewCoreAsync();
        if (core is null)
            return;
        var json = await core.ExecuteScriptAsync(
            PreviewFindScript + "window.__wmdFind." + (forward ? "next" : "prev") + "();");
        UpdatePreviewCount(json);
    }

    private async Task ClearPreviewFindAsync()
    {
        var core = await EnsurePreviewCoreAsync();
        if (core is null)
            return;
        await core.ExecuteScriptAsync(PreviewFindScript + "window.__wmdFind.clear();");
    }

    private void UpdatePreviewCount(string? scriptResult)
    {
        if (string.IsNullOrEmpty(scriptResult) || scriptResult == "null")
        {
            PreviewFindCount.Text = "No results";
            return;
        }
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(scriptResult);
            int count = doc.RootElement.GetProperty("count").GetInt32();
            int active = doc.RootElement.GetProperty("active").GetInt32();
            PreviewFindCount.Text = count > 0 ? $"{active + 1}/{count}" : "No results";
        }
        catch { PreviewFindCount.Text = string.Empty; }
    }

    private const string PreviewFindScript = @"
(function(){
  if (window.__wmdFind) return;
  var state = { marks: [], active: -1 };
  function injectStyle(){
    if (document.getElementById('wmd-find-style')) return;
    var s = document.createElement('style');
    s.id = 'wmd-find-style';
    s.textContent = 'mark.wmd-find{background:#ffd54f;color:#000;border-radius:2px;}mark.wmd-find.wmd-active{background:#ff9800;color:#000;}';
    (document.head || document.documentElement).appendChild(s);
  }
  function clear(){
    for (var i = 0; i < state.marks.length; i++){
      var m = state.marks[i]; var p = m.parentNode;
      if (p){ p.replaceChild(document.createTextNode(m.textContent), m); p.normalize(); }
    }
    state.marks = []; state.active = -1;
  }
  function setActive(i){
    if (state.marks.length === 0){ state.active = -1; return; }
    if (state.active >= 0 && state.marks[state.active]) state.marks[state.active].classList.remove('wmd-active');
    var n = state.marks.length; state.active = ((i % n) + n) % n;
    var m = state.marks[state.active]; m.classList.add('wmd-active');
    m.scrollIntoView({ block: 'center', inline: 'nearest' });
  }
  function search(term){
    clear();
    if (!term) return { count: 0, active: -1 };
    var needle = term.toLowerCase();
    var walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT, {
      acceptNode: function(node){
        if (!node.nodeValue || !node.nodeValue.trim()) return NodeFilter.FILTER_REJECT;
        var t = node.parentNode ? node.parentNode.nodeName : '';
        if (t === 'SCRIPT' || t === 'STYLE' || t === 'MARK' || t === 'NOSCRIPT') return NodeFilter.FILTER_REJECT;
        return NodeFilter.FILTER_ACCEPT;
      }
    });
    var nodes = []; var nd;
    while (nd = walker.nextNode()) nodes.push(nd);
    for (var i = 0; i < nodes.length; i++){
      var node = nodes[i]; var text = node.nodeValue; var lower = text.toLowerCase();
      var idx = lower.indexOf(needle); if (idx < 0) continue;
      var frag = document.createDocumentFragment(); var last = 0;
      while (idx >= 0){
        if (idx > last) frag.appendChild(document.createTextNode(text.slice(last, idx)));
        var mk = document.createElement('mark'); mk.className = 'wmd-find';
        mk.textContent = text.slice(idx, idx + needle.length);
        frag.appendChild(mk); state.marks.push(mk);
        last = idx + needle.length; idx = lower.indexOf(needle, last);
      }
      if (last < text.length) frag.appendChild(document.createTextNode(text.slice(last)));
      node.parentNode.replaceChild(frag, node);
    }
    if (state.marks.length > 0) setActive(0);
    return { count: state.marks.length, active: state.active };
  }
  injectStyle();
  window.__wmdFind = {
    search: function(t){ return search(t); },
    next: function(){ setActive(state.active + 1); return { count: state.marks.length, active: state.active }; },
    prev: function(){ setActive(state.active - 1); return { count: state.marks.length, active: state.active }; },
    clear: function(){ clear(); return { count: 0, active: -1 }; }
  };
})();
";
}
