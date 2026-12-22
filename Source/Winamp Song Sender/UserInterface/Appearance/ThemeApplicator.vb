Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Windows.Forms

Imports Winamp_Song_Sender.Core

Namespace Appearance
    ''' <summary>
    ''' Applies the existing Aero and Gray options independently of the form's workflows.
    ''' </summary>
    Friend Module ThemeApplicator

        ''' <summary>
        ''' Styles each page without changing the form background or any control bounds.
        ''' </summary>
        '''
        ''' <param name="tabs">
        ''' The tabs.
        ''' </param>
        '''
        ''' <param name="gray">
        ''' <see langword="True"/> to enable the gray option; otherwise, <see langword="False"/>.
        ''' </param>
        Friend Sub Apply(tabs As ThemedTabControl, gray As Boolean)
            tabs.UseGrayTheme(gray)

            For Each page As TabPage In tabs.TabPages
                ApplyControl(page, gray, False)
            Next
        End Sub

        ''' <summary>
        ''' Applies the selected theme to a window-level panel and its children.
        ''' </summary>
        '''
        ''' <param name="surface">
        ''' The surface.
        ''' </param>
        '''
        ''' <param name="gray">
        ''' <see langword="True"/> to enable the gray option; otherwise, <see langword="False"/>.
        ''' </param>
        Friend Sub Apply(surface As Panel, gray As Boolean)
            ApplyControl(surface, gray, False)
        End Sub

        ''' <summary>Applies the active palette to the monitor status and highlights the song title for blocked destinations.</summary>
        ''' <param name="status">The label containing the current monitor status.</param>
        ''' <param name="title">The scrolling song title shared by both window modes.</param>
        ''' <exception cref="ArgumentNullException">A required control is null.</exception>
        Friend Sub ApplyQueueStatusColors(status As Label, title As ScrollingTitleLabel)
            If status Is Nothing Then Throw New ArgumentNullException(NameOf(status))
            If title Is Nothing Then Throw New ArgumentNullException(NameOf(title))

            Dim blocked As Boolean = status.Text.StartsWith(QueueStatus.QueuedPrefix, StringComparison.Ordinal) OrElse
                                     status.Text.StartsWith(QueueStatus.ExistsPrefix, StringComparison.Ordinal)
            Dim warningColor As Color = If(ThemePalette.IsDark, Color.Khaki, Color.FromArgb(119, 76, 9))
            Dim statusColor As Color = ThemePalette.Text

            Select Case status.Text
                Case "Not running", "  Current track is not a local file"
                    statusColor = ThemePalette.ErrorText
                Case "No song loaded"
                    statusColor = warningColor
                Case Else
                    If blocked Then
                        statusColor = warningColor
                    ElseIf status.Text.StartsWith(QueueStatus.ReadyText, StringComparison.Ordinal) Then
                        statusColor = ThemePalette.Accent
                    End If
            End Select

            status.ForeColor = statusColor
            title.ForeColor = If(blocked, statusColor, ThemePalette.Text)
        End Sub

        ''' <summary>
        ''' Iteratively applies the appropriate palette to a control and its managed descendants.
        ''' </summary>
        '''
        ''' <param name="control">
        ''' The root <see cref="Control"/> to use.
        ''' </param>
        '''
        ''' <param name="gray">
        ''' <see langword="True"/> to enable the gray option; otherwise, <see langword="False"/>.
        ''' </param>
        '''
        ''' <param name="insideGroup">
        ''' <see langword="True"/> if the control is inside a group box;
        ''' otherwise, <see langword="False"/>.
        ''' </param>
        Private Sub ApplyControl(control As Control, gray As Boolean, insideGroup As Boolean)

            Dim surface As Color = If(gray, ThemePalette.Surface, SystemColors.Control)
            Dim ink As Color = If(gray, ThemePalette.Text, SystemColors.ControlText)
            Dim field As Color = If(gray, ThemePalette.Field, SystemColors.Window)
            Dim fieldInk As Color = If(gray, ThemePalette.Text, SystemColors.WindowText)

            Dim pending As New System.Collections.Generic.Stack(Of (
            Node As Control,
            InsideGroup As Boolean,
            InvalidateOnly As Boolean))()

            pending.Push((control, insideGroup, False))

            While pending.Count > 0

                Dim entry As (Node As Control,
                          InsideGroup As Boolean,
                          InvalidateOnly As Boolean) = pending.Pop()

                Dim current As Control = entry.Node

                ' Preserve the original post-order invalidation behavior.
                If entry.InvalidateOnly Then
                    current.Invalidate()
                    Continue While
                End If

                ' The editable gridline sample and the monitor's state indicator own their colors.
                Select Case current.Name
                    Case "PictureBox_GridlineColor", "Label_Status"
                    Case Else
                        current.BackColor = surface
                        current.ForeColor = If(gray AndAlso entry.InsideGroup, ThemePalette.Accent, ink)
                End Select

                If TypeOf current Is ThemedButton Then
                    Dim button As ThemedButton = DirectCast(current, ThemedButton)
                    button.GrayTheme = gray
                    button.FlatStyle = If(gray, FlatStyle.Flat, FlatStyle.Standard)

                    Dim playback As Boolean = button.Name.StartsWith("Button_WACC_", StringComparison.Ordinal)

                    button.BackColor = If(gray OrElse playback, ThemePalette.Field, surface)
                    button.ForeColor = ink
                    button.UseVisualStyleBackColor = Not gray AndAlso Not playback

                    If gray Then
                        button.FlatAppearance.BorderColor = ThemePalette.Border
                        button.FlatAppearance.MouseOverBackColor = ThemePalette.Raised
                        button.FlatAppearance.MouseDownBackColor = ThemePalette.Selection
                    End If

                ElseIf TypeOf current Is gTrackBar.gTrackBar Then
                    Dim slider As gTrackBar.gTrackBar = DirectCast(current, gTrackBar.gTrackBar)
                    Dim accent As Color = If(gray, ThemePalette.Accent, SystemColors.Highlight)
                    Dim rail As Color = If(gray, ThemePalette.Border, SystemColors.ControlDark)
                    slider.SliderColorLow = New gTrackBar.ColorLinearGradient() With {.ColorA = accent, .ColorB = accent}
                    slider.SliderColorHigh = New gTrackBar.ColorLinearGradient() With {.ColorA = rail, .ColorB = rail}
                    slider.ColorUp = New gTrackBar.ColorPack() With {.Face = fieldInk, .Border = rail, .Highlight = fieldInk}
                    slider.ColorHover = New gTrackBar.ColorPack() With {.Face = accent, .Border = fieldInk, .Highlight = accent}
                    slider.ColorDown = slider.ColorHover
                    slider.ShowFocus = False
                    slider.Invalidate()
                    Continue While

                ElseIf TypeOf current Is ThemedComboBox Then
                    Dim combo As ThemedComboBox = DirectCast(current, ThemedComboBox)
                    combo.BackColor = field
                    combo.ForeColor = fieldInk
                    combo.UseGrayTheme(gray)

                    Continue While

                ElseIf TypeOf current Is ThemedNumericUpDown Then
                    Dim spinner As ThemedNumericUpDown = DirectCast(current, ThemedNumericUpDown)
                    spinner.BackColor = field
                    spinner.ForeColor = fieldInk
                    spinner.UseGrayTheme(gray)

                    Continue While

                ElseIf TypeOf current Is ListView_Elektro Then
                    Dim list As ListView_Elektro = DirectCast(current, ListView_Elektro)
                    list.BackColor = If(gray, ThemePalette.Field, surface)
                    list.ForeColor = ink
                    list.ApplyGrayTheme(gray)

                    If list.ContextMenuStrip IsNot Nothing Then
                        list.ContextMenuStrip.Renderer = If(gray,
                                                       DirectCast(New GrayMenuRenderer(), ToolStripRenderer),
                                                       New ToolStripSystemRenderer())
                    End If

                    Continue While

                ElseIf TypeOf current Is TextBox Then
                    current.BackColor = field
                    current.ForeColor = fieldInk

                    If TypeOf current Is ThemedTextBox Then
                        DirectCast(current, ThemedTextBox).UseGrayTheme(gray)
                    End If

                ElseIf TypeOf current Is ThemedPictureBox Then
                    DirectCast(current, ThemedPictureBox).UseGrayTheme(gray)

                ElseIf TypeOf current Is ThemedCheckBox Then
                    DirectCast(current, ThemedCheckBox).GrayTheme = gray

                ElseIf TypeOf current Is ThemedGroupBox Then
                    Dim group As ThemedGroupBox = DirectCast(current, ThemedGroupBox)
                    group.GrayTheme = gray
                    group.ForeColor = ink

                ElseIf TypeOf current Is ThemedPlaybackLabel Then
                    DirectCast(current, ThemedPlaybackLabel).GrayTheme = gray

                ElseIf TypeOf current Is LinkLabel Then
                    Dim link As LinkLabel = DirectCast(current, LinkLabel)
                    link.LinkColor = If(gray, ThemePalette.Accent, Color.Blue)
                    link.VisitedLinkColor = If(gray, ThemePalette.Accent, Color.Purple)
                    link.ActiveLinkColor = If(gray, ThemePalette.Text, Color.Red)
                End If

                If TypeOf current IsNot gTrackBar.gTrackBar AndAlso current.HasChildren Then

                    Dim childInsideGroup As Boolean = entry.InsideGroup OrElse TypeOf current Is GroupBox

                    ' Defer invalidation until all descendants have been processed.
                    pending.Push((current, entry.InsideGroup, True))

                    ' Push children in reverse order to preserve the original
                    ' depth-first traversal order with the LIFO stack.
                    For index As Integer = current.Controls.Count - 1 To 0 Step -1
                        pending.Push((current.Controls(index), childInsideGroup, False))
                    Next

                Else
                    current.Invalidate()
                End If

            End While

        End Sub

    End Module
    ''' <summary>Paints the application's existing context menus and their submenus in Gray.</summary>
    Friend NotInheritable Class GrayMenuRenderer
        Inherits ToolStripProfessionalRenderer

        ''' <summary>Uses solid dark menu surfaces for both menus and their image margins.</summary>
        Friend Sub New()
            MyBase.New(New GrayMenuColors())
            Me.RoundedEdges = False
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
            e.TextColor = If(e.Item.Enabled, ThemePalette.Text, ThemePalette.DisabledText)
            MyBase.OnRenderItemText(e)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub OnRenderArrow(e As ToolStripArrowRenderEventArgs)
            e.ArrowColor = If(e.Item.Enabled, ThemePalette.Text, ThemePalette.DisabledText)
            MyBase.OnRenderArrow(e)
        End Sub

        Private NotInheritable Class GrayMenuColors
            Inherits ProfessionalColorTable

            ''' <summary></summary>
            Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
                Get
                    Return ThemePalette.Raised
                End Get
            End Property

            ''' <summary></summary>
            Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
                Get
                    Return ThemePalette.Raised
                End Get
            End Property

            ''' <summary></summary>
            Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
                Get
                    Return ThemePalette.Raised
                End Get
            End Property

            ''' <summary></summary>
            Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
                Get
                    Return ThemePalette.Raised
                End Get
            End Property

            ''' <summary></summary>
            Public Overrides ReadOnly Property MenuBorder As Color
                Get
                    Return ThemePalette.Border
                End Get
            End Property

            ''' <summary></summary>
            Public Overrides ReadOnly Property MenuItemSelected As Color
                Get
                    Return ThemePalette.Selection
                End Get
            End Property

            ''' <summary></summary>
            Public Overrides ReadOnly Property MenuItemBorder As Color
                Get
                    Return ThemePalette.Border
                End Get
            End Property

#Region " Constructors "

            ''' <summary>
            ''' Initializes a new instance of the <see cref="GrayMenuColors"/> class.
            ''' </summary>
            Public Sub New()
            End Sub

#End Region

        End Class
    End Class
End Namespace
