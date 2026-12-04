# Repository and engineering baseline

## Repository baseline

- Winamp Song Sender 2.5.0 uses AssemblyVersion and AssemblyFileVersion 2.5.0.0. Main and About use the first three components. Confirm these values against the working tree before any release.
- `Source/Winamp Song Sender.sln` contains a classic application and SDK-style tests. Core is part of the application. The source, project files and active resource references define runtime behavior. Reconcile the README, changelog and CI with that baseline without assuming an archive represents a complete Git checkout.
- Respect existing line endings, BOM and .gitattributes. Preserve user changes, local gTrackBar references and the designer/resx relationship. Do not package local notes, temporary build overrides, bin/obj or user data.

## Production
- `Source/Winamp Song Sender/Winamp Song Sender.vbproj`: classic VB WinExe, net48, AnyCPU, Prefer32Bit false, root namespace Winamp_Song_Sender, VB application framework, single instance. Option Strict On, Explicit On, Infer Off, Compare Binary. Maintain explicit Compile includes and designer support.
- Active PackageReference dependencies: Microsoft-WindowsAPICodePack-Shell 1.1.5, Microsoft.Win32.Registry 5.0.0, NAudio 2.4.0, Ookii.Dialogs.WinForms 4.0.0, System.Resources.Extensions 11.0.0, System.Security.AccessControl 6.0.1. Local `References/gTrackBar.dll` 1.0.8.0. Do not remove resource support or restore packages.config by analogy with unrelated projects. `GenerateResourceUsePreserializedResources=true` is in the conditional non-Windows FrameworkPathOverride property group; do not claim it is unconditional. Check the effective build configuration.
- `UserInterface/Main.vb` orchestrates monitor, directory management, send jobs, settings, recovery, compact layout, timers and native UI. `Main.Designer.vb` and resources define controls and sizes. Avoid replacing them with runtime-only control generation.
- `Core/` contains PlaybackLayout (layout choices, geometry, rail and settings logic), AudioFileFilter, DisplayFormatter, FileSender, HotkeySerializer, RecoveryEntry/Store, SendToDirectoryEntry/Collection, SettingValueParser, SortTextComparer, WindowsPathValidator, WinampTitleParser and WinampIpcResult. Keep pure logic independent of Form defaults and live player.
- `Tools/Winampcontrol.vb` (clsWACC) wraps native Winamp control; `WinampInfo.vb` reads current metadata. `INI_Manager`, SortListView, TripleClick, WindowSticker, CenteredMessageBox and WindowsApiCodePackHelper are local helpers; ListView_Elektro has its own active history management. Do not confuse the legacy UndoManager with the active list history.
- `UserInterface/Appearance/` owns ThemePalette, ThemeApplicator, NativePainting, ThemedButtons, ThemedInputs, ScrollingTitleLabel and ThemedTabControl. These are local implementations, not DevCase controls. Do not import unrelated painting architecture or theme policy.

## Targets and language
- Keep production net48 APIs available on both test targets. Modern `ThrowIf*` and char overloads already appear behind `#If NETCOREAPP Then`; preserve a valid net48 branch. Do not introduce Span/Memory or other modern-only APIs into shared net48 code. Use exact pointer widths and explicit types, checked numeric conversion, invariant formatting where intended, and ConfigureAwait(False) on non-UI continuations only.
- Preserve native WinForms behavior, English UI, existing named event handlers and settings format. Follow full coding standards for changed code, not mechanical modernization of untouched legacy classes. Report actual resource/build verification.
