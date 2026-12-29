# Winamp Song Sender Change Log 📋

## v2.5.8 *(current)* 🆕

#### 🚀 Features:
 -  Right-click enlarged cover art and choose "Save as..." to export the full-resolution image as JPEG (quality 90), PNG, BMP, GIF or TIFF.
 -  Add custom icons to the enlarged cover art's "Save as..." command and the song title's "Show in File Explorer" command.

## v2.5.7

#### 🛠️ Fixes:
 -  Prevent the compact window from collapsing to its title bar when playback or playlist metadata changes while minimized. Defer compact layout updates until restoration, preserve the window width and restore the correct fixed height.

## v2.5.6

#### 🚀 Features:
 -  Hide the audio channel count in compact mode only when the full metadata does not fit, restoring it when space becomes available without truncating the remaining information.
 -  Use the same playlist and audio metadata header with theme-aware icons in Main and compact mode, with the song title on its own row. Show details toggles only the file and directory rows.
 -  Add a personalization option to enable or disable window snapping to screen edges in Main and compact mode.
 -  Allow horizontal resizing in compact mode without shrinking below its original fixed width or moving the playback controls.
 -  Show the current playlist position and total number of entries beside the song title in Main and compact mode.
 -  Highlight the current song title with the same warning color as the status when the song is already queued for the selected destination or its destination file already exists.

#### ⚡ Performance:
 -  Refresh destination existence and pending queue status on relevant events rather than each monitor tick.
 -  Refresh audio metadata on track or playback state changes and reuse the duration for playback positioning.
 -  Reuse the observed playlist position when reading the current entry.

#### 🛠️ Fixes:
 -  Use the dedicated playing-file IPC during playback and pause to avoid the shared playlist filename/title buffer causing false non-local track states and cover art flickering.
 -  Prevent cover art flickering during track changes by retaining the displayed artwork until the next track's artwork is available, avoiding unnecessary placeholder transitions between songs from the same album.
 
## v2.5.5

#### 🚀 Features:
 -  Right-click the song title and choose “Show in File Explorer” to select the local audio file in Explorer.

#### 🛠️ Fixes:
 -  Match the cover art dialog’s title bar to the main window theme and show the application icon.
 -  Open enlarged cover art only with a left mouse click.

## v2.5.4

#### 🚀 Features:
 -  Display the current song’s cover art in Main and compact mode, even when Show details is disabled.
 -  Load embedded artwork or matching cover images from the song’s folder. Click the cover to view it at a larger size.
 -  Added Show cover art under Options > Personalization. Enabled by default and saved with Remember current settings.
 -  Double-click the enlarged cover art with the left mouse button to maximize or restore its window.

#### 🛠️ Fixes:
 -  Display high-resolution embedded cover art without rejecting images based on their dimensions or file size.
 -  Disable Add song when the track is already queued for the selected destination or the target file exists and overwriting is disabled.
 -  Keep the queue status and Add song availability tied to the confirmed destination while browsing the open destination list. Mouse wheel changes in the closed selector still take effect immediately.

## v2.5.3

#### 🚀 Features:
 -  Show “Ready to queue” when the current song is available for the selected destination. A count in parentheses shows how many distinct destinations the song is already queued for.

## v2.5.2

#### 🛠️ Fixes:
 -  Preserve Unicode file names when reading the current Winamp track so queued songs can be copied with their original names.

## v2.5.1

#### 🚀 Features:
 -  Added Undo and Redo immediately to the left of Send in compact mode.
 -  Added Layouts 8 and 10 with playback buttons above the seek bar and time readout. They mirror Layouts 7 and 9, respectively, with volume on the right or left.
 -  Grouped the four full-width layouts at positions 3–6. Previous Layouts 13 and 14 are now 5 and 6. Saved layouts retain their original arrangement.
 -  Show the application name, three-part version and process architecture in the title bar, including during file transfers.

#### 🛠️ Fixes:
 -  Keep the window height consistent across tabs when Show details is off. Directory Manager shrinks its list from the bottom, Options moves its panels up and About centers its content.

## v2.5.0

