
'  /*                  *\ 
' |#* ListView Elektro *#| 
'  \*                  */
'
' // By Elektro H@cker
'
'   Properties:
'   -----------
' · Disable_Flickering
' · Double_Buffer
' · GridLineColor
' · ItemHighlightColor
' · ItemNotFocusedHighlighColor
' · DrawCustomGridLines
' · UseDefaultGridLines
' · Enable_ProgressBar
' · Progressbar_Column
' · ProgressBar_BackColor
' · ProgressBar_BorderColor
' · ProgressBar_FillColor1
' · ProgressBar_FillColor2
' · Percent
' · Percent_Decimal
' · Percent_Font
' · Percent_Text
' · Percent_Forecolor
' · Percent_Text_Allignment
' · Enable_UndoRedo_Manager

'   Events:
'   -------
' · ItemAdded
' · ItemRemoved
' · UndoRedo_IsPerformed
' · UndoRedo_StackSizeChanged
'
'   Methods:
'   --------
' · AddItem
' · AddItems
' · RemoveItem
' · RemoveItems
' · Undo
' · Redo

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

#End Region

''' <summary>
''' A <see cref="ListView"/> with custom grid lines, an optional progress-bar column and an Undo/Redo manager.
''' </summary>
Public Class ListView_Elektro : Inherits ListView

    ''' <summary></summary>
    Public Event ItemAdded As EventHandler(Of ItemAddedEventArgs)
    ''' <summary></summary>
    Public Class ItemAddedEventArgs : Inherits EventArgs
        Property Item As ListViewItem
    End Class

    ''' <summary></summary>
    Public Event ItemRemoved As EventHandler(Of ItemRemovedEventArgs)
    ''' <summary></summary>
    Public Class ItemRemovedEventArgs : Inherits EventArgs
        Property Item As ListViewItem
    End Class

    Private _Disable_Flickering As Boolean = True
    Private _gridLines As Boolean = False
    Private _useDefaultGridLines As Boolean = False
    Private _gridLineColor As Color = Color.Black
    Private _itemHighlightColor As Color = Color.FromKnownColor(KnownColor.Highlight)
    Private _itemNotFocusedHighlighColor As Color = Color.FromKnownColor(KnownColor.MenuBar)

    Private _enable_progressbar As Boolean = False
    Private _progressbar_column As Integer = Nothing

    Private _percent As Double = 0
    Private _percent_decimal As Short = 2
    Private _percent_text As String = "%"
    Private _percent_text_allignment As StringAlignment = StringAlignment.Center
    Private _percent_stringformat As StringFormat = New StringFormat With {.Alignment = _percent_text_allignment}
    Private _percent_font As Font = Me.Font
    Private _percent_forecolor As SolidBrush = New SolidBrush(Color.Black)

    Private _progressBar_backcolor As SolidBrush = New SolidBrush(Color.Red)
    Private _progressBar_bordercolor As Pen = New Pen(Color.LightGray)
    Private _progressBar_fillcolor1 As Color = Color.YellowGreen
    Private _progressBar_fillcolor2 As Color = Color.Gainsboro

    ''' <summary>Tracks the source-column display preference independently of queue data.</summary>
    Private displayFileNamesOnly As Boolean

    ''' <summary>Gets or sets whether to draw only the filename in the source column.</summary>
    Friend Property FileNamesOnly As Boolean
        Get
            Return Me.displayFileNamesOnly
        End Get
        Set(value As Boolean)
            Me.displayFileNamesOnly = value
            Me.OwnerDraw = value OrElse Me.Enable_ProgressBar OrElse Not Me.UseDefaultGridLines
            Me.Invalidate()
        End Set
    End Property

    Private grayTheme As Boolean
    Private headerPainter As Appearance.PaintedChild
    Private headerWindow As IntPtr

    ''' <summary>Applies Gray selection and header painting without changing items or column order.</summary>
    '''
    ''' <param name="value">
    ''' <see langword="True"/> to enable the value option; otherwise, <see langword="False"/>.
    ''' </param>
    Friend Sub ApplyGrayTheme(value As Boolean)
        Me.grayTheme = value
        Me.ItemHighlightColor = If(value, Appearance.ThemePalette.Selection, SystemColors.Highlight)
        Me.ItemNotFocusedHighlighColor = If(value, Appearance.ThemePalette.InactiveSelection, SystemColors.Control)
        If Me.IsHandleCreated Then Me.ApplyHeaderTheme()
        Appearance.NativePainting.RefreshFrame(Me)
        Me.Invalidate(True)
    End Sub

    ''' <inheritdoc/>
    Protected Overrides Sub WndProc(ByRef message As Message)
        MyBase.WndProc(message)
        If Me.grayTheme AndAlso message.Msg = Appearance.NativePainting.NonClientPaintMessage Then
            Appearance.NativePainting.DrawFrame(message.HWnd, Me.BorderStyle)
        End If
    End Sub

    ''' <inheritdoc/>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Me.grayTheme Then Me.ApplyHeaderTheme()
    End Sub

    ''' <inheritdoc/>
    Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
        Me.headerPainter?.ReleaseHandle()
        Me.headerPainter = Nothing
        Me.headerWindow = IntPtr.Zero
        MyBase.OnHandleDestroyed(e)
    End Sub

    ''' <inheritdoc/>
    Protected Overrides Sub OnColumnWidthChanged(e As ColumnWidthChangedEventArgs)
        MyBase.OnColumnWidthChanged(e)
        Me.headerPainter?.Refresh()
    End Sub

    ''' <summary>Styles the native header, including the empty space after its columns.</summary>
    Private Sub ApplyHeaderTheme()
        If Me.headerPainter IsNot Nothing Then
            Me.headerPainter.ReleaseHandle()
            Me.headerPainter = Nothing
        End If

        Dim scrollTheme As String = If(Me.grayTheme AndAlso Appearance.ThemePalette.IsDark, "DarkMode_Explorer", Nothing)
        Appearance.NativePainting.SetWindowTheme(Me.Handle, scrollTheme, Nothing)
        Const GetHeader As Integer = &H101F
        Me.headerWindow = Appearance.NativePainting.SendMessage(Me.Handle, GetHeader, IntPtr.Zero, IntPtr.Zero)
        If Me.headerWindow = IntPtr.Zero Then Return
        If Me.grayTheme Then
            Me.headerPainter = New Appearance.PaintedChild(Me.headerWindow, AddressOf Me.PaintHeader)
        Else
            Appearance.NativePainting.InvalidateRect(Me.headerWindow, IntPtr.Zero, True)
        End If
    End Sub

    ''' <summary>Draws header cells using their native rectangles so resize and reorder remain aligned.</summary>
    '''
    ''' <param name="graphics">
    ''' The <see cref="Graphics"/> to use.
    ''' </param>
    Private Sub PaintHeader(graphics As Graphics)
        Const GetItemRectangle As Integer = &H1207
        Dim headerBounds As Rectangle = Appearance.NativePainting.ClientBounds(Me.headerWindow)
        Using background As New SolidBrush(Appearance.ThemePalette.Raised), divider As New Pen(Appearance.ThemePalette.Border)
            graphics.FillRectangle(background, headerBounds)
            If headerBounds.Height > 0 Then
                graphics.DrawLine(divider, headerBounds.Left, headerBounds.Bottom - 1, headerBounds.Right, headerBounds.Bottom - 1)
            End If
            For index As Integer = 0 To Me.Columns.Count - 1
                Dim native As Appearance.NativePainting.NativeBounds
                If Appearance.NativePainting.ReadBounds(Me.headerWindow, GetItemRectangle, New IntPtr(index), native) = IntPtr.Zero Then Continue For
                Dim bounds As Rectangle = native.ToRectangle()
                If bounds.Width <= 1 OrElse Not bounds.IntersectsWith(headerBounds) Then Continue For
                graphics.DrawLine(divider, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom - 1)
                Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or
                    TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix Or TextFormatFlags.PreserveGraphicsClipping Or TextFormatFlags.PreserveGraphicsTranslateTransform
                Select Case Me.Columns(index).TextAlign
                    Case HorizontalAlignment.Right : flags = flags Or TextFormatFlags.Right
                    Case HorizontalAlignment.Center : flags = flags Or TextFormatFlags.HorizontalCenter
                End Select
                TextRenderer.DrawText(graphics, Me.Columns(index).Text, Me.Font, Rectangle.Inflate(bounds, -3, 0),
                                      Appearance.ThemePalette.Text, flags)
            Next
        End Using
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the <see cref="ListView_Elektro"/> class.
    ''' </summary>
    Public Sub New()

        Me.Name = "ListView_Elektro"
        Me.DoubleBuffered = True
        Me.UseDefaultGridLines = True

        ' Set Listview OwnerDraw to True, so we can draw the progressbar inside.
        If Me.Enable_ProgressBar Then Me.OwnerDraw = True

        Me.GridLines = True
        Me.FullRowSelect = True
        Me.MultiSelect = True
        Me.View = View.Details

    End Sub

#Region " Properties "

    ''' <summary>
    ''' Enable/Disable any flickering effect on the ListView.
    ''' </summary>
    Protected Overrides ReadOnly Property CreateParams() As CreateParams
        Get
            If _Disable_Flickering Then
                Dim cp As CreateParams = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or &H2000000
                Return cp
            Else
                Return MyBase.CreateParams
            End If
        End Get
    End Property

    ''' <summary>
    ''' Set the Double Buffer.
    ''' </summary>
    Public Property Double_Buffer() As Boolean
        Get
            Return Me.DoubleBuffered
        End Get
        Set(ByVal Value As Boolean)
            Me.DoubleBuffered = Value
        End Set
    End Property

    ''' <summary>
    ''' Enable/Disable the flickering effects on this ListView.
    ''' 
    ''' This property turns off any Flicker effect on the ListView
    ''' ...but also reduces the performance (speed) of the ListView about 30% slower.
    ''' This don't affect to the performance of the application itself, only to the performance of this control.
    ''' </summary>
    Public Property Disable_Flickering() As Boolean
        Get
            Return _Disable_Flickering
        End Get
        Set(ByVal Value As Boolean)
            Me._Disable_Flickering = Value
        End Set
    End Property

    ''' <summary>
    ''' Changes the gridline color.
    ''' </summary>
    Public Property GridLineColor() As Color
        Get
            Return _gridLineColor
        End Get
        Set(ByVal value As Color)
            If value <> _gridLineColor Then
                _gridLineColor = value
                If Me.DrawCustomGridLines Then
                    Me.Invalidate()
                End If
            End If
        End Set
    End Property

    ''' <summary>
    ''' Changes the color when item is highlighted.
    ''' </summary>
    Public Property ItemHighlightColor() As Color
        Get
            Return _itemHighlightColor
        End Get
        Set(ByVal value As Color)
            If value <> _itemHighlightColor Then
                _itemHighlightColor = value
                Me.Invalidate()
            End If
        End Set
    End Property

    ''' <summary>
    ''' Changes the color when the item is not focused.
    ''' </summary>
    Public Property ItemNotFocusedHighlighColor() As Color
        Get
            Return _itemNotFocusedHighlighColor
        End Get
        Set(ByVal value As Color)
            If value <> _itemNotFocusedHighlighColor Then
                _itemNotFocusedHighlighColor = value
                Me.Invalidate()
            End If
        End Set
    End Property

    Private ReadOnly Property DrawCustomGridLines() As Boolean
        Get
            Return (_gridLines And Not _useDefaultGridLines)
        End Get
    End Property

    ''' <summary></summary>
    Public Shadows Property GridLines() As Boolean
        Get
            Return _gridLines
        End Get
        Set(ByVal value As Boolean)
            If _gridLines = value Then Return
            _gridLines = value
            MyBase.GridLines = value AndAlso _useDefaultGridLines
            Me.Invalidate()
        End Set
    End Property

    ''' <summary>
    ''' use the default gridlines.
    ''' </summary>
    Public Property UseDefaultGridLines() As Boolean
        Get
            Return _useDefaultGridLines
        End Get
        Set(ByVal value As Boolean)
            If _useDefaultGridLines <> value Then
                _useDefaultGridLines = value
            End If
            MyBase.GridLines = value AndAlso _gridLines
            MyBase.OwnerDraw = Not value OrElse _enable_progressbar OrElse Me.FileNamesOnly
        End Set
    End Property
#End Region

#Region " Procedures "

    ''' <summary>Adds an Item to the ListView, to monitor when an Item is added to the ListView.</summary>
    ''' <param name="Item">The item.</param>
    ''' <returns>The row inserted into the list.</returns>
    ''' <exception cref="ArgumentNullException">The supplied item is null.</exception>
    ''' <exception cref="ArgumentException">The item already belongs to a list.</exception>
    Public Function AddItem(ByVal Item As ListViewItem) As ListViewItem
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Item)
#Else
        If Item Is Nothing Then
            Throw New ArgumentNullException(NameOf(Item))
        End If
