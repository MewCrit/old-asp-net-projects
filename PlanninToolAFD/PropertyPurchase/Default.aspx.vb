Imports QRCoder
Imports System.IO
Imports System.Drawing
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Partial Class PropertyPurchase_Default
    Inherits System.Web.UI.Page


    Private Shared ConString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim code As String = "Panget Mo Batch"
        Dim qrGenerator As New QRCodeGenerator()
        Dim qrCode As QRCodeGenerator.QRCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q)
        Dim imgBarCode As New System.Web.UI.WebControls.Image()
        imgBarCode.Height = 250
        imgBarCode.Width = 250
        Using bitMap As Bitmap = qrCode.GetGraphic(20)
            Using ms As New MemoryStream()

                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                Dim byteImage As Byte() = ms.ToArray()
                imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage)


                Dim con As New SqlConnection(ConString.ToString)
                Dim cmd As New SqlCommand

                cmd.Connection = con
                cmd.CommandText = "INSERT INTO OfficePurchaseRequestQR(prguid, ContentType, Data) VALUES(@prguid, @ContentType, @Data)"
                cmd.Parameters.AddWithValue("@prguid", Guid.NewGuid.ToString)
                cmd.Parameters.AddWithValue("@ContentType", "image/png")
                cmd.Parameters.AddWithValue("@Data", byteImage)


                Using con
                    con.Open()
                    cmd.ExecuteNonQuery()

                    con.Close()

                End Using



            End Using
            plBarCode.Controls.Add(imgBarCode)
        End Using

        RetrieveQR()

    End Sub


    Sub RetrieveQR()

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePurchaseRequestQR WHERE prguid='83655eb8-dd93-4d63-92ea-e4de43d3007e' "


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read

                Dim bytes As Byte() = DirectCast(reader("Data"), Byte())
                Dim s64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                Image1.ImageUrl = Convert.ToString("data:image/png;base64,") & s64String

            End While
            con.Close() 
        End Using

    End Sub



End Class
