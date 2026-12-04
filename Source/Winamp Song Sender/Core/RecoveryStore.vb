' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="RecoveryStore.vb" company="Elektro Studios">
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
Imports System.IO
Imports System.Text

#End Region

Namespace Core

    ''' <summary>
    ''' Saves and loads the pending monitor list to/from a plain-text recovery file.
    ''' </summary>
    ''' <remarks>
    ''' This replaces the former <c>BinaryFormatter</c> serialization of <c>ListViewItem</c> objects,
    ''' which is insecure (arbitrary type deserialization) and fragile.
    ''' <para></para>
    ''' File format (UTF-8): a header line followed by one <c>SourceFile&lt;TAB&gt;Destination</c> line per entry.
    ''' </remarks>
    Public NotInheritable Class RecoveryStore

        ''' <summary>
        ''' The header (first line) of a valid recovery file.
        ''' </summary>
        Public Const FileHeader As String = "WinampSongSender.Recovery.v1"

        ''' <summary>
        ''' Prevents a default instance of the <see cref="RecoveryStore"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Saves the specified entries, overwriting the recovery file.
        ''' </summary>
        ''' <param name="filePath">The recovery file path.</param>
        ''' <param name="entries">The entries to save.</param>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/> or an entry is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is empty or <paramref name="entries"/> is empty.</exception>
        Public Shared Sub Save(filePath As String, entries As IEnumerable(Of RecoveryEntry))

            RecoveryStore.ValidateFilePath(filePath)
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(entries)
#Else
            If entries Is Nothing Then
                Throw New ArgumentNullException(NameOf(entries))
            End If
#End If

            Dim lines As New List(Of String) From {FileHeader}
            For Each entry As RecoveryEntry In entries
                If entry Is Nothing Then
                    Throw New ArgumentNullException(NameOf(entries), "The collection contains a null entry.")
                End If
                lines.Add($"{entry.SourceFile}{ControlChars.Tab}{entry.Destination}")
            Next

            If lines.Count = 1 Then
                Throw New ArgumentException("There are no entries to save. Use Delete to remove the recovery file instead.", NameOf(entries))
            End If

            Dim destination As String = Path.GetFullPath(filePath)
            Dim temporary As String = $"{destination}.{Guid.NewGuid():N}.tmp"
            Try
                Using stream As New FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                    Using writer As New StreamWriter(stream, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False))
                        For Each line As String In lines
                            writer.WriteLine(line)
                        Next line
                    End Using
                End Using

                ' Replace the previous snapshot only after the new snapshot has been fully written.
                If File.Exists(destination) Then
                    File.Replace(temporary, destination, Nothing)
                Else
                    File.Move(temporary, destination)
                End If
            Finally
                If File.Exists(temporary) Then File.Delete(temporary)
            End Try

        End Sub

        ''' <summary>
        ''' Loads the entries from the recovery file.
        ''' </summary>
        ''' <param name="filePath">The recovery file path.</param>
        ''' <returns>The loaded entries.</returns>
        ''' <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        ''' <exception cref="InvalidDataException">Thrown when the file is not a valid recovery file.</exception>
        Public Shared Function Load(filePath As String) As List(Of RecoveryEntry)

            RecoveryStore.ValidateFilePath(filePath)
            If Not File.Exists(filePath) Then
                Throw New FileNotFoundException($"The recovery file does not exist: {filePath}", filePath)
            End If

            Dim lines As String() = File.ReadAllLines(filePath, Encoding.UTF8)
            If lines.Length = 0 OrElse Not String.Equals(lines(0), FileHeader, StringComparison.Ordinal) Then
                Throw New InvalidDataException($"The file is not a valid recovery file (missing header '{FileHeader}'): {filePath}")
            End If

            Dim result As New List(Of RecoveryEntry)
            For lineIndex As Integer = 1 To lines.Length - 1
                Dim line As String = lines(lineIndex)
                If line.Length = 0 Then
                    Continue For ' The trailing new-line produces no line, but tolerate blank lines written by editors.
                End If

                Dim fields As String() = line.Split(ControlChars.Tab)
                If fields.Length <> 2 Then
                    Throw New InvalidDataException($"Malformed recovery entry at line {lineIndex + 1}: {line}")
                End If

                Try
                    result.Add(New RecoveryEntry(fields(0), fields(1)))
                Catch ex As ArgumentException
                    Throw New InvalidDataException($"Invalid recovery entry at line {lineIndex + 1}: {ex.Message}", ex)
                End Try
            Next

            Return result

        End Function

        ''' <summary>
        ''' Deletes the recovery file if it exists.
        ''' </summary>
        ''' <param name="filePath">The recovery file path.</param>
        ''' <returns><see langword="True"/> if the file existed and was deleted; <see langword="False"/> if it did not exist.</returns>
        Public Shared Function Delete(filePath As String) As Boolean
            RecoveryStore.ValidateFilePath(filePath)
            If Not File.Exists(filePath) Then
                Return False
            End If
            File.Delete(filePath)
            Return True
        End Function

        ''' <summary>
        ''' Validates the recovery file path argument.
        ''' </summary>
        ''' <param name="filePath">The recovery file path.</param>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">The recovery path is empty or contains only whitespace.</exception>
        Private Shared Sub ValidateFilePath(filePath As String)
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(filePath)
#Else
            If filePath Is Nothing Then
                Throw New ArgumentNullException(NameOf(filePath))
            End If
#End If
            If filePath.Trim().Length = 0 Then
                Throw New ArgumentException("The file path cannot be empty or white-space.", NameOf(filePath))
            End If
        End Sub

    End Class

End Namespace
