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

    ''' <summary>Formats the status of the current track from the pending queue.</summary>
    Friend Module QueueStatus

        ''' <summary>The status shown for a track that can be queued.</summary>
        Friend Const ReadyText As String = "Ready to queue"

        ''' <summary>Reports a duplicate at the selected destination or shows the pending destination count.</summary>
        ''' <param name="selectedDestination">The selected directory path or description.</param>
        ''' <param name="queuedDestinations">The distinct destinations currently queued for the track.</param>
        ''' <returns>The status text for the selected destination.</returns>
        ''' <exception cref="ArgumentNullException">The pending destination set is null.</exception>
        Friend Function GetText(selectedDestination As String, queuedDestinations As HashSet(Of String)) As String
            If queuedDestinations Is Nothing Then
                Throw New ArgumentNullException(NameOf(queuedDestinations))
            End If

            If queuedDestinations.Contains(selectedDestination) Then
                Return $"Already queued for {selectedDestination.Trim()}"
            End If

            Return If(queuedDestinations.Count = 0, ReadyText, $"{ReadyText} ({queuedDestinations.Count})")
        End Function

    End Module

#End Region

End Namespace
