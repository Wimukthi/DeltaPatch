Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text.Json
Imports System.Text.Json.Serialization

Namespace DeltaPatch.Core
    Public Class PatchManifest
        Public Property FormatVersion As Integer = 1
        Public Property AppId As String
        Public Property OldVersion As String
        Public Property NewVersion As String
        Public Property Algorithm As String
        Public Property Compression As String
        Public Property Architecture As String
        Public Property IsDirectoryPatch As Boolean
        Public Property OldHash As String
        Public Property NewHash As String
        Public Property FileSizeOld As Long
        Public Property FileSizeNew As Long
        Public Property CreatedUtc As DateTime
        Public Property SignatureAlgorithm As String
        Public Property Entries As List(Of PatchEntry)

        Public Shared Sub Save(manifest As PatchManifest, path As String)
            Dim options As New JsonSerializerOptions With {
                .WriteIndented = True
            }
            options.Converters.Add(New JsonStringEnumConverter())
            Dim json As String = JsonSerializer.Serialize(manifest, options)
            File.WriteAllText(path, json)
        End Sub

        Public Shared Function Load(path As String) As PatchManifest
            Dim json As String = File.ReadAllText(path)
            Dim options As New JsonSerializerOptions()
            options.Converters.Add(New JsonStringEnumConverter())
            Dim manifest As PatchManifest = JsonSerializer.Deserialize(Of PatchManifest)(json, options)
            If manifest Is Nothing Then
                Throw New InvalidDataException("Manifest file is empty or invalid.")
            End If
            Return manifest
        End Function
    End Class
End Namespace
