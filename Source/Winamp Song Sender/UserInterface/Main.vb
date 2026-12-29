' ***********************************************************************
' Assembly : Winamp Song Sender
' Author   : Elektro
' Modified : 11-November-2026
' ***********************************************************************
' <copyright file="Main.vb" company="Elektro Studios">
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
Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Threading
Imports Microsoft.WindowsAPICodePack.Taskbar
Imports NAudio.Wave
Imports Ookii.Dialogs
Imports Winamp_Song_Sender.Core
Imports Winamp_Song_Sender.Tools
Imports TaskbarHelper = Winamp_Song_Sender.Tools.WindowsApiCodePackHelper.TaskbarProgressbar

#End Region

Namespace UserInterface

    ''' <summary>
    ''' The main user-interface form.
    ''' </summary>
    Public Class Main

#Region " Types "

        ''' <summary>
        ''' A file copy operation prepared on the UI thread and executed by the send thread.
        ''' </summary>
        Private NotInheritable Class SendJob

            ''' <summary>
            ''' Gets the monitor list item that represents this job.
            ''' </summary>
            Public ReadOnly Property Item As ListViewItem

            ''' <summary>
            ''' Gets the full path of the file to send.
            ''' </summary>
            Public ReadOnly Property SourceFile As String

            ''' <summary>
            ''' Gets the destination directory.
            ''' </summary>
            Public ReadOnly Property DestinationDirectory As String

            ''' <summary>
            ''' Initializes a new instance of the <see cref="SendJob"/> class.
            ''' </summary>
            ''' <param name="item">The monitor list item.</param>
            ''' <param name="sourceFile">The full path of the file to send.</param>
            ''' <param name="destinationDirectory">The destination directory.</param>
            '''
            ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
            Public Sub New(item As ListViewItem, sourceFile As String, destinationDirectory As String)
#If NETCOREAPP Then
                ArgumentNullException.ThrowIfNull(item)
                ArgumentNullException.ThrowIfNull(sourceFile)
                ArgumentNullException.ThrowIfNull(destinationDirectory)
#Else
                If item Is Nothing Then
                    Throw New ArgumentNullException(NameOf(item))
                End If
                If sourceFile Is Nothing Then
                    Throw New ArgumentNullException(NameOf(sourceFile))
                End If
                If destinationDirectory Is Nothing Then
                    Throw New ArgumentNullException(NameOf(destinationDirectory))
                End If
#End If
                Me.Item = item
                Me.SourceFile = sourceFile
                Me.DestinationDirectory = destinationDirectory
            End Sub

        End Class

#End Region

#Region " Compact Mode Types "

        ''' <summary>Stores the normal monitor layout of a control moved into compact mode.</summary>
        Private NotInheritable Class MonitorControlLayout

            ''' <summary>Gets the original control instance.</summary>
            Public ReadOnly Property Control As Control

            ''' <summary>Gets the bounds in the normal monitor page.</summary>
            Public ReadOnly Property Bounds As Rectangle

            ''' <summary>Gets the original anchoring.</summary>
            Public ReadOnly Property Anchor As AnchorStyles

            ''' <summary>Gets the original position in the parent's control collection.</summary>
            Public ReadOnly Property ChildIndex As Integer

            ''' <summary>Gets the original keyboard navigation order.</summary>
            Public ReadOnly Property TabIndex As Integer

            ''' <summary>Captures the layout of a control on the monitor page.</summary>
            ''' <param name="control">The control to capture.</param>
            Public Sub New(control As Control)
                Me.Control = control
                Me.Bounds = control.Bounds
                Me.Anchor = control.Anchor
                Me.ChildIndex = control.Parent.Controls.GetChildIndex(control)
                Me.TabIndex = control.TabIndex
            End Sub

        End Class

#End Region

#Region " Constants "

        ''' <summary>
        ''' The application title shown in the window caption when no operation is in progress.
        ''' </summary>
        Private Shared ReadOnly Property ApplicationTitle As String
            Get
                Return $"{My.Application.Info.Title} {My.Application.Info.Version.ToString(3)} ({IntPtr.Size * 8}-bit)"
            End Get
        End Property

        ''' <summary>
        ''' The name of the recovery file (stored next to the executable).
        ''' </summary>
        Private Const RecoveryFileName As String = "Recover.tmp"

        ''' <summary>
        ''' Winamp's maximum volume value.
        ''' </summary>
        Private Const WinampMaxVolume As Double = 255.0R

#End Region

#Region " Objects "

        ''' <summary>
        ''' The <see cref="WindowSticker"/> instance that sticks the Form on the Desktop screen.
        ''' </summary>
        Private ReadOnly windowSticker As New WindowSticker(clientForm:=Me) With {.SnapMargin = 35}

        ''' <summary>
        ''' The Winamp controller.
        ''' </summary>
        Private WithEvents Winamp As New clsWACC

        ''' <summary>
        ''' Shared readout that shows the current playlist position and total count.
        ''' </summary>
        Private ReadOnly PlaylistPositionLabel As New Label()

        ''' <summary>Latest playlist position reported by Winamp, or -1 when unavailable.</summary>
        Private currentPlaylistPosition As Integer = -1

        ''' <summary>Latest playlist length reported by Winamp, or -1 when unavailable.</summary>
        Private currentPlaylistLength As Integer = -1

        ''' <summary>
        ''' <see langword="True"/> while the track-bars are being synchronized from Winamp (so their changes are not sent back).
        ''' </summary>
        Private trackBarBusy As Boolean

        ''' <summary>Prevents repeated advances while the player still reports the previous endpoint.</summary>
        Private ReadOnly seekEnd As New SeekEndGate()

        ''' <summary>
        ''' Small/large changes of the volume and position track-bars.
        ''' </summary>
        Private ReadOnly trackBarVolumeSmallChange As Integer = 2
        Private ReadOnly trackBarVolumeLargeChange As Integer = 5
        Private ReadOnly trackBarPositionSmallChange As Integer = 5000
        Private ReadOnly trackBarPositionLargeChange As Integer = 10000

        ''' <summary>
        ''' The INI settings file location.
        ''' </summary>
        Private ReadOnly iniFile As String = Path.Combine(Application.StartupPath, $"{Main.GetProcessName()}.ini")

        ''' <summary>
        ''' The recovery file location. It is an absolute path, so it does not depend on the current working directory.
        ''' </summary>
        Private ReadOnly recoveryFile As String = Path.Combine(Application.StartupPath, RecoveryFileName)

        ''' <summary>
        ''' The "Send to" directories.
        ''' </summary>
        Private directories As New SendToDirectoryCollection()

        ''' <summary>Preserves the destination confirmed before the native drop-down opened.</summary>
        Private ReadOnly destinationSelection As New DestinationSelection()

        ''' <summary>
        ''' The next sort order of each list.
        ''' </summary>
        Private nextSortOrderMonitor As SortOrder = SortOrder.Ascending
        Private nextSortOrderDirectory As SortOrder = SortOrder.Ascending

        ''' <summary>
        ''' The state of the current Winamp song.
        ''' </summary>
        Private winampTitle As String = String.Empty
        Private winampFile As String = String.Empty
        Private winampFileIsLocal As Boolean
        Private winampIsRunning As Boolean

        ''' <summary>The last valid playback state observed by the monitor.</summary>
        Private lastPlaybackState As clsWACC.cPlayback.Playback_State = clsWACC.cPlayback.Playback_State.Unknown

        ''' <summary>The current track duration in seconds, or -1 when unavailable.</summary>
        Private trackLengthSeconds As Integer = -1

        ''' <summary>The destinations queued for the current track, refreshed only on relevant changes.</summary>
        Private ReadOnly queuedDestinations As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>The last existence check for the current track and confirmed destination.</summary>
        Private destinationFileExists As Boolean

        ''' <summary>Whether the pointer is inside the Add song button, including when disabled.</summary>
        Private addSongHovered As Boolean

        ''' <summary>
        ''' The timer that monitors Winamp.
        ''' </summary>
        Private WithEvents MonitorTimer As New System.Windows.Forms.Timer()

        ''' <summary>
        ''' The timer that saves the recovery file.
        ''' </summary>
        Private WithEvents RecoveryTimer As New System.Windows.Forms.Timer()

        ''' <summary>
        ''' <see langword="True"/> while the files are being sent.
        ''' </summary>
        Private isSendingFiles As Boolean = False

        ''' <summary>
        ''' Number of queued songs before destination resolution.
        ''' </summary>
        Private requestedCopies As Integer

        ''' <summary>Number of files copied successfully in the current send operation.</summary>
        Private completedCopies As Integer

        ''' <summary>
        ''' Validation state of the "Send to" text boxes.
        ''' </summary>
        Private textBoxSendtoDescriptionIsReady As Boolean = False
        Private textBoxSendtoDirectoryIsReady As Boolean = False

        ''' <summary>
        ''' Options.
        ''' </summary>
        Private playSoundSuccess As Boolean
        Private playSoundError As Boolean
        Private makeDirs As Boolean
        Private overwriteFiles As Boolean
        Private saveOptions As Boolean
        Private showDescriptions As Boolean
        Private reFocusWinamp As Boolean
        Private closeWinamp As Boolean
        Private hideGridLines As Boolean
        ''' <summary>Prevents control events from saving a partially restored configuration.</summary>
        Private restoringPreferences As Boolean
        ''' <summary>Selects status colors and native caption contrast for the current palette.</summary>
        Private usesDarkSurface As Boolean = True
        ''' <summary>Serializes posted UI theme changes across native input notifications.</summary>
        Private themeChangePending As Boolean
        Private theme As Integer
        Private gridlineColor As Color = Color.FromArgb(42, 47, 49)
        Private soundVolume As Single = 1.0F

        ''' <summary>
        ''' Hotkeys (<see cref="Keys.None"/> means "not assigned").
        ''' </summary>
        Private hotkeyPlay As Keys = Keys.None
        Private hotkeyPause As Keys = Keys.None
        Private hotkeyStop As Keys = Keys.None
        Private hotkeyPrevious As Keys = Keys.None
        Private hotkeyNext As Keys = Keys.None
        Private hotkeyAdd As Keys = Keys.None

        ''' <summary>
        ''' The sound player and the stream chain of the sound being played (disposed before playing the next one).
        ''' </summary>
        Private wave As New WaveOut
        Private waveSource As Stream
        Private waveStream As WaveStream

        ''' <summary>
        ''' The thread that sends the files.
        ''' </summary>
        Private threadSend As Thread

        ' The compact view moves the original controls; their state is never copied or duplicated.
        Private compactMode As Boolean
        Private expandedPlaybackTop As Integer
        Private expandedMinimumHeight As Integer
        Private removedHeight As Integer
        Private changingMode As Boolean
        Private sizingDetails As Boolean

        ''' <summary>Prevents recursive resize notifications while arranging compact controls.</summary>
        Private arrangingCompactPlayback As Boolean

        ''' <summary>Requires a complete compact layout after restoring the window.</summary>
        Private compactLayoutPending As Boolean

        ''' <summary>Original fixed compact content width captured on entry; also the minimum resizable content width.</summary>
        Private compactMinimumContentWidth As Integer
        Private ReadOnly normalMonitorLayout As New List(Of MonitorControlLayout)()
        Private normalWindowBounds As Rectangle
        Private normalWindowState As FormWindowState
        Private normalMinimumSize As Size
        Private normalMaximumSize As Size
        Private normalBorderStyle As FormBorderStyle
        Private normalMaximizeBox As Boolean
        Private normalSelectedTab As Integer
        Private normalStatusAlignment As ContentAlignment
        ''' <summary>Original DPI-scaled layout caption bounds before moving to the compact header.</summary>
        Private normalLayoutCaption As Rectangle
        ''' <summary>Original DPI-scaled selector bounds before moving to the compact header.</summary>
        Private normalLayoutSelector As Rectangle

#End Region

#Region " Event Handlers "

#Region " Form "

        ''' <summary>
        ''' Handles the Load event of the Main form.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Main_Load(sender As Object, e As EventArgs) _
        Handles MyBase.Load

            Me.Text = ApplicationTitle
            Me.Label_About_Version.Text = $"{My.Application.Info.Title} {My.Application.Info.Version.ToString(3)}"

            AddHandler Me.GroupBox_Destination.ClientSizeChanged, AddressOf Me.DestinationSizeChanged
            Me.InitializePlaylistPositionLabel()
            Me.restoringPreferences = True
            Try
                For Each hotkey As ComboBox In {Me.ComboBox_Hotkey_Play, Me.ComboBox_Hotkey_Pause, Me.ComboBox_Hotkey_Stop,
                                                Me.ComboBox_Hotkey_Previous, Me.ComboBox_Hotkey_Next, Me.ComboBox_Hotkey_AddSong}
                    hotkey.Items.AddRange(HotkeySerializer.MenuItems())
                    hotkey.SelectedItem = HotkeySerializer.NoneText
                Next
                Me.ComboBox_ControllerLayout.Items.AddRange(PlaybackChoice.Menu())
                Me.SelectPlaybackLayout(PlaybackPreferences.DefaultLayout)
                Me.Load_Settings()
                If Me.ComboBox_Theme.SelectedIndex < 0 Then Me.ComboBox_Theme.SelectedIndex = PlaybackPreferences.DefaultTheme
            Finally
                Me.restoringPreferences = False
            End Try
            Me.expandedPlaybackTop = Me.GroupBox_WACC.Top
            Me.expandedMinimumHeight = Me.MinimumSize.Height
            Me.InitializeCoverArt()
            Me.windowSticker.SnappingEnabled = Me.CheckBox_SnapWindow.Checked
            AddHandler Me.CheckBox_SnapWindow.CheckedChanged, AddressOf Me.SnapWindowChanged
            Me.InitializeSongTitleMenu()
            AddHandler Me.CheckBox_ShowDetails.CheckedChanged, AddressOf Me.ShowDetailsChanged
            AddHandler Me.TabControl1.SelectedIndexChanged, AddressOf Me.DetailsPageChanged
            AddHandler Me.TabPage_Options.SizeChanged, AddressOf Me.CenterPageContent
            AddHandler Me.TabPage_About.SizeChanged, AddressOf Me.CenterPageContent
            AddHandler Me.Resize, AddressOf Me.DetailsWindowResized
            Me.ApplyMainDetails()
            Me.Load_Directories()
            Me.Recover()

            ' Start only after the controls contain their final defaults or restored values.
            Me.MonitorTimer.Interval = CInt(Me.NumericUpDown_MonitorInterval.Value)
            Me.RecoveryTimer.Interval = CInt(Me.NumericUpDown_RecoverInterval.Value) * 1000
            Me.MonitorTimer.Start()
            Me.RecoveryTimer.Start()

            Me.ListView_Sendto.Enable_UndoRedo_Manager = True
            Me.ListView_Monitor.Enable_UndoRedo_Manager = True
            Me.Button_Sendto_Delete.Enabled = Me.ListView_Sendto.SelectedItems.Count > 0

            Me.RefreshQueueStatus(refreshQueue:=True)

        End Sub

        ''' <summary>Revalidates the destination when the form gains or loses activation.</summary>
        ''' <param name="sender">The form.</param>
        ''' <param name="e">The activation notification.</param>
        Private Sub Main_ActivationChanged(sender As Object, e As EventArgs) _
        Handles MyBase.Activated, MyBase.Deactivate
            If Me.MonitorTimer.Enabled AndAlso Not Me.Disposing AndAlso Not Me.IsDisposed Then
                Me.RefreshQueueStatus()
            End If
        End Sub

        ''' <summary>
        ''' Handles the FormClosing event of the Main control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="FormClosingEventArgs"/> instance containing the event data.</param>
        Private Sub Main_FormClosing(sender As Object, e As FormClosingEventArgs) _
        Handles MyBase.FormClosing

            ' The send thread marshals its results to this form, so the form cannot be destroyed while sending.
            If Me.isSendingFiles Then
                Me.ShowMessage("The files are being sent. Please wait until the operation finishes.", MessageBoxIcon.Warning)
                e.Cancel = True
                Return
            End If

            If Me.ListView_Monitor.Items.Count <> 0 AndAlso
               Not Me.AskYesNo("The monitor list is not empty, really want to exit?") Then
                e.Cancel = True
                Return
            End If

            ' This option now applies whether or not the monitor list is empty.
            If Me.closeWinamp AndAlso Me.winampIsRunning Then
                Me.Winamp.CloseWinamp()
            End If

            RecoveryStore.Delete(Me.recoveryFile)

        End Sub

        ''' <summary>
        ''' Handles the FormClosed event of the Main control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="FormClosedEventArgs"/> instance containing the event data.</param>
        Private Sub Main_FormClosed(sender As Object, e As FormClosedEventArgs) _
        Handles MyBase.FormClosed

            Me.MonitorTimer.Stop()
            Me.RecoveryTimer.Stop()
            Me.CloseCoverArt()
            Me.DisposeCurrentSound()
            Me.wave.Dispose()

        End Sub

#End Region

