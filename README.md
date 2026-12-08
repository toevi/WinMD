# WinMD

A lightweight Markdown editor and viewer for Windows — a plain `.exe` (installer / winget), and an MSIX package for the Microsoft Store.

## Features

- **Editor** with a formatting toolbar (bold, italic, headings, lists, links, code)
- **Live preview** rendered by Markdig with a GitHub-style stylesheet (light / dark theme)
- **PDF export** via WebView2
- **Find / Replace** in the editor; find in the rendered preview (injected JS)
- **Undo / Redo** with keystroke coalescing (600 ms debounce groups a typing burst into one history step)
- **File association** — open `.md` files by double-clicking in Explorer
- **Drag & drop** — drop a `.md` / `.markdown` / `.txt` file onto the window (editor or preview) to open it
- **Keyboard shortcuts**: Ctrl+N/O/S, Ctrl+P (PDF), Ctrl+B/I, Ctrl+E (toggle editor/preview), Ctrl+F/H, F3/Shift+F3, F1 (help)

## Requirements

- Windows 10 version 1903 (19041) or later — x64 or ARM64
- [Windows App SDK 1.8](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/downloads) — the installer downloads it automatically if missing

## Installation

**Main version — installer / winget** (the most downloaded one):

```powershell
winget install toevi.WinMD
```

or download **WinMD-Setup.exe** from the [latest release](https://github.com/toevi/WinMD/releases/latest) and run it. x64 and ARM64.

**Microsoft Store** — an additional channel: [WinMD in the Microsoft Store](https://apps.microsoft.com/detail/9P8C7S5SD3VP) (live since 2026-12-08, x64 only; ARM PCs run it through emulation). It is built from the same source, and from 1.2.0 on both channels are released together with the same version number and the same features, so it does not matter which one you pick. The only differences are the ones the Store packaging forces, listed in [Microsoft Store build](#microsoft-store-build-msix) below. You only need one of them.

All apps by the same developer: [tmfgroup.dev](https://tmfgroup.dev).

## Microsoft Store build (MSIX)

The same project builds both flavours. Default is unpackaged (`WindowsPackageType=None`) for the Inno installer and winget. `build-msix.ps1` passes `-p:WindowsPackageType=MSIX` and writes an unsigned `.msix` (x64 only; ARM PCs run it through emulation) to `installer\msix\` — the Store signs them, no certificate needed. The Store package bundles .NET (self-contained) and declares a dependency on the Windows App SDK 1.8 framework package, which the Store installs itself.

Differences in the packaged build, and why:

- **File association** comes from `Package.appxmanifest` (`.md`, `.markdown`), not from `FileAssociation.cs` — HKCU writes from a package are virtualized and Explorer would never see them. The code checks `App.IsPackaged` (`GetCurrentPackageFullName`).
- **Opening a file from Explorer** arrives as a *file activation* (`AppInstance.GetActivatedEventArgs`), not a command-line argument, so `App.TryOpenFromCommandLineAsync` reads both.
- **Dropping files onto the app icon**: the Start menu / taskbar icon of a Store app does not accept dropped files. The package declares the execution alias `winmd.exe`, and *About → Create desktop shortcut* makes a shortcut pointing to that alias, which does accept them (same approach as CUE Divider). The icon file is copied to the package `LocalFolder`, because the install folder changes with every update.
- **Dropping onto the preview**: WebView2 swallows OLE drops and would navigate to the file. The preview script cancels `dragover`/`drop` and passes the files to the host with `postMessageWithAdditionalObjects`; the host reads `CoreWebView2File.Path`. The script is also registered with `AddScriptToExecuteOnDocumentCreatedAsync` so it is active before the first render.
- **Dropping onto the editor**: the `TextBox` marks drag events handled (it only takes text), so the window handlers are added with `handledEventsToo`.

Rejected: submitting the existing Inno `WinMD-Setup.exe` as an *EXE/MSI app* — the Store requires the installer to be signed with a certificate from a CA in the Microsoft Trusted Root Program, and ours is self-signed (`CN=tmfgroup`).

Tile images in `Assets\` are generated from `Resources\AppIcon\icon.png` by `tools\make_msix_assets.ps1`. Bump `Identity/@Version` in `Package.appxmanifest` before every Store submission.

## Android beta

The Android version, **AndroidMD**, is currently in beta testing on Google Play. If you'd like to try it out, send an email with the subject **AndroidMD** to tomek.maselko@gmail.com and you'll be added to the tester list.

## Building from source

Prerequisites: .NET 10 SDK with the Windows workload.

```powershell
dotnet build -c Debug -t:Run -f net10.0-windows10.0.19041.0
```

See [CONTRIBUTING.md](CONTRIBUTING.md) for the full guide (project layout, conventions, building an installer).

## Architecture

WinUI 3 app (Windows App SDK 1.8), unpackaged `.exe`, MVVM pattern.

| Layer | Description |
|-------|-------------|
| `MainWindow.xaml` | Main window — toolbar and editor/preview panel |
| `HelpWindow.xaml` | Help window with keyboard shortcut reference |
| `ViewModels/EditorViewModel.cs` | Single ViewModel — all application state |
| `Services/MarkdownService.cs` | Markdown → HTML conversion (Markdig + CSS template) |
| `Platforms/Windows/WindowsFileService.cs` | WinRT pickers + System.IO |
| `Platforms/Windows/WindowsPdfExporter.cs` | PDF export via WebView2 |
| `Models/MarkdownDocument.cs` | Document data carrier |
| `Platforms/Windows/FileAssociation.cs` | `.md` file association registered in HKCU |

## Tech stack

- [Windows App SDK 1.8](https://github.com/microsoft/WindowsAppSDK) — WinUI 3, WebView2
- [CommunityToolkit.Mvvm 8.4](https://github.com/CommunityToolkit/dotnet) — `ObservableObject`, `RelayCommand`
- [Markdig 1.3](https://github.com/xoofx/markdig) — Markdown parser

## License

[MIT](LICENSE)

## Fix history

### Line breaks: lone CR on save, false "unsaved changes" (2026-12-07)

**Symptom.** Typing in the find box marked an untouched document as changed (`●` in the title, *Unsaved changes*). Worse, after any edit the saved file had lone `\r` line breaks, which GitHub, git and most editors outside Windows show as one long line.

**Cause.** The WinUI `TextBox` stores every line break as a single `\r`. The ViewModel received the text from the TextBox as is (`\r`) after an edit, but held the file content (`\n` or `\r\n`) after opening, so the two never compared equal and the file was written with whatever the TextBox had. Every selection request (find, formatting) also reset `TextBox.Text` because of the same mismatch.

**Fix.** The ViewModel keeps text in LF only (`EditorViewModel.ToLf`). `\r` and `\n` map one-for-one, so caret and find offsets stay the same in the view and the ViewModel. The line-break style of the opened file (LF or CRLF) is remembered and restored on save and on *Share as Markdown*; new documents are saved with LF. Checked on an LF and a CRLF file: find leaves both clean, edit + save keeps their style with no lone CR.

**Rejected.** Writing CRLF for every file: it would rewrite all line breaks of LF files (typical for Markdown in git repositories) on the first save.
