#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO

Imports Winamp_Song_Sender.Core
Imports Winamp_Song_Sender.Tools
Imports WinampSongSender.Tests.Infrastructure

Imports Xunit

#End Region

Namespace Global.WinampSongSender.Tests.UserControls

#Region " CoverArtTests "

    ''' <summary>Exercises the local artwork fallback and reversible Main header geometry.</summary>
    Public NotInheritable Class CoverArtTests

        ''' <summary>Silent MP3 fixture with a small embedded ID3v2.3 front cover.</summary>
        Private Const EmbeddedMp3 As String = "SUQzAwAAAAABB1RTU0UAAAAOAAAATGF2ZjYxLjcuMTAzAEFQSUMAAABbAAAAaW1hZ2UvcG5nAAMAiVBORw0KGgoAAAANSUhEUgAAABAAAAAMCAIAAADkharWAAAAFUlEQVR4nGP8z0AaYCJR/aiGEaMBAGavARexRZOyAAAAAElFTkSuQmCCAAAAAAAAAAAAAP/7QMAAAAAAAAAAAAAAAAAAAAAAAEluZm8AAAAPAAAABQAAAsAAaGhoaGhoaGhoaGhoaGhoaGhoaI6Ojo6Ojo6Ojo6Ojo6Ojo6Ojo6OtLS0tLS0tLS0tLS0tLS0tLS0tLTa2tra2tra2tra2tra2tra2tra2v//////////////////////////AAAAAExhdmM2MS4xOQAAAAAAAAAAAAAAACQDBgAAAAAAAALAy/HRagAAAAAA//sQxAADwAABpAAAACAAADSAAAAETEFNRTMuMTAwVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVX/+xLEKYPAAAGkAAAAIAAANIAAAARVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVX/+xDEU4PAAAGkAAAAIAAANIAAAARVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVf/7EsR9A8AAAaQAAAAgAAA0gAAABFVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVf/7EMSnA8AAAaQAAAAgAAA0gAAABFVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVVV"

        ''' <summary>Invalid image bytes reused by the corrupt artwork test.</summary>
        Private Shared ReadOnly InvalidImageBytes As Byte() = {1, 2, 3, 4}

        ''' <summary>Initializes a new instance of the <see cref="CoverArtTests"/> class.</summary>
        Public Sub New()
        End Sub

        ''' <summary>Embedded front artwork wins over external files and does not change the audio file.</summary>
        <Fact>
        Public Sub EmbeddedCoverWinsWithoutWritingTags()
            Using temporary As New TemporaryDirectory()
                Dim audioPath As String = temporary.Combine("song.mp3")
                ' Generated silent MP3 with a 16 x 12 PNG in an ID3v2.3 APIC front-cover frame.
                Dim original As Byte() = Convert.FromBase64String(EmbeddedMp3)
                File.WriteAllBytes(audioPath, original)
                CreatePicture(temporary.Combine("song.png"), 23, 17)
                Using cover As Bitmap = CoverArtReader.Load(audioPath)
                    Assert.NotNull(cover)
                    Assert.Equal(New Size(16, 12), cover.Size)
                End Using
                Assert.Equal(Of Byte)(original, File.ReadAllBytes(audioPath))
                File.Delete(audioPath)
                Assert.False(File.Exists(audioPath))
            End Using
        End Sub

        ''' <summary>Accepts a 4096 by 4096 JPEG in an ID3v2 APIC frame without downsampling or changing the audio file.</summary>
        <Fact>
        Public Sub HighResolutionEmbeddedJpegIsNotDiscarded()
            Using temporary As New TemporaryDirectory()
                Dim audioPath As String = temporary.Combine("large-cover.mp3")
                File.WriteAllBytes(audioPath, Convert.FromBase64String(EmbeddedMp3))
                Using image As New Bitmap(4096, 4096), jpeg As New MemoryStream()
                    Using canvas As Graphics = Graphics.FromImage(image)
                        canvas.Clear(Color.Blue)
                    End Using
                    image.Save(jpeg, ImageFormat.Jpeg)
                    Using audio As TagLib.File = TagLib.File.Create(audioPath, TagLib.ReadStyle.None)
                        Dim picture As New TagLib.Picture(New TagLib.ByteVector(jpeg.ToArray())) With {
                            .Type = TagLib.PictureType.FrontCover, .MimeType = "image/jpeg"}
                        audio.Tag.Pictures = New TagLib.IPicture() {picture}
                        audio.Save()
                    End Using
                End Using
                Dim original As Byte() = File.ReadAllBytes(audioPath)
                Using cover As Bitmap = CoverArtReader.Load(audioPath)
                    Assert.NotNull(cover)
                    Assert.Equal(New Size(4096, 4096), cover.Size)
                End Using
                Assert.Equal(Of Byte)(original, File.ReadAllBytes(audioPath))
            End Using
        End Sub

        ''' <summary>A track-specific external cover wins over a generic album cover and is not locked.</summary>
        <Fact>
        Public Sub TrackArtworkTakesPrecedenceAndReleasesFile()
            Using temporary As New TemporaryDirectory()
                Dim audioPath As String = CreateWave(temporary)
                Dim trackImage As String = temporary.Combine("song.png")
                Dim albumImage As String = temporary.Combine("cover.png")
                CreatePicture(trackImage, 23, 17)
                CreatePicture(albumImage, 8, 8)

                Using cover As Bitmap = CoverArtReader.Load(audioPath)
                    Assert.NotNull(cover)
                    Assert.Equal(New Size(23, 17), cover.Size)
                    File.Delete(trackImage)
                    Assert.False(File.Exists(trackImage))
                    Assert.Equal(Color.Red.ToArgb(), cover.GetPixel(0, 0).ToArgb())
                End Using

                Using cover As Bitmap = CoverArtReader.Load(audioPath)
                    Assert.NotNull(cover)
                    Assert.Equal(New Size(8, 8), cover.Size)
                End Using
            End Using
        End Sub

        ''' <summary>A corrupt candidate does not prevent using another valid cover in the directory.</summary>
        <Fact>
        Public Sub CorruptCoverFallsBackToAnotherImage()
            Using temporary As New TemporaryDirectory()
                Dim audioPath As String = CreateWave(temporary)
                File.WriteAllBytes(temporary.Combine("song.jpg"), InvalidImageBytes)
                CreatePicture(temporary.Combine("folder.png"), 14, 14)
                Using cover As Bitmap = CoverArtReader.Load(audioPath)
                    Assert.NotNull(cover)
                    Assert.Equal(New Size(14, 14), cover.Size)
                End Using
            End Using
        End Sub

        ''' <summary>Missing local artwork and remote streams are represented by no bitmap.</summary>
        <Fact>
        Public Sub MissingArtworkHasNoBitmap()
            Using temporary As New TemporaryDirectory()
                Assert.Null(CoverArtReader.Load(CreateWave(temporary)))
                Assert.Null(CoverArtReader.Load(temporary.Combine("missing.wav")))
                Assert.Null(CoverArtReader.Load(String.Empty))
            End Using
        End Sub

        ''' <summary>Changing between both collapsed header heights preserves the normal window size.</summary>
        ''' <param name="dpi">The DPI used to scale the designer coordinates.</param>
        <Theory>
        <InlineData(96)>
        <InlineData(120)>
        <InlineData(144)>
        <InlineData(192)>
        Public Sub HeaderHeightsAreReversible(dpi As Integer)
            Dim scale As Double = dpi / 96.0R
            Dim expandedTop As Integer = CInt(135 * scale)
            Dim withoutCover As Integer = CInt(52 * scale)
            Dim withCover As Integer = Math.Max(withoutCover, CInt(10 * scale) + CInt(64 * scale) + CInt(8 * scale))
            Dim minimum As Integer = CInt(587 * scale)
            Dim height As Integer = minimum + 75
            Dim first As New MainDetailsPlan(True, expandedTop, withCover, height, 0, minimum)
            Dim second As New MainDetailsPlan(True, expandedTop, withoutCover, first.Height, first.Offset, minimum)
            Dim third As New MainDetailsPlan(True, expandedTop, withCover, second.Height, second.Offset, minimum)
            Dim restored As New MainDetailsPlan(False, expandedTop, withCover, third.Height, third.Offset, minimum)
            Assert.Equal(withCover, first.PlaybackTop)
            Assert.Equal(withoutCover, second.PlaybackTop)
            Assert.Equal(first.Height, third.Height)
            Assert.Equal(height, restored.Height)
            Assert.Equal(expandedTop, restored.PlaybackTop)
        End Sub

        ''' <summary>Creates a short, valid PCM WAV file without embedded tags.</summary>
        ''' <param name="temporary">The test's isolated directory.</param>
        ''' <returns>Path of the test audio file.</returns>
        Private Shared Function CreateWave(temporary As TemporaryDirectory) As String
            Dim path As String = temporary.Combine("song.wav")
            ' Mono PCM, 8 kHz, 16-bit, 16 bytes of silence.
            Dim header As Byte() = Convert.FromBase64String("UklGRjQAAABXQVZFZm10IBAAAAABAAEAQB8AAIA+AAACABAAZGF0YRAAAAAAAAAAAAAAAAAAAAAAAAAA")
            File.WriteAllBytes(path, header)
            Return path
        End Function

        ''' <summary>Writes an opaque red PNG for deterministic artwork assertions.</summary>
        ''' <param name="path">Image path.</param>
        ''' <param name="width">Image width.</param>
        ''' <param name="height">Image height.</param>
        Private Shared Sub CreatePicture(path As String, width As Integer, height As Integer)
            Using image As New Bitmap(width, height)
                Using canvas As Graphics = Graphics.FromImage(image)
                    canvas.Clear(Color.Red)
                End Using
                image.Save(path, ImageFormat.Png)
            End Using
        End Sub

    End Class

#End Region

End Namespace
