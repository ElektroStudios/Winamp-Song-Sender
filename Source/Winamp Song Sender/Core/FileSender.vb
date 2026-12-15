' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="FileSender.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.IO

#End Region

Namespace Core

    ''' <summary>
    ''' Copies a song file into a destination directory.
    ''' </summary>
    Public NotInheritable Class FileSender

        ''' <summary>
        ''' Prevents a default instance of the <see cref="FileSender"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>Checks the original queue count so unresolved destinations cannot signal success.</summary>
        ''' <param name="requested">Number of queued songs before preparing the copy jobs.</param>
        ''' <param name="completed">Number of confirmed successful copies.</param>
        ''' <returns>True only when a nonempty batch was copied in full.</returns>
        Friend Shared Function BatchSucceeded(requested As Integer, completed As Integer) As Boolean
            Return requested > 0 AndAlso completed = requested
        End Function

        ''' <summary>Checks whether the filename used by the copy operation already exists at the target.</summary>
        ''' <param name="sourceFile">The source song path.</param>
        ''' <param name="destinationDirectory">The resolved destination directory.</param>
        ''' <returns>True when a file with the same name already exists in the destination.</returns>
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">A path is empty or invalid.</exception>
        Friend Shared Function DestinationFileExists(sourceFile As String, destinationDirectory As String) As Boolean
            FileSender.ValidatePathArgument(sourceFile, NameOf(sourceFile))
            FileSender.ValidatePathArgument(destinationDirectory, NameOf(destinationDirectory))
            Return File.Exists(Path.Combine(destinationDirectory.Trim(), Path.GetFileName(sourceFile)))
        End Function

        ''' <summary>
        ''' Copies the source file into the destination directory, keeping its file name.
        ''' </summary>
        ''' <param name="sourceFile">The full path of the file to copy.</param>
        ''' <param name="destinationDirectory">The destination directory.</param>
        ''' <param name="createDirectory">If <see langword="True"/>, the destination directory is created when it does not exist.</param>
        ''' <param name="overwrite">If <see langword="True"/>, an existing destination file is overwritten.</param>
        ''' <returns>The full path of the copied file.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when an argument is empty or white-space.</exception>
        ''' <exception cref="FileNotFoundException">Thrown when the source file does not exist.</exception>
        ''' <exception cref="DirectoryNotFoundException">Thrown when the destination directory does not exist and <paramref name="createDirectory"/> is <see langword="False"/>.</exception>
        ''' <exception cref="IOException">Thrown when the destination file exists and <paramref name="overwrite"/> is <see langword="False"/>, or when source and destination are the same file.</exception>
        Public Shared Function SendFile(sourceFile As String, destinationDirectory As String,
                                        createDirectory As Boolean, overwrite As Boolean) As String

            FileSender.ValidatePathArgument(sourceFile, NameOf(sourceFile))
            FileSender.ValidatePathArgument(destinationDirectory, NameOf(destinationDirectory))

            Dim trimmedDirectory As String = destinationDirectory.Trim()

            If Not File.Exists(sourceFile) Then
                Throw New FileNotFoundException($"The source file does not exist: {sourceFile}", sourceFile)
            End If

            If Not Directory.Exists(trimmedDirectory) Then
                If Not createDirectory Then
                    Throw New DirectoryNotFoundException($"The destination directory does not exist: {trimmedDirectory}")
                End If
                Directory.CreateDirectory(trimmedDirectory)
            End If

            Dim destinationFile As String = Path.Combine(trimmedDirectory, Path.GetFileName(sourceFile))

            If String.Equals(Path.GetFullPath(sourceFile), Path.GetFullPath(destinationFile), StringComparison.OrdinalIgnoreCase) Then
                Throw New IOException($"The source and destination files are the same: {destinationFile}")
            End If

            If File.Exists(destinationFile) AndAlso Not overwrite Then
                Throw New IOException($"The destination file already exists: {destinationFile}")
            End If

            File.Copy(sourceFile, destinationFile, overwrite)
            Return destinationFile

        End Function

        ''' <summary>
        ''' Validates that a path argument is not <see langword="Nothing"/>, empty or white-space.
        ''' </summary>
        ''' <param name="value">The argument value.</param>
        ''' <param name="parameterName">The parameter name.</param>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">The path is empty or contains only whitespace.</exception>
        Private Shared Sub ValidatePathArgument(value As String, parameterName As String)
            If value Is Nothing Then
                Throw New ArgumentNullException(parameterName)
            End If
            If value.Trim().Length = 0 Then
                Throw New ArgumentException("The path cannot be empty or white-space.", parameterName)
            End If
        End Sub

    End Class

End Namespace
