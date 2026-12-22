Option Explicit On
Option Strict On
Option Infer Off

Imports Winamp_Song_Sender.UserInterface
Imports Xunit

Namespace UserControls

    ''' <summary>Checks the formatting applied to the playlist counter readout.</summary>
    Public NotInheritable Class PlaylistCounterTests

        ''' <summary>Formats the current and total entries with en-US grouping and the optional separator.</summary>
        <Fact>
        Public Sub FormatPlaylistCounter_UsesEnUsGroupingAndSeparator()
            Assert.Equal("87 / 267", Main.FormatPlaylistCounter(86, 267, False))
            Assert.Equal("1,482 / 12,345 | ", Main.FormatPlaylistCounter(1481, 12345, True))
        End Sub

        ''' <summary>Handles unavailable and empty playlists without misleading values.</summary>
        <Fact>
        Public Sub FormatPlaylistCounter_HandlesUnavailableAndEmptyPlaylists()
            Assert.Equal("— / —", Main.FormatPlaylistCounter(-1, -1, False))
            Assert.Equal("— / 267 | ", Main.FormatPlaylistCounter(-1, 267, True))
            Assert.Equal("0 / 0", Main.FormatPlaylistCounter(-1, 0, False))
        End Sub

    End Class

End Namespace
