# Backlog history

Closed and obsolete entries, newest first.

## BKLG-011 — Ricontrollare e rivalidare la CI/CD su GitHub
- **Status**: obsolete — 2026-12-04
- **Priority**: low
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Cancelled and removed from the open backlog by the user's explicit decision on 2026-12-04: GitHub CI/CD stays disabled permanently and local validation remains the only gate.

## BKLG-001 — Reproducible toolchain: .NET SDK, macOS pack and modern CI
- **Status**: done — 2026-12-04
- **Priority**: high
- **Added**: 2026-11-12
- **Doc**: [plan.md](bugs/toolchain-macos-reference/plan.md)
- **Resolution**: Realigned [plan.md](bugs/toolchain-macos-reference/plan.md) to the post-`BKLG-002` / post-`BKLG-006` state: `.NET 11 SDK` (`11.0.100` in `./.dotnet` and `global.json` with `rollForward: latestPatch`) and `net11.0` TFM across the modern solution, with `Microsoft.macOS.dll` and `UseMacOSBindings` removed completely in `BKLG-002` (option D, eliminating any dependency on local `.dotnet/packs` or the `macos` workload). Local end-to-end verification green via `dotnet restore --locked-mode`, `dotnet build`, `dotnet test` (123/123), `dotnet format --verify-no-changes`, and `./start_scanfolder.command --publish` (`dist/ScanFolderToFile.app` generated). P4 (remote GitHub CI run of `modern-ci.yml`) is explicitly delegated to `BKLG-011` per the user's choice to keep CI/CD disabled.

## BKLG-008 — Clipped labels and squashed text in the macOS windows
- **Status**: done — 2026-12-04
- **Priority**: medium
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Main layout fixes shipped in commit `319f09a` (wrapping button text in `App.axaml`, 3×3 main action grid, auto-sized label/browse columns, content-sized `FilterWindow`, verified on main, Filtri, Storico, Copia/Sposta, Editor). Completed final verification of `DuplicatesWindow` and `PrintPreviewWindow`: added `TextWrapping="Wrap"` to `DuplicatesSummaryTextBlock` and the duplicate item `DisplayText` in `src/ScanFolderToFile.App/DuplicatesWindow.axaml` (removing an unused trailing `Auto` row in the root `Grid`), confirmed `PrintPreviewWindow.axaml` already wraps summary, status, preview, and buttons cleanly, and added headless layout tests (`DuplicatesWindow_AtMinSize_WrapsTextAndFitsButtons`, `PrintPreviewWindow_AtMinSize_WrapsTextAndFitsButtons`) in `tests/ScanFolderToFile.App.Tests/AppUiTests.cs`. Verified with locked restore, build (0 warnings/errors), full test suite with coverage (123/123: Core 68/68, App 55/55), `dotnet format --verify-no-changes`, and `./start_scanfolder.command --publish` (`dist/ScanFolderToFile.app` generated).

## BKLG-003 — macOS-safe file enumeration (inaccessible folders, `.DS_Store`)
- **Status**: done — 2026-12-04
- **Priority**: high
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Implemented in commit `6ee71eb` via shared `SourceFileEnumeration` (`EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true, AttributesToSkip = 0 }`, excluding both `desktop.ini` and `.DS_Store` through `AppStrings.Filters.ExcludedFileNames`) and `UnauthorizedAccessException` handling in `FileOperationsService.DeleteEmptyDirectories`; subsequently adopted by `ZipArchiveService` in `14b4d8f` (`BKLG-004`), so all recursive enumeration points in `src/` share the same behavior. Final verification on `net11.0`: full modern test suite green (121/121: Core 68/68, App 53/53, including locked-directory and `.DS_Store` tests) and empirical check on macOS against a real TCC-protected folder (`~/Library/Mail`, returning `Operation not permitted` / `EPERM`): `FileCollector.CollectAsync` on the TCC folder returns 0 items without throwing, and recursive enumeration with `SourceFileEnumeration` options on `~/Library` skips TCC-protected subfolders cleanly.

