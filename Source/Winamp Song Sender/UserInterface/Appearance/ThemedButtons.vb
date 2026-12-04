Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Windows.Forms

Namespace Appearance

    ''' <summary>Retains native button input and paints every button state in Gray.</summary>
    Public Class ThemedButton
        Inherits Button

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Friend Property GrayTheme As Boolean

        Private hovered As Boolean
        Private pressed As Boolean

        ''' <summary>Updates the button appearance when the pointer enters.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            Me.hovered = True
            Me.Invalidate()
        End Sub

        ''' <summary>Clears the hover appearance when the pointer leaves.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            Me.hovered = False
            Me.Invalidate()
        End Sub

        ''' <summary>Updates the pressed appearance for a mouse press.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button = MouseButtons.Left Then Me.pressed = True
            Me.Invalidate()
        End Sub

        ''' <summary>Restores the button appearance after a mouse release.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            Me.pressed = False
            MyBase.OnMouseUp(e)
            Me.Invalidate()
        End Sub

        ''' <summary>Clears the pressed appearance when the button loses capture.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Not Me.Capture Then Me.pressed = False
            Me.Invalidate()
        End Sub

        ''' <summary>Updates the pressed appearance during keyboard activation.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            MyBase.OnKeyDown(e)
            If e.KeyCode = Keys.Space Then Me.pressed = True
            Me.Invalidate()
        End Sub

        ''' <summary>Restores the button appearance after keyboard activation.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
            Me.pressed = False
            MyBase.OnKeyUp(e)
            Me.Invalidate()
        End Sub

        ''' <summary>Clears the pressed state when keyboard focus leaves the button.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnLostFocus(e As EventArgs)
            Me.pressed = False
            MyBase.OnLostFocus(e)
            Me.Invalidate()
        End Sub

        ''' <summary>Refreshes the button when its enabled state changes.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            If Not Me.Enabled Then
                Me.pressed = False
                Me.hovered = False
            End If
            MyBase.OnEnabledChanged(e)
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            If Not Me.GrayTheme Then
                MyBase.OnPaint(e)
                Return
            End If
            Dim fill As Color = If(Not Me.Enabled, ThemePalette.Raised,
                If(Me.pressed AndAlso (Me.hovered OrElse Me.Focused), ThemePalette.Selection,
                   If(Me.hovered, ThemePalette.Raised, ThemePalette.Field)))
            ' The original transport artwork uses near-white pixels on a transparent background.
            If Not ThemePalette.IsDark AndAlso Me.Name.StartsWith("Button_WACC_", StringComparison.Ordinal) Then
                fill = If(Not Me.Enabled, ThemePalette.DisabledText,
                          If(Me.pressed, ThemePalette.Text, If(Me.hovered, ControlPaint.Light(ThemePalette.Accent, 0.12F), ThemePalette.Accent)))
            End If
            e.Graphics.Clear(fill)
            ThemePalette.Outline(e.Graphics, Me.ClientRectangle,
                                 If(Me.Enabled AndAlso Me.Focused AndAlso Me.ShowFocusCues, ThemePalette.Accent, ThemePalette.Border))
            Dim glyph As Image = If(Me.BackgroundImage, Me.Image)
            If glyph IsNot Nothing Then
                Dim width As Integer = glyph.Width
                Dim height As Integer = glyph.Height
                If Me.BackgroundImage IsNot Nothing AndAlso Me.BackgroundImageLayout = ImageLayout.Zoom Then
                    Dim scale As Double = Math.Min(CDbl(Me.Width - 4) / width, CDbl(Me.Height - 4) / height)
                    width = CInt(width * scale)
                    height = CInt(height * scale)
                End If
                If width > 0 AndAlso height > 0 Then
                    Dim imageBounds As New Rectangle((Me.ClientSize.Width - width + 1) \ 2, (Me.ClientSize.Height - height + 1) \ 2, width, height)
                    e.Graphics.DrawImage(glyph, imageBounds)
                    If Not Me.Enabled Then
                        Using veil As New SolidBrush(Color.FromArgb(135, fill))
                            e.Graphics.FillRectangle(veil, imageBounds)
                        End Using
                    End If
                End If
            End If
            Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis
            If Not Me.ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
            TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, Rectangle.Inflate(Me.ClientRectangle, -2, -1),
                                  If(Me.Enabled, ThemePalette.Text, ThemePalette.DisabledText), flags)
        End Sub
    End Class

    ''' <summary>Uses a dark checkbox glyph while preserving native checked state and keyboard input.</summary>
    Public Class ThemedCheckBox
        Inherits CheckBox

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Friend Property GrayTheme As Boolean

        ''' <inheritdoc/>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            If Not Me.GrayTheme Then
                MyBase.OnPaint(e)
                Return
            End If
            e.Graphics.Clear(Me.BackColor)
            Dim size As Integer = Math.Min(Me.ClientSize.Height - 2, Math.Max(10, CInt(12.0F * e.Graphics.DpiY / 96.0F)))
            If size <= 0 OrElse Me.ClientSize.Width <= size Then Return

            Dim box As New Rectangle(1, (Me.Height - size) \ 2, size, size)
            Using brush As New SolidBrush(If(Me.Checked, ThemePalette.Selection, ThemePalette.Field))
                e.Graphics.FillRectangle(brush, box)
            End Using
            ThemePalette.Outline(e.Graphics, box, If(Me.Checked AndAlso Me.Enabled, ThemePalette.Accent, ThemePalette.Border))
            If Me.CheckState <> CheckState.Unchecked Then
                Using mark As New Pen(If(Me.Enabled, ThemePalette.Accent, ThemePalette.DisabledText), 1.5F)
                    Dim middle As Integer = box.Top + size \ 2
                    If Me.CheckState = CheckState.Indeterminate Then
                        e.Graphics.DrawLine(mark, box.Left + 3, middle, box.Right - 3, middle)
                    Else
                        e.Graphics.DrawLines(mark, {New Point(box.Left + 2, middle), New Point(box.Left + size \ 2 - 1, box.Bottom - 4),
                                                     New Point(box.Right - 3, box.Top + 3)})
                    End If
                End Using
            End If
            Dim caption As Rectangle = Rectangle.FromLTRB(box.Right + 4, 0, Me.Width, Me.Height)
            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine
            If Not Me.ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
            TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, caption, If(Me.Enabled, Me.ForeColor, ThemePalette.DisabledText), flags)
            If Me.Focused AndAlso Me.ShowFocusCues AndAlso caption.Width > 0 Then
                ThemePalette.Outline(e.Graphics, Rectangle.Inflate(caption, -1, -1), ThemePalette.Border)
            End If
        End Sub
    End Class

    ''' <summary>Draws a muted outline around the existing group and its children.</summary>
    Public Class ThemedGroupBox
        Inherits GroupBox

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Friend Property GrayTheme As Boolean

        ''' <inheritdoc/>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            If Not Me.GrayTheme Then
                MyBase.OnPaint(e)
                Return
            End If
            Dim top As Integer = Me.Font.Height \ 2
            ThemePalette.Outline(e.Graphics, Rectangle.FromLTRB(0, top, Me.Width, Me.Height), ThemePalette.Border)
            Dim caption As New Rectangle(7, 0, Math.Min(Math.Max(0, Me.Width - 14), TextRenderer.MeasureText(Me.Text, Me.Font).Width), Me.Font.Height + 2)
            Using brush As New SolidBrush(Me.BackColor)
                e.Graphics.FillRectangle(brush, caption)
            End Using
            TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, caption, If(Me.Enabled, Me.ForeColor, ThemePalette.DisabledText),
                                  TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis)
        End Sub
    End Class

    ''' <summary>Keeps the Winamp time and volume readable when playback controls are disabled.</summary>
    Public Class ThemedPlaybackLabel
        Inherits Label

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub

        Friend Property GrayTheme As Boolean

        ''' <inheritdoc/>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            If Not Me.GrayTheme OrElse Me.Enabled Then
                MyBase.OnPaint(e)
                Return
            End If
            Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix
            Select Case Me.TextAlign
                Case ContentAlignment.MiddleCenter : flags = flags Or TextFormatFlags.HorizontalCenter
                Case ContentAlignment.MiddleRight : flags = flags Or TextFormatFlags.Right
            End Select
            TextRenderer.DrawText(e.Graphics, Me.Text, Me.Font, Me.ClientRectangle, ThemePalette.DisabledText, flags)
        End Sub
    End Class
End Namespace
