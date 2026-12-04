# Winamp Song Sender

## Mandatory project skill
Use `winamp-song-sender` for all development, review, fixes, refactoring, tests, UI, documentation and release preparation in this repository. Select exactly one local copy, using native discovery when available:
- OpenAI Codex: `.agents/skills/winamp-song-sender/SKILL.md`.
- Claude Code: `.claude/skills/winamp-song-sender/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never load both copies simultaneously. Resolve references relative to the selected SKILL.md. Report missing instructions; do not invent compliance.

## Non-negotiable requirements
- Read the complete coding standards, repository reference, and all task-relevant references. Explicit current owner instructions and verified project contracts override generic defaults.
- Treat `Source/` as the authority for current application behavior. Compare the supplied archive with the latest working tree. An archive of agent instructions can omit Source and Docs. Preserve newer code and user edits, and state which revision was actually built.
- Preserve the classic net48 WinForms application and the existing xUnit v3 net48/net10.0 test split. Never treat a portable source-linked test run as a Windows application build or native/UI verification.
- Monitor existing Winamp instances without launching them; preserve pointer-sized IPC, explicit unavailable states and unit/range validation. Do not send playback commands from control synchronization or use stale track data as a valid new song.
- Keep songs as copies, not moves; destination-entry deletion is metadata-only. Preserve source files, explicit overwrite policy, pending queue entries after failures, exact duplicate comparisons and plain-text recovery. Never restore BinaryFormatter deserialization.
- Preserve the live control instances across compact mode transitions, the eight palette identities and native editing behavior, iterative theme traversal, independent Undo/Redo enabled states, editing and native control semantics. Do not expand the send/close/cancel contract without authorization.
- Use synthetic audio/files and fake IPC in ordinary tests; no real media library, running player, user settings or real taskbar/process effects. Respect static-only requests and report actual build/test counts and limitations.
- Preserve uncommitted changes. Never commit, push, publish or release without explicit authorization. Keep technical copies byte-identical. Private NOTES.md is local only; never use its links as technical instructions, stage it, or copy it to shared files. Do not edit .gitignore for it.

## Working on 2.5.0

- Build the classic VB WinExe in `Source/Winamp Song Sender`. Use the solution and the separate `Winamp Song Sender.Tests` project. Keep Strict and Explicit On, Infer Off, English identifiers and UI, and English XML documentation for public, friend and private methods. Preserve designer resources and explicit Compile entries.
- Read the project references before editing. Main owns events and mode transitions. Core/PlaybackLayout.vb owns persisted IDs, playback geometry, hit testing, seek policy and MainDetailsPlan. UI painting belongs to UserInterface/Appearance and UserControls/ListView_Elektro.vb.
- Main starts on Layout 1 with Midnight and Show details enabled. The details toggle hides File, Dir and Info only on Main. Compact always shows the audio value below the title. Preserve the window width, existing control instances and saved normal geometry.
- Check all seven layout pairs, scaled geometry and both thumb orientations. Preserve the middle of each rail as a usable mouse target. Playback polling, resets and layout changes must never issue Next or seek commands.
- Keep theme selection deferred, the caption synchronized and rendering buffered. Preserve stable INI IDs and the previous settings when changing display order. New defaults are 100 ms for updates and 300 seconds for backups.
- Run the relevant xUnit v3 targets and report actual counts per target. Perform a separate Windows visual check when possible. Record unverified risks, especially native paint, focus, rapid wheel input and live Winamp timing.
- Keep cumulative work under `Docs/CHANGELOG.md` v2.5.0 until a version change is requested. Maintain both technical instruction trees byte-for-byte, including every new reference. Exclude private notes.
