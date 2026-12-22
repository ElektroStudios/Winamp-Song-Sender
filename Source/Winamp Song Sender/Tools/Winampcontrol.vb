
#Region " [WinAmp Control Class] "

Option Strict On

Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Windows.Forms
Imports Microsoft.Win32


''' <summary></summary>
Public Class clsWACC

#Region " WinAPI "

    Private Class WinAPI

#Region " user32.dll "
        '===============================          ================================
        '=============================  FindWindow  ==============================
        '===============================          ================================
        'Retrieves a handle to the top-level window whose class name and window
        'name match the specified strings.
        ''' <summary>Locates a top-level window by class and caption.</summary>
        ''' <param name="lpClassName">Window class to match.</param>
        ''' <param name="lpWindowName">Window caption to match.</param>
        ''' <returns>The matching window handle, or zero when absent.</returns>
        <DllImport("user32.dll", SetLastError:=True, CharSet:=CharSet.Auto)> _
        Public Shared Function FindWindow(ByVal lpClassName As String, _
                                          ByVal lpWindowName As String) As IntPtr
        End Function
        '=============================  FindWindow  ==============================


        '===============================         =================================
        '=============================  GetParent  ===============================
        '===============================         =================================
        'Retrieves a handle to the specified window's parent or owner.
        ''' <summary>Queries the parent or owner of a window.</summary>
        ''' <param name="hWnd">Target window handle.</param>
        ''' <returns>The parent or owner window handle, or zero.</returns>
        <DllImport("user32.dll", SetLastError:=True)> _
        Public Shared Function GetParent(ByVal hWnd As IntPtr) As IntPtr
        End Function
        'If the window is a child window, the return value is a handle to the 
        'parent window. If the window is a top-level window, the return value is 
        'a handle to the owner window. If the window is a top-level unowned 
        'window or if the function fails, the return value is NULL.
        '=============================  GetParent  ===============================


        '========================                        =========================
        '======================  GetWindowThreadProcessId  =======================
        '========================                        =========================
        'Retrieves the identifier of the thread that created the specified window 
        'and, optionally, the identifier of the process that created the window.
        ''' <summary>Retrieves the thread and process that own a window.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="lpdwProcessId">Receives the identifier of the process that created the window.</param>
        ''' <returns>The thread identifier, or zero on failure.</returns>
        <DllImport("user32.dll", SetLastError:=True)> _
        Public Shared Function GetWindowThreadProcessId( _
                                        ByVal hwnd As IntPtr, _
                                        ByRef lpdwProcessId As Integer) As Int32
        End Function
        '======================  GetWindowThreadProcessId  =======================



        '===============================           ===============================
        '=============================  SendMessage  =============================
        '===============================           ===============================
        'Sends the specified message to a window or windows. It calls the window 
        'procedure for the specified window and does not return until the window 
        'procedure has processed the message.
        ''' <summary>Delivers a synchronous window message.</summary>
        ''' <param name="hWnd">Target window handle.</param>
        ''' <param name="Msg">Message identifier.</param>
        ''' <param name="wParam">First message argument.</param>
        ''' <param name="lParam">Second message argument.</param>
        ''' <returns>The window procedure result for the message.</returns>
        <DllImport("user32.dll", SetLastError:=True, CharSet:=CharSet.Auto)> _
        Public Shared Function SendMessage(ByVal hWnd As IntPtr, _
                                           ByVal Msg As Msg, _
                                           ByVal wParam As IntPtr, _
                                           ByVal lParam As IntPtr) As IntPtr
        End Function
        'The return value specifies the result of the message processing;
        'it depends on the message sent.

        'Msg enumerations
        ''' <summary></summary>
        Public Enum Msg As Integer
            WM_COPYDATA = &H4A
            WM_COMMAND = &H111
            WM_USER = &H400
            'the rest messages are not enumerated (not used in WACC)
        End Enum
        '=============================  SendMessage  =============================



        '================================         =================================
        '==============================  SetParent  ===============================
        '================================         =================================
        'Changes the parent window of the specified child window.
        ''' <summary>Changes the parent window of a child window.</summary>
        ''' <param name="hWndChild">Child window to reparent.</param>
        ''' <param name="hWndNewParent">New parent window.</param>
        ''' <returns>The previous parent window handle.</returns>
        <DllImport("user32.dll", SetLastError:=True)> _
        Public Shared Function SetParent(ByVal hWndChild As IntPtr, _
                                         ByVal hWndNewParent As IntPtr) As IntPtr
        End Function
        'If the function succeeds, the return value is a handle to the previous 
        'parent window.
        'If the function fails, the return value is NULL.
        '==============================  SetParent  ===============================


        '===============================            ===============================
        '=============================  SetWindowPos  =============================
        '===============================            ===============================
        'Changes the size, position, and Z order of a child, pop-up, or top-level
        'window. Child, pop-up, and top-level windows are ordered according to
        'their appearance on the screen. The topmost window receives the highest
        'rank and is the first window in the Z order.
        ''' <summary>Applies native window positioning flags.</summary>
        ''' <param name="hWnd">Target window handle.</param>
        ''' <param name="hWndInsertAfter">Window or predefined position in the stacking order.</param>
        ''' <param name="x">Horizontal coordinate in pixels.</param>
        ''' <param name="y">Vertical coordinate in pixels.</param>
        ''' <param name="cx">Requested width in pixels.</param>
        ''' <param name="cy">Requested height in pixels.</param>
        ''' <param name="uFlags">Flags controlling which changes to apply.</param>
        ''' <returns>True if Windows accepted the request.</returns>
        <DllImport("user32.dll", SetLastError:=True, entrypoint:="SetWindowPos")> _
        Private Shared Function _SetWindowPos(ByVal hWnd As IntPtr, _
                                             ByVal hWndInsertAfter As IntPtr, _
                                             ByVal x As Integer, _
                                             ByVal y As Integer, _
                                             ByVal cx As Integer, _
                                             ByVal cy As Integer, _
                                             ByVal uFlags As UInt32) As Boolean
        End Function

        'Overloads
        ''' <summary>Updates the window bounds and stacking order.</summary>
        ''' <param name="hWnd">Target window handle.</param>
        ''' <param name="hWndInsertAfter">Window or predefined position in the stacking order.</param>
        ''' <param name="x">Horizontal coordinate in pixels.</param>
        ''' <param name="y">Vertical coordinate in pixels.</param>
        ''' <param name="cx">Requested width in pixels.</param>
        ''' <param name="cy">Requested height in pixels.</param>
        ''' <param name="uFlags">Flags controlling which changes to apply.</param>
        ''' <returns>True if the positioning request succeeded.</returns>
        Public Shared Function SetWindowPos(ByVal hWnd As IntPtr, _
                                            ByVal hWndInsertAfter As InsertAfter, _
                                            ByVal x As Integer, _
                                            ByVal y As Integer, _
                                            ByVal cx As Integer, _
                                            ByVal cy As Integer, _
                                            ByVal uFlags As UInt32) As Boolean

            Return _SetWindowPos(hWnd, IntPtr.op_Explicit(Convert.ToInt32(hWndInsertAfter)), x, Y, cx, cy, uFlags)
        End Function

        ''' <summary></summary>
        Public Enum InsertAfter As Integer
            HWND_TOP = 0
            HWND_BOTTOM = 1
            HWND_TOPMOST = -1
            HWND_NOTOPMOST = -2
        End Enum

        'If the function succeeds, the return value is nonzero.
        'If the function fails, the return value is zero.
        '=============================  SetWindowPos  =============================
#End Region

    End Class
#End Region