#Region " Window Modes "

        ''' <summary>Keeps this window above other windows without changing its activation state.</summary>
        '''
        ''' <param name="sender">
        ''' The sender.
        ''' </param>
        '''
        ''' <param name="e">
        ''' The e.
        ''' </param>
        Private Sub CheckBox_TopMost_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_TopMost.CheckedChanged

            Me.TopMost = Me.CheckBox_TopMost.Checked
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>Switches between the normal form and the compact monitor.</summary>
        '''
        ''' <param name="sender">
        ''' The sender.
        ''' </param>
        '''
        ''' <param name="e">
        ''' The e.
        ''' </param>
        Private Sub CompactModeButton_Click(sender As Object, e As EventArgs) _
        Handles Button_CompactMode.Click, Button_DisableCompactMode.Click

            Dim enableCompactMode As Boolean = sender Is Me.Button_CompactMode
            If enableCompactMode = Me.compactMode Then Return

            Dim wasSnappingSuspended As Boolean = Me.windowSticker.SuspendSnapping
            Me.windowSticker.SuspendSnapping = True
            Me.changingMode = True
            Try
                If enableCompactMode Then
                    Me.EnterCompactMode()
                Else
                    Me.ExitCompactMode()
                End If
            Finally
                Me.windowSticker.SuspendSnapping = wasSnappingSuspended
                Me.changingMode = False
            End Try
            If Not Me.compactMode Then Me.ApplyMainDetails()

        End Sub

        ''' <summary>Gets the stable identifier independently of the selected menu index.</summary>
        Private ReadOnly Property SelectedPlaybackLayout As PlaybackLayout
            Get
                Return DirectCast(Me.ComboBox_ControllerLayout.SelectedItem, PlaybackChoice).Id
            End Get
        End Property

        ''' <summary>Selects the menu entry with the specified persistent layout ID.</summary>
        ''' <param name="id">Playback preset identified by its stable settings value.</param>
        ''' <exception cref="ArgumentOutOfRangeException">No menu entry has the supplied ID.</exception>
        Private Sub SelectPlaybackLayout(id As PlaybackLayout)
            For Each choice As PlaybackChoice In Me.ComboBox_ControllerLayout.Items
                If choice.Id = id Then
                    Me.ComboBox_ControllerLayout.SelectedItem = choice
                    Return
                End If
            Next
            Throw New ArgumentOutOfRangeException(NameOf(id))
        End Sub

        ''' <summary>Applies the selected playback arrangement to the live controls.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ControllerLayoutChanged(sender As Object, e As EventArgs) Handles ComboBox_ControllerLayout.SelectedIndexChanged
            If Me.ComboBox_ControllerLayout.SelectedIndex < 0 Then Return
            Dim layout As PlaybackLayout = Me.SelectedPlaybackLayout
            If Me.compactMode Then
                Me.ArrangeCompactPlayback()
            Else
                Me.ArrangeController(layout)
                Me.ArrangeMonitorRows(layout)
            End If
            Me.SaveSettingsIfEnabled()
        End Sub

        ''' <summary>Creates the playlist counter label beside the shared title without touching the designer file.</summary>
        Private Sub InitializePlaylistPositionLabel()
            Me.PlaylistPositionLabel.Name = "Label_PlaylistPosition"
            Me.PlaylistPositionLabel.AccessibleName = "Current playlist position"
            Me.PlaylistPositionLabel.AutoSize = False
            Me.PlaylistPositionLabel.BackColor = Me.SongTitleLabel.BackColor
            Me.PlaylistPositionLabel.ForeColor = Me.SongTitleLabel.ForeColor
            Me.PlaylistPositionLabel.Font = New Font(Me.Label_Info_Value.Font.FontFamily, Me.Label_Info_Value.Font.Size, FontStyle.Regular)
            Me.PlaylistPositionLabel.TextAlign = ContentAlignment.MiddleLeft
            Me.PlaylistPositionLabel.TabStop = False
            Me.PlaylistPositionLabel.Text = Main.FormatPlaylistCounter(-1, -1, False)
            Me.PlaylistPositionLabel.SetBounds(Me.SongTitleLabel.Left, Me.SongTitleLabel.Top, Me.CoverScale(96), Me.Label_Info_Value.Height)
            Me.TabPage_Monitor.Controls.Add(Me.PlaylistPositionLabel)
            Me.PlaylistPositionLabel.BringToFront()
            Me.SongTitleLabel.BringToFront()
        End Sub

        ''' <summary>Formats the current and total playlist entries using en-US numeric grouping.</summary>
        ''' <param name="position">Zero-based playlist position, or -1 when unavailable.</param>
        ''' <param name="length">Playlist length, or -1 when unavailable.</param>
        ''' <param name="includeSeparator">Whether to append the title separator.</param>
        ''' <returns>The formatted playlist counter.</returns>
        Friend Shared Function FormatPlaylistCounter(position As Integer, length As Integer, includeSeparator As Boolean) As String
            Dim culture As CultureInfo = CultureInfo.GetCultureInfo("en-US")
            Dim currentText As String
            Dim totalText As String

            If length = 0 Then
                currentText = "0"
                totalText = "0"
            Else
                currentText = If(position >= 0, (position + 1).ToString("N0", culture), "—")
                totalText = If(length >= 0, length.ToString("N0", culture), "—")
            End If

            Return $"{currentText} / {totalText}{If(includeSeparator, " | ", String.Empty)}"
        End Function

        ''' <summary>Stores the latest playlist values and refreshes the active title layout.</summary>
        ''' <param name="position">Zero-based playlist position, or -1 when unavailable.</param>
        ''' <param name="length">Playlist length, or -1 when unavailable.</param>
        Private Sub SetPlaylistPosition(position As Integer, length As Integer)
            If length < -1 Then length = -1
            If length = 0 Then
                position = 0
            ElseIf position < 0 OrElse (length > 0 AndAlso position >= length) Then
                position = -1
            End If

            If position = Me.currentPlaylistPosition AndAlso length = Me.currentPlaylistLength Then Return

            Me.currentPlaylistPosition = position
            Me.currentPlaylistLength = length

            If Not Me.coverLayoutReady OrElse Me.changingMode Then Return

            If Me.compactMode Then
                Me.ArrangeCompactPlayback()
            Else
                Me.ArrangeMainCoverHeader()
            End If
        End Sub

        ''' <summary>Positions the transport buttons, sliders, and readouts for the selected layout.</summary>
        ''' <param name="layout">The playback layout to apply.</param>
        Private Sub ArrangeController(layout As PlaybackLayout)
            Dim wasBusy As Boolean = Me.trackBarBusy
            Me.trackBarBusy = True
            Try
                Main.PositionPlaybackControls(Me.GroupBox_WACC, Me.GTrackBar_TrackPosition, Me.GTrackBar_Volume,
                                              Me.Label_TrackPosition, Me.Label_Volume, layout, Me.DeviceDpi,
                                              If(Me.compactMode, Me.compactMinimumContentWidth, Me.ListView_Monitor.Width), Me.compactMode)
            Finally
                Me.trackBarBusy = wasBusy
            End Try
        End Sub

        ''' <summary>Follow the queue's anchored width when the window is resized.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub MonitorWidthChanged(sender As Object, e As EventArgs) Handles ListView_Monitor.SizeChanged
            If Me.compactMode OrElse Me.ComboBox_ControllerLayout.SelectedIndex < 0 Then Return
            Me.ArrangeMainCoverHeader()
            If PlaybackPlan.UsesFullWidth(Me.SelectedPlaybackLayout) AndAlso
               Me.ListView_Monitor.Width <> Me.GroupBox_WACC.Width Then
                Me.ArrangeController(Me.SelectedPlaybackLayout)
                Me.ArrangeMonitorRows(Me.SelectedPlaybackLayout)
            End If
        End Sub

        ''' <summary>Keeps the destination beside narrow layouts and below full-width layouts.</summary>
        ''' <param name="layout">Playback preset to apply or persist.</param>
        Private Sub ArrangeMonitorRows(layout As PlaybackLayout)
            Dim scale As Double = Me.DeviceDpi / 96.0R
            Dim gap As Integer = CInt(8 * scale)
            Dim bottom As Integer = Me.ListView_Monitor.Bottom
            Dim playback As GroupBox = Me.GroupBox_WACC
            Me.TabPage_Monitor.SuspendLayout()
            Try
                If PlaybackPlan.UsesFullWidth(layout) Then
                    Dim height As Integer = Me.GroupBox_Destination.Font.Height + Math.Max(Me.ComboBox_Sendto.Height, Me.Button_Add_Song.Height) + 3 * gap
                    Me.PlaceDestinationGroup(New Rectangle(playback.Left, playback.Bottom + gap, playback.Width, height))
                Else
                    Dim left As Integer = playback.Right + 2 * gap
                    Me.PlaceDestinationGroup(New Rectangle(left, playback.Top, Me.Button_Send.Right - left, playback.Height))
                End If
                Me.CheckBox_FileNamesOnly.Top = Me.GroupBox_Destination.Bottom + gap
                Me.Label_Queue.Top = Me.CheckBox_FileNamesOnly.Top + CInt(3 * scale)
                Dim top As Integer = Math.Max(Me.CheckBox_FileNamesOnly.Bottom, Me.Label_Queue.Bottom) + gap
                Me.ListView_Monitor.SetBounds(Me.ListView_Monitor.Left, top, Me.ListView_Monitor.Width, Math.Max(1, bottom - top))
            Finally
                Me.TabPage_Monitor.ResumeLayout(True)
            End Try
        End Sub

        ''' <summary>Fits the destination selector and add button below their shared caption.</summary>
        ''' <param name="bounds">The group bounds in its current parent.</param>
        Private Sub PlaceDestinationGroup(bounds As Rectangle)
            Me.GroupBox_Destination.Bounds = bounds
            Me.ArrangeDestinationControls()
        End Sub

        ''' <summary>Recomputes both child bounds from one client width after a resize.</summary>
        ''' <param name="sender">Destination group.</param>
        ''' <param name="e">Size change event data.</param>
        Private Sub DestinationSizeChanged(sender As Object, e As EventArgs)
            Me.ArrangeDestinationControls()
        End Sub

        ''' <summary>Reserves the button and gap before assigning the complete selector width.</summary>
        Private Sub ArrangeDestinationControls()
            Main.PositionDestinationControls(Me.GroupBox_Destination, Me.ComboBox_Sendto, Me.Button_Add_Song, Me.DeviceDpi)
        End Sub

        ''' <summary>Fits the destination row without applying a second anchor adjustment.</summary>
        ''' <param name="group">Panel containing both controls.</param>
        ''' <param name="selector">Destination selector, including its native drop-down button.</param>
        ''' <param name="addSong">Button at the right edge of the row.</param>
        ''' <param name="dpi">Current form resolution in dots per inch.</param>
        Friend Shared Sub PositionDestinationControls(group As GroupBox, selector As ComboBox, addSong As Button, dpi As Integer)
            Dim gap As Integer = CInt(8 * dpi / 96.0R)
            Dim rowHeight As Integer = Math.Max(addSong.Height, selector.Height)
            Dim captionHeight As Integer = group.Font.Height + gap
            Dim rowTop As Integer = Math.Max(captionHeight, (group.ClientSize.Height + captionHeight - rowHeight) \ 2)
            Dim buttonLeft As Integer = group.ClientSize.Width - gap - addSong.Width
            addSong.Location = New Point(buttonLeft, rowTop + (rowHeight - addSong.Height) \ 2)
            selector.SetBounds(gap, rowTop + (rowHeight - selector.Height) \ 2, Math.Max(1, buttonLeft - 2 * gap), selector.Height)
            selector.Invalidate()
        End Sub

        ''' <summary>Positions the existing input and readout controls without changing playback values.</summary>
        ''' <param name="group">The playback container.</param>
        ''' <param name="seek">The position slider.</param>
        ''' <param name="volume">The volume slider.</param>
        ''' <param name="timeLabel">The elapsed time readout.</param>
        ''' <param name="volumeLabel">The volume percentage readout.</param>
        ''' <param name="layout">The playback layout to apply.</param>
        ''' <param name="dpi">The form's current DPI.</param>
        ''' <param name="availableWidth">Width between the monitor margins.</param>
        ''' <param name="compact">Whether to fit the available compact window width.</param>
        Friend Shared Sub PositionPlaybackControls(group As GroupBox, seek As Global.gTrackBar.gTrackBar,
                                                   volume As Global.gTrackBar.gTrackBar,
                                                   timeLabel As Label, volumeLabel As Label, layout As PlaybackLayout, dpi As Integer,
                                                   Optional availableWidth As Integer = 0, Optional compact As Boolean = False)
            Dim transport As New List(Of Button)()
            For Each child As Control In group.Controls
                If TypeOf child Is Button Then transport.Add(DirectCast(child, Button))
            Next
            transport.Sort(Function(first As Button, second As Button) first.Left.CompareTo(second.Left))
            Dim sizes As Size() = transport.ConvertAll(Function(button As Button) button.Size).ToArray()
            Dim time As Size = TextRenderer.MeasureText("000:00:00", timeLabel.Font)
            Dim level As Size = TextRenderer.MeasureText("100%", volumeLabel.Font)
            Dim plan As New PlaybackPlan(layout, dpi, sizes, time, level, availableWidth, compact)
            group.SuspendLayout()
            Try
                Dim direction As Orientation = If(plan.Vertical, Orientation.Vertical, Orientation.Horizontal)
                If volume.Orientation <> direction Then volume.Orientation = direction
                seek.SliderSize = PlaybackRail.SeekThumb
                volume.SliderSize = If(plan.Vertical, PlaybackRail.VerticalVolumeThumb, PlaybackRail.VolumeThumb)
                group.Size = plan.PanelSize
                Dim x As Integer = plan.Buttons.Left
                For Each button As Button In transport
                    button.Location = New Point(x, plan.Buttons.Top)
                    x += button.Width + plan.ButtonGap
                Next
                seek.Bounds = plan.Seek
                volume.Bounds = plan.Volume
                timeLabel.TextAlign = If(layout = PlaybackLayout.Winamp OrElse layout = PlaybackLayout.WinampSeekBelow, ContentAlignment.MiddleRight, ContentAlignment.MiddleLeft)
                timeLabel.Bounds = plan.Elapsed
                volumeLabel.TextAlign = ContentAlignment.MiddleLeft
                volumeLabel.Bounds = plan.Percent
            Finally
                group.ResumeLayout(True)
            End Try
        End Sub

        ''' <summary>Persists the optional gesture without changing the current track.</summary>
        ''' <param name="sender">Advance preference check box.</param>
        ''' <param name="e">Checked state change data.</param>
        Private Sub AdvanceOnSeekEndChanged(sender As Object, e As EventArgs) Handles CheckBox_AdvanceOnSeekEnd.CheckedChanged
            Me.GTrackBar_TrackPosition.SeekWheelStep = If(Me.CheckBox_AdvanceOnSeekEnd.Checked, Me.trackBarPositionSmallChange, 0)
            Me.SaveSettingsIfEnabled()
        End Sub

        ''' <summary>Applies the window snapping preference in both window modes.</summary>
        ''' <param name="sender">The window snapping check box.</param>
        ''' <param name="e">Check state change data.</param>
        Private Sub SnapWindowChanged(sender As Object, e As EventArgs)
            Me.windowSticker.SnappingEnabled = Me.CheckBox_SnapWindow.Checked
            Me.SaveSettingsIfEnabled()
        End Sub

        ''' <summary>Applies the user's Main view preference and saves it when requested.</summary>
        ''' <param name="sender">The details check box.</param>
        ''' <param name="e">Check state notification.</param>
        Private Sub ShowDetailsChanged(sender As Object, e As EventArgs)
            Me.ApplyMainDetails()
            Me.ArrangeMainCoverHeader()
            Me.SaveSettingsIfEnabled()
        End Sub

        ''' <summary>Updates the footer and selected page within the current frame.</summary>
        ''' <param name="sender">The main tab control.</param>
        ''' <param name="e">Selection notification.</param>
        Private Sub DetailsPageChanged(sender As Object, e As EventArgs)
            If Me.changingMode OrElse Me.compactMode Then Return
            Me.CheckBox_ShowDetails.Visible = Me.TabControl1.SelectedTab Is Me.TabPage_Monitor
            If Me.TabControl1.SelectedTab Is Me.TabPage_Monitor Then
                Me.ArrangeMonitorRows(Me.SelectedPlaybackLayout)
            ElseIf Me.TabControl1.SelectedTab Is Me.TabPage_Options OrElse Me.TabControl1.SelectedTab Is Me.TabPage_About Then
                Me.CenterPageContent(Me.TabControl1.SelectedTab, EventArgs.Empty)
            End If
        End Sub

        ''' <summary>Centers the existing page controls as one block, preserving their relative positions.</summary>
        ''' <param name="sender">Options or About page.</param>
        ''' <param name="e">Page size notification.</param>
        Private Sub CenterPageContent(sender As Object, e As EventArgs)
            Dim page As TabPage = DirectCast(sender, TabPage)
            If page.Controls.Count = 0 OrElse page.ClientSize.IsEmpty Then Return
            Dim area As Rectangle = page.Controls(0).Bounds
            For Each item As Control In page.Controls
                area = Rectangle.Union(area, item.Bounds)
            Next
            Dim dx As Integer = (page.ClientSize.Width - area.Width) \ 2 - area.Left
            Dim dy As Integer = (page.ClientSize.Height - area.Height) \ 2 - area.Top
            If dx = 0 AndAlso dy = 0 Then Return
            page.SuspendLayout()
            Try
                For Each item As Control In page.Controls
                    item.Location = New Point(item.Left + dx, item.Top + dy)
                Next
            Finally
                page.ResumeLayout(False)
            End Try
        End Sub

        ''' <summary>Reflows compact controls after restoration or horizontal resizing, or reconciles restored Main details.</summary>
        ''' <param name="sender">The application window.</param>
        ''' <param name="e">Resize notification.</param>
        Private Sub DetailsWindowResized(sender As Object, e As EventArgs)
            If Me.sizingDetails OrElse Me.changingMode OrElse Me.arrangingCompactPlayback OrElse
               Not Me.IsHandleCreated OrElse Not Me.coverLayoutReady Then Return
            If Me.compactMode Then
                If Me.WindowState <> FormWindowState.Normal Then
                    Me.compactLayoutPending = True
                    Return
                End If
                If Me.compactLayoutPending Then
                    ' Preserve the last normal content width rather than reading the minimized bounds.
                    Me.ArrangeCompactPlayback()
                    Return
                End If
                Dim margin As Integer = Math.Max(6, Me.CoverScale(10))
                Dim width As Integer = Math.Max(Me.MinimumCompactMetadataWidth(), Me.ClientSize.Width - 2 * margin)
                If width <> Me.compactContentWidth Then
                    Me.compactContentWidth = width
                    Me.ArrangeCompactPlayback(arrangePlaybackControls:=False)
                End If
                Return
            End If
            If Me.WindowState <> FormWindowState.Normal Then Return
            Dim offset As Integer = If(Me.CheckBox_ShowDetails.Checked, 0,
                                       Math.Max(0, Me.expandedPlaybackTop - Me.CoverDetailsFirstRow()))
            If offset <> Me.appliedDetailsOffset Then Me.BeginInvoke(New MethodInvoker(AddressOf Me.ApplyMainDetails))
        End Sub

        ''' <summary>Moves playback to the first detail row and preserves the queue and user resizing.</summary>
        Private Sub ApplyMainDetails()
            If Me.compactMode OrElse Me.changingMode OrElse Me.sizingDetails OrElse Me.IsDisposed OrElse Me.Disposing Then Return
            Dim onMain As Boolean = Me.TabControl1.SelectedTab Is Me.TabPage_Monitor
            Dim show As Boolean = Me.CheckBox_ShowDetails.Checked
            Dim plan As New MainDetailsPlan(Not show, Me.expandedPlaybackTop, Me.CoverDetailsFirstRow(),
                                            Me.Height, Me.removedHeight, Me.expandedMinimumHeight)
            Me.sizingDetails = True
            Try
                Me.CheckBox_ShowDetails.Visible = onMain
                For Each item As Control In {DirectCast(Me.Label_File, Control), Me.TextBox_File, Me.Label_Dir,
                                             Me.TextBox_Dir}
                    item.Visible = show
                Next
                Me.Label_Info_Value.Visible = True
                If Me.WindowState = FormWindowState.Normal AndAlso plan.Offset <> Me.appliedDetailsOffset Then
                    Dim fullHeight As Integer = Me.Height + Me.removedHeight
                    Dim chrome As Integer = Me.Height - Me.TabControl1.DisplayRectangle.Height
                    Dim optionsHeight As Integer = Me.CheckBox_Save_Options.Bottom - Me.GroupBox_OptionsMonitor.Top
                    Dim minimum As Integer = Math.Max(plan.MinimumHeight, chrome + optionsHeight + CInt(16 * Me.DeviceDpi / 96.0R))
                    Me.MinimumSize = New Size(Me.MinimumSize.Width, minimum)
                    Me.Height = Math.Max(minimum, plan.Height)
                    Me.removedHeight = fullHeight - Me.Height
                    Me.appliedDetailsOffset = plan.Offset
                End If
                Me.ArrangeMainCoverHeader()
                Me.GroupBox_WACC.Top = plan.PlaybackTop
                If onMain Then
                    Me.ArrangeMonitorRows(Me.SelectedPlaybackLayout)
                End If
            Finally
                Me.sizingDetails = False
            End Try
        End Sub

        ''' <summary>Changes only the text drawn in the queue's source column.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub FileNamesOnlyChanged(sender As Object, e As EventArgs) Handles CheckBox_FileNamesOnly.CheckedChanged
            Me.ListView_Monitor.FileNamesOnly = Me.CheckBox_FileNamesOnly.Checked
            Me.SaveSettingsIfEnabled()
        End Sub

        ''' <summary>Moves the live playback and send controls into a horizontally resizable monitor.</summary>
        Private Sub EnterCompactMode()

            Me.normalWindowState = Me.WindowState
            Me.normalWindowBounds = If(Me.WindowState = FormWindowState.Normal, Me.Bounds, Me.RestoreBounds)
            Me.normalMinimumSize = Me.MinimumSize
            Me.normalMaximumSize = Me.MaximumSize
            Me.normalBorderStyle = Me.FormBorderStyle
            Me.normalMaximizeBox = Me.MaximizeBox
            Me.normalSelectedTab = Me.TabControl1.SelectedIndex
            Me.normalStatusAlignment = Me.Label_Status.TextAlign
            Me.normalLayoutCaption = Me.Label_ControllerLayout.Bounds
            Me.normalLayoutSelector = Me.ComboBox_ControllerLayout.Bounds

            ' Capture the normal layout at the restored size, even when entering from a maximized window or another tab.
            Me.WindowState = FormWindowState.Normal
            Me.TabControl1.SelectedTab = Me.TabPage_Monitor
            Me.PerformLayout()
            Me.TabPage_Monitor.PerformLayout()

            Dim controls As Control() = {Me.playlistHeaderIcon, Me.PlaylistPositionLabel, Me.audioHeaderIcon, Me.Label_Info_Value,
                                         Me.SongTitleLabel, Me.PictureBox_CoverArt, Me.GroupBox_WACC,
                                         Me.Label_Status, Me.Button_Undo_Monitor, Me.Button_Redo_Monitor,
                                         Me.Button_Send, Me.GroupBox_Destination}
            Me.normalMonitorLayout.Clear()
            For Each item As Control In controls
                Me.normalMonitorLayout.Add(New MonitorControlLayout(item))
            Next
            Me.normalMonitorLayout.Sort(Function(left As MonitorControlLayout, right As MonitorControlLayout) left.ChildIndex.CompareTo(right.ChildIndex))

            Dim selectedLayout As PlaybackLayout = Me.SelectedPlaybackLayout
            Select Case selectedLayout
                Case PlaybackLayout.WideSeekAbove
                    selectedLayout = PlaybackLayout.HorizontalMixer
                Case PlaybackLayout.WideSeekBelow
                    selectedLayout = PlaybackLayout.SeekBelow
                Case PlaybackLayout.WideStrip, PlaybackLayout.CenterTransport
                    selectedLayout = PlaybackLayout.CloseControls
            End Select
            Me.ArrangeController(selectedLayout)
            Dim normalTabsBounds As Rectangle = Me.TabControl1.Bounds
            Dim margin As Integer = Math.Max(6, CInt(10.0R * Me.DeviceDpi / 96.0R))
            ' Preserve exactly the content width used by the original fixed compact window.
            Me.compactMinimumContentWidth = Me.GroupBox_WACC.Width
            Dim contentWidth As Integer = Math.Max(Me.compactMinimumContentWidth,
                                                   If(Me.compactContentWidth > 0, Me.compactContentWidth, Me.GroupBox_WACC.Width))
            Me.compactContentWidth = contentWidth
            Me.SuspendLayout()
            Me.TabPage_Monitor.SuspendLayout()
            Me.Panel_Compact.SuspendLayout()
            Me.Panel_WindowOptions.SuspendLayout()
            Try
                Me.compactMode = True

                ' Freeze the hidden tab host at its normal size so anchored controls are not compressed.
                Me.TabControl1.Visible = False
                Me.TabControl1.Dock = DockStyle.None
                Me.TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Left
                Me.TabControl1.Bounds = normalTabsBounds

                For Each item As MonitorControlLayout In Me.normalMonitorLayout
                    item.Control.Anchor = AnchorStyles.Top Or AnchorStyles.Left
                    Me.Panel_Compact.Controls.Add(item.Control)
                Next

                Me.SongTitleLabel.TabIndex = 0
                Me.ArrangeCompactCoverHeader(margin, contentWidth)
                Me.GroupBox_WACC.TabIndex = 1
                Me.GroupBox_Destination.TabIndex = 2
                Me.Button_Undo_Monitor.TabIndex = 3
                Me.Button_Redo_Monitor.TabIndex = 4
                Me.Button_Send.TabIndex = 5
                Me.Label_Status.TextAlign = ContentAlignment.MiddleLeft

                Me.Panel_WindowOptions.Dock = DockStyle.Top
                Me.Button_CompactMode.Visible = False
                Me.CheckBox_ShowDetails.Visible = False
                Me.Label_Theme.Visible = False
                Me.ComboBox_Theme.Visible = False
                Me.Button_DisableCompactMode.TabIndex = 4
                Me.Button_DisableCompactMode.Visible = True
                Me.Panel_Compact.Visible = True

                Me.MinimumSize = Size.Empty
                Me.MaximumSize = Size.Empty
                Me.MaximizeBox = False
                Me.FormBorderStyle = FormBorderStyle.Sizable
                Me.ArrangeCompactPlayback()

                ' Keep the entire compact window on the monitor that contained the normal window.
                Dim workingArea As Rectangle = Screen.FromRectangle(Me.normalWindowBounds).WorkingArea
                Me.Location = New Point(Math.Max(workingArea.Left, Math.Min(Me.normalWindowBounds.Left, workingArea.Right - Me.Width)),
                                        Math.Max(workingArea.Top, Math.Min(Me.normalWindowBounds.Top, workingArea.Bottom - Me.Height)))

            Finally
                Me.Panel_WindowOptions.ResumeLayout(True)
                Me.Panel_Compact.ResumeLayout(True)
                Me.TabPage_Monitor.ResumeLayout(True)
                Me.ResumeLayout(True)
            End Try

            Me.SongTitleLabel.ResetForWindowMode()
            Me.Button_DisableCompactMode.Select()

        End Sub

        ''' <summary>Repositions the compact header within the current client width.</summary>
        ''' <param name="clientWidth">Full compact client width in pixels.</param>
        ''' <param name="margin">Outer horizontal margin in client pixels.</param>
        Private Sub ArrangeCompactWindowHeader(clientWidth As Integer, margin As Integer)
            Dim spacing As Integer = Me.CoverScale(4)
            Me.Button_DisableCompactMode.Left = clientWidth - margin - Me.Button_DisableCompactMode.Width
            Dim captionWidth As Integer = Me.Label_ControllerLayout.GetPreferredSize(Size.Empty).Width
            Dim header As New CompactLayoutHeader(Me.CheckBox_TopMost.Right, Me.Button_DisableCompactMode.Left,
                                                  captionWidth, spacing, Me.CoverScale(126))
            Me.Label_ControllerLayout.Left = header.CaptionLeft
            Me.Label_ControllerLayout.Width = captionWidth
            Me.ComboBox_ControllerLayout.Left = header.SelectorLeft
            Me.ComboBox_ControllerLayout.Width = header.SelectorWidth
        End Sub

        ''' <summary>Reflows the compact header and group borders, deferring layout while the window is not normal.</summary>
        ''' <param name="arrangePlaybackControls">Whether to apply a playback preset; false for width-only resizing unless a layout is pending.</param>
        Private Sub ArrangeCompactPlayback(Optional arrangePlaybackControls As Boolean = True)
            If Me.arrangingCompactPlayback Then Return
            If Me.WindowState <> FormWindowState.Normal Then
                Me.compactLayoutPending = True
                Return
            End If
            Dim gap As Integer = CInt(8 * Me.DeviceDpi / 96.0R)
            Dim margin As Integer = Math.Max(6, Me.CoverScale(10))
            Dim minimumContentWidth As Integer = Me.MinimumCompactMetadataWidth()
            Dim contentWidth As Integer = Math.Max(minimumContentWidth, Me.compactContentWidth)
            Me.compactContentWidth = contentWidth
            Dim clientWidth As Integer = contentWidth + 2 * margin
            Me.arrangingCompactPlayback = True
            Me.Panel_Compact.SuspendLayout()
            Me.Panel_WindowOptions.SuspendLayout()
            Try
                Me.ArrangeCompactWindowHeader(clientWidth, margin)
                Me.ArrangeCompactCoverHeader(margin, contentWidth)
                If arrangePlaybackControls OrElse Me.compactLayoutPending Then Me.ArrangeController(Me.SelectedPlaybackLayout)
                Me.GroupBox_WACC.Width = contentWidth
                Dim rowHeight As Integer = Math.Max(Me.ComboBox_Sendto.Height, Me.Button_Add_Song.Height)
                Dim groupHeight As Integer = Me.GroupBox_Destination.Font.Height + rowHeight + 3 * gap
                Me.PlaceDestinationGroup(New Rectangle(margin, Me.GroupBox_WACC.Bottom + gap, contentWidth, groupHeight))
                Dim buttonLeft As Integer = Me.GroupBox_Destination.Left + Me.Button_Add_Song.Left
                Dim y As Integer = Me.GroupBox_Destination.Bottom + gap
                Dim statusHeight As Integer = Math.Max(Me.Button_Send.Height, Me.Label_Status.Font.Height * 2 + gap)
                Dim redoLeft As Integer = buttonLeft - gap - Me.Button_Redo_Monitor.Width
                Dim undoLeft As Integer = redoLeft - gap - Me.Button_Undo_Monitor.Width
                Me.Button_Undo_Monitor.Location = New Point(undoLeft, y + (Me.Button_Send.Height - Me.Button_Undo_Monitor.Height) \ 2)
                Me.Button_Redo_Monitor.Location = New Point(redoLeft, y + (Me.Button_Send.Height - Me.Button_Redo_Monitor.Height) \ 2)
                Me.Label_Status.SetBounds(margin, y, undoLeft - margin - gap, statusHeight)
                Me.Button_Send.SetBounds(buttonLeft, y, Me.Button_Add_Song.Width, Me.Button_Send.Height)
                Dim clientSize As New Size(clientWidth, Me.Panel_WindowOptions.Height + y + statusHeight + margin)
                Dim minimumWidth As Integer = Me.SizeFromClientSize(New Size(minimumContentWidth + 2 * margin, 0)).Width
                Dim requiredHeight As Integer = Me.SizeFromClientSize(clientSize).Height
                If Me.ClientSize <> clientSize OrElse Me.MinimumSize.Height <> requiredHeight OrElse
                   Me.MinimumSize.Width <> minimumWidth OrElse Me.MaximumSize.Height <> requiredHeight Then
                    ' Release the previous fixed height before switching to a layout with a different height.
                    Me.MaximumSize = Size.Empty
                    Me.MinimumSize = New Size(minimumWidth, 0)
                    Me.ClientSize = clientSize
                    Me.MinimumSize = New Size(minimumWidth, requiredHeight)
                    Me.MaximumSize = New Size(Math.Max(Me.Width, SystemInformation.MaxWindowTrackSize.Width), requiredHeight)
                End If
                Me.compactLayoutPending = False
            Finally
                Me.Panel_WindowOptions.ResumeLayout(True)
                Me.Panel_Compact.ResumeLayout(True)
                Me.arrangingCompactPlayback = False
            End Try
        End Sub

        ''' <summary>Restores the original window, tab selection, and monitor control layout.</summary>
        Private Sub ExitCompactMode()

            Me.SuspendLayout()
            Me.TabPage_Monitor.SuspendLayout()
            Me.Panel_Compact.SuspendLayout()
            Me.Panel_WindowOptions.SuspendLayout()
            Try
                Me.Panel_Compact.Visible = False
                Me.Panel_WindowOptions.Dock = DockStyle.Bottom
                Me.Button_DisableCompactMode.Visible = False
                Me.Button_CompactMode.Visible = True
                Me.Label_ControllerLayout.Bounds = Me.normalLayoutCaption
                Me.ComboBox_ControllerLayout.Bounds = Me.normalLayoutSelector
                Me.Label_Theme.Visible = True
                Me.ComboBox_Theme.Visible = True

                ' Remove compact height constraints before restoring the normal frame and its bounds.
                Me.MaximumSize = Size.Empty
                Me.MinimumSize = Size.Empty
                Me.FormBorderStyle = Me.normalBorderStyle
                Me.MaximizeBox = Me.normalMaximizeBox
                Me.MinimumSize = Me.normalMinimumSize
                Me.MaximumSize = Me.normalMaximumSize
                Me.Bounds = Me.normalWindowBounds

                ' Restore the controls before restoring the docked tab layout and selected page.
                For Each item As MonitorControlLayout In Me.normalMonitorLayout
                    Me.TabPage_Monitor.Controls.Add(item.Control)
                    item.Control.Bounds = item.Bounds
                    item.Control.TabIndex = item.TabIndex
                    item.Control.Anchor = item.Anchor
                Next
                For Each item As MonitorControlLayout In Me.normalMonitorLayout
                    Me.TabPage_Monitor.Controls.SetChildIndex(item.Control, item.ChildIndex)
                Next
                Me.Label_Info_Value.Visible = True
                Me.Label_Status.TextAlign = Me.normalStatusAlignment
                Me.normalMonitorLayout.Clear()
                Me.compactMode = False
                Me.compactLayoutPending = False
                Me.ArrangeController(Me.SelectedPlaybackLayout)
                Me.ArrangeMonitorRows(Me.SelectedPlaybackLayout)

                Me.TabControl1.Dock = DockStyle.Fill
                Me.TabControl1.Visible = True
                Me.TabControl1.SelectedIndex = Me.normalSelectedTab

            Finally
                Me.Panel_WindowOptions.ResumeLayout(True)
                Me.Panel_Compact.ResumeLayout(True)
                Me.TabPage_Monitor.ResumeLayout(True)
                Me.ResumeLayout(True)
            End Try

            Me.WindowState = Me.normalWindowState
            Me.SongTitleLabel.ResetForWindowMode()
            Me.Button_CompactMode.Select()

        End Sub