#End If
        If Item.ListView IsNot Nothing Then
            Throw New ArgumentException("The item already belongs to a ListView. Remove it first.", NameOf(Item))
        End If
        Me.Items.Add(Item)
        RaiseEvent ItemAdded(Me, New ItemAddedEventArgs With {.Item = Item})
        Return Item
    End Function
    ''' <summary>Adds a row and notifies item observers.</summary>
    ''' <param name="Text">Text displayed in the first column.</param>
    ''' <returns>The row inserted into the list.</returns>
    Public Function AddItem(ByVal Text As String) As ListViewItem
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Text)
#Else
        If Text Is Nothing Then
            Throw New ArgumentNullException(NameOf(Text))
        End If
#End If
        Dim NewItem As New ListViewItem(Text)
        Me.Items.Add(NewItem)
        RaiseEvent ItemAdded(Me, New ItemAddedEventArgs With {.Item = NewItem})
        Return NewItem
    End Function

    ''' <summary>
    ''' Removes an Item from the ListView
    ''' to monitor when an Item is removed from the ListView.
    ''' </summary>
    '''
    ''' <param name="Item">
    ''' The item.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    ''' <exception cref="ArgumentException">The item does not belong to this list.</exception>
    Public Sub RemoveItem(ByVal Item As ListViewItem)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Item)
#Else
        If Item Is Nothing Then
            Throw New ArgumentNullException(NameOf(Item))
        End If
#End If
        ' Removing a foreign item would otherwise record a bogus Undo action that re-adds an item that never was in the list.
        If Item.ListView IsNot Me Then
            Throw New ArgumentException("The item does not belong to this ListView.", NameOf(Item))
        End If
        Me.Items.Remove(Item)
        RaiseEvent ItemRemoved(Me, New ItemRemovedEventArgs With {.Item = Item})
    End Sub

    ''' <summary>
    ''' Removes an Item from the ListView at given Index
    ''' to monitor when an Item is removed from the ListView.
    ''' </summary>
    '''
    ''' <param name="Index">
    ''' The index.
    ''' </param>
    Public Sub RemoveItem_At(ByVal Index As Integer)
        RemoveItem(Me.Items.Item(Index))
    End Sub

    ''' <summary>
    ''' Removes an Item from the ListView at given Index
    ''' to monitor when an Item is removed from the ListView.
    ''' </summary>
    '''
    ''' <param name="Indexes">
    ''' The indexes.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    ''' <exception cref="ArgumentOutOfRangeException">An index is outside the item collection.</exception>
    Public Sub RemoveItems_At(ByVal Indexes As Integer())
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Indexes)
#Else
        If Indexes Is Nothing Then
            Throw New ArgumentNullException(NameOf(Indexes))
        End If
#End If
        ' Work on a sorted copy (descending), so the caller's array is not modified and indexes stay valid while removing.
        Dim sortedIndexes As Integer() = DirectCast(Indexes.Clone(), Integer())
        Array.Sort(sortedIndexes)
        Array.Reverse(sortedIndexes)
        For Each Index As Integer In sortedIndexes
            If Index < 0 OrElse Index >= Me.Items.Count Then
                Throw New ArgumentOutOfRangeException(NameOf(Indexes), Index, "Index out of range.")
            End If
        Next
        For Each Index As Integer In sortedIndexes
            Me.RemoveItem(Me.Items.Item(Index))
        Next
    End Sub

    ''' <summary>
    ''' Adds a range of Items to the ListView,
    ''' to monitor when an Item is added to the ListView.
    ''' </summary>
    '''
    ''' <param name="Items">
    ''' The items.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    Public Sub AddItems(ByVal Items As ListViewItem())
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Items)
#Else
        If Items Is Nothing Then
            Throw New ArgumentNullException(NameOf(Items))
        End If
