' ***********************************************************************
' Assembly : Winamp Song Sender.Tests
' ***********************************************************************

#Region " Option Statements "

Option Explicit On
Option Strict On
Option Infer Off

#End Region

#Region " Imports "

Imports System.IO

#End Region

Namespace Global.WinampSongSender.Tests.Infrastructure

    ''' <summary>
    ''' Creates a unique temporary directory that is deleted (recursively) when disposed.
    ''' </summary>
    Public NotInheritable Class TemporaryDirectory : Implements IDisposable

        ''' <summary>
        ''' Gets the full path of the temporary directory.
        ''' </summary>
        Public ReadOnly Property FullPath As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="TemporaryDirectory"/> class.
        ''' </summary>
        Public Sub New()
            Me.FullPath = Path.Combine(Path.GetTempPath(), $"WinampSongSenderTests_{Guid.NewGuid():N}")
            Directory.CreateDirectory(Me.FullPath)
        End Sub

        ''' <summary>
        ''' Combines the temporary directory path with the specified relative path.
        ''' </summary>
        ''' <param name="relativePath">The relative path. Backslashes are converted to the platform directory separator.</param>
        ''' <returns>The combined full path.</returns>
        '''
        ''' <exception cref="ArgumentNullException">A required argument is null.</exception>
        Public Function Combine(relativePath As String) As String
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(relativePath)
#Else
            If relativePath Is Nothing Then
                Throw New ArgumentNullException(NameOf(relativePath))
            End If
#End If
            Return Path.Combine(Me.FullPath, relativePath.Replace("\"c, Path.DirectorySeparatorChar))
        End Function

        ''' <summary>
        ''' Creates a file with the specified relative path and text content.
        ''' </summary>
        ''' <param name="relativePath">The relative path of the file.</param>
        ''' <param name="content">The text content.</param>
        ''' <returns>The full path of the created file.</returns>
        Public Function CreateFile(relativePath As String, content As String) As String
            Dim fullFilePath As String = Me.Combine(relativePath)
            Dim parentDirectory As String = Path.GetDirectoryName(fullFilePath)
            Directory.CreateDirectory(parentDirectory)
            File.WriteAllText(fullFilePath, content, New Text.UTF8Encoding(encoderShouldEmitUTF8Identifier:=False))
            Return fullFilePath
        End Function

        ''' <summary>
        ''' Deletes the temporary directory and all its contents.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            If Directory.Exists(Me.FullPath) Then
                Directory.Delete(Me.FullPath, recursive:=True)
            End If
        End Sub

    End Class

End Namespace
