Option Explicit On
Option Strict On
Option Infer Off

Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="DisplayFormatter"/>.
    ''' </summary>
    Public NotInheritable Class DisplayFormatterTests

        ''' <summary>Switching the source display preserves the exact path used for copying.</summary>
        ''' <param name="source">Original source path.</param>
        ''' <param name="expectedName">Expected file name without the directory.</param>
        <Theory>
        <InlineData("D:\Live\A & B.flac", "A & B.flac")>
        <InlineData("\\server\archive\A & B.flac", "A & B.flac")>
        <InlineData("E:/Music/Track.mp3", "Track.mp3")>
        <InlineData("Track.mp3", "Track.mp3")>
        Public Sub SourceDisplayRoundTrip(source As String, expectedName As String)
            Assert.Equal(expectedName, DisplayFormatter.GetQueueSourceText(source, True))
            Assert.Equal(source, DisplayFormatter.GetQueueSourceText(source, False))
        End Sub

        ''' <summary>Checks duration formatting across time boundaries.</summary>
        ''' <param name="milliseconds">Duration in milliseconds.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData(0L, "00:00:00")>
        <InlineData(999L, "00:00:00")>
        <InlineData(3725000L, "01:02:05")>
        <InlineData(86399000L, "23:59:59")>
        <InlineData(90000000L, "25:00:00")>
        <InlineData(360000000L, "100:00:00")>
        Public Sub FormatDuration_KnownValues(milliseconds As Long, expected As String)
            Assert.Equal(expected, DisplayFormatter.FormatDuration(milliseconds))
        End Sub

        ''' <summary>Rejects a negative duration.</summary>
        <Fact>
        Public Sub FormatDuration_Negative_Throws()
            ' Winamp returns -1 as the length of internet streams.
            Assert.Throws(Of ArgumentOutOfRangeException)(Function() DisplayFormatter.FormatDuration(-1000L))
        End Sub

        ''' <summary>Checks percentage calculations against expected values.</summary>
        ''' <param name="current">Number of completed units.</param>
        ''' <param name="total">Total number of units.</param>
        ''' <param name="keepDecimals">Whether to retain fractional digits.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData(1.0R, 3.0R, False, 33.0R)>
        <InlineData(2.0R, 3.0R, False, 67.0R)>
        <InlineData(1.0R, 8.0R, False, 13.0R)>
        <InlineData(1.0R, 8.0R, True, 12.5R)>
        <InlineData(0.0R, 5.0R, False, 0.0R)>
        <InlineData(5.0R, 5.0R, False, 100.0R)>
        Public Sub CalculatePercentage_KnownValues(current As Double, total As Double, keepDecimals As Boolean, expected As Double)
            Assert.Equal(expected, DisplayFormatter.CalculatePercentage(current, total, keepDecimals), 0.0000001R)
        End Sub

        ''' <summary>Rejects invalid progress ranges.</summary>
        ''' <param name="current">Number of completed units.</param>
        ''' <param name="total">Total number of units.</param>
        <Theory>
        <InlineData(1.0R, 0.0R)>
        <InlineData(1.0R, -2.0R)>
        <InlineData(-1.0R, 2.0R)>
        <InlineData(3.0R, 2.0R)>
        <InlineData(Double.NaN, 2.0R)>
        <InlineData(1.0R, Double.PositiveInfinity)>
        Public Sub CalculatePercentage_InvalidArguments_Throw(current As Double, total As Double)
            Assert.Throws(Of ArgumentOutOfRangeException)(Function() DisplayFormatter.CalculatePercentage(current, total, False))
        End Sub

    End Class

End Namespace
