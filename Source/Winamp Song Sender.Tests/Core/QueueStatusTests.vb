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

    End Class

End Namespace
