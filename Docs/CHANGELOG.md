# Winamp Song Sender Change Log 📋

## v2.5.0 *(current)* 🆕

#### 🚀 Features:
 -  Added Light, Gray, Dark, and System themes with a consistent tab, combo box, and button design.
 -  Redesigned the Main tab with audio metadata, a filename-only queue view, and Close controls and Wide strip playback layouts.
 -  Added a scrolling track title in Main and compact mode. Drag it to read any part of the title, click to pause or resume, or double-click to restart automatic scrolling from the beginning. Switching window modes also restarts scrolling.
 -  Reworked Directory Manager, Options, and About, including wider directory fields, Segoe UI typography, and explicit NONE defaults for unassigned hotkeys.
#### 🛠️ Fixes:
 -  Corrected theme selection and deferred theme changes until native input processing completes.
 -  Restored the original Undo and Redo icons next to Send, centered the playback glyphs, and removed focus rectangles from the sliders.
 -  Placed volume above seek in Close controls and matched Add song and Send to the Directory Manager Add button colors.
#### 🌟 Development infrastructure:
 -  Added xUnit v3 regression coverage for queue display, playback layout, and theme changes.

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
