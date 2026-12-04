' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="SortListView.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections
Imports System.Globalization
Imports System.Windows.Forms
Imports Winamp_Song_Sender.Core

#End Region

Namespace Tools

    ''' <summary>
    ''' Compares two <see cref="ListViewItem"/> by the text of a column, detecting numbers and dates.
    ''' </summary>
    Public NotInheritable Class SortListView : Implements IComparer

        ''' <summary>
        ''' The zero-based index of the column to compare.
        ''' </summary>
        Private ReadOnly columnIndex As Integer

        ''' <summary>
        ''' The sort order.
        ''' </summary>
        Private ReadOnly sortOrder As SortOrder

        ''' <summary>
        ''' Initializes a new instance of the <see cref="SortListView"/> class.
        ''' </summary>
        ''' <param name="columnIndex">The zero-based index of the column to compare.</param>
        ''' <param name="sortOrder">The sort order (<see cref="SortOrder.Ascending"/> or <see cref="SortOrder.Descending"/>).</param>
        ''' <exception cref="ArgumentOutOfRangeException">Thrown when an argument is out of range.</exception>
        Public Sub New(columnIndex As Integer, sortOrder As SortOrder)

#If NETCOREAPP Then
            ArgumentOutOfRangeException.ThrowIfNegative(columnIndex)
#Else
            If columnIndex < 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(columnIndex), columnIndex, "The column index cannot be negative.")
            End If
#End If

            If sortOrder <> SortOrder.Ascending AndAlso sortOrder <> SortOrder.Descending Then
                Throw New ArgumentOutOfRangeException(NameOf(sortOrder), sortOrder, "The sort order must be Ascending or Descending.")
            End If

            Me.columnIndex = columnIndex
            Me.sortOrder = sortOrder

        End Sub

        ''' <summary>
        ''' Compares two <see cref="ListViewItem"/> objects.
        ''' </summary>
        ''' <param name="x">The first item.</param>
        ''' <param name="y">The second item.</param>
        ''' <returns>A signed integer that indicates the relative order of <paramref name="x"/> and <paramref name="y"/>.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when an argument is not a <see cref="ListViewItem"/>.</exception>
        Public Function Compare(x As Object, y As Object) As Integer Implements IComparer.Compare

            Dim textX As String = Me.GetColumnText(x, NameOf(x))
            Dim textY As String = Me.GetColumnText(y, NameOf(y))

            ' Swapping the operands (instead of negating the result) avoids an overflow with Integer.MinValue.
            Return If(Me.sortOrder = SortOrder.Ascending,
                      SortTextComparer.Compare(textX, textY, CultureInfo.CurrentCulture),
                      SortTextComparer.Compare(textY, textX, CultureInfo.CurrentCulture))

        End Function

        ''' <summary>
        ''' Gets the text of the compared column (an empty string when the item has fewer columns).
        ''' </summary>
        ''' <param name="value">The item.</param>
        ''' <param name="parameterName">The parameter name (for the exception message).</param>
        ''' <returns>The column text.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">The supplied object is not a list item.</exception>
        Private Function GetColumnText(value As Object, parameterName As String) As String

            If value Is Nothing Then
                Throw New ArgumentNullException(parameterName)
            End If

            Dim item As ListViewItem = TryCast(value, ListViewItem)
            If item Is Nothing Then
                Throw New ArgumentException($"The value must be a {NameOf(ListViewItem)}, but was {value.GetType().FullName}.", parameterName)
            End If

            Return If(item.SubItems.Count <= Me.columnIndex, String.Empty, item.SubItems(Me.columnIndex).Text)

        End Function

    End Class

End Namespace
