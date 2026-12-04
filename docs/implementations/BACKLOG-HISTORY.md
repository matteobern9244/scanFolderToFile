# Backlog history

Closed and obsolete entries, newest first.

## BKLG-009 — macOS app menu shows "Avalonia Application" and "About Avalonia"
- **Status**: done — 2026-12-04
- **Priority**: low
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Set `Application.Name = AppStrings.Ui.WindowTitle` ("Scan Folder To File") and attached an empty `NativeMenu` via `NativeMenu.SetMenu(this, new NativeMenu())` in `App.Initialize` (`src/ScanFolderToFile.App/App.axaml.cs`), replacing Avalonia 12's default "Avalonia Application" / "Hide Avalonia Application" strings and suppressing the default "About Avalonia" item while preserving standard macOS application menu items. Added `App_Initialize_SetsApplicationNameAndNativeMenu` in `CoveragePassTests`. Verified with `dotnet build`, `dotnet test` (108/108), `dotnet format --verify-no-changes`, and `./start_scanfolder.command --publish` (bundle generated at `dist/ScanFolderToFile.app`; visual inspection of the macOS menu bar at runtime left to manual check).

## BKLG-005 — "Reorder by extension" renames files that are already sorted
- **Status**: done — 2026-12-04
- **Priority**: medium
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Flipped `CoveragePassTests.FileOperationsService_ReorderByExtensionAsync_WhenFileAlreadyInTargetFolder_RenamesIt` into `..._SkipsIt` and added a mixed-case test in `FileOperationsServiceTests` (plus blank-source guard test) reproducing the bug. Updated `FileOperationsService.ReorderByExtensionAsync` to check `PathsMatch` against the un-suffixed target path before `Directory.CreateDirectory` and `EnsureUniquePath`, skipping already-sorted files into `SkippedPaths` for legacy parity. Verified with `dotnet build`, `dotnet test` (107/107; 100% line and 100% branch coverage on `ReorderByExtensionAsync`), and `dotnet format --verify-no-changes`.

## BKLG-004 — ZIP creation when the output folder is inside the source folder
- **Status**: done — 2026-12-04
- **Priority**: medium
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Reproduced with failing Core tests (`IOException`: `CONTENUTO.zip` in use by another process) when the ZIP folder is inside the source folder (`<source>/CONTENT/ZipFiles`) or coincides with it. Updated `ZipArchiveService.CreateZipAsync` to build the archive via `ZipArchive` and `SourceFileEnumeration.EnumerateFiles` in a temporary file under `Path.GetTempPath()`, excluding the output file and (when strictly inside the source) the entire ZIP folder, then moving it to the destination with overwrite and cleaning up the temp file in `finally`. Verified with `dotnet build`, `dotnet test` (105/105; 100% line and 100% branch coverage on `ZipArchiveService`), and `dotnet format --verify-no-changes`.

## BKLG-002 — Verify the native AppKit bridge actually runs
- **Status**: done — 2026-12-04
- **Priority**: high
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Verified empirically that invoking `Microsoft.macOS.dll` (`NSFont.UserFixedPitchFontOfSize`, `new NSTextView()`) from plain `net10.0` with AppKit loaded throws `System.NullReferenceException` because the native `ObjCRuntime` registrar is never initialized without `net10.0-macos`. Dropped `AppKitWorkflowServices.cs`, `NativeWorkflowServicesTests.cs`, and the `UseMacOSBindings` / `Microsoft.macOS.dll` reference (saving 34.4 MB in the app bundle), wiring `AvaloniaRichTextEditorService` (`EditorWindow`) and `AvaloniaPrintWorkflowService` (`PrintPreviewWindow` + `MacPrintService`) directly. Verified with `dotnet restore --force-evaluate`, `dotnet build`, `dotnet test` (101/101), and `dotnet format --verify-no-changes`.
