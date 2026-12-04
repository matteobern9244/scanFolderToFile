# Changelog

Tutte le modifiche rilevanti di questo repository devono essere documentate in questo file.

Questo changelog segue il formato di [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) e usa versionamento semantico come riferimento operativo.

## [Unreleased]

## [2.0.0] - 2026-12-04

### Added

- Tema scuro predefinito all'avvio con switch runtime `Altro` › `Tema chiaro` nel menu nativo, palette centralizzata nei `ThemeDictionaries` (`Dark` + `Light`) in `App.axaml`, servizio `AppThemeService` fuori dal code-behind delle finestre e persistenza della scelta in `~/Documents/CONTENT/AppSettings.json` tramite `IAppPaths` e `JsonThemePreferenceStore` (fallback a `Dark` se il file manca o e' corrotto)
- `AGENTS.md` con regole operative del repository per agenti, workflow di modifica, test e policy pre-commit
- Coverage pass dedicata con nuovi test mirati file-per-file su `Core` e `App` per aumentare la copertura reale del codice moderno
- Test UI headless in `tests/ScanFolderToFile.App.Tests` per la finestra principale e le finestre dedicate del flusso macOS
- Servizio `FileOperationsService` nel core per:
  - copia file
  - spostamento file
  - riordino per estensione
- Nuova finestra `UtilitiesWindow` per eseguire le utility operative da macOS
- Nuova finestra `DuplicatesWindow` per consultare e aprire i duplicati trovati
- Nuovi test del core per le utility operative
- Nuova finestra `EditorWindow` per l'editing interno dei file testuali
- Nuova finestra `PrintPreviewWindow` per l'anteprima di stampa
- Servizio `MacPrintService` per l'invio alla stampante di default su macOS
- Nuovi test UI headless per editor interno e anteprima di stampa
- Script `scripts/create_macos_bundle.sh` per assemblare il bundle macOS
- Template `Info.plist` per il bundle `ScanFolderToFile.app`
- Nuovi test di parita' per:
  - semantica ZIP-only del `ScanService`
  - auto-apertura dell'editor TXT
  - fallback di `Apri file generato` verso lo ZIP
- Nuovi servizi di workflow:
  - `IRichTextEditorService`
  - `IPrintWorkflowService`
  - `IEditorWindowLauncher`

### Changed

