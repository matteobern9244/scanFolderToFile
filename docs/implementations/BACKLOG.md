# Backlog

Open work for the modern macOS track (`src/`, `tests/`, `ScanFolderToFile.Modern.sln`) and, when
explicitly stated, the legacy WinForms track (`scanFolderToFile/`). Closed entries move to
`BACKLOG-HISTORY.md`. Managed with the `backlog` skill; ids are `BKLG-NNN`.

- **Verification**: `dotnet build` / `dotnet test` / `dotnet format --verify-no-changes` on
  `ScanFolderToFile.Modern.sln`, then `./start_scanfolder.command` when the change is visible in the app
  (see `AGENTS.md` and `CLAUDE.md`). Work that cannot be verified here goes in the pending ledger below.
- **Shipping**: the `AGENTS.md` pre-commit workflow (`README.md`, `CHANGELOG.md`, `dotnet format`, commit, push);
  commit and push only on request.
- **GitHub mirror**: off.

## Pending verification
Committed but NOT yet verified. Remove a line the moment its check passes.

Nothing pending.

## Open

## BKLG-011 — Ricontrollare e rivalidare la CI/CD su GitHub
- **Status**: open — CI switched off on 2026-11-12 by the user's choice (confirmed 2026-12-04); kept as the last entry on request
- **Priority**: low
- **Added**: 2026-11-12
- **Manual**: yes (decide when the CI goes back on; re-enable `NetFramework.CI` in GitHub › Actions, or approve `gh workflow enable`)
- **Doc**: —
- **Summary**: Review and revalidate the GitHub CI/CD before turning it back on: legacy `ci.yml` (disabled, last run on `main` failed on 2026-02-28), `modern-ci.yml` and `modern-manual.yml` (manual only, updated to `.NET 11` / `net11.0` without `Microsoft.macOS`), the coverage gate (88% line / 71% branch, never computed on the new code), publish and bundle artifacts; then run `modern-ci.yml` on `porting_mac_os` (the remote check delegated from [[BKLG-001]] P4) and restore the automatic triggers.
