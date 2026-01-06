Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text.Json

Namespace DeltaPatch.App
    Friend Module AppSettings
        Private ReadOnly SettingsPath As String = Path.Combine(AppContext.BaseDirectory, "DeltaPatch.settings.json")
        Private ReadOnly SyncRoot As New Object()
        Private _cache As AppSettingsModel

        Public Function Load() As AppSettingsModel
            SyncLock SyncRoot
                If _cache IsNot Nothing Then
                    Return _cache
                End If

                If Not File.Exists(SettingsPath) Then
                    _cache = New AppSettingsModel()
                    Return _cache
                End If

                Try
                    Dim json As String = File.ReadAllText(SettingsPath)
                    Dim settings As AppSettingsModel = JsonSerializer.Deserialize(Of AppSettingsModel)(json)
                    If settings Is Nothing Then
                        settings = New AppSettingsModel()
                    End If
                    _cache = settings
                    Return settings
                Catch
                    _cache = New AppSettingsModel()
                    Return _cache
                End Try
            End SyncLock
        End Function

        Public Sub Save(settings As AppSettingsModel)
            If settings Is Nothing Then
                Return
            End If

            SyncLock SyncRoot
                _cache = settings
                Try
                    Dim options As New JsonSerializerOptions With {
                        .WriteIndented = True
                    }
                    Dim json As String = JsonSerializer.Serialize(settings, options)
                    File.WriteAllText(SettingsPath, json)
                Catch
                End Try
            End SyncLock
        End Sub

        Public Function GetSettingsPath() As String
            Return SettingsPath
        End Function
    End Module

    Friend Class AppSettingsModel
        Public Property Theme As String
        Public Property XDeltaPath As String
        Public Property WindowX As Integer?
        Public Property WindowY As Integer?
        Public Property WindowWidth As Integer?
        Public Property WindowHeight As Integer?
        Public Property WindowState As String
    End Class
End Namespace
