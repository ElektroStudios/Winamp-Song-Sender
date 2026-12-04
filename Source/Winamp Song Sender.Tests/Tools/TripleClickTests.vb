Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Windows.Forms
Imports Xunit
Imports Winamp_Song_Sender

Namespace Global.WinampSongSender.Tests.Tools

    ''' <summary>
    ''' Tests for <see cref="TripleClick"/>.
    ''' </summary>
    Public NotInheritable Class TripleClickTests

        ''' <summary>Counts three successive clicks on one control.</summary>
        <Fact>
        Public Sub ThreeClicksOnSameControl_CountThree()
            Dim owner As String = Guid.NewGuid().ToString()
            TripleClick.ClickTimer_Click(owner, MouseButtons.Left, New Point(5, 5))
            TripleClick.ClickTimer_Click(owner, MouseButtons.Left, New Point(5, 5))
            TripleClick.ClickTimer_Click(owner, MouseButtons.Left, New Point(5, 5))
            Assert.Equal(3, TripleClick.ClickCount)
        End Sub

        ''' <summary>Restarts counting when the target control changes.</summary>
        <Fact>
        Public Sub ClickOnOtherControl_ResetsCount()
            TripleClick.ClickTimer_Click("TB1", MouseButtons.Left, New Point(5, 5))
            TripleClick.ClickTimer_Click("TB2", MouseButtons.Left, New Point(5, 5))
            Assert.Equal(1, TripleClick.ClickCount)
        End Sub

        ''' <summary>Restarts counting when the mouse button changes.</summary>
        <Fact>
        Public Sub ClickWithOtherButton_ResetsCount()
            Dim owner As String = Guid.NewGuid().ToString()
            TripleClick.ClickTimer_Click(owner, MouseButtons.Left, New Point(5, 5))
            TripleClick.ClickTimer_Click(owner, MouseButtons.Right, New Point(5, 5))
            Assert.Equal(1, TripleClick.ClickCount)
        End Sub

        ''' <summary>Restarts counting outside the click tolerance.</summary>
        <Fact>
        Public Sub ClickFarAway_ResetsCount()
            Dim owner As String = Guid.NewGuid().ToString()
            TripleClick.ClickTimer_Click(owner, MouseButtons.Left, New Point(5, 5))
            TripleClick.ClickTimer_Click(owner, MouseButtons.Left, New Point(500, 500))
            Assert.Equal(1, TripleClick.ClickCount)
        End Sub

        ''' <summary>Rejects a missing owner.</summary>
        <Fact>
        Public Sub NullOwner_ThrowsArgumentNullException()
            Assert.Throws(Of ArgumentNullException)(Sub() TripleClick.ClickTimer_Click(Nothing, MouseButtons.Left, Point.Empty))
        End Sub

    End Class

End Namespace
