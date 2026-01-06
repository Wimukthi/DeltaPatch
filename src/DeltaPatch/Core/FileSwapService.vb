Option Strict On
Option Explicit On

Imports System.IO
Imports System.Runtime.InteropServices

Namespace DeltaPatch.Core
    Public Class FileSwapService
        Private Const MOVEFILE_REPLACE_EXISTING As Integer = &H1
        Private Const MOVEFILE_DELAY_UNTIL_REBOOT As Integer = &H4

        <DllImport("kernel32.dll", SetLastError:=True, CharSet:=CharSet.Unicode)>
        Private Shared Function MoveFileEx(lpExistingFileName As String, lpNewFileName As String, dwFlags As Integer) As Boolean
        End Function

        Public Function ReplaceWithBackup(targetPath As String, newFilePath As String, backupPath As String) As FileSwapResult
            Try
                If File.Exists(backupPath) Then
                    File.Delete(backupPath)
                End If

                File.Replace(newFilePath, targetPath, backupPath, True)
                Return FileSwapResult.Ok(FileSwapOutcome.Replaced, "File replaced.")
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Return ScheduleReplaceOnReboot(targetPath, newFilePath, backupPath)
            End Try
        End Function

        Public Function DeleteFile(targetPath As String) As FileSwapResult
            Try
                If File.Exists(targetPath) Then
                    File.Delete(targetPath)
                End If
                Return FileSwapResult.Ok(FileSwapOutcome.Replaced, "File deleted.")
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Dim scheduled As Boolean = MoveFileEx(targetPath, Nothing, MOVEFILE_DELAY_UNTIL_REBOOT)
                If scheduled Then
                    Return FileSwapResult.Ok(FileSwapOutcome.ScheduledReboot, "File scheduled for deletion on reboot.")
                End If
                Return FileSwapResult.Fail("Failed to delete file.")
            End Try
        End Function

        Public Function PlaceFile(targetPath As String, sourcePath As String) As FileSwapResult
            Try
                Dim targetDir As String = Path.GetDirectoryName(targetPath)
                If Not String.IsNullOrWhiteSpace(targetDir) AndAlso Not Directory.Exists(targetDir) Then
                    Directory.CreateDirectory(targetDir)
                End If

                File.Copy(sourcePath, targetPath, True)
                Return FileSwapResult.Ok(FileSwapOutcome.Replaced, "File copied.")
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                Return ScheduleMoveOnReboot(sourcePath, targetPath)
            End Try
        End Function

        Private Function ScheduleReplaceOnReboot(targetPath As String, newFilePath As String, backupPath As String) As FileSwapResult
            Try
                Dim pendingPath As String = targetPath & ".new"
                File.Copy(newFilePath, pendingPath, True)

                Dim moveOld As Boolean = MoveFileEx(targetPath, backupPath, MOVEFILE_DELAY_UNTIL_REBOOT Or MOVEFILE_REPLACE_EXISTING)
                Dim moveNew As Boolean = MoveFileEx(pendingPath, targetPath, MOVEFILE_DELAY_UNTIL_REBOOT Or MOVEFILE_REPLACE_EXISTING)

                If moveOld AndAlso moveNew Then
                    Return FileSwapResult.Ok(FileSwapOutcome.ScheduledReboot, "Replacement scheduled for reboot.")
                End If
            Catch
            End Try

            Return FileSwapResult.Fail("Failed to schedule replacement on reboot.")
        End Function

        Private Function ScheduleMoveOnReboot(sourcePath As String, targetPath As String) As FileSwapResult
            Try
                Dim pendingPath As String = targetPath & ".new"
                File.Copy(sourcePath, pendingPath, True)
                Dim moveNew As Boolean = MoveFileEx(pendingPath, targetPath, MOVEFILE_DELAY_UNTIL_REBOOT Or MOVEFILE_REPLACE_EXISTING)
                If moveNew Then
                    Return FileSwapResult.Ok(FileSwapOutcome.ScheduledReboot, "File copy scheduled for reboot.")
                End If
            Catch
            End Try

            Return FileSwapResult.Fail("Failed to schedule file copy on reboot.")
        End Function
    End Class

    Public Enum FileSwapOutcome
        Replaced = 0
        ScheduledReboot = 1
        Failed = 2
    End Enum

    Public Class FileSwapResult
        Public Property Outcome As FileSwapOutcome
        Public Property Message As String

        Public ReadOnly Property RebootRequired As Boolean
            Get
                Return Outcome = FileSwapOutcome.ScheduledReboot
            End Get
        End Property

        Public Shared Function Ok(outcome As FileSwapOutcome, message As String) As FileSwapResult
            Return New FileSwapResult With {
                .Outcome = outcome,
                .Message = message
            }
        End Function

        Public Shared Function Fail(message As String) As FileSwapResult
            Return New FileSwapResult With {
                .Outcome = FileSwapOutcome.Failed,
                .Message = message
            }
        End Function
    End Class
End Namespace
