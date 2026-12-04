Option Explicit On
Option Strict On
Option Infer Off

Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="WindowsPathValidator"/>. Results must not depend on the operating system.
    ''' </summary>
    Public NotInheritable Class WindowsPathValidatorTests

        ''' <summary>Accepts supported Windows directory forms.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        <Theory>
        <InlineData("C:\")>
        <InlineData("C:\Music")>
        <InlineData("c:\Music\Rock\")>
        <InlineData("D:\My Music\Rock & Roll\A=B")>
        <InlineData("\\server\share")>
        <InlineData("\\server\share\Music")>
        Public Sub IsValidDirectoryPath_ValidPaths(path As String)
            Assert.True(WindowsPathValidator.IsValidDirectoryPath(path))
        End Sub

        ''' <summary>Rejects malformed directory paths.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        <Theory>
        <InlineData("")>
        <InlineData("Music")>
        <InlineData("C:")>
        <InlineData("C:Music")>
        <InlineData("1:\Music")>
        <InlineData("C:\Mu|sic")>
        <InlineData("C:\Mu<sic")>
        <InlineData("C:\Mu""sic")>
        <InlineData("C:\Mu?sic")>
        <InlineData("C:\Mu*sic")>
        <InlineData("C:\Music\a:b")>
        <InlineData("C:\Music\\Rock")>
        <InlineData("C:\Music/Rock")>
        <InlineData("\\server")>
        <InlineData("\\server\")>
        <InlineData("http://host/stream")>
        Public Sub IsValidDirectoryPath_InvalidPaths(path As String)
            Assert.False(WindowsPathValidator.IsValidDirectoryPath(path))
        End Sub

        ''' <summary>Rejects embedded control characters.</summary>
        <Fact>
        Public Sub IsValidDirectoryPath_ControlCharacter_IsInvalid()
            Assert.False(WindowsPathValidator.IsValidDirectoryPath($"C:\Mu{ControlChars.Tab}sic"))
        End Sub

        ''' <summary>Distinguishes absolute file paths from incomplete paths.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData("C:\Music\song.mp3", True)>
        <InlineData("C:\song.mp3", True)>
        <InlineData("\\server\share\song.mp3", True)>
        <InlineData("http://radio.example.com:8000/stream", False)>
        <InlineData("C:\Music\", False)>
        <InlineData("song.mp3", False)>
        Public Sub IsAbsoluteFilePath(path As String, expected As Boolean)
            Assert.Equal(expected, WindowsPathValidator.IsAbsoluteFilePath(path))
        End Sub

        ''' <summary>Checks file and parent directory extraction.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        ''' <param name="expectedDirectory">Expected directory portion.</param>
        ''' <param name="expectedFile">Expected file portion.</param>
        <Theory>
        <InlineData("C:\Music\Rock\song.mp3", "C:\Music\Rock", "song.mp3")>
        <InlineData("C:\song.mp3", "C:\", "song.mp3")>
        <InlineData("\\server\share\song.mp3", "\\server\share", "song.mp3")>
        Public Sub GetDirectoryNameAndFileName(path As String, expectedDirectory As String, expectedFile As String)
            Assert.Equal(expectedDirectory, WindowsPathValidator.GetDirectoryName(path))
            Assert.Equal(expectedFile, WindowsPathValidator.GetFileName(path))
        End Sub

        ''' <summary>Rejects streaming URLs as local directory paths.</summary>
        <Fact>
        Public Sub GetDirectoryName_StreamUrl_ThrowsArgumentException()
            ' Substring(0, LastIndexOf("\")) used to throw ArgumentOutOfRangeException on every monitor tick for streams.
            Assert.Throws(Of ArgumentException)(Function() WindowsPathValidator.GetDirectoryName("http://host/stream"))
        End Sub

        ''' <summary>Checks null path validation.</summary>
        <Fact>
        Public Sub NullArguments_Throw()
            Assert.Throws(Of ArgumentNullException)(Function() WindowsPathValidator.IsValidDirectoryPath(Nothing))
            Assert.Throws(Of ArgumentNullException)(Function() WindowsPathValidator.IsAbsoluteFilePath(Nothing))
            Assert.Throws(Of ArgumentNullException)(Function() WindowsPathValidator.GetFileName(Nothing))
        End Sub

    End Class

End Namespace
