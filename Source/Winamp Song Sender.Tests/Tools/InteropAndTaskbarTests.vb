Option Explicit On
Option Strict On
Option Infer Off

Imports System.Reflection
Imports System.Runtime.InteropServices
Imports Xunit
Imports Winamp_Song_Sender
Imports TaskbarHelper = Winamp_Song_Sender.Tools.WindowsApiCodePackHelper.TaskbarProgressbar

Namespace Global.WinampSongSender.Tests.Tools

    ''' <summary>
    ''' Tests for the Winamp interop structures and the taskbar progress helper.
    ''' </summary>
    Public NotInheritable Class InteropAndTaskbarTests

        ''' <summary>Checks COPYDATASTRUCT offsets and size for the active architecture.</summary>
        <Fact>
        Public Sub CopyDataStruct_HasNativeLayoutForCurrentProcessBitness()
            Dim structType As Type = GetType(clsWACC).GetNestedType("COPYDATASTRUCT", BindingFlags.NonPublic)
            ' Native COPYDATASTRUCT = { ULONG_PTR dwData; DWORD cbData; PVOID lpData; }
            Dim expected As Integer = If(IntPtr.Size = 8, 24, 12)
            Assert.Equal(expected, Marshal.SizeOf(structType))
            Assert.Equal(If(IntPtr.Size = 8, 16, 8), Marshal.OffsetOf(structType, "lpData").ToInt32())
        End Sub

        ''' <summary>Checks that the controller exposes an attach-only entry point.</summary>
        <Fact>
        Public Sub WinampController_HasAttachMethodThatDoesNotLaunchWinamp()
            Dim method As MethodInfo = GetType(clsWACC).GetMethod("Attach", BindingFlags.Instance Or BindingFlags.Public, Nothing, Type.EmptyTypes, Nothing)
            Assert.NotNull(method)
            Assert.Equal(GetType(Boolean), method.ReturnType)
        End Sub

        ''' <summary>Guards against shared mutable WinampInfo state.</summary>
        <Fact>
        Public Sub WinampInfo_HasNoSharedMutableState()
            ' The old implementation kept the buffer and handles in Shared fields (stale data, not thread-safe).
            Dim fields As FieldInfo() = GetType(WinampInfo).GetFields(BindingFlags.Static Or BindingFlags.NonPublic Or BindingFlags.Public)
            For Each field As FieldInfo In fields
                Assert.True(field.IsLiteral OrElse field.IsInitOnly, $"Mutable shared field found: {field.Name}")
            Next
        End Sub

        ''' <summary>Checks taskbar progress range validation.</summary>
        <Fact>
        Public Sub TaskbarProgress_ValidatesRanges()
            ' Pure validation: it never touches the Windows taskbar (which requires a main window) nor the shared state.
            TaskbarHelper.ValidateCurrentValue(0, 10)
            TaskbarHelper.ValidateCurrentValue(10, 10)
            Assert.Throws(Of ArgumentOutOfRangeException)(Sub() TaskbarHelper.ValidateCurrentValue(11, 10))
            Assert.Throws(Of ArgumentOutOfRangeException)(Sub() TaskbarHelper.ValidateCurrentValue(-1, 10))

            TaskbarHelper.ValidateMaximumValue(10, 10)
            Assert.Throws(Of ArgumentOutOfRangeException)(Sub() TaskbarHelper.ValidateMaximumValue(0, 0))
            ' Lowering the maximum below the current value must be done explicitly in the right order.
            Assert.Throws(Of InvalidOperationException)(Sub() TaskbarHelper.ValidateMaximumValue(5, 10))
        End Sub

    End Class

End Namespace
