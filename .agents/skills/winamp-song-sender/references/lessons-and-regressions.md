# Verified lessons, historical evidence and audit candidates

The owner supplied a partial historical conversation (1366 rendered lines) covering the UI enlargement, compact mode, IPC overflow, iterative theme traversal, palette test and root template adaptation. These are source-confirmed implementation lessons, not a complete release chronology. Ignore the final repository-template discussion as binding project policy; user explicitly reserves its adaptation. No unrelated DevCase or other application contracts are imported.

## Regression history confirmed in current Source
| Historical problem | Protected correction |
|---|---|
| UI enlargement requested +2.5 px, then reduced by 1 px | Final intended +1.5 px; do not add twice |
| BC42025 through shared gTrackBar.Font | Preserve ValueBoxFont instead |
| Undo/Redo hidden when unavailable | Both always visible, independent enabled state |
| Directory Manager lacked Delete button | Shared selection-based metadata delete, protect in-use destinations |
| Bright native borders/pure white | Gray local rendering, preserve native behavior and muted text |
| Enlarged tab captions clipped | Dynamic native tabs with Padding(14,3), not equal fixed width |
| Old Settings.Version used in About | Dynamic assembly version at load |
| Compact checkbox inconsistent | Two themed buttons, shared Click, TopMost checkbox retained |
| Compact layout might duplicate controls | Reparent same live controls; restore original layout and state |
| OverflowException in cPlayback.TrackPosition while rapidly skipping under CPU load | ToInt64 + NormalizeNonNegative, reject invalid scalar; no truncation |
| Unknown state treated as Playing | Explicit state selection, no implicit playing |
| Invalid duration/position led to seek overflow | Long milliseconds, safe range changes and disabled seek until valid |
| Recursive ApplyControl | Iterative traversal with inside-group and post-order invalidation |
| TextBox field changed from 20,20,20 to 24,24,26 | Current palette centralized, test checks ThemePalette.Field and Aero fallback |
| Earlier polling launched Winamp on close | Attach existing process only |
| Earlier stale memory buffer and path splitting on streams | Fresh buffer, byte NUL decoding, absolute-path/stream distinction |
| Prefix-based duplicate match and destructive string Replace | Exact source/destination and directory-pair identity |
| Old binary recovery serialized ListViewItem | Plain text RecoveryStore with unique staged snapshot |
| UI busy wait during copy | Worker with UI marshaling and expected per-file error continuation |
| Old AddSong hotkey compared Pause | Save each hotkey from its own value |

## Audit candidates (static observations, not reproduced bugs)
- High: synchronous SendMessage on UI monitor, potentially indefinite wait. Track samples may come from different playlist generations; empty/Unknown/Paused paths can retain prior data or readiness. Require coherent identity and bounded polling without silent invalid-as-zero conversions. Exact raw IPC result in historic overflow was never captured; do not invent it.
- High: legacy clsWACC APIs still contain ToInt32 and older interop/process-memory paths. Audit only relevant declarations against SDK/Winamp contracts; not all methods were fixed by scalar normalization. Verify both architectures, correct process lifetime and release subscriptions/handles. No unsupported claim of complete cross-bitness compatibility.
- High: Directory history callback can remove an association in use; queue may be edited via non-button pathways during sending. Undo/Redo pops before invoking and flags lack Finally, so failed actions can corrupt stack state. Preserve canonical model, selection, history and persistence as a coordinated mutation.
- High: CreateSendJobs can skip unresolved rows before sendFailures reset; success sound may be false positive. Pre-send dialogs allow reentry before isSendingFiles; worker.Start failure lacks a guaranteed rollback. UI callback exceptions can misclassify completed copies. Test preparation, partial success, unexpected failure and no jobs independently.
- High: File.Copy overwrite is not staged; lexical equality cannot detect aliases/hardlinks. Recheck source identity and destination policy before writing. Multiple sources with same basename can collide. Never delete or overwrite unrelated valid data in an attempted cleanup.
- High: Recovery snapshot may be deleted after failed/declined load, recovered rows not persisted immediately, crash during send can replay jobs. INI direct rewrite can truncate existing settings; multiple setting writes are not atomic. Loading settings may partially update state or trigger writes. Preserve valid previous state and distinguish missing from malformed.
- Medium: compact transition has layout Finally but no complete rollback on exception; fixed dimensions may exceed small monitor work area; DPI changes while compact may make restored bounds stale. Test reentry and failed reparenting, preserve ownership. Native painting lifetime and live OS theme reset require Windows verification.
- Medium: completion resets title to unversioned ApplicationTitle; About remains dynamic. Header width is a native/font/DPI outcome, not guaranteed by Padding alone. Palette test checks properties but does not detect every white artifact or disabled-state paint defect.
- Medium: extension allowlist is not content validation; WindowsPathValidator is lexical, not a safe filesystem resolver. Relative or malformed recovered destinations, alternate path spellings and descriptions indistinguishable from paths deserve independent tests.
- Medium: periodic UI recovery/INI I/O and many synchronous IPC calls may hurt responsiveness under load; measure before redesigning. Avoid unbounded queues, busy wait and wholesale refactors. Test real side effects of failure rather than only helpers returning expected values.

Record future verified fixes with revision and test evidence. Do not freeze known defects as requirements; do not remove working behavior to make tests pass. A green portable test does not imply the native application was built or exercised.
