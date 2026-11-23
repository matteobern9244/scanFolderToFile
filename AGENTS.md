# AGENTS.md

These instructions are for coding agents working in this repository.

## Goals

- Prioritize correctness, maintainability, and functional parity between Windows and macOS.
- Keep changes minimal and scoped to the user request.
- Preserve existing architecture and naming conventions unless the task explicitly requires a refactor.
- Prefer completing one validated step at a time instead of mixing multiple unfinished changes.

## Repository Scope

- This repository is dual-track:
  - legacy Windows WinForms code lives in `scanFolderToFile/`
  - the modern macOS port lives in `src/`, `tests/`, and `ScanFolderToFile.Modern.sln`
- Treat the modern codebase as the default target for changes unless the user explicitly asks to modify the legacy Windows project.
- Do not break the legacy solution or delete legacy files unless explicitly requested.

## Working Style

- Explain planned changes briefly before editing.
- Prefer concrete fixes over speculative refactors.
- Do not change unrelated files.
- When implementing large plans, work in small verifiable slices and validate each slice before moving on.
- Keep user-facing summaries concise and include touched file paths.

## Editing Rules

- Prefer `rg` for search and `rg --files` for file discovery.
- Use ASCII unless the target file already uses Unicode or Unicode is required.
- Add comments only when logic is not obvious.
- Use `apply_patch` for manual edits.
- Never use destructive git commands unless explicitly requested.
- Do not revert user changes that are unrelated to the current task.

## Codebase Rules

- Keep production C# string literals centralized in `src/ScanFolderToFile.Core/Constants/AppStrings.cs` whenever practical.
- Reuse existing repository assets when possible before introducing new images, icons, or logos.
- Prefer extending the existing modern architecture (`Core`, `App`, tests) instead of creating parallel ad-hoc utilities.
- Avoid introducing UI-only behavior into the `Core` project.
- Keep the software-rendering fallback in the Avalonia app unless a rendering change is explicitly requested and validated.

## UI / Avalonia

- Keep the macOS UI consistent across windows and dialogs.
- Reuse shared styles, shared labels, and helper classes when possible.
- Avoid duplicating event-handling patterns that can be centralized in helper types.
- Favor pragmatic code-behind and small helper classes over unnecessary framework additions.
- Preserve a clear separation between:
  - main workflow UI
  - dedicated dialogs/windows
  - cross-platform core services

## Testing

- Run the smallest relevant tests first.
- The desired coverage target for the modern codebase is `100%` line coverage and `100%` branch coverage.
- Do not lower coverage standards; when practical, add tests in the same change that introduces new logic.
- For changes in the modern codebase, use the modern solution:
  - `dotnet build ScanFolderToFile.Modern.sln`
  - `dotnet test ScanFolderToFile.Modern.sln`
- For formatting validation, use:
  - `dotnet format ScanFolderToFile.Modern.sln`
- For launcher and end-to-end local validation on macOS, use:
  - `./start_scanfolder.command`
- If only documentation changes are made, state clearly that code tests were not needed.
- Report any tests not run and why.

## Pre-Commit Workflow

For every change that is going to be committed and pushed, always execute this sequence:

1. update `README.md` if repository state, workflow, setup, or operational documentation changed
2. update `CHANGELOG.md` with relevant changes
3. run `dotnet format` on the modern solution
4. only then proceed with `git commit`
5. only after the commit succeeds proceed with `git push`

This is a required repository policy for all work on the macOS port and the modern codebase.

## Communication

- Be concise and direct.
- Include touched file paths in summaries.
- If blocked, state the blocker and the next best option.
- When a plan is partially complete, state clearly what is done and what remains.

## .NET SDK

- `global.json` pins SDK `10.0.103` (`rollForward: latestPatch`).
- `start_scanfolder.command` looks for `dotnet` in this order: `~/.dotnet/dotnet`,
  `./.dotnet/dotnet` (git-ignored local SDK), then `PATH`.
- `ScanFolderToFile.App` and `ScanFolderToFile.App.Tests` set `UseMacOSBindings=true`; `Directory.Build.props`
  then downloads the `Microsoft.macOS.Runtime.osx.net10.0_*` NuGet package at restore and references its
  `Microsoft.macOS.dll` (no `macos` workload needed). Change its version only there.
- `ScanFolderToFile.App.Tests` runs on xunit v3; `ScanFolderToFile.Core.Tests` is still on xunit 2.
- If `dotnet` is missing, say so and stop instead of guessing a workaround.

## Validation

Run from the repository root, smallest scope first. When `dotnet` is not on `PATH`, use the local SDK:
`export DOTNET_ROOT="$PWD/.dotnet"` and call `./.dotnet/dotnet` in place of `dotnet`.

- `dotnet build ScanFolderToFile.Modern.sln`
- `dotnet test ScanFolderToFile.Modern.sln`
- `dotnet format --verify-no-changes ScanFolderToFile.Modern.sln` (check), `dotnet format ScanFolderToFile.Modern.sln` (fix)
- `./start_scanfolder.command` for the end-to-end launch on macOS (`--publish` builds `dist/ScanFolderToFile.app`)

CI for the modern track is `.github/workflows/modern-ci.yml` (macOS runner, locked restore,
format check, Release build, tests with coverage, self-contained publish and bundle).
`.github/workflows/ci.yml` belongs to the legacy Windows track.
CI is off by the user's choice (2026-11-12): the legacy workflow is disabled on GitHub and the modern
workflows run only by hand (`workflow_dispatch`). Do not re-enable triggers unless asked; local
validation is the gate.

## Backlog

Tracked work lives in `docs/implementations/BACKLOG.md` (closed work in `BACKLOG-HISTORY.md`). Read the register before starting work; anything that needs a plan, spec or report gets an entry
before its doc folder is created.

## Commits

Commit and push only when the user asks.
