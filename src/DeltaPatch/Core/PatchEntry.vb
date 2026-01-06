Option Strict On
Option Explicit On

Namespace DeltaPatch.Core
    Public Enum PatchEntryAction
        Patch = 0
        Add = 1
        Delete = 2
    End Enum

    Public Class PatchEntry
        Public Property RelativePath As String
        Public Property Action As PatchEntryAction
        Public Property ContentPath As String
        Public Property OldHash As String
        Public Property NewHash As String
        Public Property FileSizeOld As Long
        Public Property FileSizeNew As Long
        Public Property IsExecutable As Boolean
        Public Property Architecture As String
    End Class
End Namespace
