#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.IO
Imports System.Text

Imports Winamp_Song_Sender
Imports Winamp_Song_Sender.Core
Imports WinampSongSender.Tests.Infrastructure

Imports Xunit

#End Region

Namespace Global.WinampSongSender.Tests.Tools

    ''' <summary>Verifies playlist path decoding and its use by the copy operation.</summary>
    <Trait("Category", "General")>
    Public NotInheritable Class WinampPlaylistPathTests

        ''' <summary>Initializes a new instance of the <see cref="WinampPlaylistPathTests"/> class.</summary>
        Public Sub New()
        End Sub

        ''' <summary>An unavailable playlist position must not read Winamp memory or retain a stale path.</summary>
        <Fact>
        Public Sub UnavailablePosition_ClearsPreviousPath()
            Dim result As String = "C:\previous.mp3"
            Assert.False(WinampInfo.TryGetFileName(-1, result))
            Assert.Null(result)
        End Sub

        ''' <summary>Preserves the non-ANSI name and ignores data after the wide terminator.</summary>
        <Fact>
        Public Sub UnicodePlaylistPath_CopiesWithOriginalFileName()
            Using tmp As New TemporaryDirectory()
                Const fileName As String = "Aħna - Synthetic track.mp3"
                Dim source As String = tmp.CreateFile(fileName, "audio fixture")
                Dim buffer As Byte() = Encoding.Unicode.GetBytes($"{source}{vbNullChar}Unused")
                Dim decoded As String = WinampInfo.DecodePlaylistPath(buffer, buffer.Length, isUnicode:=True)

                Assert.Equal(source, decoded)
                Dim destination As String = FileSender.SendFile(decoded, tmp.Combine("destination"), createDirectory:=True, overwrite:=False)
                Assert.Equal(fileName, Path.GetFileName(destination))
                Assert.Equal("audio fixture", File.ReadAllText(destination))
            End Using
        End Sub

        ''' <summary>A partial read must include both bytes of the wide terminator.</summary>
        <Fact>
        Public Sub UnicodePlaylistPath_RejectsIncompleteTerminator()
            Dim buffer As Byte() = Encoding.Unicode.GetBytes($"C:\song.mp3{vbNullChar}")
            Assert.Throws(Of InvalidOperationException)(
                Function() WinampInfo.DecodePlaylistPath(buffer, buffer.Length - 1, isUnicode:=True))
        End Sub

        ''' <summary>Retains the single-byte terminator for older players.</summary>
        <Fact>
        Public Sub AnsiPlaylistPath_DecodesLegacyPath()
            Const path As String = "C:\song.mp3"
            Dim buffer As Byte() = Encoding.ASCII.GetBytes($"{path}{vbNullChar}Unused")

            Assert.Equal(path, WinampInfo.DecodePlaylistPath(buffer, path.Length + 1, isUnicode:=False))
        End Sub

    End Class

End Namespace