#End If
        For Each item As ListViewItem In Items
            Me.AddItem(item)
        Next
    End Sub
    ''' <summary>Adds the supplied rows through the monitored insertion path.</summary>
    ''' <param name="Items">Rows to process.</param>
    Public Sub AddItems(ByVal Items As ListViewItemCollection)
        For Each item As ListViewItem In ListView_Elektro.Snapshot(Items)
            Me.AddItem(item)
        Next
    End Sub

    ''' <summary>
    ''' Removes a range of Items from the ListView
    ''' to monitor when an Item is removed from the ListView.
    ''' </summary>
    '''
    ''' <param name="Items">
    ''' The items.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    Public Sub RemoveItems(ByVal Items As ListViewItem())
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Items)
#Else
        If Items Is Nothing Then
            Throw New ArgumentNullException(NameOf(Items))
        End If
#End If
        For Each item As ListViewItem In DirectCast(Items.Clone(), ListViewItem())
            Me.RemoveItem(item)
        Next
    End Sub
    ''' <summary>Removes the supplied rows through the monitored removal path.</summary>
    ''' <param name="Items">Rows to process.</param>
    Public Sub RemoveItems(ByVal Items As ListViewItemCollection)
        ' A snapshot is required: the collection can be this ListView's own Items, which shrinks while removing.
        For Each item As ListViewItem In ListView_Elektro.Snapshot(Items)
            Me.RemoveItem(item)
        Next
    End Sub
    ''' <summary>Removes the supplied rows through the monitored removal path.</summary>
    ''' <param name="Items">Rows to process.</param>
    Public Sub RemoveItems(ByVal Items As SelectedListViewItemCollection)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(Items)
#Else
        If Items Is Nothing Then
            Throw New ArgumentNullException(NameOf(Items))
        End If
#End If
        Dim snapshot(Items.Count - 1) As ListViewItem
        Items.CopyTo(snapshot, 0)
        For Each item As ListViewItem In snapshot
            Me.RemoveItem(item)
        Next
    End Sub

    ''' <summary>
    ''' Copies the items of a collection into a new array.
    ''' </summary>
    ''' <param name="items">The collection.</param>
    ''' <returns>A new array with the items.</returns>
    '''
    ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
    Private Shared Function Snapshot(items As ListViewItemCollection) As ListViewItem()
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(items)
#Else
        If items Is Nothing Then
            Throw New ArgumentNullException(NameOf(items))
        End If
#End If
        Dim result(items.Count - 1) As ListViewItem
        items.CopyTo(result, 0)
        Return result
    End Function

    ''' <summary>Raises column header drawing for the current list view.</summary>
    ''' <param name="e">Event data supplied by the control.</param>
    Protected Overrides Sub OnDrawColumnHeader(ByVal e As System.Windows.Forms.DrawListViewColumnHeaderEventArgs)
        e.DrawDefault = True
        MyBase.OnDrawColumnHeader(e)
    End Sub

    ''' <summary>Updates list rendering when keyboard focus leaves the control.</summary>
    ''' <param name="e">Event data supplied by the control.</param>
    Protected Overrides Sub OnLostFocus(ByVal e As System.EventArgs)
        For Each selectedIndex As Integer In MyBase.SelectedIndices
            MyBase.RedrawItems(selectedIndex, selectedIndex, False)
        Next
        MyBase.OnLostFocus(e)
    End Sub

    ''' <summary>Draws the current row cell using the active list rendering settings.</summary>
    ''' <param name="e">Event data supplied by the control.</param>
    Protected Overrides Sub OnDrawSubItem(ByVal e As System.Windows.Forms.DrawListViewSubItemEventArgs)

        Dim drawAsDefault As Boolean = False
        Dim highlightBounds As Rectangle = Nothing
        Dim highlightBrush As SolidBrush = Nothing

        'FIRST DETERMINE THE COLOR
        If e.Item.Selected Then
            If MyBase.Focused Then
                highlightBrush = New SolidBrush(_itemHighlightColor)
            ElseIf HideSelection Then
                drawAsDefault = True
            Else
                highlightBrush = New SolidBrush(_itemNotFocusedHighlighColor)
            End If
        Else
            drawAsDefault = True
        End If

        Try

        If drawAsDefault Then
            e.DrawBackground()
        Else
            'NEXT DETERMINE THE BOUNDS IN WHICH TO DRAW THE BACKGROUND
            If FullRowSelect Then
                highlightBounds = e.Bounds
            Else
                highlightBounds = e.Item.GetBounds(ItemBoundsPortion.Label)
            End If

            'ONLY DRAW HIGHLIGHT IN 1 OF 2 CASES
            'CASE 1 - FULL ROW SELECT (AND DRAWING ANY ITEM)
            'CASE 2 - NOT FULL ROW SELECT (AND DRAWING 1ST ITEM)
            If FullRowSelect Then
                e.Graphics.FillRectangle(highlightBrush, highlightBounds)
            ElseIf e.ColumnIndex = 0 Then
                e.Graphics.FillRectangle(highlightBrush, highlightBounds)
            Else
                e.DrawBackground()
            End If
        End If

        If Me.FileNamesOnly AndAlso e.ColumnIndex = 1 Then
            Dim bounds As Rectangle = Rectangle.Inflate(e.Bounds, -3, 0)
            Dim ink As Color = If(e.Item.UseItemStyleForSubItems, e.Item.ForeColor, e.SubItem.ForeColor)
            TextRenderer.DrawText(e.Graphics, Core.DisplayFormatter.GetQueueSourceText(e.SubItem.Text, True), e.SubItem.Font, bounds, ink,
                                  TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or
                                  TextFormatFlags.NoPrefix Or TextFormatFlags.EndEllipsis)
        Else
            e.DrawText()
        End If

        If Me.DrawCustomGridLines Then
            Using gridPen As New Pen(_gridLineColor)
                e.Graphics.DrawRectangle(gridPen, e.Bounds)
            End Using
        End If


        If Me.grayTheme Then
            If Me.Focused AndAlso e.Item.Focused AndAlso e.Item.Selected Then
                Dim focusBounds As Rectangle = If(Me.FullRowSelect, e.Item.GetBounds(ItemBoundsPortion.Entire),
                                                 e.Item.GetBounds(ItemBoundsPortion.Label))
                Appearance.ThemePalette.Outline(e.Graphics, focusBounds, Appearance.ThemePalette.Border)
            End If
        ElseIf FullRowSelect Then
            e.DrawFocusRectangle(e.Item.GetBounds(ItemBoundsPortion.Entire))
        Else
            e.DrawFocusRectangle(e.Item.GetBounds(ItemBoundsPortion.Label))
        End If

        Finally
            ' GDI objects are disposed on every paint; previously they leaked until finalization.
            If highlightBrush IsNot Nothing Then
                highlightBrush.Dispose()
            End If
        End Try

        MyBase.OnDrawSubItem(e)

    End Sub

#End Region

#Region " ProgressBar Properties "

    ''' <summary>
    ''' Enables the drawing of a ProgressBar
    ''' This property should be "True" to use any of the ProgressBar properties.
    ''' </summary>
    Public Property Enable_ProgressBar As Boolean
        Get
            Return _enable_progressbar
        End Get
        Set(ByVal value As Boolean)
            _enable_progressbar = value
            Me.OwnerDraw = value OrElse Not _useDefaultGridLines OrElse Me.FileNamesOnly
        End Set
    End Property

    ''' <summary>
    ''' The column index to draw the ProgressBar
    ''' </summary>
    Public Property Progressbar_Column As Integer
        Get
            Return _progressbar_column
        End Get
        Set(ByVal value As Integer)
            _progressbar_column = value
        End Set
    End Property

    ''' <summary>
    ''' The ProgressBar progress percentage
    ''' </summary>
    Public Property Percent As Double
        Get
            Return _percent
        End Get
        Set(ByVal value As Double)
            _percent = value
        End Set
    End Property

    ''' <summary>
    ''' The decimal factor which should be displayed for the ProgressBar progress percentage
    ''' </summary>
    Public Property Percent_Decimal As Short
        Get
            Return _percent_decimal
        End Get
        Set(ByVal value As Short)
            _percent_decimal = value
        End Set
    End Property

    ''' <summary>
    ''' The Font to be used as the ProgressBar Percent text
    ''' </summary>
    Public Property Percent_Font As Font
        Get
            Return _percent_font
        End Get
        Set(ByVal value As Font)
            _percent_font = value
        End Set
    End Property

    ''' <summary>
    ''' The additional text to add to the ProgressBar Percent value
    ''' </summary>
    Public Property Percent_Text As String
        Get
            Return _percent_text
        End Get
        Set(ByVal value As String)
            _percent_text = value
        End Set
    End Property

    ''' <summary>
    ''' The ForeColor of the ProgressBar Percent Text
    ''' </summary>
    Public Property Percent_Forecolor As Color
        Get
            Return _percent_forecolor.Color
        End Get
        Set(ByVal value As Color)
            _percent_forecolor = New SolidBrush(value)
        End Set
    End Property

    ''' <summary>
    ''' The text allignment to use for the ProgressBar
    ''' </summary>
    Public Property Percent_Text_Allignment As StringAlignment
        Get
            Return _percent_stringformat.Alignment
        End Get
        Set(ByVal value As StringAlignment)
            _percent_stringformat.Alignment = value
        End Set
    End Property

    ''' <summary>
    ''' The ProgressBar BackColor
    ''' </summary>
    Public Property ProgressBar_BackColor As Color
        Get
            Return _progressBar_backcolor.Color
        End Get
        Set(ByVal value As Color)
            _progressBar_backcolor = New SolidBrush(value)
        End Set
    End Property

    ''' <summary>
    ''' The ProgressBar BorderColor
    ''' </summary>
    Public Property ProgressBar_BorderColor As Color
        Get
            Return _progressBar_bordercolor.Color
        End Get
        Set(ByVal value As Color)
            _progressBar_bordercolor = New Pen(value)
        End Set
    End Property

    ''' <summary>
    ''' The First ProgressBar Gradient color
    ''' </summary>
    Public Property ProgressBar_FillColor1 As Color
        Get
            Return _progressBar_fillcolor1
        End Get
        Set(ByVal value As Color)
            _progressBar_fillcolor1 = value
        End Set
    End Property

    ''' <summary>
    ''' The Last ProgressBar Gradient color
    ''' </summary>
    Public Property ProgressBar_FillColor2 As Color
        Get
            Return _progressBar_fillcolor2
        End Get
        Set(ByVal value As Color)
            _progressBar_fillcolor2 = value
        End Set
    End Property