#Region " Windows API imports (unmanaged code) "

    ''' <summary>Queues a message for the target window.</summary>
    ''' <param name="hWnd">Target window handle.</param>
    ''' <param name="Msg">Message identifier.</param>
    ''' <param name="wParam">First message argument.</param>
    ''' <param name="lParam">Second message argument.</param>
    ''' <returns>True if the message was queued.</returns>
    <DllImport("user32.dll", SetLastError:=True)> _
    Private Shared Function PostMessage(ByVal hWnd As IntPtr, _
                                ByVal Msg As UInt32, _
                                ByVal wParam As IntPtr, _
                                ByVal lParam As IntPtr) As Boolean
    End Function


    ''' <summary>Reads the requested process data into the supplied buffer.</summary>
    ''' <param name="hProcess">Handle of the player process.</param>
    ''' <param name="lpBaseAddress">Starting address in the player process.</param>
    ''' <param name="lpBuffer">Local data buffer.</param>
    ''' <param name="nSize">Number of bytes requested.</param>
    ''' <param name="lpNumberOfBytesRead">Receives the number of bytes read.</param>
    ''' <returns>True if the read succeeded.</returns>
    <DllImport("kernel32", CallingConvention:=CallingConvention.Winapi, _
        EntryPoint:="ReadProcessMemory", ExactSpelling:=True, SetLastError:=True)> _
    Private Shared Function ReadProcessMemory( _
            <InAttribute()> ByVal hProcess As IntPtr, _
            <InAttribute()> ByVal lpBaseAddress As IntPtr, _
            <OutAttribute()> ByVal lpBuffer As IntPtr, _
            <InAttribute()> ByVal nSize As UInt32, _
            <OutAttribute()> ByRef lpNumberOfBytesRead As UInt32) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>Copies the supplied buffer to the target process.</summary>
    ''' <param name="hProcess">Handle of the player process.</param>
    ''' <param name="lpBaseAddress">Starting address in the player process.</param>
    ''' <param name="lpBuffer">Local data buffer.</param>
    ''' <param name="nSize">Number of bytes requested.</param>
    ''' <param name="lpNumberOfBytesWritten">Receives the number of bytes written.</param>
    ''' <returns>True if the write succeeded.</returns>
    <DllImport("kernel32.dll", SetLastError:=True)> _
    Private Shared Function WriteProcessMemory( _
        ByVal hProcess As IntPtr, _
        ByVal lpBaseAddress As IntPtr, _
        ByVal lpBuffer As IntPtr, _
        ByVal nSize As Int32, _
        <OutAttribute()> ByRef lpNumberOfBytesWritten As UInt32) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    Private Const MEM_COMMIT As Integer = &H1000
    Private Const PAGE_READWRITE As Integer = &H4

    ''' <summary>Requests storage for an interprocess data buffer.</summary>
    ''' <param name="hProcess">Handle of the player process.</param>
    ''' <param name="lpAddress">Address of the requested region.</param>
    ''' <param name="dwSize">Region size in bytes.</param>
    ''' <param name="flAllocationType">Allocation flags.</param>
    ''' <param name="flProtect">Memory protection flags.</param>
    ''' <returns>The allocated address, or zero on failure.</returns>
    <DllImport("kernel32.dll", SetLastError:=True, ExactSpelling:=True)> _
    Private Shared Function VirtualAllocEx( _
        ByVal hProcess As IntPtr, _
        ByVal lpAddress As IntPtr, _
        <MarshalAs(UnmanagedType.U4)> ByVal dwSize As UInt32, _
        <MarshalAs(UnmanagedType.U4)> ByVal flAllocationType As Integer, _
        <MarshalAs(UnmanagedType.U4)> ByVal flProtect As Integer) As IntPtr
    End Function

    Private Const MEM_DECOMMIT As Integer = &H4000
    Private Const MEM_RELEASE As Integer = &H8000
    ''' <summary>Releases storage used for interprocess data.</summary>
    ''' <param name="hProcess">Handle of the player process.</param>
    ''' <param name="lpAddress">Address of the requested region.</param>
    ''' <param name="dwSize">Region size in bytes.</param>
    ''' <param name="dwFreeType">Release flags.</param>
    ''' <returns>True if the operation succeeded.</returns>
    <DllImport("kernel32.dll", SetLastError:=True, ExactSpelling:=True)> _
    Private Shared Function VirtualFreeEx( _
        ByVal hProcess As IntPtr, _
        ByVal lpAddress As IntPtr, _
        ByVal dwSize As UIntPtr, _
        ByVal dwFreeType As Integer) As Boolean
    End Function

    <Flags()> _
    Private Enum DAccess
        PROCESS_ALL_ACCESS = &H1F0FFF
    End Enum

    ''' <summary>Opens a process with the requested access rights.</summary>
    ''' <param name="dwDesiredAccess">Requested process access rights.</param>
    ''' <param name="bInheritHandle">Whether child processes can inherit the handle.</param>
    ''' <param name="dwProcessId">Identifier of the process to open.</param>
    ''' <returns>The process handle to close after use, or zero on failure.</returns>
    <DllImport("kernel32.dll", CallingConvention:=CallingConvention.Winapi, _
        EntryPoint:="OpenProcess", ExactSpelling:=True, SetLastError:=True)> _
    Private Shared Function OpenProcess( _
        <MarshalAs(UnmanagedType.U4)> ByVal dwDesiredAccess As DAccess, _
        <MarshalAs(UnmanagedType.Bool)> ByVal bInheritHandle As Boolean, _
        <MarshalAs(UnmanagedType.U4)> ByVal dwProcessId As Integer) As IntPtr
    End Function

    '<DllImport("kernel32.dll", SetLastError:=True)> _
    'Private Shared Function CloseHandle( _
    '    ByVal hObject As Boolean) As Boolean
    'End Function

    ''' <summary>Releases a native object handle.</summary>
    ''' <param name="Handle">Native handle to release.</param>
    ''' <returns>True if the handle was closed.</returns>
    <DllImport("kernel32", CallingConvention:=CallingConvention.Winapi, _
        ExactSpelling:=True, SetLastError:=True)> _
    Public Shared Function CloseHandle( _
            <InAttribute()> ByVal Handle As IntPtr) As Boolean
    End Function

    ''' <summary>Requests that Windows activate the specified window.</summary>
    ''' <param name="hWnd">Target window handle.</param>
    ''' <returns>True if the window became the foreground window.</returns>
    <DllImport("user32.dll", SetLastError:=True)> _
    Private Shared Function SetForegroundWindow( _
    ByVal hWnd As IntPtr) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    ''' <summary>
    ''' Native COPYDATASTRUCT: <c>{ ULONG_PTR dwData; DWORD cbData; PVOID lpData; }</c>.
    ''' </summary>
    ''' <remarks>
    ''' Pointer-sized members must be <see cref="IntPtr"/>; with <see cref="Integer"/> members the structure
    ''' had a wrong layout in 64-bit processes and <c>IntPtr.ToInt32</c> could throw an <see cref="OverflowException"/>.
    ''' </remarks>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure COPYDATASTRUCT
        ''' <summary></summary>
        Public dwData As IntPtr
        ''' <summary></summary>
        Public cbData As Integer
        ''' <summary></summary>
        Public lpData As IntPtr
    End Structure


#End Region


#Region " Private members "

    Private Enum Message As Integer
        IPC_GETVERSION = 0          'gets version of Winamp
        IPC_PLAYFILE = 100          'adds file to playlist
        IPC_DELETE = 101            'clears Winamp's internal playlist
        IPC_STARTPLAY = 102         'starts playback. almost like hitting play in Winamp
        IPC_CHDIR = 103             'relative paths can be passed to Winamp after setting current directory
        IPC_ISPLAYING = 104         '0 - not playing, 1 - playing, 3 - paused
        IPC_GETOUTPUTTIME = 105     'mode 0 - position in milliseconds, mode 1 - track length in seconds
        IPC_JUMPTOTIME = 106        'sets the position in milliseconds of the current song (approximately)
        IPC_SETPLAYLISTPOS = 121    'sets the playlist position (does not start playback automatically)
        IPC_SETVOLUME = 122         'sets the volume of Winamp (0 - 255)
        IPC_SETPANNING = 123        'sets the panning of Winamp (from -127 (left) to 127 (right))
        IPC_GETLISTLENGTH = 124     'returns the length of the current playlist, in tracks
        IPC_GETLISTPOS = 125        'returns the playlist position
        IPC_GETINFO = 126           'returns info about the current playing song
        IPC_GETEQDATA = 127         'queries the status of the EQ
        IPC_SETEQDATA = 128         'sets the value of EQ band
        IPC_ADDBOOKMARK = 129       'adds the specified file/url to the Winamp bookmark list
        IPC_RESTARTWINAMP = 135     'restarts Winamp
        IPC_SETSKIN = 200           '-sets the current skin to "skinname"
        IPC_GETSKIN = 201           '-gets a pointer in the remote memory to the file name of a current skin
        IPC_GETPLAYLISTFILE = 211   '-gets a pointer in the remote memory to the file path of the playlist entry [index]
        IPC_GETPLAYLISTTITLE = 212  '-gets a pointer in the remote memory to the title of the playlist entry [index]
        IPC_INETAVAILABLE = 242     'will return 1 if the Internet connection is available for Winamp
        IPC_UPDTITLE = 243          'asks Winamp to update the informations about the current title
        IPC_REFRESHPLCACHE = 247    'flushes the playlist cache buffer (titles will be refetched)
        IPC_GET_SHUFFLE = 250       'returns the status of the Shuffle option (1 if set)
        IPC_GET_REPEAT = 251        'returns the status of the Repeat option (1 if set)
        IPC_SET_SHUFFLE = 252       'sets the status of the Shuffle option (1 to turn it on)
        IPC_SET_REPEAT = 253        'sets the status of the Repeat option (1 to turn it on)
        IPC_ENABLEDISABLE_ALL_WINDOWS = 259 '0xdeadbeef as the param disables all winamp windows, any other values will enable all winamp windows
        IPC_GETWND = 260            'returns the HWND of the window specified.
        IPC_ISWNDVISIBLE = 261      'returns 1 if specified window is visible
        IPC_GET_BASIC_FILE_INFO = 291 '-returns file length and tilte
        IPC_GET_EXTENDED_FILE_INFO_HOOKABLE = 296 '-returns 1 if the decoder supports a getExtendedFileInfo method
        IPC_GETINIFILE = 334        '-returns a pointer in the remote memory to the full file path of winamp.ini
        IPC_GETINIDIRECTORY = 335   '-returns a pointer in the remote memory to the directory where winamp.ini can be found
        IPC_ISFULLSTOP = 400        'returns nonzero if it's full, zero if it's just a new track
        IPC_ISDOUBLESIZE = 608      'returns 1 on doublesize mode
        IPC_GETTIMEDISPLAYMODE = 610  ' returns 0 if displaying elapsed time or 1 if displaying remaining time
        IPC_GETVISWND = 612         'returns the vis cmd handler hwnd
        IPC_ISVISRUNNING = 613      '1 if Vis plugin is running
        IPC_GETOUTPUTPLUGIN = 625   'gets the filename of the output plugin
        IPC_IS_FULLSCREEN = 630     'returns 1 if video or vis is in fullscreen mode
        IPC_GET_MANUALPLADVANCE = 634   'returns the status of the Manual Playlist Advance (1 if set)
        IPC_SET_MANUALPLADVANCE = 635   'sets the status of the Manual Playlist Advance option (1 to turn it on)
        IPC_IS_WNDSHADE = 638       'returns 1 if wnd is set to winshade mode, or 0 if it is not
        IPC_SETRATING = 639         'sets the current item's rating (0..5)
        IPC_GETRATING = 640         'gets the current item's rating (0..5)
        IPC_PUSH_DISABLE_EXIT = 647 'disables program exit
        IPC_POP_DISABLE_EXIT = 648  'enables program exit
        IPC_IS_EXIT_ENABLED = 649   'returns 0 if exit is disabled, 1 otherwise
        IPC_IS_AOT = 650            'returns status of always on top flag. note: this may not match the actual TOPMOST window flag while another fullscreen application is focused
        IPC_GETREGISTEREDVERSION = 770  'opens the preferences dialog and shows the Winamp Pro option
        IPC_ISMAINWNDVISIBLE = 900  'returns 1 when main window is visible
    End Enum

    Private Enum Command As Integer
        WINAMP_FILE_QUIT = 40001
        WINAMP_OPTIONS_PREFS = 40012        'pops up the preferences
        WINAMP_OPTIONS_AOT = 40019          'toggles always on top
        WINAMP_FILE_REPEAT = 40022
        WINAMP_FILE_SHUFFLE = 40023
        WINAMP_HIGH_PRIORITY = 40025
        WINAMP_FILE_PLAY = 40029            'pops up the load file(s) box
        WINAMP_OPTIONS_EQ = 40036           'toggles the EQ window
        WINAMP_OPTIONS_ELAPSED = 40037
        WINAMP_OPTIONS_REMAINING = 40038
        WINAMP_OPTIONS_PLEDIT = 40040       'toggles the playlist window
        WINAMP_HELP_ABOUT = 40041           'pops up the about box :)
        WINAMP_MAINMENU = 40043

        'the following are the five main control buttons, with optionally shift 
        'or control pressed
        '(for the exact functions of each, just try it out)
        'WINAMP_BUTTON1 = 40044         'WINAMP_PREVSONG does the same
        'WINAMP_BUTTON2 = 40045          'IPC_STARTPLAY does the same
        WINAMP_BUTTON3 = 40046
        WINAMP_BUTTON4 = 40047
        WINAMP_BUTTON5 = 40048
        'WINAMP_BUTTON1_SHIFT = 40144   'WINAMP_REW5S does the same
        WINAMP_BUTTON2_SHIFT = 40145
        WINAMP_BUTTON3_SHIFT = 40146
        WINAMP_BUTTON4_SHIFT = 40147
        'WINAMP_BUTTON5_SHIFT = 40148   'WINAMP_FFWD5S does the same
        WINAMP_BUTTON1_CTRL = 40154
        WINAMP_BUTTON2_CTRL = 40155
        WINAMP_BUTTON3_CTRL = 40156
        WINAMP_BUTTON4_CTRL = 40157
        WINAMP_BUTTON5_CTRL = 40158

        WINAMP_VOLUMEUP = 40058                'turns the volume up a little
        WINAMP_VOLUMEDOWN = 40059              'turns the volume down a little
        WINAMP_FFWD5S = 40060                  'fast forwards 5 seconds
        WINAMP_REW5S = 40061                   'rewinds 5 seconds
        WINAMP_NEXT_WINDOW = 40063
        WINAMP_OPTIONS_WINDOWSHADE = 40064
        WINAMP_OPTIONS_DSIZE = 40165
        'IDC_SORT_FILENAME = 40166          'Does not work (and ID_PE_S_FILENAME does the same)
        'IDC_SORT_FILETITLE = 40167         'Does not work (and ID_PE_S_TITLE does the same)
        'IDC_SORT_ENTIREFILENAME = 40168    'Does not work (and does ID_PE_S_PATH the same)
        'IDC_SELECTALL = 40169              'Does not work (and ID_PE_SELECTALL does the same)
        'IDC_SELECTNONE = 40170             'Does not work (and ID_PE_NONE does the same)
        'IDC_SELECTINV = 40171              'Does not work (and ID_PE_INVERT does the same)
        IDM_EQ_LOADPRE = 40172
        IDM_EQ_LOADMP3 = 40173
        IDM_EQ_LOADDEFAULT = 40174
        IDM_EQ_SAVEPRE = 40175
        IDM_EQ_SAVEMP3 = 40176
        IDM_EQ_SAVEDEFAULT = 40177
        IDM_EQ_DELPRE = 40178
        IDM_EQ_DELMP3 = 40180
        'IDC_PLAYLIST_PLAY = 40184
        WINAMP_FILE_LOC = 40185
        WINAMP_OPTIONS_EASYMOVE = 40186
        WINAMP_FILE_DIR = 40187                'pops up the load directory box
        WINAMP_EDIT_ID3 = 40188
        WINAMP_TOGGLE_AUTOSCROLL = 40189
        'WINAMP_VISSETUP = 40190                'does not work
        WINAMP_PLGSETUP = 40191
        WINAMP_VISPLUGIN = 40192
        WINAMP_JUMP = 40193
        'WINAMP_JUMPFILE = 40194                'WINAMP_PE_SEARCH does the same
        WINAMP_JUMP10FWD = 40195
        WINAMP_JUMP10BACK = 40197
        WINAMP_PREVSONG = 40198
        'WINAMP_OPTIONS_EXTRAHQ = 40200         'does not work
        'ID_PE_NEW = 40201                      'does not work
        ID_PE_OPEN = 40202
        'ID_PE_SAVE = 40203                     'does not work
        ID_PE_SAVEAS = 40204
        ID_PE_SELECTALL = 40205
        ID_PE_INVERT = 40206
        ID_PE_NONE = 40207
        'ID_PE_ID3 = 40208                      'does the same as WINAMP_EDIT_ID3
        ID_PE_S_TITLE = 40209
        ID_PE_S_FILENAME = 40210
        ID_PE_S_PATH = 40211
        ID_PE_S_RANDOM = 40212
        ID_PE_S_REV = 40213
        'ID_PE_CLEAR = 40214                    'IPC_DELETE does the same
        ID_PE_MOVEUP = 40215
        ID_PE_MOVEDOWN = 40216
        WINAMP_SELSKIN = 40219
        'WINAMP_VISCONF = 40221                 ID_VIS_CFG does the same
        ID_PE_NONEXIST = 40222
        ID_PE_DELETEFROMDISK = 40223
        'ID_PE_CLOSE = 40224                    'WINAMP_OPTIONS_PLEDIT does the same
        'WINAMP_VIS_SETOSC = 40226
        'WINAMP_VIS_SETANA = 40227
        'WINAMP_VIS_SETOFF = 40228
        'WINAMP_VIS_DOTSCOPE = 40229
        'WINAMP_VIS_LINESCOPE = 40230
        'WINAMP_VIS_SOLIDSCOPE = 40231
        'WINAMP_VIS_NORMANA = 40233
        'WINAMP_VIS_FIREANA = 40234
        'WINAMP_VIS_LINEANA = 40235
        'WINAMP_VIS_NORMVU = 40236
        'WINAMP_VIS_SMOOTHVU = 40237
        'WINAMP_VIS_FULLREF = 40238
        'WINAMP_VIS_FULLREF2 = 40239
        'WINAMP_VIS_FULLREF3 = 40240
        'WINAMP_VIS_FULLREF4 = 40241
        WINAMP_OPTIONS_TOGTIME = 40242
        'EQ_ENABLE = 40244                  'does the same as IPC_SETEQDATA
        'EQ_AUTO = 40245                    'does not work (and does the same as EQ_AUTO)
        'EQ_PRESETS = 40246                 'does not work (maybe needs to be sent to eq window)
        'WINAMP_VIS_FALLOFF0 = 40247
        'WINAMP_VIS_FALLOFF1 = 40248
        'WINAMP_VIS_FALLOFF2 = 40249
        'WINAMP_VIS_FALLOFF3 = 40250
        'WINAMP_VIS_FALLOFF4 = 40251
        'WINAMP_VIS_PEAKS = 40252
        ID_LOAD_EQF = 40253
        ID_SAVE_EQF = 40254
        ID_PE_ENTRY = 40255
        ID_PE_SCROLLUP = 40256
        ID_PE_SCROLLDOWN = 40257
        WINAMP_MAIN_WINDOW = 40258
        'WINAMP_VIS_PFALLOFF0 = 40259
        'WINAMP_VIS_PFALLOFF1 = 40260
        'WINAMP_VIS_PFALLOFF2 = 40261
        'WINAMP_VIS_PFALLOFF3 = 40262
        'WINAMP_VIS_PFALLOFF4 = 40263
        ID_PE_TOP = 40264
        ID_PE_BOTTOM = 40265
        WINAMP_OPTIONS_WINDOWSHADE_PL = 40266
        EQ_INC1 = 40267
        EQ_INC2 = 40268
        EQ_INC3 = 40269
        EQ_INC4 = 40270
        EQ_INC5 = 40271
        EQ_INC6 = 40272
        EQ_INC7 = 40273
        EQ_INC8 = 40274
        EQ_INC9 = 40275
        EQ_INC10 = 40276
        EQ_INCPRE = 40277
        EQ_DECPRE = 40278
        EQ_DEC1 = 40279
        EQ_DEC2 = 40280
        EQ_DEC3 = 40281
        EQ_DEC4 = 40282
        EQ_DEC5 = 40283
        EQ_DEC6 = 40284
        EQ_DEC7 = 40285
        EQ_DEC8 = 40286
        EQ_DEC9 = 40287
        EQ_DEC10 = 40288
        ID_PE_SCUP = 40289
        ID_PE_SCDOWN = 40290
        WINAMP_REFRESHSKIN = 40291
        ID_PE_PRINT = 40292
        ID_PE_EXTINFO = 40293
        'WINAMP_PLAYLIST_ADVANCE = 40294    'does not work
        'WINAMP_VIS_LIN = 40295
        'WINAMP_VIS_BAR = 40296
        'WINAMP_OPTIONS_MINIBROWSER = 40298  'does not exist anymore
        'MB_FWD = 40299
        'MB_BACK = 40300
        'MB_RELOAD = 40301
        'MB_OPENMENU = 40302
        'MB_OPENLOC = 40303
        WINAMP_NEW_INSTANCE = 40305
        'MB_UPDATE = 40309
        WINAMP_OPTIONS_WINDOWSHADE_EQ = 40310
        EQ_PANLEFT = 40313
        EQ_PANRIGHT = 40314
        WINAMP_GETMORESKINS = 40316
        'WINAMP_VIS_OPTIONS = 40317         'does not work
        WINAMP_PE_SEARCH = 40318
        ID_PE_BOOKMARK = 40319
        WINAMP_EDIT_BOOKMARKS = 40320
        WINAMP_MAKECURBOOKMARK = 40321
        'ID_MAIN_PLAY_BOOKMARK_NONE = 40322     'does not work
        ID_MAIN_PLAY_AUDIOCD = 40323           'starts playing the audio CD in the first CD reader
        ID_MAIN_PLAY_AUDIOCD2 = 40324          'plays the 2nd
        ID_MAIN_PLAY_AUDIOCD3 = 40325          'plays the 3rd
        ID_MAIN_PLAY_AUDIOCD4 = 40326          'plays the 4th
        WINAMP_OPTIONS_VIDEO = 40328
        'ID_VIDEOWND_ZOOMFULLSCREEN = 40329     'does not work
        'ID_VIDEOWND_ZOOM100 = 40330            
        'ID_VIDEOWND_ZOOM200 = 40331
        'ID_VIDEOWND_ZOOM50 = 40332
        'ID_VIDEOWND_VIDEOOPTIONS = 40333
        WINAMP_MINIMIZE = 40334
        ID_PE_FONTBIGGER = 40335
        ID_PE_FONTSMALLER = 40336
        WINAMP_VIDEO_TOGGLE_FS = 40337
        'WINAMP_VIDEO_TVBUTTON = 40338      'does not work in latest versions (should check later)
        WINAMP_LIGHTNING_CLICK = 40339
        ID_FILE_ADDTOLIBRARY = 40344
        ID_HELP_HELPTOPICS = 40347
        'ID_HELP_GETTINGSTARTED = 40348     'does not work (ID_HELP_HELPTOPICS opens the same page)
        'ID_HELP_WINAMPFORUMS = 40349       'does not work
        'ID_PLAY_VOLUMEUP = 40351           'WINAMP_VOLUMEUP does almost the same (step is smaller)
        'ID_PLAY_VOLUMEDOWN = 40352         'WINAMP_VOLUMEDOWN does almost the same (step is smaller)
        'ID_PEFILE_OPENPLAYLISTFROMLIBRARY_NOPLAYLISTSINLIBRARY = 40355 'does not work (or I don't know how to use these correctly)
        'ID_PEFILE_ADDFROMLIBRARY = 40356
        'ID_PEFILE_CLOSEPLAYLISTEDITOR = 40357
        ID_PEPLAYLIST_PLAYLISTPREFERENCES = 40358
        ID_MLFILE_NEWPLAYLIST = 40359
        ID_MLFILE_LOADPLAYLIST = 40360
        ID_MLFILE_SAVEPLAYLIST = 40361
        'ID_MLFILE_ADDMEDIATOLIBRARY = 40362    'does not work
        'ID_MLFILE_CLOSEMEDIALIBRARY = 40363
        'ID_MLVIEW_NOWPLAYING = 40364
        'ID_MLVIEW_LOCALMEDIA_ALLMEDIA = 40366
        'ID_MLVIEW_LOCALMEDIA_AUDIO = 40367
        'ID_MLVIEW_LOCALMEDIA_VIDEO = 40368
        'ID_MLVIEW_PLAYLISTS_NOPLAYLISTINLIBRARY = 40369
        'ID_MLVIEW_INTERNETRADIO = 40370                'outdated
        'ID_MLVIEW_INTERNETTV = 40371                   'outdated
        'ID_MLVIEW_LIBRARYPREFERENCES = 40372           'this one works but also opens ML. There should be a dirrect way of opening ML options page
        'ID_MLVIEW_DEVICES_NOAVAILABLEDEVICE = 40373    'not sure if this works
        ID_MLFILE_IMPORTCURRENTPLAYLIST = 40374
        ID_MLVIEW_MEDIA = 40376
        ID_MLVIEW_PLAYLISTS = 40377
        'ID_MLVIEW_MEDIA_ALLMEDIA = 40377               'probably outdated (does not work as expected)
        'ID_MLVIEW_DEVICES = 40378                      'outdated
        ID_FILE_SHOWLIBRARY = 40379
        ID_FILE_CLOSELIBRARY = 40380
        'ID_POST_PLAY_PLAYLIST = 40381                  'does not work
        ID_VIS_NEXT = 40382
        ID_VIS_PREV = 40383
        ID_VIS_RANDOM = 40384
        'ID_MANAGEPLAYLISTS = 40385                     'ID_MLVIEW_PLAYLISTS does the same
        'ID_PREFS_SKIN_SWITCHTOSKIN = 40386             'probably outdated
        'ID_PREFS_SKIN_DELETESKIN = 40387
        'ID_PREFS_SKIN_RENAMESKIN = 40388
        ID_VIS_FS = 40389
        ID_VIS_CFG = 40390
        ID_VIS_MENU = 40391
        'ID_VIS_SET_FS_FLAG = 40392                     'not sure what these do
        'ID_PE_SHOWPLAYING = 40393
        'ID_HELP_REGISTERWINAMPPRO = 40394              'IPC_GETREGISTEREDVERSION does the same
        ID_PE_MANUAL_ADVANCE = 40395
        'WA_SONG_5_STAR_RATING = 40396                  'IPC_SETRATING does this better
        'WA_SONG_4_STAR_RATING = 40397
        'WA_SONG_3_STAR_RATING = 40398
        'WA_SONG_2_STAR_RATING = 40399
        'WA_SONG_1_STAR_RATING = 40400
        'WA_SONG_NO_RATING = 40401
        PL_SONG_5_STAR_RATING = 40402
        PL_SONG_4_STAR_RATING = 40403
        PL_SONG_3_STAR_RATING = 40404
        PL_SONG_2_STAR_RATING = 40405
        PL_SONG_1_STAR_RATING = 40406
        PL_SONG_NO_RATING = 40407
        AUDIO_TRACK_ONE = 40408
        VIDEO_TRACK_ONE = 40424

        ID_SWITCH_COLOURTHEME = 44500
        ID_GENFF_LIMIT = 45000
    End Enum

    'Used for IPC_GETOUTPUTTIME as mode
    Private Enum Outputtime_Mode As Integer
        Position = 0    'returns position in milliseconds of the current track
        Length = 1      'returns track length, in seconds of the current track
    End Enum

    'Used for IPC_GETINFO as mode
    Private Enum Getinfo_Mode As Integer
        Samplerate = 0      'i.e. 44100
        Bitrate = 1         'i.e. 128
        Channels = 2        'i.e. 2
        VideoResolution = 3 'LOWORD=w HIWORD=h
        VideoDescription = 4
    End Enum

    'Used for IPC_GETEQDATA as mode
    Private Enum EqData_Mode As Integer
        Preamp = 10     'preamp value 0-63 (+20db - -20db)
        Enabled = 11    'zero if disabled, nonzero if enabled.
        Autoload = 12   'zero if disabled, nonzero if enabled.
    End Enum

    'Used for IPC_GETWND and IPC_ISWNDVISIBLE 
    Private Enum WinampWindow As Integer
        Equalizer = 0
        Playlist = 1
        'Minibrowser = 2 Does not exist in new Winamp versions anymore
        Video = 3
    End Enum

    'Used for IPC_IS_WNDSHADE
    Private Enum WndShadeWindow As Integer
        Main = -1
        Equalizer = 0
        Playlist = 1
    End Enum

    'Private Const WM_WA_IPC As Integer = &H400
    'Private Const WM_COMMAND As Integer = &H111
    'Private Const WM_COPYDATA As Integer = &H4A

    Private Const lpClassName As String = "Winamp v1.x"

    Private Shared hWnd_Winamp As IntPtr
    Private Shared hWnd_Playlist As IntPtr
    Private Shared hWnd_Equalizer As IntPtr
    Private Shared hWnd_Video As IntPtr
    Private Shared waPID As Integer

    Private WithEvents waProcess As Process


    ''' <summary>Dispatches a command to the main Winamp window.</summary>
    ''' <param name="CommandName">Winamp command identifier.</param>
    Private Shared Sub SendCOMMAND(ByVal CommandName As Command)
        WinAPI.SendMessage(hWnd_Winamp, WinAPI.Msg.WM_COMMAND, IntPtr.op_Explicit(CommandName), IntPtr.Zero)
    End Sub

    ''' <summary>Dispatches a command to the playlist editor.</summary>
    ''' <param name="CommandName">Winamp command identifier.</param>
    Private Shared Sub SendCOMMANDpl(ByVal CommandName As Command)
        WinAPI.SendMessage(hWnd_Playlist, WinAPI.Msg.WM_COMMAND, IntPtr.op_Explicit(CommandName), IntPtr.Zero)
    End Sub

    ''' <summary>Dispatches a command to the equalizer.</summary>
    ''' <param name="CommandName">Winamp command identifier.</param>
    Private Shared Sub SendCOMMANDeq(ByVal CommandName As Command)
        WinAPI.SendMessage(hWnd_Equalizer, WinAPI.Msg.WM_COMMAND, IntPtr.op_Explicit(CommandName), IntPtr.Zero)
    End Sub

    ''' <summary>Sends a synchronous Winamp IPC request.</summary>
    ''' <param name="param">Command-specific input value.</param>
    ''' <param name="MessageName">Winamp IPC message identifier.</param>
    ''' <returns>The message-specific result from Winamp.</returns>
    Private Shared Function SendWA_IPC(ByVal param As Int64, ByVal MessageName As Message) As IntPtr
        Return WinAPI.SendMessage(hWnd_Winamp, WinAPI.Msg.WM_USER, IntPtr.op_Explicit(param), IntPtr.op_Explicit(MessageName))
    End Function

    ''' <summary>Sends a synchronous Winamp IPC request.</summary>
    ''' <param name="param">Command-specific input value.</param>
    ''' <param name="MessageName">Winamp IPC message identifier.</param>
    ''' <returns>The message-specific result from Winamp.</returns>
    Private Shared Function SendWA_IPC(ByVal param As IntPtr, ByVal MessageName As Message) As IntPtr
        Return WinAPI.SendMessage(hWnd_Winamp, WinAPI.Msg.WM_USER, param, IntPtr.op_Explicit(MessageName))
    End Function

    ''' <summary>Delivers a copy-data message to Winamp.</summary>
    ''' <param name="cds">Descriptor of the data passed to the player.</param>
    ''' <returns>The result returned by the player.</returns>
    Private Shared Function SendCDS(ByVal cds As COPYDATASTRUCT) As IntPtr
        Dim RetPtr As IntPtr
        Dim lpcds As IntPtr = Marshal.AllocHGlobal(Marshal.SizeOf(cds))
        Try
            Marshal.StructureToPtr(cds, lpcds, False)
            RetPtr = WinAPI.SendMessage(hWnd_Winamp, WinAPI.Msg.WM_COPYDATA, IntPtr.Zero, lpcds)
        Finally
            Marshal.FreeHGlobal(lpcds)
        End Try
        Return RetPtr
    End Function

    ''' <summary>Sends text using the specified Winamp copy-data command.</summary>
    ''' <param name="msg">Message identifier.</param>
    ''' <param name="str">Text to send to Winamp.</param>
    ''' <exception cref="ArgumentNullException">The text is null.</exception>
    Private Shared Sub SendCOPYDATA(ByVal msg As Message, ByVal str As String)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(str)
