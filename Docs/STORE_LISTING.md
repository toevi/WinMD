# WinMD: Microsoft Store texts and settings (DRAFT, 2026-12-07)

Waiting for the owner's approval. Texts can be pasted into Partner Center as they are. Field limits in brackets.
Product: WinMD, Store ID 9P8C7S5SD3VP, identity `toevi.WinMD`. Packages: `build-msix.ps1` -> `installer\msix\`.

## Submission settings

- **Pricing:** free, all 240 markets, public, discoverable, release as soon as possible.
- **Category:** Productivity.
- **Privacy:** "Yes, my product uses personal information" (forced by Partner Center: with `runFullTrust` the answer
  "No" switches back to "Yes" on save, checked 2026-12-08 in submission 2; WinMD collects no personal data, as
  PRIVACY.md says); privacy policy URL (required because of `runFullTrust`):
  https://github.com/toevi/WinMD/blob/master/PRIVACY.md
- **Website:** https://github.com/toevi/WinMD - **Support:** https://github.com/toevi/WinMD/issues
- **Declarations:** none ticked except "Customers can install this product to alternate drives".
- **System requirements:** Keyboard and mouse recommended; nothing minimum.
- **Age rating (IARC):** utility app; no violence, sex, drugs, gambling, user interaction, location sharing,
  purchases. Expected result: 3+ / PEGI 3 / Everyone.
- **Packages:** `WinMD_<ver>_x64.msix` only (not the `Dependencies\` folder).
- **Notes for certification:** "WinMD is a Markdown editor. No account or test data is needed. Open any .md file
  (File > Open, double-click in Explorer, or drag it onto the window). About > Create desktop shortcut creates a
  shortcut to the winmd.exe app execution alias, so .md files can be dropped onto it."

## Store listing: English (United States)

**Product name:** `WinMD`

**Short description** (up to 270 characters):

> A fast, lightweight Markdown editor and viewer for Windows. Write with a formatting toolbar, see a GitHub-style preview in light or dark theme, find and replace, export to PDF or HTML. Free and open source: no ads, no account, no purchases.

**Description** (up to 10 000 characters):

> WinMD is a simple, fast Markdown editor and viewer for Windows. Open a README, notes or documentation and see exactly how it will look, or write a new document with a formatting toolbar and switch to the formatted preview in one keystroke.
>
> WRITE AND READ
> • Editor with a formatting toolbar: bold, italic, headings, lists, links and code
> • Preview in a clean GitHub-style layout, with a table of contents, in a light or dark theme
> • Switch between the editor and the preview with Ctrl+E
> • Undo and redo that treat a burst of typing as one step
>
> FIND, REPLACE, EXPORT
> • Find and replace in the editor
> • Find in the formatted preview
> • Export to PDF with the same look as the preview, or to HTML
> • Share as a Markdown file or a PDF through the Windows share window
>
> OPENS YOUR FILES THE WAY YOU EXPECT
> • Double-click a .md file in File Explorer to open it in WinMD
> • Drag a .md, .markdown or .txt file onto the window
> • A desktop shortcut you can drop files onto, made from About in one click
>
> KEYBOARD FRIENDLY
> Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+P (PDF), Ctrl+B, Ctrl+I, Ctrl+E, Ctrl+F, Ctrl+H, F3 and Shift+F3. Press F1 for a cheat sheet of Markdown syntax with live examples.
>
> PRIVATE
> WinMD works without the internet. No account, no ads, nothing is collected or sent. Your documents stay where you save them.
>
> GOOD TO KNOW
> • Windows 10 (version 2004) or later, Windows 11 (x64).
> • Images with a web address in your document are loaded from their server by the preview, like in a web browser.
> • WinMD is free and open source under the MIT license: https://github.com/toevi/WinMD. There is no paid version, no in-app purchases and no donations. Bug reports and ideas: GitHub Issues (a hobby project, no guaranteed support).

**Product features** (up to 20, each up to 200 characters):

> Formatting toolbar for bold, italic, headings, lists, links and code
> GitHub-style preview with a table of contents, light and dark theme
> Find and replace in the editor, find in the preview
> Export to PDF and HTML
> Opens .md files from File Explorer and by drag and drop
> Markdown cheat sheet with live examples (F1)
> Works offline, without ads or an account
> Free and open source (MIT), no purchases or donations

**Search terms** (up to 7, each up to 40 characters, 21 words in total):

> markdown; markdown editor; md viewer; readme editor; markdown preview; md to pdf; text editor

**Copyright** (up to 200): `© 2026 Tomasz Masłowski` (confirmed by the owner)

**What's new:** leave empty for the first version.

**Screenshot captions** (up to 200 characters):

Files: `Store\screenshots\` (`tools\make_screenshots.ps1`).

1. `1-editor.png`: `Write Markdown with a formatting toolbar`
2. `2-preview.png`: `GitHub-style preview with a table of contents`
3. `3-dark.png`: `Dark theme`
4. `4-find.png`: `Find and replace`

**runFullTrust justification** (Submission options > Restricted capabilities, max 500 characters - the source link below was cut off):

**Publishing:** first submission sent 2026-12-07 with "Don't publish until I select Publish now" (owner tests first). Live in the Store as of 2026-12-08: https://apps.microsoft.com/detail/9P8C7S5SD3VP

**Automatic publishing (from the next update):** the hold is a per-submission setting, and a new submission copies it
from the previous one (1.2.0 still needed a manual "Publish now"). In the next update open Submission options >
Publishing hold options, select "Publish this submission as soon as it passes certification", Save, then submit.

**Search (2026-12-09):** two days after going live WinMD was still missing from Store search and from the
publisher page (the product page and winget `msstore` by ID worked; Partner Center settings were public and
discoverable). Submission 3 was sent on 2026-12-09 with the same package 1.2.0.0 and one listing change
("Developed by: toevi"), on manual publish hold, to get the listing re-processed. Version parity with winget kept.
Later submissions inherit it.

> WinMD is a desktop Markdown editor built with WinUI 3 and the Windows App SDK (packaged desktop app, MSIX). runFullTrust is the standard capability for packaged Win32/WinUI 3 desktop apps; the Visual Studio template adds it and the app cannot start without it. It is used only to run the desktop app itself: open and save the .md files the user chooses, render the preview in WebView2, and export to PDF and HTML. The app installs no services or drivers, makes no system changes and collects no data. Source code: https://github.com/toevi/WinMD
