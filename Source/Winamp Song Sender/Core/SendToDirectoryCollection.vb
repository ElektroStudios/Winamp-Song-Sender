' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="SendToDirectoryCollection.vb" company="Elektro Studios">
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
Imports System.Collections.ObjectModel

#End Region

Namespace Core

    ''' <summary>
    ''' A collection of <see cref="SendToDirectoryEntry"/> with unique descriptions and unique directories,
    ''' that can be serialized to (and parsed from) the INI format <c>Desc1&gt;Dir1|Desc2&gt;Dir2</c>.
    ''' </summary>
    Public NotInheritable Class SendToDirectoryCollection

        ''' <summary>
        ''' The underlying list of entries, in insertion order.
        ''' </summary>
        Private ReadOnly entries As New List(Of SendToDirectoryEntry)

        ''' <summary>
        ''' Gets the number of entries.
        ''' </summary>
        Public ReadOnly Property Count As Integer
            Get
                Return Me.entries.Count
            End Get
        End Property

        ''' <summary>
        ''' Gets a read-only view of the entries, in insertion order.
        ''' </summary>
        Public ReadOnly Property Items As ReadOnlyCollection(Of SendToDirectoryEntry)
            Get
                Return Me.entries.AsReadOnly()
            End Get
        End Property

        ''' <summary>
        ''' Parses the serialized INI value.
        ''' </summary>
        ''' <param name="serialized">The serialized value. An empty string produces an empty collection.</param>
        ''' <returns>The parsed collection.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="serialized"/> is <see langword="Nothing"/>.</exception>
        ''' <exception cref="FormatException">Thrown when an entry is malformed or duplicated.</exception>
        Public Shared Function Parse(serialized As String) As SendToDirectoryCollection

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(serialized)
#Else
            If serialized Is Nothing Then
                Throw New ArgumentNullException(NameOf(serialized))
            End If
#End If

            Dim collection As New SendToDirectoryCollection()
            If serialized.Trim().Length = 0 Then
                Return collection
            End If

            For Each rawEntry As String In serialized.Split(SendToDirectoryEntry.EntrySeparator)
                Dim parts As String() = rawEntry.Split(SendToDirectoryEntry.DescriptionSeparator)
                If parts.Length <> 2 Then
                    Throw New FormatException($"Malformed directory entry (expected 'Description{SendToDirectoryEntry.DescriptionSeparator}Directory'): '{rawEntry}'")
                End If

                Try
                    collection.Add(New SendToDirectoryEntry(parts(0), parts(1)))
                Catch ex As ArgumentException
                    Throw New FormatException($"Invalid directory entry: '{rawEntry}'. {ex.Message}", ex)
                Catch ex As InvalidOperationException
                    Throw New FormatException($"Duplicated directory entry: '{rawEntry}'. {ex.Message}", ex)
                End Try
            Next

            Return collection

        End Function

        ''' <summary>
        ''' Adds a new entry.
        ''' </summary>
        ''' <param name="entry">The entry to add.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="entry"/> is <see langword="Nothing"/>.</exception>
        ''' <exception cref="InvalidOperationException">Thrown when the description or the directory already exists.</exception>
        Public Sub Add(entry As SendToDirectoryEntry)

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(entry)
#Else
            If entry Is Nothing Then
                Throw New ArgumentNullException(NameOf(entry))
            End If
