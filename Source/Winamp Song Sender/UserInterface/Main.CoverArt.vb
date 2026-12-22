#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Diagnostics
Imports System.Drawing
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms

Imports Winamp_Song_Sender.Tools

#End Region

Namespace UserInterface

    Partial Public Class Main

#Region " Cover Art "

        ''' <summary>Whether the normal header has been initialized from restored preferences.</summary>
        Private coverLayoutReady As Boolean

        ''' <summary>Normal-mode playlist glyph, kept on the Main tab during compact transitions.</summary>
        Private ReadOnly playlistHeaderIcon As New PictureBox()

        ''' <summary>Normal-mode audio waveform glyph, kept on the Main tab during compact transitions.</summary>
        Private ReadOnly audioHeaderIcon As New PictureBox()

        ''' <summary>Full compact content width, independent of the title's artwork inset.</summary>
        Private compactContentWidth As Integer

        ''' <summary>Desired details offset last applied to the restored window.</summary>
        Private appliedDetailsOffset As Integer

        ''' <summary>Latest requested local file, or empty when no cover should be displayed.</summary>
        Private desiredCoverPath As String = String.Empty

        ''' <summary>Tracks the single active background artwork reader.</summary>
        Private coverReadTask As Task(Of Bitmap)

        ''' <summary>Identity of the file currently being read.</summary>
        Private coverReadPath As String = String.Empty

        ''' <summary>Last attempted file in the current selection, including missing artwork.</summary>
        Private coverAttemptedPath As String = String.Empty

        ''' <summary>True once the form has closed.</summary>
        Private coverClosing As Boolean

        ''' <summary>Scales a logical artwork dimension to the form's current DPI.</summary>
        ''' <param name="value">Dimension at 96 DPI.</param>
        ''' <returns>Dimension in client pixels.</returns>
        Private Function CoverScale(value As Integer) As Integer
            Return CInt(value * Me.DeviceDpi / 96.0R)
        End Function

        ''' <summary>Returns the shared normal header height, independent of the details preference.</summary>
        ''' <param name="rowHeight">Height of the metadata row in client pixels.</param>
        ''' <param name="titleHeight">Height of the scrolling title in client pixels.</param>
        ''' <param name="dpi">Current form resolution in dots per inch.</param>
        ''' <returns>Height of the header excluding the top and bottom margins.</returns>
        Friend Shared Function MainHeaderHeight(rowHeight As Integer, titleHeight As Integer, dpi As Integer) As Integer
            Return Math.Max(CInt(64 * dpi / 96.0R), rowHeight + CInt(4 * dpi / 96.0R) + titleHeight)
        End Function

        ''' <summary>Returns the first detail row or collapsed playback top below the permanent header.</summary>
        ''' <returns>Vertical position in client pixels.</returns>
        Private Function CoverDetailsFirstRow() As Integer
            Dim rowHeight As Integer = Math.Max(Me.CoverScale(16), Math.Max(Me.PlaylistPositionLabel.Height, Me.Label_Info_Value.Height))
            Return Me.CoverScale(10) + Main.MainHeaderHeight(rowHeight, Me.SongTitleLabel.Height, Me.DeviceDpi) + Me.CoverScale(8)
        End Function

        ''' <summary>Measures the actual counter text independently of its previous control bounds.</summary>
        ''' <param name="availableWidth">Total horizontal space available for the counter and title.</param>
        ''' <returns>The measured counter width, leaving at least one pixel for the title when possible.</returns>
        Private Function MeasurePlaylistCounterWidth(availableWidth As Integer) As Integer
            Dim counter As Label = Me.PlaylistPositionLabel
            counter.UseCompatibleTextRendering = False
            Dim flags As TextFormatFlags = TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Dim measuredWidth As Integer = TextRenderer.MeasureText(counter.Text.TrimEnd(), counter.Font,
                                                                    New Size(Integer.MaxValue, Integer.MaxValue), flags).Width
            Return Math.Min(Math.Max(1, availableWidth - 1), Math.Max(1, measuredWidth + counter.Padding.Horizontal))
        End Function

        ''' <summary>Places the two normal-mode metadata groups using the measured playlist text width.</summary>
        ''' <param name="playlistIcon">Playlist glyph.</param>
        ''' <param name="counter">Current and total playlist entries.</param>
        ''' <param name="audioIcon">Audio waveform glyph.</param>
        ''' <param name="audio">Technical audio readout.</param>
        ''' <param name="left">Left edge of the metadata row in client pixels.</param>
        ''' <param name="top">Top of the metadata row in client pixels.</param>
        ''' <param name="width">Available row width in client pixels.</param>
        ''' <param name="dpi">Current form resolution in dots per inch.</param>
        Friend Shared Sub PositionMainMetadata(playlistIcon As Control, counter As Label, audioIcon As Control,
                                              audio As Label, left As Integer, top As Integer, width As Integer, dpi As Integer)
            Dim iconSize As Integer = Math.Max(1, CInt(16 * dpi / 96.0R))
            Dim iconGap As Integer = CInt(4 * dpi / 96.0R)
            Dim groupGap As Integer = CInt(12 * dpi / 96.0R)
            Dim rowHeight As Integer = Math.Max(iconSize, Math.Max(counter.Height, audio.Height))
            Dim iconTop As Integer = top + (rowHeight - iconSize) \ 2
            Dim counterLeft As Integer = left + iconSize + iconGap
            counter.UseCompatibleTextRendering = False
            Dim flags As TextFormatFlags = TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Dim counterWidth As Integer = TextRenderer.MeasureText(counter.Text, counter.Font,
                                                                    New Size(Integer.MaxValue, Integer.MaxValue), flags).Width + counter.Padding.Horizontal
            counterWidth = Math.Min(Math.Max(1, width - 2 * iconSize - 2 * iconGap - groupGap - 1), Math.Max(1, counterWidth))
            Dim audioIconLeft As Integer = counterLeft + counterWidth + groupGap
            Dim audioLeft As Integer = audioIconLeft + iconSize + iconGap
            playlistIcon.SetBounds(left, iconTop, iconSize, iconSize)
            counter.SetBounds(counterLeft, top + (rowHeight - counter.Height) \ 2, counterWidth, counter.Height)
            audioIcon.SetBounds(audioIconLeft, iconTop, iconSize, iconSize)
            audio.SetBounds(audioLeft, top + (rowHeight - audio.Height) \ 2,
                            Math.Max(1, left + width - audioLeft), audio.Height)
            audio.Visible = True
            audioIcon.Visible = audio.Text.Length > 0
        End Sub

        ''' <summary>Positions the permanent normal header and the optional path rows below it.</summary>
        Private Sub ArrangeMainCoverHeader()
            If Not Me.coverLayoutReady OrElse Me.compactMode OrElse Me.changingMode Then Return
            Dim showCover As Boolean = Me.CheckBox_ShowCoverArt.Checked
            Dim left As Integer = Me.ListView_Monitor.Left
            Dim right As Integer = Me.ListView_Monitor.Right
            Dim top As Integer = Me.CoverScale(10)
            Dim gap As Integer = Me.CoverScale(8)
            Dim side As Integer = Me.CoverScale(64)
            Dim textLeft As Integer = left + If(showCover, side + gap, 0)
            Dim textWidth As Integer = Math.Max(1, right - textLeft)
            Dim rowHeight As Integer = Math.Max(Me.CoverScale(16), Math.Max(Me.PlaylistPositionLabel.Height, Me.Label_Info_Value.Height))
            Dim headerHeight As Integer = Main.MainHeaderHeight(rowHeight, Me.SongTitleLabel.Height, Me.DeviceDpi)
            Me.PlaylistPositionLabel.Text = Main.FormatPlaylistCounter(Me.currentPlaylistPosition, Me.currentPlaylistLength, False)
            Me.PictureBox_CoverArt.SetBounds(left, top, side, side)
            Me.PictureBox_CoverArt.Visible = showCover
            Main.PositionMainMetadata(Me.playlistHeaderIcon, Me.PlaylistPositionLabel, Me.audioHeaderIcon,
                                      Me.Label_Info_Value, textLeft, top, textWidth, Me.DeviceDpi)
            Me.SongTitleLabel.SetBounds(textLeft, top + headerHeight - Me.SongTitleLabel.Height, textWidth, Me.SongTitleLabel.Height)
            Me.playlistHeaderIcon.BringToFront()
            Me.PlaylistPositionLabel.BringToFront()
            Me.audioHeaderIcon.BringToFront()
            Me.Label_Info_Value.BringToFront()
            Me.SongTitleLabel.BringToFront()

            Dim fileTop As Integer = Me.CoverDetailsFirstRow()
            Dim dirTop As Integer = fileTop + Me.TextBox_File.Height + Me.CoverScale(2)
            Dim valueLeft As Integer = left + Me.CoverScale(40)
            Me.Label_File.Location = New Point(left, fileTop + (Me.TextBox_File.Height - Me.Label_File.Height) \ 2)
            Me.Label_Dir.Location = New Point(left, dirTop + (Me.TextBox_Dir.Height - Me.Label_Dir.Height) \ 2)
            Me.TextBox_File.SetBounds(valueLeft, fileTop, Math.Max(1, right - valueLeft), Me.TextBox_File.Height)
            Me.TextBox_Dir.SetBounds(valueLeft, dirTop, Math.Max(1, right - valueLeft), Me.TextBox_Dir.Height)
        End Sub

        ''' <summary>Fits artwork, title and audio details in the existing compact width.</summary>
        ''' <param name="margin">Outer content margin in client pixels.</param>
        ''' <param name="width">Full compact content width in client pixels.</param>
        Private Sub ArrangeCompactCoverHeader(margin As Integer, width As Integer)
            Dim showCover As Boolean = Me.CheckBox_ShowCoverArt.Checked
            Dim side As Integer = Me.CoverScale(64)
            Dim gap As Integer = Me.CoverScale(8)
            Dim inset As Integer = If(showCover, side + gap, 0)
            Dim textLeft As Integer = margin + inset
            Dim textWidth As Integer = Math.Max(1, width - inset)
            Me.PlaylistPositionLabel.Text = Main.FormatPlaylistCounter(Me.currentPlaylistPosition, Me.currentPlaylistLength, True)
            Dim counterWidth As Integer = Me.MeasurePlaylistCounterWidth(textWidth)
            Me.PictureBox_CoverArt.SetBounds(margin, margin, side, side)
            Me.PictureBox_CoverArt.Visible = showCover
            Me.PlaylistPositionLabel.SetBounds(textLeft, margin + Math.Max(0, (Me.SongTitleLabel.Height - Me.PlaylistPositionLabel.Height) \ 2), counterWidth, Me.PlaylistPositionLabel.Height)
            Me.SongTitleLabel.SetBounds(textLeft + counterWidth, margin, Math.Max(1, textWidth - counterWidth), Me.SongTitleLabel.Height)
            Me.PlaylistPositionLabel.BringToFront()
            Me.SongTitleLabel.BringToFront()
            Main.PositionCompactAudio(Me.Label_Info_Value, textLeft, Me.SongTitleLabel.Bottom + gap, textWidth)
            Dim bottom As Integer = Math.Max(Me.Label_Info_Value.Bottom, If(showCover, margin + side, margin))
            Me.GroupBox_WACC.Location = New Point(margin, bottom + gap)
        End Sub

        ''' <summary>Creates the normal-only metadata glyphs and reserves room for the expanded path rows.</summary>
        Private Sub InitializeCoverArt()
            Me.playlistHeaderIcon.Name = "PictureBox_PlaylistHeaderIcon"
            Me.playlistHeaderIcon.AccessibleName = "Playlist position"
            Me.audioHeaderIcon.Name = "PictureBox_AudioHeaderIcon"
            Me.audioHeaderIcon.AccessibleName = "Audio properties"
            For Each glyph As PictureBox In {Me.playlistHeaderIcon, Me.audioHeaderIcon}
                glyph.TabStop = False
                glyph.BackColor = Me.TabPage_Monitor.BackColor
                glyph.ForeColor = Me.Label_Info_Value.ForeColor
                AddHandler glyph.Paint, AddressOf Me.MainHeaderIconPaint
                Me.TabPage_Monitor.Controls.Add(glyph)
            Next
            AddHandler Me.Label_Info_Value.TextChanged, AddressOf Me.AudioHeaderTextChanged

            ' The permanent metadata row replaces the old Info row. Reserve any extra scaled path-row space once.
            Dim requiredTop As Integer = Me.CoverDetailsFirstRow() + Me.TextBox_File.Height + Me.CoverScale(2) +
                                         Me.TextBox_Dir.Height + Me.CoverScale(8)
            Dim extra As Integer = Math.Max(0, requiredTop - Me.expandedPlaybackTop)
            If extra > 0 Then
                Me.expandedPlaybackTop += extra
                Me.expandedMinimumHeight += extra
                Dim expandedHeight As Integer = Me.Height + extra
                Me.MinimumSize = New Size(Me.MinimumSize.Width, Me.expandedMinimumHeight)
                Me.Height = expandedHeight
            End If
            Me.coverLayoutReady = True
            AddHandler Me.CheckBox_ShowCoverArt.CheckedChanged, AddressOf Me.ShowCoverArtChanged
        End Sub

        ''' <summary>Hides the waveform glyph when no audio properties are available.</summary>
        ''' <param name="sender">Shared audio readout.</param>
        ''' <param name="e">Text change notification.</param>
        Private Sub AudioHeaderTextChanged(sender As Object, e As EventArgs)
            Me.audioHeaderIcon.Visible = Me.Label_Info_Value.Text.Length > 0
        End Sub

        ''' <summary>Draws a scalable, palette-colored music-list or waveform glyph without bitmap resources.</summary>
        ''' <param name="sender">Normal header picture box being painted.</param>
        ''' <param name="e">Paint arguments.</param>
        Private Sub MainHeaderIconPaint(sender As Object, e As PaintEventArgs)
            Dim glyph As PictureBox = DirectCast(sender, PictureBox)
            Dim state As Drawing2D.GraphicsState = e.Graphics.Save()
            Try
                e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
                e.Graphics.ScaleTransform(CSng(glyph.ClientSize.Width / 16.0R), CSng(glyph.ClientSize.Height / 16.0R))
                Using stroke As New Pen(glyph.ForeColor, 1.4F) With {
                    .StartCap = Drawing2D.LineCap.Round, .EndCap = Drawing2D.LineCap.Round}
                    If glyph Is Me.playlistHeaderIcon Then
                        For Each y As Integer In {3, 6, 9}
                            e.Graphics.DrawLine(stroke, 1.5F, CSng(y), 8.0F, CSng(y))
                        Next
                        e.Graphics.DrawLine(stroke, 12.5F, 4.5F, 12.5F, 12.0F)
                        e.Graphics.DrawLine(stroke, 12.5F, 4.5F, 14.5F, 6.0F)
                        Using head As New SolidBrush(glyph.ForeColor)
                            e.Graphics.FillEllipse(head, 8.2F, 10.5F, 5.0F, 3.5F)
                        End Using
                    Else
                        Dim heights As Integer() = {4, 9, 13, 9, 4}
                        For index As Integer = 0 To heights.Length - 1
                            Dim x As Single = CSng(2 + index * 3)
                            Dim halfHeight As Single = CSng(heights(index) / 2.0R)
                            e.Graphics.DrawLine(stroke, x, 8.0F - halfHeight, x, 8.0F + halfHeight)
                        Next
                    End If
                End Using
            Finally
                e.Graphics.Restore(state)
            End Try
        End Sub

        ''' <summary>Applies artwork visibility and saves it through the existing preference mechanism.</summary>
        ''' <param name="sender">The artwork preference check box.</param>
        ''' <param name="e">Check state notification.</param>
        Private Sub ShowCoverArtChanged(sender As Object, e As EventArgs)
            If Me.compactMode Then
                Me.ArrangeCompactPlayback()
            Else
                Me.ApplyMainDetails()
            End If
            Me.UpdateCoverArt(If(Me.winampFileIsLocal, Me.winampFile, String.Empty))
            Me.SaveSettingsIfEnabled()
        End Sub

        ''' <summary>Requests a local cover only when the current identity or preference changes.</summary>
        ''' <param name="audioPath">Current local file, or empty for a stream or unavailable player.</param>
        Private Sub UpdateCoverArt(audioPath As String)
            Dim requested As String = If(Me.CheckBox_ShowCoverArt.Checked AndAlso Not Me.coverClosing,
                                         audioPath, String.Empty)
            If Not String.Equals(requested, Me.desiredCoverPath, StringComparison.OrdinalIgnoreCase) Then
                Me.desiredCoverPath = requested
                Me.coverAttemptedPath = String.Empty
                Me.ReplaceCoverArt(Nothing)
            End If
            Me.PollCoverArt()
        End Sub

        ''' <summary>Collects completed artwork on the UI thread and schedules at most one background read.</summary>
        Private Sub PollCoverArt()
            If Me.coverClosing Then Return

            If Me.coverReadTask IsNot Nothing Then
                If Not Me.coverReadTask.IsCompleted Then Return
                Dim completed As Task(Of Bitmap) = Me.coverReadTask
                Dim completedPath As String = Me.coverReadPath
                Me.coverReadTask = Nothing
                Me.coverReadPath = String.Empty
                Dim result As Bitmap = Nothing
                If completed.Status = TaskStatus.RanToCompletion Then
                    result = completed.Result
                ElseIf completed.IsFaulted Then
                    Trace.TraceWarning($"Could not load artwork for '{completedPath}': {completed.Exception}")
                End If
                If String.Equals(completedPath, Me.desiredCoverPath, StringComparison.OrdinalIgnoreCase) Then
                    Me.coverAttemptedPath = completedPath
                    Me.ReplaceCoverArt(result)
                ElseIf result IsNot Nothing Then
                    result.Dispose()
                End If
            End If

            If String.IsNullOrEmpty(Me.desiredCoverPath) OrElse
               String.Equals(Me.desiredCoverPath, Me.coverAttemptedPath, StringComparison.OrdinalIgnoreCase) Then Return
            Dim path As String = Me.desiredCoverPath
            Dim loader As Func(Of Bitmap) = Function() As Bitmap
                                               Return CoverArtReader.Load(path)
                                           End Function
            Me.coverReadPath = path
            Me.coverReadTask = Task.Run(Of Bitmap)(loader)
        End Sub

        ''' <summary>Releases the result of a background read abandoned during form disposal.</summary>
        ''' <param name="completed">The completed reader task.</param>
        Private Shared Sub DisposeCoverReadResult(completed As Task(Of Bitmap))
            If completed.Status = TaskStatus.RanToCompletion Then
                Dim image As Bitmap = completed.Result
                If image IsNot Nothing Then image.Dispose()
            ElseIf completed.IsFaulted Then
                Trace.TraceWarning($"Artwork reader failed while closing: {completed.Exception}")
            End If
        End Sub

        ''' <summary>Transfers image ownership to the shared picture box and releases its former image.</summary>
        ''' <param name="image">New owned image, or Nothing to display the placeholder.</param>
        Private Sub ReplaceCoverArt(image As Image)
            Dim previous As Image = Me.PictureBox_CoverArt.Image
            Me.PictureBox_CoverArt.Image = image
            Me.PictureBox_CoverArt.Cursor = If(image Is Nothing, Cursors.Default, Cursors.Hand)
            If previous IsNot Nothing Then previous.Dispose()
            Me.PictureBox_CoverArt.Invalidate()
        End Sub

        ''' <summary>Clears the reader's target and releases owned artwork when the form closes.</summary>
        Private Sub CloseCoverArt()
            If Me.coverClosing Then Return
            Me.coverClosing = True
            Me.desiredCoverPath = String.Empty
            Dim pending As Task(Of Bitmap) = Me.coverReadTask
            Me.coverReadTask = Nothing
            If pending IsNot Nothing Then
                pending.ContinueWith(AddressOf Main.DisposeCoverReadResult, CancellationToken.None,
                                     TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default)
            End If
            If Me.PictureBox_CoverArt IsNot Nothing AndAlso Not Me.PictureBox_CoverArt.IsDisposed Then
                Me.ReplaceCoverArt(Nothing)
            End If
        End Sub

        ''' <summary>Draws a theme-aware record symbol when artwork is absent.</summary>
        ''' <param name="sender">Shared cover picture box.</param>
        ''' <param name="e">Paint arguments.</param>
        Private Sub CoverArtPaint(sender As Object, e As PaintEventArgs) Handles PictureBox_CoverArt.Paint
            If Me.PictureBox_CoverArt.Image IsNot Nothing Then Return
            Dim area As Rectangle = Me.PictureBox_CoverArt.ClientRectangle
            Dim side As Integer = Math.Max(1, Math.Min(area.Width, area.Height) * 2 \ 3)
            Dim x As Integer = (area.Width - side) \ 2
            Dim y As Integer = (area.Height - side) \ 2
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            Using outline As New Pen(Me.PictureBox_CoverArt.ForeColor, CSng(Math.Max(1, Me.CoverScale(1))))
                e.Graphics.DrawEllipse(outline, x, y, side, side)
                For Each fraction As Integer In {2, 4}
                    Dim ring As Integer = Math.Max(1, side \ fraction)
                    e.Graphics.DrawEllipse(outline, (area.Width - ring) \ 2, (area.Height - ring) \ 2, ring, ring)
                Next
            End Using
        End Sub

        ''' <summary>Opens an independent enlarged cover when the user left-clicks the artwork.</summary>
        ''' <param name="sender">Shared cover picture box.</param>
        ''' <param name="e">Mouse click notification.</param>
        Private Sub CoverArtClick(sender As Object, e As MouseEventArgs) Handles PictureBox_CoverArt.MouseClick
            If e.Button <> MouseButtons.Left OrElse Me.PictureBox_CoverArt.Image Is Nothing Then Return
            Using image As New Bitmap(Me.PictureBox_CoverArt.Image)
                Dim working As Rectangle = Screen.FromControl(Me).WorkingArea
                Dim side As Integer = Math.Max(64, Math.Min(Me.CoverScale(640), Math.Min(working.Width, working.Height) - Me.CoverScale(100)))
                Using dialog As New Form With {
                    .Text = "Cover art", .StartPosition = FormStartPosition.CenterParent,
                    .Icon = Me.Icon, .ShowIcon = True,
                    .ShowInTaskbar = False, .MinimizeBox = False, .MaximizeBox = True, .KeyPreview = True,
                    .BackColor = Me.PictureBox_CoverArt.BackColor, .ClientSize = New Size(side, side)}
                    Dim picture As New PictureBox With {.Dock = DockStyle.Fill, .Image = image, .SizeMode = PictureBoxSizeMode.Zoom}
                    dialog.Controls.Add(picture)
                    AddHandler dialog.HandleCreated,
                        Sub(s As Object, args As EventArgs) Me.ApplyDarkTitleBar(DirectCast(s, Form))
                    AddHandler picture.MouseDoubleClick,
                        Sub(s As Object, args As MouseEventArgs)
                            If args.Button = MouseButtons.Left Then
                                dialog.WindowState = If(dialog.WindowState = FormWindowState.Maximized,
                                                        FormWindowState.Normal, FormWindowState.Maximized)
                            End If
                        End Sub
                    AddHandler dialog.KeyDown, Sub(s As Object, args As KeyEventArgs)
                                                   If args.KeyCode = Keys.Escape Then dialog.Close()
                                               End Sub
                    dialog.ShowDialog(Me)
                End Using
            End Using
        End Sub

#End Region

    End Class

End Namespace
