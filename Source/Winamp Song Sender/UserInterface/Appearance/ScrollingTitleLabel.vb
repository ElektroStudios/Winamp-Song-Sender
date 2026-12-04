#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

Imports System.Drawing
Imports System.Windows.Forms

Namespace Appearance
    ''' <summary>Displays the full current title by scrolling only the overflowing part.</summary>
    Public NotInheritable Class ScrollingTitleLabel
        Inherits Label

        ''' <summary>The UI-thread animation clock.</summary>
        Private ReadOnly clock As New Timer()
        ''' <summary>Shows the entire title immediately on hover.</summary>
        Private ReadOnly fullTitle As New ToolTip()
        ''' <summary>The complete measured text width, in device pixels.</summary>
        Private textWidth As Integer
        ''' <summary>The distance scrolled from the left edge, in device pixels.</summary>
        Private offset As Integer
        ''' <summary>Identifies the track even if successive files share a display title.</summary>
        Private currentSource As String = String.Empty
        ''' <summary>Remembers a manual pause within the current window mode.</summary>
        Private paused As Boolean
        ''' <summary>Indicates that the end pause is in progress.</summary>
        Private atEnd As Boolean
        ''' <summary>Indicates that a left-button gesture has captured the mouse.</summary>
        Private trackingMouse As Boolean
        ''' <summary>Indicates that the gesture exceeded the horizontal drag threshold.</summary>
        Private dragging As Boolean
        ''' <summary>The mouse X coordinate at the start of the gesture, in device pixels.</summary>
        Private pressX As Integer
        ''' <summary>The scroll offset at the start of the gesture, in device pixels.</summary>
        Private pressOffset As Integer
        ''' <summary>Indicates that the press is the second half of a double click.</summary>
        Private doublePress As Boolean

        Private Const Flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or
            TextFormatFlags.NoPrefix Or TextFormatFlags.VerticalCenter Or TextFormatFlags.PreserveGraphicsClipping

        ''' <summary>Initializes a new instance of the <see cref="ScrollingTitleLabel"/> class.</summary>
        Public Sub New()
            ' Keep the full press/move/release sequence in WinForms, including capture outside the label.
            Me.SetStyle(ControlStyles.UserMouse Or ControlStyles.StandardDoubleClick, True)
            Me.SetStyle(ControlStyles.StandardClick, False)
            Me.AutoSize = False
            Me.DoubleBuffered = True
            Me.TabStop = False
            AddHandler Me.clock.Tick, AddressOf Me.Advance
        End Sub

        ''' <summary>Updates the title and clears the pause when playback changes tracks.</summary>
        ''' <param name="source">The full path or stream address.</param>
        ''' <param name="title">The current Winamp title.</param>
        Friend Sub SetTrack(source As String, title As String)
            Dim sameTitle As Boolean = String.Equals(Me.Text, title, StringComparison.Ordinal)
            If sameTitle AndAlso String.Equals(Me.currentSource, source, StringComparison.Ordinal) Then Return
            Me.currentSource = source
            Me.CancelGesture()
            Me.paused = False
            If sameTitle Then
                Me.Restart()
            Else
                Me.Text = title
            End If
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button <> MouseButtons.Left OrElse Me.textWidth <= Me.ClientSize.Width Then Return
            Me.trackingMouse = True
            Me.dragging = False
            Me.pressX = e.X
            Me.pressOffset = Me.offset
            Me.doublePress = e.Clicks >= 2
            Me.clock.Stop()
            Me.fullTitle.Hide(Me)
            Me.Capture = True
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            If Me.trackingMouse Then Me.UpdateDrag(e.X)
        End Sub

        ''' <summary>Moves the text with the mouse within the visible scroll range.</summary>
        ''' <param name="mouseX">The mouse X coordinate in client pixels.</param>
        Private Sub UpdateDrag(mouseX As Integer)
            Dim displacement As Integer = mouseX - Me.pressX
            If Not Me.dragging AndAlso Math.Abs(displacement) < Math.Max(1, SystemInformation.DragSize.Width \ 2) Then Return
            Me.dragging = True
            Me.offset = Math.Max(0, Math.Min(Me.textWidth - Me.ClientSize.Width, Me.pressOffset - displacement))
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            If e.Button = MouseButtons.Left AndAlso Me.trackingMouse Then
                Me.UpdateDrag(e.X)
                If Not Me.dragging Then
                    If Me.doublePress Then
                        Me.offset = 0
                        Me.paused = False
                        Me.Invalidate()
                    Else
                        Me.paused = Not Me.paused
                    End If
                End If
                Me.trackingMouse = False
                ' The WinForms mouse-up handler releases capture after this override returns.
                Me.ResumeAnimation()
            End If
            MyBase.OnMouseUp(e)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Me.trackingMouse AndAlso Not Me.Capture Then
                Me.trackingMouse = False
                Me.ResumeAnimation()
            End If
        End Sub

        ''' <summary>Starts automatic scrolling from the beginning after a window mode change.</summary>
        Friend Sub ResetForWindowMode()
            Me.CancelGesture()
            Me.paused = False
            Me.Restart()
        End Sub

        ''' <summary>Releases capture without completing a click.</summary>
        Private Sub CancelGesture()
            If Not Me.trackingMouse Then Return
            Me.trackingMouse = False
            Me.Capture = False
        End Sub

        ''' <summary>Resumes automatic scrolling from the current offset when applicable.</summary>
        Private Sub ResumeAnimation()
            If Me.paused OrElse Me.trackingMouse OrElse Me.Disposing OrElse Me.IsDisposed OrElse
                Not Me.Visible OrElse Not Me.IsHandleCreated OrElse Me.ClientSize.Width <= 0 OrElse
                Me.textWidth <= Me.ClientSize.Width Then Return
            Me.atEnd = Me.offset >= Me.textWidth - Me.ClientSize.Width
            Me.clock.Interval = If(Me.atEnd, 1200, If(Me.offset = 0, 900, 30))
            Me.clock.Start()
        End Sub

        ''' <summary>Restarts at the beginning when the track or available space changes.</summary>
        Private Sub Restart()
            If Me.clock Is Nothing OrElse Me.IsDisposed OrElse Me.Disposing Then Return
            Me.CancelGesture()
            Me.clock.Stop()
            If Not Me.paused Then Me.offset = 0
            Me.atEnd = False
            Me.textWidth = TextRenderer.MeasureText(Me.Text, Me.Font, New Size(Integer.MaxValue, Integer.MaxValue), Flags).Width
            Me.offset = Math.Min(Me.offset, Math.Max(0, Me.textWidth - Me.ClientSize.Width))
            Me.fullTitle.SetToolTip(Me, If(Me.textWidth > Me.ClientSize.Width, Me.Text, Nothing))
            Me.ResumeAnimation()
            Me.Invalidate()
        End Sub

        ''' <summary>Advances the title and pauses at each end for reading.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub Advance(sender As Object, e As EventArgs)
            If Me.paused OrElse Me.trackingMouse Then Return
            Dim limit As Integer = Math.Max(0, Me.textWidth - Me.ClientSize.Width)
            If Me.atEnd Then
                Me.Restart()
            Else
                Me.offset = Math.Min(limit, Me.offset + Math.Max(1, CInt(2.0R * Me.DeviceDpi / 96.0R)))
                Me.atEnd = (Me.offset = limit)
                Me.clock.Interval = If(Me.atEnd, 1200, 30)
                Me.Invalidate()
            End If
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim area As New Rectangle(-Me.offset, 0, Math.Max(Me.textWidth, Me.ClientSize.Width), Me.ClientSize.Height)
            TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, area, Me.ForeColor, Flags)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            Me.Restart()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnVisibleChanged(e As EventArgs)
            MyBase.OnVisibleChanged(e)
            Me.Restart()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnSizeChanged(e As EventArgs)
            MyBase.OnSizeChanged(e)
            Me.Restart()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            Me.Restart()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnTextChanged(e As EventArgs)
            MyBase.OnTextChanged(e)
            Me.Restart()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
            Me.trackingMouse = False
            Me.clock.Stop()
            MyBase.OnHandleDestroyed(e)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                Me.clock.Stop()
                RemoveHandler Me.clock.Tick, AddressOf Me.Advance
            End If
            Try
                MyBase.Dispose(disposing)
            Finally
                If disposing Then
                    Me.clock.Dispose()
                    Me.fullTitle.Dispose()
                End If
            End Try
        End Sub
    End Class
End Namespace