#### 🚀 Features:
 -  Choose from 14 playback layouts in seven pairs. Layout 1 is the default. Switch layouts in Main or compact mode without widening the compact window. Saved preferences continue to select the same arrangement after renumbering.
 -  Added Layout 10 with the transport buttons above both sliders and Layout 12 with the seek bar below the controls. The previous Layouts 10, 11 and 12 are now 11, 13 and 14.
 -  Added “Skip to the next song when seeking to the end” under Options > Playback. It is off by default. Enable it to advance once when dragging, clicking or scrolling to the right endpoint. Seeking to the beginning still restarts the current track. “Remember current settings” saves this preference.
 -  Grouped both sound alerts and their volume slider under Notification sounds. Aligned Playback, Hotkeys, Files and Personalization, and made unassigned hotkeys display NONE.
 -  Added Midnight (default), Light, Evergreen, Dark, Amethyst, Ember, Linen and Glacier. Existing Dark and Gray selections retain their original palettes as Midnight and Evergreen. Retired System selections now use Midnight.
 -  Added Show details to the Main footer. Hide or restore File, Dir and Info together, resizing the window while preserving the queue. Details are shown by default and saved with Remember current settings. Compact mode always displays the audio readout.
 -  Adjusted the Dark accent to a less luminous blue (#76A7D6).
 -  Set the default playback update interval to 100 ms and the recovery backup interval to 300 seconds. Saved intervals still take precedence.
 -  Softened Light, separated list and form surfaces, and refreshed native captions when switching themes. Applied Segoe UI and consistent tab, button and combo box styling.
 -  Added Backspace, F13–F15, OEM plus and minus, and four numeric keypad operators to all hotkey selectors. Renamed Monitor interval to Update interval and aligned the notification volume slider.
 -  Show audio details on Main and switch the queue between filenames and full paths. Grouped the destination selector and Add song button in a dedicated panel.
 -  Drag long titles to read any section, click to pause or resume scrolling, or double-click to restart from the beginning. Switching between Main and compact mode restarts scrolling.
 -  Expanded the directory fields in Directory Manager and reorganized About and its links.

#### 🛠️ Fixes:
 -  Read error text directly from the active palette instead of using identical conditional branches. Gave Evergreen a warmer error color distinct from Midnight.
 -  Reduced flicker by buffering custom controls, tab pages, panels, combo boxes, list headers and spinners. Limited focus repaints to the selected tab and avoided painting plain borders twice.
 -  Avoided redundant slider range updates during playback and started both timers after restoring preferences.
 -  Matched panel and control dimensions within each layout pair. Moved the Layout 3 volume percentage to the right of its slider and kept the Destination arrow visible in Layouts 6 and 8.
 -  Standardized seek thumbs at 29 × 10 and volume thumbs at 7 × 13 horizontally or 13 × 7 vertically. Preserved the clickable area along the rail while excluding invisible padding beyond its ends.
 -  Kept transport and seeking fixed when swapping the fader in Layouts 5–6. Matched visible rail lengths in Layouts 7–10 and aligned their right ends in Layouts 11–12.
 -  Fixed wheel steps bouncing back within the last five seconds when advancing is enabled. Prevented premature skips in the last few seconds and repeated skips while waiting for the playback monitor to refresh. With skipping disabled, the slider returns to the monitored position.
 -  Corrected theme selection and deferred theme changes until native input processing completes. Matched the selected tab to the form and aligned combo box borders and hover states.
 -  Restored the original Undo and Redo icons beside Send, centered the playback icons and removed slider focus rectangles. Matched Add song and Send to the Directory Manager Add button.
 -  Corrected title dragging after mouse capture changes and prevented partially completed send operations from reporting full success.

#### 🌟 Development infrastructure:
 -  Updated the README and synchronized project instructions for layouts, rendering, settings, Winamp integration and regression testing. Added coverage for Main sizing, saved visibility and palette-specific errors.
 -  Added Windows regression tests for double buffering and tab focus invalidation.
 -  Expanded English XML documentation and xUnit v3 regression coverage for layout dimensions and DPI scaling, compact mode, destination bounds, saved preferences, seek endpoints, queue display and theme changes.

## v2.4.1

The following describes the current implementation; it is not a reconstruction of changes between earlier releases.

#### 🚀 Features:
 -  Winamp playback monitoring and controls, with a queue for copying songs to predefined destination directories.
 -  Directory management, undo/redo, drag-and-drop audio files, and configurable hotkeys.
 -  Gray and Aero themes, compact mode, and an always-on-top option.
 -  Configurable file-copy behavior, sounds, monitoring interval, and recovery interval.
#### 🛠️ Fixes and safeguards present in the current version:
 -  Validated Winamp IPC playback values to prevent integer overflow on invalid responses.
 -  Validated destination paths and duplicate song/destination entries.
 -  Replaced legacy BinaryFormatter recovery data with a validated plain-text format.
 -  Processed file-copy jobs on a background thread.
#### 🌟 Development infrastructure:
 -  xUnit v3 tests for .NET Framework 4.8 and .NET 10.
 -  Repository documentation and CI configuration adapted to the actual solution.

Earlier release history is not available in this repository.
