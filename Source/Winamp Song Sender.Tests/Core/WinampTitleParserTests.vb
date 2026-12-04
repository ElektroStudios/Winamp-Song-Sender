Option Explicit On
Option Strict On
Option Infer Off

Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="WinampTitleParser"/>.
    ''' </summary>
    Public NotInheritable Class WinampTitleParserTests

        ''' <summary>Checks representative player captions.</summary>
        ''' <param name="raw">Unparsed setting or media text.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData("12. Artist - Song - Winamp", "Artist - Song")>
        <InlineData("Artist - Song - Winamp", "Artist - Song")>
        <InlineData("  3. Artist - Song - Winamp  ", "Artist - Song")>
        <InlineData("1. Artist - Song", "Artist - Song")>
        <InlineData("12. Artist - Song - Winamp [Paused]", "Paused")>
        <InlineData("12. Artist - Song - Winamp [Stopped]", "Stopped")>
        <InlineData("Winamp 5.666 Build 3516", "Winamp 5.666 Build 3516")>
        <InlineData("", "")>
        Public Sub Parse_KnownTitles(raw As String, expected As String)
            Assert.Equal(expected, WinampTitleParser.Parse(raw))
        End Sub

        ''' <summary>Preserves bracketed text within a song name.</summary>
        <Fact>
        Public Sub Parse_BracketsInsideSongName_AreKept()
            Assert.Equal("Artist - Song [Live]", WinampTitleParser.Parse("5. Artist - Song [Live] - Winamp"))
        End Sub

        ''' <summary>Separates player status from brackets in the title.</summary>
        <Fact>
        Public Sub Parse_BracketsInsideSongName_WithStatus_ReturnsStatus()
            Assert.Equal("Paused", WinampTitleParser.Parse("5. Artist - Song [Live] - Winamp [Paused]"))
        End Sub

        ''' <summary>Removes only the final player suffix.</summary>
        <Fact>
        Public Sub Parse_SongNameContainingWinampSuffix_OnlyLastSuffixRemoved()
            Assert.Equal("Tribute - Winamp Song", WinampTitleParser.Parse("7. Tribute - Winamp Song - Winamp"))
        End Sub

        ''' <summary>Preserves a prefix that is not a numeric track index.</summary>
        <Fact>
        Public Sub Parse_NumberLikePrefixWithoutDigitsOnly_IsKept()
            Assert.Equal("Mr. Big - Song", WinampTitleParser.Parse("Mr. Big - Song - Winamp"))
        End Sub

        ''' <summary>Keeps decimal text after removing the track number.</summary>
        <Fact>
        Public Sub Parse_DecimalInsideTitle_OnlyLeadingTrackNumberRemoved()
            Assert.Equal("2.0 - Remix", WinampTitleParser.Parse("1. 2.0 - Remix - Winamp"))
        End Sub

        ''' <summary>Rejects a null player caption.</summary>
        <Fact>
        Public Sub Parse_Nothing_ThrowsArgumentNullException()
            Assert.Throws(Of ArgumentNullException)(Function() WinampTitleParser.Parse(Nothing))
        End Sub

    End Class

End Namespace