- Rimossa `BKLG-011` dal backlog aperto (archiviata come obsoleta in `docs/implementations/BACKLOG-HISTORY.md`): la CI/CD su GitHub resta disattivata per scelta definitiva e il backlog aperto e' ora vuoto
- Chiusa `BKLG-001` riallineando `docs/implementations/bugs/toolchain-macos-reference/plan.md` allo stato post-`BKLG-002`/`BKLG-006` (`.NET 11 SDK` locale in `./.dotnet`, `net11.0`, rimozione definitiva di `Microsoft.macOS.dll`) e delegando la verifica CI remota (P4) a `BKLG-011` finche' la CI/CD resta disattivata
- Completata la verifica finale di `DuplicatesWindow` e `PrintPreviewWindow` per chiudere `BKLG-008`: aggiunto `TextWrapping="Wrap"` su riepilogo ed etichetta elemento in `DuplicatesWindow.axaml` (rimossa una riga `Auto` inutilizzata nella `Grid` radice) e aggiunti i test UI headless a dimensione minima in `tests/ScanFolderToFile.App.Tests/AppUiTests.cs`
- Toolchain moderna aggiornata a `.NET 11 SDK` (`11.0.100` in `global.json` con `rollForward: latestPatch`) e TFM `net11.0` nei quattro `.csproj` moderni, `AppBuild.DotnetChannel` (`11.0.x`), `start_scanfolder.command` e workflow moderni (`modern-ci.yml`, `modern-manual.yml`, mantenendo i trigger automatici disattivati), con `packages.lock.json` rigenerati e bundle `dist/ScanFolderToFile.app` validato su `net11.0` (chiusura P2, P7 e `BKLG-006`)
- `FluentAssertions` `8.2.0` sostituito con `AwesomeAssertions` `9.6.0` (licenza Apache-2.0) in `Directory.Packages.props`, nei progetti `ScanFolderToFile.Core.Tests` e `ScanFolderToFile.App.Tests` e negli `using` della suite moderna, con lockfile rigenerati (chiusura P3 di BKLG-006)
- `QuestPDF` aggiornato da `2024.12.1` a `2026.9.2` con lockfile rigenerati; verificata la licenza Community in `PdfExportService` e rafforzato il test PDF per controllare header `%PDF-` e trailer `%%EOF` (BKLG-006)
- `ScanFolderToFile.Core.Tests` migrato a xunit v3 (`xunit.v3` `3.2.2`, allineato ad `App.Tests`, con `TestContext.Current.CancellationToken` nelle chiamate annullabili), rimosso `xunit` `2.9.3` e aggiornato lo stack test (`Microsoft.NET.Test.Sdk` `18.12.0`, `xunit.runner.visualstudio` `4.0.1`, `coverlet.collector` `10.1.1`) con lockfile rigenerati; `FluentAssertions` resta a `8.2.0` in attesa di conferma sulla licenza (BKLG-006)
- Rimosso il bridge AppKit non funzionante (`AppKitWorkflowServices.cs`) e il riferimento a `Microsoft.macOS.dll` / `Microsoft.macOS.Runtime.osx.net10.0_26.5` (34,4 MB di DLL inutilizzata nel bundle): `AvaloniaRichTextEditorService` (`EditorWindow`) e `AvaloniaPrintWorkflowService` (`PrintPreviewWindow` + `MacPrintService`) sono ora i servizi primari
- Avalonia aggiornato da `11.3.9` a `12.1.6`: risolve il blocco del restore causato dalla vulnerabilita' nota di `Tmds.DBus.Protocol` `0.21.2` (GHSA-xrw6-gwf8-vvr9, NU1903); verificata assenza di pacchetti vulnerabili su `net11.0` e chiusa `BKLG-007`
- `ScanFolderToFile.App.Tests` migrato a xunit v3 (`xunit.v3` `3.2.2`, richiesto da `Avalonia.Headless.XUnit` 12) con `TestContext.Current.CancellationToken` nelle chiamate annullabili
- Il riferimento a `Microsoft.macOS.dll` non punta piu' a una cartella locale `.dotnet/packs` a versione fissa: il pacchetto `Microsoft.macOS.Runtime.osx.net10.0_26.5` `26.5.10318` viene scaricato dal restore tramite `Directory.Build.props`, senza workload `macos` (verificato in locale; esecuzione in CI ancora da fare)
- Aggiunti `CLAUDE.md` e il backlog del repository in `docs/implementations/`
- Date nel formato `dd/MM/yyyy`: inserimento e riepilogo dei filtri (suggerimento "Formato data: dd/MM/yyyy") e storico dei file creati (`dd/MM/yyyy HH:mm:ss`), sempre con la barra come separatore
- Layout delle finestre macOS: i testi dei pulsanti vanno a capo invece di essere tagliati, i pulsanti delle righe di azione occupano tutta la colonna, i nove pulsanti principali sono su una griglia 3x3, le colonne di etichette e pulsanti "Seleziona cartella..." / "SFOGLIA" si adattano al contenuto, la finestra Filtri si dimensiona sul contenuto
- Icona dell'app nel Dock ripristinata: Avalonia 12 non la ricava piu' da `Window.Icon`, quindi `MacDockIconService` la imposta all'avvio tramite il runtime Objective-C
- `scripts/create_macos_bundle.sh` genera `Deleket-Sleek-Xp-Basic-Files.icns` dall'icona legacy e `Info.plist` la usa come `CFBundleIconFile`
- CI disattivata su richiesta: `NetFramework.CI` disabilitato su GitHub e tolti i trigger automatici `push`/`pull_request` da `modern-ci.yml`, che resta avviabile a mano
- `README.md` riallineato allo stato reale: Avalonia 12, bridge AppKit non attivo, backlog, formato date, icona
- Formalizzata la policy operativa del repository: prima di ogni `commit` e `push` vanno aggiornati `README.md` e `CHANGELOG.md`, ed eseguito `dotnet format`
- Formalizzato in `AGENTS.md` il target di copertura desiderato: `100%` line e `100%` branch per il codice moderno
- `MacExternalLauncher` e `MacPrintService` sono ora testabili con un comando iniettabile per consentire test affidabili sui wrapper macOS
- Il README e' stato riallineato allo stato reale del repository dopo il completamento del Piano 2
- La UI macOS non e' piu' descritta come shell minima: il flusso principale e' ora implementato in `src/ScanFolderToFile.App`
- Il README e' stato riallineato anche al completamento del Piano 3 e alle nuove utility operative
- Il README e' stato riallineato al completamento del Piano 4
- La UI Avalonia e' stata ripulita con stili condivisi e allineamento coerente di pulsanti, card, campi e testi tra tutte le finestre
- Le pipeline moderne GitHub Actions ora pubblicano anche il bundle macOS self-contained come artifact
- Il README e' stato riallineato al completamento del Piano 5 e al nuovo flusso di packaging
- Il repository usa ora un solo file `.command`: `start_scanfolder.command` gestisce sia il launch sia il publish con `--publish`
- I workflow GitHub Actions moderni verificano ora la coverage sul report Cobertura aggregato invece che sul primo file trovato
- I workflow GitHub Actions moderni generano ora sia il report coverage completo sia il report code-only, e usano il report code-only per i gate CI
- Le soglie CI della coverage sono state riallineate al floor oggi verificato dalla suite moderna (`88%` line, `71%` branch sul report code-only)
- `ScanService` ora riallinea la semantica ZIP a Windows:
  - con `Creare Zip Cartella Scelta` attivo genera solo lo ZIP
  - non esegue export TXT/PDF/Markdown
  - non esegue duplicate check
  - scrive una sola entry di storico
