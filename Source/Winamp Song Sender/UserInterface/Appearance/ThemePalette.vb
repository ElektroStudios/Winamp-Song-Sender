Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing

Namespace Appearance

    ''' <summary>Defines the colors for the existing Gray theme.</summary>
    Friend Module ThemePalette
        Friend ReadOnly Surface As Color = Color.FromArgb(55, 62, 66)
        Friend ReadOnly Field As Color = Color.FromArgb(24, 24, 26)
        Friend ReadOnly Raised As Color = Color.FromArgb(43, 51, 55)
        Friend ReadOnly Border As Color = Color.FromArgb(109, 123, 126)
        Friend ReadOnly Text As Color = Color.FromArgb(222, 229, 230)
        Friend ReadOnly DisabledText As Color = Color.FromArgb(166, 177, 180)
        Friend ReadOnly Selection As Color = Color.FromArgb(54, 82, 73)
        Friend ReadOnly InactiveSelection As Color = Color.FromArgb(52, 65, 64)
        Friend ReadOnly Accent As Color = Color.FromArgb(164, 202, 176)
        Friend ReadOnly ErrorText As Color = Color.FromArgb(245, 155, 146)

        ''' <summary>Draws a one-pixel border inside the supplied rectangle.</summary>
        '''
        ''' <param name="graphics">
        ''' The <see cref="Graphics"/> to use.
        ''' </param>
        '''
        ''' <param name="bounds">
        ''' The bounds.
        ''' </param>
        '''
        ''' <param name="color">
        ''' The <see cref="Color"/> to use.
        ''' </param>
        Friend Sub Outline(graphics As Graphics, bounds As Rectangle, color As Color)
            If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return
            Using line As New Pen(color)
                graphics.DrawRectangle(line, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1)
            End Using
        End Sub

        ''' <summary>Draws a small centered chevron without using system theme bitmaps.</summary>
        '''
        ''' <param name="graphics">
        ''' The <see cref="Graphics"/> to use.
        ''' </param>
        '''
        ''' <param name="bounds">
        ''' The bounds.
        ''' </param>
        '''
        ''' <param name="up">
        ''' <see langword="True"/> to enable the up option; otherwise, <see langword="False"/>.
        ''' </param>
        '''
        ''' <param name="color">
        ''' The <see cref="Color"/> to use.
        ''' </param>
        Friend Sub Chevron(graphics As Graphics, bounds As Rectangle, up As Boolean, color As Color)
            Dim x As Integer = bounds.Left + bounds.Width \ 2
            Dim y As Integer = bounds.Top + bounds.Height \ 2
            Dim direction As Integer = If(up, -1, 1)
            Dim edge As Integer = Math.Max(2, bounds.Height \ 5)
            Using brush As New SolidBrush(color)
                graphics.FillPolygon(brush, {New Point(x - edge, y - direction),
                                             New Point(x + edge, y - direction),
                                             New Point(x, y + direction * 2)})
            End Using
        End Sub
    End Module
End Namespace
