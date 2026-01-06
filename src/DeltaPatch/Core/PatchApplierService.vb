Option Strict On
Option Explicit On

Imports System.IO
Imports System.Linq
Imports System.Threading

Namespace DeltaPatch.Core
    Public Class PatchApplierService
        Private ReadOnly _algorithm As IPatchAlgorithm
        Private ReadOnly _fileSwap As FileSwapService

        Public Sub New(algorithm As IPatchAlgorithm, fileSwap As FileSwapService)
            _algorithm = algorithm
            _fileSwap = fileSwap
        End Sub

        Public Function ApplyPatch(request As ApplyPatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken) As PatchResult
            If request Is Nothing Then Throw New ArgumentNullException(NameOf(request))
            If Not File.Exists(request.PatchPath) Then Return PatchResult.Fail("Patch file not found.")

            Dim extractDir As String = Path.Combine(Path.GetTempPath(), "DeltaPatch_Apply_" & Guid.NewGuid().ToString("N"))
            Dim workDir As String = Path.Combine(Path.GetTempPath(), "DeltaPatch_Work_" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(workDir)

            Try
                progress?.Report(New PatchProgress("extract", 10, "Extracting patch"))
                Dim contents As PatchPackageContents = PatchPackage.Open(request.PatchPath, extractDir)
                Dim manifest As PatchManifest = contents.Manifest

                cancellationToken.ThrowIfCancellationRequested()
                Dim signatureError As String = VerifySignature(request, contents)
                If Not String.IsNullOrWhiteSpace(signatureError) Then
                    Return PatchResult.Fail(signatureError)
                End If

                Dim isDirectoryPatch As Boolean = manifest.IsDirectoryPatch
                If request.IsDirectoryPatch AndAlso Not isDirectoryPatch Then
                    Return PatchResult.Fail("Patch is not a directory patch.")
                End If

                If isDirectoryPatch Then
                    If Not Directory.Exists(request.InstalledFilePath) Then Return PatchResult.Fail("Installed folder not found.")
                Else
                    If Not File.Exists(request.InstalledFilePath) Then Return PatchResult.Fail("Installed file not found.")
                End If

                If manifest.Entries Is Nothing OrElse manifest.Entries.Count = 0 Then
                    If isDirectoryPatch Then
                        Return PatchResult.Fail("Patch manifest does not contain entries.")
                    End If
                    Return ApplyLegacySingleFile(request, contents, progress, cancellationToken, workDir)
                End If

                If isDirectoryPatch Then
                    Return ApplyDirectoryPatch(request, contents, progress, cancellationToken, workDir)
                End If

                Return ApplySingleFileEntry(request, contents, manifest.Entries(0), progress, cancellationToken, workDir)
            Catch ex As OperationCanceledException
                Return PatchResult.Fail("Operation canceled.")
            Catch ex As Exception
                Return PatchResult.Fail(ex.Message)
            Finally
                If Directory.Exists(extractDir) Then
                    Directory.Delete(extractDir, True)
                End If
                If Directory.Exists(workDir) Then
                    Directory.Delete(workDir, True)
                End If
            End Try
        End Function

        Private Function ApplyLegacySingleFile(request As ApplyPatchRequest, contents As PatchPackageContents, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, workDir As String) As PatchResult
            If String.IsNullOrWhiteSpace(contents.DeltaPath) OrElse Not File.Exists(contents.DeltaPath) Then
                Return PatchResult.Fail("Patch delta not found.")
            End If

            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("verify", 25, "Verifying installed file"))
            Dim currentHash As String = Hashing.ComputeSha256(request.InstalledFilePath)

            If Not String.IsNullOrWhiteSpace(contents.Manifest.OldHash) AndAlso
                Not String.Equals(currentHash, contents.Manifest.OldHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Installed file does not match expected version.")
            End If

            Dim archError As String = ValidateArchitecture(contents.Manifest.Architecture, request.InstalledFilePath)
            If Not String.IsNullOrWhiteSpace(archError) Then
                Return PatchResult.Fail(archError)
            End If

            Dim tempNewFile As String = Path.Combine(workDir, Guid.NewGuid().ToString("N") & Path.GetExtension(request.InstalledFilePath))
            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("apply", 60, "Applying delta"))
            _algorithm.ApplyDelta(request.InstalledFilePath, contents.DeltaPath, tempNewFile)

            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("verify", 80, "Verifying patched file"))
            Dim newHash As String = Hashing.ComputeSha256(tempNewFile)

            If Not String.IsNullOrWhiteSpace(contents.Manifest.NewHash) AndAlso
                Not String.Equals(newHash, contents.Manifest.NewHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Patched file hash mismatch.")
            End If

            If request.DryRun Then
                Return PatchResult.Ok(request.InstalledFilePath, "Dry run completed. No files were changed.")
            End If

            progress?.Report(New PatchProgress("swap", 90, "Replacing file"))
            Dim backupPath As String = request.InstalledFilePath & ".bak"
            Dim swapResult As FileSwapResult = _fileSwap.ReplaceWithBackup(request.InstalledFilePath, tempNewFile, backupPath)
            If swapResult.RebootRequired AndAlso Not request.AllowReboot Then
                Return PatchResult.Fail("Executable is in use. Close the app or allow reboot scheduling.")
            End If

            progress?.Report(New PatchProgress("done", 100, "Patch applied"))
            Return PatchResult.Ok(request.InstalledFilePath, "Patch applied.", swapResult.RebootRequired)
        End Function

        Private Function ApplySingleFileEntry(request As ApplyPatchRequest, contents As PatchPackageContents, entry As PatchEntry, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, workDir As String) As PatchResult
            If entry Is Nothing Then
                Return PatchResult.Fail("Patch entry is missing.")
            End If

            Dim deltaPath As String = ResolvePackageFile(contents, entry.ContentPath, contents.DeltaPath)
            If String.IsNullOrWhiteSpace(deltaPath) Then
                Return PatchResult.Fail("Patch delta not found.")
            End If

            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("verify", 25, "Verifying installed file"))
            Dim currentHash As String = Hashing.ComputeSha256(request.InstalledFilePath)
            Dim expectedHash As String = If(String.IsNullOrWhiteSpace(entry.OldHash), contents.Manifest.OldHash, entry.OldHash)
            If Not String.IsNullOrWhiteSpace(expectedHash) AndAlso
                Not String.Equals(currentHash, expectedHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Installed file does not match expected version.")
            End If

            Dim archError As String = ValidateArchitecture(If(String.IsNullOrWhiteSpace(entry.Architecture), contents.Manifest.Architecture, entry.Architecture), request.InstalledFilePath)
            If Not String.IsNullOrWhiteSpace(archError) Then
                Return PatchResult.Fail(archError)
            End If

            Dim tempNewFile As String = Path.Combine(workDir, Guid.NewGuid().ToString("N") & Path.GetExtension(request.InstalledFilePath))
            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("apply", 60, "Applying delta"))
            _algorithm.ApplyDelta(request.InstalledFilePath, deltaPath, tempNewFile)

            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("verify", 80, "Verifying patched file"))
            Dim newHash As String = Hashing.ComputeSha256(tempNewFile)
            Dim expectedNewHash As String = If(String.IsNullOrWhiteSpace(entry.NewHash), contents.Manifest.NewHash, entry.NewHash)
            If Not String.IsNullOrWhiteSpace(expectedNewHash) AndAlso
                Not String.Equals(newHash, expectedNewHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Patched file hash mismatch.")
            End If

            If request.DryRun Then
                Return PatchResult.Ok(request.InstalledFilePath, "Dry run completed. No files were changed.")
            End If

            progress?.Report(New PatchProgress("swap", 90, "Replacing file"))
            Dim backupPath As String = request.InstalledFilePath & ".bak"
            Dim swapResult As FileSwapResult = _fileSwap.ReplaceWithBackup(request.InstalledFilePath, tempNewFile, backupPath)
            If swapResult.RebootRequired AndAlso Not request.AllowReboot Then
                Return PatchResult.Fail("Executable is in use. Close the app or allow reboot scheduling.")
            End If

            progress?.Report(New PatchProgress("done", 100, "Patch applied"))
            Return PatchResult.Ok(request.InstalledFilePath, "Patch applied.", swapResult.RebootRequired)
        End Function

        Private Function ApplyDirectoryPatch(request As ApplyPatchRequest, contents As PatchPackageContents, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, workDir As String) As PatchResult
            Dim entries As List(Of PatchEntry) = contents.Manifest.Entries
            Dim ordered As List(Of PatchEntry) = entries.
                OrderBy(Function(item) item.Action).
                ThenBy(Function(item) item.RelativePath, StringComparer.OrdinalIgnoreCase).
                ToList()

            Dim total As Integer = ordered.Count
            Dim index As Integer = 0
            Dim rebootRequired As Boolean = False

            For Each entry As PatchEntry In ordered
                cancellationToken.ThrowIfCancellationRequested()
                index += 1
                Dim percent As Integer = 30
                If total > 0 Then
                    percent = 30 + CInt((index / total) * 60)
                End If

                Dim targetPath As String = Path.Combine(request.InstalledFilePath, PatchPathHelper.ToPlatformPath(entry.RelativePath))
                Dim result As PatchResult = ApplyEntry(entry, targetPath, contents, request, progress, cancellationToken, workDir, percent)
                If Not result.Success Then
                    Return result
                End If

                If result.RebootRequired Then
                    rebootRequired = True
                End If
            Next

            Dim message As String = If(request.DryRun, "Dry run completed. No files were changed.", "Patch applied.")
            Return PatchResult.Ok(request.InstalledFilePath, message, rebootRequired)
        End Function

        Private Function ApplyEntry(entry As PatchEntry, targetPath As String, contents As PatchPackageContents, request As ApplyPatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, workDir As String, percent As Integer) As PatchResult
            If entry Is Nothing Then
                Return PatchResult.Fail("Patch entry is missing.")
            End If

            Select Case entry.Action
                Case PatchEntryAction.Add
                    Return ApplyAddEntry(entry, targetPath, contents, request, progress, cancellationToken, percent)
                Case PatchEntryAction.Delete
                    Return ApplyDeleteEntry(entry, targetPath, request, progress, cancellationToken, percent)
                Case PatchEntryAction.Patch
                    Return ApplyPatchEntry(entry, targetPath, contents, request, progress, cancellationToken, workDir, percent)
                Case Else
                    Return PatchResult.Fail("Unsupported patch action.")
            End Select
        End Function

        Private Function ApplyAddEntry(entry As PatchEntry, targetPath As String, contents As PatchPackageContents, request As ApplyPatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, percent As Integer) As PatchResult
            Dim contentPath As String = ResolvePackageFile(contents, entry.ContentPath, Nothing)
            If String.IsNullOrWhiteSpace(contentPath) Then
                Return PatchResult.Fail("Patch content missing for added file: " & entry.RelativePath)
            End If

            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("add", percent, "Adding " & entry.RelativePath))

            If File.Exists(targetPath) Then
                Return PatchResult.Fail("File already exists: " & entry.RelativePath)
            End If

            Dim contentHash As String = Hashing.ComputeSha256(contentPath)
            If Not String.IsNullOrWhiteSpace(entry.NewHash) AndAlso
                Not String.Equals(contentHash, entry.NewHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Added file hash mismatch: " & entry.RelativePath)
            End If

            If request.DryRun Then
                Return PatchResult.Ok(targetPath, "Dry run: add " & entry.RelativePath)
            End If

            Dim swapResult As FileSwapResult = _fileSwap.PlaceFile(targetPath, contentPath)
            If swapResult.RebootRequired AndAlso Not request.AllowReboot Then
                Return PatchResult.Fail("File is in use. Close the app or allow reboot scheduling.")
            End If

            Return PatchResult.Ok(targetPath, "Added " & entry.RelativePath, swapResult.RebootRequired)
        End Function

        Private Function ApplyDeleteEntry(entry As PatchEntry, targetPath As String, request As ApplyPatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, percent As Integer) As PatchResult
            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("delete", percent, "Removing " & entry.RelativePath))

            If Not File.Exists(targetPath) Then
                Return PatchResult.Ok(targetPath, "File already removed: " & entry.RelativePath)
            End If

            Dim archError As String = ValidateArchitecture(entry.Architecture, targetPath)
            If Not String.IsNullOrWhiteSpace(archError) Then
                Return PatchResult.Fail(archError)
            End If

            Dim currentHash As String = Hashing.ComputeSha256(targetPath)
            If Not String.IsNullOrWhiteSpace(entry.OldHash) AndAlso
                Not String.Equals(currentHash, entry.OldHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("File hash mismatch: " & entry.RelativePath)
            End If

            If request.DryRun Then
                Return PatchResult.Ok(targetPath, "Dry run: delete " & entry.RelativePath)
            End If

            Dim swapResult As FileSwapResult = _fileSwap.DeleteFile(targetPath)
            If swapResult.RebootRequired AndAlso Not request.AllowReboot Then
                Return PatchResult.Fail("File is in use. Close the app or allow reboot scheduling.")
            End If

            Return PatchResult.Ok(targetPath, "Removed " & entry.RelativePath, swapResult.RebootRequired)
        End Function

        Private Function ApplyPatchEntry(entry As PatchEntry, targetPath As String, contents As PatchPackageContents, request As ApplyPatchRequest, progress As IProgress(Of PatchProgress), cancellationToken As CancellationToken, workDir As String, percent As Integer) As PatchResult
            If Not File.Exists(targetPath) Then
                Return PatchResult.Fail("File not found: " & entry.RelativePath)
            End If

            Dim deltaPath As String = ResolvePackageFile(contents, entry.ContentPath, Nothing)
            If String.IsNullOrWhiteSpace(deltaPath) Then
                Return PatchResult.Fail("Patch delta missing for file: " & entry.RelativePath)
            End If

            cancellationToken.ThrowIfCancellationRequested()
            progress?.Report(New PatchProgress("patch", percent, "Patching " & entry.RelativePath))

            Dim archError As String = ValidateArchitecture(entry.Architecture, targetPath)
            If Not String.IsNullOrWhiteSpace(archError) Then
                Return PatchResult.Fail(archError)
            End If

            Dim currentHash As String = Hashing.ComputeSha256(targetPath)
            If Not String.IsNullOrWhiteSpace(entry.OldHash) AndAlso
                Not String.Equals(currentHash, entry.OldHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("File hash mismatch: " & entry.RelativePath)
            End If

            Dim tempNewFile As String = Path.Combine(workDir, Guid.NewGuid().ToString("N") & Path.GetExtension(targetPath))
            _algorithm.ApplyDelta(targetPath, deltaPath, tempNewFile)

            Dim newHash As String = Hashing.ComputeSha256(tempNewFile)
            If Not String.IsNullOrWhiteSpace(entry.NewHash) AndAlso
                Not String.Equals(newHash, entry.NewHash, StringComparison.OrdinalIgnoreCase) Then
                Return PatchResult.Fail("Patched file hash mismatch: " & entry.RelativePath)
            End If

            If request.DryRun Then
                Return PatchResult.Ok(targetPath, "Dry run: patch " & entry.RelativePath)
            End If

            Dim backupPath As String = targetPath & ".bak"
            Dim swapResult As FileSwapResult = _fileSwap.ReplaceWithBackup(targetPath, tempNewFile, backupPath)
            If swapResult.RebootRequired AndAlso Not request.AllowReboot Then
                Return PatchResult.Fail("File is in use. Close the app or allow reboot scheduling.")
            End If

            Return PatchResult.Ok(targetPath, "Patched " & entry.RelativePath, swapResult.RebootRequired)
        End Function

        Private Function VerifySignature(request As ApplyPatchRequest, contents As PatchPackageContents) As String
            Dim signaturePresent As Boolean = Not String.IsNullOrWhiteSpace(contents.SignaturePath) AndAlso File.Exists(contents.SignaturePath)
            Dim verificationRequested As Boolean = Not String.IsNullOrWhiteSpace(request.PublicKeyPath)

            If Not signaturePresent AndAlso Not verificationRequested Then
                Return Nothing
            End If

            If Not signaturePresent Then
                Return "Patch signature file is missing."
            End If

            If String.IsNullOrWhiteSpace(request.PublicKeyPath) Then
                Return "Public key path is required to verify the patch signature."
            End If

            If Not File.Exists(request.PublicKeyPath) Then
                Return "Public key file not found."
            End If

            Dim ok As Boolean = SignatureService.VerifyManifest(contents.ManifestPath, contents.SignaturePath, request.PublicKeyPath)
            If Not ok Then
                Return "Patch signature verification failed."
            End If

            Return Nothing
        End Function

        Private Function ResolvePackageFile(contents As PatchPackageContents, contentPath As String, fallbackPath As String) As String
            If Not String.IsNullOrWhiteSpace(contentPath) Then
                Dim fullPath As String = Path.GetFullPath(Path.Combine(contents.ExtractRoot, PatchPathHelper.ToPlatformPath(contentPath)))
                Dim rootFull As String = Path.GetFullPath(contents.ExtractRoot)
                If Not rootFull.EndsWith(Path.DirectorySeparatorChar) Then
                    rootFull &= Path.DirectorySeparatorChar
                End If
                If Not fullPath.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase) Then
                    Throw New InvalidDataException("Patch content path is invalid.")
                End If
                If File.Exists(fullPath) Then
                    Return fullPath
                End If
            End If

            If Not String.IsNullOrWhiteSpace(fallbackPath) AndAlso File.Exists(fallbackPath) Then
                Return fallbackPath
            End If

            Return Nothing
        End Function

        Private Function ValidateArchitecture(expectedArchitecture As String, targetPath As String) As String
            If String.IsNullOrWhiteSpace(expectedArchitecture) OrElse expectedArchitecture = "unknown" Then
                Return Nothing
            End If

            Dim currentArchitecture As String = PeMetadata.GetArchitecture(targetPath)
            If String.IsNullOrWhiteSpace(currentArchitecture) Then
                Return "Executable architecture could not be determined for " & Path.GetFileName(targetPath)
            End If

            If Not String.Equals(currentArchitecture, expectedArchitecture, StringComparison.OrdinalIgnoreCase) Then
                Return "Executable architecture mismatch for " & Path.GetFileName(targetPath)
            End If

            Return Nothing
        End Function
    End Class
End Namespace
