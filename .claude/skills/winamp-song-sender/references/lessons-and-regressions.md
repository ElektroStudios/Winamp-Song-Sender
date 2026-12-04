# Verified lessons, historical evidence and audit candidates

This register distinguishes protected behavior from unverified risks. Recheck the current source before treating an old observation as an open defect.

## Regression history confirmed in current Source
| Historical problem | Protected correction |
|---|---|
| UI enlargement requested +2.5 px, then reduced by 1 px | Final intended +1.5 px; do not add twice |
| BC42025 through shared gTrackBar.Font | Preserve ValueBoxFont instead |
| Undo/Redo hidden when unavailable | Both always visible, independent enabled state |
| Directory Manager lacked Delete button | Shared selection-based metadata delete, protect in-use destinations |
| Bright borders and washed-out icons | Use role colors, preserve artwork contrast and paint plain borders once. |
| Clipped tab captions | Use dynamic native rectangles, Padding(14,5) and real DPI checks. |
| Old Settings.Version used in About | Dynamic assembly version at load |
| Compact checkbox inconsistent | Two themed buttons, shared Click, TopMost checkbox retained |
| Compact layout might duplicate controls | Reparent same live controls; restore original layout and state |
| OverflowException in cPlayback.TrackPosition while rapidly skipping under CPU load | ToInt64 + NormalizeNonNegative, reject invalid scalar; no truncation |
| Unknown state treated as Playing | Explicit state selection, no implicit playing |
| Invalid duration/position led to seek overflow | Long milliseconds, safe range changes and disabled seek until valid |
| Recursive ApplyControl | Iterative traversal with inside-group and post-order invalidation |
| Palette tests used stale RGB values | Test ThemePalette.Field and the active theme instead of assuming one field color. |
| Earlier polling launched Winamp on close | Attach existing process only |
| Earlier stale memory buffer and path splitting on streams | Fresh buffer, byte NUL decoding, absolute-path/stream distinction |
| Prefix-based duplicate match and destructive string Replace | Exact source/destination and directory-pair identity |
| Old binary recovery serialized ListViewItem | Plain text RecoveryStore with unique staged snapshot |
| UI busy wait during copy | Worker with UI marshaling and expected per-file error continuation |
| Old AddSong hotkey compared Pause | Save each hotkey from its own value |

## 2.5.0 regression checklist

- Preserve compact audio even when Show details is off. Toggling Main visibility must not resize compact mode, change queue data or move the footer twice.
- Reordered presets previously risked selecting a different saved layout. Round-trip every stable ID. Check the Destination arrow and the first and last playback buttons at fractional DPI.
- Using full rectangular hit tests lost mid-rail clicks. Exclude only longitudinal end padding. Keep dragging beyond the ends and cancel on lost capture.
- A MouseUp-only implementation missed wheel seeks. The legacy five-second guard could also undo intermediate steps. Distinguish user gestures from monitor synchronization and test delayed samples.
- Reentrant theme changes during native input can invalidate window procedures. Post one change, preserve handles and refresh the non-client area. Check caption contrast, hover and tab focus.
- Avoid identical branches in color properties. Pick the active palette role directly. Partial sends must never play the complete-success notification.

## Audit candidates (static observations, not reproduced bugs)
- High: synchronous SendMessage on UI monitor, potentially indefinite wait. Track samples may come from different playlist generations; empty/Unknown/Paused paths can retain prior data or readiness. Require coherent identity and bounded polling without silent invalid-as-zero conversions. Exact raw IPC result in historic overflow was never captured; do not invent it.
- High: legacy clsWACC APIs still contain ToInt32 and older interop/process-memory paths. Audit only relevant declarations against SDK/Winamp contracts; not all methods were fixed by scalar normalization. Verify both architectures, correct process lifetime and release subscriptions/handles. No unsupported claim of complete cross-bitness compatibility.
- High: Directory history callback can remove an association in use; queue may be edited via non-button pathways during sending. Undo/Redo pops before invoking and flags lack Finally, so failed actions can corrupt stack state. Preserve canonical model, selection, history and persistence as a coordinated mutation.
- Check worker startup rollback, reentry during job preparation and errors raised after a successful copy. The current batch success check compares original requested and completed counts.
- High: File.Copy overwrite is not staged; lexical equality cannot detect aliases/hardlinks. Recheck source identity and destination policy before writing. Multiple sources with same basename can collide. Never delete or overwrite unrelated valid data in an attempted cleanup.
- High: Recovery snapshot may be deleted after failed/declined load, recovered rows not persisted immediately, crash during send can replay jobs. INI direct rewrite can truncate existing settings; multiple setting writes are not atomic. Loading settings may partially update state or trigger writes. Preserve valid previous state and distinguish missing from malformed.
- Exercise compact transitions after a monitor or DPI change, including failed reparenting and a minimized or maximized frame. Validate native frame painting on Windows.
- Medium: completion resets title to unversioned ApplicationTitle; About remains dynamic. Header width is a native/font/DPI outcome, not guaranteed by Padding alone. Palette test checks properties but does not detect every white artifact or disabled-state paint defect.
- Medium: extension allowlist is not content validation; WindowsPathValidator is lexical, not a safe filesystem resolver. Relative or malformed recovered destinations, alternate path spellings and descriptions indistinguishable from paths deserve independent tests.
- Medium: periodic UI recovery/INI I/O and many synchronous IPC calls may hurt responsiveness under load; measure before redesigning. Avoid unbounded queues, busy wait and wholesale refactors. Test real side effects of failure rather than only helpers returning expected values.

Record future verified fixes with revision and test evidence. Do not freeze known defects as requirements; do not remove working behavior to make tests pass. A green portable test does not imply the native application was built or exercised.
