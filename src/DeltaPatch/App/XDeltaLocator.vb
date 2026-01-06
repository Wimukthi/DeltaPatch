Option Strict On
Option Explicit On

Imports System.IO

Namespace DeltaPatch.App
    Friend Module XDeltaLocator
        Public Function FindXDelta() As String
            Dim configured As String = LoadConfiguredPath()
            If Not String.IsNullOrWhiteSpace(configured) AndAlso File.Exists(configured) Then
                Return configured
            End If

            Dim baseCandidate As String = Path.Combine(AppContext.BaseDirectory, "xdelta3.exe")
            If File.Exists(baseCandidate) Then
                Return baseCandidate
            End If

            Dim pathCandidate As String = FindOnPath("xdelta3.exe")
            If Not String.IsNullOrWhiteSpace(pathCandidate) Then
                Return pathCandidate
            End If

            Return Nothing
        End Function

        Public Function LoadConfiguredPath() As String
            Dim settings As AppSettingsModel = AppSettings.Load()
            Dim configured As String = settings.XDeltaPath
            If String.IsNullOrWhiteSpace(configured) Then
                Return Nothing
            End If

            If Path.IsPathRooted(configured) Then
                Return configured.Trim()
            End If

            Return Path.Combine(AppContext.BaseDirectory, configured.Trim())
        End Function

        Public Sub SaveConfiguredPath(xdeltaPath As String)
            If String.IsNullOrWhiteSpace(xdeltaPath) Then
                Return
            End If

            Dim fullPath As String = Path.GetFullPath(xdeltaPath.Trim())
            Dim baseDir As String = Path.GetFullPath(AppContext.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            Dim storedPath As String = fullPath
            Dim basePrefix As String = baseDir & Path.DirectorySeparatorChar
            If fullPath.StartsWith(basePrefix, StringComparison.OrdinalIgnoreCase) Then
                storedPath = Path.GetRelativePath(baseDir, fullPath)
            End If

            Dim settings As AppSettingsModel = AppSettings.Load()
            settings.XDeltaPath = storedPath
            AppSettings.Save(settings)
        End Sub

        Private Function FindOnPath(fileName As String) As String
            Dim pathEnv As String = Environment.GetEnvironmentVariable("PATH")
            If String.IsNullOrWhiteSpace(pathEnv) Then
                Return Nothing
            End If

            For Each entry As String In pathEnv.Split(Path.PathSeparator)
                If String.IsNullOrWhiteSpace(entry) Then
                    Continue For
                End If

                Dim candidate As String = Path.Combine(entry.Trim(), fileName)
                If File.Exists(candidate) Then
                    Return candidate
                End If
            Next

            Return Nothing
        End Function
    End Module
End Namespace
