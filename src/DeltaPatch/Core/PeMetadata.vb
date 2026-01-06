Option Strict On
Option Explicit On

Imports System.IO

Namespace DeltaPatch.Core
    Public Module PeMetadata
        Public Function GetArchitecture(path As String) As String
            If String.IsNullOrWhiteSpace(path) OrElse Not File.Exists(path) Then
                Return Nothing
            End If

            Try
                Using stream As FileStream = File.OpenRead(path)
                    Using reader As New BinaryReader(stream)
                        If stream.Length < &H40 Then
                            Return Nothing
                        End If

                        stream.Seek(&H3C, SeekOrigin.Begin)
                        Dim peOffset As Integer = reader.ReadInt32()
                        If peOffset <= 0 OrElse peOffset > stream.Length - 6 Then
                            Return Nothing
                        End If

                        stream.Seek(peOffset, SeekOrigin.Begin)
                        Dim signature As Integer = reader.ReadInt32()
                        If signature <> &H4550 Then
                            Return Nothing
                        End If

                        Dim machine As UShort = reader.ReadUInt16()
                        Select Case machine
                            Case &H14C
                                Return "x86"
                            Case &H8664
                                Return "x64"
                            Case &HAA64
                                Return "arm64"
                            Case &H1C4
                                Return "arm"
                            Case Else
                                Return "unknown"
                        End Select
                    End Using
                End Using
            Catch
                Return Nothing
            End Try
        End Function
    End Module
End Namespace
