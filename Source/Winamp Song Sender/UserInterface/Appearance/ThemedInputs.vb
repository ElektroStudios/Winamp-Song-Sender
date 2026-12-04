Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace Appearance

    ''' <summary>Draws drop-down items and the Gray arrow while retaining the native ComboBox.</summary>
    Public Class ThemedComboBox
        Inherits ComboBox

        ''' <summary>Creates a combo with stable native styles across theme changes.</summary>
        Public Sub New()
            Me.DrawMode = DrawMode.OwnerDrawFixed
            Me.FlatStyle = FlatStyle.Flat
        End Sub

        Private hovered As Boolean
        Private dark As Boolean

        ''' <summary>Updates the owner drawing mode without changing items and selection.</summary>
        '''
        ''' <param name="value">
        ''' <see langword="True"/> to enable the value option; otherwise, <see langword="False"/>.
        ''' </param>
        Friend Sub UseGrayTheme(value As Boolean)
            Me.dark = value
            If Me.ItemHeight <> Me.Font.Height + 4 Then Me.ItemHeight = Me.Font.Height + 4
            If Me.IsHandleCreated Then Me.ApplyListTheme()
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            If Me.ItemHeight <> Me.Font.Height + 4 Then Me.ItemHeight = Me.Font.Height + 4
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)
            Dim edit As Boolean = (e.State And DrawItemState.ComboBoxEdit) <> 0
            Dim selected As Boolean = Not edit AndAlso (e.State And DrawItemState.Selected) <> 0
            Dim fill As Color = If(selected, If(Me.dark, ThemePalette.Selection, SystemColors.Highlight), Me.BackColor)
            Using brush As New SolidBrush(fill)
                e.Graphics.FillRectangle(brush, e.Bounds)
            End Using
            If e.Index >= 0 AndAlso e.Index < Me.Items.Count Then
                Dim bounds As Rectangle = Rectangle.Inflate(e.Bounds, -2, 0)
                TextRenderer.DrawText(e.Graphics, Me.GetItemText(Me.Items(e.Index)), Me.Font, bounds,
                                      If(Me.Enabled, If(selected AndAlso Not Me.dark, SystemColors.HighlightText, Me.ForeColor), SystemColors.GrayText),
                                      TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.PreserveGraphicsTranslateTransform)
            End If
            If Not edit AndAlso (e.State And DrawItemState.Focus) <> 0 Then
                ThemePalette.Outline(e.Graphics, e.Bounds, ThemePalette.Accent)
            End If
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            If Me.dark Then Me.ApplyListTheme()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnDropDown(e As EventArgs)
            If Me.dark Then Me.ApplyListTheme()
            MyBase.OnDropDown(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnDropDownClosed(e As EventArgs)
            MyBase.OnDropDownClosed(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
            MyBase.OnSelectedIndexChanged(e)
            If Me.dark Then Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            Me.hovered = True
            MyBase.OnMouseEnter(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            Me.hovered = False
            MyBase.OnMouseLeave(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub WndProc(ByRef message As Message)
            If Me.DropDownStyle = ComboBoxStyle.DropDownList Then
                Select Case message.Msg
                    Case NativePainting.PaintMessage
                        NativePainting.Paint(message.HWnd, AddressOf Me.DrawClosedList)
                        message.Result = IntPtr.Zero
                        Return
                    Case NativePainting.PrintClientMessage
                        NativePainting.DrawToContext(message.WParam, AddressOf Me.DrawClosedList)
                        message.Result = IntPtr.Zero
                        Return
                    Case NativePainting.EraseBackgroundMessage
                        message.Result = New IntPtr(1)
                        Return
                End Select
            End If
            MyBase.WndProc(message)
        End Sub

        ''' <summary>Paints the collapsed field while the native control manages its popup and input.</summary>
        '''
        ''' <param name="graphics">
        ''' The <see cref="Graphics"/> to use.
        ''' </param>
        Private Sub DrawClosedList(graphics As Graphics)
            Dim client As Rectangle = Me.ClientRectangle
            Dim buttonWidth As Integer = Math.Min(client.Width, CInt(18.0F * graphics.DpiX / 96.0F))
            Dim button As New Rectangle(client.Right - buttonWidth, 1, buttonWidth, Math.Max(0, client.Height - 2))
            Dim ink As Color = If(Me.Enabled, Me.ForeColor, If(Me.dark, ThemePalette.DisabledText, SystemColors.GrayText))
            Using field As New SolidBrush(Me.BackColor),
                  arrow As New SolidBrush(If(Me.dark, If(Me.DroppedDown OrElse Me.hovered, ThemePalette.Selection, ThemePalette.Raised), SystemColors.Control))
                graphics.FillRectangle(field, client)
                graphics.FillRectangle(arrow, button)
            End Using
            ThemePalette.Chevron(graphics, button, False, ink)
            ThemePalette.Outline(graphics, client, If(Me.Enabled AndAlso (Me.Focused OrElse Me.hovered), If(Me.dark, ThemePalette.Accent, SystemColors.Highlight), If(Me.dark, ThemePalette.Border, SystemColors.WindowFrame)))
            Dim caption As Rectangle = Rectangle.FromLTRB(client.Left + 3, 0, button.Left - 2, client.Bottom)
            If caption.Width > 0 AndAlso Me.SelectedIndex >= 0 Then
                TextRenderer.DrawText(graphics, Me.GetItemText(Me.SelectedItem), Me.Font, caption, ink,
                                      TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis Or TextFormatFlags.PreserveGraphicsTranslateTransform)
            End If
        End Sub

        ''' <summary>Requests the matching scrollbar palette for the native dropdown window.</summary>
        Private Sub ApplyListTheme()
            Dim details As New ComboBoxInfo With {.Size = Marshal.SizeOf(Of ComboBoxInfo)()}
            If GetComboBoxInfo(Me.Handle, details) AndAlso details.ListWindow <> IntPtr.Zero Then
                NativePainting.SetWindowTheme(details.ListWindow, If(Me.dark AndAlso ThemePalette.IsDark, "DarkMode_Explorer", Nothing), Nothing)
            End If
        End Sub

        ''' <summary>Retrieves native combo box geometry and child handles.</summary>
        ''' <param name="window">Target window handle.</param>
        ''' <param name="details">Receives the native combo box information.</param>
        ''' <returns>True if Windows populated the supplied structure.</returns>
        <DllImport("user32.dll")>
        Private Shared Function GetComboBoxInfo(window As IntPtr, ByRef details As ComboBoxInfo) As Boolean
        End Function

        <StructLayout(LayoutKind.Sequential)>
        Private Structure ComboBoxInfo
            Friend Size As Integer
            Friend ItemBounds As NativePainting.NativeBounds
            Friend ButtonBounds As NativePainting.NativeBounds
            Friend ButtonState As Integer
            Friend ComboWindow As IntPtr
            Friend ItemWindow As IntPtr
            Friend ListWindow As IntPtr
        End Structure
    End Class

    ''' <summary>Paints the spinner child while leaving native editing and repeat clicks intact.</summary>
    Public Class ThemedNumericUpDown
        Inherits NumericUpDown

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Private dark As Boolean
        Private spinner As PaintedChild

        ''' <summary>Selects a Gray renderer for the native up/down buttons.</summary>
        '''
        ''' <param name="value">
        ''' <see langword="True"/> to enable the value option; otherwise, <see langword="False"/>.
        ''' </param>
        Friend Sub UseGrayTheme(value As Boolean)
            Me.dark = value
            If Me.IsHandleCreated Then Me.ApplySpinner()
            Me.Invalidate(True)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            Me.ApplySpinner()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
            Me.spinner?.ReleaseHandle()
            Me.spinner = Nothing
            MyBase.OnHandleDestroyed(e)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            If Me.dark AndAlso Me.BorderStyle <> BorderStyle.None Then
                ThemePalette.Outline(e.Graphics, Me.ClientRectangle, ThemePalette.Border)
            End If
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            Me.spinner?.Refresh()
        End Sub

        ''' <summary>Updates the child painter after a palette or handle change.</summary>
        Private Sub ApplySpinner()
            For Each child As Control In Me.Controls
                If TypeOf child Is TextBox Then
                    child.BackColor = Me.BackColor
                    child.ForeColor = Me.ForeColor
                    Continue For
                End If
                If Me.spinner IsNot Nothing Then
                    Me.spinner.ReleaseHandle()
                    Me.spinner = Nothing
                End If
                If Me.dark Then
                    Me.spinner = New PaintedChild(child.Handle, Sub(graphics As Graphics) Me.DrawSpinner(child, graphics))
                Else
                    child.Invalidate()
                End If
            Next
        End Sub

        ''' <summary>Draws both halves of the native spinner.</summary>
        '''
        ''' <param name="child">
        ''' The child.
        ''' </param>
        '''
        ''' <param name="graphics">
        ''' The <see cref="Graphics"/> to use.
        ''' </param>
        Private Sub DrawSpinner(child As Control, graphics As Graphics)
            Dim bounds As Rectangle = child.ClientRectangle
            Dim split As Integer = bounds.Height \ 2
            Dim up As New Rectangle(0, 0, bounds.Width, split)
            Dim down As New Rectangle(0, split, bounds.Width, bounds.Height - split)
            Using brush As New SolidBrush(ThemePalette.Raised)
                graphics.FillRectangle(brush, bounds)
            End Using
            If split > 0 Then
                Using divider As New Pen(ThemePalette.Border)
                    graphics.DrawLine(divider, bounds.Left, split, bounds.Right, split)
                End Using
            End If
            Dim ink As Color = If(Me.Enabled, ThemePalette.Text, ThemePalette.DisabledText)
            ThemePalette.Chevron(graphics, up, True, ink)
            ThemePalette.Chevron(graphics, down, False, ink)
        End Sub
    End Class

    ''' <summary>Preserves native text editing while painting a muted Gray border.</summary>
    Public Class ThemedTextBox
        Inherits TextBox

        Private dark As Boolean

        ''' <summary>Applies or removes custom rendering for the current surface.</summary>
        ''' <param name="value">Whether to enable custom gray rendering.</param>
        Friend Sub UseGrayTheme(value As Boolean)
            Me.dark = value
            NativePainting.RefreshFrame(Me)
        End Sub

        ''' <summary>Handles native painting messages and forwards other requests to the base control.</summary>
        ''' <param name="message">Native message to process.</param>
        Protected Overrides Sub WndProc(ByRef message As Message)
            ' A plain one-pixel frame has no native scrollbar or sizing area to paint.
            If Me.dark AndAlso message.Msg = NativePainting.NonClientPaintMessage AndAlso
               Me.BorderStyle = BorderStyle.FixedSingle AndAlso Me.ScrollBars = ScrollBars.None Then
                NativePainting.DrawFrame(message.HWnd, Me.BorderStyle)
                message.Result = IntPtr.Zero
                Return
            End If
            MyBase.WndProc(message)
            If Me.dark AndAlso message.Msg = NativePainting.NonClientPaintMessage Then
                NativePainting.DrawFrame(message.HWnd, Me.BorderStyle)
            End If
        End Sub
    End Class

    ''' <summary>Preserves picture content and replaces only its native frame in Gray.</summary>
    Public Class ThemedPictureBox
        Inherits PictureBox

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Private dark As Boolean

        ''' <summary>Applies or removes custom rendering for the current surface.</summary>
        ''' <param name="value">Whether to enable custom gray rendering.</param>
        Friend Sub UseGrayTheme(value As Boolean)
            Me.dark = value
            NativePainting.RefreshFrame(Me)
        End Sub

        ''' <summary>Handles native painting messages and forwards other requests to the base control.</summary>
        ''' <param name="message">Native message to process.</param>
        Protected Overrides Sub WndProc(ByRef message As Message)
            ' A plain one-pixel frame has no native scrollbar or sizing area to paint.
            If Me.dark AndAlso message.Msg = NativePainting.NonClientPaintMessage AndAlso
               Me.BorderStyle = BorderStyle.FixedSingle Then
                NativePainting.DrawFrame(message.HWnd, Me.BorderStyle)
                message.Result = IntPtr.Zero
                Return
            End If
            MyBase.WndProc(message)
            If Me.dark AndAlso message.Msg = NativePainting.NonClientPaintMessage Then
                NativePainting.DrawFrame(message.HWnd, Me.BorderStyle)
            End If
        End Sub
    End Class
    ''' <summary>Ignores empty end margins and tracks captured drags outside the rail.</summary>
    Public Class PlaybackTrackBar
        Inherits Global.gTrackBar.gTrackBar

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Private tracking As Boolean
        Private wheelRemainder As Integer
        Private endRequestedDuringDrag As Boolean

        ''' <summary>Enables explicit wheel handling for the playback position slider only.</summary>
        Friend Property SeekWheelStep As Integer

        ''' <summary>Signals the first right-end drag, release or forward wheel step.</summary>
        Friend Event EndRequested As EventHandler


        ''' <summary>Gets whether the current pointer gesture owns playback synchronization.</summary>
        Friend ReadOnly Property IsTrackingPointer As Boolean
            Get
                Return Me.tracking
            End Get
        End Property

        ''' <summary>Checks whether a press should reach the slider.</summary>
        ''' <param name="location">Pointer position relative to the slider.</param>
        ''' <returns>True when the point is inside the interactive span or thumb.</returns>
        Private Function AcceptsPointer(location As Point) As Boolean
            Return Core.PlaybackRail.HitTest(location, Me.ClientSize, Me.SliderSize,
                                             Me.Orientation = System.Windows.Forms.Orientation.Vertical,
                                             Me.MinValue, Me.MaxValue, Me.Value, Me.SliderWidthLow)
        End Function

        ''' <summary>Pass empty end margins to the parent before Windows assigns focus or capture.</summary>
        ''' <param name="m">Native message containing the hit-test coordinates.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            Const WmNcHitTest As Integer = &H84
            Const HtTransparent As Integer = -1
            If m.Msg = WmNcHitTest AndAlso Not Me.tracking Then
                Dim packed As Long = m.LParam.ToInt64()
                Dim x As Integer = CInt((packed And &HFFFFL) Xor &H8000L) - 32768
                Dim y As Integer = CInt(((packed >> 16) And &HFFFFL) Xor &H8000L) - 32768
                If Not Me.AcceptsPointer(Me.PointToClient(New Point(x, y))) Then
                    m.Result = New IntPtr(HtTransparent)
                    Return
                End If
            End If
            MyBase.WndProc(m)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            If Not Me.AcceptsPointer(e.Location) Then Return
            If e.Button = MouseButtons.Left AndAlso Me.JumpToMouse Then
                Me.tracking = True
                Me.endRequestedDuringDrag = False
                Me.ApplyPointer(e.Location)
            End If
            MyBase.OnMouseDown(e)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            If Me.tracking AndAlso (e.Button And MouseButtons.Left) <> MouseButtons.None Then
                ' The inherited drag handler writes the previous position before moving the thumb.
                If Me.endRequestedDuringDrag Then Return
                Me.ApplyPointer(e.Location)
                If Me.SeekWheelStep > 0 AndAlso Me.Value = Me.MaxValue Then
                    Me.endRequestedDuringDrag = True
                    RaiseEvent EndRequested(Me, EventArgs.Empty)
                End If
                Return
            End If
            MyBase.OnMouseMove(e)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            If e.Button = MouseButtons.Left AndAlso Me.JumpToMouse AndAlso Not Me.tracking Then Return
            Dim atEnd As Boolean = False
            If Me.tracking AndAlso e.Button = MouseButtons.Left Then
                If Not Me.endRequestedDuringDrag Then
                    Me.ApplyPointer(e.Location)
                    atEnd = Me.SeekWheelStep > 0 AndAlso Me.Value = Me.MaxValue
                End If
                Me.tracking = False
            End If
            MyBase.OnMouseUp(e)
            If atEnd Then RaiseEvent EndRequested(Me, EventArgs.Empty)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
            If Me.SeekWheelStep <= 0 Then
                MyBase.OnMouseWheel(e)
                Return
            End If
            If TypeOf e Is HandledMouseEventArgs Then DirectCast(e, HandledMouseEventArgs).Handled = True
            If Not Me.Enabled OrElse Me.tracking OrElse Me.MaxValue <= 0 Then Return
            Dim detent As Integer = SystemInformation.MouseWheelScrollDelta
            Me.wheelRemainder += e.Delta
            Dim steps As Integer = Me.wheelRemainder \ detent
            Me.wheelRemainder = Me.wheelRemainder Mod detent
            If steps = 0 Then Return
            Dim target As Integer = Core.PlaybackRail.WheelPosition(Me.Value, Me.MaxValue, steps, Me.SeekWheelStep)
            Me.Value = target
            If steps > 0 AndAlso target = Me.MaxValue Then RaiseEvent EndRequested(Me, EventArgs.Empty)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            If Not Me.Capture Then Me.tracking = False
            MyBase.OnMouseCaptureChanged(e)
        End Sub

        ''' <summary>Updates the slider value from the current client coordinate.</summary>
        ''' <param name="location">Pointer position relative to the slider.</param>
        Private Sub ApplyPointer(location As Point)
            Dim vertical As Boolean = Me.Orientation = System.Windows.Forms.Orientation.Vertical
            Me.Value = Core.PlaybackRail.ValueAt(If(vertical, location.Y, location.X),
                                                If(vertical, Me.ClientSize.Height, Me.ClientSize.Width),
                                                If(vertical, Me.SliderSize.Height, Me.SliderSize.Width),
                                                vertical, Me.MinValue, Me.MaxValue)
        End Sub
    End Class
End Namespace
