Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Linq
Imports System.Reflection
Imports System.Runtime.ExceptionServices
Imports System.Threading
Imports System.Windows.Forms
Imports Winamp_Song_Sender
Imports Winamp_Song_Sender.Appearance
Imports Xunit

Namespace UserControls

    ''' <summary>Exercises theme changes and native handle lifecycle on Windows.</summary>
    Public NotInheritable Class ThemeRegressionTests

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
                        Assert.Equal(Color.FromArgb(55, 62, 66), page.BackColor)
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
                        ThemePalette.Graphite = False
                        ThemeApplicator.Apply(panel, True)
                        Dim graySurface As Color = panel.BackColor
                        ThemePalette.Graphite = True
                        ThemeApplicator.Apply(panel, True)
                        Assert.NotEqual(graySurface, panel.BackColor)
                        Assert.Equal(ThemePalette.Field, edit.BackColor)
                        ThemeApplicator.Apply(panel, False)
                        Assert.Equal(SystemColors.Window, edit.BackColor)
                        ThemePalette.Graphite = False
                        ThemeApplicator.Apply(panel, True)
                        Assert.Equal(graySurface, panel.BackColor)
                        Assert.Equal("A & B", edit.Text)
                    End Using
                End Sub)
        End Sub

        ''' <summary>Switches presets repeatedly with live sliders at non-default values.</summary>
        <Theory>
        <InlineData(96)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub PlaybackLayoutsKeepSlidersApartAndPreserveValues(dpi As Integer)
            RunOnSta(
                Sub()
                    Using group As New GroupBox(), seek As New TrackBar(), volume As New TrackBar(),
                          elapsed As New Label(), percent As New Label()
                        seek.AutoSize = False
                        volume.AutoSize = False
                        group.Controls.AddRange({DirectCast(seek, Control), volume, elapsed, percent})
                        seek.Value = 3
                        volume.Value = 8
                        For Each wide As Boolean In {False, True, False}
                            Winamp_Song_Sender.UserInterface.Main.PositionPlaybackControls(group, seek, volume, elapsed, percent, wide, dpi)
                            Assert.False(seek.Bounds.IntersectsWith(volume.Bounds))
                            Assert.True(percent.Left < group.Width)
                            If wide Then
                                Assert.Equal(seek.Top, volume.Top)
                                Assert.True(volume.Left > seek.Right)
                            Else
                                Assert.Equal(seek.Left, volume.Left)
                                Assert.InRange(seek.Top - volume.Bottom, 0, 1)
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
                        combo.Items.AddRange({"Light", "Gray", "Dark", "System"})
                        Dim original As IntPtr = combo.Handle
                        For index As Integer = 0 To 79
                            combo.SelectedIndex = index Mod 4
                            combo.UseGrayTheme(index Mod 2 = 0)
                            Assert.Equal(original, combo.Handle)
                            Assert.Equal(index Mod 4, combo.SelectedIndex)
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
