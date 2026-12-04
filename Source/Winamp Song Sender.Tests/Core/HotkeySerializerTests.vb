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

        ''' <summary>Captions used to populate all six hotkey selectors.</summary>
        Private Shared ReadOnly ComboItems As String() = HotkeySerializer.MenuItems()

        ''' <summary>Checks every menu caption survives conversion to a key and back.</summary>
        <Fact>
        Public Sub EveryComboItem_RoundTripsToTheSameText()
            For Each item As String In ComboItems
                Assert.Equal(item, HotkeySerializer.ToText(HotkeySerializer.Parse(item)))
            Next
        End Sub

        ''' <summary>Checks menu entries map to distinct key values.</summary>
        <Fact>
        Public Sub EveryComboItem_MapsToADistinctKey()
            Dim keys As New HashSet(Of Keys)
            For Each item As String In ComboItems
                Assert.True(keys.Add(HotkeySerializer.Parse(item)), $"Duplicated key for '{item}'.")
            Next
        End Sub

        ''' <summary>Checks display names for supported keys.</summary>
        ''' <param name="key">Shortcut key under test.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData(Keys.None, "NONE")>
        <InlineData(Keys.A, "A")>
        <InlineData(Keys.D7, "7")>
        <InlineData(Keys.F1, "F1")>
        <InlineData(Keys.F12, "F12")>
        <InlineData(Keys.F13, "F13")>
        <InlineData(Keys.F14, "F14")>
        <InlineData(Keys.F15, "F15")>
        <InlineData(Keys.Back, "Backspace")>
        <InlineData(Keys.Oemplus, "+")>
        <InlineData(Keys.OemMinus, "-")>
        <InlineData(Keys.Add, "Num +")>
        <InlineData(Keys.Subtract, "Num -")>
        <InlineData(Keys.Space, "Space")>
        <InlineData(Keys.PageUp, "PageUp")>
        <InlineData(Keys.PageDown, "PageDown")>
        <InlineData(Keys.PrintScreen, "PrintScreen")>
        Public Sub ToText_KnownKeys(key As Keys, expected As String)
            Assert.Equal(expected, HotkeySerializer.ToText(key))
        End Sub

        ''' <summary>Parses supported hotkey captions.</summary>
        ''' <param name="text">Text displayed in the first column.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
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

        ''' <summary>Accepts persisted legacy enum names.</summary>
        ''' <param name="text">Text displayed in the first column.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData("D5", Keys.D5)>
        <InlineData("Prior", Keys.PageUp)>
        <InlineData("Next", Keys.PageDown)>
        <InlineData("Snapshot", Keys.PrintScreen)>
        Public Sub Parse_LegacyEnumNames_AreAccepted(text As String, expected As Keys)
            ' The original version saved Keys.ToString(), which can produce these names.
            Assert.Equal(expected, HotkeySerializer.Parse(text))
        End Sub

        ''' <summary>Rejects an unsupported hotkey caption.</summary>
        ''' <param name="text">Text displayed in the first column.</param>
        <Theory>
        <InlineData("F16")>
        <InlineData("AB")>
        <InlineData("Enter")>
        <InlineData("#")>
        Public Sub Parse_UnsupportedText_ThrowsFormatException(text As String)
            Assert.Throws(Of FormatException)(Function() HotkeySerializer.Parse(text))
        End Sub

        ''' <summary>Rejects keys that cannot be displayed.</summary>
        <Fact>
        Public Sub ToText_UnsupportedKey_Throws()
            Assert.Throws(Of ArgumentOutOfRangeException)(Function() HotkeySerializer.ToText(Keys.Enter))
        End Sub

        ''' <summary>Distinguishes function keys from letter keys.</summary>
        <Fact>
        Public Sub MatchesAny_FunctionKeyIsNotConfusedWithLetter()
            ' The old code used Convert.ToChar(Keys.F1) = "p"c, so typing "p" was swallowed when F1 was a hotkey.
            Assert.False(HotkeySerializer.MatchesAny("p"c, {Keys.None, Keys.F1}))
            Assert.True(HotkeySerializer.MatchesAny("a"c, {Keys.None, Keys.A}))
            Assert.True(HotkeySerializer.MatchesAny("3"c, {Keys.D3}))
        End Sub

        ''' <summary>Checks the space character matches the space hotkey.</summary>
        <Fact>
        Public Sub MatchesAny_SpaceHotkey_MatchesSpaceCharacter()
            Assert.True(HotkeySerializer.MatchesAny(" "c, {Keys.Space}))
            Assert.False(HotkeySerializer.MatchesAny(" "c, {Keys.Home, Keys.F5}))
        End Sub

        ''' <summary>Ensures unassigned shortcuts do not match a null character.</summary>
        <Fact>
        Public Sub MatchesAny_NoHotkeysAssigned_NulCharacterDoesNotMatch()
            Assert.False(HotkeySerializer.MatchesAny(ControlChars.NullChar, {Keys.None, Keys.None}))
        End Sub

        ''' <summary>Rejects a null shortcut array.</summary>
        <Fact>
        Public Sub MatchesAny_NullArray_Throws()
            Assert.Throws(Of ArgumentNullException)(Function() HotkeySerializer.MatchesAny("a"c, Nothing))
        End Sub

    End Class

End Namespace