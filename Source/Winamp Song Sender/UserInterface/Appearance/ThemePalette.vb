Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing

Namespace Appearance

    ''' <summary>Defines the colors for the existing Gray theme.</summary>
    Friend Module ThemePalette
        ''' <summary>Selects the graphite palette for controls painted on this UI thread.</summary>
        <ThreadStatic>
        Friend Graphite As Boolean

        ''' <summary>Gets the Surface color for the active custom theme.</summary>
        Friend ReadOnly Property Surface As Color
            Get
                Return If(Graphite, Color.FromArgb(32, 40, 48), Color.FromArgb(55, 62, 66))
            End Get
        End Property

        ''' <summary>Gets the Field color for the active custom theme.</summary>
        Friend ReadOnly Property Field As Color
            Get
                Return If(Graphite, Color.FromArgb(22, 28, 35), Color.FromArgb(24, 24, 26))
            End Get
        End Property

        ''' <summary>Gets the Raised color for the active custom theme.</summary>
        Friend ReadOnly Property Raised As Color
            Get
                Return If(Graphite, Color.FromArgb(39, 49, 59), Color.FromArgb(43, 51, 55))
            End Get
        End Property

        ''' <summary>Gets the Border color for the active custom theme.</summary>
        Friend ReadOnly Property Border As Color
            Get
                Return If(Graphite, Color.FromArgb(78, 94, 103), Color.FromArgb(109, 123, 126))
            End Get
        End Property

        ''' <summary>Gets the Text color for the active custom theme.</summary>
        Friend ReadOnly Property Text As Color
            Get
                Return If(Graphite, Color.FromArgb(229, 234, 237), Color.FromArgb(222, 229, 230))
            End Get
        End Property

        ''' <summary>Gets the DisabledText color for the active custom theme.</summary>
        Friend ReadOnly Property DisabledText As Color
            Get
                Return If(Graphite, Color.FromArgb(156, 169, 178), Color.FromArgb(166, 177, 180))
            End Get
        End Property

        ''' <summary>Gets the Selection color for the active custom theme.</summary>
        Friend ReadOnly Property Selection As Color
            Get
                Return If(Graphite, Color.FromArgb(42, 84, 70), Color.FromArgb(54, 82, 73))
            End Get
        End Property

        ''' <summary>Gets the InactiveSelection color for the active custom theme.</summary>
        Friend ReadOnly Property InactiveSelection As Color
            Get
                Return If(Graphite, Color.FromArgb(47, 64, 65), Color.FromArgb(52, 65, 64))
            End Get
        End Property

        ''' <summary>Gets the Accent color for the active custom theme.</summary>
        Friend ReadOnly Property Accent As Color
            Get
                Return If(Graphite, Color.FromArgb(147, 222, 181), Color.FromArgb(164, 202, 176))
            End Get
        End Property

        ''' <summary>Gets the ErrorText color for the active custom theme.</summary>
        Friend ReadOnly Property ErrorText As Color
            Get
                Return If(Graphite, Color.FromArgb(245, 155, 146), Color.FromArgb(245, 155, 146))
            End Get
        End Property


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
