Option Explicit On
Option Strict On
Option Infer Off

Imports System.IO
Imports System.Collections.Generic
Imports Xunit
Imports WinampSongSender.Tests.Infrastructure
Imports Winamp_Song_Sender

Namespace Global.WinampSongSender.Tests.Tools

    ''' <summary>
    ''' Tests for <see cref="INI_Manager"/>.
    ''' </summary>
    Public NotInheritable Class IniManagerTests

        ''' <summary>Verifies that a saved value can be read back.</summary>
        <Fact>
        Public Sub SetThenGet_RoundTripsValue()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.Combine("test.ini")
                INI_Manager.Set_Value(ini, "Theme", "1")
                Assert.Equal("1", INI_Manager.Get_Value(ini, "Theme"))
            End Using
        End Sub

        ''' <summary>Checks that updating a key does not duplicate it.</summary>
        <Fact>
        Public Sub Set_ExistingKey_ReplacesValueWithoutDuplicatingKey()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.Combine("test.ini")
                INI_Manager.Set_Value(ini, "Theme", "1")
                INI_Manager.Set_Value(ini, "THEME", "2")
                Assert.Equal(1, File.ReadAllLines(ini, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)).Length)
                Assert.Equal("2", INI_Manager.Get_Value(ini, "Theme"))
            End Using
        End Sub

        ''' <summary>Preserves equals signs inside a value.</summary>
        <Fact>
        Public Sub Get_ValueContainingEqualsSign_ReturnsWholeValue()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.Combine("test.ini")
                INI_Manager.Set_Value(ini, "Directories", "Rock>C:\Music\A=B")
                Assert.Equal("Rock>C:\Music\A=B", INI_Manager.Get_Value(ini, "Directories"))
            End Using
        End Sub

        ''' <summary>Distinguishes an empty value from a missing key.</summary>
        <Fact>
        Public Sub Get_EmptyValue_ReturnsEmptyString()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.Combine("test.ini")
                INI_Manager.Set_Value(ini, "Directories", String.Empty)
                Assert.Equal(String.Empty, INI_Manager.Get_Value(ini, "Directories"))
            End Using
        End Sub

        ''' <summary>Checks that key prefixes do not match longer keys.</summary>
        <Fact>
        Public Sub Get_KeyThatIsPrefixOfAnotherKey_DoesNotMatchLongerKey()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.CreateFile("test.ini", $"ThemeColor=5{Environment.NewLine}Theme=1")
                Assert.Equal("1", INI_Manager.Get_Value(ini, "Theme"))
            End Using
        End Sub

        ''' <summary>Checks repeated updates and insertions do not add blank lines.</summary>
        <Fact>
        Public Sub Set_NewKeysAfterReplacement_DoesNotProduceBlankLines()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.Combine("test.ini")
                INI_Manager.Set_Value(ini, "A", "1")
                INI_Manager.Set_Value(ini, "A", "2")
                INI_Manager.Set_Value(ini, "B", "3")
                Assert.Equal(Of String)(CType(New String() {"A=2", "B=3"}, IEnumerable(Of String)), File.ReadAllLines(ini, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Checks the lookup result for missing files and keys.</summary>
        <Fact>
        Public Sub TryGet_MissingFileOrKey_ReturnsFalse()
            Using tmp As New TemporaryDirectory()
                Dim value As String = "unchanged"
                Assert.False(INI_Manager.TryGet_Value(tmp.Combine("missing.ini"), "A", value))
                Assert.Null(value)

                Dim ini As String = tmp.CreateFile("test.ini", "B=1")
                Assert.False(INI_Manager.TryGet_Value(ini, "A", value))
                Assert.True(INI_Manager.TryGet_Value(ini, "b", value))
                Assert.Equal("1", value)
            End Using
        End Sub

        ''' <summary>Checks the exception for a missing settings file.</summary>
        <Fact>
        Public Sub Get_MissingFile_ThrowsFileNotFound()
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of FileNotFoundException)(Function() INI_Manager.Get_Value(tmp.Combine("missing.ini"), "A"))
            End Using
        End Sub

        ''' <summary>Checks the exception for a missing key.</summary>
        <Fact>
        Public Sub Get_MissingKey_ThrowsKeyNotFound()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.CreateFile("test.ini", "B=1")
                Assert.Throws(Of KeyNotFoundException)(Function() INI_Manager.Get_Value(ini, "A"))
            End Using
        End Sub

        ''' <summary>Verifies deletion leaves unrelated keys intact.</summary>
        <Fact>
        Public Sub Delete_Value_RemovesOnlyRequestedKey()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.CreateFile("test.ini", $"A=1{Environment.NewLine}B=2{Environment.NewLine}C=3")
                INI_Manager.Delete_Value(ini, "b")
                Assert.Equal(Of String)(CType(New String() {"A=1", "C=3"}, IEnumerable(Of String)), File.ReadAllLines(ini, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Checks that deleting an unknown key preserves the file.</summary>
        <Fact>
        Public Sub Delete_Value_MissingKey_ThrowsKeyNotFound_AndKeepsFile()
            ' This used to throw inside Array.Copy and show a MsgBox from a library method.
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.CreateFile("test.ini", $"A=1{Environment.NewLine}B=2")
                Assert.Throws(Of KeyNotFoundException)(Sub() INI_Manager.Delete_Value(ini, "Z"))
                Assert.Equal(Of String)(CType(New String() {"A=1", "B=2"}, IEnumerable(Of String)), File.ReadAllLines(ini, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Verifies sorted output excludes blank lines.</summary>
        <Fact>
        Public Sub Sort_Values_SortsAndRemovesBlankLines()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.CreateFile("test.ini", $"c=3{Environment.NewLine}{Environment.NewLine}A=1{Environment.NewLine}b=2")
                INI_Manager.Sort_Values(ini)
                Assert.Equal(Of String)(CType(New String() {"A=1", "b=2", "c=3"}, IEnumerable(Of String)), File.ReadAllLines(ini, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
            End Using
        End Sub

        ''' <summary>Checks sorting a missing file reports the error.</summary>
        <Fact>
        Public Sub Sort_Values_MissingFile_ThrowsFileNotFound()
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of FileNotFoundException)(Sub() INI_Manager.Sort_Values(tmp.Combine("missing.ini")))
            End Using
        End Sub

        ''' <summary>Checks null arguments are rejected.</summary>
        <Fact>
        Public Sub NullArguments_ThrowArgumentNullException()
            Using tmp As New TemporaryDirectory()
                Dim ini As String = tmp.CreateFile("test.ini", "A=1")
                Assert.Throws(Of ArgumentNullException)(Function() INI_Manager.Get_Value(ini, Nothing))
                Assert.Throws(Of ArgumentNullException)(Function() INI_Manager.Get_Value(Nothing, "A"))
                Assert.Throws(Of ArgumentNullException)(Sub() INI_Manager.Set_Value(ini, "A", Nothing))
            End Using
        End Sub

        ''' <summary>Rejects malformed key names.</summary>
        ''' <param name="valueName">Settings key being validated.</param>
        <Theory>
        <InlineData("")>
        <InlineData("A=B")>
        <InlineData("A" & vbCrLf & "B")>
        Public Sub InvalidValueName_ThrowsArgumentException(valueName As String)
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of ArgumentException)(Sub() INI_Manager.Set_Value(tmp.Combine("t.ini"), valueName, "1"))
            End Using
        End Sub

        ''' <summary>Rejects embedded line breaks in values.</summary>
        <Fact>
        Public Sub Set_ValueWithNewLine_ThrowsArgumentException()
            ' A new-line in a value would silently inject extra keys into the INI file.
            Using tmp As New TemporaryDirectory()
                Assert.Throws(Of ArgumentException)(Sub() INI_Manager.Set_Value(tmp.Combine("t.ini"), "A", $"1{Environment.NewLine}SaveOptions=False"))
            End Using
        End Sub


        ''' <summary>Ensures deleting an unknown settings file never creates an empty replacement.</summary>
        <Fact>
        Public Sub DeleteMissingFilePreservesAbsence()
            Using tmp As New TemporaryDirectory()
                Dim path As String = tmp.Combine("missing.ini")
                Assert.Throws(Of FileNotFoundException)(Sub() INI_Manager.Delete_Value(path, "Theme"))
                Assert.False(File.Exists(path))
                Assert.Throws(Of ArgumentException)(Sub() INI_Manager.Set_Value("  ", "Theme", "3"))
            End Using
        End Sub
    End Class

End Namespace
