' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="SettingValueParser.vb" company="Elektro Studios">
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
Imports System.IO

#End Region

Namespace Core

    ''' <summary>
    ''' Strict parsing of the values stored in the INI settings file.
    ''' </summary>
    Public NotInheritable Class SettingValueParser

        ''' <summary>
        ''' Prevents a default instance of the <see cref="SettingValueParser"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Parses a boolean setting (<c>True</c> or <c>False</c>, case-insensitive).
        ''' </summary>
        ''' <param name="settingName">The setting name (used in the error message).</param>
        ''' <param name="rawValue">The raw value read from the INI file.</param>
        ''' <returns>The parsed value.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="InvalidDataException">Thrown when the value is not a valid boolean.</exception>
        Public Shared Function ParseBoolean(settingName As String, rawValue As String) As Boolean
            SettingValueParser.ValidateArguments(settingName, rawValue)
            Dim result As Boolean
            If Not Boolean.TryParse(rawValue.Trim(), result) Then
                Throw New InvalidDataException($"Invalid value for setting '{settingName}': '{rawValue}'. Expected 'True' or 'False'.")
            End If
            Return result
        End Function

        ''' <summary>
        ''' Parses an integer setting (invariant culture) and validates its range.
        ''' </summary>
        ''' <param name="settingName">The setting name (used in the error message).</param>
        ''' <param name="rawValue">The raw value read from the INI file.</param>
        ''' <param name="minimum">The minimum allowed value (inclusive).</param>
        ''' <param name="maximum">The maximum allowed value (inclusive).</param>
        ''' <returns>The parsed value.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="minimum"/> is greater than <paramref name="maximum"/>.</exception>
        ''' <exception cref="InvalidDataException">Thrown when the value is not a valid integer or is out of range.</exception>
        Public Shared Function ParseInt32(settingName As String, rawValue As String, minimum As Integer, maximum As Integer) As Integer
            SettingValueParser.ValidateArguments(settingName, rawValue)
            If minimum > maximum Then
                Throw New ArgumentException($"The minimum ({minimum}) cannot be greater than the maximum ({maximum}).", NameOf(minimum))
            End If

            Dim result As Integer
            If Not Integer.TryParse(rawValue.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, result) Then
                Throw New InvalidDataException($"Invalid value for setting '{settingName}': '{rawValue}'. Expected an integer number.")
            End If

            If result < minimum OrElse result > maximum Then
                Throw New InvalidDataException($"Out of range value for setting '{settingName}': {result}. Expected a value between {minimum} and {maximum}.")
            End If

            Return result
        End Function

        ''' <summary>
        ''' Validates the common arguments.
        ''' </summary>
        ''' <param name="settingName">The setting name.</param>
        ''' <param name="rawValue">The raw value.</param>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Private Shared Sub ValidateArguments(settingName As String, rawValue As String)
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(settingName)
            ArgumentNullException.ThrowIfNull(rawValue)
#Else
            If settingName Is Nothing Then
                Throw New ArgumentNullException(NameOf(settingName))
            End If
            If rawValue Is Nothing Then
                Throw New ArgumentNullException(NameOf(rawValue))
            End If
#End If
        End Sub

    End Class

End Namespace
