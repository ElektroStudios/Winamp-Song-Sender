#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic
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

        ''' <summary>Playing and paused reads must use the dedicated loaded file IPC, not the shared playlist text buffer.</summary>
        <Fact>
        Public Sub PlayingFileAddress_DoesNotRequestPlaylistText()
            Dim messages As New List(Of Integer)()
            Dim isUnicode As Boolean
            Dim address As IntPtr = WinampInfo.GetFileNameAddress(New IntPtr(42), New IntPtr(101), True,
                Function(hWnd As IntPtr, message As Integer, argument As IntPtr, command As IntPtr) As IntPtr
                    Assert.Equal(New IntPtr(42), hWnd)
                    Assert.Equal(&H400, message)
                    Assert.Equal(IntPtr.Zero, argument)
                    messages.Add(command.ToInt32())
                    Return New IntPtr(1000)
                End Function, isUnicode)

            Assert.Equal(New Integer() {3031}, messages.ToArray())
            Assert.Equal(New IntPtr(1000), address)
            Assert.True(isUnicode)
        End Sub

        ''' <summary>Older players fall back to the original Unicode playlist request when the loaded file IPC is unavailable.</summary>
        <Theory>
        <InlineData(0)>
        <InlineData(1)>
        Public Sub UnsupportedPlayingFileAddress_FallsBackToWidePlaylist(unsupportedResult As Integer)
            Dim messages As New List(Of Integer)()
            Dim isUnicode As Boolean
            Dim address As IntPtr = WinampInfo.GetFileNameAddress(New IntPtr(42), New IntPtr(101), True,
                Function(hWnd As IntPtr, message As Integer, argument As IntPtr, command As IntPtr) As IntPtr
                    Dim ipc As Integer = command.ToInt32()
                    messages.Add(ipc)
                    If ipc = 3031 Then Return New IntPtr(unsupportedResult)
                    Assert.Equal(New IntPtr(101), argument)
                    Return New IntPtr(2000)
                End Function, isUnicode)

            Assert.Equal(New Integer() {3031, 214}, messages.ToArray())
            Assert.Equal(New IntPtr(2000), address)
            Assert.True(isUnicode)
        End Sub

        ''' <summary>When stopped, keep the selected playlist entry and legacy ANSI fallback.</summary>
        <Fact>
        Public Sub StoppedFileAddress_UsesPlaylistAndAnsiFallback()
            Dim messages As New List(Of Integer)()
            Dim isUnicode As Boolean
            Dim address As IntPtr = WinampInfo.GetFileNameAddress(New IntPtr(42), New IntPtr(101), False,
                Function(hWnd As IntPtr, message As Integer, argument As IntPtr, command As IntPtr) As IntPtr
                    Dim ipc As Integer = command.ToInt32()
                    messages.Add(ipc)
                    Assert.Equal(New IntPtr(101), argument)
                    Return If(ipc = 214, New IntPtr(1), New IntPtr(3000))
                End Function, isUnicode)

            Assert.Equal(New Integer() {214, 211}, messages.ToArray())
            Assert.Equal(New IntPtr(3000), address)
            Assert.False(isUnicode)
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
                Assert.Equal("audio fixture", File.ReadAllText(destination, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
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
