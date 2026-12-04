Option Explicit On
Option Strict On
Option Infer Off

Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="AudioFileFilter"/>.
    ''' </summary>
    Public NotInheritable Class AudioFileFilterTests

        ''' <summary>Accepts supported audio extensions.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        <Theory>
        <InlineData("C:\Music\song.mp3")>
        <InlineData("C:\Music\SONG.MP3")>
        <InlineData("C:\Music\track.Flac")>
        <InlineData("C:\Music\a.b.c\track.wav")>
        <InlineData("/home/user/track.ogg.mp3")>
        Public Sub IsSupportedAudioFile_SupportedExtensions_ReturnsTrue(path As String)
            Assert.True(AudioFileFilter.IsSupportedAudioFile(path))
        End Sub

        ''' <summary>Rejects unknown and missing extensions.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        <Theory>
        <InlineData("C:\Music\cover.jpg")>
        <InlineData("C:\Music\README")>
        <InlineData("C:\Music.mp3\README")>
        <InlineData("C:\Music\song.mp3.txt")>
        <InlineData("")>
        Public Sub IsSupportedAudioFile_UnsupportedOrMissingExtension_ReturnsFalse(path As String)
            ' Files without extension used to crash with ArgumentOutOfRangeException (Substring(-1)).
            Assert.False(AudioFileFilter.IsSupportedAudioFile(path))
        End Sub

        ''' <summary>Rejects a null file name.</summary>
        <Fact>
        Public Sub IsSupportedAudioFile_Nothing_Throws()
            Assert.Throws(Of ArgumentNullException)(Function() AudioFileFilter.IsSupportedAudioFile(Nothing))
        End Sub

        ''' <summary>Checks callers cannot mutate the supported extension set.</summary>
        <Fact>
        Public Sub GetSupportedExtensions_ReturnsDefensiveCopy()
            Dim first As String() = AudioFileFilter.GetSupportedExtensions()
            Assert.Contains(".mp3", first)
            first(0) = ".exe"
            Assert.DoesNotContain(".exe", AudioFileFilter.GetSupportedExtensions())
        End Sub

    End Class

End Namespace
