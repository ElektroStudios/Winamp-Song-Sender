Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing

Namespace Appearance

    ''' <summary>Provides role-based colors shared by custom controls on the current UI thread.</summary>
    Friend Module ThemePalette
        <ThreadStatic>
        Friend Index As Integer

        ''' <summary>Gets whether native scroll bars and captions need a dark appearance.</summary>
        Friend ReadOnly Property IsDark As Boolean
            Get
                Return Index <> 1 AndAlso Index <> 6 AndAlso Index <> 7
            End Get
        End Property

        ' Dark theme accent in &HRRGGBB format.
        Private Const DarkAccent As Integer = &HC0C0C0

        Private Const ErrorTextColumn As Integer = 9
        ' Surface, field, raised, border, text, disabled, selected, inactive, accent and error.
        Private ReadOnly Colors As Integer(,) = {
            {&H202830, &H161C23, &H27313B, &H4E5E67, &HE5EAED, &H9CA9B2, &H2A5446, &H2F4041, &H93DEB5, &HF59B92},
            {&HDCE3E9, &HF3F6F8, &HCAD7E0, &H8195A4, &H203041, &H566979, &HB3D8EF, &HC8DCE8, &H165B80, &HA22A32},
            {&H373E42, &H18181A, &H2B3337, &H6D7B7E, &HDEE5E6, &HA6B1B4, &H365249, &H344140, &HA4CAB0, &HF2A08A},
            {&H242426, &H19191B, &H343436, &H66666A, &HE6E6E8, &HA9A9AF, &H424B59, &H393B40, DarkAccent, &HF69C96},
            {&H292338, &H1B1828, &H3B304C, &H75628F, &HECE6FA, &HBCB0D2, &H503A71, &H403553, &HDAB5FF, &HFF9EB1},
            {&H332725, &H211B1B, &H493431, &H88655D, &HF6E9DF, &HCCB2A4, &H694235, &H503835, &HFFB788, &HFF9999},
            {&HE9E1D1, &HF8F3E7, &HDDD0BA, &H9C896E, &H382F25, &H6F614D, &HEBC99F, &HE3D4BD, &H854817, &H9C2927},
            {&HD2E6E7, &HEDF7F6, &HBEDADC, &H698E94, &H16383E, &H47666D, &H9BD6D4, &HB8DCDE, &H075F63, &HA1263A}
        }

        ''' <summary>Gets the Surface color of the active palette.</summary>
        Friend ReadOnly Property Surface As Color
            Get
                Return Color.FromArgb(Colors(Index, 0) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the Field color of the active palette.</summary>
        Friend ReadOnly Property Field As Color
            Get
                Return Color.FromArgb(Colors(Index, 1) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the Raised color of the active palette.</summary>
        Friend ReadOnly Property Raised As Color
            Get
                Return Color.FromArgb(Colors(Index, 2) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the Border color of the active palette.</summary>
        Friend ReadOnly Property Border As Color
            Get
                Return Color.FromArgb(Colors(Index, 3) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the Text color of the active palette.</summary>
        Friend ReadOnly Property Text As Color
            Get
                Return Color.FromArgb(Colors(Index, 4) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the DisabledText color of the active palette.</summary>
        Friend ReadOnly Property DisabledText As Color
            Get
                Return Color.FromArgb(Colors(Index, 5) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the Selection color of the active palette.</summary>
        Friend ReadOnly Property Selection As Color
            Get
                Return Color.FromArgb(Colors(Index, 6) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the InactiveSelection color of the active palette.</summary>
        Friend ReadOnly Property InactiveSelection As Color
            Get
                Return Color.FromArgb(Colors(Index, 7) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the Accent color of the active palette.</summary>
        Friend ReadOnly Property Accent As Color
            Get
                Return Color.FromArgb(Colors(Index, 8) Or &HFF000000)
            End Get
        End Property

        ''' <summary>Gets the ErrorText color of the active palette.</summary>
        Friend ReadOnly Property ErrorText As Color
            Get
                Return Color.FromArgb(Colors(Index, ErrorTextColumn) Or &HFF000000)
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
