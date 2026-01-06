Option Strict On
Option Explicit On

Imports System.ComponentModel
Imports System.Diagnostics
Imports System.IO

Namespace DeltaPatch.Core
    Public Class XDeltaAlgorithm
        Implements IPatchAlgorithm

        Private ReadOnly _xdeltaPath As String

        Public Sub New(Optional xdeltaPath As String = "xdelta3.exe")
            _xdeltaPath = ResolveXDeltaPath(xdeltaPath)
        End Sub

        Public ReadOnly Property Name As String Implements IPatchAlgorithm.Name
            Get
                Return "xdelta3"
            End Get
        End Property

        Public Sub CreateDelta(oldFilePath As String, newFilePath As String, deltaOutputPath As String) Implements IPatchAlgorithm.CreateDelta
            RunXDelta(String.Format("-e -s ""{0}"" ""{1}"" ""{2}""", oldFilePath, newFilePath, deltaOutputPath))
        End Sub

        Public Sub ApplyDelta(oldFilePath As String, deltaPath As String, outputNewFilePath As String) Implements IPatchAlgorithm.ApplyDelta
            RunXDelta(String.Format("-d -s ""{0}"" ""{1}"" ""{2}""", oldFilePath, deltaPath, outputNewFilePath))
        End Sub

        Private Sub RunXDelta(arguments As String)
            If String.IsNullOrWhiteSpace(_xdeltaPath) Then
                Throw New FileNotFoundException("xdelta3 executable path is not set.")
            End If

            If IsLikelyPath(_xdeltaPath) AndAlso Not File.Exists(_xdeltaPath) Then
                Throw New FileNotFoundException("xdelta3 executable not found.", _xdeltaPath)
            End If

            Dim psi As New ProcessStartInfo With {
                .FileName = _xdeltaPath,
                .Arguments = arguments,
                .CreateNoWindow = True,
                .UseShellExecute = False,
                .RedirectStandardError = True,
                .RedirectStandardOutput = True
            }

            Try
                Using proc As Process = Process.Start(psi)
                    Dim stdout As String = proc.StandardOutput.ReadToEnd()
                    Dim stderr As String = proc.StandardError.ReadToEnd()
                    proc.WaitForExit()

                    If proc.ExitCode <> 0 Then
                        Dim message As String = "xdelta3 failed with exit code " & proc.ExitCode.ToString() & ". " &
                            If(String.IsNullOrWhiteSpace(stderr), stdout, stderr)
                        Throw New InvalidOperationException(message.Trim())
                    End If
                End Using
            Catch ex As Win32Exception
                Throw New FileNotFoundException("xdelta3 executable not found. Place xdelta3.exe next to the app or on PATH.", _xdeltaPath, ex)
            End Try
        End Sub

        Private Shared Function ResolveXDeltaPath(configuredPath As String) As String
            If String.IsNullOrWhiteSpace(configuredPath) Then
                Return Nothing
            End If

            If Path.IsPathRooted(configuredPath) Then
                Return configuredPath
            End If

            Dim baseCandidate As String = Path.Combine(AppContext.BaseDirectory, configuredPath)
            If File.Exists(baseCandidate) Then
                Return baseCandidate
            End If

            Return configuredPath
        End Function

        Private Shared Function IsLikelyPath(value As String) As Boolean
            If String.IsNullOrWhiteSpace(value) Then
                Return False
            End If
            If Path.IsPathRooted(value) Then
                Return True
            End If
            Return value.Contains(Path.DirectorySeparatorChar) OrElse value.Contains(Path.AltDirectorySeparatorChar)
        End Function
    End Class
End Namespace
