' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="AudioFileFilter.vb" company="Elektro Studios">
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

#End Region

Namespace Core

    ''' <summary>
    ''' Determines which files can be added to the monitor list by drag and drop.
    ''' </summary>
    Public NotInheritable Class AudioFileFilter

        ''' <summary>
        ''' The supported audio file extensions (including the leading dot), compared case-insensitively.
        ''' </summary>
        Private Shared ReadOnly Extensions As New HashSet(Of String)(
            {".aac", ".aif", ".aiff", ".amr", ".ape", ".asf", ".ast", ".au", ".band", ".brstm", ".bwf", ".cdda",
             ".cust", ".dwd", ".flac", ".gsm", ".gym", ".it", ".jam", ".la", ".m4a", ".m4p", ".mid", ".midi",
             ".mod", ".mp1", ".mp2", ".mp3", ".mp4", ".mpc", ".mscz", ".mt2", ".niff", ".nsf", ".ots", ".pac",
             ".ps", ".psf", ".ra", ".raw", ".rka", ".rm", ".rmj", ".s3m", ".shn", ".sib", ".sid", ".smp", ".spc",
             ".speex", ".swa", ".tta", ".txm", ".vgm", ".voc", ".vox", ".vqf", ".wav", ".wma", ".wv", ".xm", ".ym"},
            StringComparer.OrdinalIgnoreCase)

        ''' <summary>
        ''' Prevents a default instance of the <see cref="AudioFileFilter"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Gets a copy of the supported audio file extensions.
        ''' </summary>
        ''' <returns>A new array containing the supported extensions (including the leading dot).</returns>
        Public Shared Function GetSupportedExtensions() As String()
            Dim result(AudioFileFilter.Extensions.Count - 1) As String
            AudioFileFilter.Extensions.CopyTo(result)
            Return result
        End Function

        ''' <summary>
        ''' Determines whether the specified file name has a supported audio extension.
        ''' </summary>
        ''' <param name="fileName">The file name or path.</param>
        ''' <returns><see langword="True"/> if the extension is supported; otherwise, <see langword="False"/>.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="fileName"/> is <see langword="Nothing"/>.</exception>
        Public Shared Function IsSupportedAudioFile(fileName As String) As Boolean

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(fileName)
#Else
            If fileName Is Nothing Then
                Throw New ArgumentNullException(NameOf(fileName))
            End If
#End If

            ' Only the last path component is inspected, so dots in directory names are ignored.
            Dim lastSeparator As Integer = fileName.LastIndexOfAny({"\"c, "/"c})
            Dim namePart As String = fileName.Substring(lastSeparator + 1)
            Dim dotIndex As Integer = namePart.LastIndexOf("."c)
            If dotIndex < 0 Then
                Return False
            End If

            Return AudioFileFilter.Extensions.Contains(namePart.Substring(dotIndex))

        End Function

    End Class

End Namespace
