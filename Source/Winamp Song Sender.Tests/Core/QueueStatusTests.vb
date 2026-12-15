#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic

Imports Winamp_Song_Sender.Core

Imports Xunit

#End Region

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>Tests the status shown when switching between queued and available destinations.</summary>
    <Trait("Category", "General")>
    Public NotInheritable Class QueueStatusTests

        ''' <summary>Initializes a new instance of the <see cref="QueueStatusTests"/> class.</summary>
        Public Sub New()
        End Sub

        ''' <summary>Reports existing targets separately from pending entries.</summary>
        <Fact>
        Public Sub GetText_DistinguishesExistingAndQueuedTargets()
            Dim pending As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Assert.Equal("Already exists in Rock", QueueStatus.GetText("Rock", pending, destinationExists:=True))
            Assert.Equal("Ready to queue", QueueStatus.GetText("Pop", pending))
            pending.Add("Rock")
            Assert.Equal("Already queued for Rock", QueueStatus.GetText("Rock", pending, destinationExists:=True))
            Assert.Equal("Ready to queue (1)", QueueStatus.GetText("Pop", pending))
        End Sub

        ''' <summary>Counts pending destinations and preserves the duplicate message at the selected destination.</summary>
        <Fact>
        Public Sub GetText_TracksPendingDestinationsAsTheyChange()
            Dim pending As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

            Assert.Equal("Ready to queue", QueueStatus.GetText("Pop", pending))

            pending.Add("Rock")
            Assert.Equal("Ready to queue (1)", QueueStatus.GetText("Pop", pending))
            Assert.Equal("Already queued for Rock", QueueStatus.GetText("Rock", pending))

            pending.Add("Pop")
            Assert.Equal("Ready to queue (2)", QueueStatus.GetText("Jazz", pending))
            Assert.Equal("Already queued for Pop", QueueStatus.GetText("Pop", pending))

            pending.Remove("Rock")
            Assert.Equal("Ready to queue (1)", QueueStatus.GetText("Rock", pending))
            pending.Clear()
            Assert.Equal("Ready to queue", QueueStatus.GetText("Rock", pending))
        End Sub

        ''' <summary>Polling while the list is open must continue to report the confirmed destination.</summary>
        <Fact>
        Public Sub DestinationPreview_DoesNotChangeQueueStatus()
            Dim selection As New DestinationSelection()
            Dim pending As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {"Rock"}
            selection.BeginPreview("Pop")

            Assert.Equal("Pop", selection.GetText("Rock"))
            Assert.Equal("Ready to queue (1)", QueueStatus.GetText(selection.GetText("Rock"), pending))
            Assert.Equal("Ready to queue (1)", QueueStatus.GetText(selection.GetText("Jazz"), pending))
            pending.Add("Pop")
            Assert.Equal("Already queued for Pop", QueueStatus.GetText(selection.GetText("Rock"), pending))
        End Sub

        ''' <summary>Clicking or confirming an item publishes it only after the drop-down closes.</summary>
        <Fact>
        Public Sub DestinationPreview_CommitAndClosedNavigation()
            Dim selection As New DestinationSelection()
            selection.BeginPreview("Pop")
            selection.Accept()
            Assert.Equal("Pop", selection.GetText("Rock"))
            Assert.Equal("Rock", selection.Complete("Rock"))
            Assert.False(selection.IsTracking)

            ' Closed-list wheel/keyboard changes and programmatic selection use the actual text.
            Assert.Equal("Jazz", selection.GetText("Jazz"))
            selection.Accept()
            Assert.Equal("Pop", selection.GetText("Pop"))
        End Sub

        ''' <summary>Closing without confirmation restores the previous destination, even if none was selected.</summary>
        ''' <param name="previousDestination">The original selection.</param>
        <Theory>
        <InlineData("Pop")>
        <InlineData("")>
        Public Sub DestinationPreview_CancelRestoresOriginal(previousDestination As String)
            Dim selection As New DestinationSelection()
            selection.BeginPreview(previousDestination)
            Assert.Equal(previousDestination, selection.Complete("Rock"))
            Assert.False(selection.IsTracking)

            selection.BeginPreview("Jazz")
            selection.Accept()
            Assert.Equal("Pop", selection.Complete("Pop"))
        End Sub

    End Class

End Namespace
