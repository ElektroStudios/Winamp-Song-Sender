Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing

Namespace Core

    ''' <summary>Stable INI values, independent of display order and captions.</summary>
    Friend Enum PlaybackLayout
        CloseControls = 0
        WideStrip = 1
        Winamp = 2
        LeftFader = 3
        SeekBelow = 4
        Stacked = 5
        CenterTransport = 6
        RightTransport = 7
        HorizontalMixer = 8
        LongSeek = 9
        WideSeekAbove = 10
        WideSeekBelow = 11
        ''' <summary>Places the transport above the two stacked sliders.</summary>
        TransportAboveStack = 12
        ''' <summary>Places the long seek rail beneath the transport row.</summary>
        LongSeekBelow = 13
        WinampSeekBelow = 14
        LeftFaderSeekBelow = 15
    End Enum

    ''' <summary>Associates one editable menu caption with its permanent layout identifier.</summary>
    Friend NotInheritable Class PlaybackChoice
        Friend ReadOnly Id As PlaybackLayout
        Private ReadOnly caption As String

        ''' <summary>Associates a stable preset ID with its menu caption.</summary>
        ''' <param name="id">Playback preset identified by its stable settings value.</param>
        ''' <param name="caption">Label shown in the layout selector.</param>
        Private Sub New(id As PlaybackLayout, caption As String)
            Me.Id = id
            Me.caption = caption
        End Sub

        ''' <summary>Orders related presets without changing their persisted IDs.</summary>
        ''' <returns>The menu entries in display order.</returns>
        Friend Shared Function Menu() As PlaybackChoice()
            Return {
                New PlaybackChoice(PlaybackLayout.HorizontalMixer, "Layout 1"),
                New PlaybackChoice(PlaybackLayout.SeekBelow, "Layout 2"),
                New PlaybackChoice(PlaybackLayout.WideStrip, "Layout 3"),
                New PlaybackChoice(PlaybackLayout.CenterTransport, "Layout 4"),
                New PlaybackChoice(PlaybackLayout.WideSeekAbove, "Layout 5"),
                New PlaybackChoice(PlaybackLayout.WideSeekBelow, "Layout 6"),
                New PlaybackChoice(PlaybackLayout.Winamp, "Layout 7"),
                New PlaybackChoice(PlaybackLayout.WinampSeekBelow, "Layout 8"),
                New PlaybackChoice(PlaybackLayout.LeftFader, "Layout 9"),
                New PlaybackChoice(PlaybackLayout.LeftFaderSeekBelow, "Layout 10"),
                New PlaybackChoice(PlaybackLayout.CloseControls, "Layout 11"),
                New PlaybackChoice(PlaybackLayout.RightTransport, "Layout 12"),
                New PlaybackChoice(PlaybackLayout.Stacked, "Layout 13"),
                New PlaybackChoice(PlaybackLayout.TransportAboveStack, "Layout 14"),
                New PlaybackChoice(PlaybackLayout.LongSeek, "Layout 15"),
                New PlaybackChoice(PlaybackLayout.LongSeekBelow, "Layout 16")
            }
        End Function

        ''' <inheritdoc/>
        Public Overrides Function ToString() As String
            Return Me.caption
        End Function
    End Class

    ''' <summary>Stores stable playback IDs independently of menu order.</summary>
    Friend Module PlaybackPreferences
        ''' <summary>Initial playback preset when no saved selection is available.</summary>
        Friend Const DefaultLayout As PlaybackLayout = PlaybackLayout.HorizontalMixer
        ''' <summary>Midnight is the first theme in the selector.</summary>
        Friend Const DefaultTheme As Integer = 0
        ''' <summary>Stable INI values. The retired Windows preference used ID 3.</summary>
        Private ReadOnly ThemeIds As Integer() = {2, 0, 1, 4, 5, 6, 7, 8}

        ''' <summary>Writes the selected palette independently of its menu position.</summary>
        ''' <param name="path">Settings file to update.</param>
        ''' <param name="index">Selected theme index.</param>
        Friend Sub SaveTheme(path As String, index As Integer)
            INI_Manager.Set_Value(path, "Theme", ThemeIds(index).ToString(Globalization.CultureInfo.InvariantCulture))
        End Sub

        ''' <summary>Persists the stable playback identifier independently of the menu order.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        ''' <param name="layout">Playback preset to apply or persist.</param>
        Friend Sub SaveLayout(path As String, layout As PlaybackLayout)
            INI_Manager.Set_Value(path, "ControllerLayout", CInt(layout).ToString(Globalization.CultureInfo.InvariantCulture))
        End Sub

        ''' <summary>Restores the playback preset from the settings file.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        ''' <returns>The saved layout or the first preset when no key exists.</returns>
        Friend Function ReadLayout(path As String) As PlaybackLayout
            Dim raw As String = Nothing
            If Not INI_Manager.TryGet_Value(path, "ControllerLayout", raw) Then Return DefaultLayout
            Return CType(SettingValueParser.ParseInt32("ControllerLayout", raw, 0, CInt(PlaybackLayout.LeftFaderSeekBelow)), PlaybackLayout)
        End Function

        ''' <summary>Reads the opt-in end-of-track action from a saved profile.</summary>
        ''' <param name="path">Path of the settings file.</param>
        ''' <returns>False for new installations and profiles predating this setting.</returns>
        Friend Function ReadAdvanceOnSeekEnd(path As String) As Boolean
            Dim raw As String = Nothing
            Return INI_Manager.TryGet_Value(path, "AdvanceOnSeekEnd", raw) AndAlso
                   SettingValueParser.ParseBoolean("AdvanceOnSeekEnd", raw)
        End Function

        ''' <summary>Preserves the expanded Main view for profiles created before the details toggle.</summary>
        ''' <param name="path">Settings file to read.</param>
        ''' <returns>True when the key is absent or the user enabled details.</returns>
        Friend Function ReadShowDetails(path As String) As Boolean
            Dim raw As String = Nothing
            Return Not INI_Manager.TryGet_Value(path, "ShowDetails", raw) OrElse
                   SettingValueParser.ParseBoolean("ShowDetails", raw)
        End Function

        ''' <summary>Reads the application theme from the settings file.</summary>
        ''' <param name="path">Path of the application settings file.</param>
        ''' <returns>The persisted theme index or Midnight by default.</returns>
        Friend Function ReadTheme(path As String) As Integer
            Dim raw As String = Nothing
            If Not INI_Manager.TryGet_Value(path, "Theme", raw) Then Return DefaultTheme
            Dim id As Integer = SettingValueParser.ParseInt32("Theme", raw, 0, 8)
            Return If(id = 3, DefaultTheme, Array.IndexOf(ThemeIds, id))
        End Function
    End Module

    ''' <summary>Allows a single advance until the monitor confirms a position away from the endpoint.</summary>
    Friend NotInheritable Class SeekEndGate
        ''' <summary>True after a release has already requested the next playlist entry.</summary>
        Private pending As Boolean
        Private lastDuration As Integer
        Private lastPosition As Integer
        Private lastFile As String

        ''' <summary>Starts with no outstanding playback command.</summary>
        Friend Sub New()
        End Sub

        ''' <summary>Evaluates a completed pointer or wheel gesture, never an ordinary position update.</summary>
        ''' <param name="enabled">Whether the user has opted into advancing.</param>
        ''' <param name="position">Slider value on release, in milliseconds.</param>
        ''' <param name="duration">Current slider maximum in milliseconds.</param>
        ''' <returns>True once for an enabled gesture at the right endpoint.</returns>
        Friend Function TryAdvance(enabled As Boolean, position As Integer, duration As Integer) As Boolean
            If Not enabled OrElse Me.pending OrElse duration <= 0 OrElse position <> duration Then Return False
            Me.pending = True
            Return True
        End Function

        ''' <summary>Rearms advancing only after a valid sample below the endpoint.</summary>
        ''' <param name="position">Position reported by Winamp, independent of UI resets.</param>
        ''' <param name="duration">Duration reported by Winamp in milliseconds.</param>
        ''' <param name="file">Identity of the last track reported by the player.</param>
        Friend Sub Observe(position As Integer, duration As Integer, Optional file As String = "")
            If position < 0 OrElse position >= duration Then Return
            If duration <> Me.lastDuration OrElse position < Me.lastPosition OrElse
               Not String.Equals(file, Me.lastFile, StringComparison.Ordinal) OrElse position = 0 Then
                Me.pending = False
            End If
            Me.lastDuration = duration
            Me.lastPosition = position
            Me.lastFile = file
        End Sub
    End Class

    ''' <summary>Maps both orientations to the center travel of a gTrackBar 1.0.8 thumb.</summary>
    Friend Module PlaybackRail
        ''' <summary>Shared seeking thumb in client pixels.</summary>
        Friend ReadOnly SeekThumb As New Size(29, 10)
        ''' <summary>Shared volume thumb, assigned after the control changes orientation.</summary>
        Friend ReadOnly VolumeThumb As New Size(7, 13)
        ''' <summary>Vertical faders use the same profile rotated by ninety degrees.</summary>
        Friend ReadOnly VerticalVolumeThumb As New Size(13, 7)

        ''' <summary>Clamps a wheel movement before narrowing to a millisecond position.</summary>
        ''' <param name="position">Current playback position.</param>
        ''' <param name="maximum">Maximum valid position.</param>
        ''' <param name="steps">Signed number of wheel detents.</param>
        ''' <param name="increment">Milliseconds per detent.</param>
        ''' <returns>The requested position within the current track.</returns>
        Friend Function WheelPosition(position As Integer, maximum As Integer, steps As Integer, increment As Integer) As Integer
            Return CInt(Math.Max(0L, Math.Min(CLng(maximum), position + CLng(steps) * increment)))
        End Function

        ''' <summary>Allows intermediate wheel steps near the end without seeking beyond the track.</summary>
        ''' <param name="position">Requested position in milliseconds.</param>
        ''' <param name="duration">Track duration in milliseconds.</param>
        ''' <param name="stepSize">Legacy suppression range in milliseconds.</param>
        ''' <param name="allowFinalSteps">Whether opt-in wheel movement can enter that range.</param>
        ''' <returns>True when the requested position should be sent to Winamp.</returns>
        Friend Function CanSeek(position As Integer, duration As Integer, stepSize As Integer, allowFinalSteps As Boolean) As Boolean
            Return position >= 0 AndAlso position < duration AndAlso
                   (allowFinalSteps OrElse Not IsEndZone(position, duration, stepSize))
        End Function

        ''' <summary>Preserves the original end zone where Winamp supplies the next position sample.</summary>
        ''' <param name="position">Requested position in milliseconds.</param>
        ''' <param name="duration">Current duration in milliseconds.</param>
        ''' <param name="stepSize">Configured seek step in milliseconds.</param>
        ''' <returns>True when an ordinary seek command must be suppressed.</returns>
        Friend Function IsEndZone(position As Integer, duration As Integer, stepSize As Integer) As Boolean
            If duration <= 0 OrElse position < 0 Then Return False
            If position >= duration Then Return True
            If duration <= CLng(stepSize) + 1000L Then Return False
            Return CLng(position) + stepSize > duration
        End Function

        ''' <summary>Returns the physical pixels reserved at each end by the control.</summary>
        ''' <param name="thumbLength">Thumb extent along the direction of travel, in pixels.</param>
        ''' <returns>The distance from a control edge to the nearest thumb center.</returns>
        Friend Function Indent(thumbLength As Integer) As Integer
            Return CInt(thumbLength / 2.0R) + 5
        End Function

        ''' <summary>Preserves the full cross-axis target, excluding only blank space beyond the ends.</summary>
        ''' <param name="point">Pointer position in client coordinates.</param>
        ''' <param name="client">Slider client size in pixels.</param>
        ''' <param name="thumb">Dimensions of the slider thumb in pixels.</param>
        ''' <param name="vertical">Whether the slider increases from bottom to top.</param>
        ''' <param name="minimum">Lowest selectable value.</param>
        ''' <param name="maximum">Highest selectable value.</param>
        ''' <param name="value">Current slider value used to locate the thumb.</param>
        ''' <param name="stroke">Width of the painted rail in pixels.</param>
        ''' <returns>True for the usable track span or a visible part of the thumb or end caps.</returns>
        Friend Function HitTest(point As Point, client As Size, thumb As Size, vertical As Boolean,
                                minimum As Integer, maximum As Integer, value As Integer, stroke As Single) As Boolean
            If Not New Rectangle(Point.Empty, client).Contains(point) Then Return False
            Dim length As Integer = If(vertical, client.Height, client.Width)
            Dim thumbLength As Integer = If(vertical, thumb.Height, thumb.Width)
            Dim edge As Integer = Indent(thumbLength)
            Dim travel As Integer = length - 1 - 2 * edge
            If travel <= 0 OrElse maximum <= minimum Then Return False
            Dim along As Integer = If(vertical, point.Y, point.X)
            If along >= edge AndAlso along <= edge + travel Then Return True
            Dim across As Double = If(vertical, point.X, point.Y) - (If(vertical, client.Width, client.Height) - 1) / 2.0R
            Dim beyond As Integer = Math.Max(0, Math.Max(edge - along, along - edge - travel))
            If CDbl(beyond) * beyond + across * across <= stroke * stroke / 4.0R Then Return True
            Dim fraction As Double = (CDbl(value) - minimum) / (CDbl(maximum) - minimum)
            Dim center As Integer = CInt(edge + travel * If(vertical, 1.0R - fraction, fraction))
            Return Math.Abs(along - center) <= thumbLength / 2.0R AndAlso
                   Math.Abs(across) <= If(vertical, thumb.Width, thumb.Height) / 2.0R
        End Function

        ''' <summary>Clamps end margins and captured drags to the actual slider range.</summary>
        ''' <param name="pixel">Pointer coordinate along the slider axis.</param>
        ''' <param name="length">Client length along the axis of travel in pixels.</param>
        ''' <param name="thumbLength">Thumb extent along the direction of travel, in pixels.</param>
        ''' <param name="vertical">Whether the slider increases from bottom to top.</param>
        ''' <param name="minimum">Lowest selectable value.</param>
        ''' <param name="maximum">Highest selectable value.</param>
        ''' <returns>The nearest slider value clamped to the configured limits.</returns>
        Friend Function ValueAt(pixel As Integer, length As Integer, thumbLength As Integer,
                                vertical As Boolean, minimum As Integer, maximum As Integer) As Integer
            Dim edge As Integer = Indent(thumbLength)
            Dim travel As Integer = length - 1 - 2 * edge
            If travel <= 0 OrElse maximum <= minimum Then Return minimum
            Dim offset As Integer = Math.Max(edge, Math.Min(length - 1 - edge, pixel)) - edge
            If vertical Then offset = travel - offset
            Return CInt(minimum + (CDbl(maximum) - minimum) * offset / travel)
        End Function
    End Module

    ''' <summary>Computes layout from actual button and readout sizes without creating window handles.</summary>
    Friend NotInheritable Class PlaybackPlan
        Friend ReadOnly Buttons As Rectangle
        Friend ReadOnly Seek As Rectangle
        Friend ReadOnly Volume As Rectangle
        Friend ReadOnly Elapsed As Rectangle
        Friend ReadOnly Percent As Rectangle
        Friend ReadOnly Vertical As Boolean
        Friend ReadOnly ButtonGap As Integer
        Friend ReadOnly PanelSize As Size

        ''' <summary>Arranges all controls in client pixels, using the current monitor DPI.</summary>
        ''' <param name="id">Playback preset identified by its stable settings value.</param>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        ''' <param name="buttonSizes">Measured transport button sizes in display order.</param>
        ''' <param name="time">Measured size of the elapsed time readout.</param>
        ''' <param name="level">Measured size of the volume readout.</param>
        ''' <param name="availableWidth">Width available between the horizontal margins.</param>
        ''' <param name="compact">Whether to fit the fixed compact window width.</param>
        Friend Sub New(id As PlaybackLayout, dpi As Integer, buttonSizes As Size(), time As Size, level As Size, Optional availableWidth As Integer = 0, Optional compact As Boolean = False)
            Dim seekFirst As Boolean = compact AndAlso (id = PlaybackLayout.WideStrip OrElse id = PlaybackLayout.CenterTransport)
            If compact Then
                If id = PlaybackLayout.WideStrip Then id = PlaybackLayout.CloseControls
                If id = PlaybackLayout.CenterTransport Then id = PlaybackLayout.RightTransport
            End If
            Dim scale As Double = dpi / 96.0R
            Dim pad As Integer = CInt(8 * scale)
            Dim gap As Integer = CInt(4 * scale)
            Dim top As Integer = CInt(21 * scale)
            Dim rail As Integer = CInt(26 * scale)
            Dim row As Integer = Math.Max(rail, Math.Max(time.Height, level.Height))
            Dim bw As Integer = 0
            Dim bh As Integer = 0
            ButtonGap = If(id = PlaybackLayout.CloseControls OrElse id = PlaybackLayout.RightTransport OrElse
                           id = PlaybackLayout.WideStrip OrElse id = PlaybackLayout.CenterTransport, CInt(3 * scale), pad)
            For Each button As Size In buttonSizes
                bw += button.Width + ButtonGap
                bh = Math.Max(bh, button.Height)
            Next
            bw -= ButtonGap
            Dim bx As Integer = pad
            Dim by As Integer = top + row + pad
            Dim fullWidth As Integer = If(availableWidth > 0, availableWidth, CInt(918 * scale))
            Dim railInset As Integer = PlaybackRail.Indent(PlaybackRail.SeekThumb.Width) - 2
            Dim volumeInset As Integer = PlaybackRail.Indent(PlaybackRail.VolumeThumb.Width) - 2
            Dim shortBar As Integer = CInt(174 * scale)
            Dim tw As Integer = time.Width
            Dim pw As Integer = level.Width
            Dim readout As Integer = Math.Max(tw, pw)
            Dim lowerSeek As Boolean = id = PlaybackLayout.WinampSeekBelow OrElse id = PlaybackLayout.LeftFaderSeekBelow
            Dim leftFader As Boolean = id = PlaybackLayout.LeftFader OrElse id = PlaybackLayout.LeftFaderSeekBelow
            Vertical = lowerSeek OrElse leftFader OrElse id = PlaybackLayout.Winamp
            Select Case id
                Case PlaybackLayout.WideStrip, PlaybackLayout.CenterTransport
                    by = CInt(27 * scale)
                    Dim seekWidth As Integer = fullWidth - bw - shortBar - tw - pw - 4 * pad - 2 * gap
                    If id = PlaybackLayout.WideStrip Then
                        Seek = New Rectangle(bx + bw + pad, by, seekWidth, rail)
                        Elapsed = Beside(Seek, time, gap)
                        Volume = New Rectangle(Elapsed.Right + pad, by, shortBar, rail)
                        Percent = Beside(Volume, level, gap)
                    Else
                        Volume = New Rectangle(pad, by, shortBar, rail)
                        Percent = Beside(Volume, level, gap)
                        bx = Percent.Right + pad
                        Seek = New Rectangle(bx + bw + pad, by, seekWidth, rail)
                        Elapsed = Beside(Seek, time, gap)
                    End If
                Case PlaybackLayout.Winamp, PlaybackLayout.LeftFader, PlaybackLayout.WinampSeekBelow, PlaybackLayout.LeftFaderSeekBelow
                    ' Match the painted four-pixel rail, including its round caps, to the buttons.
                    Dim inset As Integer = railInset
                    Dim vh As Integer = by + bh - top + PlaybackRail.Indent(PlaybackRail.VerticalVolumeThumb.Height) - 2 + 1
                    Dim seekWidth As Integer = bw + 2 * inset + 1
                    Dim space As Integer = Math.Max(gap, CInt(20 * scale) - inset - 1)
                    Dim seekY As Integer = If(lowerSeek, top + bh + pad, top)
                    If lowerSeek Then by = top
                    Dim side As Integer = Math.Max(tw + 1, rail + gap + pw + space)
                    Dim narrow As Boolean = compact AndAlso 2 * (pad + side) + seekWidth > fullWidth
                    Dim seekX As Integer = If(compact, (fullWidth - seekWidth) \ 2, pad + side)
                    Seek = New Rectangle(seekX, seekY, seekWidth, rail)
                    bx = seekX + inset
                    Volume = New Rectangle(If(leftFader, Seek.Left - space - rail, Seek.Right + space), top, rail, vh)
                    If narrow Then
                        ' Keep both fader positions symmetric without increasing the compact width.
                        Dim labelY As Integer = Volume.Bottom + gap
                        Elapsed = New Rectangle(bx, labelY, tw, time.Height)
                        Percent = New Rectangle(bx + bw - pw, labelY, pw, level.Height)
                    Else
                        Elapsed = New Rectangle(If(leftFader, Seek.Right + 1, Seek.Left - tw - 1),
                                                seekY + (rail - time.Height) \ 2, tw, time.Height)
                        Percent = New Rectangle(If(leftFader, Volume.Left - gap - pw, Volume.Right + gap),
                                                top + (vh - level.Height) \ 2, pw, level.Height)
                    End If
                Case PlaybackLayout.CloseControls, PlaybackLayout.RightTransport
                    by = CInt(27 * scale)
                    If compact Then shortBar = fullWidth - 3 * pad - bw - gap - readout
                    Dim x As Integer = If(id = PlaybackLayout.CloseControls, pad + bw + pad, pad)
                    Dim y As Integer = CInt(15 * scale)
                    Volume = New Rectangle(x, If(seekFirst, y + row, y), shortBar, rail)
                    Seek = New Rectangle(x, If(seekFirst, y, y + row), shortBar, rail)
                    Percent = Beside(Volume, level, gap)
                    Elapsed = Beside(Seek, time, gap)
                    If id = PlaybackLayout.RightTransport Then bx = Math.Max(Percent.Right, Elapsed.Right) + pad
                Case PlaybackLayout.SeekBelow, PlaybackLayout.HorizontalMixer,
                     PlaybackLayout.WideSeekAbove, PlaybackLayout.WideSeekBelow
                    ' Both orders use the same row pitch and identical visible rail endpoints.
                    Dim below As Boolean = id = PlaybackLayout.SeekBelow OrElse id = PlaybackLayout.WideSeekBelow
                    Dim pitch As Integer = Math.Max(bh, row) + pad
                    by = If(below, top, top + pitch)
                    Dim seekTop As Integer = If(below, top + pitch, top)
                    Dim width As Integer = If(UsesFullWidth(id), fullWidth - 2 * pad - tw - gap,
                                              bw + pad + shortBar + pw - tw)
                    If compact Then width = Math.Min(width, fullWidth - 2 * pad - readout - gap)
                    Seek = New Rectangle(pad, seekTop, width, rail)
                    bx = Seek.Left + railInset
                    Dim volumeLeft As Integer = bx + bw + pad
                    Volume = New Rectangle(volumeLeft, by, Seek.Right - volumeLeft - (railInset - volumeInset), rail)
                    Elapsed = Beside(Seek, time, gap)
                    Percent = Beside(Volume, level, gap + railInset - volumeInset)
                Case PlaybackLayout.Stacked, PlaybackLayout.TransportAboveStack
                    Dim width As Integer = If(compact, fullWidth - 2 * pad - gap - readout, bw + CInt(68 * scale))
                    Dim buttonsFirst As Boolean = id = PlaybackLayout.TransportAboveStack
                    Dim firstRail As Integer = If(buttonsFirst, top + bh + pad, top)
                    by = If(buttonsFirst, top, top + 2 * row + gap + pad)
                    Seek = New Rectangle(pad, firstRail, width, rail)
                    Volume = New Rectangle(pad, firstRail + row + gap, width, rail)
                    Elapsed = Beside(Seek, time, gap)
                    Percent = Beside(Volume, level, gap)
                    bx = Seek.Left + (Seek.Width - 1 - bw) \ 2
                Case PlaybackLayout.LongSeek, PlaybackLayout.LongSeekBelow
                    Dim below As Boolean = id = PlaybackLayout.LongSeekBelow
                    Dim pitch As Integer = Math.Max(bh, row) + pad
                    by = If(below, top, top + pitch)
                    Dim seekTop As Integer = If(below, top + pitch, top)
                    bx = pad + railInset + tw + pad
                    Dim length As Integer = If(compact, fullWidth - bx - bw - 2 * pad - gap - pw, CInt(130 * scale))
                    If length < CInt(68 * scale) Then
                        bx = pad + railInset
                        length = fullWidth - bx - bw - 2 * pad - gap - pw
                        Seek = New Rectangle(pad + tw + gap, seekTop, fullWidth - 2 * pad - tw - gap, rail)
                        Elapsed = New Rectangle(pad, seekTop + (rail - time.Height) \ 2, tw, time.Height)
                    Else
                        Seek = New Rectangle(pad, seekTop, bx + bw + length + gap + pw, rail)
                        Elapsed = New Rectangle(Seek.Left + railInset, by + (bh - time.Height) \ 2, tw, time.Height)
                    End If
                    Volume = New Rectangle(bx + bw + pad, by, length, rail)
                    Percent = Beside(Volume, level, gap)
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(id))
            End Select
            ' Align painted strokes, accounting for the different thumb travel insets.
            Dim delta As Integer = railInset - volumeInset
            Select Case id
                Case PlaybackLayout.CloseControls, PlaybackLayout.RightTransport,
                     PlaybackLayout.Stacked, PlaybackLayout.TransportAboveStack
                    Volume = New Rectangle(Seek.Left + delta, Volume.Top, Seek.Width - 2 * delta, rail)
                Case PlaybackLayout.LongSeek, PlaybackLayout.LongSeekBelow
                    Seek = New Rectangle(Seek.Left, Seek.Top, Volume.Right + delta - Seek.Left, rail)
            End Select
            Buttons = New Rectangle(bx, by, bw, bh)
            Dim right As Integer = 0
            Dim bottom As Integer = 0
            For Each bounds As Rectangle In {Buttons, Seek, Volume, Elapsed, Percent}
                right = Math.Max(right, bounds.Right)
                bottom = Math.Max(bottom, bounds.Bottom)
            Next
            If Vertical AndAlso Not compact Then right = Seek.Right + Seek.Left - pad
            If id = PlaybackLayout.Stacked OrElse id = PlaybackLayout.TransportAboveStack Then
                bottom = top + bh + pad + 2 * row + gap
            End If
            If IsPaired(id) Then bottom = Math.Max(Seek.Top, Buttons.Top) + Math.Max(bh, row)
            PanelSize = New Size(If(compact OrElse UsesFullWidth(id), fullWidth, right + pad), Math.Max(CInt(70 * scale), bottom + pad))
        End Sub

        ''' <summary>Identifies layouts requiring a dedicated destination row.</summary>
        ''' <param name="id">Playback preset identified by its stable settings value.</param>
        ''' <returns>True when playback spans the monitor width.</returns>
        Friend Shared Function UsesFullWidth(id As PlaybackLayout) As Boolean
            Return id = PlaybackLayout.WideStrip OrElse id = PlaybackLayout.CenterTransport OrElse
                   id = PlaybackLayout.WideSeekAbove OrElse id = PlaybackLayout.WideSeekBelow
        End Function

        ''' <summary>Identifies two-row presets with interchangeable row order.</summary>
        ''' <param name="id">Playback preset identified by its stable settings value.</param>
        ''' <returns>True for the mirrored seek and transport presets.</returns>
        Private Shared Function IsPaired(id As PlaybackLayout) As Boolean
            Return id = PlaybackLayout.LongSeek OrElse id = PlaybackLayout.LongSeekBelow OrElse
                   id = PlaybackLayout.SeekBelow OrElse id = PlaybackLayout.HorizontalMixer OrElse
                   id = PlaybackLayout.WideSeekAbove OrElse id = PlaybackLayout.WideSeekBelow
        End Function

        ''' <summary>Places a readout beside a control and centers it vertically.</summary>
        ''' <param name="bounds">Reference rectangle in client coordinates.</param>
        ''' <param name="size">Dimensions of the readout.</param>
        ''' <param name="gap">Horizontal separation in pixels.</param>
        ''' <returns>The readout bounds in parent coordinates.</returns>
        Private Shared Function Beside(bounds As Rectangle, size As Size, gap As Integer) As Rectangle
            Return New Rectangle(bounds.Right + gap, bounds.Top + (bounds.Height - size.Height) \ 2, size.Width, size.Height)
        End Function
    End Class
    ''' <summary>Calculates reversible Main geometry from the scaled designer rows.</summary>
    Friend Structure MainDetailsPlan
        Friend ReadOnly PlaybackTop As Integer
        Friend ReadOnly Height As Integer
        Friend ReadOnly MinimumHeight As Integer
        Friend ReadOnly Offset As Integer

        ''' <summary>Preserves any independent resizing done with the details hidden.</summary>
        ''' <param name="collapse">Whether details are turned off for the normal window.</param>
        ''' <param name="expandedTop">Original top of the playback group.</param>
        ''' <param name="firstRow">Top of the first detail input.</param>
        ''' <param name="currentHeight">Current outer window height.</param>
        ''' <param name="previousOffset">Height actually removed on the last transition.</param>
        ''' <param name="minimum">Minimum height with details visible.</param>
        Friend Sub New(collapse As Boolean, expandedTop As Integer, firstRow As Integer,
                       currentHeight As Integer, previousOffset As Integer, minimum As Integer)
            Offset = If(collapse, Math.Max(0, expandedTop - firstRow), 0)
            PlaybackTop = expandedTop - Offset
            MinimumHeight = minimum - Offset
            Height = currentHeight + previousOffset - Offset
        End Sub
    End Structure

    ''' <summary>Centers the compact layout picker between the pinned controls.</summary>
    Friend Structure CompactLayoutHeader
        ''' <summary>Left edge of the layout caption.</summary>
        Friend ReadOnly CaptionLeft As Integer
        ''' <summary>Left edge of the layout selector.</summary>
        Friend ReadOnly SelectorLeft As Integer
        ''' <summary>Selector width limited by the free space in the header.</summary>
        Friend ReadOnly SelectorWidth As Integer

        ''' <summary>Fits the picker without changing either pinned control or the form width.</summary>
        ''' <param name="start">Right edge of the topmost check box.</param>
        ''' <param name="finish">Left edge of the expand button.</param>
        ''' <param name="captionWidth">Measured caption width.</param>
        ''' <param name="gap">Minimum spacing in client pixels.</param>
        ''' <param name="preferredWidth">Maximum width of the compact selector.</param>
        Friend Sub New(start As Integer, finish As Integer, captionWidth As Integer, gap As Integer, preferredWidth As Integer)
            SelectorWidth = Math.Min(preferredWidth, Math.Max(1, finish - start - captionWidth - 3 * gap))
            CaptionLeft = start + (finish - start - captionWidth - gap - SelectorWidth) \ 2
            SelectorLeft = CaptionLeft + captionWidth + gap
        End Sub
    End Structure
End Namespace
