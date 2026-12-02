Option Explicit On
Option Strict On
Option Infer Off

Imports System.Windows.Forms

Imports Xunit

Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="HotkeySerializer"/>.
    ''' </summary>
    Public NotInheritable Class HotkeySerializerTests

        ''' <summary>
        ''' The items offered by the hotkey combo boxes (copied from Main.Designer.vb).
        ''' </summary>
        Private Shared ReadOnly ComboItems As String() =
            {"NONE", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T",
             "U", "V", "W", "X", "Y", "Z", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "F1", "F2", "F3", "F4", "F5",
             "F6", "F7", "F8", "F9", "F10", "F11", "F12", "Space", "Escape", "End", "Home", "Delete", "Insert",
             "PrintScreen", "PageUp", "PageDown"}

        ''' <summary></summary>
        <Fact>
        Public Sub EveryComboItem_RoundTripsToTheSameText()
            For Each item As String In ComboItems
                Assert.Equal(item, HotkeySerializer.ToText(HotkeySerializer.Parse(item)))
            Next
        End Sub

        ''' <summary></summary>
        <Fact>
        Public Sub EveryComboItem_MapsToADistinctKey()
            Dim keys As New HashSet(Of Keys)
            For Each item As String In ComboItems
                Assert.True(keys.Add(HotkeySerializer.Parse(item)), $"Duplicated key for '{item}'.")
            Next
        End Sub

        ''' <summary></summary>
        '''
        ''' <param name="key">
        ''' One of the enumeration values that specifies the key.
        ''' </param>
        '''
        ''' <param name="expected">
        ''' The expected.
        ''' </param>
        <Theory>
        <InlineData(Keys.None, "NONE")>
        <InlineData(Keys.A, "A")>
        <InlineData(Keys.D7, "7")>
        <InlineData(Keys.F1, "F1")>
        <InlineData(Keys.F12, "F12")>
        <InlineData(Keys.Space, "Space")>
        <InlineData(Keys.PageUp, "PageUp")>
        <InlineData(Keys.PageDown, "PageDown")>
        <InlineData(Keys.PrintScreen, "PrintScreen")>
        Public Sub ToText_KnownKeys(key As Keys, expected As String)
            Assert.Equal(expected, HotkeySerializer.ToText(key))
        End Sub

        ''' <summary></summary>
        '''
        ''' <param name="text">
        ''' The text.
        ''' </param>
        '''
        ''' <param name="expected">
        ''' One of the enumeration values that specifies the expected.
        ''' </param>
        <Theory>
        <InlineData("NONE", Keys.None)>
        <InlineData("None", Keys.None)>
        <InlineData("", Keys.None)>
        <InlineData("p", Keys.P)>
        <InlineData(" 5 ", Keys.D5)>
        <InlineData("Space", Keys.Space)>
        <InlineData("space", Keys.Space)>
        <InlineData("f5", Keys.F5)>
        Public Sub Parse_KnownTexts(text As String, expected As Keys)
            Assert.Equal(expected, HotkeySerializer.Parse(text))
        End Sub

        ''' <summary></summary>
        '''
        ''' <param name="text">
        ''' The text.
        ''' </param>
        '''
        ''' <param name="expected">
        ''' One of the enumeration values that specifies the expected.
        ''' </param>
        <Theory>
        <InlineData("D5", Keys.D5)>
        <InlineData("Prior", Keys.PageUp)>
        <InlineData("Next", Keys.PageDown)>
        <InlineData("Snapshot", Keys.PrintScreen)>
        Public Sub Parse_LegacyEnumNames_AreAccepted(text As String, expected As Keys)
            ' The original version saved Keys.ToString(), which can produce these names.
            Assert.Equal(expected, HotkeySerializer.Parse(text))
        End Sub

        ''' <summary></summary>
        '''
        ''' <param name="text">
        ''' The text.
        ''' </param>
        <Theory>
        <InlineData("F13")>
        <InlineData("AB")>
        <InlineData("Enter")>
        <InlineData("#")>
        Public Sub Parse_UnsupportedText_ThrowsFormatException(text As String)
            Assert.Throws(Of FormatException)(Function() HotkeySerializer.Parse(text))
        End Sub

        ''' <summary></summary>
        <Fact>
        Public Sub ToText_UnsupportedKey_Throws()
            Assert.Throws(Of ArgumentOutOfRangeException)(Function() HotkeySerializer.ToText(Keys.Enter))
        End Sub

        ''' <summary></summary>
        <Fact>
        Public Sub MatchesAny_FunctionKeyIsNotConfusedWithLetter()
            ' The old code used Convert.ToChar(Keys.F1) = "p"c, so typing "p" was swallowed when F1 was a hotkey.
            Assert.False(HotkeySerializer.MatchesAny("p"c, {Keys.None, Keys.F1}))
            Assert.True(HotkeySerializer.MatchesAny("a"c, {Keys.None, Keys.A}))
            Assert.True(HotkeySerializer.MatchesAny("3"c, {Keys.D3}))
        End Sub

        ''' <summary></summary>
        <Fact>
        Public Sub MatchesAny_SpaceHotkey_MatchesSpaceCharacter()
            Assert.True(HotkeySerializer.MatchesAny(" "c, {Keys.Space}))
            Assert.False(HotkeySerializer.MatchesAny(" "c, {Keys.Home, Keys.F5}))
        End Sub

        ''' <summary></summary>
        <Fact>
        Public Sub MatchesAny_NoHotkeysAssigned_NulCharacterDoesNotMatch()
            Assert.False(HotkeySerializer.MatchesAny(ControlChars.NullChar, {Keys.None, Keys.None}))
        End Sub

        ''' <summary></summary>
        <Fact>
        Public Sub MatchesAny_NullArray_Throws()
            Assert.Throws(Of ArgumentNullException)(Function() HotkeySerializer.MatchesAny("a"c, Nothing))
        End Sub

    End Class

End Namespace