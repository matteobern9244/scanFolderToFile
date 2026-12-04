# Backlog history

Closed and obsolete entries, newest first.

## BKLG-002 — Verify the native AppKit bridge actually runs
- **Status**: done — 2026-12-04
- **Priority**: high
- **Added**: 2026-11-12
- **Doc**: —
- **Resolution**: Verified empirically that invoking `Microsoft.macOS.dll` (`NSFont.UserFixedPitchFontOfSize`, `new NSTextView()`) from plain `net10.0` with AppKit loaded throws `System.NullReferenceException` because the native `ObjCRuntime` registrar is never initialized without `net10.0-macos`. Dropped `AppKitWorkflowServices.cs`, `NativeWorkflowServicesTests.cs`, and the `UseMacOSBindings` / `Microsoft.macOS.dll` reference (saving 34.4 MB in the app bundle), wiring `AvaloniaRichTextEditorService` (`EditorWindow`) and `AvaloniaPrintWorkflowService` (`PrintPreviewWindow` + `MacPrintService`) directly. Verified with `dotnet restore --force-evaluate`, `dotnet build`, `dotnet test` (101/101), and `dotnet format --verify-no-changes`.
