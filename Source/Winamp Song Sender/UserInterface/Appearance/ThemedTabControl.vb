Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Windows.Forms

Namespace Appearance

    ''' <summary>Buffers the Panel background independently of its child windows.</summary>
    Public NotInheritable Class BufferedPanel
        Inherits Panel

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub
    End Class

    ''' <summary>Buffers the TabPage background independently of its child windows.</summary>
    Public NotInheritable Class BufferedTabPage
        Inherits TabPage

        ''' <summary>Buffers managed background and foreground painting in a single pass.</summary>
        Public Sub New()
            MyBase.New()
            Me.DoubleBuffered = True
        End Sub
    End Class

    ''' <summary>Paints the Gray tab strip and frame with native tab navigation and designer support.</summary>
    Public Class ThemedTabControl
        Inherits TabControl

        Private dark As Boolean

        ''' <summary>Initializes a new instance of the <see cref="ThemedTabControl"/> class.</summary>
        Public Sub New()
            MyBase.New()
            Me.SizeMode = TabSizeMode.Normal
            Me.Padding = New Point(14, 5)
        End Sub

        ''' <summary>Switches between the Gray renderer and the native Aero surface.</summary>
        '''
        ''' <param name="value">
        ''' <see langword="True"/> to enable the value option; otherwise, <see langword="False"/>.
        ''' </param>
        Friend Sub UseGrayTheme(value As Boolean)
            Me.dark = value
            For Each page As TabPage In Me.TabPages
                page.UseVisualStyleBackColor = False
            Next
            Me.Invalidate()
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
            MyBase.OnSelectedIndexChanged(e)
            Me.Invalidate(New Rectangle(0, 0, Me.ClientSize.Width, Me.DisplayRectangle.Top))
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            If Me.SelectedIndex >= 0 Then Me.Invalidate(Me.GetTabRect(Me.SelectedIndex))
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            If Me.SelectedIndex >= 0 Then Me.Invalidate(Me.GetTabRect(Me.SelectedIndex))
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub WndProc(ByRef message As Message)
            If Me.TabCount > 0 Then
                Select Case message.Msg
                    Case NativePainting.PaintMessage
                        NativePainting.Paint(message.HWnd, AddressOf Me.DrawTabStrip, Me.DisplayRectangle)
                        message.Result = IntPtr.Zero
                        Return
                    Case NativePainting.PrintClientMessage
                        NativePainting.DrawToContext(message.WParam, AddressOf Me.DrawTabStrip)
                        message.Result = IntPtr.Zero
                        Return
                    Case NativePainting.EraseBackgroundMessage
                        message.Result = New IntPtr(1)
                        Return
                End Select
            End If
            MyBase.WndProc(message)
        End Sub

        ''' <summary>Paints unused strip space, page edges, and tab captions.</summary>
        '''
        ''' <param name="graphics">
        ''' The <see cref="Graphics"/> to use.
        ''' </param>
        Private Sub DrawTabStrip(graphics As Graphics)
            Dim pageBounds As Rectangle = Me.DisplayRectangle
            graphics.ExcludeClip(pageBounds)
            Using surfaceBrush As New SolidBrush(If(Me.dark, ThemePalette.Surface, SystemColors.Control))
                graphics.FillRectangle(surfaceBrush, Me.ClientRectangle)
            End Using
            Using stripBrush As New SolidBrush(If(Me.dark, ThemePalette.Raised, SystemColors.ControlLight))
                graphics.FillRectangle(stripBrush, 0, 0, Me.ClientSize.Width, Math.Max(0, pageBounds.Top))
            End Using
            ThemePalette.Outline(graphics, Rectangle.Inflate(pageBounds, 1, 1), ThemePalette.Border)

            For index As Integer = 0 To Me.TabCount - 1
                If index <> Me.SelectedIndex Then Me.DrawTab(graphics, index, False)
            Next
            If Me.SelectedIndex >= 0 Then Me.DrawTab(graphics, Me.SelectedIndex, True)
        End Sub

        ''' <summary>Paints one tab inside the rectangle used for native hit testing.</summary>
        '''
        ''' <param name="graphics">
        ''' The <see cref="Graphics"/> to use.
        ''' </param>
        '''
        ''' <param name="index">
        ''' The index.
        ''' </param>
        '''
        ''' <param name="selected">
        ''' <see langword="True"/> to enable the selected option; otherwise, <see langword="False"/>.
        ''' </param>
        Private Sub DrawTab(graphics As Graphics, index As Integer, selected As Boolean)
            Dim bounds As Rectangle = Me.GetTabRect(index)
            Using background As New SolidBrush(If(selected, Me.TabPages(index).BackColor, If(Me.dark, ThemePalette.Raised, SystemColors.ControlLight)))
                graphics.FillRectangle(background, bounds)
            End Using
            If selected Then
                Dim thickness As Integer = Math.Max(2, CInt(3 * Me.DeviceDpi / 96.0R))
                Using accent As New SolidBrush(If(Me.dark, ThemePalette.Accent, SystemColors.Highlight))
                    graphics.FillRectangle(accent, bounds.X, bounds.Bottom - thickness, bounds.Width, thickness)
                End Using
            End If
            Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                TextFormatFlags.SingleLine Or TextFormatFlags.EndEllipsis Or TextFormatFlags.PreserveGraphicsTranslateTransform
            If Not Me.ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
            TextRenderer.DrawText(graphics, Me.TabPages(index).Text, Me.Font, bounds,
                                  If(Me.dark, If(selected, ThemePalette.Accent, ThemePalette.Text), SystemColors.ControlText), flags)
            If selected AndAlso Me.Focused AndAlso Me.ShowFocusCues AndAlso bounds.Width > 8 AndAlso bounds.Height > 6 Then
                ThemePalette.Outline(graphics, Rectangle.Inflate(bounds, -3, -3), ThemePalette.Border)
            End If
        End Sub
    End Class
End Namespace