#Else
        If str Is Nothing Then
            Throw New ArgumentNullException(NameOf(str))
        End If
#End If
        Dim lpB As IntPtr = Marshal.StringToHGlobalAnsi(str)
        Try
            Dim cds As COPYDATASTRUCT = New COPYDATASTRUCT
            cds.dwData = New IntPtr(CInt(msg))
            cds.lpData = lpB
            ' Size in BYTES of the ANSI string plus its null terminator (not the character count).
            cds.cbData = Encoding.Default.GetByteCount(str) + 1
            SendCDS(cds)
        Finally
            Marshal.FreeHGlobal(lpB)
        End Try
    End Sub

    'Makes value based on parameter and value to pass with IPC_SETEQDATA
    ''' <summary>Packs a control index and value for the equalizer.</summary>
    ''' <param name="param">Command-specific input value.</param>
    ''' <param name="value">Setting to encode in the low word.</param>
    ''' <returns>The encoded equalizer parameter.</returns>
    Private Shared Function MakeEqValue(ByVal param As Integer, ByVal value As Integer) As Integer
        Dim EqVal As Integer = &HDB000000   'Highest byte must always be 0xDB
        EqVal += value                      'low word contains value
        EqVal += param * &H10000            'third byte contains band number (0-9) or 10-preamp, 11-eq enabled, 12-autoload
        Return EqVal
    End Function

    ''' <summary>Queries the visibility of a player window.</summary>
    ''' <param name="Window">Player component to query.</param>
    ''' <returns>True if the requested window is visible.</returns>
    Private Shared Function IsWndVisible(ByVal Window As WinampWindow) As Boolean
        Return Convert.ToBoolean(SendWA_IPC(Window, Message.IPC_ISWNDVISIBLE).ToInt32)
    End Function

    ''' <summary>Queries the window shade state of a player window.</summary>
    ''' <param name="Window">Player component to query.</param>
    ''' <returns>True if window shade mode is active.</returns>
    Private Shared Function IsWindowshade(ByVal Window As WndShadeWindow) As Boolean
        Return Convert.ToBoolean(SendWA_IPC(Window, Message.IPC_IS_WNDSHADE).ToInt32)
    End Function

    ''' <summary>Queries the handle of a Winamp component.</summary>
    ''' <param name="Window">Player component to query.</param>
    ''' <returns>The window handle returned by the player.</returns>
    Private Shared Function GetHWND(ByVal Window As WinampWindow) As IntPtr
        Return SendWA_IPC(Window, Message.IPC_GETWND)
    End Function

    ''' <summary>Shifts the high word into the low position.</summary>
    ''' <param name="value">Packed 32-bit input.</param>
    ''' <returns>The sign-extended high word.</returns>
    Private Shared Function HiWord(ByVal value As Int32) As Integer
        'Return value \ &H10000 And &HFFFF
        Return value >> 16
    End Function

    ''' <summary>Extracts the low word of the supplied value.</summary>
    ''' <param name="value">Packed 32-bit input.</param>
    ''' <returns>The low sixteen bits as a nonnegative integer.</returns>
    Private Shared Function LoWord(ByVal value As Int32) As Integer
        Return (value And &HFFFF)
    End Function

    '-------------------------------------------------------------------------
    '-------------------------------------------------------------------------
    ''' <summary>Requests a buffer for Winamp IPC data.</summary>
    ''' <param name="handle">Native handle associated with the operation.</param>
    ''' <param name="bufsize">Buffer capacity in bytes.</param>
    ''' <returns>The address of the allocated buffer.</returns>
    Private Shared Function AllocWinamp(ByVal handle As IntPtr, ByVal bufsize As UInt32) As IntPtr
        Dim RemoteBuf As IntPtr
        Dim hWinamp As IntPtr = handle

        'open the process object
        'hWinamp = OpenProcess(DAccess.PROCESS_ALL_ACCESS, False, waPID)
        If hWinamp.Equals(IntPtr.Zero) Then
            Exit Function
        End If

        'allocate memory in winamp's address space
        RemoteBuf = VirtualAllocEx(hWinamp, Nothing, bufsize, MEM_COMMIT, PAGE_READWRITE)

        'CloseHandle(hWinamp)
        Return RemoteBuf
    End Function



    ''' <summary>Reads a bounded player string from the supplied address.</summary>
    ''' <param name="remoteBuf">Address of the player buffer.</param>
    ''' <param name="MaxStrLen">Maximum string buffer size in bytes.</param>
    ''' <returns>The decoded player text.</returns>
    Private Shared Function ReadRemoteString(ByVal remoteBuf As IntPtr, ByVal MaxStrLen As Integer) As String
        If remoteBuf.Equals(IntPtr.Zero) Then
            Return Nothing
        Else
            'allocate a local buffer which will hold the returned string
            Dim returnVal As IntPtr = Marshal.AllocHGlobal(MaxStrLen)
            'read the remote memory to local buffer 
            ReadWinampToLocal(remoteBuf, returnVal, Convert.ToUInt32(MaxStrLen))
            Dim RetStr As String = Marshal.PtrToStringAnsi(returnVal)
            'RetStr = RetStr.TrimEnd(Convert.ToChar(0))
            Marshal.FreeHGlobal(returnVal)
            Return RetStr
        End If
    End Function


    'returns how many bytes were copied to local buffer
    ''' <summary>Copies player data into an existing local buffer.</summary>
    ''' <param name="remoteBuf">Address of the player buffer.</param>
    ''' <param name="localBuf">Destination buffer in the calling process.</param>
    ''' <param name="bufsize">Buffer capacity in bytes.</param>
    ''' <returns>The requested size on success or zero on failure.</returns>
    Private Shared Function ReadWinampToLocal(ByVal remoteBuf As IntPtr, ByRef localBuf As IntPtr, ByVal bufsize As UInt32) As UInt32
        Dim isError As Boolean
        Dim hWinamp As IntPtr

        'open the process object
        hWinamp = OpenProcess(DAccess.PROCESS_ALL_ACCESS, False, waPID)
        If hWinamp.Equals(IntPtr.Zero) Then
            Return Convert.ToUInt32(0)
        End If

        isError = ReadProcessMemory(hWinamp, remoteBuf, localBuf, bufsize, Nothing)

        CloseHandle(hWinamp)

        If Not isError Then
            isError = Nothing
            Return Convert.ToUInt32(0)
        Else
            isError = Nothing
            hWinamp = Nothing
            Return bufsize
        End If

    End Function



    '-------------------------------------------------------------------------
    '-------------------------------------------------------------------------

    Private Class RemoteString
        Private hWinamp As IntPtr
        Private remoteBuf As IntPtr
        Private remStr As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="RemoteString"/> class.
        ''' </summary>
        '''
        ''' <param name="handle">
        ''' The handle.
        ''' </param>
        '''
        ''' <param name="str">
        ''' The str.
        ''' </param>
        Public Sub New(ByVal handle As IntPtr, ByVal str As String)
            'opens the process
            hWinamp = OpenProcess(DAccess.PROCESS_ALL_ACCESS, False, waPID)
            'If hWinamp.Equals(IntPtr.Zero) Then
            '    'exception
            'End If

            remStr = str
            remoteBuf = AllocWinamp(handle, Convert.ToUInt32(str.Length + 1))
            Dim localBuf As IntPtr = Marshal.StringToHGlobalAnsi(str)

            WriteProcessMemory(hWinamp, remoteBuf, localBuf, str.Length + 1, Nothing)
            Marshal.FreeHGlobal(localBuf)
        End Sub

        ''' <summary>Releases storage used for an IPC string.</summary>
        ''' <param name="remoteBuf">Address of the player buffer.</param>
        ''' <param name="bufsize">Buffer capacity in bytes.</param>
        ''' <returns>The result of the release operation.</returns>
        Private Function FreeRemoteString(ByVal remoteBuf As IntPtr, ByVal bufsize As UIntPtr) As Boolean
            Dim err As Boolean
            'free the remote memory
            err = VirtualFreeEx(hWinamp, remoteBuf, bufsize, MEM_DECOMMIT)
            If Not err Then
                Return False
            End If
            'release the remote memory
            err = VirtualFreeEx(hWinamp, remoteBuf, UIntPtr.Zero, MEM_RELEASE)
            If Not err Then
                Return False
            End If

            Return True
        End Function

        ''' <summary>Updates the text held by the IPC string buffer.</summary>
        ''' <param name="str">Text to send to Winamp.</param>
        Public Sub Write(ByVal str As String)
            'remStr = str
            'remoteBuf = AllocWinamp(Convert.ToUInt32(str.Length + 1))
            'Dim localBuf As IntPtr = Marshal.StringToHGlobalAnsi(str)

            'WriteProcessMemory(hWinamp, remoteBuf, localBuf, str.Length + 1, Nothing)
            'Marshal.FreeHGlobal(localBuf)
        End Sub

        ''' <summary>Releases the storage held by the IPC string.</summary>
        Public Sub Delete()
            FreeRemoteString(remoteBuf, UIntPtr.op_Explicit(Convert.ToUInt32(remStr.Length + 1)))
            CloseHandle(hWinamp)
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property Ptr() As IntPtr
            Get
                Return remoteBuf
            End Get
        End Property

    End Class
