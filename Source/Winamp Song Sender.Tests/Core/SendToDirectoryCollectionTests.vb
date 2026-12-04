Option Explicit On
Option Strict On
Option Infer Off

Imports System.Collections.Generic
Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="SendToDirectoryCollection"/> and <see cref="SendToDirectoryEntry"/>.
    ''' </summary>
    Public NotInheritable Class SendToDirectoryCollectionTests

        ''' <summary>Reads empty input as an empty destination list.</summary>
        <Fact>
        Public Sub Parse_Empty_ReturnsEmptyCollection()
            Assert.Equal(0, SendToDirectoryCollection.Parse(String.Empty).Count)
        End Sub

        ''' <summary>Preserves destinations across serialization.</summary>
        <Fact>
        Public Sub Parse_SerializedValue_RoundTrips()
            Dim serialized As String = "Rock>C:\Music\Rock|Pop>D:\Pop Music"
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse(serialized)
            Assert.Equal(2, collection.Count)
            Assert.Equal("C:\Music\Rock", collection.GetDirectory("rock"))
            Assert.Equal("Pop", collection.GetDescription("d:\pop music"))
            Assert.Equal(serialized, collection.Serialize())
        End Sub

        ''' <summary>Preserves equals signs in directory names.</summary>
        <Fact>
        Public Sub Parse_DirectoryContainingEqualsSign_IsKept()
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("Mix>C:\Music\A=B")
            Assert.Equal("C:\Music\A=B", collection.GetDirectory("Mix"))
        End Sub

        ''' <summary>Rejects malformed destination records.</summary>
        ''' <param name="serialized">Serialized input under test.</param>
        <Theory>
        <InlineData("NoSeparator")>
        <InlineData("A>B>C")>
        <InlineData(">C:\Music")>
        <InlineData("Rock>")>
        <InlineData("Rock>C:\A||Pop>C:\B")>
        Public Sub Parse_MalformedEntry_ThrowsFormatException(serialized As String)
            Assert.Throws(Of FormatException)(Function() SendToDirectoryCollection.Parse(serialized))
        End Sub

        ''' <summary>Rejects duplicate descriptions during parsing.</summary>
        <Fact>
        Public Sub Parse_DuplicatedDescription_ThrowsFormatException()
            ' Load_Directories used to crash with an ArgumentException from Dictionary.Add.
            Assert.Throws(Of FormatException)(Function() SendToDirectoryCollection.Parse("Rock>C:\A|rock>C:\B"))
        End Sub

        ''' <summary>Rejects a null serialized list.</summary>
        <Fact>
        Public Sub Parse_Nothing_Throws()
            Assert.Throws(Of ArgumentNullException)(Function() SendToDirectoryCollection.Parse(Nothing))
        End Sub

        ''' <summary>Checks that removal matches both fields exactly.</summary>
        <Fact>
        Public Sub Remove_RemovesOnlyTheExactEntry()
            ' The former String.Replace removal turned "BA>C:\XY" into "BY" when removing "A>C:\X".
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("A>C:\X|BA>C:\XY")
            collection.Remove("A", "C:\X")
            Assert.Equal("BA>C:\XY", collection.Serialize())
        End Sub

        ''' <summary>Trims surrounding directory whitespace before removal.</summary>
        <Fact>
        Public Sub Remove_TrimsPaddedDirectory()
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("Rock>C:\Rock")
            collection.Remove("Rock", " C:\Rock ")
            Assert.Equal(0, collection.Count)
            Assert.Equal(String.Empty, collection.Serialize())
        End Sub

        ''' <summary>Reports a missing destination on removal.</summary>
        <Fact>
        Public Sub Remove_NotFound_ThrowsKeyNotFoundException()
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("Rock>C:\Rock")
            Assert.Throws(Of KeyNotFoundException)(Sub() collection.Remove("Rock", "C:\Other"))
        End Sub

        ''' <summary>Rejects duplicate directory paths.</summary>
        <Fact>
        Public Sub Add_DuplicateDirectory_ThrowsInvalidOperationException()
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("Rock>C:\Rock")
            Assert.Throws(Of InvalidOperationException)(Sub() collection.Add(New SendToDirectoryEntry("Other", "c:\rock")))
        End Sub

        ''' <summary>Rejects insertion of a null entry.</summary>
        <Fact>
        Public Sub Add_Nothing_Throws()
            Dim collection As New SendToDirectoryCollection()
            Assert.Throws(Of ArgumentNullException)(Sub() collection.Add(Nothing))
        End Sub

        ''' <summary>Reports unknown destination descriptions.</summary>
        <Fact>
        Public Sub GetDirectory_Unknown_ThrowsKeyNotFoundException()
            Assert.Throws(Of KeyNotFoundException)(Function() New SendToDirectoryCollection().GetDirectory("x"))
        End Sub

        ''' <summary>Checks sorting ignores case and preserves insertion order.</summary>
        <Fact>
        Public Sub GetSortedByDescription_SortsCaseInsensitively_WithoutChangingInsertionOrder()
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("rock>C:\R|Ambient>C:\A|Jazz>C:\J")
            Dim sorted As List(Of SendToDirectoryEntry) = collection.GetSortedByDescription()
            Assert.Equal(Of String)(CType(New String() {"Ambient", "Jazz", "rock"}, IEnumerable(Of String)), sorted.ConvertAll(Function(e As SendToDirectoryEntry) e.Description).ToArray())
            Assert.Equal("rock>C:\R|Ambient>C:\A|Jazz>C:\J", collection.Serialize())
        End Sub

        ''' <summary>Verifies callers cannot mutate the exposed collection.</summary>
        <Fact>
        Public Sub Items_IsReadOnly()
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse("Rock>C:\R")
            Assert.Throws(Of NotSupportedException)(Sub() DirectCast(collection.Items, IList(Of SendToDirectoryEntry)).Clear())
        End Sub

        ''' <summary>Rejects invalid entry fields.</summary>
        ''' <param name="description">Destination description under test.</param>
        ''' <param name="directory">Directory path under test.</param>
        <Theory>
        <InlineData("Ro>ck", "C:\Rock")>
        <InlineData("Ro|ck", "C:\Rock")>
        <InlineData("Rock", "C:\Ro|ck")>
        <InlineData("   ", "C:\Rock")>
        <InlineData("Rock", "")>
        Public Sub Entry_InvalidParts_ThrowArgumentException(description As String, directory As String)
            Assert.ThrowsAny(Of ArgumentException)(Function() New SendToDirectoryEntry(description, directory))
        End Sub

        ''' <summary>Trims both destination fields.</summary>
        <Fact>
        Public Sub Entry_TrimsParts()
            Dim entry As New SendToDirectoryEntry("  Rock ", " C:\Rock  ")
            Assert.Equal("Rock>C:\Rock", entry.Serialize())
        End Sub

        ''' <summary>Detects delimiters reserved by the storage format.</summary>
        <Fact>
        Public Sub ContainsReservedCharacter_DetectsSeparators()
            Assert.True(SendToDirectoryEntry.ContainsReservedCharacter("a|b"))
            Assert.True(SendToDirectoryEntry.ContainsReservedCharacter("a>b"))
            Assert.False(SendToDirectoryEntry.ContainsReservedCharacter("a=b"))
        End Sub


        ''' <summary>Checks missing directory lookup and validation of both serialized fields.</summary>
        <Fact>
        Public Sub UnknownDirectoryCannotResolveToAnExistingPrefix()
            Dim entry As New SendToDirectoryEntry("Pop", "C:\Music")
            Dim collection As SendToDirectoryCollection = SendToDirectoryCollection.Parse(entry.ToString())
            Assert.Throws(Of KeyNotFoundException)(Function() collection.GetDescription("C:\Music2"))
            Assert.Throws(Of ArgumentNullException)(Function() New SendToDirectoryEntry(Nothing, "C:\Music"))
            Assert.Throws(Of ArgumentNullException)(Function() New SendToDirectoryEntry("Pop", Nothing))
        End Sub
    End Class

End Namespace