#End Region

#Region " Monitor Page "

        ''' <summary>Adds the Explorer command to the title control shared by both window modes.</summary>
        Private Sub InitializeSongTitleMenu()
            Dim titleMenu As New ContextMenuStrip(Me.components) With {
                .Renderer = New Appearance.GrayMenuRenderer(),
                .ShowImageMargin = True
            }
            Dim showInExplorer As New ToolStripMenuItem("Show in File Explorer", My.Resources.Explorer_24x24)

            AddHandler titleMenu.Opening,
                Sub(sender As Object, e As CancelEventArgs)
                    ' Capture the file that belonged to the title when the menu opened.
                    Dim hasLocalTrack As Boolean = Me.winampIsRunning AndAlso Me.winampFileIsLocal
                    showInExplorer.Tag = If(hasLocalTrack, Me.winampFile, Nothing)
                    showInExplorer.Enabled = hasLocalTrack
                End Sub
            AddHandler showInExplorer.Click,
                Sub(sender As Object, e As EventArgs)
                    Dim filePath As String = TryCast(showInExplorer.Tag, String)
                    If filePath IsNot Nothing Then Me.Open_In_Explorer(filePath)
                End Sub

            titleMenu.Items.Add(showInExplorer)
            Me.SongTitleLabel.ContextMenuStrip = titleMenu
        End Sub

        ''' <summary>Captures the confirmed destination before the drop-down list previews other items.</summary>
        ''' <param name="sender">The destination combo box.</param>
        ''' <param name="e">The opening notification.</param>
        Private Sub DestinationDropDown(sender As Object, e As EventArgs) Handles ComboBox_Sendto.DropDown
            Me.destinationSelection.BeginPreview(Me.ComboBox_Sendto.Text)
        End Sub

        ''' <summary>Records the user's explicit selection inside the drop-down list.</summary>
        ''' <param name="sender">The destination combo box.</param>
        ''' <param name="e">The selection commitment notification.</param>
        Private Sub DestinationSelectionCommitted(sender As Object, e As EventArgs) Handles ComboBox_Sendto.SelectionChangeCommitted
            Me.destinationSelection.Accept()
        End Sub

        ''' <summary>Refreshes closed-list changes, including mouse wheel and keyboard navigation.</summary>
        ''' <param name="sender">The destination combo box.</param>
        ''' <param name="e">The selection change notification.</param>
        Private Sub ComboBox_Sendto_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox_Sendto.SelectedIndexChanged

            If Not Me.destinationSelection.IsTracking Then Me.RefreshQueueStatus()

        End Sub

        ''' <summary>Waits for the native selection and close notifications to finish in either order.</summary>
        ''' <param name="sender">The destination combo box.</param>
        ''' <param name="e">The closing notification.</param>
        Private Sub DestinationDropDownClosed(sender As Object, e As EventArgs) Handles ComboBox_Sendto.DropDownClosed
            If Me.IsHandleCreated AndAlso Not Me.Disposing AndAlso Not Me.IsDisposed Then
                Me.BeginInvoke(New MethodInvoker(AddressOf Me.FinishDestinationSelection))
            End If
        End Sub

        ''' <summary>Publishes the confirmed selection or restores the previous one after cancellation.</summary>
        Private Sub FinishDestinationSelection()
            If Me.Disposing OrElse Me.IsDisposed OrElse Me.ComboBox_Sendto.DroppedDown OrElse
               Not Me.destinationSelection.IsTracking Then Return

            Dim currentDestination As String = Me.ComboBox_Sendto.Text
            Dim destination As String = Me.destinationSelection.Complete(currentDestination)
            If Not String.Equals(destination, currentDestination, StringComparison.Ordinal) Then
                Me.ComboBox_Sendto.SelectedIndex = If(destination.Length = 0, -1, Me.ComboBox_Sendto.FindStringExact(destination))
            End If
            Me.RefreshQueueStatus()
        End Sub

        ''' <summary>Gets the confirmed destination without treating a highlighted item as a selection.</summary>
        ''' <returns>The destination text for queue status and operations.</returns>
        Private Function GetConfirmedDestinationText() As String
            Return Me.destinationSelection.GetText(Me.ComboBox_Sendto.Text)
        End Function

        ''' <summary>
        ''' Handles the MouseEnter and MouseMove events of controls that take the focus when hovered.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub FocusOnHover(sender As Object, e As EventArgs) _
        Handles ComboBox_Sendto.MouseEnter,
                ComboBox_Sendto.MouseMove,
                ListView_Monitor.MouseEnter,
                ListView_Monitor.MouseMove,
                GTrackBar_Volume.MouseEnter,
                GTrackBar_Volume.MouseMove,
                GTrackBar_TrackPosition.MouseEnter,
                GTrackBar_TrackPosition.MouseMove

            Dim target As Control = DirectCast(sender, Control)
            If Not target.ContainsFocus AndAlso target.CanFocus Then target.Focus()

        End Sub

        ''' <summary>Revalidates the destination once when the pointer enters Add song.</summary>
        ''' <param name="sender">The button or its destination group.</param>
        ''' <param name="e">The mouse notification.</param>
        Private Sub AddSongPointerChanged(sender As Object, e As EventArgs) _
        Handles Button_Add_Song.MouseEnter, Button_Add_Song.MouseLeave,
                GroupBox_Destination.MouseMove, GroupBox_Destination.MouseLeave,
                ComboBox_Sendto.MouseEnter
            Dim hovered As Boolean = Me.Button_Add_Song.Visible AndAlso
                Me.Button_Add_Song.RectangleToScreen(Me.Button_Add_Song.ClientRectangle).Contains(Cursor.Position)
            If hovered = Me.addSongHovered Then Return
            Me.addSongHovered = hovered
            If hovered Then Me.RefreshQueueStatus()
        End Sub

        ''' <summary>
        ''' Queues the current song only when the selected destination remains available.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The source event data.</param>
        Private Sub Button_Add_Song_Click(sender As Object, e As EventArgs) _
        Handles Button_Add_Song.Click

            Me.TryQueueCurrentSong()

        End Sub

        ''' <summary>Revalidates the selected destination before queuing the current song.</summary>
        ''' <returns>True when the song was added; otherwise, false.</returns>
        Private Function TryQueueCurrentSong() As Boolean
            Me.RefreshQueueStatus()
            If Not Me.Button_Add_Song.Enabled Then Return False
            Dim destination As String = Me.GetConfirmedDestinationText()

            ' The path is stored as is: ListView items do not interpret '&' as a mnemonic, so it must not be escaped.
            Me.ListView_Monitor.AddItem(Main.CreateMonitorItem(Me.ListView_Monitor.Items.Count + 1, Me.winampFile, destination))

            If Me.playSoundSuccess Then
                Me.Play_Sound(My.Resources.Success)
            End If

            If Me.reFocusWinamp Then
                Me.App_Activate("winamp.exe")
            End If
            Return True

        End Function

        ''' <summary>
        ''' Handles the Click event of the Button_Send control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        '''
        ''' <exception cref="InvalidOperationException">Another send operation is in progress.</exception>
        Private Sub Button_Send_Click(sender As Object, e As EventArgs) _
        Handles Button_Send.Click

            If Me.isSendingFiles Then
                Throw New InvalidOperationException("A send operation is already in progress.")
            End If

            Me.ListView_Monitor.Enable_UndoRedo_Manager = False
            Me.ListView_Monitor.ClearUndoRedoHistory()

            Me.Disable_Controls({Me.GroupBox_WACC, Me.Button_Add_Song, Me.Button_Send, Me.Button_Undo_Monitor, Me.Button_Redo_Monitor})

            Me.ListView_Monitor.ListViewItemSorter = New SortListView(0, SortOrder.Ascending)
            Me.ListView_Monitor.Sort()
            If Me.ListView_Monitor.Items.Count <> 0 Then
                Me.ListView_Monitor.EnsureVisible(0)
            End If

            ' The jobs are prepared on the UI thread: the send thread never touches the controls directly.
            Me.requestedCopies = Me.ListView_Monitor.Items.Count
            Me.completedCopies = 0
            Dim jobs As List(Of SendJob) = Me.CreateSendJobs()

            Me.isSendingFiles = True

            If jobs.Count = 0 Then
                Me.OnSendCompleted()
                Return
            End If

            TaskbarHelper.CurrentValue = 0
            TaskbarHelper.MaximumValue = jobs.Count
            TaskbarHelper.Status = TaskbarProgressBarState.Normal

            ' The UI thread is no longer blocked by a busy-wait loop (While ... Application.DoEvents()).
            Me.threadSend = New Thread(AddressOf Me.Sendfiles) With {.IsBackground = True, .Name = "SendFiles"}
            Me.threadSend.Start(jobs)

        End Sub

        ''' <summary>
        ''' Handles the KeyDown event of the GTrackBar controls.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        Private Sub GTrackBars_KeyDown(sender As Object, e As KeyEventArgs) _
        Handles GTrackBar_Volume.KeyDown,
                GTrackBar_TrackPosition.KeyDown

            Dim trackBar As gTrackBar.gTrackBar = DirectCast(sender, gTrackBar.gTrackBar)
            trackBar.ChangeSmall = 0
            trackBar.ChangeLarge = 0

            Select Case e.KeyCode
                Case Keys.Left, Keys.Right, Keys.Up, Keys.Down
                    Me.MakeScroll_TrackBar(trackBar, e.KeyCode)
            End Select

        End Sub

        ''' <summary>
        ''' Handles the KeyUp event of the GTrackBar controls.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="KeyEventArgs"/> instance containing the event data.</param>
        Private Sub GTrackBars_KeyUp(sender As Object, e As KeyEventArgs) _
        Handles GTrackBar_Volume.KeyUp,
                GTrackBar_TrackPosition.KeyUp

            Dim trackBar As gTrackBar.gTrackBar = DirectCast(sender, gTrackBar.gTrackBar)

            If trackBar Is Me.GTrackBar_Volume Then
                trackBar.ChangeSmall = Me.trackBarVolumeSmallChange
                trackBar.ChangeLarge = Me.trackBarVolumeLargeChange
            Else
                trackBar.ChangeSmall = Me.trackBarPositionSmallChange
                trackBar.ChangeLarge = Me.trackBarPositionLargeChange
            End If

        End Sub

        ''' <summary>
        ''' Handles the TextChanged and SizeChanged event of the TextBox controls.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub TextBoxes_TextChanged(sender As Object, e As EventArgs) _
        Handles TextBox_File.TextChanged,
                TextBox_File.SizeChanged,
                TextBox_Sendto_Description.SizeChanged,
                TextBox_Sendto_Directory.SizeChanged

            ' Keep the end of editable paths visible.
            Dim textBox As TextBox = DirectCast(sender, TextBox)
            textBox.Select(textBox.TextLength, 0)

        End Sub

        ''' <summary>
        ''' Handles the MouseClick and MouseDoubleClick event of the TextBox controls.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="MouseEventArgs"/> instance containing the event data.</param>
        Private Sub TextBoxes_MouseClick(sender As Object, e As MouseEventArgs) _
        Handles TextBox_File.MouseClick,
                TextBox_File.MouseDoubleClick,
                TextBox_Sendto_Description.MouseClick,
                TextBox_Sendto_Description.MouseDoubleClick,
                TextBox_Sendto_Directory.MouseClick,
                TextBox_Sendto_Directory.MouseDoubleClick,
                TextBox_Dir.MouseClick,
                TextBox_Dir.MouseDoubleClick

            Dim textBox As TextBox = DirectCast(sender, TextBox)
            TripleClick.ClickTimer_Click(textBox.Name, e.Button, e.Location)

            If TripleClick.ClickCount = 3 Then ' Triple Click to select all text.
                textBox.SelectAll()
            End If

        End Sub

        ''' <summary>
        ''' Handles the ItemAdded event of the ListView_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ListView_Elektro.ItemAddedEventArgs"/> instance containing the event data.</param>
        Private Sub ListView_Monitor_ItemAdded(sender As Object, e As ListView_Elektro.ItemAddedEventArgs) _
        Handles ListView_Monitor.ItemAdded

            If Not Me.isSendingFiles Then
                Me.Enable_Controls({Me.Button_Send})
            End If

            Me.ListView_Monitor.EnsureVisible(Me.ListView_Monitor.Items.Count - 1)
            Me.RefreshQueueStatus(checkDestination:=False, refreshQueue:=True)

        End Sub

        ''' <summary>
        ''' Handles the ItemRemoved event of the ListView_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ListView_Elektro.ItemRemovedEventArgs"/> instance containing the event data.</param>
        Private Sub ListView_Monitor_ItemRemoved(sender As Object, e As ListView_Elektro.ItemRemovedEventArgs) _
        Handles ListView_Monitor.ItemRemoved

            If Me.isSendingFiles Then
                Me.RefreshQueueStatus(checkDestination:=False, refreshQueue:=True)
                Return ' The send button state is restored when the operation finishes.
            End If

            If Me.ListView_Monitor.Items.Count = 0 Then
                Me.Disable_Controls({Me.Button_Send})
            Else
                Me.Enable_Controls({Me.Button_Send})
            End If

            Me.RefreshQueueStatus(checkDestination:=False, refreshQueue:=True)

        End Sub

        ''' <summary>
        ''' Handles the KeyPress event of the ComboBox_Sendto control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="KeyPressEventArgs"/> instance containing the event data.</param>
        Private Sub ComboBox_Sendto_KeyPress(sender As Object, e As KeyPressEventArgs) _
        Handles ComboBox_Sendto.KeyPress

            ' Hotkey characters must not change the selected item (the combo box selects items by their first letter).
            If HotkeySerializer.MatchesAny(e.KeyChar, Me.GetAssignedHotkeys()) Then
                e.Handled = True
            End If

        End Sub

        ''' <summary>
        ''' Handles the DragEnter event of the ListView_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="DragEventArgs"/> instance containing the event data.</param>
        Private Sub ListView_Monitor_DragEnter(sender As Object, e As DragEventArgs) _
        Handles ListView_Monitor.DragEnter

            e.Effect = If(Not Me.isSendingFiles AndAlso
                          Me.GetConfirmedDestinationText().Length <> 0 AndAlso
                          e.Data.GetDataPresent(DataFormats.FileDrop),
                          DragDropEffects.Copy, DragDropEffects.None)

        End Sub

        ''' <summary>
        ''' Handles the DragDrop event of the ListView_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="DragEventArgs"/> instance containing the event data.</param>
        '''
        ''' <exception cref="InvalidOperationException">No destination directory is selected.</exception>
        Private Sub ListView_Monitor_DragDrop(sender As Object, e As DragEventArgs) _
        Handles ListView_Monitor.DragDrop

            If Not e.Data.GetDataPresent(DataFormats.FileDrop) Then
                Return
            End If

            Dim destination As String = Me.GetConfirmedDestinationText()
            If destination.Length = 0 Then
                Throw New InvalidOperationException("No destination directory is selected.")
            End If

            Dim droppedFiles As String() = DirectCast(e.Data.GetData(DataFormats.FileDrop), String())
            Dim addedCount As Integer = 0

            For Each droppedFile As String In droppedFiles
                ' File names without extension (or with an upper-case extension) no longer crash or get rejected.
                If File.Exists(droppedFile) AndAlso
                   AudioFileFilter.IsSupportedAudioFile(droppedFile) AndAlso
                   Not Me.IsSongQueued(droppedFile, destination) Then

                    Me.ListView_Monitor.AddItem(Main.CreateMonitorItem(Me.ListView_Monitor.Items.Count + 1, droppedFile, destination))
                    addedCount += 1

                End If
            Next

            If addedCount <> 0 AndAlso Me.playSoundSuccess Then
                Me.Play_Sound(My.Resources.Success)
            End If

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Undo_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Undo_Monitor_Click(sender As Object, e As EventArgs) _
        Handles Button_Undo_Monitor.Click

            Me.ListView_Monitor.Undo()

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Redo_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Redo_Monitor_Click(sender As Object, e As EventArgs) _
        Handles Button_Redo_Monitor.Click

            Me.ListView_Monitor.Redo()

        End Sub

        ''' <summary>
        ''' Handles the StackSizeChanged event of the Monitor_UndoRedo control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ListView_Elektro.StackSizeChangedEventArgs"/> instance containing the event data.</param>
        Private Sub Monitor_UndoRedo_StackSizeChanged(sender As Object, e As ListView_Elektro.StackSizeChangedEventArgs) _
        Handles ListView_Monitor.UndoRedo_StackSizeChanged

            Me.Button_Undo_Monitor.Enabled = Not Me.isSendingFiles AndAlso Not e.UndoStackIsEmpty
            Me.Button_Redo_Monitor.Enabled = Not Me.isSendingFiles AndAlso Not e.RedoStackIsEmpty

        End Sub

        ''' <summary>
        ''' Handles the Tick event of the Recovery_Timer control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Recovery_Timer_Tick(sender As Object, e As EventArgs) _
        Handles RecoveryTimer.Tick

            ' The backup also runs when the list is empty, so an outdated recovery file
            ' (with songs that were already sent or deleted) is removed.
            If Not Me.isSendingFiles Then
                Me.Backup()
            End If

        End Sub

        ''' <summary>
        ''' Handles the Tick event of the Monitor_Timer control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Monitor_Timer_Tick(sender As Object, e As EventArgs) _
        Handles MonitorTimer.Tick

            ' Attach() only binds to a running instance: the former Bind() relaunched Winamp every time the user closed it.
            If Not Me.winampIsRunning Then
                Me.lastPlaybackState = clsWACC.cPlayback.Playback_State.Unknown
                Me.winampFile = String.Empty
                Me.winampTitle = String.Empty
                Me.winampFileIsLocal = False
                Me.trackLengthSeconds = -1
                Me.queuedDestinations.Clear()
                Me.destinationFileExists = False
                Me.winampIsRunning = Me.Winamp.Attach()
            End If

            If Not Me.winampIsRunning Then
                Me.ShowWinampNotRunning()
                Return
            End If

            Try
                Me.RefreshWinampState()
                Me.PollCoverArt()

            Catch ex As InvalidOperationException When Not WinampInfo.IsRunning()
                ' Winamp was closed while its state was being read.
                Me.winampIsRunning = False
                Me.ShowWinampNotRunning()

            Catch ex As Win32Exception When Not WinampInfo.IsRunning()
                ' Winamp was closed while its memory was being read.
                Me.winampIsRunning = False
                Me.ShowWinampNotRunning()

            End Try

        End Sub

#Region " Winamp Controller "

        ''' <summary>
        ''' Handles the Click event of the Button_Wacc_Play control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Wacc_Play_Click(sender As Object, e As EventArgs) _
        Handles Button_WACC_Play.Click

            Select Case Me.Winamp.Playback.PlaybackState

                Case clsWACC.cPlayback.Playback_State.Paused
                    Me.Winamp.Playback.PauseUnpause()

                Case clsWACC.cPlayback.Playback_State.Playing
                    Me.Winamp.Playback.TrackPosition = 0

                Case Else
                    Me.Winamp.Playback.Play()

            End Select

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Wacc_Pause control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Wacc_Pause_Click(sender As Object, e As EventArgs) _
        Handles Button_WACC_Pause.Click

            Me.Winamp.Playback.PauseUnpause()

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Wacc_Stop control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Wacc_Stop_Click(sender As Object, e As EventArgs) _
        Handles Button_WACC_Stop.Click

            Me.Winamp.Playback.Stop()

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Wacc_Previous control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Wacc_Previous_Click(sender As Object, e As EventArgs) _
        Handles Button_WACC_Previous.Click

            Me.ResetPlaybackPosition()
            Me.Winamp.Playlist.JumpToPreviousTrack()

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Wacc_Next control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Wacc_Next_Click(sender As Object, e As EventArgs) _
        Handles Button_WACC_Next.Click

            Me.AdvancePlayback()
        End Sub

        ''' <summary>Shares the same next-track command between transport and explicit seeking.</summary>
        Private Sub AdvancePlayback()
            Me.ResetPlaybackPosition()
            Me.Winamp.Playlist.JumpToNextTrack()

        End Sub

        ''' <summary>Resets playback readouts without issuing a seek or volume command.</summary>
        ''' <param name="resetVolume">Whether the disconnected player also needs its volume cleared.</param>
        Private Sub ResetPlaybackPosition(Optional resetVolume As Boolean = False)
            Dim wasBusy As Boolean = Me.trackBarBusy
            Me.trackBarBusy = True
            Try
                Me.GTrackBar_TrackPosition.Value = 0
                If resetVolume Then Me.GTrackBar_Volume.Value = 0
            Finally
                Me.trackBarBusy = wasBusy
            End Try
        End Sub

        ''' <summary>
        ''' Handles the ValueChanged event of the GTrackBar_TrackPosition control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub GTrackBar_TrackPosition_ValueChanged(sender As Object, e As EventArgs) _
        Handles GTrackBar_TrackPosition.ValueChanged

            Dim trackBar As gTrackBar.gTrackBar = Me.GTrackBar_TrackPosition

            ' With skipping enabled a wheel step can land inside the last five seconds.
            ' Send that intermediate position so the next monitor sample does not undo the step.
            If Not Me.trackBarBusy AndAlso PlaybackRail.CanSeek(trackBar.Value, trackBar.MaxValue, trackBar.ChangeSmall,
                                                               Me.CheckBox_AdvanceOnSeekEnd.Checked AndAlso Not Me.GTrackBar_TrackPosition.IsTrackingPointer) Then
                Me.Winamp.Playback.TrackPosition = trackBar.Value ' ms
            End If

            Me.Label_TrackPosition.Text = DisplayFormatter.FormatDuration(Math.Max(0, trackBar.Value))

        End Sub

        ''' <summary>
        ''' Handles the ValueChanged event of the GTrackBar_Volume control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub GTrackBar_Volume_ValueChanged(sender As Object, e As EventArgs) _
        Handles GTrackBar_Volume.ValueChanged

            Dim percent As Integer = Me.GTrackBar_Volume.Value

            If Not Me.trackBarBusy Then
                Dim winampVolume As Integer = CInt(Math.Round(percent * WinampMaxVolume / 100.0R, MidpointRounding.AwayFromZero))
                If Me.Winamp.AudioControls.Volume <> winampVolume Then
                    Me.Winamp.AudioControls.Volume = winampVolume ' 0 to 255
                End If
            End If

            Me.Label_Volume.Text = $"{percent}%"

        End Sub

        ''' <summary>Advances once per confirmed endpoint gesture, independently of button focus.</summary>
        ''' <param name="sender">Playback position control.</param>
        ''' <param name="e">Gesture completion notification.</param>
        Private Sub SeekEndRequested(sender As Object, e As EventArgs) Handles GTrackBar_TrackPosition.EndRequested
            Dim slider As Appearance.PlaybackTrackBar = Me.GTrackBar_TrackPosition
            If Me.trackBarBusy OrElse Not slider.Enabled OrElse Not Me.Button_WACC_Next.Enabled Then Return
            If Me.seekEnd.TryAdvance(Me.CheckBox_AdvanceOnSeekEnd.Checked, slider.Value, slider.MaxValue) Then
                Me.AdvancePlayback()
            End If
        End Sub

        ''' <summary>
        ''' Handles the WinampExited event of the Winamp controller.
        ''' </summary>
        ''' <remarks>This event is raised on a thread-pool thread; it only sets a flag that the monitor timer reads.</remarks>
        Private Sub Exited() _
        Handles Winamp.WinampExited

            Me.winampIsRunning = False

        End Sub

#End Region

#End Region

#Region " Sendto Page "

        ''' <summary>
        ''' Handles the Click event of the Button_SearchFolder control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_SearchFolder_Click(sender As Object, e As EventArgs) _
        Handles Button_SearchFolder.Click

            Using folderDialog As New WinForms.VistaFolderBrowserDialog With {.ShowNewFolderButton = True}
                If folderDialog.ShowDialog(Me) = DialogResult.OK Then
                    Me.TextBox_Sendto_Directory.Text = folderDialog.SelectedPath
                End If
            End Using

        End Sub

        ''' <summary>
        ''' Handles the KeyPress event of the TextBox_Sendto_Description control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="KeyPressEventArgs"/> instance containing the event data.</param>
        Private Sub TextBox_Sendto_Description_KeyPress(sender As Object, e As KeyPressEventArgs) _
        Handles TextBox_Sendto_Description.KeyPress

            Select Case e.KeyChar

                ' ">" and "|" characters are used to delimit the INI like this: "Description1>Directory1|Description2>Directory2"
                Case SendToDirectoryEntry.DescriptionSeparator, SendToDirectoryEntry.EntrySeparator
                    e.Handled = True

                ' Enter = add the directory
                Case ControlChars.Cr
                    If Me.textBoxSendtoDescriptionIsReady AndAlso Me.textBoxSendtoDirectoryIsReady Then
                        Me.Button_Sendto_Add.PerformClick()
                    End If

            End Select

        End Sub

        ''' <summary>
        ''' Handles the KeyPress event of the TextBox_Sendto_Directory control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="KeyPressEventArgs"/> instance containing the event data.</param>
        Private Sub TextBox_Sendto_Directory_KeyPress(sender As Object, e As KeyPressEventArgs) _
        Handles TextBox_Sendto_Directory.KeyPress

            ' Enter = add the directory
            If e.KeyChar = ControlChars.Cr AndAlso
               Me.textBoxSendtoDescriptionIsReady AndAlso Me.textBoxSendtoDirectoryIsReady Then
                Me.Button_Sendto_Add.PerformClick()
            End If

        End Sub

        ''' <summary>
        ''' Handles the TextChanged event of the TextBox_Sendto_Description control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub TextBox_Sendto_Description_TextChanged(sender As Object, e As EventArgs) _
        Handles TextBox_Sendto_Description.TextChanged

            Dim description As String = Me.TextBox_Sendto_Description.Text.Trim()

            If description.Length = 0 Then
                Me.Label_Description_Status.Text = String.Empty
                Me.textBoxSendtoDescriptionIsReady = False

            ElseIf SendToDirectoryEntry.ContainsReservedCharacter(description) Then
                ' The KeyPress filter can be bypassed by pasting text.
                Me.SetStatus(Me.Label_Description_Status, $"Description cannot contain '{SendToDirectoryEntry.DescriptionSeparator}' or '{SendToDirectoryEntry.EntrySeparator}'", isError:=True)
                Me.textBoxSendtoDescriptionIsReady = False

            ElseIf Me.directories.ContainsDescription(description) Then
                Me.SetStatus(Me.Label_Description_Status, "Description is already in the list", isError:=True)
                Me.textBoxSendtoDescriptionIsReady = False

            Else
                Me.SetStatus(Me.Label_Description_Status, "...Ready!", isError:=False)
                Me.textBoxSendtoDescriptionIsReady = True

            End If

            Me.UpdateSendtoAddButtonState()

        End Sub

        ''' <summary>
        ''' Handles the TextChanged event of the TextBox_Sendto_Directory control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub TextBox_Sendto_Directory_TextChanged(sender As Object, e As EventArgs) _
        Handles TextBox_Sendto_Directory.TextChanged

            Dim directory As String = Me.TextBox_Sendto_Directory.Text.Trim()

            If directory.Length = 0 Then
                Me.Label_Directory_Status.Text = String.Empty
                Me.textBoxSendtoDirectoryIsReady = False

            ElseIf Not WindowsPathValidator.IsValidDirectoryPath(directory) Then
                Me.SetStatus(Me.Label_Directory_Status, "Directory is not a valid absolute path", isError:=True)
                Me.textBoxSendtoDirectoryIsReady = False

            ElseIf Me.directories.ContainsDirectory(directory) Then
                Me.SetStatus(Me.Label_Directory_Status, "Directory is already in the list", isError:=True)
                Me.textBoxSendtoDirectoryIsReady = False

            Else
                Me.SetStatus(Me.Label_Directory_Status, "...Ready!", isError:=False)
                Me.textBoxSendtoDirectoryIsReady = True

            End If

            Me.UpdateSendtoAddButtonState()

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Sendto_Add control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Sendto_Add_Click(sender As Object, e As EventArgs) _
        Handles Button_Sendto_Add.Click

            ' The constructor and Add() validate the entry (reserved characters, duplicates).
            Dim entry As New SendToDirectoryEntry(Me.TextBox_Sendto_Description.Text, Me.TextBox_Sendto_Directory.Text)
            Me.directories.Add(entry)
            Me.SaveDirectories()

            Me.ListView_Sendto.AddItem(Main.CreateSendtoItem(Me.ListView_Sendto.Items.Count + 1, entry))

            Me.Load_Directories()

            Me.Refresh_Textbox_Text(Me.TextBox_Sendto_Description)
            Me.Refresh_Textbox_Text(Me.TextBox_Sendto_Directory)

            If Me.playSoundSuccess Then
                Me.Play_Sound(My.Resources.Success)
            End If

        End Sub

        ''' <summary>
        ''' Handles the ColumnClick event of the ListView_Sendto control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ColumnClickEventArgs"/> instance containing the event data.</param>
        Private Sub ListView_Sendto_ColumnClick(sender As Object, e As ColumnClickEventArgs) _
        Handles ListView_Sendto.ColumnClick

            Me.nextSortOrderDirectory = Main.SortByColumn(Me.ListView_Sendto, e.Column, Me.nextSortOrderDirectory)

        End Sub

        ''' <summary>
        ''' Handles the ColumnClick event of the ListView_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ColumnClickEventArgs"/> instance containing the event data.</param>
        Private Sub ListView_Monitor_ColumnClick(sender As Object, e As ColumnClickEventArgs) _
        Handles ListView_Monitor.ColumnClick

            Me.nextSortOrderMonitor = Main.SortByColumn(Me.ListView_Monitor, e.Column, Me.nextSortOrderMonitor)

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Undo_Sendto control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Undo_Sendto_Click(sender As Object, e As EventArgs) _
        Handles Button_Undo_Sendto.Click

            Me.ListView_Sendto.Undo()

        End Sub

        ''' <summary>
        ''' Handles the Click event of the Button_Redo_Sendto control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub Button_Redo_Sendto_Click(sender As Object, e As EventArgs) _
        Handles Button_Redo_Sendto.Click

            Me.ListView_Sendto.Redo()

        End Sub

        ''' <summary>
        ''' Handles the StackSizeChanged event of the Sendto_UndoRedo control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ListView_Elektro.StackSizeChangedEventArgs"/> instance containing the event data.</param>
        Private Sub Sendto_UndoRedo_StackSizeChanged(sender As Object, e As ListView_Elektro.StackSizeChangedEventArgs) _
        Handles ListView_Sendto.UndoRedo_StackSizeChanged

            Me.Button_Undo_Sendto.Enabled = Not e.UndoStackIsEmpty
            Me.Button_Redo_Sendto.Enabled = Not e.RedoStackIsEmpty

        End Sub

        ''' <summary>
        ''' Handles the IsPerformed event of the Sendto_UndoRedo control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ListView_Elektro.UndoneRedoneEventArgs"/> instance containing the event data.</param>
        '''
        ''' <exception cref="InvalidEnumArgumentException">The history action has an unknown method.</exception>
        Private Sub Sendto_UndoRedo_IsPerformed(sender As Object, e As ListView_Elektro.UndoneRedoneEventArgs) _
        Handles ListView_Sendto.UndoRedo_IsPerformed

            Dim description As String = e.Item.SubItems(1).Text
            Dim directory As String = e.Item.SubItems(2).Text

            Select Case e.Method
                Case ListView_Elektro.Method.Add
                    Me.directories.Add(New SendToDirectoryEntry(description, directory))

                Case ListView_Elektro.Method.Remove
                    ' Exact entry removal (the former String.Replace could also corrupt OTHER entries containing the same text).
                    Me.directories.Remove(description, directory)

                Case Else
                    Throw New InvalidEnumArgumentException(NameOf(e.Method), CInt(e.Method), GetType(ListView_Elektro.Method))
            End Select

            Me.SaveDirectories()

            ' The "Send to" combo box was not refreshed after Undo/Redo, so it could offer deleted directories.
            Me.Load_Directories()

            Me.Refresh_Textbox_Text(Me.TextBox_Sendto_Directory)
            Me.Refresh_Textbox_Text(Me.TextBox_Sendto_Description)

        End Sub

#End Region

#Region " Options Page "

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Play_Sound_Success control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Play_Sound_Success_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Play_Sound_Success.CheckedChanged

            Me.playSoundSuccess = Me.CheckBox_Play_Sound_Success.Checked
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Play_Sound_Error control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Play_Sound_Error_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Play_Sound_Error.CheckedChanged

            Me.playSoundError = Me.CheckBox_Play_Sound_Error.Checked
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Show_Description control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Show_Description_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Show_Description.CheckedChanged

            Me.showDescriptions = Me.CheckBox_Show_Description.Checked
            Me.SaveSettingsIfEnabled()
            Me.Load_Directories()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Make_Dirs control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Make_Dirs_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Make_Dirs.CheckedChanged

            Me.makeDirs = Me.CheckBox_Make_Dirs.Checked
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Overwrite_Files control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Overwrite_Files_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Overwrite_Files.CheckedChanged

            Me.overwriteFiles = Me.CheckBox_Overwrite_Files.Checked
            Me.RefreshQueueStatus()
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Save_Options control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Save_Options_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Save_Options.CheckedChanged

            Me.saveOptions = Me.CheckBox_Save_Options.Checked
            Me.Save_Settings() ' Always saved, so disabling the option is persisted too.

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Focus_Winamp control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Focus_Winamp_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_Focus_WinAmp.CheckedChanged

            Me.reFocusWinamp = Me.CheckBox_Focus_WinAmp.Checked
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Close_Winamp control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Close_Winamp_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_CloseWinAmp.CheckedChanged

            Me.closeWinamp = Me.CheckBox_CloseWinAmp.Checked
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the CheckedChanged event of the CheckBox_Hide_GridLines control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub CheckBox_Hide_GridLines_CheckedChanged(sender As Object, e As EventArgs) _
        Handles CheckBox_HideGridLines.CheckedChanged

            Me.hideGridLines = Me.CheckBox_HideGridLines.Checked
            Me.ListView_Monitor.GridLines = Not Me.hideGridLines
            Me.ListView_Sendto.GridLines = Not Me.hideGridLines
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the SelectedIndexChanged event of the ComboBox_Theme control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub ComboBox_Theme_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox_Theme.SelectedIndexChanged

            If Me.ComboBox_Theme.SelectedIndex < 0 Then
                Return ' No theme selected (the list was cleared); nothing to apply.
            End If

            If Me.restoringPreferences Then
                Me.theme = Me.ComboBox_Theme.SelectedIndex
                Me.Load_Theme(Me.theme)
            Else
                Me.QueueThemeChange()
            End If

        End Sub

        ''' <summary>
        ''' Handles the Click event of the PictureBox_Gridline_Color control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub PictureBox_Gridline_Color_Click(sender As Object, e As EventArgs) _
        Handles PictureBox_GridlineColor.Click

            Me.ColorDialog1.Color = Me.PictureBox_GridlineColor.BackColor

            If Me.ColorDialog1.ShowDialog(Me) = DialogResult.OK Then
                Me.ApplyGridlineColor(Me.ColorDialog1.Color)
                Me.SaveSettingsIfEnabled()
            End If

        End Sub

        ''' <summary>
        ''' Handles the ValueChanged event of the TrackBar_Options_Volume control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub TrackBar_Options_Volume_ValueChanged(sender As Object, e As EventArgs) _
        Handles TrackBar_Options_Volume.ValueChanged

            Me.soundVolume = CSng(Me.TrackBar_Options_Volume.Value / 100.0R)
            Me.Label_Options_Volume_Indicator.Text = $"{Me.TrackBar_Options_Volume.Value}%"
            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the MouseEnter event of the TrackBar_Options_Volume and ComboBox_Hotkey controls.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub TrackBar_Options_Volume_ComboBox_Hotkey_MouseEnter(sender As Object, e As EventArgs) _
        Handles TrackBar_Options_Volume.MouseEnter,
                ComboBox_Hotkey_AddSong.MouseEnter,
                ComboBox_Hotkey_Next.MouseEnter,
                ComboBox_Hotkey_Previous.MouseEnter,
                ComboBox_Hotkey_Pause.MouseEnter,
                ComboBox_Hotkey_Stop.MouseEnter,
                ComboBox_Hotkey_Play.MouseEnter,
                ComboBox_ControllerLayout.MouseEnter,
                ComboBox_Theme.MouseEnter

            Dim target As Control = DirectCast(sender, Control)
            If Not target.ContainsFocus AndAlso target.CanSelect Then target.Select()

        End Sub

        ''' <summary>
        ''' Handles the ValueChanged event of the NumericUpDown_RecoverInterval control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub NumericUpDown_RecoverInterval_ValueChanged(sender As Object, e As EventArgs) _
        Handles NumericUpDown_RecoverInterval.ValueChanged

            If Me.restoringPreferences OrElse Not Me.IsHandleCreated Then Return
            Me.RecoveryTimer.Stop()
            Me.RecoveryTimer.Interval = CInt(Me.NumericUpDown_RecoverInterval.Value) * 1000
            Me.RecoveryTimer.Start()

            Me.SaveSettingsIfEnabled()

        End Sub

        ''' <summary>
        ''' Handles the ValueChanged event of the NumericUpDown_MonitorInterval control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub NumericUpDown_MonitorInterval_ValueChanged(sender As Object, e As EventArgs) _
        Handles NumericUpDown_MonitorInterval.ValueChanged

            If Me.restoringPreferences OrElse Not Me.IsHandleCreated Then Return
            Me.MonitorTimer.Stop()
            Me.MonitorTimer.Interval = CInt(Me.NumericUpDown_MonitorInterval.Value)
            Me.MonitorTimer.Start()

            Me.SaveSettingsIfEnabled()

        End Sub

#End Region

#Region " Hotkeys "

        ''' <summary>
        ''' Processes a command key.
        ''' </summary>
        ''' <param name="msg">A <see cref="T:System.Windows.Forms.Message" />, passed by reference, that represents the Win32 message to process.</param>
        ''' <param name="keyData">One of the <see cref="T:System.Windows.Forms.Keys" /> values that represents the key to process.</param>
        ''' <returns>true if the keystroke was processed and consumed by the control; otherwise, false to allow further processing.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean

            ' Keep editing and numeric input independent of playback shortcuts.
            ' (typing a description containing the "Add song" hotkey letter used to add songs to the monitor list).
            If keyData <> Keys.None AndAlso Not Me.IsTypingInTextBox() AndAlso Not Me.NumericUpDown_MonitorInterval.ContainsFocus AndAlso
               Not Me.NumericUpDown_RecoverInterval.ContainsFocus Then

                If keyData = Me.hotkeyPlay Then
                    Me.Button_WACC_Play.PerformClick()
                    Return True

                ElseIf keyData = Me.hotkeyPause Then
                    Me.Button_WACC_Pause.PerformClick()
                    Return True

                ElseIf keyData = Me.hotkeyStop Then
                    Me.Button_WACC_Stop.PerformClick()
                    Return True

                ElseIf keyData = Me.hotkeyPrevious Then
                    Me.Button_WACC_Previous.PerformClick()
                    Return True

                ElseIf keyData = Me.hotkeyNext Then
                    Me.Button_WACC_Next.PerformClick()
                    Return True

                ElseIf keyData = Me.hotkeyAdd Then
                    If Me.TryQueueCurrentSong() Then Return True

                End If

            End If

            Return MyBase.ProcessCmdKey(msg, keyData)

        End Function

        ''' <summary>
        ''' Handles the SelectedIndexChanged event of the hotkey combo boxes.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub ComboBox_Hotkeys_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox_Hotkey_Play.SelectedIndexChanged,
                ComboBox_Hotkey_Pause.SelectedIndexChanged,
                ComboBox_Hotkey_Stop.SelectedIndexChanged,
                ComboBox_Hotkey_Previous.SelectedIndexChanged,
                ComboBox_Hotkey_Next.SelectedIndexChanged,
                ComboBox_Hotkey_AddSong.SelectedIndexChanged

            Dim combo As ComboBox = DirectCast(sender, ComboBox)
            Dim key As Keys = HotkeySerializer.Parse(combo.Text)

            If key <> Keys.None AndAlso Me.IsHotkeyAssignedToOtherAction(key, combo) Then
                Me.ShowMessage($"{combo.Text} key is already in use.", MessageBoxIcon.Error)
                combo.Text = HotkeySerializer.NoneText ' Re-enters this handler, which assigns and saves "NONE".
                Return
            End If

            Me.SetHotkey(combo, key)

            ' "NONE" is saved too (it used to exit before saving, so a removed hotkey came back after restarting).
            Me.SaveSettingsIfEnabled()

        End Sub

#End Region

#Region " About Page "

        ''' <summary>
        ''' Handles the LinkClicked event of the LinkLabel_Winamp control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="LinkLabelLinkClickedEventArgs"/> instance containing the event data.</param>
        Private Sub LinkLabel_Winamp_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
        Handles LinkLabel_WinAmp.LinkClicked

            Main.StartProcess("http://www.Winamp.com/", Nothing)

        End Sub

        ''' <summary>
        ''' Opens the project repository in the default browser.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="LinkLabelLinkClickedEventArgs"/> instance containing the event data.</param>
        Private Sub LinkLabel_GitHub_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) _
        Handles LinkLabel_GitHub.LinkClicked

            Main.StartProcess("https://github.com/ElektroStudios/Winamp-Song-Sender", Nothing)

        End Sub

#End Region

#Region " Context Menu "

        ''' <summary>
        ''' Handles the Opening event of the ContextMenu_Monitor control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="CancelEventArgs"/> instance containing the event data.</param>
        Private Sub ContextMenu_Monitor_Opening(sender As Object, e As CancelEventArgs) _
        Handles ContextMenu_Monitor.Opening

            e.Cancel = Me.ListView_Monitor.SelectedItems.Count = 0 OrElse Me.isSendingFiles

        End Sub

        ''' <summary>
        ''' Handles the Opening event of the ContextMenu_Sendto control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="CancelEventArgs"/> instance containing the event data.</param>
        Private Sub ContextMenu_Sendto_Opening(sender As Object, e As CancelEventArgs) _
        Handles ContextMenu_Sendto.Opening

            e.Cancel = Me.ListView_Sendto.SelectedItems.Count = 0

        End Sub

        ''' <summary>
        ''' Handles the Click event of the MenuItem_Monitor_Delete control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub MenuItem_Monitor_Delete_Click(sender As Object, e As EventArgs) _
        Handles MenuItem_Monitor_Delete.Click

            If Me.AskYesNo("Really want to delete this item(s)?") Then
                Me.ListView_Monitor.RemoveItems(Me.ListView_Monitor.SelectedItems)
                Me.ReIndex_ListView(Me.ListView_Monitor)
            End If

        End Sub

        ''' <summary>
        ''' Handles the Click event of the MenuItem_Monitor_Clear control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub MenuItem_Monitor_Clear_Click(sender As Object, e As EventArgs) _
        Handles MenuItem_Monitor_Clear.Click

            If Me.AskYesNo("Really want to clear the list?") Then
                ' The Undo/Redo history is cleared too: it referenced the removed items.
                Me.ListView_Monitor.ClearItems()
                Me.RefreshQueueStatus(checkDestination:=False, refreshQueue:=True)
                Me.Disable_Controls({Me.Button_Send})
                Me.Backup()
            End If

        End Sub

        ''' <summary>
        ''' Handles the Click event of the MenuItem_Monitor_Copy control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        '''
        ''' <exception cref="InvalidOperationException">No queue rows are selected.</exception>
        Private Sub MenuItem_Monitor_Copy_Click(sender As Object, e As EventArgs) _
        Handles MenuItem_Monitor_Copy.Click

            ' The text is built once (it used to start with a stray CR and to round-trip the clipboard per item).
            Dim paths As New List(Of String)
            For Each item As ListViewItem In Me.ListView_Monitor.SelectedItems
                paths.Add(item.SubItems(1).Text)
            Next

            If paths.Count = 0 Then
                Throw New InvalidOperationException("There are no selected items to copy.")
            End If

            Clipboard.SetText(String.Join(Environment.NewLine, paths.ToArray()))

        End Sub

        ''' <summary>
        ''' Updates the directory deletion button when the selection changes.
        ''' </summary>
        '''
        ''' <param name="sender">
        ''' The sender.
        ''' </param>
        '''
        ''' <param name="e">
        ''' The e.
        ''' </param>
        Private Sub ListView_Sendto_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ListView_Sendto.SelectedIndexChanged

            Me.Button_Sendto_Delete.Enabled = Me.ListView_Sendto.SelectedItems.Count > 0

        End Sub

        ''' <summary>
        ''' Handles the Click event of the directory deletion button and menu item.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub MenuItem_Sendto_Delete_Click(sender As Object, e As EventArgs) _
        Handles MenuItem_Sendto_Delete.Click, Button_Sendto_Delete.Click

            If Me.ListView_Sendto.SelectedItems.Count = 0 Then Return

            Dim selectedItems(Me.ListView_Sendto.SelectedItems.Count - 1) As ListViewItem
            Me.ListView_Sendto.SelectedItems.CopyTo(selectedItems, 0)

            For Each item As ListViewItem In selectedItems

                Dim removeDescription As String = item.SubItems(1).Text
                Dim removeDirectory As String = item.SubItems(2).Text.Trim()

                If Me.IsDestinationInUse(removeDescription, removeDirectory) Then

                    If Me.playSoundError Then
                        Me.Play_Sound(My.Resources._Error)
                    End If

                    Dim reason As String = "Can't delete the directory because it is used by the monitor sender; first send all the files or delete the directory entry in the monitor page."
                    Me.ShowMessage($"{removeDescription}{Environment.NewLine}{removeDirectory}{Environment.NewLine}{reason}", MessageBoxIcon.Error)
                    Exit For

                End If

                Me.ListView_Sendto.RemoveItem(item)
                Me.directories.Remove(removeDescription, removeDirectory)
                Me.SaveDirectories()

            Next

            Me.Load_Directories()

            Me.Refresh_Textbox_Text(Me.TextBox_Sendto_Description)
            Me.Refresh_Textbox_Text(Me.TextBox_Sendto_Directory)

        End Sub

        ''' <summary>
        ''' Handles the Click event of the MenuItem_Monitor_Explorer control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub MenuItem_Monitor_Explorer_Click(sender As Object, e As EventArgs) _
        Handles MenuItem_Monitor_Explorer.Click

            For Each item As ListViewItem In Me.ListView_Monitor.SelectedItems
                If Not Me.Open_In_Explorer(item.SubItems(1).Text) Then
                    item.BackColor = Color.DarkRed
                End If
            Next

        End Sub

        ''' <summary>
        ''' Handles the Click event of the MenuItem_Sendto_Explorer control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub MenuItem_Sendto_Explorer_Click(sender As Object, e As EventArgs) _
        Handles MenuItem_Sendto_Explorer.Click

            For Each item As ListViewItem In Me.ListView_Sendto.SelectedItems
                Me.Open_In_Explorer(item.SubItems(2).Text.Trim())
            Next

        End Sub

        ''' <summary>
        ''' Handles the MouseEnter event of the MenuItem_Monitor_ChangeDirectory control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        Private Sub MenuItem_Monitor_ChangeDirectory_MouseEnter(sender As Object, e As EventArgs) _
        Handles MenuItem_Monitor_ChangeDirectory.MouseEnter

            Me.MenuItem_Monitor_ChangeDirectory.DropDownItems.Clear()

            For Each destination As String In Me.ComboBox_Sendto.Items
                Me.MenuItem_Monitor_ChangeDirectory.DropDownItems.Add(destination)
            Next

        End Sub

        ''' <summary>
        ''' Handles the DropDownItemClicked event of the MenuItem_Monitor_ChangeDirectory control.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The <see cref="ToolStripItemClickedEventArgs"/> instance containing the event data.</param>
        Private Sub Change_Directory(sender As Object, e As ToolStripItemClickedEventArgs) _
        Handles MenuItem_Monitor_ChangeDirectory.DropDownItemClicked

            For Each item As ListViewItem In Me.ListView_Monitor.SelectedItems
                item.SubItems(2).Text = e.ClickedItem.Text
            Next
            Me.RefreshQueueStatus(checkDestination:=False, refreshQueue:=True)

        End Sub

