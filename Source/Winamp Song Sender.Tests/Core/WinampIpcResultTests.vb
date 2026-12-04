Option Explicit On
Option Strict On
Option Infer Off

Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>Regression tests for scalar Winamp IPC results across process architectures.</summary>
    Public NotInheritable Class WinampIpcResultTests

        ''' <summary>Checks that invalid IPC values map to the unavailable sentinel without overflow.</summary>
        ''' <param name="rawValue">Raw result returned by the player.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData(0L, 0)>
        <InlineData(30000L, 30000)>
        <InlineData(2147483647L, 2147483647)>
        <InlineData(-1L, -1)>
        <InlineData(-2L, -1)>
        <InlineData(2147483648L, -1)>
        <InlineData(4294967295L, -1)>
        <InlineData(4294967296L, -1)>
        <InlineData(4294997296L, -1)>
        <InlineData(Long.MinValue, -1)>
        <InlineData(Long.MaxValue, -1)>
        Public Sub NormalizeNonNegative_ReturnsValueOrUnavailable(rawValue As Long, expected As Integer)
            Assert.Equal(expected, WinampIpcResult.NormalizeNonNegative(rawValue))
        End Sub

    End Class

End Namespace
