Option Explicit On
Option Strict On
Option Infer Off

Imports System.IO
Imports Xunit
Imports Winamp_Song_Sender.Core

Namespace Global.WinampSongSender.Tests.Core

    ''' <summary>
    ''' Tests for <see cref="SettingValueParser"/>.
    ''' </summary>
    Public NotInheritable Class SettingValueParserTests

        ''' <summary>Accepts supported Boolean spellings.</summary>
        ''' <param name="raw">Unparsed setting or media text.</param>
        ''' <param name="expected">Expected result for the supplied input.</param>
        <Theory>
        <InlineData("True", True)>
        <InlineData("false", False)>
        <InlineData(" TRUE ", True)>
        Public Sub ParseBoolean_ValidValues(raw As String, expected As Boolean)
            Assert.Equal(expected, SettingValueParser.ParseBoolean("X", raw))
        End Sub

        ''' <summary>Rejects unrecognized Boolean settings.</summary>
        ''' <param name="raw">Unparsed setting or media text.</param>
        <Theory>
        <InlineData("")>
        <InlineData("1")>
        <InlineData("yes")>
        Public Sub ParseBoolean_InvalidValues_ThrowInvalidDataException(raw As String)
            ' CBool("yes") used to throw an InvalidCastException at startup.
            Dim ex As InvalidDataException = Assert.Throws(Of InvalidDataException)(Function() SettingValueParser.ParseBoolean("PlaySoundError", raw))
            Assert.Contains("PlaySoundError", ex.Message)
        End Sub

        ''' <summary>Reads integers within the specified range.</summary>
        <Fact>
        Public Sub ParseInt32_ValidValue()
            Assert.Equal(30, SettingValueParser.ParseInt32("MonitorInterval", " 30 ", 1, 9999))
            Assert.Equal(-14012623, SettingValueParser.ParseInt32("GridlineColor", "-14012623", Integer.MinValue, Integer.MaxValue))
        End Sub

        ''' <summary>Rejects malformed or out-of-range integers.</summary>
        ''' <param name="raw">Unparsed setting or media text.</param>
        <Theory>
        <InlineData("0")>
        <InlineData("10000")>
        <InlineData("12.5")>
        <InlineData("abc")>
        Public Sub ParseInt32_InvalidOrOutOfRange_ThrowInvalidDataException(raw As String)
            ' Out-of-range values used to crash with ArgumentOutOfRangeException when assigned to the NumericUpDown.
            Assert.Throws(Of InvalidDataException)(Function() SettingValueParser.ParseInt32("MonitorInterval", raw, 1, 9999))
        End Sub

        ''' <summary>Rejects inverted bounds.</summary>
        <Fact>
        Public Sub ParseInt32_MinimumGreaterThanMaximum_Throws()
            Assert.Throws(Of ArgumentException)(Function() SettingValueParser.ParseInt32("X", "1", 5, 1))
        End Sub

        ''' <summary>Checks null argument handling.</summary>
        <Fact>
        Public Sub NullArguments_Throw()
            Assert.Throws(Of ArgumentNullException)(Function() SettingValueParser.ParseBoolean(Nothing, "True"))
            Assert.Throws(Of ArgumentNullException)(Function() SettingValueParser.ParseInt32("X", Nothing, 0, 1))
        End Sub

    End Class

End Namespace
