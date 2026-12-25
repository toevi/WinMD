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

## Store listing: What's new in 1.2.5 (up to 1500 characters, every language)

Paste into each language's **What's new in this version**.

**English (United States):**

> Replace fixed: after Replace all, or Replace on the last match, the editor now shows the new text at once; before, typing another letter could undo the replacement. Replace all also works when matches overlap, such as -- in ---. From the previous update: if WinMD stops because of an error, the next start offers to send a short report by email or on GitHub; nothing is sent until you send it yourself.

## Additional Store listing languages (from 1.2.3, owner's decision 2026-12-10)

Partner Center > the submission > Store listings > **Add/remove languages**: add Polish (pl-PL), Spanish (es-ES), German (de-DE), French (fr-FR), Portuguese (Brazil) (pt-BR) and Italian (it-IT). No Russian (owner). The package is English-only, so each language uses the same screenshots (`Store\screenshots\`, the English captions can stay) and the copyright `© 2026 Tomasz Masłowski`. Each text says the app itself is in English. Lengths checked: short description ≤ 270, features ≤ 200, 7 search terms ≤ 40 characters and ≤ 21 words.

**Found 2026-12-25:** the 1.2.3 and 1.2.4 submissions went out with English only; these six languages were first added in the 1.2.5 submission (submission 9). In each language also set **Developed by** `toevi` as in English. Partner Center keeps a keyword only after focus leaves the Keywords box (Tab or a click elsewhere) before **Save**; saved straight from the box, the keywords are dropped without a warning. Check after saving by opening the language again.

### Polski (pl-PL)

**Product name:** `WinMD`

**Short description:**

> Szybki, lekki edytor i przeglądarka Markdown dla Windows. Pisz z paskiem formatowania, oglądaj podgląd w stylu GitHuba w jasnym lub ciemnym motywie, szukaj i zamieniaj, eksportuj do PDF lub HTML. Darmowy i otwarty: bez reklam, konta i zakupów.

**Description:**

> WinMD to prosty, szybki edytor i przeglądarka Markdown dla Windows. Otwórz README, notatki lub dokumentację i zobacz dokładnie, jak będą wyglądać, albo napisz nowy dokument z paskiem formatowania i jednym skrótem przełącz się na sformatowany podgląd.
>
> PISANIE I CZYTANIE
> • Edytor z paskiem formatowania: pogrubienie, kursywa, nagłówki, listy, linki i kod
> • Podgląd w przejrzystym układzie w stylu GitHuba, ze spisem treści, w jasnym lub ciemnym motywie
> • Przełączanie między edytorem a podglądem skrótem Ctrl+E
> • Cofanie i ponawianie, które traktuje serię pisania jako jeden krok
>
> SZUKANIE, ZAMIANA, EKSPORT
> • Szukanie i zamiana w edytorze
> • Szukanie w sformatowanym podglądzie
> • Eksport do PDF, który wygląda jak podgląd, albo do HTML
> • Udostępnianie jako plik Markdown lub PDF przez okno udostępniania Windows
>
> OTWIERA PLIKI TAK, JAK SIĘ SPODZIEWASZ
> • Dwuklik na pliku .md w Eksploratorze otwiera go w WinMD
> • Przeciągnij plik .md, .markdown lub .txt na okno
> • Skrót na pulpicie, na który można upuszczać pliki, tworzony jednym kliknięciem w oknie „O programie”
>
> WYGODNY Z KLAWIATURY
> Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+P (PDF), Ctrl+B, Ctrl+I, Ctrl+E, Ctrl+F, Ctrl+H, F3 i Shift+F3. F1 otwiera ściągę ze składnią Markdown i przykładami na żywo.
>
> PRYWATNY
> WinMD działa bez internetu. Bez konta, bez reklam, nic nie jest zbierane ani wysyłane. Twoje dokumenty zostają tam, gdzie je zapiszesz.
>
> DOBRZE WIEDZIEĆ
> • Windows 10 (wersja 2004) lub nowszy, Windows 11 (x64).
> • Aplikacja jest po angielsku.
> • Obrazy z adresem internetowym w dokumencie podgląd pobiera z ich serwera, tak jak przeglądarka.
> • WinMD jest darmowy i otwarty na licencji MIT: https://github.com/toevi/WinMD. Nie ma wersji płatnej, zakupów w aplikacji ani darowizn. Błędy i pomysły: GitHub Issues (projekt hobbystyczny, bez gwarantowanego wsparcia).

**Product features:**

> Pasek formatowania: pogrubienie, kursywa, nagłówki, listy, linki i kod
> Podgląd w stylu GitHuba ze spisem treści, jasny i ciemny motyw
> Szukanie i zamiana w edytorze, szukanie w podglądzie
> Eksport do PDF i HTML
> Otwiera pliki .md z Eksploratora i przez przeciągnięcie
> Ściąga ze składnią Markdown z przykładami na żywo (F1)
> Działa offline, bez reklam i konta
> Darmowy i otwarty (MIT), bez zakupów i darowizn

**Search terms:**

> markdown; edytor markdown; przeglądarka md; edytor readme; podgląd markdown; md do pdf; edytor tekstu

**What's new in this version:**

> Poprawiona zamiana tekstu: po Replace all albo po Replace na ostatnim trafieniu edytor od razu pokazuje nowy tekst; wcześniej dopisanie kolejnej litery mogło cofnąć zamianę. Replace all działa też, gdy trafienia na siebie nachodzą, np. -- w ---. Z poprzedniej aktualizacji: jeśli WinMD zatrzyma się z powodu błędu, przy następnym uruchomieniu zaproponuje wysłanie krótkiego raportu e-mailem albo przez GitHub; nic nie jest wysyłane, dopóki sam tego nie wyślesz.

### Español (es-ES)

**Product name:** `WinMD`

**Short description:**

> Editor y visor de Markdown rápido y ligero para Windows. Escribe con una barra de formato, consulta una vista previa al estilo de GitHub en tema claro u oscuro, busca y reemplaza, exporta a PDF o HTML. Gratis y de código abierto: sin anuncios, cuenta ni compras.

**Description:**

> WinMD es un editor y visor de Markdown sencillo y rápido para Windows. Abre un README, tus notas o documentación y mira exactamente cómo se verán, o escribe un documento nuevo con una barra de formato y pasa a la vista previa con un solo atajo.
>
> ESCRIBIR Y LEER
> • Editor con barra de formato: negrita, cursiva, encabezados, listas, enlaces y código
> • Vista previa limpia al estilo de GitHub, con índice de contenidos, en tema claro u oscuro
> • Cambia entre el editor y la vista previa con Ctrl+E
> • Deshacer y rehacer que tratan una racha de escritura como un solo paso
>
> BUSCAR, REEMPLAZAR, EXPORTAR
> • Buscar y reemplazar en el editor
> • Buscar en la vista previa con formato
> • Exportar a PDF con el mismo aspecto que la vista previa, o a HTML
> • Compartir como archivo Markdown o PDF desde la ventana de compartir de Windows
>
> ABRE TUS ARCHIVOS COMO ESPERAS
> • Doble clic en un archivo .md en el Explorador de archivos para abrirlo en WinMD
> • Arrastra un archivo .md, .markdown o .txt a la ventana
> • Un acceso directo en el escritorio sobre el que soltar archivos, creado con un clic desde «About»
>
> CÓMODO CON EL TECLADO
> Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+P (PDF), Ctrl+B, Ctrl+I, Ctrl+E, Ctrl+F, Ctrl+H, F3 y Mayús+F3. F1 abre una chuleta de sintaxis Markdown con ejemplos en vivo.
>
> PRIVADO
> WinMD funciona sin internet. Sin cuenta, sin anuncios, no se recopila ni se envía nada. Tus documentos se quedan donde los guardes.
>
> CONVIENE SABER
> • Windows 10 (versión 2004) o posterior, Windows 11 (x64).
> • La aplicación está en inglés.
> • Las imágenes con dirección web en tu documento se cargan desde su servidor en la vista previa, como en un navegador.
> • WinMD es gratis y de código abierto con licencia MIT: https://github.com/toevi/WinMD. No hay versión de pago, compras dentro de la aplicación ni donaciones. Errores e ideas: GitHub Issues (proyecto personal, sin soporte garantizado).

**Product features:**

> Barra de formato: negrita, cursiva, encabezados, listas, enlaces y código
> Vista previa al estilo de GitHub con índice, tema claro y oscuro
> Buscar y reemplazar en el editor, buscar en la vista previa
> Exportar a PDF y HTML
> Abre archivos .md desde el Explorador y arrastrándolos
> Chuleta de sintaxis Markdown con ejemplos en vivo (F1)
> Funciona sin conexión, sin anuncios ni cuenta
> Gratis y de código abierto (MIT), sin compras ni donaciones

**Search terms:**

> markdown; editor markdown; visor md; editor readme; vista previa markdown; md a pdf; editor de texto

**What's new in this version:**

> Reemplazo corregido: después de Replace all, o de Replace en el último resultado, el editor muestra enseguida el texto nuevo; antes, escribir otra letra podía deshacer el reemplazo. Replace all también funciona cuando los resultados se solapan, como -- en ---. De la actualización anterior: si WinMD se detiene por un error, al volver a abrirlo ofrece enviar un breve informe por correo o en GitHub; no se envía nada hasta que tú lo envíes.

### Deutsch (de-DE)

**Product name:** `WinMD`

**Short description:**

> Schneller, schlanker Markdown-Editor und -Viewer für Windows. Schreiben mit Formatierungsleiste, Vorschau im GitHub-Stil mit hellem oder dunklem Design, Suchen und Ersetzen, Export nach PDF oder HTML. Kostenlos und Open Source: keine Werbung, kein Konto, keine Käufe.

**Description:**

> WinMD ist ein einfacher, schneller Markdown-Editor und -Viewer für Windows. Öffne ein README, Notizen oder eine Dokumentation und sieh genau, wie sie aussehen, oder schreibe ein neues Dokument mit der Formatierungsleiste und wechsle mit einem Tastendruck zur formatierten Vorschau.
>
> SCHREIBEN UND LESEN
> • Editor mit Formatierungsleiste: fett, kursiv, Überschriften, Listen, Links und Code
> • Vorschau in einem klaren Layout im GitHub-Stil, mit Inhaltsverzeichnis, in hellem oder dunklem Design
> • Mit Strg+E zwischen Editor und Vorschau wechseln
> • Rückgängig und Wiederholen fassen eine Tippfolge zu einem Schritt zusammen
>
> SUCHEN, ERSETZEN, EXPORTIEREN
> • Suchen und Ersetzen im Editor
> • Suchen in der formatierten Vorschau
> • Export nach PDF im Aussehen der Vorschau oder nach HTML
> • Teilen als Markdown-Datei oder PDF über das Windows-Teilen-Fenster
>
> ÖFFNET DATEIEN WIE ERWARTET
> • Doppelklick auf eine .md-Datei im Datei-Explorer öffnet sie in WinMD
> • Eine .md-, .markdown- oder .txt-Datei auf das Fenster ziehen
> • Eine Desktopverknüpfung, auf die man Dateien ziehen kann, mit einem Klick unter „About“ erstellt
>
> TASTATURFREUNDLICH
> Strg+N, Strg+O, Strg+S, Strg+P (PDF), Strg+B, Strg+I, Strg+E, Strg+F, Strg+H, F3 und Umschalt+F3. F1 öffnet einen Spickzettel zur Markdown-Syntax mit Live-Beispielen.
>
> PRIVAT
> WinMD funktioniert ohne Internet. Kein Konto, keine Werbung, nichts wird gesammelt oder gesendet. Deine Dokumente bleiben dort, wo du sie speicherst.
>
> GUT ZU WISSEN
> • Windows 10 (Version 2004) oder neuer, Windows 11 (x64).
> • Die App ist auf Englisch.
> • Bilder mit Webadresse im Dokument lädt die Vorschau von ihrem Server, wie ein Webbrowser.
> • WinMD ist kostenlos und Open Source unter der MIT-Lizenz: https://github.com/toevi/WinMD. Es gibt keine Bezahlversion, keine In-App-Käufe und keine Spenden. Fehler und Ideen: GitHub Issues (Hobbyprojekt, kein garantierter Support).

**Product features:**

> Formatierungsleiste für fett, kursiv, Überschriften, Listen, Links und Code
> Vorschau im GitHub-Stil mit Inhaltsverzeichnis, helles und dunkles Design
> Suchen und Ersetzen im Editor, Suchen in der Vorschau
> Export nach PDF und HTML
> Öffnet .md-Dateien aus dem Datei-Explorer und per Drag & Drop
> Markdown-Spickzettel mit Live-Beispielen (F1)
> Funktioniert offline, ohne Werbung und Konto
> Kostenlos und Open Source (MIT), ohne Käufe oder Spenden

**Search terms:**

> markdown; markdown editor; md viewer; readme editor; markdown vorschau; md zu pdf; texteditor

**What's new in this version:**

> Ersetzen korrigiert: Nach Replace all oder nach Replace beim letzten Treffer zeigt der Editor sofort den neuen Text; vorher konnte der nächste getippte Buchstabe die Ersetzung rückgängig machen. Replace all funktioniert auch bei überlappenden Treffern, etwa -- in ---. Aus dem vorigen Update: Stoppt WinMD wegen eines Fehlers, bietet es beim nächsten Start an, einen kurzen Bericht per E-Mail oder über GitHub zu senden; es wird nichts gesendet, bis Sie es selbst senden.

### Français (fr-FR)

**Product name:** `WinMD`

**Short description:**

> Éditeur et visionneuse Markdown rapide et léger pour Windows. Écrivez avec une barre de mise en forme, voyez un aperçu façon GitHub en thème clair ou sombre, recherchez et remplacez, exportez en PDF ou HTML. Gratuit et open source : sans pub, compte ni achat.

**Description:**

> WinMD est un éditeur et une visionneuse Markdown simples et rapides pour Windows. Ouvrez un README, des notes ou une documentation et voyez exactement leur rendu, ou rédigez un nouveau document avec la barre de mise en forme et passez à l'aperçu mis en forme d'un seul raccourci.
>
> ÉCRIRE ET LIRE
> • Éditeur avec barre de mise en forme : gras, italique, titres, listes, liens et code
> • Aperçu clair façon GitHub, avec table des matières, en thème clair ou sombre
> • Passez de l'éditeur à l'aperçu avec Ctrl+E
> • Annuler et rétablir regroupent une série de frappes en une seule étape
>
> RECHERCHER, REMPLACER, EXPORTER
> • Rechercher et remplacer dans l'éditeur
> • Rechercher dans l'aperçu mis en forme
> • Exporter en PDF avec le même rendu que l'aperçu, ou en HTML
> • Partager en fichier Markdown ou PDF via la fenêtre de partage de Windows
>
> OUVRE VOS FICHIERS COMME PRÉVU
> • Double-cliquez sur un fichier .md dans l'Explorateur de fichiers pour l'ouvrir dans WinMD
> • Faites glisser un fichier .md, .markdown ou .txt sur la fenêtre
> • Un raccourci sur le Bureau sur lequel déposer des fichiers, créé en un clic depuis « About »
>
> PRATIQUE AU CLAVIER
> Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+P (PDF), Ctrl+B, Ctrl+I, Ctrl+E, Ctrl+F, Ctrl+H, F3 et Maj+F3. F1 ouvre un aide-mémoire de la syntaxe Markdown avec des exemples en direct.
>
> PRIVÉ
> WinMD fonctionne sans internet. Pas de compte, pas de pub, rien n'est collecté ni envoyé. Vos documents restent là où vous les enregistrez.
>
> BON À SAVOIR
> • Windows 10 (version 2004) ou ultérieur, Windows 11 (x64).
> • L'application est en anglais.
> • Les images avec une adresse web dans votre document sont chargées depuis leur serveur par l'aperçu, comme dans un navigateur.
> • WinMD est gratuit et open source sous licence MIT : https://github.com/toevi/WinMD. Pas de version payante, d'achats intégrés ni de dons. Bugs et idées : GitHub Issues (projet personnel, sans support garanti).

**Product features:**

> Barre de mise en forme : gras, italique, titres, listes, liens et code
> Aperçu façon GitHub avec table des matières, thème clair et sombre
> Rechercher et remplacer dans l'éditeur, rechercher dans l'aperçu
> Export en PDF et HTML
> Ouvre les fichiers .md depuis l'Explorateur et par glisser-déposer
> Aide-mémoire Markdown avec exemples en direct (F1)
> Fonctionne hors ligne, sans pub ni compte
> Gratuit et open source (MIT), sans achats ni dons

**Search terms:**

> markdown; éditeur markdown; visionneuse md; éditeur readme; aperçu markdown; md en pdf; éditeur de texte

**What's new in this version:**

> Remplacement corrigé : après Replace all, ou Replace sur le dernier résultat, l'éditeur affiche aussitôt le nouveau texte ; auparavant, taper une lettre de plus pouvait annuler le remplacement. Replace all fonctionne aussi quand les résultats se chevauchent, comme -- dans ---. De la mise à jour précédente : si WinMD s'arrête à cause d'une erreur, au prochain démarrage il propose d'envoyer un court rapport par e-mail ou sur GitHub ; rien n'est envoyé tant que vous ne l'envoyez pas vous-même.

### Português (Brasil) (pt-BR)

**Product name:** `WinMD`

**Short description:**

> Editor e visualizador de Markdown rápido e leve para Windows. Escreva com uma barra de formatação, veja uma prévia no estilo do GitHub em tema claro ou escuro, localize e substitua, exporte para PDF ou HTML. Grátis e de código aberto: sem anúncios, conta ou compras.

**Description:**

> WinMD é um editor e visualizador de Markdown simples e rápido para Windows. Abra um README, anotações ou documentação e veja exatamente como vão ficar, ou escreva um documento novo com a barra de formatação e mude para a prévia formatada com um único atalho.
>
> ESCREVER E LER
> • Editor com barra de formatação: negrito, itálico, títulos, listas, links e código
> • Prévia limpa no estilo do GitHub, com sumário, em tema claro ou escuro
> • Alterne entre o editor e a prévia com Ctrl+E
> • Desfazer e refazer tratam uma sequência de digitação como um único passo
>
> LOCALIZAR, SUBSTITUIR, EXPORTAR
> • Localizar e substituir no editor
> • Localizar na prévia formatada
> • Exportar para PDF com a mesma aparência da prévia, ou para HTML
> • Compartilhar como arquivo Markdown ou PDF pela janela de compartilhamento do Windows
>
> ABRE SEUS ARQUIVOS COMO VOCÊ ESPERA
> • Clique duas vezes em um arquivo .md no Explorador de Arquivos para abri-lo no WinMD
> • Arraste um arquivo .md, .markdown ou .txt para a janela
> • Um atalho na área de trabalho onde você pode soltar arquivos, criado com um clique em "About"
>
> PRÁTICO NO TECLADO
> Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+P (PDF), Ctrl+B, Ctrl+I, Ctrl+E, Ctrl+F, Ctrl+H, F3 e Shift+F3. F1 abre um guia rápido da sintaxe Markdown com exemplos ao vivo.
>
> PRIVADO
> O WinMD funciona sem internet. Sem conta, sem anúncios, nada é coletado ou enviado. Seus documentos ficam onde você os salvar.
>
> BOM SABER
> • Windows 10 (versão 2004) ou posterior, Windows 11 (x64).
> • O aplicativo está em inglês.
> • Imagens com endereço da web no seu documento são carregadas do servidor delas pela prévia, como em um navegador.
> • O WinMD é grátis e de código aberto sob a licença MIT: https://github.com/toevi/WinMD. Não há versão paga, compras no aplicativo nem doações. Erros e ideias: GitHub Issues (projeto pessoal, sem suporte garantido).

**Product features:**

> Barra de formatação: negrito, itálico, títulos, listas, links e código
> Prévia no estilo do GitHub com sumário, tema claro e escuro
> Localizar e substituir no editor, localizar na prévia
> Exportar para PDF e HTML
> Abre arquivos .md pelo Explorador e arrastando e soltando
> Guia rápido de Markdown com exemplos ao vivo (F1)
> Funciona offline, sem anúncios nem conta
> Grátis e de código aberto (MIT), sem compras nem doações

**Search terms:**

> markdown; editor markdown; visualizador md; editor readme; prévia markdown; md para pdf; editor de texto

**What's new in this version:**

> Substituição corrigida: depois de Replace all, ou de Replace no último resultado, o editor mostra o novo texto imediatamente; antes, digitar mais uma letra podia desfazer a substituição. Replace all também funciona quando os resultados se sobrepõem, como -- em ---. Da atualização anterior: se o WinMD parar por causa de um erro, na próxima abertura ele oferece enviar um breve relatório por e-mail ou pelo GitHub; nada é enviado até você mesmo enviar.

### Italiano (it-IT)

**Product name:** `WinMD`

**Short description:**

> Editor e visualizzatore Markdown veloce e leggero per Windows. Scrivi con una barra di formattazione, guarda un'anteprima in stile GitHub con tema chiaro o scuro, trova e sostituisci, esporta in PDF o HTML. Gratuito e open source: niente pubblicità, account o acquisti.

**Description:**

> WinMD è un editor e visualizzatore Markdown semplice e veloce per Windows. Apri un README, appunti o documentazione e guarda esattamente come appariranno, oppure scrivi un nuovo documento con la barra di formattazione e passa all'anteprima formattata con una sola scorciatoia.
>
> SCRIVERE E LEGGERE
> • Editor con barra di formattazione: grassetto, corsivo, titoli, elenchi, link e codice
> • Anteprima pulita in stile GitHub, con indice, in tema chiaro o scuro
> • Passa dall'editor all'anteprima con Ctrl+E
> • Annulla e ripeti trattano una serie di battute come un unico passo
>
> TROVA, SOSTITUISCI, ESPORTA
> • Trova e sostituisci nell'editor
> • Trova nell'anteprima formattata
> • Esporta in PDF con lo stesso aspetto dell'anteprima, oppure in HTML
> • Condividi come file Markdown o PDF tramite la finestra di condivisione di Windows
>
> APRE I TUOI FILE COME TI ASPETTI
> • Doppio clic su un file .md in Esplora file per aprirlo in WinMD
> • Trascina un file .md, .markdown o .txt sulla finestra
> • Un collegamento sul desktop su cui rilasciare i file, creato con un clic da «About»
>
> COMODO DA TASTIERA
> Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+P (PDF), Ctrl+B, Ctrl+I, Ctrl+E, Ctrl+F, Ctrl+H, F3 e Maiusc+F3. F1 apre un promemoria della sintassi Markdown con esempi dal vivo.
>
> PRIVATO
> WinMD funziona senza internet. Nessun account, nessuna pubblicità, non viene raccolto né inviato nulla. I tuoi documenti restano dove li salvi.
>
> BUONO A SAPERSI
> • Windows 10 (versione 2004) o successivo, Windows 11 (x64).
> • L'app è in inglese.
> • Le immagini con un indirizzo web nel documento vengono caricate dal loro server dall'anteprima, come in un browser.
> • WinMD è gratuito e open source con licenza MIT: https://github.com/toevi/WinMD. Non esistono versione a pagamento, acquisti in-app né donazioni. Bug e idee: GitHub Issues (progetto amatoriale, senza supporto garantito).

**Product features:**

> Barra di formattazione: grassetto, corsivo, titoli, elenchi, link e codice
> Anteprima in stile GitHub con indice, tema chiaro e scuro
> Trova e sostituisci nell'editor, trova nell'anteprima
> Esporta in PDF e HTML
> Apre i file .md da Esplora file e con trascinamento
> Promemoria Markdown con esempi dal vivo (F1)
> Funziona offline, senza pubblicità né account
> Gratuito e open source (MIT), senza acquisti né donazioni

**Search terms:**

> markdown; editor markdown; visualizzatore md; editor readme; anteprima markdown; da md a pdf; editor di testo

**What's new in this version:**

> Sostituzione corretta: dopo Replace all, o Replace sull'ultimo risultato, l'editor mostra subito il nuovo testo; prima, digitare un'altra lettera poteva annullare la sostituzione. Replace all funziona anche quando i risultati si sovrappongono, come -- in ---. Dall'aggiornamento precedente: se WinMD si ferma per un errore, all'avvio successivo propone di inviare un breve rapporto via e-mail o su GitHub; non viene inviato nulla finché non lo invii tu.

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
