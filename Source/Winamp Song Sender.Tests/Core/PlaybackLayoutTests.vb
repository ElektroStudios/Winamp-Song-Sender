Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports Winamp_Song_Sender.Core
Imports Xunit
Imports Winamp_Song_Sender
Imports WinampSongSender.Tests.Infrastructure

Namespace Global.WinampSongSender.Tests.Core
    ''' <summary>Exercises the same geometry and input mapping used by the live controls.</summary>
    Public NotInheritable Class PlaybackLayoutTests
        ''' <summary>Checks that toggling details at different scales preserves user sizing and cannot accumulate drift.</summary>
        ''' <param name="dpi">DPI used to scale the original rows.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(106)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub MainDetailsRestoreScaledRowsAndHeight(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim top As Integer = CInt(135 * scale)
            Dim first As Integer = CInt(52 * scale)
            Dim minimum As Integer = CInt(587 * scale)
            Dim hidden As New MainDetailsPlan(True, top, first, minimum, 0, minimum)
            Assert.Equal(first, hidden.PlaybackTop)
            Assert.Equal(minimum - (top - first), hidden.Height)
            Assert.Equal(hidden.MinimumHeight, hidden.Height)
            Dim repeated As New MainDetailsPlan(True, top, first, hidden.Height, hidden.Offset, minimum)
            Assert.Equal(hidden.Height, repeated.Height)
            Dim restored As New MainDetailsPlan(False, top, first, repeated.Height + 37, repeated.Offset, minimum)
            Assert.Equal(minimum + 37, restored.Height)
            Assert.Equal(minimum, restored.MinimumHeight)
            Assert.Equal(top, restored.PlaybackTop)
        End Sub

        ''' <summary>Missing preferences show details while invalid values are diagnosed separately.</summary>
        <Fact>
        Public Sub DetailsPreferenceDistinguishesMissingFalseAndInvalid()
            Using tmp As New TemporaryDirectory()
                Dim path As String = tmp.Combine("details.ini")
                Assert.True(PlaybackPreferences.ReadShowDetails(path))
                For Each enabled As Boolean In {False, True}
                    INI_Manager.Set_Value(path, "ShowDetails", enabled.ToString())
                    Assert.Equal(enabled, PlaybackPreferences.ReadShowDetails(path))
                Next
                INI_Manager.Set_Value(path, "ShowDetails", "invalid")
                Assert.Throws(Of System.IO.InvalidDataException)(Function() PlaybackPreferences.ReadShowDetails(path))
            End Using
        End Sub

        ''' <summary>Reordering or renaming menu entries must not reinterpret existing INI files.</summary>
        <Fact>
        Public Sub MenuPreservesPreviousIds()
            Dim choices As PlaybackChoice() = PlaybackChoice.Menu()
            Dim ids As Integer() = {8, 4, 1, 6, 10, 11, 2, 14, 3, 15, 0, 7, 5, 12, 9, 13}
            Assert.Equal(ids.Length, choices.Length)
            For index As Integer = 0 To ids.Length - 1
                Assert.Equal(ids(index), CInt(choices(index).Id))
                Assert.Equal($"Layout {index + 1}", choices(index).ToString())
            Next
        End Sub

        ''' <summary>Reopen an isolated settings file for every ID using fresh menu objects.</summary>
        <Fact>
        Public Sub SavedLayoutSurvivesMenuRecreation()
            Using tmp As New TemporaryDirectory()
                Dim path As String = tmp.Combine("settings.ini")
                Assert.Equal(0, PlaybackPreferences.ReadTheme(path))
                Assert.Equal(PlaybackLayout.HorizontalMixer, PlaybackPreferences.ReadLayout(path))
                Assert.Equal(PlaybackChoice.Menu()(0).Id, PlaybackPreferences.ReadLayout(path))
                INI_Manager.Set_Value(path, "SaveOptions", "True")
                INI_Manager.Set_Value(path, "Theme", "2")
                For Each choice As PlaybackChoice In PlaybackChoice.Menu()
                    PlaybackPreferences.SaveLayout(path, choice.Id)
                    Dim restored As PlaybackLayout = PlaybackPreferences.ReadLayout(path)
                    Dim entry As PlaybackChoice = Assert.Single(PlaybackChoice.Menu(), Function(item As PlaybackChoice) item.Id = restored)
                    Assert.Equal(choice.Id, entry.Id)
                    Assert.Equal(choice.ToString(), entry.ToString())
                    Assert.Equal(0, PlaybackPreferences.ReadTheme(path))
                Next
            End Using
        End Sub

        ''' <summary>Preserves old palette identities and migrates the removed preference to Midnight.</summary>
        <Fact>
        Public Sub ThemeIdsSurviveReordering()
            Using tmp As New TemporaryDirectory()
                Dim path As String = tmp.Combine("themes.ini")
                Dim expected As Integer() = {1, 2, 0, 0, 3, 4, 5, 6, 7}
                For id As Integer = 0 To expected.Length - 1
                    INI_Manager.Set_Value(path, "Theme", id.ToString(Globalization.CultureInfo.InvariantCulture))
                    Assert.Equal(expected(id), PlaybackPreferences.ReadTheme(path))
                Next
                For index As Integer = 0 To 7
                    PlaybackPreferences.SaveTheme(path, index)
                    Assert.Equal(index, PlaybackPreferences.ReadTheme(path))
                Next
            End Using
        End Sub

        ''' <summary>Checks overshoot, reverse wheel movement and millisecond overflow.</summary>
        <Fact>
        Public Sub WheelClampsBeforeRequestingNext()
            Assert.Equal(60000, PlaybackRail.WheelPosition(57500, 60000, 1, 5000))
            Assert.Equal(0, PlaybackRail.WheelPosition(100, 60000, -2, 5000))
            Assert.Equal(Integer.MaxValue, PlaybackRail.WheelPosition(Integer.MaxValue - 1, Integer.MaxValue, 3, 5000))
            Assert.Equal(55000, PlaybackRail.WheelPosition(45000, 60000, 2, 5000))
        End Sub

        ''' <summary>A stale sample from the previous track cannot rearm repeated wheel skips.</summary>
        <Fact>
        Public Sub LateSamplesAndIntermediateWheelSteps()
            Assert.False(PlaybackRail.CanSeek(57000, 60000, 5000, False))
            Assert.True(PlaybackRail.CanSeek(57000, 60000, 5000, True))
            Assert.False(PlaybackRail.CanSeek(60000, 60000, 5000, True))
            Assert.True(PlaybackRail.CanSeek(0, 60000, 5000, True))
            Dim gate As New SeekEndGate()
            gate.Observe(57000, 60000, "a")
            Assert.True(gate.TryAdvance(True, 60000, 60000))
            gate.Observe(57500, 60000, "a")
            Assert.False(gate.TryAdvance(True, 60000, 60000))
            gate.Observe(100, 60000, "b")
            Assert.True(gate.TryAdvance(True, 60000, 60000))
        End Sub

        ''' <summary>Checks the original seek suppression zone independently of the optional advance gesture.</summary>
        ''' <param name="position">Requested playback position in milliseconds.</param>
        ''' <param name="duration">Duration of the current track in milliseconds.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData(0, 1000, False)>
        <InlineData(4999, 5000, False)>
        <InlineData(5000, 5000, True)>
        <InlineData(5999, 6000, False)>
        <InlineData(55000, 60000, False)>
        <InlineData(55001, 60000, True)>
        <InlineData(Integer.MaxValue, Integer.MaxValue, True)>
        <InlineData(0, 0, False)>
        Public Sub SeekSuppressionRespectsDuration(position As Integer, duration As Integer, expected As Boolean)
            Assert.Equal(expected, PlaybackRail.IsEndZone(position, duration, 5000))
        End Sub

        ''' <summary>Rejects disabled, premature and stale releases, including a delayed monitor response.</summary>
        <Fact>
        Public Sub AdvanceRequiresAnExplicitReleaseAndAFreshPosition()
            Dim gate As New SeekEndGate()
            Assert.False(gate.TryAdvance(False, 60000, 60000))
            Assert.False(gate.TryAdvance(True, 0, 0))
            Assert.False(gate.TryAdvance(True, 0, 60000))
            Assert.False(gate.TryAdvance(True, 59999, 60000))
            Assert.True(gate.TryAdvance(True, 60000, 60000))
            For Each stale As Integer In {-1, 60000, 60001, 60000}
                gate.Observe(stale, 60000)
                Assert.False(gate.TryAdvance(True, 60000, 60000))
            Next
            gate.Observe(0, 3000)
            Assert.False(gate.TryAdvance(True, 2999, 3000))
            Assert.True(gate.TryAdvance(True, 3000, 3000))
            Assert.False(gate.TryAdvance(True, 3000, 3000))
        End Sub

        ''' <summary>Checks the opt-in default and both persisted Boolean values.</summary>
        <Fact>
        Public Sub EndAdvanceIsOffForExistingAndNewProfiles()
            Using tmp As New TemporaryDirectory()
                Dim path As String = tmp.Combine("settings.ini")
                Assert.False(PlaybackPreferences.ReadAdvanceOnSeekEnd(path))
                PlaybackPreferences.SaveLayout(path, PlaybackLayout.LongSeek)
                Assert.False(PlaybackPreferences.ReadAdvanceOnSeekEnd(path))
                For Each enabled As Boolean In {True, False}
                    INI_Manager.Set_Value(path, "AdvanceOnSeekEnd", enabled.ToString())
                    Assert.Equal(enabled, PlaybackPreferences.ReadAdvanceOnSeekEnd(path))
                Next
            End Using
        End Sub

        ''' <summary>Checks all eight preset pairs at normal, enlarged and constrained compact widths.</summary>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(106)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(168)>
        <InlineData(192)>
        Public Sub PairedLayoutsOnlyMoveControls(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim button As New Size(CInt(38 * scale), CInt(27 * scale))
            Dim sizes As Size() = {button, button, button, button, button}
            Dim time As New Size(CInt(68 * scale), CInt(18 * scale))
            Dim level As New Size(CInt(42 * scale), CInt(17 * scale))
            Dim entries As PlaybackChoice() = PlaybackChoice.Menu()
            For Each width As Integer In {378, 465, 918, 1307}
                Dim compact As Boolean = width < 918
                For index As Integer = 0 To entries.Length - 1 Step 2
                    Dim a As New PlaybackPlan(entries(index).Id, dpi, sizes, time, level, CInt(width * scale), compact)
                    Dim b As New PlaybackPlan(entries(index + 1).Id, dpi, sizes, time, level, CInt(width * scale), compact)
                    Assert.Equal(a.PanelSize, b.PanelSize)
                    Assert.Equal(a.ButtonGap, b.ButtonGap)
                    Assert.Equal(a.Buttons.Size, b.Buttons.Size)
                    Assert.Equal(a.Seek.Size, b.Seek.Size)
                    Assert.Equal(a.Volume.Size, b.Volume.Size)
                    Assert.Equal(a.Percent.Size, b.Percent.Size)
                    Assert.Equal(a.Elapsed.Size, b.Elapsed.Size)
                    If a.Vertical Then
                        Assert.Equal(a.Volume, b.Volume)
                        Assert.Equal(a.Percent, b.Percent)
                        Assert.Equal(a.Buttons.Left, b.Buttons.Left)
                        Assert.Equal(a.Seek.Left, b.Seek.Left)
                        Assert.True(a.Seek.Bottom <= a.Buttons.Top)
                        Assert.True(b.Buttons.Bottom <= b.Seek.Top)
                        Assert.True(b.Elapsed.Top >= b.Buttons.Bottom)
                    End If
                    Assert.NotEqual(a.Buttons.Location, b.Buttons.Location)
                    For Each plan As PlaybackPlan In {a, b}
                        If index = 10 OrElse index = 12 Then Assert.Equal(plan.Seek.Left + 17, plan.Volume.Left + 7)
                        If index >= 10 AndAlso index <= 14 Then Assert.Equal(plan.Seek.Right - 18, plan.Volume.Right - 8)
                    Next
                    If index = 12 OrElse index = 14 Then
                        Assert.True(a.Buttons.Top >= a.Seek.Bottom)
                        Assert.True(b.Buttons.Bottom <= b.Seek.Top)
                    End If
                Next
            Next
        End Sub

        ''' <summary>Keep the caption and picker centered between both fixed header controls.</summary>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(106)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub CompactHeaderFitsEveryWidth(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            For Each width As Integer In {398, 433, 492, 524}
                Dim start As Integer = CInt(162 * scale)
                Dim finish As Integer = CInt((width - 78) * scale)
                Dim gap As Integer = CInt(4 * scale)
                Dim caption As Integer = CInt(52 * scale)
                Dim header As New CompactLayoutHeader(start, finish, caption, gap, CInt(126 * scale))
                Assert.True(header.CaptionLeft >= start + gap)
                Assert.Equal(header.CaptionLeft + caption + gap, header.SelectorLeft)
                Assert.True(header.SelectorWidth >= CInt(90 * scale))
                Dim right As Integer = finish - header.SelectorLeft - header.SelectorWidth
                Assert.InRange(right - (header.CaptionLeft - start), 0, 1)
            Next
        End Sub

        ''' <summary>Blank margins are transparent even when a click would otherwise select an endpoint.</summary>
        ''' <param name="length">Slider length in pixels.</param>
        ''' <param name="thumbLength">Thumb extent along the direction of travel, in pixels.</param>
        ''' <param name="vertical">Whether the slider increases from bottom to top.</param>
        <Theory>
        <InlineData(830, 13, False)>
        <InlineData(255, 26, False)>
        <InlineData(69, 7, True)>
        <InlineData(174, 13, False)>
        Public Sub OnlyEndMarginsRejectOffAxisPresses(length As Integer, thumbLength As Integer, vertical As Boolean)
            Dim client As Size = If(vertical, New Size(26, length), New Size(length, 26))
            Dim thumb As Size = If(vertical, New Size(13, thumbLength), New Size(thumbLength, 13))
            Dim edge As Integer = CInt(thumbLength / 2.0R) + 5
            For pixel As Integer = 0 To length - 1
                Dim point As Point = If(vertical, New Point(13, pixel), New Point(pixel, 13))
                Dim hit As Boolean = PlaybackRail.HitTest(point, client, thumb, vertical, 0, 100, 50, 4.0F)
                If pixel < edge - 2 OrElse pixel > length - 1 - edge + 2 Then Assert.False(hit)
                If pixel >= edge AndAlso pixel <= length - 1 - edge Then Assert.True(hit)
                Dim blank As Point = If(vertical, New Point(1, pixel), New Point(pixel, 1))
                Assert.Equal(pixel >= edge AndAlso pixel <= length - 1 - edge, PlaybackRail.HitTest(blank, client, thumb, vertical, 0, 100, 50, 4.0F))
            Next
            Dim wing As Point = If(vertical, New Point(8, edge - 3), New Point(edge - 3, 8))
            Assert.True(PlaybackRail.HitTest(wing, client, thumb, vertical, 0, 100, If(vertical, 100, 0), 4.0F))
            Assert.False(PlaybackRail.HitTest(wing, client, thumb, vertical, 0, 100, 50, 4.0F))
        End Sub

        ''' <summary>Switch every preset within the same compact client area at fractional DPI.</summary>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(106)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub CompactSwitchesPreserveWidth(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim button As New Size(CInt(38 * scale), CInt(27 * scale))
            Dim buttons As Size() = {button, button, button, button, button}
            Dim time As New Size(CInt(68 * scale), CInt(18 * scale))
            Dim level As New Size(CInt(42 * scale), CInt(17 * scale))
            For Each initial As PlaybackChoice In PlaybackChoice.Menu()
                Dim original As New PlaybackPlan(initial.Id, dpi, buttons, time, level)
                If PlaybackPlan.UsesFullWidth(initial.Id) Then Continue For
                Dim width As Integer = original.PanelSize.Width
                For Each choice As PlaybackChoice In PlaybackChoice.Menu()
                    Dim plan As New PlaybackPlan(choice.Id, dpi, buttons, time, level, width, True)
                    Assert.Equal(width, plan.PanelSize.Width)
                    Select Case choice.Id
                        Case PlaybackLayout.WideStrip, PlaybackLayout.CenterTransport
                            Assert.True(plan.Seek.Top < plan.Volume.Top)
                        Case PlaybackLayout.CloseControls, PlaybackLayout.RightTransport
                            Assert.True(plan.Volume.Top < plan.Seek.Top)
                    End Select
                    Dim panel As New Rectangle(Point.Empty, plan.PanelSize)
                    Dim controls As Rectangle() = {plan.Buttons, plan.Seek, plan.Volume, plan.Elapsed, plan.Percent}
                    For i As Integer = 0 To controls.Length - 1
                        Assert.True(panel.Contains(controls(i)), $"{initial} to {choice}: {controls(i)} outside {panel}")
                        For j As Integer = i + 1 To controls.Length - 1
                            Assert.False(controls(i).IntersectsWith(controls(j)), $"{initial} to {choice}: {controls(i)} intersects {controls(j)}")
                        Next
                    Next
                    Assert.True(plan.Seek.Width > 37)
                    Assert.True(If(plan.Vertical, plan.Volume.Height, plan.Volume.Width) > 23)
                Next
            Next
        End Sub

        ''' <summary>Match painted endpoints across mirrored rows, including after window enlargement.</summary>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        ''' <param name="width">Available client width in pixels.</param>
        <Theory>
        <InlineData(96, 918)>
        <InlineData(106, 1201)>
        <InlineData(120, 1450)>
        <InlineData(144, 1700)>
        <InlineData(192, 2050)>
        Public Sub MirroredRowsShareHeightAndPaintedEdges(dpi As Integer, width As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim button As New Size(CInt(38 * scale), CInt(27 * scale))
            Dim buttons As Size() = {button, button, button, button, button}
            Dim time As New Size(CInt(68 * scale), CInt(18 * scale))
            Dim level As New Size(CInt(40 * scale), CInt(17 * scale))
            For Each wide As Boolean In {False, True}
                Dim above As New PlaybackPlan(If(wide, PlaybackLayout.WideSeekAbove, PlaybackLayout.HorizontalMixer), dpi, buttons, time, level, width)
                Dim below As New PlaybackPlan(If(wide, PlaybackLayout.WideSeekBelow, PlaybackLayout.SeekBelow), dpi, buttons, time, level, width)
                Assert.Equal(above.PanelSize, below.PanelSize)
                Assert.Equal(above.Seek.Top, below.Buttons.Top)
                Assert.Equal(above.Buttons.Top, below.Seek.Top)
                For Each plan As PlaybackPlan In {above, below}
                    Assert.Equal(plan.Seek.Left + 17, plan.Buttons.Left)
                    Assert.Equal(plan.Seek.Right - 18, plan.Volume.Right - 8)
                    Assert.Equal(plan.Elapsed.Left, plan.Percent.Left)
                    Assert.True(plan.Volume.Width > 23)
                    If wide Then Assert.Equal(width, plan.PanelSize.Width)
                Next
            Next
            Dim stacked As New PlaybackPlan(PlaybackLayout.Stacked, dpi, buttons, time, level)
            Assert.InRange((stacked.Seek.Left + stacked.Seek.Right - 1) - (stacked.Buttons.Left + stacked.Buttons.Right), 0, 1)
            Dim longBar As New PlaybackPlan(PlaybackLayout.LongSeek, dpi, buttons, time, level)
            Assert.Equal(longBar.Seek.Left + 17, longBar.Elapsed.Left)
        End Sub

        ''' <summary>Check both end margins, every intervening pixel and out-of-bounds drags.</summary>
        ''' <param name="length">Slider length in pixels.</param>
        ''' <param name="thumb">Thumb length along the tested axis.</param>
        ''' <param name="vertical">Whether the slider increases from bottom to top.</param>
        ''' <param name="low">Minimum value for the test range.</param>
        ''' <param name="high">Maximum value for the test range.</param>
        <Theory>
        <InlineData(255, 26, False, 0, 2147483647)>
        <InlineData(68, 7, True, 0, 100)>
        <InlineData(174, 13, False, 0, 100)>
        <InlineData(85, 13, False, 1, 100)>
        Public Sub PointerCoversRange(length As Integer, thumb As Integer, vertical As Boolean, low As Integer, high As Integer)
            Dim first As Integer = If(vertical, high, low)
            Dim last As Integer = If(vertical, low, high)
            Dim previous As Integer = first
            Dim edge As Integer = CInt(thumb / 2.0R) + 5
            For pixel As Integer = -5 To length + 5
                Dim value As Integer = PlaybackRail.ValueAt(pixel, length, thumb, vertical, low, high)
                Assert.InRange(value, low, high)
                If pixel <= edge Then Assert.Equal(first, value)
                If pixel >= length - 1 - edge Then Assert.Equal(last, value)
                Assert.True(If(vertical, value <= previous, value >= previous))
                previous = value
            Next
            Assert.InRange(PlaybackRail.ValueAt(length \ 2, length, thumb, vertical, low, high),
                           CInt(low + (high - low) * 0.47R), CInt(low + (high - low) * 0.53R))
        End Sub

        ''' <summary>Check every control pair at standard and fractional scale factors.</summary>
        ''' <param name="dpi">Monitor resolution in dots per inch.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(106)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(168)>
        <InlineData(192)>
        Public Sub LayoutsFitWithoutOverlaps(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim button As New Size(CInt(38 * scale), CInt(27 * scale))
            Dim sizes As Size() = {button, button, button, button, button}
            Dim time As New Size(CInt(72 * scale), CInt(19 * scale))
            Dim level As New Size(CInt(52 * scale), CInt(20 * scale))
            For Each choice As PlaybackChoice In PlaybackChoice.Menu()
                Dim plan As New PlaybackPlan(choice.Id, dpi, sizes, time, level)
                Dim controls As Rectangle() = {plan.Buttons, plan.Volume, plan.Seek, plan.Elapsed, plan.Percent}
                Dim panel As New Rectangle(Point.Empty, plan.PanelSize)
                For i As Integer = 0 To controls.Length - 1
                    Assert.True(controls(i).Width > 0 AndAlso controls(i).Height > 0 AndAlso panel.Contains(controls(i)), choice.ToString())
                    For j As Integer = i + 1 To controls.Length - 1
                        Assert.False(controls(i).IntersectsWith(controls(j)), $"{choice} at {dpi} DPI: {controls(i)} and {controls(j)}")
                    Next
                Next
                If PlaybackPlan.UsesFullWidth(choice.Id) Then
                    Assert.InRange(plan.PanelSize.Width - CInt(918 * scale), -1, 1)
                Else
                    Assert.True(plan.PanelSize.Width < CInt(570 * scale))
                End If
                If choice.Id = PlaybackLayout.WideStrip OrElse choice.Id = PlaybackLayout.CenterTransport Then
                    Assert.True(plan.Percent.Left > plan.Volume.Right)
                    Assert.InRange(Math.Abs(plan.Percent.Top + plan.Percent.Bottom - plan.Volume.Top - plan.Volume.Bottom), 0, 1)
                End If
                If choice.Id = PlaybackLayout.Winamp Then
                    Assert.Equal(1, plan.Seek.Left - plan.Elapsed.Right)
                    Assert.Equal(plan.Buttons.Left, plan.Seek.Left + 17)
                    Assert.Equal(plan.Buttons.Right, plan.Seek.Right - 18)
                    Assert.Equal(plan.Buttons.Bottom, plan.Volume.Bottom - 8)
                End If
            Next
        End Sub

        ''' <summary>Rejects out-of-range persisted IDs and malformed settings without rewriting them.</summary>
        ''' <param name="raw">Untrusted text from the layout setting.</param>
        <Theory>
        <InlineData("-1")>
        <InlineData("16")>
        <InlineData("Layout 1")>
        Public Sub RejectInvalidSavedLayout(raw As String)
            Using tmp As New TemporaryDirectory()
                Dim path As String = tmp.Combine("settings.ini")
                INI_Manager.Set_Value(path, "ControllerLayout", raw)
                Assert.Throws(Of IO.InvalidDataException)(Function() PlaybackPreferences.ReadLayout(path))
                Assert.Equal(raw, INI_Manager.Get_Value(path, "ControllerLayout"))
            End Using
        End Sub

        ''' <summary>Prevents unrecognized layout IDs from leaving partially initialized rectangles.</summary>
        <Fact>
        Public Sub UnknownPresetCannotProduceAPlan()
            Assert.Throws(Of ArgumentOutOfRangeException)(
                Function() New PlaybackPlan(CType(99, PlaybackLayout), 96, {New Size(38, 27)}, New Size(68, 18), New Size(42, 17)))
        End Sub
    End Class
End Namespace
