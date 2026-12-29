Option Explicit On
Option Strict On
Option Infer Off

Imports System.IO
Imports Xunit
Imports WinampSongSender.Tests.Infrastructure
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="RecoveryStore"/> and <see cref="RecoveryEntry"/>.
    ''' </summary>
    Public NotInheritable Class RecoveryStoreTests

        ''' <summary>Checks pending entries survive a save and reload.</summary>
        <Fact>
        Public Sub SaveThenLoad_RoundTripsEntries()
            Using tmp As New TemporaryDirectory()
                Dim file As String = tmp.Combine("Recover.tmp")
                Dim entries As New List(Of RecoveryEntry) From {
                    New RecoveryEntry("C:\Music\Rock && Roll.mp3", "Rock"),
                    New RecoveryEntry("C:\Música\Canción=1.mp3", " D:\Pop ")
                }

                RecoveryStore.Save(file, entries)
                Dim loaded As List(Of RecoveryEntry) = RecoveryStore.Load(file)

                Assert.Equal(2, loaded.Count)
                Assert.Equal("C:\Music\Rock && Roll.mp3", loaded(0).SourceFile)
                Assert.Equal("Rock", loaded(0).Destination)
                Assert.Equal("C:\Música\Canción=1.mp3", loaded(1).SourceFile)
                Assert.Equal(" D:\Pop ", loaded(1).Destination)
                Assert.False(IO.File.Exists($"{file}.tmp"), "The temporary file must not be left behind.")
            End Using
        End Sub

        ''' <summary>Checks replacement of a previous recovery file.</summary>
        <Fact>
        Public Sub Save_OverwritesPreviousFile()
            Using tmp As New TemporaryDirectory()
                Dim file As String = tmp.Combine("Recover.tmp")
                RecoveryStore.Save(file, {New RecoveryEntry("C:\a.mp3", "A"), New RecoveryEntry("C:\b.mp3", "B")})
                RecoveryStore.Save(file, {New RecoveryEntry("C:\c.mp3", "C")})
                Assert.Equal(1, RecoveryStore.Load(file).Count)
            End Using
        End Sub

        ''' <summary>Rejects saving an empty queue.</summary>
        <Fact>
        Public Sub Save_NoEntries_ThrowsArgumentException()
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of ArgumentException)(Sub() RecoveryStore.Save(tmp.Combine("r.tmp"), New List(Of RecoveryEntry)))
            End Using
        End Sub

        ''' <summary>Rejects null recovery entries.</summary>
        <Fact>
        Public Sub Save_NullEntry_ThrowsArgumentNullException()
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of ArgumentNullException)(Sub() RecoveryStore.Save(tmp.Combine("r.tmp"), New RecoveryEntry() {Nothing}))
            End Using
        End Sub

        ''' <summary>Rejects legacy binary input without deserialization.</summary>
        <Fact>
        Public Sub Load_LegacyBinaryFile_ThrowsInvalidDataException()
            ' Files written by the old BinaryFormatter-based backup are rejected instead of being deserialized.
            Using tmp As New TemporaryDirectory()
                Dim file As String = tmp.Combine("Recover.tmp")
                IO.File.WriteAllBytes(file, New Byte() {0, 1, 0, 0, 0, 255, 255, 255, 255})
                Assert.Throws(Of InvalidDataException)(Function() RecoveryStore.Load(file))
            End Using
        End Sub

        ''' <summary>Rejects malformed recovery lines.</summary>
        <Fact>
        Public Sub Load_MalformedLine_ThrowsInvalidDataException()
            Using tmp As New TemporaryDirectory()
                Dim file As String = tmp.CreateFile("Recover.tmp", $"{RecoveryStore.FileHeader}{Environment.NewLine}NoTabHere")
                Assert.Throws(Of InvalidDataException)(Function() RecoveryStore.Load(file))
            End Using
        End Sub

        ''' <summary>Reports a missing recovery file.</summary>
        <Fact>
        Public Sub Load_MissingFile_ThrowsFileNotFound()
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of FileNotFoundException)(Function() RecoveryStore.Load(tmp.Combine("missing.tmp")))
            End Using
        End Sub

        ''' <summary>Checks the deletion result distinguishes an absent file.</summary>
        <Fact>
        Public Sub Delete_ReportsWhetherTheFileExisted()
            Using tmp As New TemporaryDirectory()
                Dim file As String = tmp.CreateFile("Recover.tmp", "x")
                Assert.True(RecoveryStore.Delete(file))
                Assert.False(RecoveryStore.Delete(file))
            End Using
        End Sub

        ''' <summary>Rejects invalid source and destination values.</summary>
        ''' <param name="source">Original source path.</param>
        ''' <param name="destination">Target directory under test.</param>
        <Theory>
        <InlineData("C:\a" & vbTab & "b.mp3", "Rock")>
        <InlineData("C:\a.mp3", "Ro" & vbLf & "ck")>
        <InlineData("", "Rock")>
        Public Sub Entry_InvalidValues_ThrowArgumentException(source As String, destination As String)
            Assert.Throws(Of ArgumentException)(Function() New RecoveryEntry(source, destination))
        End Sub

        ''' <summary>Leaves the previous snapshot and an unrelated legacy temporary file intact when a write is rejected.</summary>
        <Fact>
        Public Sub InvalidSavePreservesThePreviousSnapshot()
            Using tmp As New TemporaryDirectory()
                Dim file As String = tmp.Combine("Recover.tmp")
                Dim legacyTemporary As String = tmp.CreateFile("Recover.tmp.tmp", "unrelated")
                RecoveryStore.Save(file, {New RecoveryEntry("C:\Music\old.mp3", "Rock")})
                Dim before As String = IO.File.ReadAllText(file, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False))

                Assert.Throws(Of ArgumentNullException)(
                    Sub() RecoveryStore.Save(file, {New RecoveryEntry("C:\Music\new.mp3", "Pop"), Nothing}))

                Assert.Equal(before, IO.File.ReadAllText(file, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
                Assert.Equal("unrelated", IO.File.ReadAllText(legacyTemporary, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
                Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(file), "Recover.tmp.*.tmp"))
            End Using
        End Sub

        ''' <summary>Removes its own temporary snapshot if the destination is a directory.</summary>
        <Fact>
        Public Sub FailedCommitRemovesItsTemporarySnapshot()
            Using tmp As New TemporaryDirectory()
                Dim target As String = Directory.CreateDirectory(tmp.Combine("Recover.tmp")).FullName
                Dim marker As String = Path.Combine(target, "marker")
                IO.File.WriteAllText(marker, "keep", New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False))

                Dim failure As Exception = Record.Exception(
                    Sub() RecoveryStore.Save(target, {New RecoveryEntry("C:\Music\song.mp3", "Rock")}))

                Assert.True(TypeOf failure Is IOException OrElse TypeOf failure Is UnauthorizedAccessException)
                Assert.Equal("keep", IO.File.ReadAllText(marker, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
                Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(target), "Recover.tmp.*.tmp"))
            End Using
        End Sub


        ''' <summary>Rejects an invalid second entry without accepting a partial recovery or altering the file.</summary>
        <Fact>
        Public Sub EmptyDestinationPreservesRecoveryEvidence()
            Using tmp As New TemporaryDirectory()
                Dim data As String = $"{RecoveryStore.FileHeader}{vbLf}first.mp3{vbTab}Pop{vbLf}second.mp3{vbTab}  "
                Dim path As String = tmp.CreateFile("queue.txt", data)
                Dim failure As InvalidDataException = Assert.Throws(Of InvalidDataException)(Function() RecoveryStore.Load(path))
                Assert.Contains("line 3", failure.Message)
                Assert.IsType(Of ArgumentException)(failure.InnerException)
                Assert.Equal(data, File.ReadAllText(path, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Checks validation before attempting to access the recovery directory.</summary>
        <Fact>
        Public Sub InvalidRecoveryInputsFailBeforeAccess()
            Assert.Throws(Of ArgumentNullException)(Function() New RecoveryEntry(Nothing, "Rock"))
            Assert.Throws(Of ArgumentNullException)(Function() New RecoveryEntry("song.mp3", Nothing))
            Assert.Throws(Of ArgumentException)(Function() RecoveryStore.Load("  "))
        End Sub
    End Class

End Namespace