#End Region

#End Region

#Region " Methods "

#Region " Winamp Monitor "

        ''' <summary>
        ''' Updates the controls to show that Winamp is not running.
        ''' </summary>
        Private Sub ShowWinampNotRunning()

            Me.winampFile = String.Empty
            Me.winampTitle = String.Empty
            Me.winampFileIsLocal = False
            Me.lastPlaybackState = clsWACC.cPlayback.Playback_State.Unknown
            Me.trackLengthSeconds = -1
            Me.queuedDestinations.Clear()
            Me.destinationFileExists = False
            Me.UpdateCoverArt(String.Empty)
            Me.Disable_Controls({Me.Button_Add_Song, Me.SongTitleLabel, Me.TextBox_File, Me.ComboBox_Sendto, Me.GroupBox_WACC})

            Me.SongTitleLabel.SetTrack(String.Empty, String.Empty)
            Me.TextBox_File.Text = String.Empty
            Me.TextBox_Dir.Text = String.Empty
            Me.SetHeaderAudioMetadata(String.Empty, String.Empty)

            Me.SetPlaylistPosition(-1, -1)
            Me.Label_Status.Text = "Not running"
            Appearance.ThemeApplicator.ApplyQueueStatusColors(Me.Label_Status, Me.SongTitleLabel)

            Me.ResetPlaybackPosition(resetVolume:=True)

        End Sub

        ''' <summary>
        ''' Reads the Winamp state and updates the controls.
        ''' </summary>
        Private Sub RefreshWinampState()

            Dim state As clsWACC.cPlayback.Playback_State = Me.Winamp.Playback.PlaybackState

            Select Case state
                Case clsWACC.cPlayback.Playback_State.NotPlaying,
                     clsWACC.cPlayback.Playback_State.Paused,
                     clsWACC.cPlayback.Playback_State.Playing
                    Me.RefreshCurrentSong(state)
                Case Else
                    ' An unrecognized IPC response is not evidence that a song is playing.
                    Me.lastPlaybackState = clsWACC.cPlayback.Playback_State.Unknown
                    Return
            End Select

            If state = clsWACC.cPlayback.Playback_State.NotPlaying Then
                Me.Disable_Controls({Me.GTrackBar_TrackPosition})
                Me.ResetPlaybackPosition()
            Else
                Me.SynchronizeTrackPosition()
            End If

            ' The WACC controls must stay disabled while the files are being sent.
            If Not Me.isSendingFiles Then
                Me.Enable_Controls({Me.GroupBox_WACC})
            End If

            Dim volume As Integer = Me.Winamp.AudioControls.Volume
            If volume >= 0 AndAlso volume <= WinampMaxVolume Then
                Dim volumePercent As Integer = CInt(Math.Round(volume * 100.0R / WinampMaxVolume, MidpointRounding.AwayFromZero))
                Me.trackBarBusy = True
                Try
                    Me.GTrackBar_Volume.Value = volumePercent
                Finally
                    Me.trackBarBusy = False
                End Try
            End If

        End Sub

        ''' <summary>Reads the current song and refreshes static data only on track or playback state changes.</summary>
        ''' <param name="state">The valid playback state observed in this tick.</param>
        Private Sub RefreshCurrentSong(state As clsWACC.cPlayback.Playback_State)

            Dim currentFile As String = Nothing
            Dim playlistPosition As Integer = Me.Winamp.Playlist.Position
            Dim playlistLength As Integer = Me.Winamp.Playlist.Length
            Dim positionChanged As Boolean = playlistPosition >= 0 AndAlso playlistPosition <> Me.currentPlaylistPosition
            Me.SetPlaylistPosition(playlistPosition, playlistLength)
            Dim preferPlayingFile As Boolean = state = clsWACC.cPlayback.Playback_State.Playing OrElse
                                               state = clsWACC.cPlayback.Playback_State.Paused
            If playlistLength = 0 OrElse (playlistLength > 0 AndAlso playlistPosition >= playlistLength) OrElse
               Not WinampInfo.TryGetFileName(playlistPosition, currentFile, preferPlayingFile) Then
                ' Empty or unavailable playlist: never reuse an earlier track.
                Me.winampFile = String.Empty
                Me.winampTitle = String.Empty
                Me.winampFileIsLocal = False
                Me.trackLengthSeconds = -1
                Me.lastPlaybackState = clsWACC.cPlayback.Playback_State.Unknown
                Me.RefreshQueueStatus()
                Me.UpdateCoverArt(String.Empty)
                Me.SongTitleLabel.SetTrack(String.Empty, String.Empty)
                Me.TextBox_File.Text = String.Empty
                Me.TextBox_Dir.Text = String.Empty
                Me.SetHeaderAudioMetadata(String.Empty, String.Empty)
                Me.Label_Status.Text = "No song loaded"
                Appearance.ThemeApplicator.ApplyQueueStatusColors(Me.Label_Status, Me.SongTitleLabel)
                Return
            End If

            Dim pathChanged As Boolean = Not String.Equals(Me.winampFile, currentFile, StringComparison.Ordinal)
            Dim trackChanged As Boolean = positionChanged OrElse pathChanged
            Dim metadataChanged As Boolean = Main.ShouldRefreshTrackMetadata(trackChanged, Me.lastPlaybackState, state)
            Me.winampFile = currentFile
            Me.winampFileIsLocal = WindowsPathValidator.IsAbsoluteFilePath(currentFile)
            ' Winamp may publish only a playback status in its window title while paused or stopped.
            ' Keep the last actual title of the same track, rather than replacing it with that status.
            If state = clsWACC.cPlayback.Playback_State.Playing Then
                Me.winampTitle = WinampInfo.Title()
            ElseIf pathChanged Then
                Me.winampTitle = If(Me.winampFileIsLocal, Path.GetFileNameWithoutExtension(currentFile), currentFile)
            End If
            Me.UpdateCoverArt(If(Me.winampFileIsLocal, currentFile, String.Empty))

            Me.SongTitleLabel.SetTrack(currentFile, Me.winampTitle)
            Me.Enable_Controls({Me.SongTitleLabel, Me.TextBox_File, Me.ComboBox_Sendto})

            If metadataChanged Then
                Me.trackLengthSeconds = Me.Winamp.Playback.GetTrackLength()
                Dim lengthText As String = If(Me.trackLengthSeconds >= 0,
                                              DisplayFormatter.FormatDuration(Me.trackLengthSeconds * 1000L),
                                              "Unknown") ' Winamp returns -1 for internet streams.
                Const separator As String = " · "
                Dim prefix As String = $"{Me.Winamp.Playback.Bitrate} kbps{separator}{Me.Winamp.Playback.SampleRate} kHz"
                Dim channels As Integer = Me.Winamp.Playback.Channels
                Me.SetHeaderAudioMetadata($"{prefix}{separator}{channels} channels{separator}{lengthText}",
                                          $"{prefix}{separator}{lengthText}")
            End If
            Me.lastPlaybackState = state

            If Not Me.winampFileIsLocal Then
                ' Internet streams (e.g. "http://...") have no directory: this used to throw on every timer tick.
                Me.TextBox_Dir.Text = String.Empty
                Me.TextBox_File.Text = "  " & currentFile
                Me.Label_Status.Text = "  " & "Current track is not a local file"
                Appearance.ThemeApplicator.ApplyQueueStatusColors(Me.Label_Status, Me.SongTitleLabel)
            Else
                Me.TextBox_Dir.Text = "  " & WindowsPathValidator.GetDirectoryName(currentFile)
                Me.TextBox_File.Text = "  " & WindowsPathValidator.GetFileName(currentFile)
            End If

            If trackChanged Then Me.RefreshQueueStatus(refreshQueue:=True)

        End Sub

        ''' <summary>Determines when static audio metadata must be refreshed.</summary>
        ''' <param name="trackChanged">Whether the observed playlist entry or path changed.</param>
        ''' <param name="previousState">The last observed playback state.</param>
        ''' <param name="state">The current observed playback state.</param>
        ''' <returns>True when the track or its playback state changed.</returns>
        Friend Shared Function ShouldRefreshTrackMetadata(trackChanged As Boolean,
                                                         previousState As clsWACC.cPlayback.Playback_State,
                                                         state As clsWACC.cPlayback.Playback_State) As Boolean
            Return trackChanged OrElse previousState <> state
        End Function

        ''' <summary>
        ''' Synchronizes the track position bar with Winamp (unless the user is dragging it).
        ''' </summary>
        Private Sub SynchronizeTrackPosition()

            If Me.GTrackBar_TrackPosition.IsTrackingPointer Then
                Return
            End If

            Dim trackLengthMs As Long = CLng(Me.trackLengthSeconds) * 1000L
            Dim positionMs As Integer = Me.Winamp.Playback.TrackPosition

            Me.trackBarBusy = True
            Try
                If trackLengthMs <= 0 OrElse trackLengthMs > Integer.MaxValue Then
                    ' Unknown or unrepresentable duration: seeking is unavailable.
                    Me.GTrackBar_TrackPosition.Enabled = False
                    Me.GTrackBar_TrackPosition.Value = 0
                ElseIf positionMs < 0 Then
                    ' A track can change between IPC requests. Retain the last valid display
                    ' and wait for the next monitor tick rather than seeking to an invalid position.
                    Me.GTrackBar_TrackPosition.Enabled = False
                Else
                    Me.seekEnd.Observe(positionMs, CInt(trackLengthMs), Me.winampFile)
                    Main.SetTrackBarRange(Me.GTrackBar_TrackPosition, CInt(trackLengthMs), positionMs)
                    Me.GTrackBar_TrackPosition.Enabled = True
                End If
            Finally
                Me.trackBarBusy = False
            End Try

        End Sub

        ''' <summary>
        ''' Sets the maximum value and the value of a track-bar, keeping the value inside the range at every step.
        ''' </summary>
        ''' <param name="trackBar">The track-bar.</param>
        ''' <param name="maximum">The new maximum value.</param>
        ''' <param name="value">The new value (clamped between the minimum and the new maximum).</param>
        Private Shared Sub SetTrackBarRange(trackBar As gTrackBar.gTrackBar, maximum As Integer, value As Integer)

            Dim clampedValue As Integer = Math.Max(trackBar.MinValue, Math.Min(maximum, value))

            If maximum = trackBar.MaxValue Then
                If trackBar.Value <> clampedValue Then trackBar.Value = clampedValue
            ElseIf maximum > trackBar.MaxValue Then
                trackBar.MaxValue = maximum
                trackBar.Value = clampedValue
            Else
                trackBar.Value = Math.Min(trackBar.Value, maximum)
                trackBar.MaxValue = maximum
                trackBar.Value = clampedValue
            End If

        End Sub

        ''' <summary>Updates the status and Add song availability, refreshing only the requested observations.</summary>
        ''' <param name="checkDestination">Whether to recheck the selected target file.</param>
        ''' <param name="refreshQueue">Whether the track or pending queue has changed.</param>
        Private Sub RefreshQueueStatus(Optional checkDestination As Boolean = True, Optional refreshQueue As Boolean = False)
            If Not Me.winampIsRunning OrElse Not Me.winampFileIsLocal Then
                Me.queuedDestinations.Clear()
                Me.destinationFileExists = False
                Me.Button_Add_Song.Enabled = False
                Return
            End If

            If refreshQueue Then
                Me.queuedDestinations.Clear()
                For Each item As ListViewItem In Me.ListView_Monitor.Items
                    If String.Equals(item.SubItems(1).Text, Me.winampFile, StringComparison.OrdinalIgnoreCase) Then
                        Me.queuedDestinations.Add(item.SubItems(2).Text)
                    End If
                Next
            End If

            Dim destination As String = Me.GetConfirmedDestinationText()
            Dim queuedHere As Boolean = Me.queuedDestinations.Contains(destination)
            Dim destinationDirectory As String = Me.GetSelectedDestinationDirectory()
            If checkDestination Then
                Me.destinationFileExists = Not Me.overwriteFiles AndAlso
                    destinationDirectory.Length <> 0 AndAlso
                    FileSender.DestinationFileExists(Me.winampFile, destinationDirectory)
            End If
            Me.Button_Add_Song.Enabled = Not Me.isSendingFiles AndAlso destinationDirectory.Length <> 0 AndAlso
                                         Not queuedHere AndAlso Not Me.destinationFileExists
            Me.Label_Status.Text = QueueStatus.GetText(destination, Me.queuedDestinations, Me.destinationFileExists)
            Appearance.ThemeApplicator.ApplyQueueStatusColors(Me.Label_Status, Me.SongTitleLabel)

            If Not Me.isSendingFiles Then
                Dim queuedAnywhere As Boolean = Me.queuedDestinations.Count > 0
                TaskbarHelper.CurrentValue = If(queuedAnywhere, TaskbarHelper.MaximumValue, 0)
                TaskbarHelper.Status = If(queuedAnywhere, TaskbarProgressBarState.Normal, TaskbarProgressBarState.NoProgress)
            End If
        End Sub

        ''' <summary>Resolves the selected description or displayed directory to the actual copy target.</summary>
        ''' <returns>The destination directory, or an empty string when no destination is selected.</returns>
        Private Function GetSelectedDestinationDirectory() As String
            Dim destination As String = Me.GetConfirmedDestinationText().Trim()
            If destination.Length = 0 Then Return String.Empty
            If Me.showDescriptions Then
                Return If(Me.directories.ContainsDescription(destination), Me.directories.GetDirectory(destination), String.Empty)
            End If
            Return If(WindowsPathValidator.IsValidDirectoryPath(destination), destination, String.Empty)
        End Function

        ''' <summary>
        ''' Determines whether a song is already in the monitor list.
        ''' </summary>
        ''' <param name="songFile">The full path of the song (exact, case-insensitive match).</param>
        ''' <param name="destination">The exact destination to match, using a case-insensitive comparison.</param>
        ''' <returns><see langword="True"/> if the song is queued; otherwise, <see langword="False"/>.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Private Function IsSongQueued(songFile As String, destination As String) As Boolean

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(songFile)
#Else
            If songFile Is Nothing Then
                Throw New ArgumentNullException(NameOf(songFile))
            End If
#End If

            ' Exact comparison: ListView.FindItemWithText performed a PREFIX search over all the columns.
            For Each item As ListViewItem In Me.ListView_Monitor.Items
                If String.Equals(item.SubItems(1).Text, songFile, StringComparison.OrdinalIgnoreCase) AndAlso
                   String.Equals(item.SubItems(2).Text, destination, StringComparison.OrdinalIgnoreCase) Then
                    Return True
                End If
            Next

            Return False

        End Function

        ''' <summary>
        ''' Determines whether the specified destination is used by any item of the monitor list.
        ''' </summary>
        ''' <param name="description">The destination description.</param>
        ''' <param name="directory">The destination directory.</param>
        ''' <returns><see langword="True"/> if it is in use; otherwise, <see langword="False"/>.</returns>
        Private Function IsDestinationInUse(description As String, directory As String) As Boolean

            For Each item As ListViewItem In Me.ListView_Monitor.Items
                Dim destination As String = item.SubItems(2).Text
                If String.Equals(destination, description, StringComparison.OrdinalIgnoreCase) OrElse
                   String.Equals(destination.Trim(), directory, StringComparison.OrdinalIgnoreCase) Then
                    Return True
                End If
            Next

            Return False

        End Function

#End Region

#Region " Send Files "

        ''' <summary>
        ''' Creates the send jobs for the items of the monitor list.
        ''' Items whose destination cannot be resolved are marked in red and skipped.
        ''' </summary>
        ''' <returns>The send jobs.</returns>
        Private Function CreateSendJobs() As List(Of SendJob)

            Dim jobs As New List(Of SendJob)

            For Each item As ListViewItem In Me.ListView_Monitor.Items

                Dim destinationText As String = item.SubItems(2).Text
                Dim destinationDirectory As String

                If Me.showDescriptions Then
                    If Not Me.directories.ContainsDescription(destinationText) Then
                        ' This used to throw a KeyNotFoundException inside the send thread (crashing the application).
                        item.BackColor = Color.DarkRed
                        Me.ShowMessage($"{item.SubItems(1).Text}{Environment.NewLine}The destination '{destinationText}' does not exist anymore.", MessageBoxIcon.Error)
                        Continue For
                    End If
                    destinationDirectory = Me.directories.GetDirectory(destinationText)
                Else
                    destinationDirectory = destinationText.Trim()
                End If

                jobs.Add(New SendJob(item, item.SubItems(1).Text, destinationDirectory))

            Next

            Return jobs

        End Function

        ''' <summary>
        ''' Sends the files (runs on the send thread). The UI is updated through <see cref="Control.Invoke(System.Delegate)"/>.
        ''' </summary>
        ''' <param name="state">The <see cref="List(Of SendJob)"/> to process.</param>
        Private Sub Sendfiles(state As Object)

            Dim jobs As List(Of SendJob) = DirectCast(state, List(Of SendJob))
            Dim makeDirectories As Boolean = Me.makeDirs
            Dim overwrite As Boolean = Me.overwriteFiles
            Dim unexpectedError As Exception = Nothing

            Try
                For Each job As SendJob In jobs
                    Try
                        FileSender.SendFile(job.SourceFile, job.DestinationDirectory, makeDirectories, overwrite)
                        Me.Invoke(New Action(Of SendJob)(AddressOf Me.OnSendJobSucceeded), job)

                    Catch ex As Exception When TypeOf ex Is IOException OrElse
                                               TypeOf ex Is UnauthorizedAccessException OrElse
                                               TypeOf ex Is ArgumentException OrElse
                                               TypeOf ex Is NotSupportedException OrElse
                                               TypeOf ex Is Security.SecurityException
                        ' Expected per-file errors: reported, and the remaining files are still sent.
                        Me.Invoke(New Action(Of SendJob, Exception)(AddressOf Me.OnSendJobFailed), job, ex)

                    End Try
                Next

            Catch ex As Exception
                ' Unexpected errors are re-thrown on the UI thread (an unhandled exception in this thread would kill the process).
                unexpectedError = ex

            Finally
                Me.Invoke(New Action(AddressOf Me.OnSendCompleted))

            End Try

            If unexpectedError IsNot Nothing Then
                Me.BeginInvoke(New Action(Of Exception)(AddressOf Main.RethrowOnUIThread), unexpectedError)
            End If

        End Sub

        ''' <summary>
        ''' Re-throws an exception that occurred in the send thread on the UI thread.
        ''' </summary>
        ''' <param name="ex">The exception.</param>
        '''
        ''' <exception cref="InvalidOperationException">The worker reported an unexpected error.</exception>
        Private Shared Sub RethrowOnUIThread(ex As Exception)
            Throw New InvalidOperationException("Unexpected error while sending the files.", ex)
        End Sub

        ''' <summary>
        ''' Called on the UI thread when a file was sent.
        ''' </summary>
        ''' <param name="job">The job.</param>
        Private Sub OnSendJobSucceeded(job As SendJob)

            Me.ListView_Monitor.RemoveItem(job.Item)
            If Me.winampIsRunning AndAlso Me.winampFileIsLocal AndAlso
               String.Equals(Path.GetFileName(job.SourceFile), Path.GetFileName(Me.winampFile), StringComparison.OrdinalIgnoreCase) Then
                Me.RefreshQueueStatus()
            End If
            Me.completedCopies += 1
            Me.AdvanceSendProgress()

        End Sub

        ''' <summary>
        ''' Called on the UI thread when a file could not be sent.
        ''' </summary>
        ''' <param name="job">The job.</param>
        ''' <param name="ex">The error.</param>
        Private Sub OnSendJobFailed(job As SendJob, ex As Exception)

            If Me.playSoundError Then
                Me.Play_Sound(My.Resources._Error)
            End If

            TaskbarHelper.Status = TaskbarProgressBarState.Paused
            Me.ShowMessage($"{job.SourceFile}{Environment.NewLine}{ex.Message}", MessageBoxIcon.Error)
            job.Item.BackColor = Color.DarkRed
            job.Item.ForeColor = Color.WhiteSmoke
            TaskbarHelper.Status = TaskbarProgressBarState.Normal

            Me.AdvanceSendProgress()

        End Sub

        ''' <summary>
        ''' Advances the send progress (taskbar and window caption).
        ''' </summary>
        Private Sub AdvanceSendProgress()

            TaskbarHelper.CurrentValue += 1

            Dim percentage As Double = DisplayFormatter.CalculatePercentage(TaskbarHelper.CurrentValue, TaskbarHelper.MaximumValue, keepDecimals:=False)
            Me.Text = $"{ApplicationTitle} - {TaskbarHelper.CurrentValue}/{TaskbarHelper.MaximumValue} files. {percentage}%"

        End Sub

        ''' <summary>
        ''' Called on the UI thread when the send operation has finished.
        ''' </summary>
        Private Sub OnSendCompleted()

            ' The current value is reset BEFORE lowering the maximum value (it can be greater than 100).
            TaskbarHelper.CurrentValue = 0
            TaskbarHelper.MaximumValue = 100
            TaskbarHelper.Status = TaskbarProgressBarState.NoProgress

            Me.isSendingFiles = False
            Me.Text = ApplicationTitle

            If Me.playSoundSuccess AndAlso FileSender.BatchSucceeded(Me.requestedCopies, Me.completedCopies) Then
                Me.Play_Sound(My.Resources.Success)
            End If

            Me.ReIndex_ListView(Me.ListView_Monitor)

            Me.Enable_Controls({Me.GroupBox_WACC})
            If Me.ListView_Monitor.Items.Count <> 0 Then
                Me.Enable_Controls({Me.Button_Send})
            End If
            Me.RefreshQueueStatus(refreshQueue:=True)

            Me.ListView_Monitor.Enable_UndoRedo_Manager = True
            Me.Backup()

        End Sub

#End Region

#Region " Settings "

        ''' <summary>
        ''' Saves the settings when the "Save options" option is enabled.
        ''' </summary>
        Private Sub SaveSettingsIfEnabled()
            If Me.saveOptions Then
                Me.Save_Settings()
            End If
        End Sub

        ''' <summary>
        ''' Saves the settings into the INI file.
        ''' </summary>
        Private Sub Save_Settings()
            If Me.restoringPreferences Then Return

            Try
                INI_Manager.Set_Value(Me.iniFile, "SaveOptions", Me.saveOptions.ToString())
                INI_Manager.Set_Value(Me.iniFile, "TopMost", Me.CheckBox_TopMost.Checked.ToString())
                INI_Manager.Set_Value(Me.iniFile, "MakeDirs", Me.makeDirs.ToString())
                INI_Manager.Set_Value(Me.iniFile, "OverwriteFiles", Me.overwriteFiles.ToString())
                INI_Manager.Set_Value(Me.iniFile, "ShowDescriptions", Me.showDescriptions.ToString())
                INI_Manager.Set_Value(Me.iniFile, "PlaySoundSuccess", Me.playSoundSuccess.ToString())
                INI_Manager.Set_Value(Me.iniFile, "PlaySoundError", Me.playSoundError.ToString())
                INI_Manager.Set_Value(Me.iniFile, "ReFocusWinamp", Me.reFocusWinamp.ToString())
                INI_Manager.Set_Value(Me.iniFile, "CloseWinamp", Me.closeWinamp.ToString())
                INI_Manager.Set_Value(Me.iniFile, "HideGridLines", Me.hideGridLines.ToString())
                PlaybackPreferences.SaveLayout(Me.iniFile, Me.SelectedPlaybackLayout)
                INI_Manager.Set_Value(Me.iniFile, "AdvanceOnSeekEnd", Me.CheckBox_AdvanceOnSeekEnd.Checked.ToString())
                INI_Manager.Set_Value(Me.iniFile, "ShowDetails", Me.CheckBox_ShowDetails.Checked.ToString())
                INI_Manager.Set_Value(Me.iniFile, "ShowCoverArt", Me.CheckBox_ShowCoverArt.Checked.ToString())
                INI_Manager.Set_Value(Me.iniFile, "SnapWindow", Me.CheckBox_SnapWindow.Checked.ToString())
                INI_Manager.Set_Value(Me.iniFile, "FileNamesOnly", Me.CheckBox_FileNamesOnly.Checked.ToString())
                PlaybackPreferences.SaveTheme(Me.iniFile, Me.theme)
                INI_Manager.Set_Value(Me.iniFile, "GridlineColor", Main.ToInvariantString(Me.gridlineColor.ToArgb()))
                INI_Manager.Set_Value(Me.iniFile, "SoundsVolume", Main.ToInvariantString(Me.TrackBar_Options_Volume.Value))
                INI_Manager.Set_Value(Me.iniFile, "MonitorInterval", Main.ToInvariantString(CInt(Me.NumericUpDown_MonitorInterval.Value)))
                INI_Manager.Set_Value(Me.iniFile, "RecoveryInterval", Main.ToInvariantString(CInt(Me.NumericUpDown_RecoverInterval.Value)))

                ' Each hotkey is serialized from ITS OWN value (the "AddSong" hotkey used to be checked against the "Pause" hotkey).
                INI_Manager.Set_Value(Me.iniFile, "HotkeyPlay", HotkeySerializer.ToText(Me.hotkeyPlay))
                INI_Manager.Set_Value(Me.iniFile, "HotkeyPause", HotkeySerializer.ToText(Me.hotkeyPause))
                INI_Manager.Set_Value(Me.iniFile, "HotkeyStop", HotkeySerializer.ToText(Me.hotkeyStop))
                INI_Manager.Set_Value(Me.iniFile, "HotkeyPrevious", HotkeySerializer.ToText(Me.hotkeyPrevious))
                INI_Manager.Set_Value(Me.iniFile, "HotkeyNext", HotkeySerializer.ToText(Me.hotkeyNext))
                INI_Manager.Set_Value(Me.iniFile, "HotkeyAddSong", HotkeySerializer.ToText(Me.hotkeyAdd))

            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Me.ShowMessage($"The settings could not be saved:{Environment.NewLine}{Me.iniFile}{Environment.NewLine}{ex.Message}", MessageBoxIcon.Error)

            End Try

        End Sub

        ''' <summary>
        ''' Loads the settings from the INI file. Settings that are not present keep their default (designer) values.
        ''' </summary>
        Private Sub Load_Settings()

            Dim raw As String = Nothing
            Dim optionsAreSaved As Boolean = False

            Try
                If Not INI_Manager.TryGet_Value(Me.iniFile, "SaveOptions", raw) OrElse
                   Not SettingValueParser.ParseBoolean("SaveOptions", raw) Then
                    Return ' The options are not saved: the default values are used.
                End If
                optionsAreSaved = True

                If INI_Manager.TryGet_Value(Me.iniFile, "TopMost", raw) Then
                    Me.CheckBox_TopMost.Checked = SettingValueParser.ParseBoolean("TopMost", raw)
                End If

                If INI_Manager.TryGet_Value(Me.iniFile, "PlaySoundSuccess", raw) Then
                    Me.CheckBox_Play_Sound_Success.Checked = SettingValueParser.ParseBoolean("PlaySoundSuccess", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "PlaySoundError", raw) Then
                    Me.CheckBox_Play_Sound_Error.Checked = SettingValueParser.ParseBoolean("PlaySoundError", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "SoundsVolume", raw) Then
                    Me.TrackBar_Options_Volume.Value = SettingValueParser.ParseInt32("SoundsVolume", raw, Me.TrackBar_Options_Volume.MinValue, Me.TrackBar_Options_Volume.MaxValue)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "ShowDescriptions", raw) Then
                    Me.CheckBox_Show_Description.Checked = SettingValueParser.ParseBoolean("ShowDescriptions", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "ReFocusWinamp", raw) Then
                    Me.CheckBox_Focus_WinAmp.Checked = SettingValueParser.ParseBoolean("ReFocusWinamp", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "MakeDirs", raw) Then
                    Me.CheckBox_Make_Dirs.Checked = SettingValueParser.ParseBoolean("MakeDirs", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "OverwriteFiles", raw) Then
                    Me.CheckBox_Overwrite_Files.Checked = SettingValueParser.ParseBoolean("OverwriteFiles", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "CloseWinamp", raw) Then
                    Me.CheckBox_CloseWinAmp.Checked = SettingValueParser.ParseBoolean("CloseWinamp", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "HideGridLines", raw) Then
                    Me.CheckBox_HideGridLines.Checked = SettingValueParser.ParseBoolean("HideGridLines", raw)
                End If
                Me.SelectPlaybackLayout(PlaybackPreferences.ReadLayout(Me.iniFile))
                Me.CheckBox_AdvanceOnSeekEnd.Checked = PlaybackPreferences.ReadAdvanceOnSeekEnd(Me.iniFile)
                If INI_Manager.TryGet_Value(Me.iniFile, "FileNamesOnly", raw) Then
                    Me.CheckBox_FileNamesOnly.Checked = SettingValueParser.ParseBoolean("FileNamesOnly", raw)
                End If
                Me.CheckBox_ShowDetails.Checked = PlaybackPreferences.ReadShowDetails(Me.iniFile)
                If INI_Manager.TryGet_Value(Me.iniFile, "ShowCoverArt", raw) Then
                    Me.CheckBox_ShowCoverArt.Checked = SettingValueParser.ParseBoolean("ShowCoverArt", raw)
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "SnapWindow", raw) Then
                    Me.CheckBox_SnapWindow.Checked = SettingValueParser.ParseBoolean("SnapWindow", raw)
                End If
                Me.ComboBox_Theme.SelectedIndex = PlaybackPreferences.ReadTheme(Me.iniFile)
                If INI_Manager.TryGet_Value(Me.iniFile, "GridlineColor", raw) Then
                    Me.ApplyGridlineColor(Color.FromArgb(SettingValueParser.ParseInt32("GridlineColor", raw, Integer.MinValue, Integer.MaxValue)))
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "MonitorInterval", raw) Then
                    Me.NumericUpDown_MonitorInterval.Value = SettingValueParser.ParseInt32("MonitorInterval", raw, CInt(Me.NumericUpDown_MonitorInterval.Minimum), CInt(Me.NumericUpDown_MonitorInterval.Maximum))
                End If
                If INI_Manager.TryGet_Value(Me.iniFile, "RecoveryInterval", raw) Then
                    Me.NumericUpDown_RecoverInterval.Value = SettingValueParser.ParseInt32("RecoveryInterval", raw, CInt(Me.NumericUpDown_RecoverInterval.Minimum), CInt(Me.NumericUpDown_RecoverInterval.Maximum))
                End If

                Me.LoadHotkeySetting("HotkeyPlay", Me.ComboBox_Hotkey_Play)
                Me.LoadHotkeySetting("HotkeyPause", Me.ComboBox_Hotkey_Pause)
                Me.LoadHotkeySetting("HotkeyStop", Me.ComboBox_Hotkey_Stop)
                Me.LoadHotkeySetting("HotkeyPrevious", Me.ComboBox_Hotkey_Previous)
                Me.LoadHotkeySetting("HotkeyNext", Me.ComboBox_Hotkey_Next)
                Me.LoadHotkeySetting("HotkeyAddSong", Me.ComboBox_Hotkey_AddSong)

            Catch ex As Exception When TypeOf ex Is InvalidDataException OrElse TypeOf ex Is FormatException
                ' A corrupt setting no longer crashes the application with an InvalidCastException:
                ' the user is told exactly which value is wrong. The remaining settings keep their default values.
                Me.ShowMessage($"The settings file contains an invalid value and was only partially loaded:{Environment.NewLine}{Me.iniFile}{Environment.NewLine}{Environment.NewLine}{ex.Message}", MessageBoxIcon.Warning)
            End Try

            If optionsAreSaved Then
                Me.CheckBox_Save_Options.Checked = True
            End If

        End Sub

        ''' <summary>
        ''' Loads a hotkey setting into its combo box.
        ''' </summary>
        ''' <param name="settingName">The setting name.</param>
        ''' <param name="combo">The hotkey combo box.</param>
        Private Sub LoadHotkeySetting(settingName As String, combo As ComboBox)
            Dim raw As String = Nothing
            If INI_Manager.TryGet_Value(Me.iniFile, settingName, raw) Then
                combo.Text = HotkeySerializer.ToText(HotkeySerializer.Parse(raw))
            End If
        End Sub

        ''' <summary>
        ''' Applies the grid-line color to the list views and to the color preview.
        ''' </summary>
        ''' <param name="color">The color.</param>
        Private Sub ApplyGridlineColor(color As Color)
            Me.gridlineColor = color
            Me.ListView_Monitor.GridLineColor = color
            Me.ListView_Sendto.GridLineColor = color
            Me.PictureBox_GridlineColor.BackColor = color
        End Sub

        ''' <summary>
        ''' Saves the "Send to" directories into the INI file.
        ''' </summary>
        Private Sub SaveDirectories()
            INI_Manager.Set_Value(Me.iniFile, "Directories", Me.directories.Serialize())
        End Sub

        ''' <summary>
        ''' Loads the "Send to" directories from the INI file and refreshes the related controls.
        ''' </summary>
        Private Sub Load_Directories()

            Dim raw As String = Nothing
            If Not INI_Manager.TryGet_Value(Me.iniFile, "Directories", raw) Then
                raw = String.Empty ' No directories were saved yet.
            End If

            Try
                Me.directories = SendToDirectoryCollection.Parse(raw)
            Catch ex As FormatException
                Me.ShowMessage($"The saved directories are corrupt and were not loaded:{Environment.NewLine}{ex.Message}", MessageBoxIcon.Error)
                Me.directories = New SendToDirectoryCollection()
            End Try

            Dim selectedDestination As String = Me.GetConfirmedDestinationText()
            If Me.ComboBox_Sendto.DroppedDown Then Me.ComboBox_Sendto.DroppedDown = False
            Me.destinationSelection.Complete(selectedDestination)
            Me.ComboBox_Sendto.Items.Clear()

            Dim fillListView As Boolean = Not Me.ListView_Sendto.Enable_UndoRedo_Manager
            If fillListView Then
                Me.ListView_Sendto.Items.Clear()
            End If

            For Each entry As SendToDirectoryEntry In Me.directories.GetSortedByDescription()

                Me.ComboBox_Sendto.Items.Add(If(Me.showDescriptions, entry.Description, Main.PadDirectory(entry.Directory)))

                If fillListView Then
                    Me.ListView_Sendto.AddItem(Main.CreateSendtoItem(Me.ListView_Sendto.Items.Count + 1, entry))
                End If

            Next

            ' The selection is kept when it still exists (it used to be lost on every reload).
            Dim selectedIndex As Integer = Me.ComboBox_Sendto.FindStringExact(selectedDestination)
            If selectedIndex >= 0 Then
                Me.ComboBox_Sendto.SelectedIndex = selectedIndex
            End If

            Me.RemapMonitorDestinations()
            Me.RefreshQueueStatus(refreshQueue:=True)

        End Sub

        ''' <summary>
        ''' Converts the destination of the monitor items between descriptions and directories,
        ''' according to the "Show descriptions" option.
        ''' </summary>
        Private Sub RemapMonitorDestinations()

            For Each item As ListViewItem In Me.ListView_Monitor.Items

                Dim destination As String = item.SubItems(2).Text

                If Me.showDescriptions Then
                    If Me.directories.ContainsDirectory(destination.Trim()) AndAlso Not Me.directories.ContainsDescription(destination) Then
                        item.SubItems(2).Text = Me.directories.GetDescription(destination.Trim())
                    End If
                Else
                    If Me.directories.ContainsDescription(destination) AndAlso Not Me.directories.ContainsDirectory(destination.Trim()) Then
                        item.SubItems(2).Text = Main.PadDirectory(Me.directories.GetDirectory(destination))
                    End If
                End If

            Next

        End Sub

#End Region

#Region " Hotkey Helpers "

        ''' <summary>
        ''' Gets the hotkeys currently assigned to the actions.
        ''' </summary>
        ''' <returns>The hotkeys (unassigned ones are <see cref="Keys.None"/>).</returns>
        Private Function GetAssignedHotkeys() As Keys()
            Return {Me.hotkeyPlay, Me.hotkeyPause, Me.hotkeyStop, Me.hotkeyPrevious, Me.hotkeyNext, Me.hotkeyAdd}
        End Function

        ''' <summary>
        ''' Determines whether the key is assigned to an action other than the one of the specified combo box.
        ''' </summary>
        ''' <param name="key">The key.</param>
        ''' <param name="combo">The hotkey combo box being changed.</param>
        ''' <returns><see langword="True"/> if the key is already used by another action; otherwise, <see langword="False"/>.</returns>
        Private Function IsHotkeyAssignedToOtherAction(key As Keys, combo As ComboBox) As Boolean
            Return (combo IsNot Me.ComboBox_Hotkey_Play AndAlso key = Me.hotkeyPlay) OrElse
                   (combo IsNot Me.ComboBox_Hotkey_Pause AndAlso key = Me.hotkeyPause) OrElse
                   (combo IsNot Me.ComboBox_Hotkey_Stop AndAlso key = Me.hotkeyStop) OrElse
                   (combo IsNot Me.ComboBox_Hotkey_Previous AndAlso key = Me.hotkeyPrevious) OrElse
                   (combo IsNot Me.ComboBox_Hotkey_Next AndAlso key = Me.hotkeyNext) OrElse
                   (combo IsNot Me.ComboBox_Hotkey_AddSong AndAlso key = Me.hotkeyAdd)
        End Function

        ''' <summary>
        ''' Assigns a hotkey to the action of the specified combo box.
        ''' </summary>
        ''' <param name="combo">The hotkey combo box.</param>
        ''' <param name="key">The key.</param>
        '''
        ''' <exception cref="ArgumentException">The specified combo box does not represent a hotkey.</exception>
        Private Sub SetHotkey(combo As ComboBox, key As Keys)

            If combo Is Me.ComboBox_Hotkey_Play Then
                Me.hotkeyPlay = key
            ElseIf combo Is Me.ComboBox_Hotkey_Pause Then
                Me.hotkeyPause = key
            ElseIf combo Is Me.ComboBox_Hotkey_Stop Then
                Me.hotkeyStop = key
            ElseIf combo Is Me.ComboBox_Hotkey_Previous Then
                Me.hotkeyPrevious = key
            ElseIf combo Is Me.ComboBox_Hotkey_Next Then
                Me.hotkeyNext = key
            ElseIf combo Is Me.ComboBox_Hotkey_AddSong Then
                Me.hotkeyAdd = key
            Else
                Throw New ArgumentException($"The control is not a hotkey combo box: {combo.Name}", NameOf(combo))
            End If

        End Sub

        ''' <summary>
        ''' Determines whether the focused control is an editable text box.
        ''' </summary>
        ''' <returns><see langword="True"/> if the user is typing in an editable text box; otherwise, <see langword="False"/>.</returns>
        Private Function IsTypingInTextBox() As Boolean
            Dim focused As Control = Me.ActiveControl
            While TypeOf focused Is ContainerControl AndAlso DirectCast(focused, ContainerControl).ActiveControl IsNot Nothing
                focused = DirectCast(focused, ContainerControl).ActiveControl
            End While
            Dim textBox As TextBoxBase = TryCast(focused, TextBoxBase)
            Return textBox IsNot Nothing AndAlso Not textBox.ReadOnly
        End Function

