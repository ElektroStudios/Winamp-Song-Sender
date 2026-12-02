# Winamp Song Sender

## Mandatory project skill
Use `winamp-song-sender` for all development, review, fixes, refactoring, tests, UI, documentation and release preparation in this repository. Select exactly one local copy, using native discovery when available:
- OpenAI Codex: `.agents/skills/winamp-song-sender/SKILL.md`.
- Claude Code: `.claude/skills/winamp-song-sender/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never load both copies simultaneously. Resolve references relative to the selected SKILL.md. Report missing instructions; do not invent compliance. This specialized skill supersedes the generic `project-name` template for this project; do not load both or delete the template automatically.

## Non-negotiable requirements
- Read the complete coding standards, repository reference, and all task-relevant references. Explicit current owner instructions and verified project contracts override generic defaults.
- Treat `Source/` as the authority for current application behavior. Root documentation and automation configuration may still be under adaptation; never infer application contracts, dependency changes or release history from placeholders. Do not prescribe or alter repository templates unless asked.
- Preserve the classic net48 WinForms application and the existing xUnit v3 net48/net10.0 test split. Never treat a portable source-linked test run as a Windows application build or native/UI verification.
- Monitor existing Winamp instances without launching them; preserve pointer-sized IPC, explicit unavailable states and unit/range validation. Do not send playback commands from control synchronization or use stale track data as a valid new song.
- Keep songs as copies, not moves; destination-entry deletion is metadata-only. Preserve source files, explicit overwrite policy, pending queue entries after failures, exact duplicate comparisons and plain-text recovery. Never restore BinaryFormatter deserialization.
- Preserve the live control instances across compact mode transitions, Gray/Aero behavior, iterative theme traversal, independent Undo/Redo enabled states, editing and native control semantics. Do not expand the send/close/cancel contract without authorization.
- Use synthetic audio/files and fake IPC in ordinary tests; no real media library, running player, user settings or real taskbar/process effects. Respect static-only requests and report actual build/test counts and limitations.
- Preserve uncommitted changes. Never commit, push, publish or release without explicit authorization. Keep technical copies byte-identical. Private NOTES.md is local only; never use its links as technical instructions, stage it, or copy it to shared files. Do not edit .gitignore for it.
