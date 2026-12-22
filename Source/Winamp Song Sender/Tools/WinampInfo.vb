' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' ***********************************************************************
' <copyright file="WinampInfo.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.ComponentModel
Imports System.Runtime.InteropServices
Imports System.Text
Imports Winamp_Song_Sender.Core

#End Region

' [ Winamp Info Functions ]
'
' // By Elektro H@cker
'
' Examples:
' MsgBox(WinampInfo.Title)    ' Result: Artist - Title
' Dim file As String = Nothing
' If WinampInfo.TryGetFileName(file) Then MsgBox(file) ' Result: C:\Title.ext

''' <summary>
''' Retrieves information about the song that is currently loaded in Winamp.
''' </summary>
Public NotInheritable Class WinampInfo

    ''' <summary>
    ''' The window class name of the Winamp main window.
    ''' </summary>
    Private Const WinampClassName As String = "Winamp v1.x"

    ''' <summary>
    ''' <c>WM_USER</c> message, used by the Winamp IPC interface.
    ''' </summary>
    Private Const WM_USER As Integer = &H400

    ''' <summary>
    ''' Winamp IPC: gets the current playlist position.
    ''' </summary>
    Private Const IPC_GETLISTPOS As Integer = 125

    ''' <summary>
    ''' Winamp IPC: gets a pointer (in Winamp's address space) to the ANSI file name of a playlist entry.
    ''' </summary>
    Private Const IPC_GETPLAYLISTFILE As Integer = 211

    ''' <summary>Gets the UTF-16 file name pointer for a playlist entry.</summary>
    Private Const IPC_GETPLAYLISTFILEW As Integer = 214

    ''' <summary>Gets the UTF-16 file name of the loaded playing track, not the shared playlist text buffer.</summary>
    Private Const IPC_GET_PLAYING_FILENAME As Integer = 3031

    ''' <summary>Default Winamp result for an unrecognized IPC request.</summary>
    Private Const UnsupportedIpcResult As Integer = 1

    ''' <summary>
    ''' <c>PROCESS_VM_READ</c> access right.
    ''' </summary>
    Private Const PROCESS_VM_READ As Integer = &H10

    ''' <summary>
    ''' The maximum path length to read, in encoding units, before the terminator.
    ''' </summary>
    Private Const MaxPathUnits As Integer = 260

    ''' <summary>
    ''' <c>ERROR_PARTIAL_COPY</c> Win32 error code.
    ''' </summary>
    Private Const ERROR_PARTIAL_COPY As Integer = 299

    ''' <summary>
    ''' Prevents a default instance of the <see cref="WinampInfo"/> class from being created.
    ''' </summary>
    Private Sub New()
    End Sub

#Region " P/Invoking "

    ''' <summary>Locates a top-level window by class and caption.</summary>
    ''' <param name="lpClassName">Window class to match.</param>
    ''' <param name="lpWindowName">Window caption to match.</param>
    ''' <returns>The matching window handle, or zero when absent.</returns>
    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function FindWindow(lpClassName As String, lpWindowName As String) As IntPtr
    End Function

    ''' <summary>Queries the window caption length.</summary>
    ''' <param name="hWnd">Target window handle.</param>
    ''' <returns>The caption length excluding its terminator.</returns>
    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function GetWindowTextLength(hWnd As IntPtr) As Integer
    End Function

    ''' <summary>Copies the window caption to a text buffer.</summary>
    ''' <param name="hWnd">Target window handle.</param>
    ''' <param name="lpString">Buffer that receives the window caption.</param>
    ''' <param name="nMaxCount">Capacity of the caption buffer including the terminator.</param>
    ''' <returns>The number of characters copied excluding the terminator.</returns>
    <DllImport("user32.dll", CharSet:=CharSet.Unicode, SetLastError:=True)>
    Private Shared Function GetWindowText(hWnd As IntPtr, lpString As StringBuilder, nMaxCount As Integer) As Integer
    End Function

    ''' <summary>Retrieves the thread and process that own a window.</summary>
    ''' <param name="hWnd">Target window handle.</param>
    ''' <param name="lpdwProcessId">Receives the identifier of the process that created the window.</param>
    ''' <returns>The thread identifier, or zero on failure.</returns>
    <DllImport("user32.dll", SetLastError:=True)>
    Private Shared Function GetWindowThreadProcessId(hWnd As IntPtr, ByRef lpdwProcessId As Integer) As Integer
    End Function

    ''' <summary>Delivers a synchronous window message.</summary>
    ''' <param name="hWnd">Target window handle.</param>
    ''' <param name="msg">Message identifier.</param>
    ''' <param name="wParam">First message argument.</param>
    ''' <param name="lParam">Second message argument.</param>
    ''' <returns>The window procedure result for the message.</returns>
    <DllImport("user32.dll", CharSet:=CharSet.Auto, SetLastError:=False)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    ''' <summary>Opens a process with the requested access rights.</summary>
    ''' <param name="dwDesiredAccess">Requested process access rights.</param>
    ''' <param name="bInheritHandle">Whether child processes can inherit the handle.</param>
    ''' <param name="dwProcessId">Identifier of the process to open.</param>
    ''' <returns>The process handle to close after use, or zero on failure.</returns>
    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function OpenProcess(dwDesiredAccess As Integer, <MarshalAs(UnmanagedType.Bool)> bInheritHandle As Boolean, dwProcessId As Integer) As IntPtr
    End Function

    ''' <summary>Reads the requested process data into the supplied buffer.</summary>
    ''' <param name="hProcess">Handle of the player process.</param>
    ''' <param name="lpBaseAddress">Starting address in the player process.</param>
    ''' <param name="lpBuffer">Local data buffer.</param>
    ''' <param name="nSize">Number of bytes requested.</param>
    ''' <param name="lpNumberOfBytesRead">Receives the number of bytes read.</param>
    ''' <returns>True if the read succeeded.</returns>
    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function ReadProcessMemory(hProcess As IntPtr, lpBaseAddress As IntPtr, <Out> lpBuffer As Byte(), nSize As IntPtr, ByRef lpNumberOfBytesRead As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>Releases a native object handle.</summary>
    ''' <param name="hObject">Handle to release.</param>
    ''' <returns>True if the handle was closed.</returns>
    <DllImport("kernel32.dll", SetLastError:=True)>
    Private Shared Function CloseHandle(hObject As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

#End Region

    ''' <summary>
    ''' Determines whether Winamp is running.
    ''' </summary>
    ''' <returns><see langword="True"/> if the Winamp main window exists; otherwise, <see langword="False"/>.</returns>
    Public Shared Function IsRunning() As Boolean
        Return Not WinampInfo.FindWindow(WinampClassName, Nothing).Equals(IntPtr.Zero)
    End Function

    ''' <summary>
    ''' Gets the title of the current song (e.g. <c>Artist - Title</c>), parsed from the Winamp main window text.
    ''' </summary>
    ''' <returns>The song title.</returns>
    ''' <exception cref="InvalidOperationException">Thrown when Winamp is not running.</exception>
    Public Shared Function Title() As String

        Dim hWnd As IntPtr = WinampInfo.GetWinampWindow()

        ' The buffer is sized from the real text length, so long titles are never truncated.
        Dim length As Integer = WinampInfo.GetWindowTextLength(hWnd)
        If length <= 0 Then
            Return String.Empty
        End If

        Dim buffer As New StringBuilder(length + 1)
        Dim copied As Integer = WinampInfo.GetWindowText(hWnd, buffer, buffer.Capacity)
        Return WinampTitleParser.Parse(buffer.ToString(0, Math.Min(copied, buffer.Length)))

    End Function

    ''' <summary>
    ''' Gets the full path of the current playlist entry.
    ''' </summary>
    ''' <returns>The file path (or URL, for internet streams).</returns>
    ''' <exception cref="InvalidOperationException">Thrown when Winamp is not running or there is no current playlist entry.</exception>
    ''' <exception cref="Win32Exception">Thrown when the memory of the Winamp process cannot be read.</exception>
    Public Shared Function FileName() As String
        Dim result As String = Nothing
        If Not WinampInfo.TryGetFileName(result) Then
            Throw New InvalidOperationException("Winamp has no current playlist entry.")
        End If
        Return result
    End Function

    ''' <summary>
    ''' Tries to get the full path of the current playlist entry.
    ''' </summary>
    ''' <param name="result">When this method returns <see langword="True"/>, the file path (or URL, for internet streams).</param>
    ''' <returns><see langword="True"/> if there is a current playlist entry; <see langword="False"/> if the playlist is empty.</returns>
    ''' <exception cref="InvalidOperationException">Thrown when Winamp is not running.</exception>
    ''' <exception cref="Win32Exception">Thrown when the memory of the Winamp process cannot be read.</exception>
    Public Shared Function TryGetFileName(ByRef result As String) As Boolean

        result = Nothing
        Dim hWnd As IntPtr = WinampInfo.GetWinampWindow()
        Dim index As IntPtr = WinampInfo.SendMessage(hWnd, WM_USER, IntPtr.Zero, New IntPtr(IPC_GETLISTPOS))
        Return WinampInfo.TryReadPlaylistFile(hWnd, index, result)

    End Function

    ''' <summary>Reads the loaded track or a playlist entry using an already observed zero-based position.</summary>
    ''' <param name="position">The zero-based playlist position, or a negative unavailable value.</param>
    ''' <param name="result">The path or URL when available.</param>
    ''' <param name="preferPlayingFile">True to request the loaded playing or paused file before falling back to playlist IPC.</param>
    ''' <returns>True if the entry could be read; otherwise, false.</returns>
    ''' <exception cref="InvalidOperationException">Winamp is not running.</exception>
    ''' <exception cref="Win32Exception">Winamp process memory could not be read.</exception>
    Friend Shared Function TryGetFileName(position As Integer, ByRef result As String, Optional preferPlayingFile As Boolean = False) As Boolean
        result = Nothing
        If position < 0 Then Return False
        Return WinampInfo.TryReadPlaylistFile(WinampInfo.GetWinampWindow(), New IntPtr(position), result, preferPlayingFile)
    End Function

    ''' <summary>Selects the native file name address, preferring the loaded track when requested.</summary>
    ''' <param name="hWnd">The Winamp window handle.</param>
    ''' <param name="index">The pointer-sized playlist index.</param>
    ''' <param name="preferPlayingFile">Whether to use the loaded playing or paused file.</param>
    ''' <param name="sendMessage">The synchronous IPC sender.</param>
    ''' <param name="isUnicode">True when the returned address contains UTF-16 text.</param>
    ''' <returns>The remote address, or zero if no supported request returned a pointer.</returns>
    ''' <exception cref="ArgumentNullException">The IPC sender is null.</exception>
    Friend Shared Function GetFileNameAddress(hWnd As IntPtr, index As IntPtr, preferPlayingFile As Boolean,
                                             sendMessage As Func(Of IntPtr, Integer, IntPtr, IntPtr, IntPtr),
                                             ByRef isUnicode As Boolean) As IntPtr
        If sendMessage Is Nothing Then Throw New ArgumentNullException(NameOf(sendMessage))
        isUnicode = True

        ' Winamp reuses the same static buffer for playlist file and title requests.
        ' The loaded file IPC returns the separate FileName buffer instead.
        If preferPlayingFile Then
            Dim playingAddress As IntPtr = sendMessage(hWnd, WM_USER, IntPtr.Zero, New IntPtr(IPC_GET_PLAYING_FILENAME))
            If playingAddress.ToInt64() <> 0 AndAlso playingAddress.ToInt64() <> UnsupportedIpcResult Then Return playingAddress
        End If

        Dim remoteAddress As IntPtr = sendMessage(hWnd, WM_USER, index, New IntPtr(IPC_GETPLAYLISTFILEW))
        If remoteAddress.ToInt64() <> 0 AndAlso remoteAddress.ToInt64() <> UnsupportedIpcResult Then Return remoteAddress

        isUnicode = False
        remoteAddress = sendMessage(hWnd, WM_USER, index, New IntPtr(IPC_GETPLAYLISTFILE))
        If remoteAddress.ToInt64() = 0 OrElse remoteAddress.ToInt64() = UnsupportedIpcResult Then Return IntPtr.Zero
        Return remoteAddress
    End Function

    ''' <summary>Reads and decodes the path of the loaded track or a known playlist entry.</summary>
    ''' <param name="hWnd">The Winamp window handle.</param>
    ''' <param name="index">The pointer-sized playlist index.</param>
    ''' <param name="result">The decoded path or URL when available.</param>
    ''' <param name="preferPlayingFile">Whether to request the loaded file before playlist IPC.</param>
    ''' <returns>True if the entry could be read; otherwise, false.</returns>
    ''' <exception cref="Win32Exception">Winamp process memory could not be read.</exception>
    Private Shared Function TryReadPlaylistFile(hWnd As IntPtr, index As IntPtr, ByRef result As String,
                                                Optional preferPlayingFile As Boolean = False) As Boolean
        result = Nothing
        Dim processId As Integer
        WinampInfo.GetWindowThreadProcessId(hWnd, processId)
        If processId = 0 Then
            Throw New Win32Exception(Marshal.GetLastWin32Error(), "Cannot get the process id of the Winamp window.")
        End If

        ' Prepare the local buffer before requesting a pointer to Winamp-owned memory.
        Dim buffer((MaxPathUnits + 1) * 2 - 1) As Byte
        Dim hProcess As IntPtr = WinampInfo.OpenProcess(PROCESS_VM_READ, False, processId)
        If hProcess.Equals(IntPtr.Zero) Then
            Throw New Win32Exception(Marshal.GetLastWin32Error(), $"Cannot open the Winamp process (PID {processId}).")
        End If

        Dim bytesRead As IntPtr = IntPtr.Zero
        Dim isUnicode As Boolean
        Try
            Dim remoteAddress As IntPtr = WinampInfo.GetFileNameAddress(hWnd, index, preferPlayingFile, AddressOf WinampInfo.SendMessage, isUnicode)
            If remoteAddress = IntPtr.Zero Then Return False
            Dim requestedBytes As Integer = If(isUnicode, buffer.Length, MaxPathUnits + 1)
            If Not WinampInfo.ReadProcessMemory(hProcess, remoteAddress, buffer, New IntPtr(requestedBytes), bytesRead) Then
                Dim errorCode As Integer = Marshal.GetLastWin32Error()
                ' A partial copy is legitimate when the string lies near the end of a memory page.
                If errorCode <> ERROR_PARTIAL_COPY OrElse bytesRead.ToInt64() <= 0 Then
                    Throw New Win32Exception(errorCode, "Cannot read the file name from the Winamp process memory.")
                End If
            End If
        Finally
            WinampInfo.CloseHandle(hProcess)
        End Try

        result = WinampInfo.DecodePlaylistPath(buffer, bytesRead.ToInt64(), isUnicode)
        If result.Length = 0 Then
            result = Nothing
            Return False
        End If
        Return True

    End Function

    ''' <summary>Decodes a terminated playlist path from the bytes actually read.</summary>
    ''' <param name="buffer">The bytes copied from the playlist entry.</param>
    ''' <param name="validBytes">The number of bytes returned by the native read.</param>
    ''' <param name="isUnicode">True for UTF-16; false for the legacy ANSI code page.</param>
    ''' <returns>The decoded path, excluding its terminator.</returns>
    ''' <exception cref="InvalidOperationException">The byte count is invalid or the path is unterminated.</exception>
    Friend Shared Function DecodePlaylistPath(buffer As Byte(), validBytes As Long, isUnicode As Boolean) As String
        If validBytes <= 0 OrElse validBytes > buffer.Length Then
            Throw New InvalidOperationException("The file name read from Winamp has an invalid byte count.")
        End If

        Dim length As Integer = CInt(validBytes)
        If isUnicode Then
            ' A UTF-16 NUL can only start on a code-unit boundary.
            For offset As Integer = 0 To length - 2 Step 2
                If buffer(offset) = 0 AndAlso buffer(offset + 1) = 0 Then
                    Return Encoding.Unicode.GetString(buffer, 0, offset)
                End If
            Next
        Else
            Dim terminator As Integer = Array.IndexOf(buffer, CByte(0), 0, length)
            If terminator >= 0 Then
                Return Encoding.Default.GetString(buffer, 0, terminator)
            End If
        End If

        Throw New InvalidOperationException("The file name read from the Winamp process memory is not null-terminated.")
    End Function

    ''' <summary>
    ''' Gets the handle of the Winamp main window.
    ''' </summary>
    ''' <returns>The window handle.</returns>
    ''' <exception cref="InvalidOperationException">Thrown when Winamp is not running.</exception>
    Private Shared Function GetWinampWindow() As IntPtr
        Dim hWnd As IntPtr = WinampInfo.FindWindow(WinampClassName, Nothing)
        If hWnd.Equals(IntPtr.Zero) Then
            Throw New InvalidOperationException("Winamp is not running.")
        End If
        Return hWnd
    End Function

End Class