#End Region

#Region " ProgressBar EventHandlers "

    ' ListView [DrawColumnHeader]
    ''' <summary>Handles owner drawing of a list column header.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Public Sub Me_DrawColumnHeader(ByVal sender As Object, ByVal e As DrawListViewColumnHeaderEventArgs) _
    Handles Me.DrawColumnHeader

        e.DrawDefault = True ' Draw default ColumnHeader.

    End Sub

    ' ListView [DrawItem]
    ''' <summary>Handles owner drawing for a list row.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Public Sub Me_DrawItem(ByVal sender As Object, ByVal e As DrawListViewItemEventArgs) _
    Handles Me.DrawItem

        e.DrawDefault = False ' Draw default main item.

    End Sub

    ' ListView [DrawSubItem]
    ''' <summary>Handles owner drawing of a detail cell.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Public Sub Me_DrawSubItem(ByVal sender As Object, ByVal e As DrawListViewSubItemEventArgs) _
    Handles Me.DrawSubItem

        If Not Enable_ProgressBar OrElse Progressbar_Column = Nothing Then
            Exit Sub
        End If

        ' Item is highlighted.
        ' If (e.ItemState And ListViewItemStates.Selected) <> 0 Then
        '     e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds)
        ' End If

        ' Draw the progressbar.
        If e.ColumnIndex = Progressbar_Column Then

            ' Background color of the progressbar.
            e.Graphics.FillRectangle(_progressBar_backcolor, e.Bounds)

            ' Gradient to fill the progressbar.
            Using brGradient As New System.Drawing.Drawing2D.LinearGradientBrush(New Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height), _
                                                                                 ProgressBar_FillColor1, ProgressBar_FillColor2, 270, True)
                ' Draw the actual progressbar.
                e.Graphics.FillRectangle(brGradient, _
                                         e.Bounds.X + 1, e.Bounds.Y + 2, _
                                         CInt(((Percent) / 100) * (e.Bounds.Width - 2)), e.Bounds.Height - 3)
            End Using

            ' Draw the percentage number and percent sign.
            e.Graphics.DrawString($"{Percent.ToString($"n{Percent_Decimal}")}{Percent_Text}", _
                                  Percent_Font, _percent_forecolor, _
                                  CSng(e.Bounds.X + (e.Bounds.Width / 2)), e.Bounds.Y + 3, _
                                  _percent_stringformat)

            ' Draw a light gray rectangle/border around the progressbar.
            e.Graphics.DrawRectangle(_progressBar_bordercolor, _
                                     e.Bounds.X, e.Bounds.Y + 1, _
                                     e.Bounds.Width - 1, e.Bounds.Height - 2)
        Else

            ' e.DrawDefault = True

        End If

    End Sub

#End Region

#Region " Undo/Redo Manager "

    ''' <summary>
    ''' Enable or disble the Undo/Redo monitoring.
    ''' </summary>
    Public Property Enable_UndoRedo_Manager As Boolean = False

    ' Stacks to store Undo/Redo actions.
    ''' <summary></summary>
    Public Undostack As New Stack(Of ListView_Action)
    ''' <summary></summary>
    Public Redostack As New Stack(Of ListView_Action)

    ' Flags to check if it is doing a Undo/Redo operation.
    Private IsDoingUndo As Boolean = False
    Private IsDoingRedo As Boolean = False

    ' Delegate to Add an Item for Undo/Redo operations.
    Private Delegate Sub AddDelegate(item As ListViewItem)

    ' Delegate to Remove an Item for Undo/Redo operations.
    Private Delegate Sub RemoveDelegate(item As ListViewItem)

    ' The Undo/Redo action.
    Private action As ListView_Action = Nothing

    ' The operation.
    ''' <summary></summary>
    Public Enum Operation As Short
        Undo = 0
        Redo = 1
    End Enum

    ' The method for the Undo/Redo operation.
    ''' <summary></summary>
    Public Enum Method As Short
        Add = 0
        Remove = 1
    End Enum

    ''' <summary>
    ''' Creates a Undo/Redo Action.
    ''' </summary>
    Class ListView_Action

        ''' <summary>
        ''' Names the Undo/Redo Action.
        ''' </summary>
        Property Name As String

        ''' <summary>
        ''' Points to a method to excecute.
        ''' </summary>
        Property Operation As [Delegate]

        ''' <summary>
        ''' Method of the Undo/Redo operation.
        ''' </summary>
        Property Method As Method

        ''' <summary>
        ''' Data Array for the method to excecute.
        ''' </summary>
        Property Data As ListViewItem

    End Class

    ''' <summary>
    ''' This event is raised after an Undo/Redo action is performed.
    ''' </summary>
    Public Event UndoRedo_IsPerformed As EventHandler(Of UndoneRedoneEventArgs)
    ''' <summary></summary>
    Public Class UndoneRedoneEventArgs : Inherits EventArgs
        Property Operation As Operation
        Property Method As Method
        Property Item As ListViewItem
        Property UndoStack As Stack(Of ListView_Action)
        Property RedoStack As Stack(Of ListView_Action)
    End Class

    ''' <summary>
    ''' This event is raised when Undo/Redo Stack size changed.
    ''' </summary>
    Public Event UndoRedo_StackSizeChanged As EventHandler(Of StackSizeChangedEventArgs)
    ''' <summary></summary>
    Public Class StackSizeChangedEventArgs : Inherits EventArgs
        Property UndoStack As Stack(Of ListView_Action)
        Property RedoStack As Stack(Of ListView_Action)
        Property UndoStackIsEmpty As Boolean
        Property RedoStackIsEmpty As Boolean
    End Class

    ''' <summary>
    ''' Undo the last action.
    ''' </summary>
    Public Sub Undo()

        If Me.Undostack.Count = 0 Then Exit Sub ' Nothing to Undo.

        Me.IsDoingUndo = True
        Me.action = Me.Undostack.Pop ' Get the Action from the Stack and remove it.
        Me.action.Operation.DynamicInvoke(Me.action.Data) ' Invoke the undo Action.
        Me.IsDoingUndo = False

        Raise_UndoRedo_IsPerformed(Operation.Undo, Me.action.Method, Me.action.Data)

    End Sub

    ''' <summary>
    ''' Redo the last action.
    ''' </summary>
    Public Sub Redo()

        If Me.Redostack.Count = 0 Then Exit Sub ' Nothing to Redo.

        Me.IsDoingRedo = True
        Me.action = Me.Redostack.Pop() ' Get the Action from the Stack and remove it.
        Me.action.Operation.DynamicInvoke(Me.action.Data) ' Invoke the redo Action.
        Me.IsDoingRedo = False

        Raise_UndoRedo_IsPerformed(Operation.Redo, Me.action.Method, Me.action.Data)

    End Sub

    ''' <summary>
    ''' Clears the Undo and Redo history (for example, after the items were cleared or sent).
    ''' </summary>
    Public Sub ClearUndoRedoHistory()
        Me.Undostack.Clear()
        Me.Redostack.Clear()
        Me.Raise_UndoRedo_StackSizeChanged()
    End Sub

    ''' <summary>
    ''' Removes all the items and clears the Undo/Redo history, because the history would reference removed items.
    ''' </summary>
    Public Sub ClearItems()
        Me.Items.Clear()
        Me.ClearUndoRedoHistory()
    End Sub

    ' Reverses an Undo/Redo action
    ''' <summary>Builds the inverse operation for an item addition or removal.</summary>
    ''' <param name="e">History entry to invert.</param>
    ''' <returns>The action that reverses the recorded change.</returns>
    Private Function GetReverseAction(ByVal e As UndoneRedoneEventArgs) As ListView_Action

        Me.action = New ListView_Action

        Me.action.Name = e.Item.Text
        Me.action.Data = e.Item

        Me.action.Operation = If(e.Method = Method.Add, _
                        DirectCast(New RemoveDelegate(AddressOf Me.RemoveItem), [Delegate]), _
                        DirectCast(New AddDelegate(AddressOf Me.AddItem), [Delegate]))

        Me.action.Method = If(e.Method = Method.Add, _
                     Method.Remove, _
                     Method.Add)

        Return Me.action

    End Function

    ' Raises the "UndoRedo_IsPerformed" Event
    ''' <summary>Notifies listeners that an undo or redo action completed.</summary>
    ''' <param name="Operation">History operation that completed.</param>
    ''' <param name="Method">Type of list change that was replayed.</param>
    ''' <param name="Item">Row affected by the operation.</param>
    Private Sub Raise_UndoRedo_IsPerformed(ByVal Operation As Operation, _
                                           ByVal Method As Method, _
                                           ByVal Item As ListViewItem)

        RaiseEvent UndoRedo_IsPerformed(Me, New UndoneRedoneEventArgs _
                   With {.Item = Item, _
                         .Method = Method, _
                         .Operation = Operation, _
                         .UndoStack = Me.Undostack, _
                         .RedoStack = Me.Redostack})

        Raise_UndoRedo_StackSizeChanged()

    End Sub

    ' Raises the "UndoRedo_StackSizeChanged" Event
    ''' <summary>Publishes the current availability of undo and redo operations.</summary>
    Private Sub Raise_UndoRedo_StackSizeChanged()

        RaiseEvent UndoRedo_StackSizeChanged(Me, New StackSizeChangedEventArgs _
                   With {.UndoStack = Me.Undostack, _
                         .RedoStack = Me.Redostack, _
                         .UndoStackIsEmpty = Me.Undostack.Count = 0, _
                         .RedoStackIsEmpty = Me.Redostack.Count = 0})

    End Sub

    ' This handles when an Undo or Redo operation is performed.
    ''' <summary>Updates history after replaying an item change.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Private Sub UndoneRedone(ByVal sender As Object, ByVal e As UndoneRedoneEventArgs) _
    Handles Me.UndoRedo_IsPerformed

        Select Case e.Operation

            Case Operation.Undo
                ' Create a Redo Action for the undone action.
                Me.Redostack.Push(GetReverseAction(e))

            Case Operation.Redo
                ' Create a Undo Action for the redone action.
                Me.Undostack.Push(GetReverseAction(e))

        End Select

    End Sub

    ' Monitors when an Item is added to create an Undo Operation.
    ''' <summary>Records the inverse action for an inserted row when history is enabled.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Private Sub OnItemAdded(sender As Object, e As ItemAddedEventArgs) _
    Handles Me.ItemAdded

        If Me.Enable_UndoRedo_Manager _
            AndAlso (Not Me.IsDoingUndo And Not Me.IsDoingRedo) Then

            Me.Redostack.Clear()

            ' // Crate an Undo Action
            Me.action = New ListView_Action
            Me.action.Name = e.Item.Text
            Me.action.Operation = New RemoveDelegate(AddressOf Me.RemoveItem)
            Me.action.Data = e.Item
            Me.action.Method = Method.Remove

            Me.Undostack.Push(action)

            Raise_UndoRedo_StackSizeChanged()

        End If

    End Sub

    ' Monitors when an Item is removed to create an Undo Operation.
    ''' <summary>Records the inverse action for a removed row when history is enabled.</summary>
    ''' <param name="sender">Object that raised the event.</param>
    ''' <param name="e">Event data supplied by the control.</param>
    Private Sub OnItemRemoved(sender As Object, e As ItemRemovedEventArgs) _
    Handles Me.ItemRemoved

        If Me.Enable_UndoRedo_Manager _
            AndAlso (Not Me.IsDoingUndo And Not Me.IsDoingRedo) Then

            Me.Redostack.Clear()

            ' // Crate an Undo Action
            Me.action = New ListView_Action
            Me.action.Name = e.Item.Text
            Me.action.Operation = New AddDelegate(AddressOf Me.AddItem)
            Me.action.Data = e.Item
            Me.action.Method = Method.Add

            Me.Undostack.Push(action)

            Raise_UndoRedo_StackSizeChanged()

        End If

    End Sub

#End Region

End Class