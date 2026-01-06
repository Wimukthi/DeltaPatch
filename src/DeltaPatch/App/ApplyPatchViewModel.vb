Option Strict On
Option Explicit On

Imports System.Threading
Imports System.Threading.Tasks
Imports DeltaPatch.Core

Namespace DeltaPatch.App
    Public Class ApplyPatchViewModel
        Private _service As PatchApplierService

        Public Sub New(Optional xdeltaPath As String = Nothing, Optional service As PatchApplierService = Nothing)
            If service IsNot Nothing Then
                _service = service
            Else
                Dim resolved As String = If(String.IsNullOrWhiteSpace(xdeltaPath), "xdelta3.exe", xdeltaPath)
                Dim algorithm As New XDeltaAlgorithm(resolved)
                Dim fileSwap As New FileSwapService()
                _service = New PatchApplierService(algorithm, fileSwap)
            End If
        End Sub

        Public Sub SetXDeltaPath(path As String)
            Dim resolved As String = If(String.IsNullOrWhiteSpace(path), "xdelta3.exe", path)
            Dim algorithm As New XDeltaAlgorithm(resolved)
            Dim fileSwap As New FileSwapService()
            _service = New PatchApplierService(algorithm, fileSwap)
        End Sub

        Public Async Function ApplyPatchAsync(request As ApplyPatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken) As Task(Of PatchResult)
            Return Await Task.Run(Function() _service.ApplyPatch(request, progress, cancellationToken), cancellationToken)
        End Function
    End Class
End Namespace
