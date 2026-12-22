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

        ''' <summary>Returns the collapsed playback top, leaving space for optional artwork.</summary>
        ''' <returns>The first row available for playback with details hidden.</returns>
        Private Function CoverDetailsFirstRow() As Integer
            If Me.CheckBox_ShowDetails.Checked Then Return Me.TextBox_File.Top
            If Me.CheckBox_ShowCoverArt.Checked Then
                Return Math.Max(Me.TextBox_File.Top, Me.CoverScale(10) + Me.CoverScale(64) + Me.CoverScale(8))
            End If
            Return Math.Max(Me.TextBox_File.Top,
                            Me.CoverScale(10) + Me.PlaylistPositionLabel.Height + Me.CoverScale(4) + Me.SongTitleLabel.Height + Me.CoverScale(8))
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

        ''' <summary>Positions the shared artwork and song information without moving playback controls.</summary>
        Private Sub ArrangeMainCoverHeader()
            If Not Me.coverLayoutReady OrElse Me.compactMode OrElse Me.changingMode Then Return
            Dim showCover As Boolean = Me.CheckBox_ShowCoverArt.Checked
            Dim showDetails As Boolean = Me.CheckBox_ShowDetails.Checked
            Dim left As Integer = Me.ListView_Monitor.Left
            Dim right As Integer = Me.ListView_Monitor.Right
            Dim top As Integer = Me.CoverScale(10)
            Dim gap As Integer = Me.CoverScale(8)
            Dim side As Integer = Me.CoverScale(If(showDetails, 112, 64))
            Dim inset As Integer = If(showCover, side + gap, 0)
            Dim textLeft As Integer = left + inset
            Dim textWidth As Integer = Math.Max(1, right - textLeft)
            Dim valueLeft As Integer = textLeft + Me.CoverScale(40)
            Me.PlaylistPositionLabel.Text = Main.FormatPlaylistCounter(Me.currentPlaylistPosition, Me.currentPlaylistLength, showDetails)
            Dim counterWidth As Integer = Me.MeasurePlaylistCounterWidth(textWidth)
            Dim counterTop As Integer = top
            Dim titleTop As Integer
            Dim titleLeft As Integer = textLeft
            Dim titleWidth As Integer = textWidth

            If showDetails Then
                counterTop = top + Math.Max(0, (Me.SongTitleLabel.Height - Me.PlaylistPositionLabel.Height) \ 2)
                titleLeft += counterWidth
                titleWidth = Math.Max(1, textWidth - counterWidth)
                titleTop = top
            Else
                titleTop = If(showCover,
                              top + Math.Max(0, side - Me.SongTitleLabel.Height),
                              top + Me.PlaylistPositionLabel.Height + Me.CoverScale(4))
            End If

            Me.PictureBox_CoverArt.SetBounds(left, top, side, side)
            Me.PictureBox_CoverArt.Visible = showCover
            Me.PlaylistPositionLabel.SetBounds(textLeft, counterTop, counterWidth, Me.PlaylistPositionLabel.Height)
            Me.SongTitleLabel.SetBounds(titleLeft, titleTop, titleWidth, Me.SongTitleLabel.Height)
            Me.PlaylistPositionLabel.BringToFront()
            Me.SongTitleLabel.BringToFront()
            For Each caption As Control In {DirectCast(Me.Label_File, Control), Me.Label_Dir, Me.Label1}
                caption.Left = textLeft
            Next
            For Each value As Control In {DirectCast(Me.TextBox_File, Control), Me.TextBox_Dir, Me.Label_Info_Value}
                value.SetBounds(valueLeft, value.Top, Math.Max(1, right - valueLeft), value.Height)
            Next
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

        ''' <summary>Enables the artwork preference after the INI has been read.</summary>
        Private Sub InitializeCoverArt()
            Me.coverLayoutReady = True
            AddHandler Me.CheckBox_ShowCoverArt.CheckedChanged, AddressOf Me.ShowCoverArtChanged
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
