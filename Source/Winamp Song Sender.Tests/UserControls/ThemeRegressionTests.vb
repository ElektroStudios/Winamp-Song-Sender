Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Linq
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
                        Assert.Equal(DrawMode.Normal, combo.DrawMode)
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
