Imports System.Drawing
Imports System.IO
Imports Spire.Barcode

Partial Class Dotx_PrintDisposition
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            Repeater1.DataSource = Dotx.PrintDisposition(HttpContext.Current.User.Identity.Name.ToString())
            Repeater1.DataBind()
        End If




    End Sub





    Protected Sub Repeater1_ItemDataBound(sender As Object, e As RepeaterItemEventArgs)
        If e.Item.ItemType = ListItemType.Item Then

            Dim Label1 As Label = CType(e.Item.FindControl("Label1"), Label)
            Label1.Visible = False
            Dim barCode As String = Label1.Text
            Dim imgBarCode As New System.Web.UI.WebControls.Image()

            Using bitMap As New Bitmap(barCode.Length * 10, 30)

                Using g1 As Graphics = Graphics.FromImage(bitMap)

                    Dim oFont As New Font("IDAutomationHC39M", 12)
                    Dim point As New PointF(2.0F, 2.0F)
                    Dim blackBrush As New SolidBrush(Color.Black)
                    Dim whiteBrush As New SolidBrush(Color.White)
                    g1.FillRectangle(whiteBrush, 0, 0, bitMap.Width, bitMap.Height)
                    g1.DrawString("*" & barCode & "*", oFont, blackBrush, point)

                End Using

                Using ms As New MemoryStream()
                    bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                    Dim byteImage As Byte() = ms.ToArray()
                    Convert.ToBase64String(byteImage)
                    imgBarCode.ImageUrl = "data:image/png;base64," & Convert.ToBase64String(byteImage)
                End Using

            End Using



            Dim Panel1 As Panel = CType(e.Item.FindControl("Panel1"), Panel)
            Panel1.Controls.Add(imgBarCode)



        ElseIf e.Item.ItemType = ListItemType.AlternatingItem Then

            Dim Label1 As Label = CType(e.Item.FindControl("Label1"), Label)
            Label1.Visible = False
            Dim barCode As String = Label1.Text
            Dim imgBarCode As New System.Web.UI.WebControls.Image()

            Using bitMap As New Bitmap(barCode.Length * 10, 30)

                Using g1 As Graphics = Graphics.FromImage(bitMap)

                    Dim oFont As New Font("IDAutomationHC39M", 12)
                    Dim point As New PointF(2.0F, 2.0F)
                    Dim blackBrush As New SolidBrush(Color.Black)
                    Dim whiteBrush As New SolidBrush(Color.White)
                    g1.FillRectangle(whiteBrush, 0, 0, bitMap.Width, bitMap.Height)
                    g1.DrawString("*" & barCode & "*", oFont, blackBrush, point)

                End Using

                Using ms As New MemoryStream()
                    bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                    Dim byteImage As Byte() = ms.ToArray()
                    Convert.ToBase64String(byteImage)
                    imgBarCode.ImageUrl = "data:image/png;base64," & Convert.ToBase64String(byteImage)
                End Using

            End Using



            Dim Panel1 As Panel = CType(e.Item.FindControl("Panel1"), Panel)
            Panel1.Controls.Add(imgBarCode)


        End If

    End Sub



End Class