#End If

            If Me.ContainsDescription(entry.Description) Then
                Throw New InvalidOperationException($"The description already exists: {entry.Description}")
            End If

            If Me.ContainsDirectory(entry.Directory) Then
                Throw New InvalidOperationException($"The directory already exists: {entry.Directory}")
            End If

            Me.entries.Add(entry)

        End Sub

        ''' <summary>
        ''' Removes the entry that matches exactly the specified description and directory (case-insensitive).
        ''' </summary>
        ''' <param name="description">The description of the entry.</param>
        ''' <param name="directory">The directory of the entry.</param>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="KeyNotFoundException">Thrown when no entry matches.</exception>
        Public Sub Remove(description As String, directory As String)

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(description)
            ArgumentNullException.ThrowIfNull(directory)
#Else
            If description Is Nothing Then
                Throw New ArgumentNullException(NameOf(description))
            End If
            If directory Is Nothing Then
                Throw New ArgumentNullException(NameOf(directory))
            End If
#End If

            Dim trimmedDescription As String = description.Trim()
            Dim trimmedDirectory As String = directory.Trim()

            For index As Integer = 0 To Me.entries.Count - 1
                Dim entry As SendToDirectoryEntry = Me.entries(index)
                If String.Equals(entry.Description, trimmedDescription, StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(entry.Directory, trimmedDirectory, StringComparison.OrdinalIgnoreCase) Then
                    Me.entries.RemoveAt(index)
                    Return
                End If
            Next

            Throw New KeyNotFoundException($"Directory entry not found: {trimmedDescription}{SendToDirectoryEntry.DescriptionSeparator}{trimmedDirectory}")

        End Sub

        ''' <summary>
        ''' Determines whether an entry with the specified description exists (case-insensitive).
        ''' </summary>
        ''' <param name="description">The description.</param>
        ''' <returns><see langword="True"/> if it exists; otherwise, <see langword="False"/>.</returns>
        Public Function ContainsDescription(description As String) As Boolean
            Return Me.IndexOfDescription(description) >= 0
        End Function

        ''' <summary>
        ''' Determines whether an entry with the specified directory exists (case-insensitive).
        ''' </summary>
        ''' <param name="directory">The directory.</param>
        ''' <returns><see langword="True"/> if it exists; otherwise, <see langword="False"/>.</returns>
        Public Function ContainsDirectory(directory As String) As Boolean
            Return Me.IndexOfDirectory(directory) >= 0
        End Function

        ''' <summary>
        ''' Gets the directory associated with the specified description.
        ''' </summary>
        ''' <param name="description">The description.</param>
        ''' <returns>The directory.</returns>
        ''' <exception cref="KeyNotFoundException">Thrown when the description does not exist.</exception>
        Public Function GetDirectory(description As String) As String
            Dim index As Integer = Me.IndexOfDescription(description)
            If index < 0 Then
                Throw New KeyNotFoundException($"Description not found: {description}")
            End If
            Return Me.entries(index).Directory
        End Function

        ''' <summary>
        ''' Gets the description associated with the specified directory.
        ''' </summary>
        ''' <param name="directory">The directory.</param>
        ''' <returns>The description.</returns>
        ''' <exception cref="KeyNotFoundException">Thrown when the directory does not exist.</exception>
        Public Function GetDescription(directory As String) As String
            Dim index As Integer = Me.IndexOfDirectory(directory)
            If index < 0 Then
                Throw New KeyNotFoundException($"Directory not found: {directory}")
            End If
            Return Me.entries(index).Description
        End Function

        ''' <summary>
        ''' Gets the entries sorted by description (culture-sensitive, case-insensitive).
        ''' </summary>
        ''' <returns>A new list with the sorted entries.</returns>
        Public Function GetSortedByDescription() As List(Of SendToDirectoryEntry)
            Dim sorted As New List(Of SendToDirectoryEntry)(Me.entries)
            sorted.Sort(Function(x As SendToDirectoryEntry, y As SendToDirectoryEntry) _
                            String.Compare(x.Description, y.Description, StringComparison.CurrentCultureIgnoreCase))
            Return sorted
        End Function

        ''' <summary>
        ''' Serializes the collection to the INI format (<c>Desc1&gt;Dir1|Desc2&gt;Dir2</c>).
        ''' </summary>
        ''' <returns>The serialized value; an empty string when the collection is empty.</returns>
        Public Function Serialize() As String
            Dim parts(Me.entries.Count - 1) As String
            For index As Integer = 0 To Me.entries.Count - 1
                parts(index) = Me.entries(index).Serialize()
            Next
            Return String.Join(SendToDirectoryEntry.EntrySeparator.ToString(), parts)
        End Function

        ''' <summary>
        ''' Gets the index of the entry with the specified description.
        ''' </summary>
        ''' <param name="description">The description.</param>
        ''' <returns>The zero-based index, or -1 if not found.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Private Function IndexOfDescription(description As String) As Integer
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(description)
#Else
            If description Is Nothing Then
                Throw New ArgumentNullException(NameOf(description))
            End If
#End If
            Dim trimmed As String = description.Trim()
            Return Me.entries.FindIndex(Function(e As SendToDirectoryEntry) String.Equals(e.Description, trimmed, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Gets the index of the entry with the specified directory.
        ''' </summary>
        ''' <param name="directory">The directory.</param>
        ''' <returns>The zero-based index, or -1 if not found.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Private Function IndexOfDirectory(directory As String) As Integer
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(directory)
#Else
            If directory Is Nothing Then
                Throw New ArgumentNullException(NameOf(directory))
            End If
#End If
            Dim trimmed As String = directory.Trim()
            Return Me.entries.FindIndex(Function(e As SendToDirectoryEntry) String.Equals(e.Directory, trimmed, StringComparison.OrdinalIgnoreCase))
        End Function

    End Class

End Namespace
