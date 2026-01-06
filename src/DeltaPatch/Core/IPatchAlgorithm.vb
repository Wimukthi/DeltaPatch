Option Strict On
Option Explicit On

Namespace DeltaPatch.Core
    Public Interface IPatchAlgorithm
        ReadOnly Property Name As String
        Sub CreateDelta(oldFilePath As String, newFilePath As String, deltaOutputPath As String)
        Sub ApplyDelta(oldFilePath As String, deltaPath As String, outputNewFilePath As String)
    End Interface
End Namespace
