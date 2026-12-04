---
name: winamp-song-sender
description: Maintain Winamp Song Sender (VB.NET net48 WinForms), including Winamp IPC and playback monitoring, destination collections, queued song copying, recovery and INI persistence, 14 playback layouts, compact audio, gTrackBar input, eight themes, buffered native painting, undo/redo, and the xUnit v3 net48/net10 test suite. Use for implementation, debugging, review, tests and release preparation.
---

# Winamp Song Sender

## Required workflow
1. Establish the current revision, user changes, target frameworks, and requested scope. Inspect actual Source files and callers; use root documentation only when corroborated. Do not assume template configuration is authoritative.
2. Read [coding-standards.md](references/coding-standards.md) in full and [repository-and-standards.md](references/repository-and-standards.md). Apply the project-specific constraints before general defaults.
3. Read the relevant references below and [lessons-and-regressions.md](references/lessons-and-regressions.md) before changing behavior. Distinguish current behavior, historical corrections and unverified audit candidates. Protect all affected workflows, not just the requested screen or function.
4. Use targeted changes, preserve native resource ownership, file integrity and UI thread boundaries. Add adversarial regression tests of production behavior; do not broaden public APIs solely for testing.
5. Follow [testing-and-verification.md](references/testing-and-verification.md) and [delivery-and-release.md](references/delivery-and-release.md). If static-only or Windows unavailable, state the limitation; never claim an unexecuted build or test passed.

## Change routing

- For form changes, follow designer creation, Main_Load, settings restoration, event handlers, compact entry and exit, and disposal. Identify the control that owns each pixel or command. Verify behavior in both modes before changing shared state.
- For geometry and input, review [playback-layouts.md](references/playback-layouts.md) alongside the UI and IPC references. Keep production calculations shared with tests. For styling, trace managed paint, native messages and DWM separately.
- For settings, verify absent, malformed, legacy and saved values. For UI regressions, record the theme, layout, DPI, input sequence, expected state and repeatable verification. Keep historical observations distinct from current code.
- Document changed methods in English XML, including private and friend methods, event arguments, units, return values and actual exceptions. Verify documentation against the implementation.

## Reference map
- [winamp-ipc-and-playback.md](references/winamp-ipc-and-playback.md): Attach, native memory reads, scalar normalization, changing tracks, timers and playback control.
- [queue-and-directory-management.md](references/queue-and-directory-management.md): duplicate identity, directory entries, list state, history, destination resolution and drag/drop.
- [file-sending-and-recovery.md](references/file-sending-and-recovery.md): copy safety, worker lifecycle, progress, failure accounting and recoverable queue snapshots.
- [settings-and-persistence.md](references/settings-and-persistence.md): INI, validation, hotkeys and version display.
- [ui-theming-and-compact-mode.md](references/ui-theming-and-compact-mode.md): scaling, native painting, theme traversal and layout restoration.

## Definition of done
- Existing features, native IPC ABI, exact source/destination identity, explicit overwrite and safe recovery remain intact.
- Shared controls survive reparenting. Compact always displays audio even when Main hides details. No new white artifacts, clipped headers, cross-thread UI access, hidden undo/redo, feedback seeks, or unintended player launch.
- Real tests cover the changed boundaries; portable and Windows results are reported separately. Check resources, project includes, target compatibility and user-owned settings.
- Deliver only authorized changes. Do not assume or alter unfinished root templates, change release versions unnecessarily, or commit/publish anything without permission.
