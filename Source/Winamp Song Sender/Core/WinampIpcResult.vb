Option Explicit On
Option Strict On
Option Infer Off

Namespace Core

    ''' <summary>Validates non-negative scalar results returned by Winamp IPC.</summary>
    Friend NotInheritable Class WinampIpcResult

        ''' <summary>Prevents construction of this static IPC result helper.</summary>
        Private Sub New()
        End Sub

        ''' <summary>Converts a native scalar result without overflowing or truncating its high bits.</summary>
        ''' <param name="rawValue">The signed pointer-sized result, widened to a 64-bit integer.</param>
        ''' <returns>A non-negative 32-bit value, or -1 if unavailable or out of range.</returns>
        Friend Shared Function NormalizeNonNegative(rawValue As Long) As Integer
            If rawValue < 0L OrElse rawValue > Integer.MaxValue Then
                Return -1
            End If
            Return CInt(rawValue)
        End Function

    End Class

End Namespace
