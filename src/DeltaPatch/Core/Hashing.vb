Option Strict On
Option Explicit On

Imports System.IO
Imports System.Security.Cryptography

Namespace DeltaPatch.Core
    Public Module Hashing
        Public Function ComputeSha256(path As String) As String
            Using stream As FileStream = File.OpenRead(path)
                Using sha As SHA256 = SHA256.Create()
                    Dim hash As Byte() = sha.ComputeHash(stream)
                    Return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant()
                End Using
            End Using
        End Function
    End Module
End Namespace
