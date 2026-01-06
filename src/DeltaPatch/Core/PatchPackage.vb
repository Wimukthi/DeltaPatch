Option Strict On
Option Explicit On

Imports System.IO
Imports System.IO.Compression

Namespace DeltaPatch.Core
    Public Class PatchPackage
        Public Const ManifestName As String = "manifest.json"
        Public Const DeltaName As String = "delta.bin"
        Public Const SignatureName As String = "signature.sig"

        Public Shared Sub Create(manifest As PatchManifest, packageFiles As IEnumerable(Of PatchPackageFile), outputPatchPath As String, Optional signaturePath As String = Nothing, Optional manifestPathOverride As String = Nothing)
            If manifest Is Nothing Then Throw New ArgumentNullException(NameOf(manifest))
            If String.IsNullOrWhiteSpace(outputPatchPath) Then Throw New ArgumentException("Output patch path is required.", NameOf(outputPatchPath))
            If packageFiles Is Nothing Then Throw New ArgumentNullException(NameOf(packageFiles))

            Dim tempDir As String = Path.Combine(Path.GetTempPath(), "DeltaPatch_" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tempDir)

            Dim outputDir As String = Path.GetDirectoryName(outputPatchPath)
            If Not String.IsNullOrWhiteSpace(outputDir) AndAlso Not Directory.Exists(outputDir) Then
                Directory.CreateDirectory(outputDir)
            End If

            Try
                Dim manifestPath As String = manifestPathOverride
                If String.IsNullOrWhiteSpace(manifestPath) Then
                    manifestPath = Path.Combine(tempDir, ManifestName)
                    PatchManifest.Save(manifest, manifestPath)
                End If

                If File.Exists(outputPatchPath) Then
                    File.Delete(outputPatchPath)
                End If

                Using archive As ZipArchive = ZipFile.Open(outputPatchPath, ZipArchiveMode.Create)
                    archive.CreateEntryFromFile(manifestPath, ManifestName)
                    For Each fileItem As PatchPackageFile In packageFiles
                        If fileItem Is Nothing Then
                            Continue For
                        End If
                        If String.IsNullOrWhiteSpace(fileItem.SourcePath) OrElse String.IsNullOrWhiteSpace(fileItem.PackagePath) Then
                            Continue For
                        End If
                        If Not File.Exists(fileItem.SourcePath) Then
                            Throw New FileNotFoundException("Package file not found.", fileItem.SourcePath)
                        End If
                        archive.CreateEntryFromFile(fileItem.SourcePath, fileItem.PackagePath)
                    Next
                    If Not String.IsNullOrWhiteSpace(signaturePath) AndAlso File.Exists(signaturePath) Then
                        archive.CreateEntryFromFile(signaturePath, SignatureName)
                    End If
                End Using
            Finally
                If Directory.Exists(tempDir) Then
                    Directory.Delete(tempDir, True)
                End If
            End Try
        End Sub

        Public Shared Function Open(patchPath As String, extractDirectory As String) As PatchPackageContents
            If String.IsNullOrWhiteSpace(patchPath) Then Throw New ArgumentException("Patch path is required.", NameOf(patchPath))
            If String.IsNullOrWhiteSpace(extractDirectory) Then Throw New ArgumentException("Extract directory is required.", NameOf(extractDirectory))

            If Directory.Exists(extractDirectory) Then
                Directory.Delete(extractDirectory, True)
            End If
            Directory.CreateDirectory(extractDirectory)

            ZipFile.ExtractToDirectory(patchPath, extractDirectory)

            Dim manifestPath As String = Path.Combine(extractDirectory, ManifestName)
            Dim deltaPath As String = Path.Combine(extractDirectory, DeltaName)
            Dim signaturePath As String = Path.Combine(extractDirectory, SignatureName)

            If Not File.Exists(manifestPath) Then Throw New FileNotFoundException("Patch manifest not found.", manifestPath)

            Dim contents As New PatchPackageContents With {
                .Manifest = PatchManifest.Load(manifestPath),
                .ManifestPath = manifestPath,
                .DeltaPath = If(File.Exists(deltaPath), deltaPath, Nothing),
                .SignaturePath = If(File.Exists(signaturePath), signaturePath, Nothing),
                .ExtractRoot = extractDirectory
            }
            Return contents
        End Function
    End Class

    Public Class PatchPackageContents
        Public Property Manifest As PatchManifest
        Public Property ManifestPath As String
        Public Property DeltaPath As String
        Public Property SignaturePath As String
        Public Property ExtractRoot As String
    End Class

    Public Class PatchPackageFile
        Public Property SourcePath As String
        Public Property PackagePath As String
    End Class
End Namespace
