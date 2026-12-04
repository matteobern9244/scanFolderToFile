# BKLG-006 — Upgrade toolchain and packages to the latest available versions

## Versions (checked 2026-11-12 on the .NET release index and nuget.org)

| Component | Pinned now | Latest in current major | Latest overall |
|---|---|---|---|
| .NET SDK | 10.0.103 (`latestPatch` → 10.0.1xx) | 10.0.404 (LTS, support to 2028-11-14) | 11.0.100 (STS, GA 2026-11-10, support to 2028-11-14) |
| Microsoft.macOS runtime pack (net10.0) | 26.2.10197 | 26.2.10233 | 26.5.10318 (net10.0_26.5); net11 pack not checked |
| Avalonia (+ Desktop, Fluent, Headless) | 11.3.9 | 11.3.23 | 12.1.6 |
| QuestPDF | 2026.9.2 | — (calendar versions) | 2026.9.2 |
| xunit | — (removed) | — | xunit.v3 3.2.2 (aligned across App.Tests and Core.Tests; Avalonia.Headless.XUnit 12.1.6 is built on 3.2.2, 4.x not used) |
| xunit.runner.visualstudio | 4.0.1 | 4.0.1 | 4.0.1 |
| Microsoft.NET.Test.Sdk | 18.12.0 | 18.12.0 | 18.12.0 |
| AwesomeAssertions | 9.6.0 (replaces FluentAssertions 8.2.0; Apache-2.0) | 9.6.0 | 9.6.0 |
| coverlet.collector | 10.1.1 | 10.1.1 | 10.1.1 |

Re-check the numbers when a slice starts: they move.

## Rules

- Start only after [[BKLG-001]] P2 (green baseline on the current pins), so upgrade breakage is distinguishable
  from pre-existing failures.
- One bump per slice; each slice regenerates every `packages.lock.json` (restore runs `--locked-mode` in the
  launcher and in CI) and ends green on build, test, format and coverage.
- A TFM change also touches `start_scanfolder.command` (`FRAMEWORK`), both modern workflows (`-f net10.0`,
  publish paths), the macOS pack `HintPath`/reference and `CLAUDE.md`.

## Plan

| | state |
|---|---|
| **P1** decide the scope: current majors only, or .NET 11 + Avalonia 12 + xunit v3 | ✅ — 2026-11-12, the user chose the latest majors: .NET 11, Avalonia 12, xunit v3 |
| **P2** SDK + `global.json` (+ TFM if .NET 11) | 📋 not started |
| **P3** test stack: Test.Sdk, runner, coverlet, AwesomeAssertions (xunit v3 if Avalonia 12) | ✅ — 2026-12-04: `Core.Tests` migrated to `xunit.v3` 3.2.2 (aligned with `App.Tests` / `Avalonia.Headless.XUnit` 12.1.6), `xunit` 2.9.3 removed, `Microsoft.NET.Test.Sdk` 18.12.0, `xunit.runner.visualstudio` 4.0.1, `coverlet.collector` 10.1.1, and `FluentAssertions` 8.2.0 replaced with `AwesomeAssertions` 9.6.0 (Apache-2.0) in `Directory.Packages.props`, both test `.csproj` files, and all 15 test files; verified: locked restore, build 0 warnings/0 errors, 121/121 tests (Core 68/68, App 53/53) with Cobertura coverage, `dotnet format --verify-no-changes` clean |
| **P4** Avalonia | ✅ — 12.1.6; build clean, App tests green; checked by screenshot (layout defects in [[BKLG-008]]); regression found and fixed: Avalonia 12 no longer sets the Dock icon from `Window.Icon`, now set at startup by `MacDockIconService`, and the bundle gets an `.icns` |
| **P5** QuestPDF (check the exporter output and the Community licence setting) | ✅ — 2026-12-04: `QuestPDF` bumped `2024.12.1` → `2026.9.2` (latest stable on NuGet); `packages.lock.json` regenerated; `PdfExportService` verified (`QuestPDF.Settings.License = LicenseType.Community`, API compatible, test strengthened to check `%PDF-` header and `%%EOF` trailer); verified: locked restore, build 0 warnings/0 errors, 121/121 tests (Core 68/68, App 53/53) with Cobertura coverage, `dotnet format --verify-no-changes` clean |
| **P6** macOS runtime pack | ✅ — `Microsoft.macOS.Runtime.osx.net10.0_26.5` 26.5.10318 (latest for net10.0), see [[BKLG-001]] P3 |
| **P7** `README.md`, `CHANGELOG.md`, `CLAUDE.md` | ⏳ — updated for Avalonia 12 / macOS pack slice, `Core.Tests` xunit v3 / test stack slice, QuestPDF `2026.9.2` slice, and `AwesomeAssertions` `9.6.0` slice; to close with P2 |

