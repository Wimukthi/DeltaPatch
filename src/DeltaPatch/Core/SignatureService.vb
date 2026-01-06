Option Strict On
Option Explicit On

Imports System.IO
Imports System.Security.Cryptography
Imports System.Security.Cryptography.X509Certificates
Imports System.Text

Namespace DeltaPatch.Core
    Public Module SignatureService
        Public Const DefaultAlgorithm As String = "RSA-SHA256"

        Public Sub SignManifest(manifestPath As String, signaturePath As String, privateKeyPath As String, password As String)
            If String.IsNullOrWhiteSpace(manifestPath) Then Throw New ArgumentException("Manifest path is required.", NameOf(manifestPath))
            If String.IsNullOrWhiteSpace(signaturePath) Then Throw New ArgumentException("Signature path is required.", NameOf(signaturePath))
            If String.IsNullOrWhiteSpace(privateKeyPath) Then Throw New ArgumentException("Private key path is required.", NameOf(privateKeyPath))

            Dim manifestBytes As Byte() = File.ReadAllBytes(manifestPath)
            Using rsa As RSA = LoadPrivateKey(privateKeyPath, password)
                Dim signature As Byte() = rsa.SignData(manifestBytes, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                Dim signatureBase64 As String = Convert.ToBase64String(signature)
                File.WriteAllText(signaturePath, signatureBase64, Encoding.ASCII)
            End Using
        End Sub

        Public Function VerifyManifest(manifestPath As String, signaturePath As String, publicKeyPath As String) As Boolean
            If String.IsNullOrWhiteSpace(manifestPath) Then Throw New ArgumentException("Manifest path is required.", NameOf(manifestPath))
            If String.IsNullOrWhiteSpace(signaturePath) Then Throw New ArgumentException("Signature path is required.", NameOf(signaturePath))
            If String.IsNullOrWhiteSpace(publicKeyPath) Then Throw New ArgumentException("Public key path is required.", NameOf(publicKeyPath))

            Dim manifestBytes As Byte() = File.ReadAllBytes(manifestPath)
            Dim signatureBase64 As String = File.ReadAllText(signaturePath).Trim()
            Dim signature As Byte() = Convert.FromBase64String(signatureBase64)

            Using rsa As RSA = LoadPublicKey(publicKeyPath)
                Return rsa.VerifyData(manifestBytes, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
            End Using
        End Function

        Private Function LoadPrivateKey(keyPath As String, password As String) As RSA
            Dim extension As String = Path.GetExtension(keyPath).ToLowerInvariant()
            If extension = ".pfx" OrElse extension = ".p12" Then
                Dim passwordValue As String = If(password, String.Empty)
                Dim cert As X509Certificate2 = X509CertificateLoader.LoadPkcs12FromFile(keyPath, passwordValue, X509KeyStorageFlags.Exportable, Nothing)
                Dim rsa As RSA = cert.GetRSAPrivateKey()
                If rsa Is Nothing Then Throw New InvalidOperationException("Private key not found in certificate.")
                Return rsa
            End If

            Dim pem As String = File.ReadAllText(keyPath, Encoding.ASCII)
            Dim rsaKey As RSA = RSA.Create()
            If String.IsNullOrWhiteSpace(password) Then
                rsaKey.ImportFromPem(pem)
            Else
                rsaKey.ImportFromEncryptedPem(pem, password)
            End If
            Return rsaKey
        End Function

        Private Function LoadPublicKey(keyPath As String) As RSA
            Dim extension As String = Path.GetExtension(keyPath).ToLowerInvariant()
            If extension = ".cer" OrElse extension = ".crt" OrElse extension = ".pfx" OrElse extension = ".p12" Then
                Dim cert As X509Certificate2
                If extension = ".pfx" OrElse extension = ".p12" Then
                    cert = X509CertificateLoader.LoadPkcs12FromFile(keyPath, String.Empty, X509KeyStorageFlags.DefaultKeySet, Nothing)
                Else
                    cert = X509CertificateLoader.LoadCertificateFromFile(keyPath)
                End If
                Dim rsa As RSA = cert.GetRSAPublicKey()
                If rsa Is Nothing Then Throw New InvalidOperationException("Public key not found in certificate.")
                Return rsa
            End If

            Dim pem As String = File.ReadAllText(keyPath, Encoding.ASCII)
            Dim rsaKey As RSA = RSA.Create()
            rsaKey.ImportFromPem(pem)
            Return rsaKey
        End Function
    End Module
End Namespace
