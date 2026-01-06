Option Strict On
Option Explicit On

Imports System.IO
Imports System.Text.Json
Imports DeltaPatch.Core

Namespace DeltaPatch.App
    Friend Module PatchHistoryService
        Private Const HistoryFileName As String = "patch-history.jsonl"

        Public Sub RecordCreate(request As CreatePatchRequest, result As PatchResult)
            Dim entry As New PatchHistoryEntry With {
                .TimestampUtc = DateTime.UtcNow,
                .Action = "create",
                .PatchPath = request.OutputPatchPath,
                .TargetPath = If(request.IsDirectoryPatch, request.NewFilePath, request.NewFilePath),
                .Success = result.Success,
                .Message = result.Message,
                .IsDirectoryPatch = request.IsDirectoryPatch,
                .AppId = request.AppId,
                .OldVersion = request.OldVersion,
                .NewVersion = request.NewVersion,
                .RebootRequired = result.RebootRequired,
                .DryRun = False
            }
            Append(entry)
        End Sub

        Public Sub RecordApply(request As ApplyPatchRequest, result As PatchResult)
            Dim entry As New PatchHistoryEntry With {
                .TimestampUtc = DateTime.UtcNow,
                .Action = "apply",
                .PatchPath = request.PatchPath,
                .TargetPath = request.InstalledFilePath,
                .Success = result.Success,
                .Message = result.Message,
                .IsDirectoryPatch = request.IsDirectoryPatch,
                .AppId = Nothing,
                .OldVersion = Nothing,
                .NewVersion = Nothing,
                .RebootRequired = result.RebootRequired,
                .DryRun = request.DryRun
            }
            Append(entry)
        End Sub

        Public Function ExportHistory(destinationPath As String) As Boolean
            If String.IsNullOrWhiteSpace(destinationPath) Then
                Return False
            End If

            Dim historyPath As String = GetHistoryPath()
            If Not File.Exists(historyPath) Then
                Return False
            End If

            File.Copy(historyPath, destinationPath, True)
            Return True
        End Function

        Private Sub Append(entry As PatchHistoryEntry)
            Try
                Dim historyPath As String = GetHistoryPath()
                Dim historyDir As String = Path.GetDirectoryName(historyPath)
                If Not String.IsNullOrWhiteSpace(historyDir) AndAlso Not Directory.Exists(historyDir) Then
                    Directory.CreateDirectory(historyDir)
                End If

                Dim json As String = JsonSerializer.Serialize(entry)
                File.AppendAllText(historyPath, json & Environment.NewLine)
            Catch
            End Try
        End Sub

        Private Function GetHistoryPath() As String
            Return Path.Combine(AppContext.BaseDirectory, HistoryFileName)
        End Function
    End Module

    Friend Class PatchHistoryEntry
        Public Property TimestampUtc As DateTime
        Public Property Action As String
        Public Property PatchPath As String
        Public Property TargetPath As String
        Public Property Success As Boolean
        Public Property Message As String
        Public Property IsDirectoryPatch As Boolean
        Public Property AppId As String
        Public Property OldVersion As String
        Public Property NewVersion As String
        Public Property RebootRequired As Boolean
        Public Property DryRun As Boolean
    End Class
End Namespace