## Fase P5 — QuestPDF: decisioni

- Aggiornare solo `QuestPDF` in `Directory.Packages.props` alla versione stabile più recente su NuGet (re-check al momento della slice; 2026.9.2 al 2026-11-12) e rigenerare i `packages.lock.json`.
- Verificare `PdfExportService` (impostazione `QuestPDF.Settings.License = LicenseType.Community`, compatibilità API e generazione di un PDF valido nei test).
- `FluentAssertions` resta fermo a `8.2.0` finché Matteo non decide se confermare la licenza v8 o sostituirlo (es. `Shouldly` / `AwesomeAssertions` / `Assert`).

## Fase P3 (chiusura) — AwesomeAssertions: decisioni

- Ordine scelto da Matteo (2026-12-04): chiudere prima P3 sostituendo `FluentAssertions` con `AwesomeAssertions`, poi passare a P2 (`.NET 11 SDK + TFM net11.0`).
- Sostituire `FluentAssertions` `8.2.0` con la versione stabile più recente di `AwesomeAssertions` (licenza Apache-2.0, fork drop-in compatibile) in `Directory.Packages.props`, nei `.csproj` dei progetti di test (`ScanFolderToFile.Core.Tests` e `ScanFolderToFile.App.Tests`) e negli `using` dei file di test (`using FluentAssertions;` -> `using AwesomeAssertions;`).
- Rigenerare tutti i `packages.lock.json` con `dotnet restore --force-evaluate` e verificare `restore --locked-mode`, `build`, `test` con coverage e `dotnet format --verify-no-changes`.
- Nessuna modifica alla UI Avalonia (solo progetti di test): non serve rilanciare il launcher.

## Fase P2 — .NET 11 SDK + `global.json` + TFM `net11.0`: decisioni

- Scelte confermate da Matteo (2026-12-04):
  - Installare .NET 11 SDK (ultima stabile del canale `11.0`; `11.0.100` al 2026-12-04) in `./.dotnet` locale al repository tramite `dotnet-install.sh` (git-ignored e isolato, come fatto per `10.0.103`).
  - Aggiornare `global.json` alla versione installata mantenendo `"rollForward": "latestPatch"`.
- Aggiornare il TFM da `net10.0` a `net11.0` nei quattro `.csproj` moderni (`src/ScanFolderToFile.Core`, `src/ScanFolderToFile.App`, `tests/ScanFolderToFile.Core.Tests`, `tests/ScanFolderToFile.App.Tests`), in `src/ScanFolderToFile.Core/Constants/AppBuild.cs` (`DotnetChannel = "11.0.x"`), in `start_scanfolder.command` (se fissa `FRAMEWORK` o canale SDK), nei workflow `.github/workflows/modern-ci.yml` e `.github/workflows/modern-manual.yml` (`-f net11.0` e percorsi `bin/.../net11.0/**`, lasciando disattivati i trigger automatici come da scelta utente), e nei riferimenti documentali (`AGENTS.md`, `CLAUDE.md` se presente, `README.md`).
- Il riferimento a `Microsoft.macOS.Runtime.osx.*` è già stato rimosso (BKLG-002), quindi non c'è alcun macOS runtime pack da migrare per `net11.0`.
- Rigenerare tutti i `packages.lock.json` con `dotnet restore --force-evaluate` usando l'SDK .NET 11, verificare `restore --locked-mode`, `build`, `test` con `--collect:"XPlat Code Coverage"`, `dotnet format --verify-no-changes` e il launcher `./start_scanfolder.command --publish` per validare il bundle `dist/ScanFolderToFile.app` su `net11.0`.
- Con P2 completata si chiudono anche P7 e l'intera voce `BKLG-006` (spostandola in `docs/implementations/BACKLOG-HISTORY.md`).
