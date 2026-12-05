# Playback geometry and input

## Presets

Use PlaybackChoice.Menu for display order and PlaybackLayout for permanent ControllerLayout IDs. Layout 1 is HorizontalMixer. Never persist SelectedIndex. Mirror each pair by moving controls, keeping dimensions, panel widths and heights equal at the same DPI and available width.

| Menu | INI IDs in order | Geometry to protect |
| --- | --- | --- |
| 1 / 2 | 8 / 4 | Swap the seek row and transport row. Align painted endpoints. |
| 3 / 4 | 1 / 6 | Wide row with the percentage beside volume. Destination spans a separate row. |
| 5 / 6 | 10 / 11 | Full-width variants of the mirrored rows with Destination below. |
| 7 / 8 | 2 / 14 | Right volume fader. Seek and elapsed time above or below transport. |
| 9 / 10 | 3 / 15 | Left volume fader. Seek and elapsed time above or below transport. |
| 11 / 12 | 0 / 7 | Transport on opposite sides of two equal visible rails. |
| 13 / 14 | 5 / 12 | Center transport below or above two equal visible rails. |
| 15 / 16 | 9 / 13 | Move the long seek row above or below the other controls. Match right rail ends. |

- PlaybackPlan uses real button sizes, TextRenderer measurements, available width and DPI. PositionPlaybackControls applies the plan. Assign orientation before SliderSize. gTrackBar 1.0.8 swaps dimensions internally. Seek uses 29 × 10, volume 7 × 13 horizontally and 13 × 7 vertically. Notification volume is horizontal.
- Match visible strokes rather than outer control rectangles. PlaybackRail.Indent uses CInt(length / 2.0R) + 5, including midpoint-to-even rounding. Account for round caps and the final pixel in travel. Do not stretch thumbs to fix spacing. Keep the Next button clear of the vertical fader.
- PositionDestinationControls owns both child bounds on ClientSizeChanged. Preserve inner margins and arrow width. Avoid a second right-anchor adjustment. ArrangeMonitorRows keeps the list bottom stable after WinForms anchoring. Check minimum width and compact fallback before widening the window.

## Pointer and playback

- PlaybackTrackBar handles WM_NCHITTEST with signed screen coordinates converted to client space. Return HTTRANSPARENT only for empty longitudinal margins outside the visible rail and current thumb. Keep the full cross-axis target at mid-rail. Captured dragging may go beyond either end. Release capture state on cancellation.
- Use PlaybackRail.ValueAt for both orientations, including reversed vertical movement. Never reinstate the inherited stale-position drag path. Guard UI synchronization with trackBarBusy in Finally. Skip monitor updates while tracking.
- AdvanceOnSeekEnd defaults to false. Preserve legacy bounce and the left endpoint. When enabled, a forward wheel step, drag or release at the exact maximum may request Next. Accumulate partial detents, clamp in Long and allow intermediate wheel positions inside the last five seconds. Do not trigger on ordinary ValueChanged, monitor samples, layout changes or resets.
- Keep the per-drag latch and SeekEndGate. Repeated samples near the previous end must not rearm the command. Test invalid duration, short tracks, identical lengths, backward samples, delayed monitoring, loss of capture and a new track. Route accepted requests through AdvancePlayback.
