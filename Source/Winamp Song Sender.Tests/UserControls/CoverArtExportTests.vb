#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO

Imports WinampSongSender.Tests.Infrastructure
Imports Winamp_Song_Sender.UserInterface

Imports Xunit

#End Region

Namespace UserControls

    ''' <summary>Exercises the enlarged cover viewer's real image export without starting Winamp or creating a form.</summary>
    Public NotInheritable Class CoverArtExportTests

        ''' <summary>Initializes a new instance of the <see cref="CoverArtExportTests"/> class.</summary>
        Public Sub New()
        End Sub

        ''' <summary>Preserves the original audio filename, including Unicode and embedded periods.</summary>
        ''' <param name="audioPath">Synthetic audio path associated with the cover.</param>
        ''' <param name="expected">Expected default JPEG filename.</param>
        <Theory>
        <InlineData("C:\Music\10 Years - Déjà Vu.mp3", "10 Years - Déjà Vu.jpg")>
        <InlineData("C:\Music\01. Song (Live).FLAC", "01. Song (Live).jpg")>
        <InlineData("C:\Music\Album.v2\Track.2026.mp3", "Track.2026.jpg")>
        <InlineData("\\Server\Music\曲名.ogg", "曲名.jpg")>
        <InlineData("Track.wav", "Track.jpg")>
        Public Sub DefaultFileNamePreservesAudioFileName(audioPath As String, expected As String)
            Assert.Equal(expected, Main.GetCoverDefaultFileName(audioPath))
        End Sub

        ''' <summary>Rejects missing audio filenames instead of silently using a generic cover name.</summary>
        <Fact>
        Public Sub DefaultFileNameRequiresAudioFileName()
            Assert.Throws(Of ArgumentNullException)(Sub() Main.GetCoverDefaultFileName(Nothing))
            Assert.Throws(Of ArgumentException)(Sub() Main.GetCoverDefaultFileName(String.Empty))
            Assert.Throws(Of ArgumentException)(Sub() Main.GetCoverDefaultFileName("C:\Music\"))
        End Sub

        ''' <summary>Checks the encoded file format and full source dimensions for every supported extension.</summary>
        ''' <param name="extension">Destination file extension.</param>
        ''' <param name="mimeType">Expected encoded image MIME type.</param>
        <Theory>
        <InlineData(".jpg", "image/jpeg")>
        <InlineData(".JPEG", "image/jpeg")>
        <InlineData(".png", "image/png")>
        <InlineData(".bmp", "image/bmp")>
        <InlineData(".gif", "image/gif")>
        <InlineData(".tif", "image/tiff")>
        <InlineData(".tiff", "image/tiff")>
        Public Sub ExportPreservesDimensionsAndFormat(extension As String, mimeType As String)
            Using directory As New TemporaryDirectory(), source As New Bitmap(1234, 789)
                Dim destination As String = directory.Combine($"cover{extension}")
                Main.SaveCoverImage(source, destination)

                Using saved As Image = Image.FromFile(destination)
                    Assert.Equal(source.Size, saved.Size)
                    Dim codec As ImageCodecInfo = Array.Find(ImageCodecInfo.GetImageDecoders(),
                        Function(candidate As ImageCodecInfo) candidate.FormatID = saved.RawFormat.Guid)
                    Assert.NotNull(codec)
                    Assert.Equal(mimeType, codec.MimeType)
                End Using
                Assert.Single(IO.Directory.GetFiles(directory.FullPath))
            End Using
        End Sub

        ''' <summary>Compares JPEG output with an explicit quality-90 encoding of the same pixels.</summary>
        <Fact>
        Public Sub JpegUsesQuality90()
            Using directory As New TemporaryDirectory(), source As New Bitmap(197, 149), expected As New MemoryStream()
                Using graphics As Graphics = Graphics.FromImage(source)
                    graphics.Clear(Color.DarkSlateBlue)
                    graphics.FillEllipse(Brushes.OrangeRed, 7, 9, 167, 127)
                    graphics.DrawLine(Pens.White, 0, 0, 196, 148)
                End Using
                Dim codec As ImageCodecInfo = Array.Find(ImageCodecInfo.GetImageEncoders(),
                    Function(candidate As ImageCodecInfo) candidate.FormatID = ImageFormat.Jpeg.Guid)
                Assert.NotNull(codec)
                Using parameters As New EncoderParameters(1)
                    parameters.Param(0) = New EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 90L)
                    source.Save(expected, codec, parameters)
                End Using
                Dim destination As String = directory.Combine("cover.jpg")
                Main.SaveCoverImage(source, destination)
                Assert.Equal(Of Byte)(expected.ToArray(), File.ReadAllBytes(destination))
            End Using
        End Sub

        ''' <summary>Verifies that replacing an existing PNG keeps the original pixels and transparency.</summary>
        <Fact>
        Public Sub PngReplacesExistingFileAndPreservesAlpha()
            Using directory As New TemporaryDirectory(), source As New Bitmap(900, 701, PixelFormat.Format32bppArgb)
                Dim destination As String = directory.CreateFile("cover.png", "previous content")
                Dim expected As Color = Color.FromArgb(120, 25, 100, 220)
                source.SetPixel(899, 700, expected)
                Main.SaveCoverImage(source, destination)
                Using saved As New Bitmap(destination)
                    Assert.Equal(source.Size, saved.Size)
                    Assert.Equal(expected.ToArgb(), saved.GetPixel(899, 700).ToArgb())
                End Using
                Assert.Single(IO.Directory.GetFiles(directory.FullPath))
            End Using
        End Sub

        ''' <summary>Rejects unsupported formats without replacing existing destination content.</summary>
        <Fact>
        Public Sub UnsupportedExtensionLeavesExistingFileUntouched()
            Using directory As New TemporaryDirectory(), source As New Bitmap(20, 20)
                Dim destination As String = directory.CreateFile("cover.webp", "previous content")
                Assert.Throws(Of ArgumentException)(Sub() Main.SaveCoverImage(source, destination))
                Assert.Equal("previous content", File.ReadAllText(destination, New System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False)))
                Assert.Single(IO.Directory.GetFiles(directory.FullPath))
            End Using
        End Sub

        ''' <summary>Checks required image and destination arguments before creating any files.</summary>
        <Fact>
        Public Sub MissingArgumentsAreRejected()
            Using directory As New TemporaryDirectory(), source As New Bitmap(20, 20)
                Assert.Throws(Of ArgumentNullException)(Sub() Main.SaveCoverImage(Nothing, directory.Combine("cover.jpg")))
                Assert.Throws(Of ArgumentNullException)(Sub() Main.SaveCoverImage(source, Nothing))
                Assert.Throws(Of ArgumentException)(Sub() Main.SaveCoverImage(source, String.Empty))
                Assert.Empty(IO.Directory.GetFiles(directory.FullPath))
            End Using
        End Sub

    End Class

End Namespace