- `MainWindow` ora riallinea il caso TXT a Windows:
  - dopo `GENERA FILE`, se il formato e' TXT, apre automaticamente l'editor
  - `Apri file generato` usa il fallback allo ZIP quando la run e' ZIP-only
- L'app macOS usa ora un bridge nativo AppKit come superficie primaria per editor e stampa, mantenendo le finestre Avalonia come fallback tecnico
- Il launcher e i workflow moderni non forzano piu' l'installazione del workload `macos`, evitando errori di permessi sulle macchine dove il progetto e' gia' compilabile
- `.gitignore` esclude ora esplicitamente i tool locali `.tools/` e i `TestResults` annidati generati dalle run di coverage
- Scansione, copia, spostamento, riordino e creazione ZIP condividono `SourceFileEnumeration` (`IgnoreInaccessible = true`, `AttributesToSkip = 0`), saltando le cartelle che macOS non permette di leggere (incluse cartelle protette da TCC) invece di fallire e ignorando `.DS_Store` come `desktop.ini`; verifica finale su cartella TCC reale completata e chiusa `BKLG-003`

### Fixed

- `App.Initialize` imposta ora `Application.Name` da `AppStrings.Ui.WindowTitle` ("Scan Folder To File") e registra un `NativeMenu` vuoto sull'applicazione, sostituendo "Avalonia Application" / "Hide Avalonia Application" e rimuovendo la voce predefinita "About Avalonia" dal menu applicazione macOS (BKLG-009)
- `FileOperationsService.ReorderByExtensionAsync` confronta ora il percorso target non suffissato con la sorgente tramite `PathsMatch` prima di chiamare `EnsureUniquePath`, lasciando al loro posto i file gia' nella cartella della propria estensione e riportandoli in `SkippedPaths` in parita' con il legacy Windows (BKLG-005)
- `ZipArchiveService.CreateZipAsync` scrive ora l'archivio in un file temporaneo fuori dalla cartella sorgente ed esclude il file di output (e l'intera cartella ZIP quando risiede dentro la sorgente), risolvendo l'`IOException` e l'inclusione ricorsiva quando la cartella di output si trova dentro la sorgente o coincide con essa (BKLG-004)

### Completed

