# Winamp Song Sender Change Log 📋

## v2.4.1 *(current)* 🆕

Current source version (assembly and file version: `2.4.1.0`).

The following describes the current implementation; it is not a reconstruction of changes between earlier releases.

#### 🚀 Features:
    • Winamp playback monitoring and controls, with a queue for copying songs to predefined destination directories.
    • Directory management, undo/redo, drag-and-drop audio files, and configurable hotkeys.
    • Gray and Aero themes, compact mode, and an always-on-top option.
    • Configurable file-copy behavior, sounds, monitoring interval, and recovery interval.
#### 🛠️ Fixes and safeguards present in the current version:
    • Validated Winamp IPC playback values to prevent integer overflow on invalid responses.
    • Validated destination paths and duplicate song/destination entries.
    • Replaced legacy BinaryFormatter recovery data with a validated plain-text format.
    • Processed file-copy jobs on a background thread.
#### 🌟 Development infrastructure:
    • xUnit v3 tests for .NET Framework 4.8 and .NET 10.
    • Repository documentation and CI configuration adapted to the actual solution.

Earlier release history is not available in this repository.
