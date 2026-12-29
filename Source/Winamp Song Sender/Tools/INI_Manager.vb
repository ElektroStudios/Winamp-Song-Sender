' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="INI_Manager.vb" company="Elektro Studios">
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

#Region " INI Manager "

' [ INI Manager ]
'
' // By Elektro H@cker
'
' Examples :
'
' INI_Manager.Set_Value(".\Test.ini", "TextValue", TextBox1.Text) ' Save
' Dim value As String = Nothing
' If INI_Manager.TryGet_Value(".\Test.ini", "TextValue", value) Then TextBox1.Text = value ' Load
' INI_Manager.Delete_Value(".\Test.ini", "TextValue") ' Delete
' INI_Manager.Sort_Values(".\Test.ini") ' Sort INI File

''' <summary>
''' Manages simple <c>Key=Value</c> INI files (without sections).
''' </summary>
''' <remarks>Keys are compared case-insensitively (ordinal). Values can contain the '=' character.</remarks>
Public NotInheritable Class INI_Manager

    ''' <summary>
    ''' The default INI file location (next to the executable, named after the process).
    ''' </summary>
    Public Shared ReadOnly INI_File As String =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"{Process.GetCurrentProcess().ProcessName}.ini")

    ''' <summary>
    ''' The encoding used to write INI files.
    ''' </summary>
    Private Shared ReadOnly FileEncoding As Encoding = New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)

    ''' <summary>
    ''' Prevents a default instance of the <see cref="INI_Manager"/> class from being created.
    ''' </summary>
    Private Sub New()
    End Sub

    ''' <summary>
    ''' Sets a value, creating the INI file and/or the key if they do not exist.
    ''' </summary>
    ''' <param name="File">The INI file location.</param>
    ''' <param name="ValueName">The value name (key).</param>
    ''' <param name="Value">The value data.</param>
    ''' <exception cref="ArgumentNullException">Thrown when an argument is <see langword="Nothing"/>.</exception>
    ''' <exception cref="ArgumentException">Thrown when an argument has an invalid format.</exception>
    Public Shared Sub Set_Value(File As String, ValueName As String, Value As String)

        INI_Manager.ValidateFile(File)
        INI_Manager.ValidateValueName(ValueName)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Value)
#Else
        If Value Is Nothing Then
            Throw New ArgumentNullException(NameOf(Value))
        End If
#End If
        If Value.IndexOfAny({ControlChars.Cr, ControlChars.Lf}) >= 0 Then
            Throw New ArgumentException("The value cannot contain new-line characters.", NameOf(Value))
        End If

        Dim lines As New List(Of String)
        If IO.File.Exists(File) Then
            lines.AddRange(IO.File.ReadAllLines(File, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
        End If

        Dim newLine As String = $"{ValueName}={Value}"
        Dim index As Integer = INI_Manager.IndexOfKey(lines, ValueName)
        If index >= 0 Then
            lines(index) = newLine
        Else
            lines.Add(newLine)
        End If

        IO.File.WriteAllLines(File, lines.ToArray(), INI_Manager.FileEncoding)

    End Sub

    ''' <summary>
    ''' Gets a value.
    ''' </summary>
    ''' <param name="File">The INI file location.</param>
    ''' <param name="ValueName">The value name (key).</param>
    ''' <returns>The value data.</returns>
    ''' <exception cref="FileNotFoundException">Thrown when the INI file does not exist.</exception>
    ''' <exception cref="KeyNotFoundException">Thrown when the key does not exist.</exception>
    Public Shared Function Get_Value(File As String, ValueName As String) As String

        INI_Manager.ValidateFile(File)
        INI_Manager.ValidateValueName(ValueName)
        If Not IO.File.Exists(File) Then
            Throw New FileNotFoundException($"INI file not found: {File}", File)
        End If

        Dim value As String = Nothing
        If Not INI_Manager.TryGet_Value(File, ValueName, value) Then
            Throw New KeyNotFoundException($"Key '{ValueName}' not found in INI file: {File}")
        End If
        Return value

    End Function

    ''' <summary>
    ''' Tries to get a value.
    ''' </summary>
    ''' <param name="File">The INI file location.</param>
    ''' <param name="ValueName">The value name (key).</param>
    ''' <param name="Value">When this method returns <see langword="True"/>, contains the value data.</param>
    ''' <returns><see langword="True"/> if the INI file and the key exist; otherwise, <see langword="False"/>.</returns>
    Public Shared Function TryGet_Value(File As String, ValueName As String, ByRef Value As String) As Boolean

        INI_Manager.ValidateFile(File)
        INI_Manager.ValidateValueName(ValueName)
        Value = Nothing

        If Not IO.File.Exists(File) Then
            Return False
        End If

        Dim lines As New List(Of String)(IO.File.ReadAllLines(File, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
        Dim index As Integer = INI_Manager.IndexOfKey(lines, ValueName)
        If index < 0 Then
            Return False
        End If

        ' Everything after the FIRST '=' is the value (values may contain '=').
        Value = lines(index).Substring(ValueName.Length + 1)
        Return True

    End Function

    ''' <summary>
    ''' Deletes a key.
    ''' </summary>
    ''' <param name="File">The INI file location.</param>
    ''' <param name="ValueName">The value name (key).</param>
    ''' <exception cref="FileNotFoundException">Thrown when the INI file does not exist.</exception>
    ''' <exception cref="KeyNotFoundException">Thrown when the key does not exist.</exception>
    Public Shared Sub Delete_Value(File As String, ValueName As String)

        INI_Manager.ValidateFile(File)
        INI_Manager.ValidateValueName(ValueName)
        If Not IO.File.Exists(File) Then
            Throw New FileNotFoundException($"INI file not found: {File}", File)
        End If

        Dim lines As New List(Of String)(IO.File.ReadAllLines(File, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
        Dim index As Integer = INI_Manager.IndexOfKey(lines, ValueName)
        If index < 0 Then
            Throw New KeyNotFoundException($"Key '{ValueName}' not found in INI file: {File}")
        End If

        lines.RemoveAt(index)
        IO.File.WriteAllLines(File, lines.ToArray(), INI_Manager.FileEncoding)

    End Sub

    ''' <summary>
    ''' Sorts the entire INI file (ordinal, case-insensitive) and removes empty lines.
    ''' </summary>
    ''' <param name="File">The INI file location.</param>
    ''' <exception cref="FileNotFoundException">Thrown when the INI file does not exist.</exception>
    Public Shared Sub Sort_Values(File As String)

        INI_Manager.ValidateFile(File)
        If Not IO.File.Exists(File) Then
            Throw New FileNotFoundException($"INI file not found: {File}", File)
        End If

        Dim lines As New List(Of String)
        For Each line As String In IO.File.ReadAllLines(File, New UTF8Encoding(encoderShouldEmitUTF8Identifier:=False))
            If line.Trim().Length <> 0 Then
                lines.Add(line)
            End If
        Next

        lines.Sort(StringComparer.OrdinalIgnoreCase)
        IO.File.WriteAllLines(File, lines.ToArray(), INI_Manager.FileEncoding)

    End Sub

    ''' <summary>
    ''' Gets the index of the line that defines the specified key.
    ''' </summary>
    ''' <param name="lines">The INI lines.</param>
    ''' <param name="valueName">The key.</param>
    ''' <returns>The zero-based line index, or -1 if not found.</returns>
    Private Shared Function IndexOfKey(lines As List(Of String), valueName As String) As Integer
        Dim prefix As String = $"{valueName}="
        Return lines.FindIndex(Function(line As String) line.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
    End Function

    ''' <summary>
    ''' Validates the INI file argument.
    ''' </summary>
    ''' <param name="file">The INI file location.</param>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    ''' <exception cref="ArgumentException">The settings path is empty or contains only whitespace.</exception>
    Private Shared Sub ValidateFile(file As String)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(file)
#Else
        If file Is Nothing Then
            Throw New ArgumentNullException(NameOf(file))
        End If
#End If
        If file.Trim().Length = 0 Then
            Throw New ArgumentException("The INI file path cannot be empty or white-space.", NameOf(file))
        End If
    End Sub

    ''' <summary>
    ''' Validates the value name (key) argument.
    ''' </summary>
    ''' <param name="valueName">The value name (key).</param>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    ''' <exception cref="ArgumentException">The key is empty or contains an invalid character.</exception>
    Private Shared Sub ValidateValueName(valueName As String)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(valueName)
#Else
        If valueName Is Nothing Then
            Throw New ArgumentNullException(NameOf(valueName))
        End If
#End If
        If valueName.Trim().Length = 0 Then
            Throw New ArgumentException("The value name cannot be empty or white-space.", NameOf(valueName))
        End If
        If valueName.IndexOfAny({"="c, ControlChars.Cr, ControlChars.Lf}) >= 0 Then
            Throw New ArgumentException($"The value name cannot contain '=' or new-line characters: {valueName}", NameOf(valueName))
        End If
    End Sub

End Class

#End Region
