' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="WinampTitleParser.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

Namespace Core

    ''' <summary>
    ''' Extracts the song title from the text of the Winamp main window.
    ''' </summary>
    ''' <remarks>
    ''' Winamp shows window titles such as <c>"12. Artist - Title - Winamp"</c>
    ''' or <c>"12. Artist - Title - Winamp [Paused]"</c>.
    ''' </remarks>
    Public NotInheritable Class WinampTitleParser

        ''' <summary>
        ''' The suffix that Winamp appends to the main window title.
        ''' </summary>
        Public Const WinampSuffix As String = " - Winamp"

        ''' <summary>
        ''' Prevents a default instance of the <see cref="WinampTitleParser"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Parses the text of the Winamp main window and returns the song title.
        ''' </summary>
        ''' <param name="windowTitle">The text of the Winamp main window.</param>
        ''' <returns>
        ''' The song title without the playlist number and without the <c>" - Winamp"</c> suffix;
        ''' or the playback status (e.g. <c>"Paused"</c>, <c>"Stopped"</c>) when Winamp shows it between brackets.
        ''' </returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="windowTitle"/> is <see langword="Nothing"/>.</exception>
        Public Shared Function Parse(windowTitle As String) As String

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(windowTitle)
#Else
            If windowTitle Is Nothing Then
                Throw New ArgumentNullException(NameOf(windowTitle))
            End If
#End If

            Dim title As String = windowTitle.Trim()

            ' The LAST occurrence is used, so song names containing " - Winamp" or brackets do not confuse the parser.
            Dim suffixIndex As Integer = title.LastIndexOf(WinampSuffix, StringComparison.Ordinal)
            If suffixIndex >= 0 Then
                Dim tail As String = title.Substring(suffixIndex + WinampSuffix.Length).Trim()

                If tail.Length = 0 Then
                    title = title.Substring(0, suffixIndex)

#If NETCOREAPP Then
                ElseIf tail.Length > 2 AndAlso tail.StartsWith("["c) AndAlso tail.EndsWith("]"c) Then
#Else
                ElseIf tail.Length > 2 AndAlso tail.StartsWith("[", StringComparison.Ordinal) AndAlso tail.EndsWith("]", StringComparison.Ordinal) Then
#End If
                    ' Playback status, e.g. "[Paused]" or "[Stopped]".
                    Return tail.Substring(1, tail.Length - 2).Trim()

                End If
            End If

            ' Remove the playlist number, e.g. "12. ".
            Dim dotIndex As Integer = title.IndexOf("."c)
            If dotIndex > 0 AndAlso WinampTitleParser.IsDigitsOnly(title.Substring(0, dotIndex)) Then
                title = title.Substring(dotIndex + 1)
            End If

            Return title.Trim()

        End Function

        ''' <summary>
        ''' Determines whether the specified text is composed only of ASCII digits.
        ''' </summary>
        ''' <param name="text">The text to check.</param>
        ''' <returns><see langword="True"/> if the text contains only ASCII digits; otherwise, <see langword="False"/>.</returns>
        Private Shared Function IsDigitsOnly(text As String) As Boolean
            For Each c As Char In text
                If c < "0"c OrElse c > "9"c Then
                    Return False
                End If
            Next
            Return text.Length <> 0
        End Function

    End Class

End Namespace
