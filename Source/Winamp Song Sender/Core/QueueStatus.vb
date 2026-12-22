#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic

#End Region

Namespace Core

#Region " QueueStatus "

    ''' <summary>Formats the status of the current track from the queue and selected destination.</summary>
    Friend Module QueueStatus

        ''' <summary>The status shown for a track that can be queued.</summary>
        Friend Const ReadyText As String = "Ready to queue"

        ''' <summary>The status prefix for a track already queued for the selected destination.</summary>
        Friend Const QueuedPrefix As String = "Already queued for "

        ''' <summary>The status prefix for a track whose destination file already exists.</summary>
        Friend Const ExistsPrefix As String = "Already exists in "

        ''' <summary>Reports a duplicate or existing target, or shows the pending destination count.</summary>
        ''' <param name="selectedDestination">The selected directory path or description.</param>
        ''' <param name="queuedDestinations">The distinct destinations currently queued for the track.</param>
        ''' <param name="destinationExists">Whether the selected target already exists and overwriting is disabled.</param>
        ''' <returns>The status text for the selected destination.</returns>
        ''' <exception cref="ArgumentNullException">The pending destination set is null.</exception>
        Friend Function GetText(selectedDestination As String, queuedDestinations As HashSet(Of String),
                                Optional destinationExists As Boolean = False) As String
            If queuedDestinations Is Nothing Then
                Throw New ArgumentNullException(NameOf(queuedDestinations))
            End If

            If queuedDestinations.Contains(selectedDestination) Then
                Return $"{QueuedPrefix}{selectedDestination.Trim()}"
            End If

            If destinationExists Then
                Return $"{ExistsPrefix}{selectedDestination.Trim()}"
            End If

            Return If(queuedDestinations.Count = 0, ReadyText, $"{ReadyText} ({queuedDestinations.Count})")
        End Function

    End Module

    ''' <summary>Separates the confirmed destination from temporary selections in an open drop-down list.</summary>
    Friend NotInheritable Class DestinationSelection

        ''' <summary>The selection before opening the list, or Nothing when no preview is active.</summary>
        Private previousDestination As String

        ''' <summary>Whether the native combo box reported an explicit selection commitment.</summary>
        Private accepted As Boolean

        ''' <summary>Initializes a new instance of the <see cref="DestinationSelection"/> class.</summary>
        Friend Sub New()
        End Sub

        ''' <summary>Whether a drop-down selection is still being previewed or settled.</summary>
        Friend ReadOnly Property IsTracking As Boolean
            Get
                Return Me.previousDestination IsNot Nothing
            End Get
        End Property

        ''' <summary>Captures the confirmed destination before the native list starts changing its selection.</summary>
        ''' <param name="destination">The selected destination text, or an empty string.</param>
        Friend Sub BeginPreview(destination As String)
            Me.previousDestination = destination
            Me.accepted = False
        End Sub

        ''' <summary>Records a user commitment without publishing intermediate native selection changes.</summary>
        Friend Sub Accept()
            If Me.IsTracking Then Me.accepted = True
        End Sub

        ''' <summary>Returns the destination used by status updates and queue operations.</summary>
        ''' <param name="currentDestination">The current text of the native combo box.</param>
        ''' <returns>The previous selection while the list is open, otherwise the current selection.</returns>
        Friend Function GetText(currentDestination As String) As String
            Return If(Me.previousDestination, currentDestination)
        End Function

        ''' <summary>Ends the preview after the native close notifications have settled.</summary>
        ''' <param name="currentDestination">The final native selection text.</param>
        ''' <returns>The accepted destination, or the original selection if the preview was cancelled.</returns>
        Friend Function Complete(currentDestination As String) As String
            Dim destination As String = If(Me.accepted, currentDestination, Me.GetText(currentDestination))
            Me.previousDestination = Nothing
            Me.accepted = False
            Return destination
        End Function

    End Class

#End Region

End Namespace
