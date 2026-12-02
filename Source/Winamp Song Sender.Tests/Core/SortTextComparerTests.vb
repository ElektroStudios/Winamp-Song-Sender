Option Explicit On
Option Strict On
Option Infer Off

Imports System.Globalization
Imports Winamp_Song_Sender.Core
Imports Xunit

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>Checks edge cases of the comparator without requiring a WinForms handle.</summary>
    Public NotInheritable Class SortTextComparerTests

        ''' <summary>Mixed display types previously produced a cycle: 2, 10, and 11a.</summary>
        <Fact>
        Public Sub MixedValuesHaveAConsistentOrder()
            Dim culture As CultureInfo = CultureInfo.GetCultureInfo("en-US")
            Dim ordered As String() = {"", "-3", "2", "10", "1,000", "12/13/2014", "1/1/2015", "11a", "Banana"}

            For left As Integer = 0 To ordered.Length - 1
                Assert.Equal(0, SortTextComparer.Compare(ordered(left), ordered(left), culture))
                For right As Integer = left + 1 To ordered.Length - 1
                    Assert.True(SortTextComparer.Compare(ordered(left), ordered(right), culture) < 0)
                    Assert.True(SortTextComparer.Compare(ordered(right), ordered(left), culture) > 0)
                Next
            Next
        End Sub

        ''' <summary>Confirms that numeric equivalence does not change comparisons against text.</summary>
        '''
        ''' <param name="cultureName">
        ''' The culture name.
        ''' </param>
        '''
        ''' <param name="first">
        ''' The first.
        ''' </param>
        '''
        ''' <param name="second">
        ''' The second.
        ''' </param>
        <Theory>
        <InlineData("en-US", "1,000.5", "1000.50")>
        <InlineData("es-ES", "1.000,5", "1000,50")>
        Public Sub EquivalentNumbersCompareTheSameAgainstText(cultureName As String, first As String, second As String)
            Dim culture As CultureInfo = CultureInfo.GetCultureInfo(cultureName)
            Assert.Equal(0, SortTextComparer.Compare(first, second, culture))
            Assert.True(SortTextComparer.Compare(first, "A-100", culture) < 0)
            Assert.True(SortTextComparer.Compare(second, "A-100", culture) < 0)
        End Sub
    End Class
End Namespace