#End Region

#Region " Public Members "

    ''' <summary></summary>
    Public Event WinampExited()

    ''' <summary></summary>
    Public ReadOnly Property Playback() As cPlayback
        Get
            Return New cPlayback
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property MainWindow() As cMainWindow
        Get
            Return New cMainWindow
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property Playlist() As cPlaylist
        Get
            Return New cPlaylist(Me)
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property Equalizer() As cEqualizer
        Get
            Return New cEqualizer
        End Get
    End Property


    ''' <summary></summary>
    Public ReadOnly Property VideoWindow() As cVideoWindow
        Get
            Return New cVideoWindow
        End Get
    End Property


    ''' <summary></summary>
    Public ReadOnly Property AudioControls() As cAudioControls
        Get
            Return New cAudioControls
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property Library() As cLibrary
        Get
            Return New cLibrary
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property Options() As cOptions
        Get
            Return New cOptions
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property Visualization() As cVisualization
        Get
            Return New cVisualization
        End Get
    End Property

#Region " Playlist "
    ''' <summary></summary>
    Public Class cPlaylist
        Private Parent As clsWACC

        'constructor
        ''' <summary>
        ''' Initializes a new instance of the <see cref="cPlaylist"/> class.
        ''' </summary>
        '''
        ''' <param name="_Parent">
        ''' The parent.
        ''' </param>
        Public Sub New(ByVal _Parent As clsWACC)
            Parent = _Parent
        End Sub
        'Used for SelectItems()
        ''' <summary></summary>
        Public Enum [Select]
            All = 0
            None = 1
            Invert = 2
        End Enum

        'Used for Sort()
        ''' <summary></summary>
        Public Enum PlaylistSort As Byte
            ByTitle = 0
            ByFilename = 1
            ByPathAndFilename = 2
            Randomize = 3
            Reverse = 4
        End Enum

        'used for IPC_PLAYFILE
        ''' <summary></summary>
        <StructLayout(LayoutKind.Sequential)> _
        Public Structure enqueueFileWithMetaStruct
            Dim filename As IntPtr
            Dim title As IntPtr
            Dim length As Int32
        End Structure

        'used for IPC_GET_EXTENDED_FILE_INFO and IPC_GET_EXTENDED_FILE_INFO_HOOKABLE
        <StructLayout(LayoutKind.Sequential)> _
        Private Structure extendedFileInfoStruct
            Dim filename As IntPtr
            Dim metadata As IntPtr
            Dim ret As IntPtr
            Dim retlen As Int32
        End Structure

        <StructLayout(LayoutKind.Sequential)> _
        Private Structure basicFileInfoStruct
            Dim filename As IntPtr
            Dim quickCheck As Int32 'set to 0 to always get, 1 for quick, 2 for default (if 2, quickCheck will be set to 0 if quick wasnot used)
            'filled in by winamp
            Dim length As Int32
            Dim title As IntPtr
            Dim titlelen As Int32
        End Structure

        Private Ratings() As Integer = {Command.PL_SONG_NO_RATING, Command.PL_SONG_1_STAR_RATING, Command.PL_SONG_2_STAR_RATING, _
                                        Command.PL_SONG_3_STAR_RATING, Command.PL_SONG_4_STAR_RATING, Command.PL_SONG_5_STAR_RATING}

        ''' <summary>Appends a media source to the Winamp playlist.</summary>
        ''' <param name="file">Media path or URL to append.</param>
        Public Sub Enqueue(ByVal file As String)
            SendCOPYDATA(Message.IPC_PLAYFILE, file)
        End Sub

        ''' <summary>Appends a media source to the Winamp playlist.</summary>
        ''' <param name="file">Media path or URL to append.</param>
        ''' <param name="title">Display title of the queued entry.</param>
        ''' <param name="length">Duration supplied with the playlist entry.</param>
        Public Sub Enqueue(ByVal file As String, ByVal title As String, ByVal length As Integer)
            Dim fwms As enqueueFileWithMetaStruct

            Dim hWinamp As IntPtr = Me.Parent.waProcess.Handle
            Dim fn As New RemoteString(hWinamp, file)
            Dim ti As New RemoteString(hWinamp, title)
            Dim fwmsSize As UInt32 = Convert.ToUInt32(Marshal.SizeOf(fwms))

            fwms.filename = fn.Ptr
            fwms.title = ti.Ptr
            fwms.length = length

            'create a local buffer which will contain the structure
            Dim fwmsAddr As IntPtr
            fwmsAddr = Marshal.AllocHGlobal(Convert.ToInt32(fwmsSize))
            'copy the structure to the buffer
            Marshal.StructureToPtr(fwms, fwmsAddr, True)

            Dim remoteStructBuf As IntPtr = AllocWinamp(hWinamp, fwmsSize)
            WriteProcessMemory(hWinamp, remoteStructBuf, fwmsAddr, Marshal.SizeOf(fwms), Nothing)

            SendWA_IPC(remoteStructBuf, Message.IPC_PLAYFILE)

            'Cleanup------------------------------
            VirtualFreeEx(hWinamp, remoteStructBuf, UIntPtr.op_Explicit(fwmsSize), MEM_DECOMMIT)
            VirtualFreeEx(hWinamp, remoteStructBuf, UIntPtr.Zero, MEM_RELEASE)
            Marshal.FreeHGlobal(fwmsAddr)
            fn.Delete()
            ti.Delete()
        End Sub

        ''' <summary>Clears the Winamp playlist.</summary>
        Public Sub Clear()
            SendWA_IPC(0, Message.IPC_DELETE)
        End Sub

        ''' <summary></summary>
        Public Property Position() As Integer
            Get
                Return Winamp_Song_Sender.Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(0, Message.IPC_GETLISTPOS).ToInt64())
            End Get
            Set(ByVal Position As Integer)
                SendWA_IPC(Position, Message.IPC_SETPLAYLISTPOS)
            End Set
        End Property

        ''' <summary></summary>
        Public ReadOnly Property Length() As Integer
            Get
                Return Winamp_Song_Sender.Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(0, Message.IPC_GETLISTLENGTH).ToInt64())
            End Get
        End Property

        ''' <summary>Requests a refresh of the playlist metadata cache.</summary>
        Public Sub RefreshCache()
            SendWA_IPC(0, Message.IPC_REFRESHPLCACHE)
        End Sub

        ''' <summary>Bookmarks the selected playlist entries.</summary>
        Public Sub BookmarkSelected()
            SendCOMMANDpl(Command.ID_PE_BOOKMARK)
        End Sub

        ''' <summary>Bookmarks the current playlist entry.</summary>
        Public Sub BookmarkCurrent()
            SendCOMMAND(Command.WINAMP_MAKECURBOOKMARK)
        End Sub

        ''' <summary>Refreshes cached metadata for the selected entries.</summary>
        Public Sub RefreshSelectedCache()
            SendCOMMANDpl(Command.ID_PE_EXTINFO)
        End Sub

        ''' <summary></summary>
        Public Property Visible() As Boolean
            Get
                Return IsWndVisible(WinampWindow.Playlist)
            End Get
            Set(ByVal IsVisible As Boolean)
                If IsWndVisible(WinampWindow.Playlist) <> IsVisible Then
                    SendCOMMAND(Command.WINAMP_OPTIONS_PLEDIT)
                End If
            End Set
        End Property

        ''' <summary>Shows or hides the playlist editor.</summary>
        Public Sub ToggleVisibility()
            SendCOMMAND(Command.WINAMP_OPTIONS_PLEDIT)
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property HWND() As IntPtr
            Get
                Return hWnd_Playlist
            End Get
        End Property

        ''' <summary>Toggles window shade mode for the playlist editor.</summary>
        Public Sub ToggleWindowshande()
            SendCOMMANDpl(Command.WINAMP_OPTIONS_WINDOWSHADE_PL)
        End Sub

        ''' <summary></summary>
        Public Property Windowshade() As Boolean
            Get
                Return IsWindowshade(WndShadeWindow.Playlist)
            End Get
            Set(ByVal Value As Boolean)
                If Value <> Me.Windowshade Then
                    Me.ToggleWindowshande()
                End If
            End Set
        End Property

        ''' <summary>Sorts the playlist using the requested ordering.</summary>
        ''' <param name="Order">Requested playlist order.</param>
        Public Sub Sort(ByVal Order As PlaylistSort)
            Select Case Order
                Case PlaylistSort.ByFilename
                    SendCOMMANDpl(Command.ID_PE_S_FILENAME)
                Case PlaylistSort.ByTitle
                    SendCOMMANDpl(Command.ID_PE_S_TITLE)
                Case PlaylistSort.ByPathAndFilename
                    SendCOMMANDpl(Command.ID_PE_S_PATH)
                Case PlaylistSort.Randomize
                    SendCOMMANDpl(Command.ID_PE_S_RANDOM)
                Case PlaylistSort.Reverse
                    SendCOMMANDpl(Command.ID_PE_S_REV)
            End Select
        End Sub

        ''' <summary>Applies a selection command to the playlist.</summary>
        ''' <param name="Selection">Selection operation to perform.</param>
        Public Sub SelectItems(ByVal Selection As [Select])
            Select Case Selection
                Case [Select].All
                    SendCOMMANDpl(Command.ID_PE_SELECTALL)
                Case [Select].Invert
                    '!!Appears not to work
                    SendCOMMANDpl(Command.ID_PE_INVERT)
                Case [Select].None
                    SendCOMMANDpl(Command.ID_PE_NONE)
            End Select
        End Sub

        ''' <summary>Opens the Winamp jump-to-file dialog.</summary>
        Public Sub OpenJumpToFileWindow()
            SendCOMMANDpl(Command.WINAMP_PE_SEARCH)
        End Sub

        ''' <summary>Moves playback to the preceding playlist entry.</summary>
        Public Sub JumpToPreviousTrack()
            SendCOMMAND(Command.WINAMP_PREVSONG)
        End Sub

        ''' <summary>Moves playback to the following playlist entry.</summary>
        Public Sub JumpToNextTrack()
            SendCOMMAND(Command.WINAMP_BUTTON5)
        End Sub

        ''' <summary>Moves forward ten playlist positions.</summary>
        Public Sub Jump10TracksForward()
            SendCOMMAND(Command.WINAMP_JUMP10FWD)
        End Sub

        ''' <summary>Moves back ten playlist positions.</summary>
        Public Sub Jump10TracksBack()
            SendCOMMAND(Command.WINAMP_JUMP10BACK)
        End Sub

        ''' <summary>Selects the first playlist entry.</summary>
        Public Sub JumpToFirstTrack()
            SendCOMMAND(Command.WINAMP_BUTTON1_CTRL)
        End Sub

        ''' <summary>Selects the last playlist entry.</summary>
        Public Sub JumpToLastTrack()
            SendCOMMAND(Command.WINAMP_BUTTON5_CTRL)
        End Sub

        ''' <summary>Opens the playlist selection dialog.</summary>
        Public Sub OpenOpenPlaylistWindow()
            SendCOMMANDpl(Command.ID_PE_OPEN)
        End Sub

        ''' <summary>Opens the dialog for saving the current playlist.</summary>
        Public Sub OpenSavePlaylistWindow()
            SendCOMMANDpl(Command.ID_PE_SAVEAS)
        End Sub

        ''' <summary>Opens the editor for the selected playlist entry.</summary>
        Public Sub OpenEditPlaylistEntryWindow()
            SendCOMMANDpl(Command.ID_PE_ENTRY)
        End Sub

        ''' <summary>Moves selected entries up in the playlist.</summary>
        Public Sub MoveSelectedUp()
            SendCOMMANDpl(Command.ID_PE_MOVEUP)
        End Sub

        ''' <summary>Moves selected entries down in the playlist.</summary>
        Public Sub MoveSelectedDown()
            SendCOMMANDpl(Command.ID_PE_MOVEDOWN)
        End Sub

        ''' <summary>Scrolls the playlist toward earlier entries.</summary>
        Public Sub ScrollUp()
            SendCOMMANDpl(Command.ID_PE_SCROLLUP)
        End Sub

        ''' <summary>Scrolls the playlist toward later entries.</summary>
        Public Sub ScrollDown()
            SendCOMMANDpl(Command.ID_PE_SCROLLDOWN)
        End Sub

        ''' <summary>Scrolls to the beginning of the playlist.</summary>
        Public Sub ScrollToTop()
            SendCOMMANDpl(Command.ID_PE_TOP)
        End Sub

        ''' <summary>Scrolls to the end of the playlist.</summary>
        Public Sub ScrollToBottom()
            SendCOMMANDpl(Command.ID_PE_BOTTOM)
        End Sub

        ''' <summary>Removes missing file references from the playlist.</summary>
        Public Sub RemoveMissingFiles()
            SendCOMMANDpl(Command.ID_PE_NONEXIST)
        End Sub

        ''' <summary>Opens the player confirmation dialog for deleting selected files.</summary>
        Public Sub OpenRemovePhysicallyConfirmation()
            SendCOMMANDpl(Command.ID_PE_DELETEFROMDISK)
        End Sub

        ''' <summary>Requests an HTML representation of the playlist.</summary>
        Public Sub GenerateHTML()
            SendCOMMANDpl(Command.ID_PE_PRINT)
        End Sub

        ''' <summary>Increases the playlist text size.</summary>
        Public Sub IncreaseFontSize()
            SendCOMMANDpl(Command.ID_PE_FONTBIGGER)
        End Sub

        ''' <summary>Decreases the playlist text size.</summary>
        Public Sub DecreaseFontSize()
            SendCOMMANDpl(Command.ID_PE_FONTSMALLER)
        End Sub

        ''' <summary></summary>
        Public Property ManualAdvance() As Boolean
            Get
                Return Convert.ToBoolean(SendWA_IPC(0, Message.IPC_GET_MANUALPLADVANCE).ToInt32)
            End Get
            Set(ByVal Value As Boolean)
                SendWA_IPC(Convert.ToInt32(Value), Message.IPC_SET_MANUALPLADVANCE)
            End Set
        End Property

        ''' <summary>Toggles manual advancement between tracks.</summary>
        Public Sub ToggleManualAdvance()
            SendCOMMAND(Command.ID_PE_MANUAL_ADVANCE)
        End Sub

        ''' <summary>Applies a rating to the selected playlist entries.</summary>
        ''' <param name="Rate">Rating to assign.</param>
        Public Sub RateSelectedTracks(ByVal Rate As Integer)
            If Rate >= 0 And Rate < 6 Then
                SendCOMMAND(CType(Ratings(Rate), Command))
            End If
        End Sub

        ''' <summary>Requests the source path of a playlist entry.</summary>
        ''' <param name="PlaylistItem">Zero-based playlist index.</param>
        ''' <returns>The path supplied by Winamp.</returns>
        Public Function GetItemPath(ByVal PlaylistItem As Integer) As String
            Return ReadRemoteString(SendWA_IPC(PlaylistItem, Message.IPC_GETPLAYLISTFILE), 260)
        End Function

        ''' <summary>Requests the display title of a playlist entry.</summary>
        ''' <param name="PlaylistItem">Zero-based playlist index.</param>
        ''' <returns>The title supplied by Winamp.</returns>
        Public Function GetItemTitle(ByVal PlaylistItem As Integer) As String
            Return ReadRemoteString(SendWA_IPC(PlaylistItem, Message.IPC_GETPLAYLISTTITLE), 260)
        End Function

        ''' <summary>Queries an extended media metadata field.</summary>
        ''' <param name="Item">Zero-based playlist index.</param>
        ''' <param name="MetaData">Name of the metadata field.</param>
        ''' <returns>The text returned for the selected field.</returns>
        Public Function GetMetaData(ByVal Item As Integer, ByVal MetaData As String) As String
            Return GetMetaData(Me.GetItemPath(Item), MetaData)
        End Function

        ''' <summary>Queries an extended media metadata field.</summary>
        ''' <param name="FilePath">Path of the media file to inspect.</param>
        ''' <param name="MetaData">Name of the metadata field.</param>
        ''' <returns>The text returned for the selected field.</returns>
        Public Function GetMetaData(ByVal FilePath As String, ByVal MetaData As String) As String
            Const SIZE As Int32 = 256

            Dim extFIS As extendedFileInfoStruct
            Dim hWinamp As IntPtr = Me.Parent.waProcess.Handle

            Dim fn As New RemoteString(hWinamp, FilePath)
            Dim md As New RemoteString(hWinamp, MetaData)
            Dim extFISSize As Int32 = Marshal.SizeOf(extFIS)

            Dim remoteBuf As IntPtr = AllocWinamp(hWinamp, Convert.ToUInt32(SIZE))

            extFIS.filename = fn.Ptr
            extFIS.metadata = md.Ptr
            extFIS.ret = remoteBuf
            extFIS.retlen = SIZE

            'create a local buffer which will contain the structure
            Dim extFISAddr As IntPtr
            extFISAddr = Marshal.AllocHGlobal(extFISSize)
            'copy the structure to the buffer
            Marshal.StructureToPtr(extFIS, extFISAddr, True)

            Dim remoteStructBuf As IntPtr = AllocWinamp(hWinamp, Convert.ToUInt32(extFISSize))
            WriteProcessMemory(hWinamp, remoteStructBuf, extFISAddr, extFISSize, Nothing)

            Dim ret As String
            If SendWA_IPC(remoteStructBuf, Message.IPC_GET_EXTENDED_FILE_INFO_HOOKABLE).Equals(IntPtr.op_Explicit(1)) Then
                ret = ReadRemoteString(remoteBuf, SIZE)
            Else
                ret = "NO_META_DATA"
            End If

            'Cleanup------------------------------
            VirtualFreeEx(hWinamp, remoteStructBuf, UIntPtr.op_Explicit(Convert.ToUInt32(extFISSize)), MEM_DECOMMIT)
            VirtualFreeEx(hWinamp, remoteStructBuf, UIntPtr.Zero, MEM_RELEASE)
            VirtualFreeEx(hWinamp, remoteBuf, UIntPtr.op_Explicit(Convert.ToUInt32(SIZE)), MEM_DECOMMIT)
            VirtualFreeEx(hWinamp, remoteBuf, UIntPtr.Zero, MEM_RELEASE)
            Marshal.FreeHGlobal(extFISAddr)
            fn.Delete()
            md.Delete()

            Return ret
        End Function

        ''' <summary>Queries the duration through Winamp’s basic media information interface.</summary>
        ''' <param name="item">Zero-based playlist index.</param>
        ''' <returns>The length field reported by Winamp.</returns>
        Public Function GetFileLength(ByVal item As Integer) As Integer
            Return GetFileLength(Me.GetItemPath(item))
        End Function

        ''' <summary>Queries the duration through Winamp’s basic media information interface.</summary>
        ''' <param name="FilePath">Path of the media file to inspect.</param>
        ''' <returns>The length field reported by Winamp.</returns>
        Public Function GetFileLength(ByVal FilePath As String) As Integer
            Dim basFIS As basicFileInfoStruct
            Dim hWinamp As IntPtr = Me.Parent.waProcess.Handle

            Dim fn As New RemoteString(hWinamp, FilePath)

            basFIS.filename = fn.Ptr
            basFIS.quickCheck = 0
            Dim basFISSize As Int32 = Marshal.SizeOf(basFIS)

            'create a local buffer which will contain the structure
            Dim basFISAddr As IntPtr
            basFISAddr = Marshal.AllocHGlobal(basFISSize)
            'copy the structure to the buffer
            Marshal.StructureToPtr(basFIS, basFISAddr, True)

            Dim remoteStructBuf As IntPtr = AllocWinamp(hWinamp, Convert.ToUInt32(basFISSize))
            WriteProcessMemory(hWinamp, remoteStructBuf, basFISAddr, basFISSize, Nothing)

            SendWA_IPC(remoteStructBuf, Message.IPC_GET_BASIC_FILE_INFO)
            ReadProcessMemory(hWinamp, remoteStructBuf, basFISAddr, Convert.ToUInt32(basFISSize), Nothing)

            basFIS = Marshal.PtrToStructure(Of basicFileInfoStruct)(basFISAddr)

            'Cleanup------------------------------
            VirtualFreeEx(hWinamp, remoteStructBuf, UIntPtr.op_Explicit(Convert.ToUInt32(basFISSize)), MEM_DECOMMIT)
            VirtualFreeEx(hWinamp, remoteStructBuf, UIntPtr.Zero, MEM_RELEASE)
            Marshal.FreeHGlobal(basFISAddr)
            fn.Delete()
            '-------------------------------------

            Return basFIS.length

        End Function
    End Class
#End Region

#Region " Equalizer "
    ''' <summary></summary>
    Public Class cEqualizer
        Private IncBand() As Integer = {Command.EQ_INC1, Command.EQ_INC2, Command.EQ_INC3, Command.EQ_INC4, Command.EQ_INC5, _
                                        Command.EQ_INC6, Command.EQ_INC7, Command.EQ_INC8, Command.EQ_INC9, Command.EQ_INC10}
        Private DecBand() As Integer = {Command.EQ_DEC1, Command.EQ_DEC2, Command.EQ_DEC3, Command.EQ_DEC4, Command.EQ_DEC5, _
                                        Command.EQ_DEC6, Command.EQ_DEC7, Command.EQ_DEC8, Command.EQ_DEC9, Command.EQ_DEC10}

        ''' <summary></summary>
        '''
        ''' <param name="BandNumber">
        ''' The band number.
        ''' </param>
        Public Property BandValue(ByVal BandNumber As Integer) As Integer
            Get
                If BandNumber > 9 Or BandNumber < 0 Then
                    Return -1 'EQ has only 10 bands (0-9)
                Else
                    Return SendWA_IPC(BandNumber, Message.IPC_GETEQDATA).ToInt32
                End If
            End Get
            Set(ByVal Value As Integer)
                SendWA_IPC(MakeEqValue(BandNumber, Value), Message.IPC_SETEQDATA)
            End Set
        End Property

        ''' <summary>Raises the gain of one equalizer band.</summary>
        ''' <param name="BandNumber">Equalizer band to adjust.</param>
        Public Sub IncreaseBand(ByVal BandNumber As Integer)
            If BandNumber >= 0 And BandNumber < 10 Then
                SendCOMMANDeq(CType(IncBand(BandNumber), Command))
            End If
        End Sub

        ''' <summary>Lowers the gain of one equalizer band.</summary>
        ''' <param name="BandNumber">Equalizer band to adjust.</param>
        Public Sub DecreaseBand(ByVal BandNumber As Integer)
            If BandNumber >= 0 And BandNumber < 10 Then
                SendCOMMANDeq(CType(DecBand(BandNumber), Command))
            End If
        End Sub

        ''' <summary></summary>
        Public Property Preamp() As Integer
            Get
                Return SendWA_IPC(EqData_Mode.Preamp, Message.IPC_GETEQDATA).ToInt32
            End Get
            Set(ByVal Value As Integer)
                '@TODO check for correct value
                SendWA_IPC(MakeEqValue(EqData_Mode.Preamp, Value), Message.IPC_SETEQDATA)
            End Set
        End Property

        ''' <summary>Raises the equalizer preamplifier gain.</summary>
        Public Sub IncreasePreamp()
            SendCOMMANDeq(Command.EQ_INCPRE)
        End Sub

        ''' <summary>Lowers the equalizer preamplifier gain.</summary>
        Public Sub DecreasePremap()
            SendCOMMANDeq(Command.EQ_DECPRE)
        End Sub

        ''' <summary></summary>
        Public Property Enabled() As Boolean
            Get
                If SendWA_IPC(EqData_Mode.Enabled, Message.IPC_GETEQDATA).ToInt32 = 0 Then
                    Return False
                Else
                    Return True
                End If
            End Get
            Set(ByVal Enabled As Boolean)
                SendWA_IPC(MakeEqValue(EqData_Mode.Enabled, Convert.ToInt32(Enabled)), Message.IPC_SETEQDATA)
            End Set
        End Property

        ''' <summary></summary>
        Public Property Autoload() As Boolean
            Get
                If SendWA_IPC(EqData_Mode.Autoload, Message.IPC_GETEQDATA).ToInt32 = 0 Then
                    Return False
                Else
                    Return True
                End If
            End Get
            Set(ByVal Enabled As Boolean)
                SendWA_IPC(MakeEqValue(EqData_Mode.Autoload, Convert.ToInt32(Enabled)), Message.IPC_SETEQDATA)
            End Set
        End Property

        ''' <summary></summary>
        Public Property Visible() As Boolean
            Get
                Return IsWndVisible(WinampWindow.Equalizer)
            End Get
            Set(ByVal IsVisible As Boolean)
                If IsWndVisible(WinampWindow.Equalizer) <> IsVisible Then
                    SendCOMMAND(Command.WINAMP_OPTIONS_EQ)
                End If
            End Set
        End Property

        ''' <summary>Shows or hides the equalizer.</summary>
        Public Sub ToggleVisibility()
            SendCOMMAND(Command.WINAMP_OPTIONS_EQ)
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property HWND() As IntPtr
            Get
                Return hWnd_Equalizer
            End Get
        End Property

        ''' <summary>Toggles window shade mode for the equalizer.</summary>
        Public Sub ToggleWindowshade()
            SendCOMMAND(Command.WINAMP_OPTIONS_WINDOWSHADE_EQ)
        End Sub

        ''' <summary></summary>
        Public Property Windowshade() As Boolean
            Get
                Return IsWindowshade(WndShadeWindow.Equalizer)
            End Get
            Set(ByVal Value As Boolean)
                If Windowshade <> Value Then
                    Me.ToggleWindowshade()
                End If
            End Set
        End Property

        ''' <summary>Opens the equalizer preset selection dialog.</summary>
        Public Sub OpenLoadPresetWindow()
            SendCOMMAND(Command.IDM_EQ_LOADPRE)
        End Sub

        ''' <summary>Opens the dialog for loading a track-specific equalizer preset.</summary>
        Public Sub OpenLoadAutoPresetWindow()
            SendCOMMAND(Command.IDM_EQ_LOADMP3)
        End Sub

        ''' <summary>Restores the default equalizer preset.</summary>
        Public Sub LoadDefaultPreset()
            SendCOMMAND(Command.IDM_EQ_LOADDEFAULT)
        End Sub

        ''' <summary>Opens the file picker for importing an EQF preset.</summary>
        Public Sub OpenLoadFromEQFWindow()
            SendCOMMAND(Command.ID_LOAD_EQF)
        End Sub

        ''' <summary>Opens the dialog for naming an equalizer preset.</summary>
        Public Sub OpenSavePresetWindow()
            SendCOMMAND(Command.IDM_EQ_SAVEPRE)
        End Sub

        ''' <summary>Opens the dialog for saving a track-specific equalizer preset.</summary>
        Public Sub OpenSaveAutoPresetWindow()
            SendCOMMAND(Command.IDM_EQ_SAVEMP3)
        End Sub

        ''' <summary>Stores the current equalizer settings as the default preset.</summary>
        Public Sub SaveDefaultPreset()
            SendCOMMAND(Command.IDM_EQ_SAVEDEFAULT)
        End Sub

        ''' <summary>Opens the file picker for exporting an EQF preset.</summary>
        Public Sub OpenSaveToEQFWindow()
            SendCOMMAND(Command.ID_SAVE_EQF)
        End Sub

        ''' <summary>Opens the equalizer preset removal dialog.</summary>
        Public Sub OpenDeletePresetWindow()
            SendCOMMAND(Command.IDM_EQ_DELPRE)
        End Sub

        ''' <summary>Opens the dialog for removing a track-specific preset.</summary>
        Public Sub OpenDeleteAutoPresetWindow()
            SendCOMMAND(Command.IDM_EQ_DELMP3)
        End Sub
    End Class
