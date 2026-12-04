' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="RecoveryEntry.vb" company="Elektro Studios">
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
    ''' Represents a pending item of the monitor list that can be recovered after an unexpected shutdown.
    ''' </summary>
    Public NotInheritable Class RecoveryEntry

        ''' <summary>
        ''' Gets the full path of the song file.
        ''' </summary>
        Public ReadOnly Property SourceFile As String

        ''' <summary>
        ''' Gets the destination, as shown in the monitor list (a description or a directory).
        ''' </summary>
        Public ReadOnly Property Destination As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="RecoveryEntry"/> class.
        ''' </summary>
        ''' <param name="sourceFile">The full path of the song file.</param>
        ''' <param name="destination">The destination, as shown in the monitor list.</param>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when an argument is empty or contains a tab or new-line character.</exception>
        Public Sub New(sourceFile As String, destination As String)
            Me.SourceFile = RecoveryEntry.Validate(sourceFile, NameOf(sourceFile))
            Me.Destination = RecoveryEntry.Validate(destination, NameOf(destination))
        End Sub

        ''' <summary>
        ''' Validates a field value.
        ''' </summary>
        ''' <param name="value">The value.</param>
        ''' <param name="parameterName">The parameter name.</param>
        ''' <returns>The value, unchanged.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">The field is blank or contains a line break or tab.</exception>
        Private Shared Function Validate(value As String, parameterName As String) As String
            If value Is Nothing Then
                Throw New ArgumentNullException(parameterName)
            End If
            If value.Trim().Length = 0 Then
                Throw New ArgumentException("The value cannot be empty or white-space.", parameterName)
            End If
            If value.IndexOfAny({ControlChars.Tab, ControlChars.Cr, ControlChars.Lf}) >= 0 Then
                Throw New ArgumentException($"The value cannot contain tab or new-line characters: {value}", parameterName)
            End If
            Return value
        End Function

    End Class

End Namespace