#End Region

#Region " General Helpers "

        ''' <summary>
        ''' Re-assigns the text of a text box, so its validation (TextChanged) runs again.
        ''' </summary>
        ''' <param name="textBox">The text box.</param>
        Private Sub Refresh_Textbox_Text(textBox As TextBox)

            Dim tempText As String = textBox.Text
            textBox.Clear()
            textBox.Text = tempText

        End Sub

        ''' <summary>
        ''' Enables or disables the "Add" button of the "Send to" page.
        ''' </summary>
        Private Sub UpdateSendtoAddButtonState()
            Me.Button_Sendto_Add.Enabled = Me.textBoxSendtoDescriptionIsReady AndAlso Me.textBoxSendtoDirectoryIsReady
        End Sub

        ''' <summary>
        ''' Shows a status text in a label.
        ''' </summary>
        ''' <param name="label">The label.</param>
        ''' <param name="text">The text.</param>
        ''' <param name="isError">If <see langword="True"/>, the text is shown with the error color.</param>
        Private Sub SetStatus(label As Label, text As String, isError As Boolean)
            label.Text = text
            label.ForeColor = If(isError, Appearance.ThemePalette.ErrorText, Appearance.ThemePalette.Accent)
        End Sub

        ''' <summary>
        ''' Disables the specified controls.
        ''' </summary>
        ''' <param name="controls">The controls.</param>
        Private Sub Disable_Controls(controls As Control())
            For Each ctrl As Control In controls
                ctrl.Enabled = False
            Next
        End Sub

        ''' <summary>
        ''' Enables the specified controls.
        ''' </summary>
        ''' <param name="controls">The controls.</param>
        Private Sub Enable_Controls(controls As Control())
            For Each ctrl As Control In controls
                ctrl.Enabled = True
            Next
        End Sub

        ''' <summary>
        ''' Shows a message box centered on this form.
        ''' </summary>
        ''' <param name="text">The text.</param>
        ''' <param name="icon">The icon.</param>
        Private Sub ShowMessage(text As String, icon As MessageBoxIcon)
            Using New CenteredMessageBox(Me)
                MessageBox.Show(Me, text, Me.Text, MessageBoxButtons.OK, icon)
            End Using
        End Sub

        ''' <summary>
        ''' Asks a Yes/No question in a message box centered on this form.
        ''' </summary>
        ''' <param name="text">The question.</param>
        ''' <returns><see langword="True"/> if the user answered Yes; otherwise, <see langword="False"/>.</returns>
        Private Function AskYesNo(text As String) As Boolean
            Using New CenteredMessageBox(Me)
                Return MessageBox.Show(Me, text, Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
            End Using
        End Function

        ''' <summary>
        ''' Plays a wav sound.
        ''' </summary>
        ''' <param name="sound">The sound (a WAV resource stream). Ownership is transferred to this method.</param>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Private Sub Play_Sound(sound As UnmanagedMemoryStream)

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(sound)
#Else
            If sound Is Nothing Then
                Throw New ArgumentNullException(NameOf(sound))
            End If
#End If

            ' The previous player and its streams are disposed (the streams used to leak on every sound).
            Me.wave.Dispose()
            Me.DisposeCurrentSound()

            Me.waveSource = sound
            Me.waveStream = New BlockAlignReductionStream(WaveFormatConversionStream.CreatePcmStream(New WaveFileReader(sound)))

            Me.wave = New WaveOut
            Me.wave.Init(Me.waveStream)
            Me.wave.Volume = Me.soundVolume
            Me.wave.Play()

        End Sub

        ''' <summary>
        ''' Disposes the streams of the last played sound.
        ''' </summary>
        Private Sub DisposeCurrentSound()
            If Me.waveStream IsNot Nothing Then
                Me.waveStream.Dispose()
                Me.waveStream = Nothing
            End If
            If Me.waveSource IsNot Nothing Then
                Me.waveSource.Dispose()
                Me.waveSource = Nothing
            End If
        End Sub

        ''' <summary>Coalesces theme selections until native input processing finishes.</summary>
        Private Sub QueueThemeChange()
            If Me.themeChangePending OrElse Me.Disposing OrElse Me.IsDisposed Then Return
            Me.themeChangePending = True
            Me.BeginInvoke(New MethodInvoker(AddressOf Me.ApplyPendingTheme))
        End Sub

        ''' <summary>Locks the selector until all controls finish changing appearance.</summary>
        Private Sub ApplyPendingTheme()
            If Me.Disposing OrElse Me.IsDisposed Then Return
            Dim restoreFocus As Boolean = Me.ComboBox_Theme.Focused
            Me.ComboBox_Theme.Enabled = False
            Try
                Me.theme = Me.ComboBox_Theme.SelectedIndex
                Me.Load_Theme(Me.theme)
                Me.SaveSettingsIfEnabled()
            Finally
                Me.ComboBox_Theme.Enabled = True
                If restoreFocus AndAlso Me.ComboBox_Theme.CanFocus Then Me.ComboBox_Theme.Focus()
                Me.themeChangePending = False
            End Try
        End Sub

        ''' <summary>
        ''' Applies a theme.
        ''' </summary>
        ''' <param name="themeIndex">Display index of the selected palette.</param>
        ''' <exception cref="ArgumentOutOfRangeException">Thrown when the theme index is unknown.</exception>
        Private Sub Load_Theme(themeIndex As Integer)
            Select Case themeIndex
                Case 0 To 7
                    Appearance.ThemePalette.Index = themeIndex
                    Me.usesDarkSurface = Appearance.ThemePalette.IsDark
                    Me.BackColor = Appearance.ThemePalette.Surface
                    Me.ForeColor = Appearance.ThemePalette.Text
                    Appearance.ThemeApplicator.Apply(Me.TabControl1, True)
                    Appearance.ThemeApplicator.Apply(Me.Panel_WindowOptions, True)
                    Appearance.ThemeApplicator.Apply(Me.Panel_Compact, True)
                    Me.ApplyDarkTitleBar(Me)
                    Me.ApplyGridlineColor(Me.gridlineColor)
                    Appearance.ThemeApplicator.ApplyQueueStatusColors(Me.Label_Status, Me.SongTitleLabel)
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(themeIndex), themeIndex, "Unknown theme.")
            End Select
        End Sub

        ''' <summary>
        ''' Activates the main window of the specified process.
        ''' </summary>
        ''' <param name="processName">Name of the process (with or without the ".exe" extension).</param>
        ''' <returns><see langword="True"/> if the process was found and activated; otherwise, <see langword="False"/>.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Private Function App_Activate(processName As String) As Boolean