#End Region

#Region " MainWindow "
    ''' <summary></summary>
    Public Class cMainWindow
        ''' <summary></summary>
        Public ReadOnly Property HWND() As IntPtr
            Get
                Return hWnd_Winamp
            End Get
        End Property

        ''' <summary>Toggles window shade mode for the main player window.</summary>
        Public Sub ToggleWindowshade()
            SendCOMMAND(Command.WINAMP_OPTIONS_WINDOWSHADE)
        End Sub

        ''' <summary></summary>
        Public Property Windowshade() As Boolean
            Get
                Return IsWindowshade(WndShadeWindow.Main)
            End Get
            Set(ByVal Value As Boolean)
                If Windowshade <> Value Then
                    Me.ToggleWindowshade()
                End If
            End Set
        End Property

        ''' <summary>Shows or hides the main player window.</summary>
        Public Sub ToggleVisibility()
            SendCOMMAND(Command.WINAMP_MAIN_WINDOW)
        End Sub

        ''' <summary></summary>
        Public Property Visible() As Boolean
            Get
                Return Convert.ToBoolean(SendWA_IPC(0, Message.IPC_ISMAINWNDVISIBLE).ToInt32)
            End Get
            Set(ByVal IsVisible As Boolean)
                If Me.Visible <> IsVisible Then
                    Me.ToggleVisibility()
                End If
            End Set
        End Property

        ''' <summary>Invokes the lightning bolt command on the main player window.</summary>
        Public Sub ClickLightningBolt()
            SendCOMMAND(Command.WINAMP_LIGHTNING_CLICK)
        End Sub
    End Class
#End Region

#Region " VideoWindow "
    ''' <summary></summary>
    Public Class cVideoWindow
        ''' <summary></summary>
        Public Property Visible() As Boolean
            Get
                Return IsWndVisible(WinampWindow.Video)
            End Get
            Set(ByVal IsVisible As Boolean)
                If IsWndVisible(WinampWindow.Video) <> IsVisible Then
                    SendCOMMAND(Command.WINAMP_OPTIONS_VIDEO)
                End If
            End Set
        End Property

        ''' <summary></summary>
        Public ReadOnly Property HWND() As IntPtr
            Get
                Return GetHWND(WinampWindow.Video)
            End Get
        End Property

        ''' <summary>Shows or hides the video window.</summary>
        Public Sub ToggleVisibility()
            SendCOMMAND(Command.WINAMP_OPTIONS_VIDEO)
        End Sub

        ''' <summary>Toggles full-screen mode for the video window.</summary>
        Public Sub ToggleFullscreen()
            SendCOMMAND(Command.WINAMP_VIDEO_TOGGLE_FS)
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property IsFullscreen() As Boolean
            Get
                Return CType(SendWA_IPC(0, Message.IPC_IS_FULLSCREEN).ToInt32, Boolean)
            End Get
        End Property
    End Class
