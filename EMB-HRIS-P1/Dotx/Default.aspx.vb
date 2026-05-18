
Partial Class Dotx_Default
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


    End Sub





    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Then

            Else
                'System.Threading.Thread.Sleep(1000)
                'Dim r As System.IO.BinaryReader = New System.IO.BinaryReader(fu.PostedFile.InputStream)
                'Dim fileclass As String = String.Empty
                'Dim Buffer As New Byte
                'Buffer = r.ReadByte()
                'fileclass = Buffer.ToString
                'Buffer = r.ReadByte()
                'fileclass += Buffer.ToString

                'If fileclass <> "3780" Then
                '    Throw New Exception("The attachment should be in pdf with file size not larger than 5MB.")
                'End If

                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "C:\Dotx_Document\CMS\" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs((sGUIDPath.ToString))

                Return sGUIDPath.ToString
            End If

        Catch ex As Exception

        End Try

    End Function


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim c As String = UploadFile(FileUpload1).ToString
        Label1.Text = c.ToString

    End Sub





End Class
