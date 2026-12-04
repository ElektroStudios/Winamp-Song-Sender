' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="DisplayFormatter.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Globalization

#End Region

Namespace Core

    ''' <summary>
    ''' Formatting and calculation helpers for values shown in the user-interface.
    ''' </summary>
    Public NotInheritable Class DisplayFormatter

        ''' <summary>
        ''' Prevents a default instance of the <see cref="DisplayFormatter"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Formats a duration as <c>hh:mm:ss</c>, where the hours are the TOTAL hours (they can exceed 23).
        ''' </summary>
        ''' <param name="milliseconds">The duration, in milliseconds.</param>
        ''' <returns>The formatted duration.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="milliseconds"/> is negative.</exception>
        Public Shared Function FormatDuration(milliseconds As Long) As String

#If NETCOREAPP Then
            ArgumentOutOfRangeException.ThrowIfNegative(milliseconds)
#Else
            If milliseconds < 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(milliseconds), milliseconds, "The duration cannot be negative.")
            End If
#End If

            Dim totalSeconds As Long = milliseconds \ 1000
            Dim hours As Long = totalSeconds \ 3600
            Dim minutes As Long = (totalSeconds Mod 3600) \ 60
            Dim seconds As Long = totalSeconds Mod 60

            Return String.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}:{2:00}", hours, minutes, seconds)

        End Function

        ''' <summary>Formats the source column without modifying the path used by the send queue.</summary>
        ''' <param name="source">The full source text stored in the list item.</param>
        ''' <param name="fileNamesOnly">Whether to show just the final path component.</param>
        ''' <returns>The display text, including any literal ampersands.</returns>
        ''' <exception cref="ArgumentNullException">The source is null.</exception>
        Public Shared Function GetQueueSourceText(source As String, fileNamesOnly As Boolean) As String
            If source Is Nothing Then Throw New ArgumentNullException(NameOf(source))
            If Not fileNamesOnly Then Return source
            Dim separator As Integer = Math.Max(source.LastIndexOf("\"c), source.LastIndexOf("/"c))
            Return source.Substring(separator + 1)
        End Function

        ''' <summary>
        ''' Calculates the percentage that <paramref name="currentValue"/> represents of <paramref name="total"/>.
        ''' </summary>
        ''' <param name="currentValue">The current value. Must be between zero and <paramref name="total"/>.</param>
        ''' <param name="total">The total value. Must be greater than zero.</param>
        ''' <param name="keepDecimals">If <see langword="False"/>, the result is rounded to an integer (midpoint away from zero).</param>
        ''' <returns>The percentage (0 to 100).</returns>
        ''' <exception cref="ArgumentOutOfRangeException">Thrown when an argument is out of range or is not a number.</exception>
        Public Shared Function CalculatePercentage(currentValue As Double, total As Double, keepDecimals As Boolean) As Double

            If Double.IsNaN(total) OrElse Double.IsInfinity(total) OrElse total <= 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(total), total, "The total must be a finite number greater than zero.")
            End If

            If Double.IsNaN(currentValue) OrElse currentValue < 0 OrElse currentValue > total Then
                Throw New ArgumentOutOfRangeException(NameOf(currentValue), currentValue, "The current value must be between zero and the total.")
            End If

            Dim percentage As Double = (currentValue / total) * 100.0R
            Return If(keepDecimals, percentage, Math.Round(percentage, MidpointRounding.AwayFromZero))

        End Function

    End Class

End Namespace
