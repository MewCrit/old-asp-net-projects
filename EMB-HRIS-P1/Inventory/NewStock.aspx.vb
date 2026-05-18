
Imports System.IO

Partial Class Inventory_NewStock
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then

            LoadProfile()
            ApplicationAccess()
        End If

    End Sub


    '<!------------- Load User Profile ---------------------> 
    Sub LoadProfile()

        Try

            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)

        Catch ex As Exception

        End Try

    End Sub


    '<!------------- Application Access ---------------------> 
    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            Dim App As String = a.Propertys
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, App.ToString)

            If hfRole.Value = 0 Then
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 1 Then

            Else

            End If

        Catch ex As Exception

        End Try

    End Sub


    '<!------------- Save new stock card ---------------------> 
    Protected Sub btnSaveStock_Click(sender As Object, e As EventArgs) Handles btnSaveStock.Click
        Try

            Dim s As New StockInventory

            s.Guid = Guid.NewGuid.ToString
            s.StockCode = StockCode.Text
            s.FilePath = Image1.ImageUrl.ToString
            s.FileSize = FileSize.Text
            s.Product = Product.Text
            s.Amount = CDec(StockAmount.Text)
            s.unit = Unit.Text
            s.Description = Description.Text
            s.CreatedBy = hfName.Value
            s.CreatedDate = Now
            s.Editedby = hfName.Value
            s.EditedDate = Now
            s.InsertCard(s)

            Response.Redirect("Stock.aspx")


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try
    End Sub


    '<!------------- File Validation ---------------------> 
    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or Inventory.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Inventory/stockImage/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try

    End Function


    '<!------------- Upload file path ---------------------> 
    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        Image1.ImageUrl = UploadFile(FileUpload1).ToString
        FileSize.Text = FileUpload1.FileContent.Length / 100
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)

    End Sub


End Class
