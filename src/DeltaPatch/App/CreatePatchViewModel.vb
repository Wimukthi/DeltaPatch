Option Strict On
Option Explicit On

Imports System.Threading
Imports System.Threading.Tasks
Imports DeltaPatch.Core

Namespace DeltaPatch.App
    Public Class CreatePatchViewModel
        Private _service As PatchCreatorService

        Public Sub New(Optional xdeltaPath As String = Nothing, Optional service As PatchCreatorService = Nothing)
            If service IsNot Nothing Then
                _service = service
            Else
                Dim path As String = If(String.IsNullOrWhiteSpace(xdeltaPath), "xdelta3.exe", xdeltaPath)
                _service = New PatchCreatorService(New XDeltaAlgorithm(path))
            End If
        End Sub

        Public Sub SetXDeltaPath(path As String)
            Dim resolved As String = If(String.IsNullOrWhiteSpace(path), "xdelta3.exe", path)
            _service = New PatchCreatorService(New XDeltaAlgorithm(resolved))
        End Sub

        Public Async Function CreatePatchAsync(request As CreatePatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken) As Task(Of PatchResult)
            Return Await Task.Run(Function() _service.CreatePatch(request, progress, cancellationToken), cancellationToken)
        End Function
    End Class
End Namespace
