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

Nothing open.
