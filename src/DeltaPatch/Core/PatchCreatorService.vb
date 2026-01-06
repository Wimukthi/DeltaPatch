Option Strict On
Option Explicit On

Imports System.IO
Imports System.Linq
Imports System.Threading

Namespace DeltaPatch.Core
    Public Class PatchCreatorService
        Private ReadOnly _algorithm As IPatchAlgorithm

        Public Sub New(algorithm As IPatchAlgorithm)
            _algorithm = algorithm
        End Sub

        Public Function CreatePatch(request As CreatePatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken) As PatchResult
            If request Is Nothing Then Throw New ArgumentNullException(NameOf(request))
            If String.IsNullOrWhiteSpace(request.OutputPatchPath) Then Return PatchResult.Fail("Output patch path is required.")

            If request.IsDirectoryPatch Then
                Return CreateDirectoryPatch(request, progress, cancellationToken)
            End If

            Return CreateFilePatch(request, progress, cancellationToken)
        End Function

        Private Function CreateFilePatch(request As CreatePatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken) As PatchResult
            If Not File.Exists(request.OldFilePath) Then Return PatchResult.Fail("Old file not found.")
            If Not File.Exists(request.NewFilePath) Then Return PatchResult.Fail("New file not found.")
            If String.Equals(request.OldFilePath, request.NewFilePath, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Old and new files must be different.")
            End If

            If Not String.IsNullOrWhiteSpace(request.SigningKeyPath) AndAlso Not File.Exists(request.SigningKeyPath) Then
                Return PatchResult.Fail("Signing key file not found.")
            End If

            Dim tempDir As String = Path.Combine(Path.GetTempPath(), "DeltaPatch_Create_" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tempDir)
            Dim deltaPath As String = Path.Combine(tempDir, PatchPackage.DeltaName)
            Dim manifestPath As String = Path.Combine(tempDir, PatchPackage.ManifestName)
            Dim signaturePath As String = Path.Combine(tempDir, PatchPackage.SignatureName)

            Try
                progress?.Report(New PatchProgress("validate", 5, "Validating input files"))
                cancellationToken.ThrowIfCancellationRequested()

                progress?.Report(New PatchProgress("hash", 20, "Hashing old file"))
                Dim oldHash As String = Hashing.ComputeSha256(request.OldFilePath)

                progress?.Report(New PatchProgress("hash", 35, "Hashing new file"))
                Dim newHash As String = Hashing.ComputeSha256(request.NewFilePath)

                cancellationToken.ThrowIfCancellationRequested()
                progress?.Report(New PatchProgress("delta", 55, "Creating delta"))
                _algorithm.CreateDelta(request.OldFilePath, request.NewFilePath, deltaPath)

                Dim oldInfo As New FileInfo(request.OldFilePath)
                Dim newInfo As New FileInfo(request.NewFilePath)

                Dim entry As New PatchEntry With {
                    .RelativePath = PatchPathHelper.NormalizeRelativePath(Path.GetFileName(request.NewFilePath)),
                    .Action = PatchEntryAction.Patch,
                    .ContentPath = PatchPackage.DeltaName,
                    .OldHash = oldHash,
                    .NewHash = newHash,
                    .FileSizeOld = oldInfo.Length,
                    .FileSizeNew = newInfo.Length
                }
                SetExecutableMetadata(request.NewFilePath, entry)

                Dim manifest As New PatchManifest With {
                    .FormatVersion = 2,
                    .AppId = request.AppId,
                    .OldVersion = request.OldVersion,
                    .NewVersion = request.NewVersion,
                    .Algorithm = _algorithm.Name,
                    .Compression = If(String.IsNullOrWhiteSpace(request.Compression), "zip", request.Compression),
                    .OldHash = oldHash,
                    .NewHash = newHash,
                    .FileSizeOld = oldInfo.Length,
                    .FileSizeNew = newInfo.Length,
                    .CreatedUtc = DateTime.UtcNow,
                    .IsDirectoryPatch = False,
                    .Architecture = entry.Architecture,
                    .Entries = New List(Of PatchEntry) From {entry}
                }

                Dim signaturePathToUse As String = Nothing
                If Not String.IsNullOrWhiteSpace(request.SigningKeyPath) Then
                    manifest.SignatureAlgorithm = SignatureService.DefaultAlgorithm
                End If

                PatchManifest.Save(manifest, manifestPath)

                If Not String.IsNullOrWhiteSpace(request.SigningKeyPath) Then
                    SignatureService.SignManifest(manifestPath, signaturePath, request.SigningKeyPath, request.SigningKeyPassword)
                    signaturePathToUse = signaturePath
                End If

                cancellationToken.ThrowIfCancellationRequested()
                progress?.Report(New PatchProgress("package", 80, "Packaging patch"))
                Dim packageFiles As New List(Of PatchPackageFile) From {
                    New PatchPackageFile With {
                        .SourcePath = deltaPath,
                        .PackagePath = PatchPackage.DeltaName
                    }
                }

                PatchPackage.Create(manifest, packageFiles, request.OutputPatchPath, signaturePathToUse, manifestPath)

                progress?.Report(New PatchProgress("done", 100, "Patch created"))
                Return PatchResult.Ok(request.OutputPatchPath, "Patch created.")
            Catch ex As OperationCanceledException
                Return PatchResult.Fail("Operation canceled.")
            Catch ex As Exception
                Return PatchResult.Fail(ex.Message)
            Finally
                If Directory.Exists(tempDir) Then
                    Directory.Delete(tempDir, True)
                End If
            End Try
        End Function

        Private Function CreateDirectoryPatch(request As CreatePatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken) As PatchResult
            If Not Directory.Exists(request.OldFilePath) Then Return PatchResult.Fail("Old folder not found.")
            If Not Directory.Exists(request.NewFilePath) Then Return PatchResult.Fail("New folder not found.")

            If Not String.IsNullOrWhiteSpace(request.SigningKeyPath) AndAlso Not File.Exists(request.SigningKeyPath) Then
                Return PatchResult.Fail("Signing key file not found.")
            End If

            Dim tempDir As String = Path.Combine(Path.GetTempPath(), "DeltaPatch_Create_" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tempDir)
            Dim manifestPath As String = Path.Combine(tempDir, PatchPackage.ManifestName)
            Dim signaturePath As String = Path.Combine(tempDir, PatchPackage.SignatureName)

            Dim entries As New List(Of PatchEntry)()
            Dim packageFiles As New List(Of PatchPackageFile)()

            Try
                progress?.Report(New PatchProgress("scan", 5, "Scanning folders"))
                cancellationToken.ThrowIfCancellationRequested()

                Dim oldMap As Dictionary(Of String, String) = BuildFileMap(request.OldFilePath)
                Dim newMap As Dictionary(Of String, String) = BuildFileMap(request.NewFilePath)

                Dim allKeys As List(Of String) = oldMap.Keys.Union(newMap.Keys, StringComparer.OrdinalIgnoreCase) _
                    .OrderBy(Function(path) path, StringComparer.OrdinalIgnoreCase) _
                    .ToList()

                Dim total As Integer = allKeys.Count
                Dim processed As Integer = 0

                For Each relativePath As String In allKeys
                    cancellationToken.ThrowIfCancellationRequested()
                    processed += 1

                    Dim oldPath As String = Nothing
                    Dim newPath As String = Nothing
                    oldMap.TryGetValue(relativePath, oldPath)
                    newMap.TryGetValue(relativePath, newPath)

                    If String.IsNullOrWhiteSpace(oldPath) AndAlso String.IsNullOrWhiteSpace(newPath) Then
                        Continue For
                    End If

                    Dim stagePercent As Integer = 10
                    If total > 0 Then
                        stagePercent = 10 + CInt((processed / total) * 55)
                    End If

                    If String.IsNullOrWhiteSpace(oldPath) Then
                        Dim addEntry As PatchEntry = CreateAddEntry(relativePath, newPath)
                        entries.Add(addEntry)
                        packageFiles.Add(New PatchPackageFile With {
                            .SourcePath = newPath,
                            .PackagePath = addEntry.ContentPath
                        })
                        progress?.Report(New PatchProgress("add", stagePercent, "Queued new file: " & relativePath))
                        Continue For
                    End If

                    If String.IsNullOrWhiteSpace(newPath) Then
                        Dim deleteEntry As PatchEntry = CreateDeleteEntry(relativePath, oldPath)
                        entries.Add(deleteEntry)
                        progress?.Report(New PatchProgress("delete", stagePercent, "Queued removal: " & relativePath))
                        Continue For
                    End If

                    Dim oldHash As String = Hashing.ComputeSha256(oldPath)
                    Dim newHash As String = Hashing.ComputeSha256(newPath)
                    If String.Equals(oldHash, newHash, StringComparison.OrdinalIgnoreCase) Then
                        Continue For
                    End If

                    Dim deltaPackagePath As String = PatchPathHelper.CombinePackagePath("delta", relativePath, ".delta")
                    Dim deltaFilePath As String = Path.Combine(tempDir, PatchPathHelper.ToPlatformPath(deltaPackagePath))
                    Dim deltaDir As String = Path.GetDirectoryName(deltaFilePath)
                    If Not String.IsNullOrWhiteSpace(deltaDir) AndAlso Not Directory.Exists(deltaDir) Then
                        Directory.CreateDirectory(deltaDir)
                    End If

                    progress?.Report(New PatchProgress("delta", stagePercent, "Creating delta: " & relativePath))
                    _algorithm.CreateDelta(oldPath, newPath, deltaFilePath)

                    Dim patchEntry As New PatchEntry With {
                        .RelativePath = PatchPathHelper.NormalizeRelativePath(relativePath),
                        .Action = PatchEntryAction.Patch,
                        .ContentPath = deltaPackagePath,
                        .OldHash = oldHash,
                        .NewHash = newHash,
                        .FileSizeOld = New FileInfo(oldPath).Length,
                        .FileSizeNew = New FileInfo(newPath).Length
                    }
                    SetExecutableMetadata(newPath, patchEntry)
                    entries.Add(patchEntry)
                    packageFiles.Add(New PatchPackageFile With {
                        .SourcePath = deltaFilePath,
                        .PackagePath = deltaPackagePath
                    })
                Next

                If entries.Count = 0 Then
                    Return PatchResult.Fail("No changes detected between the folders.")
                End If

                Dim manifest As New PatchManifest With {
                    .FormatVersion = 2,
                    .AppId = request.AppId,
                    .OldVersion = request.OldVersion,
                    .NewVersion = request.NewVersion,
                    .Algorithm = _algorithm.Name,
                    .Compression = If(String.IsNullOrWhiteSpace(request.Compression), "zip", request.Compression),
                    .CreatedUtc = DateTime.UtcNow,
                    .IsDirectoryPatch = True,
                    .Entries = entries,
                    .Architecture = GetDistinctArchitecture(entries)
                }

                Dim signaturePathToUse As String = Nothing
                If Not String.IsNullOrWhiteSpace(request.SigningKeyPath) Then
                    manifest.SignatureAlgorithm = SignatureService.DefaultAlgorithm
                End If

                PatchManifest.Save(manifest, manifestPath)

                If Not String.IsNullOrWhiteSpace(request.SigningKeyPath) Then
                    SignatureService.SignManifest(manifestPath, signaturePath, request.SigningKeyPath, request.SigningKeyPassword)
                    signaturePathToUse = signaturePath
                End If

                cancellationToken.ThrowIfCancellationRequested()
                progress?.Report(New PatchProgress("package", 85, "Packaging patch"))
                PatchPackage.Create(manifest, packageFiles, request.OutputPatchPath, signaturePathToUse, manifestPath)

                progress?.Report(New PatchProgress("done", 100, "Patch created"))
                Return PatchResult.Ok(request.OutputPatchPath, "Patch created.")
            Catch ex As OperationCanceledException
                Return PatchResult.Fail("Operation canceled.")
            Catch ex As Exception
                Return PatchResult.Fail(ex.Message)
            Finally
                If Directory.Exists(tempDir) Then
                    Directory.Delete(tempDir, True)
                End If
            End Try
        End Function

        Private Shared Function CreateAddEntry(relativePath As String, newPath As String) As PatchEntry
            Dim entry As New PatchEntry With {
                .RelativePath = PatchPathHelper.NormalizeRelativePath(relativePath),
                .Action = PatchEntryAction.Add,
                .ContentPath = PatchPathHelper.CombinePackagePath("content", relativePath),
                .NewHash = Hashing.ComputeSha256(newPath),
                .FileSizeNew = New FileInfo(newPath).Length
            }
            SetExecutableMetadata(newPath, entry)
            Return entry
        End Function

        Private Shared Function CreateDeleteEntry(relativePath As String, oldPath As String) As PatchEntry
            Dim entry As New PatchEntry With {
                .RelativePath = PatchPathHelper.NormalizeRelativePath(relativePath),
                .Action = PatchEntryAction.Delete,
                .OldHash = Hashing.ComputeSha256(oldPath),
                .FileSizeOld = New FileInfo(oldPath).Length
            }
            SetExecutableMetadata(oldPath, entry)
            Return entry
        End Function

        Private Shared Sub SetExecutableMetadata(path As String, entry As PatchEntry)
            Dim arch As String = PeMetadata.GetArchitecture(path)
            If Not String.IsNullOrWhiteSpace(arch) Then
                entry.IsExecutable = True
                entry.Architecture = arch
            End If
        End Sub

        Private Shared Function BuildFileMap(root As String) As Dictionary(Of String, String)
            Dim map As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
            For Each filePath As String In Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)
                Dim relative As String = Path.GetRelativePath(root, filePath)
                relative = PatchPathHelper.NormalizeRelativePath(relative)
                map(relative) = filePath
            Next
            Return map
        End Function

        Private Shared Function GetDistinctArchitecture(entries As IEnumerable(Of PatchEntry)) As String
            Dim architectures As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each entry As PatchEntry In entries
                If entry Is Nothing OrElse String.IsNullOrWhiteSpace(entry.Architecture) Then
                    Continue For
                End If
                architectures.Add(entry.Architecture)
            Next

            If architectures.Count = 1 Then
                Return architectures.First()
            End If
            If architectures.Count > 1 Then
                Return "mixed"
            End If
            Return Nothing
        End Function
    End Class
End Namespace