#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(processName)
#Else
            If processName Is Nothing Then
                Throw New ArgumentNullException(NameOf(processName))
            End If
#End If

            If processName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) Then
                processName = processName.Substring(0, processName.Length - 4)
            End If

            Dim processes As Process() = Process.GetProcessesByName(processName)
            Try
                If processes.Length = 0 Then
                    Return False
                End If
                Interaction.AppActivate(processes(0).Id)
                Return True
            Finally
                For Each p As Process In processes
                    p.Dispose()
                Next
            End Try

        End Function

        ''' <summary>
        ''' Re-numbers the items of a list view.
        ''' </summary>
        ''' <param name="listView">The list view.</param>
        ''' <param name="column">The column that contains the number.</param>
        Private Sub ReIndex_ListView(listView As ListView, Optional column As Integer = 0)

            Dim index As Integer = 0
            For Each item As ListViewItem In listView.Items
                index += 1
                item.SubItems(column).Text = Main.ToInvariantString(index)
            Next

        End Sub

        ''' <summary>Selects a file, or opens a folder, in Windows Explorer.</summary>
        ''' <param name="fileOrFolder">The file or folder.</param>
        ''' <returns>True when the request succeeds, or false after reporting an error.</returns>
        Private Function Open_In_Explorer(fileOrFolder As String) As Boolean

            Dim target As String = fileOrFolder.Trim()
            If target.Length > 3 AndAlso target.EndsWith("\", StringComparison.Ordinal) Then
                target = target.Substring(0, target.Length - 1)
            End If

            Dim errorText As String
            If File.Exists(target) Then
                Dim result As Integer = SelectFileInExplorer(Path.GetFullPath(target))
                If result >= 0 Then Return True
                errorText = $"Couldn't select {target} in File Explorer (0x{result:X8})."
            ElseIf Directory.Exists(target) Then
                Main.StartProcess("explorer.exe", $"""{Path.GetFullPath(target)}""")
                Return True
            Else
                errorText = $"{target} doesn't exist."
            End If

            If Me.playSoundError Then
                Me.Play_Sound(My.Resources._Error)
            End If
            Me.ShowMessage(errorText, MessageBoxIcon.Error)
            Return False

        End Function

        ''' <summary>Asks the Shell to select the file in its parent folder, reusing an existing Explorer view when available.</summary>
        ''' <param name="fullPath">The absolute path of the file to select.</param>
        ''' <returns>The HRESULT from resolving or selecting the Shell item.</returns>
        Private Shared Function SelectFileInExplorer(fullPath As String) As Integer
            ' WinForms manages OLE initialization for the UI thread.
            Application.OleRequired()

            Dim itemIdList As IntPtr = IntPtr.Zero
            Dim attributes As UInteger
            Try
                Dim result As Integer = SHParseDisplayName(fullPath, IntPtr.Zero, itemIdList, 0UI, attributes)
                If result < 0 Then Return result

                ' With zero child items, the absolute PIDL identifies the file itself.
                Return SHOpenFolderAndSelectItems(itemIdList, 0UI, IntPtr.Zero, 0UI)
            Finally
                Marshal.FreeCoTaskMem(itemIdList)
            End Try
        End Function

        ''' <summary>Resolves a Unicode file path to an absolute Shell item ID list.</summary>
        ''' <param name="displayName">The Unicode parsing name.</param>
        ''' <param name="bindingContext">Optional COM binding context.</param>
        ''' <param name="itemIdList">Receives the absolute item ID list allocated by the COM task allocator.</param>
        ''' <param name="attributesIn">Mask of Shell attributes to query.</param>
        ''' <param name="attributesOut">Receives the requested Shell attributes.</param>
        ''' <returns>The HRESULT returned by the Shell.</returns>
        <DllImport("shell32.dll", ExactSpelling:=True, CharSet:=CharSet.Unicode)>
        Private Shared Function SHParseDisplayName(displayName As String, bindingContext As IntPtr, ByRef itemIdList As IntPtr,
                                                   attributesIn As UInteger, ByRef attributesOut As UInteger) As Integer
        End Function

        ''' <summary>Asks Explorer to select a Shell item.</summary>
        ''' <param name="itemIdList">The absolute item ID list of the file when itemCount is zero.</param>
        ''' <param name="itemCount">Number of relative selection items supplied.</param>
        ''' <param name="items">Pointer to the relative item array, or zero for an absolute file item.</param>
        ''' <param name="flags">Selection flags.</param>
        ''' <returns>The HRESULT returned by the Shell.</returns>
        <DllImport("shell32.dll", ExactSpelling:=True)>
        Private Shared Function SHOpenFolderAndSelectItems(itemIdList As IntPtr, itemCount As UInteger,
                                                          items As IntPtr, flags As UInteger) As Integer
        End Function

        ''' <summary>
        ''' Scrolls a track-bar with the keyboard, keeping the value inside its range.
        ''' </summary>
        ''' <param name="trackBar">The track-bar.</param>
        ''' <param name="key">The arrow key.</param>
        '''
        ''' <exception cref="ArgumentOutOfRangeException">The supplied key is not an arrow key.</exception>
        Private Sub MakeScroll_TrackBar(trackBar As gTrackBar.gTrackBar, key As Keys)

            Dim smallChange As Integer
            Dim largeChange As Integer

            If trackBar Is Me.GTrackBar_Volume Then
                smallChange = Me.trackBarVolumeSmallChange
                largeChange = Me.trackBarVolumeLargeChange
            Else
                smallChange = Me.trackBarPositionSmallChange
                largeChange = Me.trackBarPositionLargeChange
            End If

            Dim newValue As Integer
            Select Case key
                Case Keys.Left
                    newValue = trackBar.Value - smallChange
                Case Keys.Right
                    newValue = trackBar.Value + smallChange
                Case Keys.Up
                    newValue = trackBar.Value + largeChange
                Case Keys.Down
                    newValue = trackBar.Value - largeChange
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(key), key, "Only the arrow keys scroll the track-bars.")
            End Select

            trackBar.Value = Math.Max(trackBar.MinValue, Math.Min(trackBar.MaxValue, newValue))

        End Sub

#End Region

#Region " Recovery "

        ''' <summary>
        ''' Saves the monitor list into the recovery file (or deletes the file when the list is empty).
        ''' </summary>
        Private Sub Backup()

            Try
                If Me.ListView_Monitor.Items.Count = 0 Then
                    RecoveryStore.Delete(Me.recoveryFile)
                    Return
                End If

                Dim entries As New List(Of RecoveryEntry)
                For Each item As ListViewItem In Me.ListView_Monitor.Items
                    entries.Add(New RecoveryEntry(item.SubItems(1).Text, item.SubItems(2).Text))
                Next
                RecoveryStore.Save(Me.recoveryFile, entries)

            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                ' Showing this on every backup attempt would be unusable: the automatic backup is stopped and the user is told why.
                Me.RecoveryTimer.Stop()
                Me.ShowMessage($"The recovery file could not be written, so the automatic backup was disabled:{Environment.NewLine}{Me.recoveryFile}{Environment.NewLine}{ex.Message}", MessageBoxIcon.Warning)

            End Try

        End Sub

        ''' <summary>
        ''' Offers to recover the monitor list saved before an unexpected shutdown.
        ''' </summary>
        Private Sub Recover()

            If Not File.Exists(Me.recoveryFile) Then
                Return
            End If

            If Me.AskYesNo($"An error occurred during the last session.{Environment.NewLine}{Environment.NewLine}Would you like to recover the files?") Then

                Try
                    ' Plain-text format: the former BinaryFormatter deserialization of this file was insecure.
                    Dim entries As List(Of RecoveryEntry) = RecoveryStore.Load(Me.recoveryFile)
                    For Each entry As RecoveryEntry In entries
                        Me.ListView_Monitor.Items.Add(Main.CreateMonitorItem(Me.ListView_Monitor.Items.Count + 1, entry.SourceFile, entry.Destination))
                    Next

                    Me.ShowMessage("Files recovered.", MessageBoxIcon.Information)
                    Me.Button_Send.Enabled = Me.ListView_Monitor.Items.Count <> 0

                Catch ex As InvalidDataException
                    Me.ShowMessage($"The recovery file is not valid and cannot be recovered:{Environment.NewLine}{ex.Message}", MessageBoxIcon.Error)

                End Try

            End If

            RecoveryStore.Delete(Me.recoveryFile)

        End Sub

#End Region

#Region " Shared Helpers "

        ''' <summary>
        ''' Gets the name of the current process.
        ''' </summary>
        ''' <returns>The process name.</returns>
        Private Shared Function GetProcessName() As String
            Using current As Process = Process.GetCurrentProcess()
                Return current.ProcessName
            End Using
        End Function

        ''' <summary>
        ''' Starts a process and releases its handle.
        ''' </summary>
        ''' <param name="fileName">The file name or URL.</param>
        ''' <param name="arguments">The arguments, or <see langword="Nothing"/>.</param>
        Private Shared Sub StartProcess(fileName As String, arguments As String)
            Dim started As Process = If(arguments Is Nothing, Process.Start(fileName), Process.Start(fileName, arguments))
            ' Process.Start returns Nothing when the document was opened by an existing process (e.g. a browser tab).
            started?.Dispose()
        End Sub

        ''' <summary>
        ''' Converts an integer to a string using the invariant culture.
        ''' </summary>
        ''' <param name="value">The value.</param>
        ''' <returns>The string representation.</returns>
        Private Shared Function ToInvariantString(value As Integer) As String
            Return value.ToString(Globalization.CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Pads a directory with one space on each side (the way directories are shown in the lists).
        ''' </summary>
        ''' <param name="directory">The directory.</param>
        ''' <returns>The padded directory.</returns>
        Private Shared Function PadDirectory(directory As String) As String
            Return $" {directory} "
        End Function

        ''' <summary>
        ''' Creates an item of the monitor list.
        ''' </summary>
        ''' <param name="index">The 1-based index shown in the first column.</param>
        ''' <param name="songFile">The full path of the song.</param>
        ''' <param name="destination">The destination (description or padded directory).</param>
        ''' <returns>The new item.</returns>
        Private Shared Function CreateMonitorItem(index As Integer, songFile As String, destination As String) As ListViewItem
            Dim item As New ListViewItem(Main.ToInvariantString(index))
            item.SubItems.Add(songFile)
            item.SubItems.Add(destination)
            Return item
        End Function

        ''' <summary>
        ''' Creates an item of the "Send to" list.
        ''' </summary>
        ''' <param name="index">The 1-based index shown in the first column.</param>
        ''' <param name="entry">The directory entry.</param>
        ''' <returns>The new item.</returns>
        Private Shared Function CreateSendtoItem(index As Integer, entry As SendToDirectoryEntry) As ListViewItem
            Dim item As New ListViewItem(Main.ToInvariantString(index))
            item.SubItems.Add(entry.Description)
            item.SubItems.Add(Main.PadDirectory(entry.Directory))
            Return item
        End Function

        ''' <summary>
        ''' Sorts a list view by a column and returns the sort order to use on the next click.
        ''' </summary>
        ''' <param name="listView">The list view.</param>
        ''' <param name="column">The column index.</param>
        ''' <param name="order">The sort order to apply now.</param>
        ''' <returns>The opposite sort order.</returns>
        Private Shared Function SortByColumn(listView As ListView, column As Integer, order As SortOrder) As SortOrder
            listView.ListViewItemSorter = New SortListView(column, order)
            listView.Sort()
            Return If(order = SortOrder.Ascending, SortOrder.Descending, SortOrder.Ascending)
        End Function

#End Region

#End Region

#Region " DWM API & Dark Mode "

        ''' <summary>Applies a Desktop Window Manager attribute to the specified window.</summary>
        ''' <param name="hwnd">Target window handle.</param>
        ''' <param name="attr">Window attribute identifier.</param>
        ''' <param name="attrValue">Requested attribute value.</param>
        ''' <param name="attrSize">Size of the attribute value in bytes.</param>
        ''' <returns>The HRESULT returned by DWM.</returns>
        <System.Runtime.InteropServices.DllImport("dwmapi.dll", PreserveSig:=True)>
        Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef attrValue As Integer, attrSize As Integer) As Integer
        End Function

        ''' <summary>
        ''' Applies the selected title bar palette when Windows creates or replaces the handle.
        ''' </summary>
        ''' <param name="e">An EventArgs that contains the event data.</param>
        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            Me.ApplyDarkTitleBar(Me)
        End Sub

        ''' <summary>
        ''' Applies the current theme's caption colors to a form with a native handle.
        ''' </summary>
        ''' <param name="window">The form whose title bar should use the current palette.</param>
        Private Sub ApplyDarkTitleBar(window As Form)

            Dim hwnd As IntPtr = window.Handle

            Dim useDarkMode As Integer = If(Me.usesDarkSurface, 1, 0)
            Dim attributeSize As Integer = System.Runtime.InteropServices.Marshal.SizeOf(Of Integer)()

            ' DWMWA_USE_IMMERSIVE_DARK_MODE (Windows 10 version 2004 and later)
            Const DWMWA_USE_IMMERSIVE_DARK_MODE As Integer = 20
            Dim result As Integer = DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, useDarkMode, attributeSize)

            ' If the API call fails, fallback to DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 (Windows 10 versions 1809 to 1909)
            If result <> 0 Then
                Const DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 As Integer = 19
                result = DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, useDarkMode, attributeSize)
            End If
            If result <> 0 Then Return

            ' Windows 11 supports explicit caption colors. Earlier versions use immersive mode.
            Dim caption As Integer = ColorTranslator.ToWin32(Appearance.ThemePalette.Surface)
            Dim ink As Integer = ColorTranslator.ToWin32(Appearance.ThemePalette.Text)
            If DwmSetWindowAttribute(hwnd, 35, caption, attributeSize) = 0 Then
                DwmSetWindowAttribute(hwnd, 36, ink, attributeSize)
            ElseIf window.Visible Then
                ' Windows 10 caches the active frame. Refresh its state without moving focus.
                Const WmNcActivate As Integer = &H86
                Dim active As Boolean = Form.ActiveForm Is window
                Appearance.NativePainting.SendMessage(hwnd, WmNcActivate, New IntPtr(If(active, 0, 1)), New IntPtr(-1))
                Appearance.NativePainting.SendMessage(hwnd, WmNcActivate, New IntPtr(If(active, 1, 0)), IntPtr.Zero)
            End If
            Appearance.NativePainting.RefreshFrame(window)
            If window.Visible Then window.Update()
        End Sub

#End Region
    End Class

End Namespace
