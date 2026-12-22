#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports Winamp_Song_Sender
Imports Winamp_Song_Sender.UserInterface

Imports Xunit

#End Region

Namespace UserControls

    ''' <summary>Verifies the metadata refresh policy without connecting to Winamp.</summary>
    Public NotInheritable Class MonitorMetadataTests

        ''' <summary>Initializes a new instance of the <see cref="MonitorMetadataTests"/> class.</summary>
        Public Sub New()
        End Sub

        ''' <summary>Steady playback, pause and stop must not query metadata repeatedly.</summary>
        <Fact>
        Public Sub UnchangedTrackAndState_DoNotRefresh()
            For Each state As clsWACC.cPlayback.Playback_State In {clsWACC.cPlayback.Playback_State.Playing,
                                                                  clsWACC.cPlayback.Playback_State.Paused,
                                                                  clsWACC.cPlayback.Playback_State.NotPlaying}
                Assert.False(Main.ShouldRefreshTrackMetadata(False, state, state))
                Assert.True(Main.ShouldRefreshTrackMetadata(True, state, state))
            Next
        End Sub

        ''' <summary>Pause, resume, stop and reconnect must refresh the static metadata.</summary>
        <Fact>
        Public Sub PlaybackTransitions_Refresh()
            Assert.True(Main.ShouldRefreshTrackMetadata(False, clsWACC.cPlayback.Playback_State.Playing, clsWACC.cPlayback.Playback_State.Paused))
            Assert.True(Main.ShouldRefreshTrackMetadata(False, clsWACC.cPlayback.Playback_State.Paused, clsWACC.cPlayback.Playback_State.Playing))
            Assert.True(Main.ShouldRefreshTrackMetadata(False, clsWACC.cPlayback.Playback_State.Playing, clsWACC.cPlayback.Playback_State.NotPlaying))
            Assert.True(Main.ShouldRefreshTrackMetadata(False, clsWACC.cPlayback.Playback_State.Unknown, clsWACC.cPlayback.Playback_State.Playing))
        End Sub

    End Class

End Namespace
