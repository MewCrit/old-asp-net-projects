Imports Microsoft.VisualBasic
Imports System.IO

Public Class MyControls


    Public Shared Function CheckFileType(ByVal fileName As String) As Boolean
        Dim ext As String = Path.GetExtension(fileName)
        Select Case ext.ToLower()
            Case ".xls"
                Return True
            Case ".xlsx"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Public Shared Function CheckImage(ByVal fileName As String) As Boolean
        Dim ext As String = Path.GetExtension(fileName)
        Select Case ext.ToLower()
            Case ".jpeg"
                Return True
            Case ".jpg"
                Return True
            Case ".png"
                Return True
            Case ".bmp"
                Return True
            Case Else
                Return False
        End Select
    End Function

End Class
