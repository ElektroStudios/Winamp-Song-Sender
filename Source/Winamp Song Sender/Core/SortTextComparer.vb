Option Explicit On
Option Strict On
Option Infer Off

Imports System.Globalization

Namespace Core

    ''' <summary>Orders empty text, numbers, dates, and other text consistently within a column.</summary>
    Friend Module SortTextComparer

        ''' <summary>Compares display strings using the same type precedence for every pair.</summary>
        ''' <param name="left">The first display value.</param>
        ''' <param name="right">The second display value.</param>
        ''' <param name="culture">The culture used for parsing and comparing display values.</param>
        ''' <returns>A signed integer indicating the sort order.</returns>
        Friend Function Compare(left As String, right As String, culture As CultureInfo) As Integer
            If left.Length = 0 Then Return If(right.Length = 0, 0, -1)
            If right.Length = 0 Then Return 1

            Const Styles As NumberStyles = NumberStyles.Float Or NumberStyles.AllowThousands
            Dim leftNumber As Double
            Dim rightNumber As Double
            Dim leftNumeric As Boolean = Double.TryParse(left, Styles, culture, leftNumber)
            Dim rightNumeric As Boolean = Double.TryParse(right, Styles, culture, rightNumber)
            If leftNumeric OrElse rightNumeric Then
                If leftNumeric AndAlso rightNumeric Then Return leftNumber.CompareTo(rightNumber)
                Return If(leftNumeric, -1, 1)
            End If

            Dim leftDate As DateTime
            Dim rightDate As DateTime
            Dim leftTemporal As Boolean = DateTime.TryParse(left, culture, DateTimeStyles.None, leftDate)
            Dim rightTemporal As Boolean = DateTime.TryParse(right, culture, DateTimeStyles.None, rightDate)
            If leftTemporal OrElse rightTemporal Then
                If leftTemporal AndAlso rightTemporal Then Return leftDate.CompareTo(rightDate)
                Return If(leftTemporal, -1, 1)
            End If

            Return culture.CompareInfo.Compare(left, right, CompareOptions.None)
        End Function
    End Module
End Namespace
