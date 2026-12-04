' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="SendToDirectoryEntry.vb" company="Elektro Studios">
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
    ''' Represents a destination directory (with a user-defined description) where songs are sent.
    ''' </summary>
    Public NotInheritable Class SendToDirectoryEntry

        ''' <summary>
        ''' The character that separates the description from the directory in the serialized format.
        ''' </summary>
        Public Const DescriptionSeparator As Char = ">"c

        ''' <summary>
        ''' The character that separates two entries in the serialized format.
        ''' </summary>
        Public Const EntrySeparator As Char = "|"c

        ''' <summary>
        ''' Gets the user-defined description of the directory.
        ''' </summary>
        Public ReadOnly Property Description As String

        ''' <summary>
        ''' Gets the full path of the directory.
        ''' </summary>
        Public ReadOnly Property Directory As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="SendToDirectoryEntry"/> class.
        ''' </summary>
        ''' <param name="description">The user-defined description. Leading and trailing white-spaces are removed.</param>
        ''' <param name="directory">The full path of the directory. Leading and trailing white-spaces are removed.</param>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when an argument is empty or contains a reserved separator character.</exception>
        Public Sub New(description As String, directory As String)
            Me.Description = SendToDirectoryEntry.ValidatePart(description, NameOf(description))
            Me.Directory = SendToDirectoryEntry.ValidatePart(directory, NameOf(directory))
        End Sub

        ''' <summary>
        ''' Determines whether the specified text contains a character reserved by the serialized format.
        ''' </summary>
        ''' <param name="text">The text to check.</param>
        ''' <returns><see langword="True"/> if the text contains a reserved character; otherwise, <see langword="False"/>.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is <see langword="Nothing"/>.</exception>
        Public Shared Function ContainsReservedCharacter(text As String) As Boolean
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(text)
#Else
            If text Is Nothing Then
                Throw New ArgumentNullException(NameOf(text))
            End If
#End If
            Return text.IndexOfAny({DescriptionSeparator, EntrySeparator}) >= 0
        End Function

        ''' <summary>
        ''' Returns the serialized form of this entry (<c>Description&gt;Directory</c>).
        ''' </summary>
        ''' <returns>The serialized form of this entry.</returns>
        Public Function Serialize() As String
            Return $"{Me.Description}{DescriptionSeparator}{Me.Directory}"
        End Function

        ''' <summary>
        ''' Returns a <see cref="String"/> that represents this instance.
        ''' </summary>
        ''' <returns>The serialized form of this entry.</returns>
        Public Overrides Function ToString() As String
            Return Me.Serialize()
        End Function

        ''' <summary>
        ''' Validates and normalizes a part (description or directory) of an entry.
        ''' </summary>
        ''' <param name="value">The value to validate.</param>
        ''' <param name="parameterName">The name of the parameter being validated.</param>
        ''' <returns>The trimmed value.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">The field is blank or contains a reserved delimiter.</exception>
        Private Shared Function ValidatePart(value As String, parameterName As String) As String
            If value Is Nothing Then
                Throw New ArgumentNullException(parameterName)
            End If

            Dim trimmed As String = value.Trim()
            If trimmed.Length = 0 Then
                Throw New ArgumentException("The value cannot be empty or white-space.", parameterName)
            End If

            If SendToDirectoryEntry.ContainsReservedCharacter(trimmed) Then
                Throw New ArgumentException($"The value cannot contain the reserved characters '{DescriptionSeparator}' or '{EntrySeparator}': {trimmed}", parameterName)
            End If

            Return trimmed
        End Function

    End Class

End Namespace
