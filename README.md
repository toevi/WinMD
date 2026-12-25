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

## Android beta and Linux

The Android version, **AndroidMD**, is in closed testing on Google Play, and **we need more testers** before it can be published in the store. If you'd like to help, send an email with the subject **AndroidMD** to tomek.maselko@gmail.com and you'll be added to the tester list.

The **Linux** version, **LinMD**, is out as a beta: a `.deb` for amd64, tested on Linux Mint 22.3, with updates through a signed APT repository. Download it from [LinMD-Linux-Releases](https://github.com/toevi/LinMD-Linux-Releases/releases/latest); please report problems in [its Issues](https://github.com/toevi/LinMD-Linux-Releases/issues).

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
| `Services/CrashLog.cs` | Local crash reports and the startup-stage marker (sent only by the user, by email or GitHub) |
| `Platforms/Windows/CrashGuard.cs` | Logs exceptions in UI-thread callbacks before WinUI ends the process |

## Tech stack

- [Windows App SDK 1.8](https://github.com/microsoft/WindowsAppSDK) — WinUI 3, WebView2
- [CommunityToolkit.Mvvm 8.4](https://github.com/CommunityToolkit/dotnet) — `ObservableObject`, `RelayCommand`
- [Markdig 1.3](https://github.com/xoofx/markdig) — Markdown parser

## License

WinMD is released under the [MIT](LICENSE) license.

It uses Markdig (BSD-2-Clause), CommunityToolkit.Mvvm (MIT), the Windows App SDK (Microsoft Software License Terms) and, in the Microsoft Store build, the bundled .NET runtime (MIT). Their notices are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). Both `LICENSE` and `THIRD-PARTY-NOTICES.txt` are installed next to `WinMD.exe` by the installer and are included in the Store package; **⋮ → About → Licenses** opens both files from the installation folder (no internet needed).

## Fix history

### Replace: the editor kept the old text; "Replace all" failed on overlapping matches (2026-12-25)

The first was found while testing LinMD 1.1.1, the second while comparing the two code bases.

**The editor kept the old text.** After "Replace all", or "Replace" on the last match, the editor still showed the text from before the replacement. Saving at once wrote the replaced text, but typing one more letter first silently undid the replacement. The view copied text from the ViewModel only when a selection was requested, and no selection is requested when no match is left.

- **Fix.** `MainWindow` now also reacts to a change of `EditorText` (`ShowViewModelText`).

**Overlapping matches.** Replacing all `--` in a text with `---` threw an exception and replaced nothing: the search lists overlapping matches, and the second one starts before the end of the first.

- **Fix.** "Replace all" goes from left to right and skips a match that starts inside the previous one (`---` with `--` → `+` gives `+-`). The number in the message counts the replacements made. The find bar still counts overlapping matches.

### Find in the editor did not scroll during live search; anchor links with accented letters (2026-12-17)

Both were found while building LinMD, the Linux edition (issues #2 and #3).

**Find did not scroll.** Typing in the find box selected the match but left it off-screen when it was outside the visible text. F3, Shift+F3 and the arrows were fine. The cause is that the WinUI `TextBox` scrolls to the selection only while it has focus, and during live search focus goes straight back to the find box.

- **Fix.** After every find selection, `BringEditorSelectionIntoView` uses `GetRectFromCharacterIndex` and the inner `ScrollViewer` (`ChangeView`) to scroll explicitly, placing the match a third of the way down.
- **Coordinates.** The rectangle is in text coordinates, measured from the top of the whole text rather than from the visible part. A first version that treated it as viewport-relative could not scroll back up.
- **Checked** on a 200-line file:
  - live search to the end, to the top and to the middle;
  - F3 from the start.

**Anchor links with non-ASCII letters did not jump.** A hand-written link `[x](#długa-lista)` did nothing in the preview.

- **Cause.** `UseAdvancedExtensions()` uses `AutoIdentifierOptions.Default` (`AllowOnlyAscii`), which turned `## Długa lista` into `#duga-lista`.
- **Fix.** The pipeline now replaces the extension with `AutoIdentifierOptions.GitHub` (`#długa-lista`, `#zażółć-gęślą-jaźń`), the form `.md` files written for GitHub use. The Contents box reads the same ids.
- **Checked:** the generated ids, on the real `MarkdownService`.
- **Not checked in WinMD:** clicking such a link in the preview. It was checked in LinMD, which uses the same `MarkdownService`.
- **Follow-up, 2026-12-19 (issue #5).** Markdig percent-encodes non-ASCII letters in `href` (`#d%C5%82uga-lista`) but not in the id, so the preview click script did not find the heading. It fell back to the browser's own jump, without smooth scrolling. The script now runs `decodeURIComponent` on the fragment before `getElementById`.
  - **Checked** with a simulated click on the real `MarkdownService` output in Edge (Chromium, like WebView2): the old script left the click unhandled (`defaultPrevented=false`), the new one handles it (`true`).

### Crash reports kept on the user's computer (2026-12-14)

**Symptom.** Partner Center *Health* for 1.2.0 (30 days to 14.12): about 1.85% of sessions crashed and as many hung. There were 11 hits on 7 devices, mostly Windows 10 (5 on build 19044, 1 on 18363, 1 on 19045, plus 1 on Windows 11 22000). Every one was *Uncategorized* with no stack, so the cause could not be found.

**Cause of the missing stack.** An exception thrown on the UI thread inside a DispatcherQueue callback never reaches `Application.UnhandledException` or `AppDomain.UnhandledException`. Callbacks include async void continuations, `TryEnqueue` lambdas and timer ticks. `CoreMessagingXP.dll` fails fast with `0xC000027B` (stowed exception), so Windows Error Reporting records a native crash in that DLL. This was checked on 14.12 with `WINMD_TEST_CRASH=timer`, before the guards were added.

**Fix.**
- **What is logged.** `Services/CrashLog.cs` writes `crash-*.txt` to `%LOCALAPPDATA%\WinMD\logs`, or to the package's `LocalFolder\logs` in the Store build. A report contains:
  - the app version, whether it is the Store package, the Windows build and architecture, the .NET and WebView2 versions;
  - the exception chain with HResult and stack.
- **Redaction.** Paths in exception messages are replaced with `<path>`; document text is never written.
- **Where exceptions are caught.**
  - UI-thread callbacks: the UI `SynchronizationContext` is wrapped (`LoggingSynchronizationContext`). `TryEnqueue` and the editor timer go through `CrashGuard.Run`, which logs and then rethrows, so behaviour stays as before. In practice an exception from a timer tick still ends the process, while one from an async void continuation left WinUI running (seen on 14.12 in both the unpackaged and the packaged build). The session marker is therefore never deleted on an exception, only on a normal close.
  - The XAML, AppDomain and unobserved-task handlers are also attached.
- **Native crashes and hangs.** These reach no .NET handler. They are detected by `session.txt`, which records the startup stage and is deleted on a normal close; if it is still there on the next start, an `unexpected-exit-*` report records the last stage.
- **When the user is told.** Only exception reports and failures during startup are announced on the next start, in a dialog with *Open folder* / *Report on GitHub*. An exit while fully running may be a Windows shutdown with the app open, so it stays in the folder only.
- **Nothing is sent.** At most 3 reports per run and 10 in total are kept. The PRIVACY policy and Help were updated.
- **Testing.** The environment variable `WINMD_TEST_CRASH=async|timer|native` throws (or fails fast) two seconds after start.

**Checked** on Windows 11 26300, Debug x64, unpackaged, and as a packaged (MSIX) Release build registered under a test identity (`toevi.WinMD.CrashTest`, next to the Store install):
- `async` and `timer` each produce a report with the full stack, and the test path is redacted;
- `native` leaves the marker, and the next start writes `unexpected-exit-running`;
- the dialog appears after the crash.
- the packaged build writes to `%LOCALAPPDATA%\Packages\<family>\LocalState\logs` and reports `store package: yes`;
- after an async error the app keeps running and the session marker stays, so a later exit is still detected.

**Not checked:**
- Windows 10, which is not tested (owner's decision);
- a real native crash or hang outside the test variable.

**Rejected.**
- Sending reports automatically (App Center, a custom endpoint). It goes against the privacy policy ("no telemetry"), and the owner decided nothing is sent without the user.
- Marking UI exceptions as handled and letting the app continue: the editor state after an unknown error is not trustworthy and could save a damaged document.

**Follow-up, 2026-12-21: sending a report is one click.** Partner Center to about 20.12 showed 24 crashes on 9 devices, yet no report reached GitHub. The old dialog had *Open folder* and an empty *Report on GitHub* form, so the user needed a GitHub account and had to find and attach the file. Most Store users have no GitHub account.
- The dialog now has **Send by email** (default) and **Report on GitHub**; *Open the reports folder* is a link in the text.
- *Send by email* opens a `mailto:` to `toevi@tmfgroup.dev`, the address already public on tmfgroup.dev, with the report in the body, cut to 1400 characters because some mail clients drop longer links. Then a short note gives the address and says the report is in the clipboard. `LaunchUriAsync` reports success even when the mail app opens without a draft: the new Outlook on the owner's PC showed only "Update to keep using Outlook".
- *Report on GitHub* opens `issues/new` with the title and the report in a code block, up to 5000 characters.
- Both copy the full report to the clipboard. Nothing is sent by WinMD itself, so the "no telemetry" rule stands; PRIVACY.md says where an emailed report goes.
- The report header now reads "saved on this computer; sent only if you choose to".
- **Checked** on Windows 11 26300, Debug x64, with `WINMD_TEST_CRASH=timer` and UI Automation clicks: the dialog, the note after *Send by email*, and the GitHub form filled in with the title and the report.
- **Not checked:** the email draft itself (the owner's mail app needs an update) and the Store (MSIX) build.
- **Rejected:** a voluntary anonymous upload to our own server. It needs a server and a change to the "no telemetry" policy, and email works without both.

**Rating request, 2026-12-21 (Store build only).** About 700 Store installs and no rating: the Store never asks by itself. `Services/RatePrompt.cs` asks once, 3 seconds after a start, from the 5th start and at least 3 days after the first. *Rate WinMD* opens `ms-windows-store://review/?ProductId=9P8C7S5SD3VP`, *Later* asks again after 10 more starts (at most 2 asks), *No thanks* never asks again. It never shows on a start that shows the crash dialog. State is in `rating.json` next to `settings.json`; nothing is sent. The GitHub/winget build does not ask, because the Store accepts reviews only from people who got the app there. `WINMD_TEST_RATE=1` shows it at once for a test.
- **Checked** on Windows 11 26300, Debug x64 with `WINMD_TEST_RATE=1`: the dialog, and *Rate WinMD* opening the Store's review form for WinMD.
- **Not checked:** the launch and day counting in the Store build (it needs 5 starts over 3 days).

### Line breaks: lone CR on save, false "unsaved changes" (2026-12-07)

**Symptom.** Typing in the find box marked an untouched document as changed (`●` in the title, *Unsaved changes*). Worse, after any edit the saved file had lone `\r` line breaks, which GitHub, git and most editors outside Windows show as one long line.

**Cause.** The WinUI `TextBox` stores every line break as a single `\r`. The ViewModel received the text from the TextBox as is (`\r`) after an edit, but held the file content (`\n` or `\r\n`) after opening, so the two never compared equal and the file was written with whatever the TextBox had. Every selection request (find, formatting) also reset `TextBox.Text` because of the same mismatch.

**Fix.** The ViewModel keeps text in LF only (`EditorViewModel.ToLf`). `\r` and `\n` map one-for-one, so caret and find offsets stay the same in the view and the ViewModel. The line-break style of the opened file (LF or CRLF) is remembered and restored on save and on *Share as Markdown*; new documents are saved with LF. Checked on an LF and a CRLF file: find leaves both clean, edit + save keeps their style with no lone CR.

**Rejected.** Writing CRLF for every file: it would rewrite all line breaks of LF files (typical for Markdown in git repositories) on the first save.