## BKLG-007 — App restore fails: vulnerable `Tmds.DBus.Protocol` 0.21.2 (NU1903)
- **Status**: done — 2026-12-04
- **Priority**: high
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Resolved by upgrading Avalonia from `11.3.9` to `12.1.6` (commit `319f09a`, re-locked on `net11.0` in `46c4409`), which pins `Tmds.DBus.Protocol` `0.94.1` in `src/ScanFolderToFile.App/packages.lock.json` and `tests/ScanFolderToFile.App.Tests/packages.lock.json`. Final verification on `net11.0`: `dotnet restore --locked-mode --force ScanFolderToFile.Modern.sln` succeeds across all four modern projects with 0 warnings/errors (no NU1903), and `dotnet list ScanFolderToFile.Modern.sln package --vulnerable --include-transitive` reports zero vulnerable packages against `https://api.nuget.org/v3/index.json`. GitHub CI revalidation remains tracked separately in `BKLG-011`.

## BKLG-006 — Upgrade toolchain and packages to the latest available versions
- **Status**: done — 2026-12-04
- **Priority**: medium
- **Added**: 2026-11-12
- **Doc**: [plan.md](features/latest-versions-upgrade/plan.md)
- **Resolution**: Upgraded the modern track to the latest major versions across incremental slices: Avalonia `12.1.6` (with `MacDockIconService` and `.icns` bundle icon), full test stack (`xunit.v3` `3.2.2` across both test projects, `Microsoft.NET.Test.Sdk` `18.12.0`, `xunit.runner.visualstudio` `4.0.1`, `coverlet.collector` `10.1.1`, `AwesomeAssertions` `9.6.0` replacing `FluentAssertions` `8.2.0`), `QuestPDF` `2026.9.2`, and `.NET 11 SDK` (`11.0.100` in `./.dotnet` and `global.json` with `rollForward: latestPatch`) with `net11.0` TFM in all four modern `.csproj` files, `AppBuild.DotnetChannel = "11.0.x"`, `start_scanfolder.command`, `.github/workflows/modern-ci.yml`, and `.github/workflows/modern-manual.yml` (automatic triggers kept disabled; `Microsoft.macOS` runtime pack previously removed in `BKLG-002`). Regenerated all `packages.lock.json` files and updated `README.md`, `CHANGELOG.md`, and `AGENTS.md`. Final verification on `net11.0`: locked restore, Release build (0 warnings, 0 errors), 121/121 tests (Core 68/68, App 53/53) with Cobertura coverage, `dotnet format --verify-no-changes` clean, and `./start_scanfolder.command --publish` producing `dist/ScanFolderToFile.app`.

## BKLG-010 — Dark theme by default, with a switch to the light theme
- **Status**: done — 2026-12-04
- **Priority**: medium
- **Added**: 2026-11-12
- **Doc**: [spec.md](features/dark-theme/spec.md)
- **Resolution**: Moved the `App.axaml` brush palette into `ResourceDictionary.ThemeDictionaries` (`Dark` + `Light`) with `RequestedThemeVariant="Dark"` as default and removed the fixed `RequestedThemeVariant="Light"` attribute from all 7 windows. Added `AppTheme`, `AppSettings`, `IAppPaths.GetSettingsFilePath()`, `IThemePreferenceStore` / `JsonThemePreferenceStore` (persisting `AppSettings.json` next to `History` under the default output folder, with fallback to `Dark` when missing, unreadable, or corrupt), `AppThemeService` outside window code-behind, and a checkable `Altro` › `Tema chiaro` item in `MainWindow`'s native menu. Added `ThemePreferenceStoreTests` (Core) and `ThemeServiceTests` (App), achieving 100% line and branch coverage on the new code. Verified with `dotnet build`, `dotnet test` (121/121), `dotnet format --verify-no-changes`, and `./start_scanfolder.command --publish` (`dist/ScanFolderToFile.app` generated; live visual contrast check of all 7 windows in Dark/Light left to manual inspection).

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
