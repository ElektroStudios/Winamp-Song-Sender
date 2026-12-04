#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing
Imports System.Windows.Forms

#End Region

#Region " Mouse-Click Counter "

''' <summary>
''' Counts consecutive mouse clicks (e.g. to detect a triple-click) on the same control.
''' </summary>
Public NotInheritable Class TripleClick

    ''' <summary>
    ''' The Click-Timer area bounds.
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared ClickArea As Rectangle

    ''' <summary>
    ''' The mouse button clicked.
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared ClickButton As MouseButtons

    ''' <summary>
    ''' Accumulate clicks for the Click-Timer.
    ''' </summary>
    ''' <remarks></remarks>
    Public Shared ClickCount As Int32

    ''' <summary>
    ''' Save the Click-Timer double-click delay time (ms).
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared ClickDelay As Int32 = SystemInformation.DoubleClickTime

    ''' <summary>
    ''' String description of the appropriate owner of the Click-Timer expiry event.
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared ClickOwner As String = ""

    ''' <summary>
    ''' Save the Click-Timer double-click area bounds.
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared ClickSize As Size = SystemInformation.DoubleClickSize

    ''' <summary>
    ''' Create a new Click-Timer with events.
    ''' </summary>
    ''' <remarks></remarks>
    Private Shared WithEvents ClickTimer As New Timer

    ''' <summary>
    ''' Click-Timer "Tick" event handler.
    ''' </summary>
    ''' <param name="sender">Event object owner.</param>
    ''' <param name="e">Event arguments.</param>
    ''' <remarks></remarks>
    Private Shared Sub ClickTimer_TickHandler(ByVal sender As Object, ByVal e As EventArgs) Handles ClickTimer.Tick
        ClickTimer.Stop()
        ClickCount = 0
    End Sub

    ''' <summary>
    ''' Initialise the Click-Timer with Owner and valid double-click area.
    ''' </summary>
    ''' <param name="aOwnerControl">Click-Timer owner control (string).</param>
    ''' <param name="aMouseButton">Mouse button clicked.</param>
    ''' <param name="aClickPoint">Click point for definition of the valid double-click area.</param>
    ''' <remarks></remarks>
    Public Shared Sub ClickTimer_Initialise(ByVal aOwnerControl As String, _
                                      ByVal aMouseButton As MouseButtons, _
                                      ByVal aClickPoint As Point)

        ' Stop the Click-Timer.
        ClickTimer.Stop()
        ' Save the owner control text.
        ClickOwner = aOwnerControl
        ' Save the mouse button.
        ClickButton = aMouseButton
        ' This is the first click.
        ClickCount = 1
        ' Define the valid double-click area for any multi-clicking.
        ClickArea = New Rectangle _
              (aClickPoint.X - ClickSize.Width \ 2 _
              , aClickPoint.Y - ClickSize.Height \ 2 _
              , ClickSize.Width, ClickSize.Height)
        ' Set the system default double-click delay.
        ClickTimer.Interval = ClickDelay
        ' Start the Click-Timer.
        ClickTimer.Start()

    End Sub

    ''' <summary>
    ''' Register a mouse click (or double click) event.
    ''' </summary>
    ''' <param name="aOwnerControl">Click-Timer owner control (string).</param>
    ''' <param name="aMouseButton">Mouse button clicked.</param>
    ''' <param name="aClickPoint">Click point for definition of the valid double-click area.</param>
    ''' <remarks></remarks>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    Public Shared Sub ClickTimer_Click(ByVal aOwnerControl As String, _
                                 ByVal aMouseButton As MouseButtons, _
                                 ByVal aClickPoint As Point)

#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(aOwnerControl)
#Else
        If aOwnerControl Is Nothing Then
            Throw New ArgumentNullException(NameOf(aOwnerControl))
        End If
#End If

        ' Handle this click event.
        If ClickTimer.Enabled Then
            ' The Click-Timer is going, stop it and check we haven't changed controls.
            ClickTimer.Stop()
            If ClickOwner = aOwnerControl _
            AndAlso ClickButton = aMouseButton _
            AndAlso ClickArea.Contains(aClickPoint) Then
                ' Working with the same control, same button within a valid double-click area so bump the count.
                ClickCount += 1
                ' Set the system default double-click delay.
                ClickTimer.Interval = ClickDelay
                ' Start the Click-Timer.
                ClickTimer.Start()
            Else
                ' Not working with the same control. Initialise the Click-Timer.
                ClickTimer_Initialise(aOwnerControl, aMouseButton, aClickPoint)
            End If
        Else
            ' The timer is not enabled. Initialise the Click-Timer.
            ClickTimer_Initialise(aOwnerControl, aMouseButton, aClickPoint)
        End If

    End Sub

End Class

#End Region