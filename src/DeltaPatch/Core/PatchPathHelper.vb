Option Strict On
Option Explicit On

Imports System.IO

Namespace DeltaPatch.Core
    Friend Module PatchPathHelper
        Public Function NormalizeRelativePath(value As String) As String
            If String.IsNullOrWhiteSpace(value) Then
                Return value
            End If

            Dim normalized As String = value.Replace(Path.DirectorySeparatorChar, "/"c).Replace(Path.AltDirectorySeparatorChar, "/"c)
            Return normalized.TrimStart("/"c)
        End Function

        Public Function ToPlatformPath(value As String) As String
            If String.IsNullOrWhiteSpace(value) Then
                Return value
            End If

            Return value.Replace("/"c, Path.DirectorySeparatorChar)
        End Function

        Public Function CombinePackagePath(prefix As String, relativePath As String, Optional suffix As String = Nothing) As String
            Dim normalized As String = NormalizeRelativePath(relativePath)
            Dim trimmedPrefix As String = If(prefix, String.Empty).TrimEnd("/"c)
            Dim combined As String = trimmedPrefix & "/" & normalized
            If Not String.IsNullOrWhiteSpace(suffix) Then
                combined &= suffix
            End If
            Return combined
        End Function
    End Module
End Namespace
