Option Strict On
Option Explicit On

Namespace DeltaPatch.Core
    Public Class CreatePatchRequest
        Public Property OldFilePath As String
        Public Property NewFilePath As String
        Public Property OutputPatchPath As String
        Public Property AppId As String
        Public Property OldVersion As String
        Public Property NewVersion As String
        Public Property Compression As String
        Public Property IsDirectoryPatch As Boolean
        Public Property SigningKeyPath As String
        Public Property SigningKeyPassword As String
    End Class

    Public Class ApplyPatchRequest
        Public Property InstalledFilePath As String
        Public Property PatchPath As String
        Public Property IsDirectoryPatch As Boolean
        Public Property DryRun As Boolean
        Public Property PublicKeyPath As String
        Public Property AllowReboot As Boolean = True
    End Class

    Public Class PatchProgress
        Public Sub New(stage As String, percent As Integer, message As String)
            Me.Stage = stage
            Me.Percent = percent
            Me.Message = message
        End Sub

        Public Property Stage As String
        Public Property Percent As Integer
        Public Property Message As String
    End Class

    Public Class PatchResult
        Public Property Success As Boolean
        Public Property Message As String
        Public Property OutputPath As String
        Public Property RebootRequired As Boolean

        Public Shared Function Ok(outputPath As String, message As String, Optional rebootRequired As Boolean = False) As PatchResult
            Return New PatchResult With {
                .Success = True,
                .Message = message,
                .OutputPath = outputPath,
                .RebootRequired = rebootRequired
            }
        End Function

        Public Shared Function Fail(message As String) As PatchResult
            Return New PatchResult With {
                .Success = False,
                .Message = message
            }
        End Function
    End Class
End Namespace
