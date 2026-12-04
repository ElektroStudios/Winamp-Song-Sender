' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="HotkeySerializer.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic
Imports System.Windows.Forms

#End Region

Namespace Core

    ''' <summary>
    ''' Converts the hotkeys supported by the application between <see cref="Keys"/> values and the text
    ''' shown in the hotkey combo boxes and stored in the INI file.
    ''' </summary>
    ''' <remarks>
    ''' Supported hotkeys (the same items offered by the hotkey combo boxes):
    ''' <c>NONE</c>, <c>A</c>-<c>Z</c>, <c>0</c>-<c>9</c>, <c>F1</c>-<c>F12</c>, <c>Space</c>, <c>Escape</c>, <c>End</c>,
    ''' <c>Home</c>, <c>Delete</c>, <c>Insert</c>, <c>PrintScreen</c>, <c>PageUp</c> and <c>PageDown</c>.
    ''' </remarks>
    Public NotInheritable Class HotkeySerializer

        ''' <summary>
        ''' The text that represents "no hotkey assigned".
        ''' </summary>
        Public Const NoneText As String = "NONE"

        ''' <summary>
        ''' Maps each supported hotkey to its canonical text (the text of the combo box item).
        ''' </summary>
        Private Shared ReadOnly TextByKey As New Dictionary(Of Keys, String)

        ''' <summary>
        ''' Maps every accepted text (canonical texts and legacy <see cref="Keys"/> enum names) to its hotkey, case-insensitively.
        ''' </summary>
        Private Shared ReadOnly KeyByText As New Dictionary(Of String, Keys)(StringComparer.OrdinalIgnoreCase)

        Private Shared ReadOnly Captions As New List(Of String)()

        ''' <summary>Returns the canonical captions in registration order for every hotkey selector.</summary>
        ''' <returns>A copy of the selectable captions without legacy aliases.</returns>
        Public Shared Function MenuItems() As String()
            Return Captions.ToArray()
        End Function

        ''' <summary>
        ''' Initializes the static lookup tables.
        ''' </summary>
        Shared Sub New()

            HotkeySerializer.Register(Keys.None, NoneText)

            For key As Keys = Keys.A To Keys.Z
                HotkeySerializer.Register(key, ChrW(AscW("A"c) + (key - Keys.A)).ToString())
            Next

            For key As Keys = Keys.D0 To Keys.D9
                HotkeySerializer.Register(key, ChrW(AscW("0"c) + (key - Keys.D0)).ToString())
            Next

            For key As Keys = Keys.F1 To Keys.F15
                HotkeySerializer.Register(key, $"F{(key - Keys.F1) + 1}")
            Next

            HotkeySerializer.Register(Keys.Back, "Backspace")
            HotkeySerializer.Register(Keys.OemMinus, "-")
            HotkeySerializer.Register(Keys.Oemplus, "+")
            HotkeySerializer.Register(Keys.Add, "Num +")
            HotkeySerializer.Register(Keys.Subtract, "Num -")
            HotkeySerializer.Register(Keys.Multiply, "Num *")
            HotkeySerializer.Register(Keys.Divide, "Num /")
            HotkeySerializer.KeyByText.Add("OemPlus", Keys.Oemplus)
            HotkeySerializer.KeyByText.Add("OemMinus", Keys.OemMinus)
            HotkeySerializer.KeyByText.Add("Back", Keys.Back)
            HotkeySerializer.Register(Keys.Space, "Space")
            HotkeySerializer.Register(Keys.Escape, "Escape")
            HotkeySerializer.Register(Keys.End, "End")
            HotkeySerializer.Register(Keys.Home, "Home")
            HotkeySerializer.Register(Keys.Delete, "Delete")
            HotkeySerializer.Register(Keys.Insert, "Insert")
            HotkeySerializer.Register(Keys.PrintScreen, "PrintScreen")
            HotkeySerializer.Register(Keys.PageUp, "PageUp")
            HotkeySerializer.Register(Keys.PageDown, "PageDown")

            ' Legacy aliases: the original version saved Keys.ToString(), which can produce these enum names
            ' (Keys.Snapshot = PrintScreen, Keys.Prior = PageUp, Keys.Next = PageDown) and "D0".."D9" for digits.
            HotkeySerializer.KeyByText.Add("Snapshot", Keys.PrintScreen)
            HotkeySerializer.KeyByText.Add("Prior", Keys.PageUp)
            HotkeySerializer.KeyByText.Add("Next", Keys.PageDown)
            For key As Keys = Keys.D0 To Keys.D9
                HotkeySerializer.KeyByText.Add(key.ToString(), key)
            Next

        End Sub

        ''' <summary>
        ''' Prevents a default instance of the <see cref="HotkeySerializer"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Registers a supported hotkey and its canonical text.
        ''' </summary>
        ''' <param name="key">The hotkey.</param>
        ''' <param name="text">The canonical text.</param>
        Private Shared Sub Register(key As Keys, text As String)
            Captions.Add(text)
            HotkeySerializer.TextByKey.Add(key, text)
            HotkeySerializer.KeyByText.Add(text, key)
        End Sub

        ''' <summary>
        ''' Determines whether the specified key is a hotkey supported by the application.
        ''' </summary>
        ''' <param name="key">The key.</param>
        ''' <returns><see langword="True"/> if the key is supported; otherwise, <see langword="False"/>.</returns>
        Public Shared Function IsSupported(key As Keys) As Boolean
            Return HotkeySerializer.TextByKey.ContainsKey(key)
        End Function

        ''' <summary>
        ''' Converts a hotkey to its canonical text representation (e.g. <c>"NONE"</c>, <c>"A"</c>, <c>"7"</c>, <c>"F5"</c>, <c>"Space"</c>).
        ''' </summary>
        ''' <param name="key">The hotkey.</param>
        ''' <returns>The canonical text (the text of the corresponding combo box item).</returns>
        ''' <exception cref="ArgumentOutOfRangeException">Thrown when the key is not a supported hotkey.</exception>
        Public Shared Function ToText(key As Keys) As String

            Dim text As String = Nothing
            If Not HotkeySerializer.TextByKey.TryGetValue(key, text) Then
                Throw New ArgumentOutOfRangeException(NameOf(key), key, "Unsupported hotkey.")
            End If
            Return text

        End Function

        ''' <summary>
        ''' Parses the text representation of a hotkey (case-insensitive).
        ''' </summary>
        ''' <param name="text">
        ''' The text: <c>"NONE"</c> or an empty string for no hotkey, or any supported hotkey text
        ''' (legacy enum names such as <c>"D5"</c>, <c>"Prior"</c>, <c>"Next"</c> or <c>"Snapshot"</c> are accepted too).
        ''' </param>
        ''' <returns>The hotkey.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is <see langword="Nothing"/>.</exception>
        ''' <exception cref="FormatException">Thrown when the text is not a supported hotkey.</exception>
        Public Shared Function Parse(text As String) As Keys

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(text)
#Else
            If text Is Nothing Then
                Throw New ArgumentNullException(NameOf(text))
            End If
