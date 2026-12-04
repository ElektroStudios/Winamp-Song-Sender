Option Explicit On
Option Strict On
Option Infer Off

Imports System.Globalization
Imports System.Threading
Imports System.Windows.Forms
Imports System.Collections.Generic
Imports Xunit
Imports Winamp_Song_Sender.Tools

Namespace Global.WinampSongSender.Tests.Tools

    ''' <summary>
    ''' Tests for <see cref="SortListView"/>.
    ''' </summary>
    Public NotInheritable Class SortListViewTests

        Implements IDisposable

        Private ReadOnly previousCulture As CultureInfo

        ''' <summary>
        ''' Initializes a new instance of the <see cref="SortListViewTests"/> class.
        ''' </summary>
        Public Sub New()
            Me.previousCulture = Thread.CurrentThread.CurrentCulture
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US")
        End Sub

        ''' <summary>Restores the culture used before the sorting tests.</summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Thread.CurrentThread.CurrentCulture = Me.previousCulture
        End Sub

        ''' <summary>Creates a row containing the supplied column values.</summary>
        ''' <param name="texts">Column values in display order.</param>
        ''' <returns>A list item containing the supplied column text.</returns>
        Private Shared Function MakeItem(ParamArray texts As String()) As ListViewItem
            Return New ListViewItem(texts)
        End Function

        ''' <summary>Compares numeric text by magnitude in ascending order.</summary>
        <Fact>
        Public Sub Ascending_NumericStrings_AreComparedNumerically()
            Assert.True(New SortListView(0, SortOrder.Ascending).Compare(MakeItem("9"), MakeItem("10")) < 0)
        End Sub

        ''' <summary>Reverses numeric order for descending comparisons.</summary>
        <Fact>
        Public Sub Descending_NumericStrings_AreReversed()
            Assert.True(New SortListView(0, SortOrder.Descending).Compare(MakeItem("9"), MakeItem("10")) > 0)
        End Sub

        ''' <summary>Checks that digit grouping does not truncate a number.</summary>
        <Fact>
        Public Sub Ascending_NumbersWithThousandsSeparator_AreComparedByFullValue()
            ' Val("1,000") returned 1, so 1,000 was sorted before 2.
            Assert.True(New SortListView(0, SortOrder.Ascending).Compare(MakeItem("1,000"), MakeItem("2")) > 0)
        End Sub

        ''' <summary>Compares absent subitems as empty text.</summary>
        <Fact>
        Public Sub MissingSubItem_IsTreatedAsEmptyText()
            Assert.True(New SortListView(2, SortOrder.Ascending).Compare(MakeItem("1"), MakeItem("1", "a", "b")) < 0)
        End Sub

        ''' <summary>Orders dates chronologically.</summary>
        <Fact>
        Public Sub Dates_AreComparedChronologically()
            Assert.True(New SortListView(0, SortOrder.Ascending).Compare(MakeItem("12/13/2014"), MakeItem("1/1/2015")) < 0)
        End Sub

        ''' <summary>Checks text ordering under the current culture.</summary>
        <Fact>
        Public Sub Text_IsComparedWithCurrentCulture()
            Dim sorter As New SortListView(1, SortOrder.Ascending)
            Assert.True(sorter.Compare(MakeItem("1", "apple"), MakeItem("1", "Banana")) < 0)
            Assert.Equal(0, sorter.Compare(MakeItem("1", "same"), MakeItem("2", "same")))
        End Sub

        ''' <summary>Checks the resulting numeric order across the entire list.</summary>
        <Fact>
        Public Sub Sort_Items_ProducesTotalNumericOrder()
            Dim items As ListViewItem() = {MakeItem("10"), MakeItem("2"), MakeItem("1,000"), MakeItem("1")}
            Array.Sort(items, New SortListView(0, SortOrder.Ascending))
            Dim texts As String() = Array.ConvertAll(items, Function(item As ListViewItem) item.Text)
            Assert.Equal(Of String)(CType(New String() {"1", "2", "10", "1,000"}, IEnumerable(Of String)), texts)

            Array.Sort(items, New SortListView(0, SortOrder.Descending))
            texts = Array.ConvertAll(items, Function(item As ListViewItem) item.Text)
            Assert.Equal(Of String)(CType(New String() {"1,000", "10", "2", "1"}, IEnumerable(Of String)), texts)
        End Sub

        ''' <summary>Rejects negative column indices.</summary>
        <Fact>
        Public Sub Constructor_NegativeColumn_ThrowsArgumentOutOfRangeException()
            Assert.Throws(Of ArgumentOutOfRangeException)(Function() New SortListView(-1, SortOrder.Ascending))
        End Sub

        ''' <summary>Rejects an unspecified sort order.</summary>
        <Fact>
        Public Sub Constructor_SortOrderNone_ThrowsArgumentException()
            Assert.Throws(Of ArgumentOutOfRangeException)(Function() New SortListView(0, SortOrder.None))
        End Sub

        ''' <summary>Rejects null operands.</summary>
        <Fact>
        Public Sub Compare_NullItem_ThrowsArgumentNullException()
            Assert.Throws(Of ArgumentNullException)(Function() New SortListView(0, SortOrder.Ascending).Compare(Nothing, MakeItem("1")))
        End Sub

        ''' <summary>Rejects operands that are not list items.</summary>
        <Fact>
        Public Sub Compare_NonListViewItem_ThrowsArgumentException()
            Assert.Throws(Of ArgumentException)(Function() New SortListView(0, SortOrder.Ascending).Compare("x", MakeItem("1")))
        End Sub

    End Class

End Namespace