- Chiuso il Piano 2 del porting macOS con:
  - `MainWindow` rifinita per il flusso principale
  - `FilterWindow` dedicata
  - `HistoryWindow` dedicata
  - menu desktop macOS
  - preview interna dei risultati
  - comandi di apertura file e cartelle coerenti con macOS
- Chiuso il Piano 3 del porting macOS con:
  - `copy/move` integrati nella UI
  - riordino per estensione
  - finestra duplicati dedicata
  - menu utility attivati per le funzioni del piano
- Chiuso il Piano 4 del porting macOS con:
  - editor interno operativo
  - anteprima di stampa interna
  - stampa verso la stampante di default
  - voci `Editor interno` e `Stampa` attivate nel menu
- Chiuso il Piano 5 del porting macOS con:
  - packaging `.app` self-contained
  - publish integrato nello script `.command` principale
  - bundle macOS generato anche in CI
  - hardening finale della UI con layout e allineamenti uniformi

### Planned

- Signing e notarization Apple come evoluzione successiva facoltativa
- Eventuale conversione dell'icona legacy in `.icns`

## [0.1.0] - 2026-02-28

### Added

- Nuova solution moderna `ScanFolderToFile.Modern.sln`
- Nuovo progetto `src/ScanFolderToFile.Core` basato su `.NET 10`
- Nuovo progetto `src/ScanFolderToFile.App` come shell Avalonia minima
- Nuovo progetto test `tests/ScanFolderToFile.Core.Tests`
- File `global.json` con pin della SDK `.NET 10.0.103`
- File `Directory.Build.props` con policy di build condivise
- File `Directory.Packages.props` con versioni NuGet centralizzate
- File `src/ScanFolderToFile.Core/Constants/AppStrings.cs` per la centralizzazione delle stringhe di produzione
- File `src/ScanFolderToFile.Core/Constants/AppAssets.cs` per il mapping degli asset legacy
- File `src/ScanFolderToFile.Core/Constants/AppBuild.cs` per costanti di build e quality gates
- Modelli di dominio per:
  - formato output
  - richiesta di scansione
  - filtri
  - risultato
  - storico
  - gruppi duplicati
- Contratti di servizio per path, scansione, export, storico, ZIP, duplicati e launcher esterno
- Implementazioni del core per:
  - validazione request
  - risoluzione path macOS
  - scansione ricorsiva
  - filtri per dimensione e data
  - rilevazione duplicati case-insensitive
  - persistenza JSON dello storico
  - export TXT
  - export Markdown
  - export PDF
  - creazione ZIP
  - orchestrazione end-to-end tramite `ScanService`
- Launcher macOS `start_scanfolder.command` con:
  - format check
  - auto-format locale
  - restore
  - build
  - test
  - avvio con fallback tra app-host e DLL
- Workflow GitHub Actions moderno automatico:
  - `.github/workflows/modern-ci.yml`
- Workflow GitHub Actions manuale:
  - `.github/workflows/modern-manual.yml`
- Suite di test moderna con:
  - unit test
  - integration test
  - controlli di policy

### Changed

- Il repository e' passato da sola base WinForms legacy a struttura dual-track:
  - legacy Windows
  - base moderna per il porting macOS
- La documentazione tecnica e operativa e' stata riallineata al nuovo assetto
- La gestione del versioning dei package e' stata spostata verso `PackageReference` con lock file

### Improved

- Quality gates introdotti per il codice moderno:
  - `dotnet format --verify-no-changes`
  - build pulita
  - test automatici
  - controllo coverage
- Reuse esplicito degli asset grafici esistenti del repository storico
- Base pronta per CI/CD moderna separata dal workflow legacy

### Fixed

- Separazione netta tra codice legacy WinForms e nuova base del porting
- Eliminazione di dipendenze WinForms dal nuovo codice moderno

## [Legacy]

### Notes

- La solution storica `scanFolderToFile.sln` e il progetto WinForms `scanFolderToFile/` restano presenti nel repository
- La pipeline legacy `.github/workflows/ci.yml` resta attiva per la build Windows
- Il codice legacy continua a fungere da baseline funzionale per il porting