#End If

            Dim trimmed As String = text.Trim()
            If trimmed.Length = 0 Then
                Return Keys.None
            End If

            Dim key As Keys
            If Not HotkeySerializer.KeyByText.TryGetValue(trimmed, key) Then
                Throw New FormatException($"Invalid hotkey: '{text}'. Choose a key listed in Hotkeys.")
            End If
            Return key

        End Function

        ''' <summary>
        ''' Tries to get the upper-case character typed by the specified hotkey.
        ''' </summary>
        ''' <param name="key">The hotkey.</param>
        ''' <param name="character">When this method returns <see langword="True"/>, the typed character
        ''' (<c>'A'</c>-<c>'Z'</c>, <c>'0'</c>-<c>'9'</c> or a space).</param>
        ''' <returns><see langword="True"/> if the key types a character; <see langword="False"/> for non-character keys (e.g. <c>F1</c>, <c>Home</c>).</returns>
        Public Shared Function TryGetCharacter(key As Keys, ByRef character As Char) As Boolean

            If key >= Keys.A AndAlso key <= Keys.Z Then
                character = ChrW(AscW("A"c) + (key - Keys.A))
                Return True
            End If

            If key >= Keys.D0 AndAlso key <= Keys.D9 Then
                character = ChrW(AscW("0"c) + (key - Keys.D0))
                Return True
            End If

            If key = Keys.Space Then
                character = " "c
                Return True
            End If

            character = ControlChars.NullChar
            Return False

        End Function

        ''' <summary>
        ''' Determines whether the typed character corresponds to any of the specified hotkeys.
        ''' </summary>
        ''' <param name="typedCharacter">The typed character.</param>
        ''' <param name="hotkeys">The assigned hotkeys. <see cref="Keys.None"/> and non-character keys never match.</param>
        ''' <returns><see langword="True"/> if the character matches an assigned hotkey; otherwise, <see langword="False"/>.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="hotkeys"/> is <see langword="Nothing"/>.</exception>
        Public Shared Function MatchesAny(typedCharacter As Char, hotkeys As Keys()) As Boolean

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(hotkeys)
#Else
            If hotkeys Is Nothing Then
                Throw New ArgumentNullException(NameOf(hotkeys))
            End If
#End If

            Dim upper As Char = Char.ToUpperInvariant(typedCharacter)
            For Each hotkey As Keys In hotkeys
                Dim hotkeyCharacter As Char
                If HotkeySerializer.TryGetCharacter(hotkey, hotkeyCharacter) AndAlso hotkeyCharacter = upper Then
                    Return True
                End If
            Next

            Return False

        End Function

    End Class

End Namespace