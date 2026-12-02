# Existing xUnit v3 tests and verification

## Actual projects
- `Source/Winamp Song Sender.Tests/Winamp Song Sender.Tests.vbproj`: SDK-style, net48;net10.0, OutputType Exe, IsTestProject true, xunit.v3 4.0.3, xunit.runner.visualstudio 4.0.1 (PrivateAssets all), Microsoft.NET.Test.Sdk 18.12.0. Option Strict/Explicit On, Infer Off, Compare Binary. RootNamespace WinampSongSender.Tests for net48; Winamp_Song_Sender for net10.0. Production InternalsVisibleTo("Winamp Song Sender.Tests").
- net48 references real app (SkipGetTargetFrameworkProperties, GlobalPropertiesToRemove TargetFramework;TargetFrameworks), framework WinForms/Drawing, ReferenceAssemblies.net48 1.0.3, System.Collections.Immutable 11.0.0, System.Memory 4.6.3, System.Numerics.Vectors 4.6.1, System.Reflection.Metadata 11.0.0 and Unsafe 6.1.2. Preserve binding redirects. Do not migrate the application merely to simplify testing.
- net10.0 links real Core/*.vb except HotkeySerializer and Tools/INI_Manager.vb. Removes HotkeySerializerTests, UserControls/**, InteropAndTaskbarTests, SortListViewTests and TripleClickTests. No copied algorithms or duplicate production definitions. Portable checks cannot prove net48 API compatibility, correct resource serialization, native interop behavior, or UI appearance.
- Source count: 111 Fact, 24 Theory and 135 InlineData attributes across 17 test classes/files (plus TemporaryDirectory fixture). net10 subset 65 Fact, 20 Theory, 110 InlineData. These are static counts, not runner discovery/passing totals. Do not invent a fresh pass count; historical conversation reports 11 added IPC cases, static-only edits, and a palette assertion failure since corrected in source.

| Test class | Focus |
|---|---|
| AudioFileFilterTests | supported suffix, case, dots in paths |
| DisplayFormatterTests | duration and percent boundaries |
| FileSenderTests | copy, overwrite, missing files/directories and same path |
| HotkeySerializerTests | serialized hotkeys and matching |
| RecoveryStoreTests | format, rejection and snapshot lifecycle |
| SendToDirectoryCollectionTests | uniqueness, exact lookup/removal, serialization |
| SettingValueParserTests | malformed and out-of-range values |
| SortTextComparerTests | portable sorting |
| WinampIpcResultTests | 11 scalar normalization cases |
| WinampTitleParserTests | playlist prefix, suffix and bracket handling |
| WindowsPathValidatorTests | drive/UNC/invalid syntax |
| IniManagerTests | exact keys, values, malformed arguments |
| InteropAndTaskbarTests | COPYDATASTRUCT layout, Attach signature, stateless WinampInfo fields, progress range |
| SortListViewTests | native list comparison |
| TripleClickTests | native click semantics |
| ListViewElektroTests | item/history operations |
| ThemeRegressionTests | Gray/Aero, state/geometry and enlarged inputs |

## Procedure
Use installed supported tools and current source. Commands below are local verification examples, not mandatory pipeline configuration. If static-only, omit restore/build/test. On Windows with VS MSBuild and suitable .NET 10 SDK:
```powershell
msbuild 'Source\Winamp Song Sender.sln' /restore /p:Configuration=Release
dotnet test 'Source\Winamp Song Sender.Tests\Winamp Song Sender.Tests.vbproj' -c Release -f net48
dotnet test 'Source\Winamp Song Sender.Tests\Winamp Song Sender.Tests.vbproj' -c Release -f net10.0
```
On a non-Windows host with the required SDK, run the last command only as the portable baseline. Check actual exit codes, runner discovery and results (including zero tests, failed, skipped); collect TRX or runner output if supported. Never report a source-linked harness as a Windows build, or reflection as actual behavior. Do not run the executable against a real playlist.

## Regression strategy
- Prefer boundary, error, state-transition and mutation-sensitive cases over happy-path-only tests. Use actual production helpers; do not test duplicated logic or substitute a test-only comparer. Keep test namespaces aligned, Category=General traits for new tests when appropriate; preserve existing test runner and platform partition.
- TemporaryDirectory creates isolated fixtures. Test actual file effects and content, not only exception types. No real INI/Recover.tmp, user's music, external network paths, process launch, playback, taskbar or audio side effects. A mock/isolated process is preferable for IPC and copy orchestration. Use bounded waits, cleanup in Finally and independent test data.
- WinForms tests run STA; ThemeRegressionTests.RunOnSta uses background thread, 15-second Join, ExceptionDispatchInfo propagation, Using-owned controls and actual handles. A timeout does not terminate the worker; avoid unbounded blocking. Preserve native keyboard behavior, DPI, theme switching and designer loading. Visual checks on Windows are separate: normal/compact, enlarged text, selected/disabled/focus/read-only, list/header and textbox borders, combo/numeric editor, monitor status and recovery, snap/restore and send active.
- Missing high-value coverage: synthetic changing track samples and timeout/stale identity, unknown/zero/overflow IPC end-to-end, late duplicate send targets and copy errors, directory deletion through undo while in use, unresolved jobs/no-success accounting, recovery crash windows, mode transition state preservation and paint resource lifetime. Test `Main` only with isolated settings and fake player/worker boundaries, never initialize real default instance merely to access helpers.
