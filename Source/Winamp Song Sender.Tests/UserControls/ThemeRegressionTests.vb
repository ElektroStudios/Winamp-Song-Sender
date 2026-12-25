Option Explicit On
Option Strict On
Option Infer Off

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Reflection
Imports System.Runtime.ExceptionServices
Imports System.Threading
Imports System.Windows.Forms
Imports Winamp_Song_Sender
Imports Winamp_Song_Sender.Appearance
Imports Winamp_Song_Sender.Core
Imports Winamp_Song_Sender.Tools
Imports Xunit

Namespace UserControls

    ''' <summary>Exercises theme changes and native handle lifecycle on Windows.</summary>
    Public NotInheritable Class ThemeRegressionTests

        ''' <summary>Exercises the real compact layout without loading settings, recovery data or a player.</summary>
        Private NotInheritable Class CompactRegressionForm
            Inherits Winamp_Song_Sender.UserInterface.Main

            ''' <summary>Initializes a new instance of the <see cref="CompactRegressionForm"/> class.</summary>
            Public Sub New()
                MyBase.New()
            End Sub

            ''' <summary>Skips the normal startup handlers so no external state is loaded or monitored.</summary>
            ''' <param name="e">Load notification.</param>
            Protected Overrides Sub OnLoad(e As EventArgs)
                ' The test initializes only the layout and its resize subscription.
            End Sub

            ''' <summary>Skips recovery-file deletion and player shutdown when closing the test window.</summary>
            ''' <param name="e">Closing notification.</param>
            Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
                ' The normal FormClosed handler still disposes the timers and sound player.
            End Sub
        End Class

        ''' <summary>Verifies that minimizing never locks the compact window to its caption height.</summary>
        ''' <param name="topMost">Whether the compact window remains above other windows.</param>
        <Theory>
        <InlineData(False)>
        <InlineData(True)>
        Public Sub CompactLayoutSurvivesMinimizedMetadataChanges(topMost As Boolean)
            RunOnSta(
                Sub()
                    Dim mainType As Type = GetType(Winamp_Song_Sender.UserInterface.Main)
                    Const flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                    Using form As New CompactRegressionForm() With {.ShowInTaskbar = False}
                        ' Suppress preference writes and interval handlers without starting the application.
                        mainType.GetField("restoringPreferences", flags).SetValue(form, True)
                        Try
                            form.Show()
                            form.ComboBox_ControllerLayout.Items.AddRange(PlaybackChoice.Menu())
                            form.ComboBox_ControllerLayout.SelectedIndex = 0
                            mainType.GetMethod("InitializePlaylistPositionLabel", flags).Invoke(form, Nothing)
                            mainType.GetField("expandedPlaybackTop", flags).SetValue(form, form.GroupBox_WACC.Top)
                            mainType.GetField("expandedMinimumHeight", flags).SetValue(form, form.MinimumSize.Height)
                            mainType.GetMethod("InitializeCoverArt", flags).Invoke(form, Nothing)
                            Dim resize As EventHandler = DirectCast(System.Delegate.CreateDelegate(
                                GetType(EventHandler), form, mainType.GetMethod("DetailsWindowResized", flags)), EventHandler)
                            AddHandler form.Resize, resize
                            form.CheckBox_TopMost.Checked = topMost
                            form.Button_CompactMode.PerformClick()
                            Assert.True(form.Panel_Compact.Visible)
                            form.Width += 160

                            Dim setAudio As MethodInfo = mainType.GetMethod("SetHeaderAudioMetadata", flags)
                            Dim setPlaylist As MethodInfo = mainType.GetMethod("SetPlaylistPosition", flags)
                            setAudio.Invoke(form, New Object() {"192 kbps", "192 kbps"})
                            setPlaylist.Invoke(form, New Object() {0, 100})
                            Dim counter As Label = DirectCast(form.Panel_Compact.Controls("Label_PlaylistPosition"), Label)
                            Dim normalSize As Size = form.ClientSize
                            Dim minimum As Size = form.MinimumSize
                            Dim maximum As Size = form.MaximumSize
                            Dim playbackBounds As Rectangle = form.GroupBox_WACC.Bounds
                            Dim seekBounds As Rectangle = form.GTrackBar_TrackPosition.Bounds

                            form.WindowState = FormWindowState.Minimized
                            Assert.Equal(FormWindowState.Minimized, form.WindowState)
                            setAudio.Invoke(form, New Object() {"256 kbps", "256 kbps"})
                            setPlaylist.Invoke(form, New Object() {1, 100})
                            setAudio.Invoke(form, New Object() {"320 kbps", "320 kbps"})
                            setPlaylist.Invoke(form, New Object() {2, 100})
                            Assert.Equal(minimum, form.MinimumSize)
                            Assert.Equal(maximum, form.MaximumSize)
                            Assert.Equal(playbackBounds, form.GroupBox_WACC.Bounds)
                            Assert.Equal("192 kbps", form.Label_Info_Value.Text)
                            Assert.Equal("1 / 100", counter.Text)

                            form.WindowState = FormWindowState.Normal
                            Assert.Equal(normalSize, form.ClientSize)
                            Assert.Equal("320 kbps", form.Label_Info_Value.Text)
                            Assert.Equal("3 / 100", counter.Text)
                            Assert.Equal(seekBounds, form.GTrackBar_TrackPosition.Bounds)
                            Assert.Equal(form.Height, form.MinimumSize.Height)
                            Assert.Equal(form.Height, form.MaximumSize.Height)
                            Assert.True(form.Button_Send.Bottom <= form.Panel_Compact.ClientSize.Height)

                            ' A playback preset change must also be deferred and applied on restoration.
                            form.WindowState = FormWindowState.Minimized
                            form.ComboBox_ControllerLayout.SelectedItem = form.ComboBox_ControllerLayout.Items.Cast(Of PlaybackChoice)().Single(
                                Function(choice As PlaybackChoice) choice.Id = PlaybackLayout.TransportAboveStack)
                            Assert.Equal(seekBounds, form.GTrackBar_TrackPosition.Bounds)
                            Assert.Equal(minimum, form.MinimumSize)
                            Assert.Equal(maximum, form.MaximumSize)
                            form.WindowState = FormWindowState.Normal
                            Assert.Equal(normalSize.Width, form.ClientSize.Width)
                            Assert.True(form.GTrackBar_TrackPosition.Top > seekBounds.Top,
                                        "The restored layout must place the seek rail below the transport row.")
                            Assert.Equal(form.Height, form.MinimumSize.Height)
                            Assert.Equal(form.Height, form.MaximumSize.Height)
                            Assert.True(form.Button_Send.Bottom <= form.Panel_Compact.ClientSize.Height)

                            ' Repeated restoration must not accumulate size changes, even with no new metadata.
                            Dim restoredSize As Size = form.ClientSize
                            form.WindowState = FormWindowState.Minimized
                            form.WindowState = FormWindowState.Normal
                            Assert.Equal(restoredSize, form.ClientSize)
                            Assert.Equal(topMost, form.TopMost)
                            form.Button_DisableCompactMode.PerformClick()
                            Assert.True(form.TabControl1.Visible)
                            Assert.Same(form.TabPage_Monitor, form.GroupBox_WACC.Parent)
                        Finally
                            form.Close()
                        End Try
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks that compact metadata omits channels only when necessary and restores them on resize or mode changes.</summary>
        ''' <param name="dpi">Scaled geometry in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub MetadataHeaderSurvivesCompactTransitions(dpi As Integer)
            RunOnSta(
                Sub()
                    Dim scale As Double = dpi / 96.0R
                    Dim left As Integer = CInt(82 * scale)
                    Dim top As Integer = CInt(10 * scale)
                    Const fullText As String = "320 kbps · 44.1 kHz · 2 channels · 00:04:23"
                    Const compactText As String = "320 kbps · 44.1 kHz · 00:04:23"
                    Using mainPage As New Panel(), compact As New BufferedPanel(),
                          font As New Font("Segoe UI", CSng(14 * scale), FontStyle.Regular, GraphicsUnit.Pixel),
                          playlistIcon As New PictureBox(), audioIcon As New PictureBox(),
                          counter As New Label() With {.Font = font, .Height = CInt(20 * scale), .Text = "87 / 1,267"},
                          audio As New Label() With {.Font = font, .Height = CInt(20 * scale)}
                        Dim controls As Control() = {playlistIcon, counter, audioIcon, audio}
                        Dim normalBounds(controls.Length - 1) As Rectangle
                        Dim width As Integer = Winamp_Song_Sender.UserInterface.Main.RequiredHeaderMetadataWidth(
                            counter, counter.Text, audio, fullText, dpi)
                        Dim minimumWidth As Integer = Winamp_Song_Sender.UserInterface.Main.RequiredHeaderMetadataWidth(
                            counter, counter.Text, audio, compactText, dpi)
                        Assert.True(minimumWidth < width)
                        For Each item As Control In controls
                            mainPage.Controls.Add(item)
                        Next
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                            left, top, width, dpi, fullText)
                        Assert.Equal(fullText, audio.Text)
                        For index As Integer = 0 To controls.Length - 1
                            normalBounds(index) = controls(index).Bounds
                            compact.Controls.Add(controls(index))
                        Next
                        For Each availableWidth As Integer In {width, width - 1, minimumWidth, width}
                            Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                                left, top, availableWidth, dpi, fullText, compactText)
                            Assert.True(audio.Visible)
                            Assert.True(audioIcon.Visible)
                            Assert.False(audio.AutoEllipsis)
                            Assert.Equal(left + availableWidth, audio.Right)
                            Assert.True(counter.Right < audioIcon.Left)
                            Assert.True(audioIcon.Right < audio.Left)
                            Assert.Equal("87 / 1,267", counter.Text)
                            Assert.Equal(If(availableWidth >= width, fullText, compactText), audio.Text)
                            Dim measured As Integer = TextRenderer.MeasureText(audio.Text, audio.Font,
                                New Size(Integer.MaxValue, Integer.MaxValue),
                                TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix).Width
                            Assert.True(audio.Width >= measured + audio.Padding.Horizontal)
                        Next
                        For index As Integer = 0 To controls.Length - 1
                            Assert.Same(compact, controls(index).Parent)
                            Assert.Equal(normalBounds(index), controls(index).Bounds)
                        Next
                        ' Returning to Main restores the full text even after compact hid the channels.
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                            left, top, minimumWidth, dpi, fullText, compactText)
                        Assert.Equal(compactText, audio.Text)
                        For Each item As Control In controls
                            mainPage.Controls.Add(item)
                        Next
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                            left, top, width, dpi, fullText)
                        Assert.Equal(fullText, audio.Text)
                        For index As Integer = 0 To controls.Length - 1
                            Assert.Same(mainPage, controls(index).Parent)
                            Assert.Equal(normalBounds(index), controls(index).Bounds)
                        Next
                        ' Long counters reserve enough room for the essential audio fields too.
                        counter.Text = "1,234,567 / 2,147,483,647"
                        minimumWidth = Winamp_Song_Sender.UserInterface.Main.RequiredHeaderMetadataWidth(
                            counter, counter.Text, audio, compactText, dpi)
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                            left, top, minimumWidth, dpi, fullText, compactText)
                        Assert.Equal(compactText, audio.Text)
                        Assert.True(counter.Width >= TextRenderer.MeasureText(counter.Text, counter.Font,
                            New Size(Integer.MaxValue, Integer.MaxValue),
                            TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix).Width)
                        Assert.True(audio.Width >= TextRenderer.MeasureText(compactText, audio.Font,
                            New Size(Integer.MaxValue, Integer.MaxValue),
                            TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix).Width)
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                            left, top, minimumWidth, dpi, String.Empty, String.Empty)
                        Assert.Equal(String.Empty, audio.Text)
                        Assert.False(audioIcon.Visible)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks that normal metadata uses the exact counter width and retains its visibility after layout changes.</summary>
        ''' <param name="dpi">Scaled geometry in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub MainMetadataFollowsTheMeasuredCounter(dpi As Integer)
            RunOnSta(
                Sub()
                    Dim scale As Double = dpi / 96.0R
                    Dim left As Integer = CInt(88 * scale)
                    Dim top As Integer = CInt(10 * scale)
                    Dim width As Integer = CInt(846 * scale)
                    Using font As New Font("Segoe UI", CSng(14 * scale), FontStyle.Regular, GraphicsUnit.Pixel),
                          playlistIcon As New PictureBox(), audioIcon As New PictureBox(),
                          counter As New Label() With {.Font = font, .Height = CInt(20 * scale)},
                          audio As New Label() With {.Font = font, .Height = CInt(20 * scale),
                                                     .Text = "320 kbps · 44.1 kHz · 2 channels · 00:04:23"}
                        Dim shortWidth As Integer = 0
                        For Each text As String In {"6 / 181", "1,234,567 / 2,147,483,647", "6 / 181"}
                            counter.Text = text
                            audio.Visible = False
                            Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                                                                                      left, top, width, dpi)
                            Dim measured As Integer = TextRenderer.MeasureText(text, counter.Font,
                                New Size(Integer.MaxValue, Integer.MaxValue),
                                TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix).Width
                            Assert.Equal(measured, counter.Width)
                            Assert.Equal(CInt(4 * scale), counter.Left - playlistIcon.Right)
                            Assert.Equal(CInt(12 * scale), audioIcon.Left - counter.Right)
                            Assert.Equal(CInt(4 * scale), audio.Left - audioIcon.Right)
                            Assert.Equal(left + width, audio.Right)
                            Assert.True(audio.Visible)
                            Assert.True(audioIcon.Visible)
                            Assert.True(audio.Width >= TextRenderer.MeasureText(audio.Text, audio.Font).Width)
                            If shortWidth = 0 Then
                                shortWidth = counter.Width
                            ElseIf String.Equals(text, "6 / 181", StringComparison.Ordinal) Then
                                Assert.Equal(shortWidth, counter.Width)
                            Else
                                Assert.True(counter.Width > shortWidth)
                            End If
                        Next
                        Dim audioLeft As Integer = audio.Left
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                                                                                  left, top, width + CInt(400 * scale), dpi)
                        Assert.Equal(audioLeft, audio.Left)
                        audio.Text = String.Empty
                        Winamp_Song_Sender.UserInterface.Main.PositionHeaderMetadata(playlistIcon, counter, audioIcon, audio,
                                                                                  left, top, width, dpi)
                        Assert.False(audioIcon.Visible)
                        Assert.True(audio.Visible)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks that the permanent header accommodates the cover and both text rows at scaled heights.</summary>
        ''' <param name="dpi">Scaled geometry in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub MainHeaderKeepsSpaceForBothTextRows(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim rowHeight As Integer = CInt(20 * scale)
            Dim titleHeight As Integer = CInt(35 * scale)
            Dim gap As Integer = CInt(4 * scale)
            Dim height As Integer = Winamp_Song_Sender.UserInterface.Main.MainHeaderHeight(rowHeight, titleHeight, dpi)
            Assert.Equal(CInt(64 * scale), height)
            Assert.True(height - titleHeight >= rowHeight + gap)
            Dim tallRow As Integer = CInt(40 * scale)
            Assert.Equal(tallRow + gap + titleHeight,
                         Winamp_Song_Sender.UserInterface.Main.MainHeaderHeight(tallRow, titleHeight, dpi))
        End Sub

        ''' <summary>Checks that the snapping preference survives temporary suspension on a hidden test window.</summary>
        <Fact>
        Public Sub WindowSnappingPreferenceSurvivesTemporarySuspension()
            RunOnSta(
                Sub()
                    Using form As New Form() With {.StartPosition = FormStartPosition.Manual, .Size = New Size(220, 180)},
                          sticker As New WindowSticker(form) With {.SnapMargin = 35}
                        Dim area As Rectangle = Screen.PrimaryScreen.WorkingArea
                        form.Location = New Point(area.Left + area.Width \ 2, area.Top + area.Height \ 2)
                        Assert.NotEqual(IntPtr.Zero, form.Handle)
                        Assert.True(sticker.SnappingEnabled)
                        form.Left = area.Left + 10
                        Assert.Equal(area.Left, form.Left)

                        sticker.SnappingEnabled = False
                        form.Left = area.Left + 10
                        Assert.Equal(area.Left + 10, form.Left)
                        sticker.SuspendSnapping = True
                        sticker.SuspendSnapping = False
                        form.Left = area.Left + 15
                        Assert.Equal(area.Left + 15, form.Left)

                        sticker.SnappingEnabled = True
                        sticker.SuspendSnapping = True
                        form.Left = area.Left + 20
                        Assert.Equal(area.Left + 20, form.Left)
                        sticker.SuspendSnapping = False
                        form.Left = area.Left + 25
                        Assert.Equal(area.Left, form.Left)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks error colors follow the selected palette on the rendering thread.</summary>
        <Fact>
        Public Sub ErrorTextUsesTheActivePalette()
            RunOnSta(
                Sub()
                    ThemePalette.Index = 0
                    Dim midnight As Color = ThemePalette.ErrorText
                    ThemePalette.Index = 2
                    Assert.NotEqual(midnight, ThemePalette.ErrorText)
                    ThemePalette.Index = 1
                    Assert.True(ThemePalette.ErrorText.GetBrightness() < midnight.GetBrightness())
                    ThemePalette.Index = 0
                    Assert.Equal(midnight, ThemePalette.ErrorText)
                End Sub)
        End Sub

        ''' <summary>Checks that blocked destinations share their warning color with the title across palettes.</summary>
        <Fact>
        Public Sub BlockedDestinationColorsFollowTheThemeAndResetWhenReady()
            RunOnSta(
                Sub()
                    Using mainPage As New Panel(), title As New ScrollingTitleLabel(), status As New Label()
                        status.Name = "Label_Status"
                        mainPage.Controls.Add(title)
                        mainPage.Controls.Add(status)
                        title.SetTrack("C:\Music\Track.flac", "Track")
                        Dim pending As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {"Rock"}

                        For index As Integer = 0 To 7
                            ThemePalette.Index = index
                            Dim warning As Color = If(ThemePalette.IsDark, Color.Khaki, Color.FromArgb(119, 76, 9))
                            status.Text = QueueStatus.GetText("Rock", pending)
                            ThemeApplicator.ApplyQueueStatusColors(status, title)
                            Assert.Equal(warning, status.ForeColor)
                            Assert.Equal(status.ForeColor, title.ForeColor)

                            status.Text = QueueStatus.GetText("Pop", pending, destinationExists:=True)
                            ThemeApplicator.ApplyQueueStatusColors(status, title)
                            Assert.Equal(warning, status.ForeColor)
                            Assert.Equal(status.ForeColor, title.ForeColor)

                            status.Text = QueueStatus.GetText("Pop", pending)
                            ThemeApplicator.ApplyQueueStatusColors(status, title)
                            Assert.Equal(ThemePalette.Accent, status.ForeColor)
                            Assert.Equal(ThemePalette.Text, title.ForeColor)
                        Next
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks managed double buffering independently from the native tab and combo paint paths.</summary>
        <Fact>
        Public Sub ManagedSurfacesBufferTheirOwnPainting()
            RunOnSta(
                Sub()
                    Dim buffered As PropertyInfo = GetType(Control).GetProperty("DoubleBuffered", BindingFlags.Instance Or BindingFlags.NonPublic)
                    Assert.NotNull(buffered)
                    Using page As New BufferedTabPage(), panel As New BufferedPanel(), group As New ThemedGroupBox(),
                          button As New ThemedButton(), check As New ThemedCheckBox(), label As New ThemedPlaybackLabel(),
                          picture As New ThemedPictureBox(), spinner As New ThemedNumericUpDown(), slider As New PlaybackTrackBar(),
                          title As New ScrollingTitleLabel(), list As New ListView_Elektro()
                        For Each item As Control In New Control() {page, panel, group, button, check, label, picture, spinner, slider, title, list}
                            Assert.True(CBool(buffered.GetValue(item)), item.GetType().Name)
                        Next
                    End Using
                End Sub)
        End Sub

        ''' <summary>Exposes a focus transition without activating a desktop window.</summary>
        Private NotInheritable Class TabFocusProbe
            Inherits ThemedTabControl

            ''' <summary>Simulates navigation from the header to its selected page.</summary>
            Friend Sub LeaveHeader()
                Me.OnLostFocus(EventArgs.Empty)
            End Sub
        End Class

        ''' <summary>Moving into the selected page must not invalidate the entire tab surface.</summary>
        <Fact>
        Public Sub LeavingTabHeaderOnlyInvalidatesTheSelectedCaption()
            RunOnSta(
                Sub()
                    Using tabs As New TabFocusProbe(), first As New BufferedTabPage(), second As New BufferedTabPage()
                        first.Text = "Main"
                        second.Text = "Options"
                        tabs.Size = New Size(600, 320)
                        tabs.TabPages.AddRange({first, second})
                        Assert.NotEqual(IntPtr.Zero, tabs.Handle)
                        tabs.SelectedIndex = 1
                        Dim caption As Rectangle = tabs.GetTabRect(1)
                        Dim updates As New System.Collections.Generic.List(Of Rectangle)()
                        AddHandler tabs.Invalidated, Sub(sender As Object, e As InvalidateEventArgs) updates.Add(e.InvalidRect)
                        tabs.LeaveHeader()
                        Assert.Contains(caption, updates)
                        Assert.DoesNotContain(tabs.ClientRectangle, updates)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Theme switches preserve layout, list items, selected entries, and the custom grid color.</summary>
        <Fact>
        Public Sub ThemeRoundTripPreservesTheControlsAndTheirState()
            RunOnSta(
                Sub()
                    Using form As New Form(), tabs As New ThemedTabControl(), page As New TabPage(),
                          group As New ThemedGroupBox(), combo As New ThemedComboBox(),
                          list As New ListView_Elektro(), preview As New PictureBox()
                        form.BackColor = Color.Maroon
                        form.Controls.Add(tabs)
                        tabs.TabPages.Add(page)
                        page.Controls.Add(group)
                        group.Controls.Add(combo)
                        page.Controls.Add(list)
                        page.Controls.Add(preview)
                        preview.Name = "PictureBox_GridlineColor"
                        preview.BackColor = Color.DarkOrange
                        combo.DropDownStyle = ComboBoxStyle.DropDownList
                        combo.Items.AddRange({"One", "Two"})
                        combo.SelectedIndex = 1
                        combo.Bounds = New Rectangle(20, 22, 112, 24)
                        list.Columns.Add("Song", 120)
                        list.Items.Add("Song A")
                        list.GridLineColor = Color.DarkOrange
                        list.GridLines = False
                        list.UseDefaultGridLines = False

                        Dim tabHandle As IntPtr = tabs.Handle
                        Assert.NotEqual(IntPtr.Zero, tabHandle)
                        Assert.NotEqual(IntPtr.Zero, list.Handle)
                        Assert.NotEqual(IntPtr.Zero, combo.Handle)

                        ThemeApplicator.Apply(tabs, gray:=True)
                        Assert.Equal(Color.FromArgb(32, 40, 48), page.BackColor)
                        Assert.Equal(Color.Maroon, form.BackColor)
                        Assert.Equal(DrawMode.OwnerDrawFixed, combo.DrawMode)
                        Assert.Equal(ThemePalette.Selection, list.ItemHighlightColor)
                        Assert.Equal(ThemePalette.Field, list.BackColor)
                        Assert.Equal(1, combo.SelectedIndex)

                        ThemeApplicator.Apply(tabs, gray:=False)
                        Assert.Equal(DrawMode.OwnerDrawFixed, combo.DrawMode)
                        Assert.False(page.UseVisualStyleBackColor)
                        Assert.Equal(SystemColors.Control, page.BackColor)

                        ThemeApplicator.Apply(tabs, gray:=True)
                        Assert.Equal("Song A", Assert.Single(list.Items.Cast(Of ListViewItem)()).Text)
                        Assert.Equal(1, combo.SelectedIndex)
                        Assert.Equal(112, combo.Width)
                        Assert.Equal(20, combo.Left)
                        Assert.Equal(22, combo.Top)
                        Assert.False(list.GridLines)
                        Assert.Equal(Color.DarkOrange, list.GridLineColor)
                        Assert.Equal(Color.DarkOrange, preview.BackColor)
                        Assert.Equal(Color.Maroon, form.BackColor)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Hiding gridlines does not disable owner drawing, and a later toggle restores native gridlines.</summary>
        <Fact>
        Public Sub GridlineAndProgressOptionsCanBeToggledIndependently()
            RunOnSta(
                Sub()
                    Using list As New ListView_Elektro()
                        list.GridLines = False
                        Assert.False(DirectCast(list, ListView).GridLines)
                        list.UseDefaultGridLines = False
                        list.Enable_ProgressBar = True
                        list.Enable_ProgressBar = False
                        Assert.True(list.OwnerDraw)
                        list.UseDefaultGridLines = True
                        Assert.False(DirectCast(list, ListView).GridLines)
                        list.GridLines = True
                        Assert.True(DirectCast(list, ListView).GridLines)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks that enlarged combo fonts and native borders survive repeated theme switches.</summary>
        <Fact>
        Public Sub EnlargedInputsPreserveEditingAndBorderStyles()
            RunOnSta(
                Sub()
                    Using form As New Form(), tabs As New ThemedTabControl(), page As New TabPage(),
                          edit As New ThemedTextBox(), picture As New ThemedPictureBox(),
                          combo As New ThemedComboBox(), spinner As New ThemedNumericUpDown(),
                          enlargedFont As New Font("Microsoft Sans Serif", 10.875F)
                        form.Font = enlargedFont
                        form.Controls.Add(tabs)
                        tabs.TabPages.Add(page)
                        page.Controls.Add(edit)
                        page.Controls.Add(picture)
                        page.Controls.Add(combo)
                        page.Controls.Add(spinner)
                        edit.BorderStyle = BorderStyle.FixedSingle
                        edit.Text = "Sample"
                        picture.BorderStyle = BorderStyle.Fixed3D
                        combo.DropDownStyle = ComboBoxStyle.DropDownList
                        combo.Items.Add("Sample")
                        combo.SelectedIndex = 0
                        spinner.Value = 30D

                        Assert.NotEqual(IntPtr.Zero, edit.Handle)
                        Assert.NotEqual(IntPtr.Zero, picture.Handle)
                        Assert.NotEqual(IntPtr.Zero, combo.Handle)
                        Assert.NotEqual(IntPtr.Zero, spinner.Handle)

                        For index As Integer = 0 To 1
                            ThemeApplicator.Apply(tabs, gray:=True)
                            Assert.Equal(enlargedFont.SizeInPoints, combo.Font.SizeInPoints)
                            Assert.True(combo.ItemHeight >= combo.Font.Height)
                            Assert.Equal(ThemePalette.Field, edit.BackColor)
                            Assert.Equal(ThemePalette.Text, edit.ForeColor)
                            ThemeApplicator.Apply(tabs, gray:=False)
                            Assert.Equal(SystemColors.Window, edit.BackColor)
                            Assert.Equal(BorderStyle.FixedSingle, edit.BorderStyle)
                            Assert.Equal(BorderStyle.Fixed3D, picture.BorderStyle)
                            Assert.Equal("Sample", edit.Text)
                            Assert.Equal(0, combo.SelectedIndex)
                            Assert.Equal(30D, spinner.Value)
                        Next
                    End Using
                End Sub)
        End Sub

        ''' <summary>Checks that dark and gray paint different surfaces and restore the light native field.</summary>
        <Fact>
        Public Sub SwitchingCustomPalettesRetainsEditableText()
            RunOnSta(
                Sub()
                    Using panel As New Panel(), edit As New ThemedTextBox()
                        panel.Controls.Add(edit)
                        edit.Text = "A & B"
                        ThemePalette.Index = 2
                        ThemeApplicator.Apply(panel, True)
                        Dim graySurface As Color = panel.BackColor
                        ThemePalette.Index = 0
                        ThemeApplicator.Apply(panel, True)
                        Assert.NotEqual(graySurface, panel.BackColor)
                        Assert.Equal(ThemePalette.Field, edit.BackColor)
                        ThemeApplicator.Apply(panel, False)
                        Assert.Equal(SystemColors.Window, edit.BackColor)
                        ThemePalette.Index = 2
                        ThemeApplicator.Apply(panel, True)
                        Assert.Equal(graySurface, panel.BackColor)
                        Assert.Equal("A & B", edit.Text)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Rejects margin presses while allowing captured drags to reach the endpoints.</summary>
        <Fact>
        Public Sub PlaybackSlidersIgnoreMarginsAndAcceptRailDrags()
            RunOnSta(
                Sub()
                    Using slider As New PointerProbe()
                        slider.UpDownShow = False
                        slider.JumpToMouse = True
                        slider.MaxValue = 100
                        slider.Value = 50
                        slider.Size = New Size(255, 26)
                        slider.SliderSize = New Size(29, 10)
                        slider.SliderWidthLow = 4.0F
                        slider.SliderWidthHigh = 4.0F
                        slider.Press(0, 13)
                        slider.Release(0, 13)
                        Assert.Equal(50, slider.Value)
                        slider.Value = 20
                        slider.Press(127, 3)
                        slider.Release(127, 3)
                        Assert.Equal(50, slider.Value)
                        slider.Press(19, 13)
                        Assert.Equal(0, slider.Value)
                        slider.Drag(127, 13)
                        Assert.Equal(50, slider.Value)
                        slider.Release(254, 13)
                        Assert.Equal(100, slider.Value)
                        slider.Orientation = Orientation.Vertical
                        slider.Size = New Size(26, 69)
                        slider.SliderSize = New Size(13, 7)
                        slider.Press(13, 68)
                        slider.Release(13, 68)
                        Assert.Equal(100, slider.Value)
                        slider.Press(13, 59)
                        Assert.Equal(0, slider.Value)
                        slider.Drag(13, 34)
                        Assert.Equal(50, slider.Value)
                        slider.Release(13, 0)
                        Assert.Equal(100, slider.Value)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Only a user gesture may request the next track, even when the monitor sets the maximum.</summary>
        <Fact>
        Public Sub EndpointGesturesAreIndependentOfMonitorUpdates()
            RunOnSta(
                Sub()
                    Using slider As New PointerProbe() With {.UpDownShow = False, .JumpToMouse = True,
                            .Size = New Size(255, 26), .SliderSize = PlaybackRail.SeekThumb, .MaxValue = 60000, .SeekWheelStep = 5000}
                        Dim requests As Integer = 0
                        AddHandler slider.EndRequested, Sub(sender As Object, e As EventArgs) requests += 1
                        slider.Value = 60000
                        slider.Value = 57000
                        slider.Wheel(60)
                        Assert.Equal(0, requests)
                        slider.Wheel(60)
                        Assert.Equal(1, requests)
                        slider.Wheel(-120)
                        Assert.Equal(55000, slider.Value)
                        slider.Press(127, 13)
                        slider.Drag(260, 13)
                        Assert.Equal(2, requests)
                        slider.Drag(270, 13)
                        slider.Release(270, 13)
                        Assert.Equal(2, requests)
                        slider.Press(127, 13)
                        slider.Release(-5, 13)
                        Assert.Equal(2, requests)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Verify native hit testing before Windows dispatches a press to the control.</summary>
        <Fact>
        Public Sub HitTestingKeepsTheMiddleUsableAwayFromTheStroke()
            RunOnSta(
                Sub()
                    Using slider As New PointerProbe()
                        slider.UpDownShow = False
                        slider.JumpToMouse = True
                        slider.MaxValue = 100
                        slider.Value = 20
                        slider.Size = New Size(830, 26)
                        slider.SliderSize = New Size(13, 13)
                        slider.SliderWidthLow = 4.0F
                        Assert.Equal(-1, slider.Hit(0, 13))
                        Assert.Equal(-1, slider.Hit(829, 13))
                        Assert.Equal(1, slider.Hit(415, 3))
                        Assert.Equal(1, slider.Hit(415, 22))
                        slider.Press(415, 3)
                        slider.Release(415, 3)
                        Assert.Equal(50, slider.Value)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Releases the monitor after capture is lost without a mouse-up event.</summary>
        <Fact>
        Public Sub LostCaptureRestoresPlaybackPolling()
            RunOnSta(
                Sub()
                    Using slider As New PointerProbe() With {.UpDownShow = False, .JumpToMouse = True, .MaxValue = 100,
                                                            .Size = New Size(255, 26), .SliderSize = New Size(13, 13)}
                        slider.Press(127, 13)
                        Assert.True(slider.IsTrackingPointer)
                        slider.LoseCapture()
                        Assert.False(slider.IsTrackingPointer)
                    End Using
                End Sub)
        End Sub

        Private NotInheritable Class PointerProbe
            Inherits PlaybackTrackBar

            ''' <summary>Delivers a wheel movement through the control override.</summary>
            ''' <param name="delta">Signed wheel delta.</param>
            Public Sub Wheel(delta As Integer)
                Me.OnMouseWheel(New MouseEventArgs(MouseButtons.None, 0, 10, 10, delta))
            End Sub


            ''' <summary>Simulates losing mouse capture before release.</summary>
            Public Sub LoseCapture()
                Me.OnMouseCaptureChanged(EventArgs.Empty)
            End Sub

            ''' <summary>Queries the native hit-test result at a client coordinate.</summary>
            ''' <param name="x">Horizontal coordinate in pixels.</param>
            ''' <param name="y">Vertical coordinate in pixels.</param>
            ''' <returns>The Windows hit-test code for the supplied location.</returns>
            Public Function Hit(x As Integer, y As Integer) As Integer
                Dim screen As Point = Me.PointToScreen(New Point(x, y))
                Dim packed As Integer = (screen.Y << 16) Or (screen.X And &HFFFF)
                Dim request As Message = Message.Create(Me.Handle, &H84, IntPtr.Zero, New IntPtr(packed))
                Me.WndProc(request)
                Return request.Result.ToInt32()
            End Function

            ''' <summary>Starts a left-button gesture at the supplied point.</summary>
            ''' <param name="x">Horizontal coordinate in pixels.</param>
            ''' <param name="y">Vertical coordinate in pixels.</param>
            Public Sub Press(x As Integer, y As Integer)
                Me.OnMouseDown(New MouseEventArgs(MouseButtons.Left, 1, x, y, 0))
            End Sub

            ''' <summary>Moves the pointer while holding the left button.</summary>
            ''' <param name="x">Horizontal coordinate in pixels.</param>
            ''' <param name="y">Vertical coordinate in pixels.</param>
            Public Sub Drag(x As Integer, y As Integer)
                Me.OnMouseMove(New MouseEventArgs(MouseButtons.Left, 0, x, y, 0))
            End Sub

            ''' <summary>Ends the left-button gesture at the supplied point.</summary>
            ''' <param name="x">Horizontal coordinate in pixels.</param>
            ''' <param name="y">Vertical coordinate in pixels.</param>
            Public Sub Release(x As Integer, y As Integer)
                Me.OnMouseUp(New MouseEventArgs(MouseButtons.Left, 1, x, y, 0))
            End Sub
        End Class

        ''' <summary>Checks the full selector and arrow fit after repeated destination panel resizing.</summary>
        <Fact>
        Public Sub DestinationKeepsItsDropDownClearOfTheAddButton()
            RunOnSta(
                Sub()
                    Using group As New ThemedGroupBox(), selector As New ThemedComboBox(), addSong As New ThemedButton()
                        group.Controls.Add(selector)
                        group.Controls.Add(addSong)
                        addSong.Size = New Size(106, 30)
                        For Each width As Integer In {918, 489, 414, 918, 414, 489}
                            group.Size = New Size(width, 98)
                            Winamp_Song_Sender.UserInterface.Main.PositionDestinationControls(group, selector, addSong, 96)
                            group.PerformLayout()
                            Assert.Equal(8, selector.Left)
                            Assert.Equal(8, addSong.Left - selector.Right)
                            Assert.Equal(8, group.ClientSize.Width - addSong.Right)
                            Assert.True(group.ClientRectangle.Contains(selector.Bounds))
                        Next
                    End Using
                End Sub)
        End Sub

        ''' <summary>Switches presets repeatedly with live sliders at non-default values.</summary>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(106)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub PlaybackLayoutsKeepSlidersApartAndPreserveValues(dpi As Integer)
            RunOnSta(
                Sub()
                    Using group As New GroupBox(), seek As New PlaybackTrackBar(), volume As New PlaybackTrackBar(),
                          elapsed As New Label(), percent As New Label(), previous As New Button(), nextTrack As New Button()
                        Dim scale As Double = dpi / 96.0R
                        previous.SetBounds(CInt(8 * scale), 0, CInt(38 * scale), CInt(27 * scale))
                        nextTrack.SetBounds(CInt(172 * scale), 0, CInt(38 * scale), previous.Height)
                        elapsed.Size = New Size(CInt(80 * scale), CInt(22 * scale))
                        percent.Size = New Size(CInt(80 * scale), CInt(22 * scale))
                        For Each slider As Global.gTrackBar.gTrackBar In {seek, volume}
                            slider.UpDownShow = False
                            slider.SliderWidthLow = 4.0F
                            slider.SliderWidthHigh = 4.0F
                        Next
                        Dim rail As FieldInfo = GetType(Global.gTrackBar.gTrackBar).GetField("rectSlider", BindingFlags.Instance Or BindingFlags.NonPublic)
                        Assert.NotNull(rail)
                        group.Controls.AddRange({DirectCast(seek, Control), volume, elapsed, percent, previous, nextTrack})
                        seek.Value = 3
                        volume.Value = 8
                        For Each layout As PlaybackLayout In {PlaybackLayout.CloseControls, PlaybackLayout.Winamp, PlaybackLayout.WideStrip, PlaybackLayout.CloseControls}
                            Winamp_Song_Sender.UserInterface.Main.PositionPlaybackControls(group, seek, volume, elapsed, percent, layout, dpi)
                            Assert.False(seek.Bounds.IntersectsWith(volume.Bounds))
                            Assert.True(percent.Left < group.Width)
                            For Each child As Control In group.Controls
                                Assert.True(child.Bottom + CInt(8 * scale) <= group.Height)
                            Next
                            If layout = PlaybackLayout.Winamp Then
                                Assert.Equal(CInt(8 * scale), nextTrack.Left - previous.Right)
                                Assert.True(elapsed.Right < seek.Left)
                                Assert.Equal(New Size(29, 10), seek.SliderSize)
                                Assert.Equal(New Size(13, 7), volume.SliderSize)
                                Assert.Equal(Orientation.Vertical, volume.Orientation)
                                ' Include the two-pixel round caps of the four-pixel stroke.
                                Dim horizontal As Rectangle = DirectCast(rail.GetValue(seek), Rectangle)
                                Dim vertical As Rectangle = DirectCast(rail.GetValue(volume), Rectangle)
                                Assert.Equal(previous.Left, seek.Left + horizontal.Left - 2)
                                Assert.Equal(nextTrack.Right, seek.Left + horizontal.Right + 2)
                                Assert.True(seek.Bottom <= previous.Top)
                                Assert.True(volume.Height > volume.Width)
                                Assert.Equal(seek.Top, volume.Top)
                                Assert.Equal(nextTrack.Bottom, volume.Top + vertical.Bottom + 2)
                                Assert.True(volume.Left - nextTrack.Right >= CInt(20 * scale))
                                Assert.True(percent.Left > volume.Right)
                                Assert.True(percent.Right < group.Width)
                            ElseIf layout = PlaybackLayout.WideStrip Then
                                Assert.Equal(CInt(27 * scale), previous.Top)
                                Assert.Equal(seek.Top, volume.Top)
                                Assert.True(volume.Left > seek.Right)
                            Else
                                Assert.Equal(CInt(27 * scale), previous.Top)
                                Assert.Equal(seek.Left + 17, volume.Left + 7)
                                Assert.Equal(volume.Bottom, seek.Top)
                            End If
                            If layout <> PlaybackLayout.Winamp Then
                                Assert.Equal(Orientation.Horizontal, volume.Orientation)
                                Assert.Equal(New Size(7, 13), volume.SliderSize)
                                Assert.Equal(New Size(29, 10), seek.SliderSize)
                            End If
                            Assert.Equal(3, seek.Value)
                            Assert.Equal(8, volume.Value)
                        Next
                    End Using
                End Sub)
        End Sub

        ''' <summary>Verifies the filename projection cannot be lost when grid or progress settings change.</summary>
        <Fact>
        Public Sub FileNameProjectionPreservesSourcesAndOwnerDrawing()
            RunOnSta(
                Sub()
                    Using list As New ListView_Elektro()
                        Dim first As ListViewItem = list.Items.Add("1")
                        Dim second As ListViewItem = list.Items.Add("2")
                        first.SubItems.Add("C:\Live\Echo.flac")
                        second.SubItems.Add("D:\Studio\Echo.flac")
                        list.FileNamesOnly = True
                        list.UseDefaultGridLines = True
                        list.Enable_ProgressBar = True
                        list.Enable_ProgressBar = False
                        Assert.True(list.OwnerDraw)
                        Assert.Equal("C:\Live\Echo.flac", first.SubItems(1).Text)
                        Assert.Equal("D:\Studio\Echo.flac", second.SubItems(1).Text)
                        list.FileNamesOnly = False
                        Assert.False(list.OwnerDraw)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Alternating appearances retains the combo HWND and the selected value.</summary>
        <Fact>
        Public Sub RapidThemeSwitchesKeepTheNativeComboHandle()
            RunOnSta(
                Sub()
                    Using combo As New ThemedComboBox()
                        combo.DropDownStyle = ComboBoxStyle.DropDownList
                        combo.Items.AddRange({"Midnight", "Light", "Evergreen", "Dark", "Amethyst", "Ember", "Linen", "Glacier"})
                        Dim original As IntPtr = combo.Handle
                        For index As Integer = 0 To 79
                            combo.SelectedIndex = index Mod 8
                            ThemePalette.Index = combo.SelectedIndex
                            combo.UseGrayTheme(True)
                            Assert.NotEqual(ThemePalette.Surface, ThemePalette.Field)
                            Assert.Equal(original, combo.Handle)
                            Assert.Equal(index Mod 8, combo.SelectedIndex)
                        Next
                    End Using
                End Sub)
        End Sub

        ''' <summary>Exercises title gestures through the native message path used by WinForms.</summary>
        <Fact>
        Public Sub ScrollingTitleHandlesClicksDragAndWindowModeReset()
            RunOnSta(
                Sub()
                    Using form As New Form(), title As New ScrollingTitleLabel()
                        title.SetBounds(0, 0, 100, 25)
                        form.Controls.Add(title)
                        title.SetTrack("C:\Music\Track.flac", New String("W"c, 160))
                        form.Show()
                        Dim handle As IntPtr = title.Handle
                        Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
                        Dim animation As System.Windows.Forms.Timer = DirectCast(GetType(ScrollingTitleLabel).GetField("clock", flags).GetValue(title),
                                                                                  System.Windows.Forms.Timer)
                        Dim position As FieldInfo = GetType(ScrollingTitleLabel).GetField("offset", flags)
                        Assert.True(animation.Enabled)

                        SendTitleMouse(handle, &H201, 60, True)
                        SendTitleMouse(handle, &H202, 60, False)
                        Assert.False(animation.Enabled)

                        SendTitleMouse(handle, &H201, 60, True)
                        SendTitleMouse(handle, &H202, 60, False)
                        Assert.True(animation.Enabled)

                        SendTitleMouse(handle, &H201, 60, True)
                        SendTitleMouse(handle, &H200, 15, True)
                        Assert.Equal(45, CInt(position.GetValue(title)))
                        SendTitleMouse(handle, &H200, 40, True)
                        Assert.Equal(20, CInt(position.GetValue(title)))
                        SendTitleMouse(handle, &H202, 40, False)
                        Assert.True(animation.Enabled)

                        SendTitleMouse(handle, &H201, 40, True)
                        SendTitleMouse(handle, &H202, 40, False)
                        SendTitleMouse(handle, &H203, 40, True)
                        SendTitleMouse(handle, &H202, 40, False)
                        Assert.Equal(0, CInt(position.GetValue(title)))
                        Assert.True(animation.Enabled)

                        SendTitleMouse(handle, &H201, 40, True)
                        SendTitleMouse(handle, &H202, 40, False)
                        Assert.False(animation.Enabled)
                        title.ResetForWindowMode()
                        Assert.True(animation.Enabled)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Sends a mouse message inside the title's client area.</summary>
        ''' <param name="handle">The title's window handle.</param>
        ''' <param name="message">The Win32 mouse message.</param>
        ''' <param name="x">The horizontal coordinate in client pixels.</param>
        ''' <param name="leftDown">Whether the left button is pressed.</param>
        Private Shared Sub SendTitleMouse(handle As IntPtr, message As Integer, x As Integer, leftDown As Boolean)
            NativePainting.SendMessage(handle, message, New IntPtr(If(leftDown, 1, 0)), New IntPtr((10 << 16) Or x))
        End Sub

        ''' <summary>Runs a control regression on an STA and reports exceptions on the test thread.</summary>
        '''
        ''' <param name="test">
        ''' The test.
        ''' </param>
        Private Shared Sub RunOnSta(test As Action)
            Dim failure As ExceptionDispatchInfo = Nothing
            Dim worker As New Thread(
                Sub()
                    Try
                        test()
                    Catch ex As Exception
                        failure = ExceptionDispatchInfo.Capture(ex)
                    End Try
                End Sub) With {.IsBackground = True}
            worker.SetApartmentState(ApartmentState.STA)
            worker.Start()
            Assert.True(worker.Join(TimeSpan.FromSeconds(15)), "The WinForms test did not finish.")
            failure?.Throw()
        End Sub
    End Class
End Namespace
