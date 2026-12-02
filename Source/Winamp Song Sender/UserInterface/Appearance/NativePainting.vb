Option Explicit On
Option Strict On
Option Infer Off

Imports System.Drawing
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Namespace Appearance

    ''' <summary>Paints native control surfaces while leaving their window procedures in charge of input.</summary>
    Friend Module NativePainting
        Friend Const PaintMessage As Integer = &HF
        Friend Const EraseBackgroundMessage As Integer = &H14
        Friend Const PrintClientMessage As Integer = &H318
        Friend Const NonClientPaintMessage As Integer = &H85

        ''' <summary>Paints a native window and validates its update region.</summary>
        '''
        ''' <param name="window">
        ''' The window.
        ''' </param>
        '''
        ''' <param name="draw">
        ''' The draw.
        ''' </param>
        Friend Sub Paint(window As IntPtr, draw As Action(Of Graphics))
            Dim state As PaintState
            Dim context As IntPtr = BeginPaint(window, state)
            If context = IntPtr.Zero Then Return
            Try
                DrawToContext(context, draw)
            Finally
                EndPaint(window, state)
            End Try
        End Sub

        ''' <summary>Draws to the device context supplied by a print message.</summary>
        '''
        ''' <param name="context">
        ''' The context.
        ''' </param>
        '''
        ''' <param name="draw">
        ''' The draw.
        ''' </param>
        Friend Sub DrawToContext(context As IntPtr, draw As Action(Of Graphics))
            If context = IntPtr.Zero Then Return
            Using graphics As Graphics = Graphics.FromHdc(context)
                draw(graphics)
            End Using
        End Sub

        ''' <summary>Gets a native window's client bounds in its own coordinate system.</summary>
        '''
        ''' <param name="window">
        ''' The window.
        ''' </param>
        Friend Function ClientBounds(window As IntPtr) As Rectangle
            Dim bounds As NativeBounds
            If Not GetClientRect(window, bounds) Then Return Rectangle.Empty
            Return bounds.ToRectangle()
        End Function

        ''' <summary>Repaints only the outer native frame, leaving the client and scrollbar untouched.</summary>
        '''
        ''' <param name="window">
        ''' The window.
        ''' </param>
        '''
        ''' <param name="border">
        ''' One of the enumeration values that specifies the border.
        ''' </param>
        Friend Sub DrawFrame(window As IntPtr, border As BorderStyle)
            If border = BorderStyle.None Then Return
            Dim edges As NativeBounds
            If Not GetWindowRect(window, edges) Then Return
            Dim bounds As New Rectangle(0, 0, edges.Right - edges.Left, edges.Bottom - edges.Top)
            Dim context As IntPtr = GetWindowDC(window)
            If context = IntPtr.Zero Then Return
            Try
                Using graphics As Graphics = Graphics.FromHdc(context)
                    ThemePalette.Outline(graphics, bounds, ThemePalette.Border)
                    If border = BorderStyle.Fixed3D Then
                        ThemePalette.Outline(graphics, Rectangle.Inflate(bounds, -1, -1), ThemePalette.Border)
                    End If
                End Using
            Finally
                ReleaseDC(window, context)
            End Try
        End Sub

        ''' <summary>Requests repainting of a native non-client frame after a theme change.</summary>
        '''
        ''' <param name="control">
        ''' The <see cref="Control"/> to use.
        ''' </param>
        Friend Sub RefreshFrame(control As Control)
            If control.IsHandleCreated Then
                Const InvalidateFrame As UInteger = &H401UI ' RDW_INVALIDATE Or RDW_FRAME
                RedrawWindow(control.Handle, IntPtr.Zero, IntPtr.Zero, InvalidateFrame)
            End If
        End Sub

        <DllImport("user32.dll")>
        Private Function GetWindowRect(window As IntPtr, ByRef bounds As NativeBounds) As Boolean
        End Function

        <DllImport("user32.dll")>
        Private Function GetWindowDC(window As IntPtr) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Private Function ReleaseDC(window As IntPtr, context As IntPtr) As Integer
        End Function

        <DllImport("user32.dll")>
        Private Function RedrawWindow(window As IntPtr, bounds As IntPtr, region As IntPtr, flags As UInteger) As Boolean
        End Function

        <DllImport("user32.dll")>
        Friend Function SendMessage(window As IntPtr, message As Integer, argument As IntPtr, value As IntPtr) As IntPtr
        End Function

        <DllImport("user32.dll", EntryPoint:="SendMessageW")>
        Friend Function ReadBounds(window As IntPtr, message As Integer, index As IntPtr, ByRef value As NativeBounds) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Friend Function InvalidateRect(window As IntPtr, bounds As IntPtr, eraseBackground As Boolean) As Boolean
        End Function

        <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
        Friend Function SetWindowTheme(window As IntPtr, applicationName As String, idList As String) As Integer
        End Function

        <DllImport("user32.dll")>
        Private Function BeginPaint(window As IntPtr, ByRef state As PaintState) As IntPtr
        End Function

        <DllImport("user32.dll")>
        Private Function EndPaint(window As IntPtr, ByRef state As PaintState) As Boolean
        End Function

        <DllImport("user32.dll")>
        Private Function GetClientRect(window As IntPtr, ByRef bounds As NativeBounds) As Boolean
        End Function

        ''' <summary>Represents four edges returned by Win32.</summary>
        <StructLayout(LayoutKind.Sequential)>
        Friend Structure NativeBounds
            Friend Left As Integer
            Friend Top As Integer
            Friend Right As Integer
            Friend Bottom As Integer

            ''' <summary>Converts Win32 edges to a managed rectangle.</summary>
            Friend Function ToRectangle() As Rectangle
                Return Rectangle.FromLTRB(Me.Left, Me.Top, Me.Right, Me.Bottom)
            End Function
        End Structure

        <StructLayout(LayoutKind.Sequential)>
        Private Structure PaintState
            Private context As IntPtr
            Private eraseBackground As Integer
            Private bounds As NativeBounds
            Private restore As Integer
            Private incrementalUpdate As Integer
            Private reserved0 As Integer
            Private reserved1 As Integer
            Private reserved2 As Integer
            Private reserved3 As Integer
            Private reserved4 As Integer
            Private reserved5 As Integer
            Private reserved6 As Integer
            Private reserved7 As Integer
        End Structure
    End Module

    ''' <summary>Attaches a painter to a native child control and preserves its input behavior.</summary>
    Friend NotInheritable Class PaintedChild
        Inherits NativeWindow

        Private ReadOnly draw As Action(Of Graphics)

        ''' <summary>Associates a painter with an existing child window.</summary>
        '''
        ''' <param name="handle">
        ''' The handle.
        ''' </param>
        '''
        ''' <param name="draw">
        ''' The draw.
        ''' </param>
        Friend Sub New(handle As IntPtr, draw As Action(Of Graphics))
            Me.draw = draw
            Me.AssignHandle(handle)
            Me.Refresh()
        End Sub

        ''' <summary>Schedules a repaint while the child handle is still live.</summary>
        Friend Sub Refresh()
            If Me.Handle <> IntPtr.Zero Then NativePainting.InvalidateRect(Me.Handle, IntPtr.Zero, False)
        End Sub

        ''' <inheritdoc/>
        Protected Overrides Sub WndProc(ByRef message As Message)
            Select Case message.Msg
                Case NativePainting.PaintMessage
                    NativePainting.Paint(message.HWnd, Me.draw)
                    message.Result = IntPtr.Zero
                Case NativePainting.PrintClientMessage
                    NativePainting.DrawToContext(message.WParam, Me.draw)
                    message.Result = IntPtr.Zero
                Case NativePainting.EraseBackgroundMessage
                    message.Result = New IntPtr(1)
                Case Else
                    MyBase.WndProc(message)
            End Select
        End Sub
    End Class
End Namespace
