Option Explicit On
Option Strict On
Option Infer Off

Imports System.Windows.Forms
Imports System.Collections.Generic
Imports Xunit
Imports Winamp_Song_Sender

Namespace Global.WinampSongSender.Tests.UserControls

    ''' <summary>
    ''' Tests for <see cref="ListView_Elektro"/> and its Undo/Redo manager.
    ''' </summary>
    Public NotInheritable Class ListViewElektroTests

        ''' <summary>Verifies insertion raises the item event.</summary>
        <Fact>
        Public Sub AddItem_AddsAndRaisesItemAdded()
            Using lv As New ListView_Elektro()
                Dim raised As Integer = 0
                AddHandler lv.ItemAdded, Sub(s As Object, e As ListView_Elektro.ItemAddedEventArgs) raised += 1
                lv.AddItem(New ListViewItem("1"))
                lv.AddItem("2")
                Assert.Equal(2, lv.Items.Count)
                Assert.Equal(2, raised)
            End Using
        End Sub

        ''' <summary>Checks that undo removes an addition and redo restores it.</summary>
        <Fact>
        Public Sub UndoAfterAdd_RemovesItem_AndRedoRestoresIt()
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                Dim item As ListViewItem = lv.AddItem(New ListViewItem("1"))
                lv.Undo()
                Assert.Equal(0, lv.Items.Count)
                Assert.Equal(1, lv.Redostack.Count)
                lv.Redo()
                Assert.Equal(1, lv.Items.Count)
                Assert.Same(item, lv.Items(0))
                Assert.Equal(1, lv.Undostack.Count)
                Assert.Equal(0, lv.Redostack.Count)
            End Using
        End Sub

        ''' <summary>Checks that undoing removal restores the item and signals completion.</summary>
        <Fact>
        Public Sub UndoAfterRemove_RestoresItem_AndRaisesPerformedEvent()
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                Dim item As ListViewItem = lv.AddItem(New ListViewItem("1"))
                lv.RemoveItem(item)
                Dim performed As ListView_Elektro.UndoneRedoneEventArgs = Nothing
                AddHandler lv.UndoRedo_IsPerformed, Sub(s As Object, e As ListView_Elektro.UndoneRedoneEventArgs) performed = e
                lv.Undo()
                Assert.Equal(1, lv.Items.Count)
                Assert.NotNull(performed)
                Assert.Equal(ListView_Elektro.Operation.Undo, performed.Operation)
                Assert.Equal(ListView_Elektro.Method.Add, performed.Method)
                Assert.Same(item, performed.Item)
            End Using
        End Sub

        ''' <summary>Verifies undo is harmless with an empty history.</summary>
        <Fact>
        Public Sub Undo_WithEmptyStack_DoesNothing()
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                lv.Undo()
                lv.Redo()
                Assert.Equal(0, lv.Items.Count)
            End Using
        End Sub

        ''' <summary>Checks that a new edit invalidates the redo branch.</summary>
        <Fact>
        Public Sub NewAction_ClearsRedoStack()
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                lv.AddItem(New ListViewItem("1"))
                lv.Undo()
                lv.AddItem(New ListViewItem("2"))
                Assert.Equal(0, lv.Redostack.Count)
            End Using
        End Sub

        ''' <summary>Checks that disabled history records no changes.</summary>
        <Fact>
        Public Sub UndoRedoManagerDisabled_RecordsNothing()
            Using lv As New ListView_Elektro()
                Dim item As ListViewItem = lv.AddItem(New ListViewItem("1"))
                lv.RemoveItem(item)
                Assert.Equal(0, lv.Undostack.Count)
            End Using
        End Sub

        ''' <summary>Verifies both stack emptiness flags after edits.</summary>
        <Fact>
        Public Sub StackSizeChanged_ReportsEmptiness()
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                Dim last As ListView_Elektro.StackSizeChangedEventArgs = Nothing
                AddHandler lv.UndoRedo_StackSizeChanged, Sub(s As Object, e As ListView_Elektro.StackSizeChangedEventArgs) last = e
                lv.AddItem(New ListViewItem("1"))
                Assert.False(last.UndoStackIsEmpty)
                Assert.True(last.RedoStackIsEmpty)
                lv.Undo()
                Assert.True(last.UndoStackIsEmpty)
                Assert.False(last.RedoStackIsEmpty)
            End Using
        End Sub

        ''' <summary>Rejects removal of an absent item without recording an undo action.</summary>
        <Fact>
        Public Sub RemoveItem_ItemNotInList_ThrowsAndDoesNotRecordUndo()
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                Dim foreign As New ListViewItem("x")
                Assert.ThrowsAny(Of ArgumentException)(Sub() lv.RemoveItem(foreign))
                Assert.Equal(0, lv.Undostack.Count)
            End Using
        End Sub

        ''' <summary>Rejects removal of an item owned by another list.</summary>
        <Fact>
        Public Sub RemoveItem_ItemOfAnotherList_Throws()
            Using lv1 As New ListView_Elektro(), lv2 As New ListView_Elektro()
                Dim item As ListViewItem = lv2.AddItem(New ListViewItem("x"))
                Assert.ThrowsAny(Of ArgumentException)(Sub() lv1.RemoveItem(item))
                Assert.Equal(1, lv2.Items.Count)
            End Using
        End Sub

        ''' <summary>Rejects a null item before insertion.</summary>
        <Fact>
        Public Sub AddItem_Nothing_ThrowsArgumentNullException()
            Using lv As New ListView_Elektro()
                Assert.Throws(Of ArgumentNullException)(Function() lv.AddItem(CType(Nothing, ListViewItem)))
                Assert.Throws(Of ArgumentNullException)(Function() lv.AddItem(CType(Nothing, String)))
                Assert.Throws(Of ArgumentNullException)(Sub() lv.RemoveItem(Nothing))
            End Using
        End Sub

        ''' <summary>Rejects insertion of an item owned by another list.</summary>
        <Fact>
        Public Sub AddItem_ItemOfAnotherList_Throws()
            Using lv1 As New ListView_Elektro(), lv2 As New ListView_Elektro()
                Dim item As ListViewItem = lv2.AddItem(New ListViewItem("x"))
                Assert.ThrowsAny(Of ArgumentException)(Function() lv1.AddItem(item))
            End Using
        End Sub

        ''' <summary>Removes a live item collection without skipping rows.</summary>
        <Fact>
        Public Sub RemoveItems_OwnItemsCollection_RemovesEverything()
            Using lv As New ListView_Elektro()
                lv.AddItem(New ListViewItem("1"))
                lv.AddItem(New ListViewItem("2"))
                lv.AddItem(New ListViewItem("3"))
                lv.RemoveItems(lv.Items)
                Assert.Equal(0, lv.Items.Count)
            End Using
        End Sub

        ''' <summary>Checks bulk removal from an array.</summary>
        <Fact>
        Public Sub RemoveItems_Array_RemovesEverything()
            Using lv As New ListView_Elektro()
                Dim a As ListViewItem = lv.AddItem(New ListViewItem("1"))
                Dim b As ListViewItem = lv.AddItem(New ListViewItem("2"))
                lv.RemoveItems(New ListViewItem() {a, b})
                Assert.Equal(0, lv.Items.Count)
            End Using
        End Sub

        ''' <summary>Checks indexed removal preserves the caller’s index order.</summary>
        <Fact>
        Public Sub RemoveItemsAt_RemovesRequestedIndexes_WithoutModifyingCallerArray()
            Using lv As New ListView_Elektro()
                lv.AddItem(New ListViewItem("a"))
                lv.AddItem(New ListViewItem("b"))
                lv.AddItem(New ListViewItem("c"))
                Dim indexes As Integer() = {0, 2}
                lv.RemoveItems_At(indexes)
                Assert.Equal(1, lv.Items.Count)
                Assert.Equal("b", lv.Items(0).Text)
                Assert.Equal(Of Integer)(CType(New Integer() {0, 2}, IEnumerable(Of Integer)), indexes)
            End Using
        End Sub

        ''' <summary>Checks invalid indices leave every row intact.</summary>
        <Fact>
        Public Sub RemoveItemsAt_InvalidIndex_ThrowsWithoutRemovingAnything()
            Using lv As New ListView_Elektro()
                lv.AddItem(New ListViewItem("a"))
                lv.AddItem(New ListViewItem("b"))
                Assert.Throws(Of ArgumentOutOfRangeException)(Sub() lv.RemoveItems_At(New Integer() {0, 5}))
                Assert.Equal(2, lv.Items.Count)
            End Using
        End Sub

        ''' <summary>Verifies clearing the list also clears history.</summary>
        <Fact>
        Public Sub ClearItems_ClearsItemsAndUndoHistory()
            ' Undoing an "add" after a plain Items.Clear() referenced an item that was no longer in the list.
            Using lv As New ListView_Elektro() With {.Enable_UndoRedo_Manager = True}
                lv.AddItem(New ListViewItem("a"))
                lv.AddItem(New ListViewItem("b"))
                lv.Undo()
                lv.ClearItems()
                Assert.Equal(0, lv.Items.Count)
                Assert.Equal(0, lv.Undostack.Count)
                Assert.Equal(0, lv.Redostack.Count)
                lv.Undo() ' Must be a no-op.
                Assert.Equal(0, lv.Items.Count)
            End Using
        End Sub

    End Class

End Namespace
