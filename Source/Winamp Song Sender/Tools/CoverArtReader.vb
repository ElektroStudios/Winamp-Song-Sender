#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Security

#End Region

Namespace Tools

#Region " CoverArtReader "

    ''' <summary>Reads local album artwork without changing the audio file.</summary>
    Friend Module CoverArtReader

        ''' <summary>Maximum compressed artwork size accepted by the image decoder.</summary>
        Private Const MaximumImageBytes As Integer = 24 * 1024 * 1024

        ''' <summary>Maximum decoded pixel count retained in memory.</summary>
        Private Const MaximumPixels As Long = 16000000L

        ''' <summary>External artwork formats supported by the Windows GDI+ decoder.</summary>
        Private ReadOnly ImageExtensions As String() = {".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff"}

        ''' <summary>Loads embedded front artwork first, then a matching external cover.</summary>
        ''' <param name="audioPath">Absolute path of the current local audio file.</param>
        ''' <returns>A detached bitmap owned by the caller, or Nothing when no artwork is available.</returns>
        Friend Function Load(audioPath As String) As Bitmap
            If String.IsNullOrEmpty(audioPath) OrElse Not File.Exists(audioPath) Then Return Nothing

            Try
                Using audio As TagLib.File = TagLib.File.Create(audioPath, TagLib.ReadStyle.None)
                    Dim pictures As TagLib.IPicture() = audio.Tag.Pictures
                    For Each preferFront As Boolean In {True, False}
                        For Each picture As TagLib.IPicture In pictures
                            If (picture.Type = TagLib.PictureType.FrontCover) <> preferFront Then Continue For
                            Dim data As TagLib.ByteVector = picture.Data
                            If data Is Nothing OrElse data.Count = 0 OrElse data.Count > MaximumImageBytes Then Continue For
                            Using stream As New MemoryStream(data.Data, writable:=False)
                                Dim cover As Bitmap = Decode(stream)
                                If cover IsNot Nothing Then Return cover
                            End Using
                        Next
                    Next
                End Using
            Catch ex As Exception When TypeOf ex Is TagLib.UnsupportedFormatException OrElse
                                       TypeOf ex Is TagLib.CorruptFileException OrElse
                                       TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                       TypeOf ex Is ArgumentException OrElse TypeOf ex Is NotSupportedException OrElse
                                       TypeOf ex Is SecurityException
                Trace.TraceWarning($"Embedded artwork unavailable for '{audioPath}': {ex.Message}")
            End Try

            Dim directory As String = Path.GetDirectoryName(audioPath)
            Dim stem As String = Path.GetFileNameWithoutExtension(audioPath)
            For Each baseName As String In {stem, "cover", "folder", "front", "albumart"}
                For Each extension As String In ImageExtensions
                    Dim candidate As String = Path.Combine(directory, $"{baseName}{extension}")
                    If Not File.Exists(candidate) Then Continue For
                    Try
                        Using stream As New FileStream(candidate, FileMode.Open, FileAccess.Read,
                                                       FileShare.ReadWrite Or FileShare.Delete)
                            Dim cover As Bitmap = Decode(stream)
                            If cover IsNot Nothing Then Return cover
                        End Using
                    Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException OrElse
                                               TypeOf ex Is SecurityException
                        Trace.TraceWarning($"External artwork unavailable for '{candidate}': {ex.Message}")
                    End Try
                Next
            Next
            Return Nothing
        End Function

        ''' <summary>Validates an image and copies it away from its source stream.</summary>
        ''' <param name="stream">Readable, seekable artwork stream.</param>
        ''' <returns>A caller-owned bitmap, or Nothing for an unsupported or oversized image.</returns>
        Private Function Decode(stream As Stream) As Bitmap
            If stream.Length <= 0 OrElse stream.Length > MaximumImageBytes Then Return Nothing
            Try
                Using source As Image = Image.FromStream(stream, useEmbeddedColorManagement:=False, validateImageData:=True)
                    If CLng(source.Width) * source.Height > MaximumPixels Then Return Nothing
                    Return New Bitmap(source)
                End Using
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is ExternalException OrElse
                                       TypeOf ex Is OutOfMemoryException
                ' GDI+ also reports malformed image data as OutOfMemoryException.
                Trace.TraceWarning($"Artwork could not be decoded: {ex.Message}")
                Return Nothing
            End Try
        End Function

    End Module

#End Region

End Namespace
