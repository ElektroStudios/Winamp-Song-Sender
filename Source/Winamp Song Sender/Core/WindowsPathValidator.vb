' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="WindowsPathValidator.vb" company="Elektro Studios">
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
    ''' Deterministic validation and splitting of Windows paths.
    ''' </summary>
    ''' <remarks>
    ''' The rules are explicit (they do not depend on <see cref="IO.Path.GetInvalidPathChars"/>,
    ''' whose result changes between .NET versions and operating systems).
    ''' </remarks>
    Public NotInheritable Class WindowsPathValidator

        ''' <summary>
        ''' Characters that are never valid inside a Windows path component.
        ''' </summary>
        Private Shared ReadOnly InvalidComponentCharacters As Char() = {""""c, "<"c, ">"c, "|"c, ":"c, "*"c, "?"c, "/"c}

        ''' <summary>
        ''' Prevents a default instance of the <see cref="WindowsPathValidator"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Determines whether the specified text is a valid absolute Windows directory path,
        ''' either a drive path (<c>C:\Music</c>) or a UNC path (<c>\\Server\Share\Music</c>).
        ''' </summary>
        ''' <param name="path">The path to validate.</param>
        ''' <returns><see langword="True"/> if the path is valid; otherwise, <see langword="False"/>.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="path"/> is <see langword="Nothing"/>.</exception>
        Public Shared Function IsValidDirectoryPath(path As String) As Boolean

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(path)
#Else
            If path Is Nothing Then
                Throw New ArgumentNullException(NameOf(path))
            End If
#End If

            Dim components As String() = Nothing
            If Not WindowsPathValidator.TrySplitRoot(path, components) Then
                Return False
            End If

            ' A single trailing backslash is allowed ("C:\Music\"); any other empty component ("C:\a\\b") is not.
            Dim lastIndex As Integer = components.Length - 1
            If lastIndex >= 0 AndAlso components(lastIndex).Length = 0 Then
                lastIndex -= 1
            End If

            For index As Integer = 0 To lastIndex
                If Not WindowsPathValidator.IsValidComponent(components(index)) Then
                    Return False
                End If
            Next

            Return True

        End Function

        ''' <summary>
        ''' Determines whether the specified text is an absolute local or UNC Windows FILE path
        ''' (as opposed to, for example, an internet stream URL such as <c>http://host/stream</c>).
        ''' </summary>
        ''' <param name="path">The path to validate.</param>
        ''' <returns><see langword="True"/> if the path is a valid absolute file path; otherwise, <see langword="False"/>.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="path"/> is <see langword="Nothing"/>.</exception>
        Public Shared Function IsAbsoluteFilePath(path As String) As Boolean

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(path)
#Else
            If path Is Nothing Then
                Throw New ArgumentNullException(NameOf(path))
            End If
#End If

#If NETCOREAPP Then
            If path.EndsWith("\"c) Then
#Else
            If path.EndsWith("\", StringComparison.Ordinal) Then
#End If
                Return False
            End If

            Dim separatorIndex As Integer = path.LastIndexOf("\"c)
            If separatorIndex < 0 Then
                Return False
            End If

            ' The directory part must be valid (the root "C:\" is included), and the file name too.
            Return WindowsPathValidator.IsValidDirectoryPath(path.Substring(0, separatorIndex + 1)) AndAlso
                   WindowsPathValidator.IsValidComponent(path.Substring(separatorIndex + 1))

        End Function

        ''' <summary>
        ''' Gets the directory part of an absolute Windows file path.
        ''' </summary>
        ''' <param name="filePath">The absolute file path.</param>
        ''' <returns>The directory part, without the trailing backslash (except for a drive root, e.g. <c>C:\</c>).</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="filePath"/> is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is not an absolute file path.</exception>
        Public Shared Function GetDirectoryName(filePath As String) As String
            WindowsPathValidator.EnsureAbsoluteFilePath(filePath)
            Dim separatorIndex As Integer = filePath.LastIndexOf("\"c)
            Dim directory As String = filePath.Substring(0, separatorIndex)
            Return If(directory.Length = 2 AndAlso directory(1) = ":"c, $"{directory}\", directory)
        End Function

        ''' <summary>
        ''' Gets the file name part of an absolute Windows file path.
        ''' </summary>
        ''' <param name="filePath">The absolute file path.</param>
        ''' <returns>The file name, including its extension.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="filePath"/> is <see langword="Nothing"/>.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="filePath"/> is not an absolute file path.</exception>
        Public Shared Function GetFileName(filePath As String) As String
            WindowsPathValidator.EnsureAbsoluteFilePath(filePath)
            Return filePath.Substring(filePath.LastIndexOf("\"c) + 1)
        End Function

        ''' <summary>
        ''' Throws if the specified text is not an absolute Windows file path.
        ''' </summary>
        ''' <param name="filePath">The file path.</param>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        ''' <exception cref="ArgumentException">The supplied value is not an absolute Windows file path.</exception>
        Private Shared Sub EnsureAbsoluteFilePath(filePath As String)
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(filePath)
#Else
            If filePath Is Nothing Then
                Throw New ArgumentNullException(NameOf(filePath))
            End If
#End If
            If Not WindowsPathValidator.IsAbsoluteFilePath(filePath) Then
                Throw New ArgumentException($"The value is not an absolute Windows file path: {filePath}", NameOf(filePath))
            End If
        End Sub

        ''' <summary>
        ''' Validates the root of a path and returns the remaining components.
        ''' </summary>
        ''' <param name="path">The path.</param>
        ''' <param name="components">When this method returns <see langword="True"/>, the components that follow the root.</param>
        ''' <returns><see langword="True"/> if the path has a valid drive or UNC root; otherwise, <see langword="False"/>.</returns>
        Private Shared Function TrySplitRoot(path As String, ByRef components As String()) As Boolean

            ' Drive root: "X:\" where X is an ASCII letter.
            If path.Length >= 3 AndAlso WindowsPathValidator.IsAsciiLetter(path(0)) AndAlso path(1) = ":"c AndAlso path(2) = "\"c Then
                Dim remainder As String = path.Substring(3)
                components = If(remainder.Length = 0, New String() {}, remainder.Split("\"c))
                Return True
            End If

            ' UNC root: "\\server\share".
            If path.StartsWith("\\", StringComparison.Ordinal) Then
                Dim parts As String() = path.Substring(2).Split("\"c)
                If parts.Length < 2 OrElse
                   Not WindowsPathValidator.IsValidComponent(parts(0)) OrElse
                   Not WindowsPathValidator.IsValidComponent(parts(1)) Then
                    Return False
                End If
                Dim rest(parts.Length - 3) As String
                Array.Copy(parts, 2, rest, 0, rest.Length)
                components = rest
                Return True
            End If

            Return False

        End Function

        ''' <summary>
        ''' Determines whether a single path component (directory or file name) is valid.
        ''' </summary>
        ''' <param name="component">The component.</param>
        ''' <returns><see langword="True"/> if valid; otherwise, <see langword="False"/>.</returns>
        Private Shared Function IsValidComponent(component As String) As Boolean
            If component.Trim().Length = 0 Then
                Return False
            End If
            For Each c As Char In component
                If AscW(c) < 32 OrElse Array.IndexOf(WindowsPathValidator.InvalidComponentCharacters, c) >= 0 Then
                    Return False
                End If
            Next
            Return True
        End Function

        ''' <summary>
        ''' Determines whether the character is an ASCII letter.
        ''' </summary>
        ''' <param name="c">The character.</param>
        ''' <returns><see langword="True"/> if it is an ASCII letter; otherwise, <see langword="False"/>.</returns>
        Private Shared Function IsAsciiLetter(c As Char) As Boolean
            Return (c >= "A"c AndAlso c <= "Z"c) OrElse (c >= "a"c AndAlso c <= "z"c)
        End Function

    End Class

End Namespace