#End Region

#Region " Playback "
    ''' <summary></summary>
    Public Class cPlayback
        ''' <summary></summary>
        Public Class Resolution
            ''' <summary></summary>
            Public Width As Integer
            ''' <summary></summary>
            Public Height As Integer

            ''' <summary>Formats the video dimensions.</summary>
            ''' <returns>The width and height separated by an x.</returns>
            Public Overrides Function ToString() As String
                Return Width.ToString & " x " & Height.ToString
            End Function
        End Class

        'used for PlayCD
        ''' <summary></summary>
        Public Enum Drive As Byte
            Drive1 = 1
            Drive2 = 2
            Drive3 = 3
            Drive4 = 4
        End Enum

        'used for PlaybackState()
        ''' <summary></summary>
        Public Enum Playback_State As Integer
            NotPlaying = 0
            Playing = 1
            Paused = 3
            Unknown = -1
        End Enum


        'Private Ratings() As Integer = {Command.WA_SONG_NO_RATING, Command.WA_SONG_1_STAR_RATING, Command.WA_SONG_2_STAR_RATING, _
        '                                Command.WA_SONG_3_STAR_RATING, Command.WA_SONG_4_STAR_RATING, Command.WA_SONG_5_STAR_RATING}

        ''' <summary></summary>
        Public ReadOnly Property VideoResolution() As Resolution
            Get
                Dim Value As Int32 = SendWA_IPC(Getinfo_Mode.VideoResolution, Message.IPC_GETINFO).ToInt32
                Dim _HiWord As Integer = HiWord(Value)
                Dim _LoWord As Integer = LoWord(Value)

                Dim res As New Resolution
                res.Width = _LoWord
                res.Height = _HiWord

                Return res
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property Channels() As Integer
            Get
                Return Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(Getinfo_Mode.Channels, Message.IPC_GETINFO).ToInt64())
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property SampleRate() As Integer
            Get
                Return Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(Getinfo_Mode.Samplerate, Message.IPC_GETINFO).ToInt64())
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property Bitrate() As Integer
            Get
                Return Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(Getinfo_Mode.Bitrate, Message.IPC_GETINFO).ToInt64())
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property VideoDescription() As String
            Get
                Return ReadRemoteString(SendWA_IPC(Getinfo_Mode.VideoDescription, Message.IPC_GETINFO), 500)
            End Get
        End Property


        ''' <summary></summary>
        Public ReadOnly Property PlaybackState() As Playback_State
            Get
                Dim state As Long = SendWA_IPC(0, Message.IPC_ISPLAYING).ToInt64()
                Select Case state
                    Case 0 : Return Playback_State.NotPlaying
                    Case 1 : Return Playback_State.Playing
                    Case 3 : Return Playback_State.Paused
                    Case Else
                        'SendMessage returned undefined value
                        Return Playback_State.Unknown
                End Select
            End Get
        End Property

        ''' <summary>
        ''' Gets or sets the playback position of the current track, in milliseconds.
        ''' The getter returns -1 when the position is unavailable or cannot be represented.
        ''' </summary>
        ''' <remarks>
        ''' This library class no longer depends on the UI form (it used to read <c>Main.TrackBarBusy</c>
        ''' through the form's default instance, returning 0 and ignoring writes depending on UI state).
        ''' The caller is responsible for not writing the position while it is synchronizing its own controls.
        ''' </remarks>
        '''
        ''' <exception cref="ArgumentOutOfRangeException"></exception>
        Public Property TrackPosition() As Integer
            Get
                Return Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(Outputtime_Mode.Position, Message.IPC_GETOUTPUTTIME).ToInt64())
            End Get
            Set(ByVal TimeInMs As Integer)
#If NETCOREAPP Then
                ArgumentOutOfRangeException.ThrowIfNegative(TimeInMs)
#Else
                If TimeInMs < 0 Then
                    Throw New ArgumentOutOfRangeException(NameOf(TimeInMs), TimeInMs, "The position cannot be negative.")
                End If
#End If
                SendWA_IPC(TimeInMs, Message.IPC_JUMPTOTIME)
            End Set
        End Property

        ''' <summary>Gets the duration of the current track, in seconds.</summary>
        ''' <returns>The duration, or -1 if unavailable or invalid.</returns>
        Public Function GetTrackLength() As Integer
            Return Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(Outputtime_Mode.Length, Message.IPC_GETOUTPUTTIME).ToInt64())
        End Function

        ''' <summary></summary>
        Public Property ShuffleEnabled() As Boolean
            Get
                If SendWA_IPC(0, Message.IPC_GET_SHUFFLE).ToInt32 = 1 Then
                    Return True
                Else
                    Return False
                End If
            End Get
            Set(ByVal Enabled As Boolean)
                If Enabled = True Then
                    SendWA_IPC(1, Message.IPC_SET_SHUFFLE)
                Else
                    SendWA_IPC(0, Message.IPC_SET_SHUFFLE)
                End If
            End Set
        End Property

        ''' <summary></summary>
        Public Property RepeatEnabled() As Boolean
            Get
                If SendWA_IPC(0, Message.IPC_GET_REPEAT).ToInt32 = 1 Then
                    Return True
                Else
                    Return False
                End If
            End Get
            Set(ByVal Enabled As Boolean)
                If Enabled = True Then
                    SendWA_IPC(1, Message.IPC_SET_REPEAT)
                Else
                    SendWA_IPC(0, Message.IPC_SET_REPEAT)
                End If
            End Set
        End Property

        ''' <summary>Starts or resumes playback.</summary>
        Public Sub Play()
            SendWA_IPC(0, Message.IPC_STARTPLAY)
            'SendCOMMAND(Command.WINAMP_BUTTON2)
        End Sub

        ''' <summary>Toggles playback between paused and playing.</summary>
        Public Sub PauseUnpause()
            SendCOMMAND(Command.WINAMP_BUTTON3)
        End Sub

        ''' <summary>Stops playback.</summary>
        Public Sub [Stop]() 'Stop is a reserved word so is is enclosed in []
            SendCOMMAND(Command.WINAMP_BUTTON4)
        End Sub

        ''' <summary>Requests a fade before playback stops.</summary>
        Public Sub StopWithFadeout()
            SendCOMMAND(Command.WINAMP_BUTTON4_SHIFT)
        End Sub

        ''' <summary>Schedules playback to stop after the current track.</summary>
        Public Sub StopAfterCurrent()
            SendCOMMAND(Command.WINAMP_BUTTON5_CTRL)
        End Sub

        ''' <summary>Seeks backward by five seconds.</summary>
        Public Sub Rewind5s()
            SendCOMMAND(Command.WINAMP_REW5S)
        End Sub

        ''' <summary>Seeks forward by five seconds.</summary>
        Public Sub Forward5s()
            SendCOMMAND(Command.WINAMP_FFWD5S)
        End Sub

        ''' <summary>Opens the dialog for seeking to a playback time.</summary>
        Public Sub OpenJumpToTimeWindow()
            SendCOMMAND(Command.WINAMP_JUMP)
        End Sub

        ''' <summary>Requests audio CD playback from the specified drive.</summary>
        ''' <param name="Drive">CD drive to use.</param>
        Public Sub PlayCD(ByVal Drive As Drive)
            Select Case Drive
                Case Drive.Drive1
                    SendCOMMAND(Command.ID_MAIN_PLAY_AUDIOCD)
                Case Drive.Drive2
                    SendCOMMAND(Command.ID_MAIN_PLAY_AUDIOCD2)
                Case Drive.Drive3
                    SendCOMMAND(Command.ID_MAIN_PLAY_AUDIOCD3)
                Case Drive.Drive4
                    SendCOMMAND(Command.ID_MAIN_PLAY_AUDIOCD2)
            End Select
        End Sub

        ''' <summary></summary>
        Public Property Rating() As Integer
            Get
                Return SendWA_IPC(0, Message.IPC_GETRATING).ToInt32
            End Get
            Set(ByVal Rate As Integer)
                If Rate >= 0 And Rate < 6 Then
                    'SendCOMMAND(CType(Ratings(Rate), Command))
                    SendWA_IPC(Rate, Message.IPC_SETRATING)
                End If
            End Set
        End Property

        ''' <summary></summary>
        Public ReadOnly Property OutputPluginName() As String
            Get
                Return ReadRemoteString(SendWA_IPC(0, CType(Message.IPC_GETOUTPUTPLUGIN, Message)), 50)
            End Get
        End Property
    End Class
#End Region

#Region " AudioControls "
    ''' <summary></summary>
    Public Class cAudioControls
        ''' <summary></summary>
        Public Property Volume() As Integer
            Get
                Return Core.WinampIpcResult.NormalizeNonNegative(SendWA_IPC(-666, Message.IPC_SETVOLUME).ToInt64())
            End Get
            Set(ByVal Volume As Integer)
                SendWA_IPC(Volume, Message.IPC_SETVOLUME)
            End Set
        End Property

        ''' <summary></summary>
        Public Property Panning() As Integer
            Get
                Return SendWA_IPC(-666, Message.IPC_SETPANNING).ToInt32
            End Get
            Set(ByVal Pan As Integer)
                SendWA_IPC(Pan, Message.IPC_SETPANNING)
            End Set
        End Property

        ''' <summary>Raises Winamp’s output volume by one step.</summary>
        Public Sub VolumeUp()
            SendCOMMAND(Command.WINAMP_VOLUMEUP)
        End Sub

        ''' <summary>Lowers Winamp’s output volume by one step.</summary>
        Public Sub VolumeDown()
            SendCOMMAND(Command.WINAMP_VOLUMEDOWN)
        End Sub

        ''' <summary>Adjusts the stereo balance toward the left channel.</summary>
        Public Sub PanLeft()
            SendCOMMANDeq(Command.EQ_PANLEFT)
        End Sub

        ''' <summary>Adjusts the stereo balance toward the right channel.</summary>
        Public Sub PanRigth()
            SendCOMMANDeq(Command.EQ_PANRIGHT)
        End Sub
    End Class
#End Region

#Region " Library "
    ''' <summary></summary>
    Public Class cLibrary
        ''' <summary></summary>
        Public WriteOnly Property Visible() As Boolean
            Set(ByVal Value As Boolean)
                If Value = True Then
                    SendCOMMAND(Command.ID_FILE_SHOWLIBRARY)
                Else
                    SendCOMMAND(Command.ID_FILE_CLOSELIBRARY)
                End If
            End Set
        End Property

        ''' <summary>Closes the media library window.</summary>
        Public Sub Close()
            SendCOMMAND(Command.ID_FILE_CLOSELIBRARY)
        End Sub

        ''' <summary>Shows the bookmarks page in the media library.</summary>
        Public Sub OpenBookmarksPage()
            SendCOMMAND(Command.WINAMP_EDIT_BOOKMARKS)
        End Sub

        ''' <summary>Shows the local media page in the media library.</summary>
        Public Sub OpenLocalMediaPage()
            SendCOMMAND(Command.ID_MLVIEW_MEDIA)
        End Sub

        ''' <summary>Shows the playlist page in the media library.</summary>
        Public Sub OpenPlaylistsPage()
            SendCOMMAND(Command.ID_MLVIEW_PLAYLISTS)
        End Sub

        ''' <summary>Opens the media import dialog.</summary>
        Public Sub OpenAddToLibraryWindow()
            SendCOMMAND(Command.ID_FILE_ADDTOLIBRARY)
        End Sub

        ''' <summary>Opens the dialog for creating a library playlist.</summary>
        Public Sub OpenNewPlaylistWindow()
            SendCOMMAND(Command.ID_MLFILE_NEWPLAYLIST)
        End Sub

        ''' <summary>Opens the dialog for importing a playlist.</summary>
        Public Sub OpenImportPlaylistWindow()
            SendCOMMAND(Command.ID_MLFILE_LOADPLAYLIST)
        End Sub

        ''' <summary>Opens the dialog for exporting a playlist.</summary>
        Public Sub OpenExportPlaylistWindow()
            SendCOMMAND(Command.ID_MLFILE_SAVEPLAYLIST)
        End Sub

        ''' <summary>Imports the current playlist into the media library.</summary>
        Public Sub ImportCurrentPlaylist()
            SendCOMMAND(Command.ID_MLFILE_IMPORTCURRENTPLAYLIST)
        End Sub
    End Class
#End Region

#Region " Options "
    ''' <summary></summary>
    Public Class cOptions
        'Used for Options.TimeDisplay
        ''' <summary></summary>
        Public Enum Time_Display As Byte
            Elapsed = 0
            Remaining = 1
        End Enum

        ''' <summary>Opens Winamp preferences.</summary>
        Public Sub OpenPreferences()
            SendCOMMAND(Command.WINAMP_OPTIONS_PREFS)
        End Sub

        ''' <summary>Shows visualization preferences.</summary>
        Public Sub OpenVisPreferences()
            SendCOMMAND(Command.WINAMP_PLGSETUP)
        End Sub

        ''' <summary></summary>
        Public Property AlwaysOnTop() As Boolean
            Get
                Return Convert.ToBoolean(SendWA_IPC(0, Message.IPC_IS_AOT).ToInt32)
            End Get
            Set(ByVal Value As Boolean)
                If AlwaysOnTop <> Value Then
                    Me.ToggleAlwaysOnTop()
                End If
            End Set
        End Property

        ''' <summary>Toggles the player’s always-on-top setting.</summary>
        Public Sub ToggleAlwaysOnTop()
            SendCOMMAND(Command.WINAMP_OPTIONS_AOT)
        End Sub

        ''' <summary>Shows the Winamp Pro preferences page.</summary>
        Public Sub OpenWinampProPreferences()
            SendWA_IPC(0, Message.IPC_GETREGISTEREDVERSION)
        End Sub

        ''' <summary></summary>
        Public Property TimeDisplay() As Time_Display
            Get
                Return CType(SendWA_IPC(0, Message.IPC_GETTIMEDISPLAYMODE).ToInt32, Time_Display)
            End Get
            Set(ByVal Value As Time_Display)
                If Value = Time_Display.Elapsed Then
                    SendCOMMAND(Command.WINAMP_OPTIONS_ELAPSED)
                Else
                    SendCOMMAND(Command.WINAMP_OPTIONS_REMAINING)
                End If
            End Set
        End Property

        ''' <summary>Switches between elapsed and remaining time.</summary>
        Public Sub ToggleTimeDisplay()
            SendCOMMAND(Command.WINAMP_OPTIONS_TOGTIME)
        End Sub

        ''' <summary></summary>
        Public Property Doublesize() As Boolean
            Get
                Return Convert.ToBoolean(SendWA_IPC(0, Message.IPC_ISDOUBLESIZE).ToInt32)
            End Get
            Set(ByVal Value As Boolean)
                If Me.Doublesize <> Value Then
                    Me.ToggleDoublesize()
                End If
            End Set
        End Property

        ''' <summary>Toggles double-size rendering of the player.</summary>
        Public Sub ToggleDoublesize()
            SendCOMMAND(Command.WINAMP_OPTIONS_DSIZE)
        End Sub

        ''' <summary>Toggles easy movement of the player window.</summary>
        Public Sub ToggleEasymove()
            SendCOMMAND(Command.WINAMP_OPTIONS_EASYMOVE)
        End Sub

        ''' <summary>Toggles automatic scrolling of the current title.</summary>
        Public Sub ToggleAutoscrollSongname()
            SendCOMMAND(Command.WINAMP_TOGGLE_AUTOSCROLL)
        End Sub

        ''' <summary>Shows the skin selection preferences.</summary>
        Public Sub OpenSkinPreferences()
            SendCOMMAND(Command.WINAMP_SELSKIN)
        End Sub

        ''' <summary>Shows preferences for the playlist editor.</summary>
        Public Sub OpenPlaylistPreferences()
            SendCOMMAND(Command.ID_PEPLAYLIST_PLAYLISTPREFERENCES)
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property INIPath() As String
            Get
                Return ReadRemoteString(SendWA_IPC(0, Message.IPC_GETINIFILE), 260)
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property INIDirectory() As String
            Get
                Return ReadRemoteString(SendWA_IPC(0, Message.IPC_GETINIDIRECTORY), 260)
            End Get
        End Property
    End Class
#End Region

#Region " Visualization "
    ''' <summary></summary>
    Public Class cVisualization
        ''' <summary>Toggles the active visualization.</summary>
        Public Sub ToggleVisualization()
            SendCOMMAND(Command.WINAMP_VISPLUGIN)
        End Sub

        ''' <summary>Selects the next visualization.</summary>
        Public Sub [Next]()
            SendCOMMAND(Command.ID_VIS_NEXT)
        End Sub

        ''' <summary>Selects the previous visualization.</summary>
        Public Sub Previous()
            SendCOMMAND(Command.ID_VIS_PREV)
        End Sub

        ''' <summary>Sends the random visualization command.</summary>
        Public Sub RandomOff()
            SendCOMMAND(Command.ID_VIS_RANDOM)
        End Sub

        ''' <summary>Toggles full-screen mode for the visualization.</summary>
        Public Sub ToggleFullscreen()
            SendCOMMAND(Command.ID_VIS_FS)
        End Sub

        ''' <summary>Opens the properties of the active visualization plug-in.</summary>
        Public Sub OpenPluginProperties()
            SendCOMMAND(Command.ID_VIS_CFG)
        End Sub

        ''' <summary>Displays the visualization shortcut menu.</summary>
        Public Sub OpenContextMenu()
            SendCOMMAND(Command.ID_VIS_MENU)
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property HWND() As IntPtr
            Get
                Return WinAPI.GetParent(Me.HandlerHWND)
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property HandlerHWND() As IntPtr
            Get
                Return SendWA_IPC(0, CType(Message.IPC_GETVISWND, Message))
            End Get
        End Property

        ''' <summary>Starts the selected visualization.</summary>
        Public Sub Start()
            If Me.IsRunning = False Then
                Me.ToggleVisualization()
            End If
        End Sub

        ''' <summary>Stops visualization.</summary>
        Public Sub [Stop]()
            If Me.IsRunning = True Then
                Me.ToggleVisualization()
            End If
        End Sub

        ''' <summary></summary>
        Public ReadOnly Property IsRunning() As Boolean
            Get
                Return CType(SendWA_IPC(0, Message.IPC_ISVISRUNNING).ToInt32, Boolean)
            End Get
        End Property

        ''' <summary></summary>
        Public ReadOnly Property IsFullscreen() As Boolean
            Get
                Return CType(SendWA_IPC(0, Message.IPC_IS_FULLSCREEN).ToInt32, Boolean)
            End Get
        End Property
    End Class
#End Region

#Region " other methods/properties "

    'gets process ID of WinAmp
    ''' <summary></summary>
    Public ReadOnly Property ProcessID() As Integer
        Get
            Return waPID
        End Get
    End Property

    ''' <summary>
    ''' Binds to an ALREADY RUNNING Winamp instance. Unlike <see cref="Bind()"/>, it never launches Winamp.
    ''' </summary>
    ''' <returns><see langword="True"/> if Winamp is running and the binding succeeded; otherwise, <see langword="False"/>.</returns>
    Public Function Attach() As Boolean

        Dim hWnd As IntPtr = WinAPI.FindWindow(lpClassName, Nothing)
        If hWnd.Equals(IntPtr.Zero) Then
            Return False
        End If

        Dim processId As Integer
        WinAPI.GetWindowThreadProcessId(hWnd, processId)
        If processId = 0 Then
            Return False
        End If

        Dim winampProcess As Process
        Try
            winampProcess = Process.GetProcessById(processId)
        Catch ex As ArgumentException
            ' The process exited between FindWindow and GetProcessById: Winamp is not running.
            Return False
        End Try

        If waProcess IsNot Nothing Then
            waProcess.Dispose()
        End If

        hWnd_Winamp = hWnd
        waPID = processId
        waProcess = winampProcess
        waProcess.EnableRaisingEvents = True

        hWnd_Playlist = GetHWND(WinampWindow.Playlist)
        hWnd_Equalizer = GetHWND(WinampWindow.Equalizer)
        hWnd_Video = GetHWND(WinampWindow.Video)
        Return True

    End Function

    'Binds to WinAmp (launching it if it is not running)
    ''' <summary>Connects to Winamp and attempts to launch it if no window is found.</summary>
    ''' <returns>True if a connection was established.</returns>
    Public Function Bind() As Boolean
        Return Bind("")
    End Function

    ''' <summary>Connects to Winamp and attempts to launch it if no window is found.</summary>
    ''' <param name="PathToExecutable">Optional path to the Winamp executable.</param>
    ''' <returns>True if a connection was established.</returns>
    Public Function Bind(ByVal PathToExecutable As String) As Boolean
        hWnd_Winamp = WinAPI.FindWindow(lpClassName, Nothing)

        waProcess = New Process
        waProcess.EnableRaisingEvents = True

        'If WinAmp window handle not found, try to launch it
        If hWnd_Winamp.Equals(IntPtr.Zero) Then

            'if path was not specified, try to find it in the Windows registry
            If PathToExecutable = "" Then
                Dim path As String
                Dim regKey As RegistryKey = Registry.CurrentUser
                regKey = regKey.OpenSubKey("Software\Winamp", False)
                If regKey IsNot Nothing Then
                    path = Convert.ToString(regKey.GetValue(""))
                    waProcess.StartInfo.FileName = path & "\Winamp.exe"
                    regKey.Close()
                Else
                    Return False
                End If
            Else
                waProcess.StartInfo.FileName = PathToExecutable
            End If

            Try
                waProcess.Start()
            Catch ex As System.ComponentModel.Win32Exception When ex.ErrorCode = -2147467259
                Debug.WriteLine("Executable not found")
                Return False
            Catch ex As Exception
                Debug.WriteLine("unknown exception")
                Return False
            End Try

            waProcess.WaitForInputIdle()
            hWnd_Winamp = waProcess.MainWindowHandle()
            waPID = waProcess.Id
        Else
            'WinAmp handle found
            'now bind to WinAmp process
            'get PID from hWnd
            WinAPI.GetWindowThreadProcessId(hWnd_Winamp, waPID)
            If (waPID = 0) Then
                Return False
            End If

            waProcess = Process.GetProcessById(waPID)
            waProcess.EnableRaisingEvents = True

            hWnd_Playlist = GetHWND(WinampWindow.Playlist)
            hWnd_Equalizer = GetHWND(WinampWindow.Equalizer)
            hWnd_Video = GetHWND(WinampWindow.Video)
            Return True
        End If

        'if hWnd of the main window is still zero,
        'it was not possible to launch or bind to WinAmp
        If hWnd_Winamp.Equals(IntPtr.Zero) Then
            Return False
        Else
            hWnd_Playlist = GetHWND(WinampWindow.Playlist)
            hWnd_Equalizer = GetHWND(WinampWindow.Equalizer)
            hWnd_Video = GetHWND(WinampWindow.Video)
            Return True
        End If
    End Function

    ''' <summary></summary>
    Public ReadOnly Property Version() As String
        '@TODO return minor and major version separately and implement .tostring()
        Get
            Dim num As Integer
            Dim strnum As String
            strnum = SendWA_IPC(0, Message.IPC_GETVERSION).ToString()
            num = Convert.ToInt32(strnum)
            'convert to text in hex notation
            Dim hexStr As String = Convert.ToString(num, 16)

            Dim retStr As String = hexStr.Substring(0, 1) & "."
            If hexStr.Chars(1) <> "0" Then
                retStr &= hexStr.Chars(1)
            End If
            Return retStr & hexStr.Substring(2, 2)
        End Get
    End Property

    ''' <summary></summary>
    Public ReadOnly Property Title() As String
        Get
            waProcess.Refresh()
            Return waProcess.MainWindowTitle
        End Get
    End Property

    ''' <summary>Changes the current directory used by Winamp.</summary>
    ''' <param name="path">Directory to select in Winamp.</param>
    Public Sub SetCurrentDir(ByVal path As String)
        SendCOPYDATA(Message.IPC_CHDIR, path)
    End Sub

    ''' <summary>Adds a media location to the Winamp bookmarks.</summary>
    ''' <param name="bookmark">Media location to bookmark.</param>
    Public Sub AddBookmark(ByVal bookmark As String)
        SendCOPYDATA(Message.IPC_ADDBOOKMARK, bookmark)
    End Sub

    ''' <summary>Requests a restart of the player.</summary>
    Public Sub RestartWinamp()
        SendWA_IPC(0, Message.IPC_RESTARTWINAMP)
    End Sub

    ''' <summary>Requests that Winamp close.</summary>
    Public Sub CloseWinamp()
        SendCOMMAND(Command.WINAMP_FILE_QUIT)
    End Sub

    ''' <summary>Requests a new player instance.</summary>
    Public Sub OpenNewInstance()
        SendCOMMAND(Command.WINAMP_NEW_INSTANCE)
    End Sub
    ''' <summary>Queries Winamp’s connectivity status.</summary>
    ''' <returns>True if the player reports Internet access.</returns>
    Public Function IsInternetAviable() As Boolean
        If SendWA_IPC(0, Message.IPC_INETAVAILABLE).ToInt32 = 1 Then
            Return True
        Else
            Return False
        End If
    End Function

    ''' <summary>Requests a refresh of the current player title.</summary>
    Public Sub UpdateTitle()
        SendWA_IPC(0, Message.IPC_UPDTITLE)
    End Sub

    ''' <summary></summary>
    Public WriteOnly Property WindowsLocked() As Boolean
        Set(ByVal Value As Boolean)
            Dim LockValue As Integer
            If Value = True Then
                LockValue = &HDEADBEEF
            Else
                LockValue = 1
            End If
            SendWA_IPC(LockValue, Message.IPC_ENABLEDISABLE_ALL_WINDOWS)
        End Set
    End Property

    '@TODO what does IPC_ISFULLSTOP actually return?
    ''' <summary>Queries whether playback has stopped completely.</summary>
    ''' <returns>True if Winamp reports a full stop.</returns>
    Public Function IsFullStop() As Boolean
        If SendWA_IPC(0, Message.IPC_ISFULLSTOP).ToInt32 = 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    ''' <summary>Opens the media file selection dialog.</summary>
    Public Sub OpenOpenFilesWindow()
        SendCOMMAND(Command.WINAMP_FILE_PLAY)
    End Sub

    ''' <summary>Shows Winamp version and product information.</summary>
    Public Sub OpenAboutWindow()
        SendCOMMAND(Command.WINAMP_HELP_ABOUT)
    End Sub

    ''' <summary>Displays the main Winamp menu.</summary>
    Public Sub OpenMainMenu()
        SendCOMMAND(Command.WINAMP_MAINMENU)
    End Sub

    ''' <summary>Cycles focus to the next Winamp window.</summary>
    Public Sub FocusNextWindow()
        SendCOMMAND(Command.WINAMP_NEXT_WINDOW)
    End Sub

    ''' <summary>Opens the dialog for entering a media URL.</summary>
    Public Sub OpenOpenURLWindow()
        SendCOMMAND(Command.WINAMP_FILE_LOC)
    End Sub

    ''' <summary>Opens the folder selection dialog.</summary>
    Public Sub OpenOpenFolderWindow()
        SendCOMMAND(Command.WINAMP_FILE_DIR)
    End Sub

    ''' <summary>Shows information about the current media file.</summary>
    Public Sub OpenFileInfoWindow()
        SendCOMMAND(Command.WINAMP_EDIT_ID3)
    End Sub

    ''' <summary>Requests a reload of the active player skin.</summary>
    Public Sub RefreshSkin()
        SendCOMMAND(Command.WINAMP_REFRESHSKIN)
    End Sub

    ''' <summary>Requests the Winamp skins website.</summary>
    Public Sub OpenSkinsWebPage()
        SendCOMMAND(Command.WINAMP_GETMORESKINS)
    End Sub

    ''' <summary>Requests the Winamp help website.</summary>
    Public Sub OpenHelpWebPage()
        SendCOMMANDpl(Command.ID_HELP_HELPTOPICS)
    End Sub

    ''' <summary>Minimizes the main Winamp window.</summary>
    Public Sub Minimize()
        SendCOMMAND(Command.WINAMP_MINIMIZE)
    End Sub

    ''' <summary></summary>
    Public Property CloseFromUIEnabled() As Boolean
        Get
            Return Convert.ToBoolean(SendWA_IPC(0, Message.IPC_IS_EXIT_ENABLED).ToInt32)
        End Get
        Set(ByVal Value As Boolean)
            If Value = True Then
                SendWA_IPC(0, Message.IPC_POP_DISABLE_EXIT)
            Else
                SendWA_IPC(0, Message.IPC_PUSH_DISABLE_EXIT)
            End If
        End Set
    End Property

    ''' <summary></summary>
    Public Property Skin() As String
        Get
            Return ReadRemoteString(SendWA_IPC(0, CType(Message.IPC_GETSKIN, Message)), 260)
        End Get
        Set(ByVal SkinName As String)
            Dim hWinamp As IntPtr = waProcess.Handle
            Dim rs As New RemoteString(hWinamp, SkinName)
            SendWA_IPC(rs.Ptr.ToInt64, CType(Message.IPC_SETSKIN, Message))
            rs.Delete()
        End Set
    End Property

#End Region

#End Region

    ''' <summary>Notifies controller listeners that the monitored process exited.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Private Sub WaProcess_Exited(ByVal sender As Object, ByVal e As EventArgs) Handles waProcess.Exited
        RaiseEvent WinampExited()
    End Sub

End Class

#End Region