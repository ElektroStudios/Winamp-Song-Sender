Option Explicit On
Option Strict On
Option Infer Off

Imports System.IO
Imports Xunit
Imports WinampSongSender.Tests.Infrastructure
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="FileSender"/>.
    ''' </summary>
    Public NotInheritable Class FileSenderTests

        ''' <summary>Checks availability before and after sending and when switching targets.</summary>
        <Fact>
        Public Sub DestinationFileExists_FollowsActualCopyTarget()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("src\song.mp3", "data")
                Dim first As String = tmp.Combine("first")
                Dim second As String = tmp.Combine("second")
                Assert.False(FileSender.DestinationFileExists(source, first))
                Dim copied As String = FileSender.SendFile(source, first, createDirectory:=True, overwrite:=False)
                Assert.True(FileSender.DestinationFileExists(source, $"  {first}  "))
                Assert.False(FileSender.DestinationFileExists(source, second))
                File.Delete(copied)
                Assert.False(FileSender.DestinationFileExists(source, first))
                Assert.True(File.Exists(source))
            End Using
        End Sub

        ''' <summary>Checks copying into an existing directory.</summary>
        <Fact>
        Public Sub SendFile_CopiesIntoExistingDirectory()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("src\song.mp3", "data")
                Dim destinationDirectory As String = tmp.Combine("dst")
                Directory.CreateDirectory(destinationDirectory)

                Dim copied As String = FileSender.SendFile(source, destinationDirectory, createDirectory:=False, overwrite:=False)

                Assert.Equal(Path.Combine(destinationDirectory, "song.mp3"), copied)
                Assert.Equal("data", File.ReadAllText(copied, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
                Assert.True(File.Exists(source), "The source file must be kept (it is a copy).")
            End Using
        End Sub

        ''' <summary>Preserves consecutive ampersands in file paths.</summary>
        <Fact>
        Public Sub SendFile_PathContainingDoubleAmpersand_IsNotAltered()
            ' The old code escaped "&" as "&&" in the list and un-escaped before copying, corrupting real "&&" names.
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("src\Rock && Roll.mp3", "data")
                Dim destinationDirectory As String = tmp.Combine("dst")
                Dim copied As String = FileSender.SendFile(source, destinationDirectory, createDirectory:=True, overwrite:=False)
                Assert.Equal("Rock && Roll.mp3", Path.GetFileName(copied))
            End Using
        End Sub

        ''' <summary>Checks creation of a missing destination when permitted.</summary>
        <Fact>
        Public Sub SendFile_MissingDirectory_CreateEnabled_CreatesIt()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("song.mp3", "data")
                Dim destinationDirectory As String = tmp.Combine(Path.Combine("a", "b"))
                FileSender.SendFile(source, destinationDirectory, createDirectory:=True, overwrite:=False)
                Assert.True(File.Exists(Path.Combine(destinationDirectory, "song.mp3")))
            End Using
        End Sub

        ''' <summary>Rejects a missing destination when creation is disabled.</summary>
        <Fact>
        Public Sub SendFile_MissingDirectory_CreateDisabled_ThrowsDirectoryNotFound()
            ' This used to be a bare "Throw New Exception" inside the send thread (crashing the whole application).
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("song.mp3", "data")
                Assert.Throws(Of DirectoryNotFoundException)(
                    Function() FileSender.SendFile(source, tmp.Combine("missing"), createDirectory:=False, overwrite:=False))
            End Using
        End Sub

        ''' <summary>Checks that refusing overwrite preserves existing data.</summary>
        <Fact>
        Public Sub SendFile_ExistingDestination_NoOverwrite_ThrowsIOException_AndKeepsContent()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("src\song.mp3", "new")
                Dim existing As String = tmp.CreateFile("dst\song.mp3", "old")
                Assert.Throws(Of IOException)(
                    Function() FileSender.SendFile(source, Path.GetDirectoryName(existing), createDirectory:=False, overwrite:=False))
                Assert.Equal("old", File.ReadAllText(existing, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Checks replacement when overwrite is authorized.</summary>
        <Fact>
        Public Sub SendFile_ExistingDestination_Overwrite_ReplacesContent()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("src\song.mp3", "new")
                Dim existing As String = tmp.CreateFile("dst\song.mp3", "old")
                FileSender.SendFile(source, Path.GetDirectoryName(existing), createDirectory:=False, overwrite:=True)
                Assert.Equal("new", File.ReadAllText(existing, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Checks copying a file onto itself preserves its contents.</summary>
        <Fact>
        Public Sub SendFile_SameSourceAndDestination_ThrowsIOException_AndKeepsFile()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("song.mp3", "data")
                Assert.Throws(Of IOException)(
                    Function() FileSender.SendFile(source, tmp.FullPath, createDirectory:=False, overwrite:=True))
                Assert.Equal("data", File.ReadAllText(source, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Reports a missing source file.</summary>
        <Fact>
        Public Sub SendFile_MissingSource_ThrowsFileNotFound()
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of FileNotFoundException)(
                    Function() FileSender.SendFile(tmp.Combine("missing.mp3"), tmp.FullPath, createDirectory:=True, overwrite:=False))
            End Using
        End Sub

        ''' <summary>Trims destination whitespace before copying.</summary>
        <Fact>
        Public Sub SendFile_PaddedDestination_IsTrimmed()
            Using tmp As New TemporaryDirectory()
                Dim source As String = tmp.CreateFile("src\song.mp3", "data")
                Dim destinationDirectory As String = tmp.Combine("dst")
                Directory.CreateDirectory(destinationDirectory)
                Dim copied As String = FileSender.SendFile(source, $" {destinationDirectory} ", createDirectory:=False, overwrite:=False)
                Assert.True(File.Exists(copied))
            End Using
        End Sub

        ''' <summary>Rejects invalid copy arguments.</summary>
        ''' <param name="source">Original source path.</param>
        ''' <param name="destination">Target directory under test.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData(Nothing, "x", GetType(ArgumentNullException))>
        <InlineData("x", Nothing, GetType(ArgumentNullException))>
        <InlineData("  ", "x", GetType(ArgumentException))>
        <InlineData("x", "", GetType(ArgumentException))>
        Public Sub SendFile_InvalidArguments_Throw(source As String, destination As String, expected As Type)
            Dim thrown As Exception = Assert.ThrowsAny(Of ArgumentException)(
                Function() FileSender.SendFile(source, destination, createDirectory:=False, overwrite:=False))
            Assert.Equal(expected, thrown.GetType())
        End Sub


        ''' <summary>Rejects empty, skipped, partially copied and inconsistent batch counts.</summary>
        ''' <param name="requested">Queue length before resolving destinations.</param>
        ''' <param name="completed">Number of successful copy callbacks.</param>
        ''' <param name="expected">Whether the success notification is appropriate.</param>
        <Theory>
        <InlineData(0, 0, False)>
        <InlineData(1, 0, False)>
        <InlineData(3, 2, False)>
        <InlineData(2, 3, False)>
        <InlineData(3, 3, True)>
        Public Sub BatchCompletionRequiresEveryQueuedSong(requested As Integer, completed As Integer, expected As Boolean)
            Assert.Equal(expected, FileSender.BatchSucceeded(requested, completed))
        End Sub
    End Class

End Namespace
