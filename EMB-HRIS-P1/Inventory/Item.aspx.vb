
Imports System.IO

Partial Class Inventory_Item
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            ItemProfile()
            LoadTransactions(Request.QueryString("id").ToString)

        End If
        Page.Header.Title = lblItemName.Text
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


    '<!------------- Item Profile ---------------------> 
    Sub ItemProfile()


        Dim si As New StockInventory
        si = StockInventory.ReadCardDetails(Request.QueryString("id").ToString)

        StockCode.Text = si.StockCode.ToString
        StockAmount.Text = si.Amount.ToString
        Product.Text = si.Product.ToString
        Unit.Text = si.unit.ToString
        Description.Text = si.Description.ToString
        Image1.ImageUrl = si.FilePath.ToString
        FileSize.Text = si.FileSize.ToString

        lblItemName.Text = si.Product.ToString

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



    '<!------------- Edit Stock ---------------------> 
    Protected Sub btnSaveStock_Click(sender As Object, e As EventArgs) Handles btnSaveStock.Click
        Try

            Dim s As New StockInventory

            s.Guid = Request.QueryString("id").ToString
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

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Successfully Saved!"
            lblMessages.ForeColor = System.Drawing.Color.Green


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try
    End Sub



    '<!------------- Add new Stock ---------------------> 
    Protected Sub btnAddStock_Click(sender As Object, e As EventArgs) Handles btnAddStock.Click
        Try
            Dim stockId As String = Guid.NewGuid.ToString

            Dim st As New StockInventory

            ' Stock Transaction
            st.Guid = stockId.ToString
            st.StockGuid = Request.QueryString("id").ToString
            st.StockCode = StockCode.Text
            st.TransactionDate = Now.ToString
            st.TransactAmount = CDec(txtAmount.Text)
            st.Quantity = +CInt(txtQuantity.Text)
            st.RequestedBy = hfName.Value
            st.RequestedOffice = hfOffice.Value
            st.RequestedDate = Now
            st.Accepted = 1
            ' Stock Add
            st.Transactguid = stockId.ToString
            st.Remarks = txtRemarks.Text
            st.Quantity = +CInt(txtQuantity.Text)
            st.DateAdded = Now.ToString
            st.AddedBy = hfName.Value
            st.InsertStockTransaction(st, "add")

            txtQuantity.Text = String.Empty
            txtRemarks.Text = String.Empty
            LoadTransactions(Request.QueryString("id").ToString)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Successfully Saved."
            lblMessages.ForeColor = System.Drawing.Color.Green


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try
    End Sub


    '<!------------- Load Stock Transactions ---------------------> 
    Sub LoadTransactions(Guid As String)
        GVTransaction.DataSource = StockInventory.ReadStockTransaction(Guid)
        GVTransaction.DataBind()
    End Sub

    '<!------------- Transaction Paging ---------------------> 
    Protected Sub GVTransaction_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVTransaction.PageIndex = e.NewPageIndex
        LoadTransactions(Request.QueryString("id").ToString)
    End Sub


    '<!------------- Transaction Footer ---------------------> 
    Dim total As Decimal = 0
    Dim totalsQuantity As Integer = 0
    Protected Sub GVTransaction_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            ' Transaction
            Dim lblTotalTransaction As Label = CType(e.Row.FindControl("TransactAmount"), Label)
            total += CDec(lblTotalTransaction.Text)

            ' Quantity
            Dim Quantity As Label = CType(e.Row.FindControl("Quantity"), Label)
            totalsQuantity += CInt(Quantity.Text)

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
            Dim TotalTransactAmount As Label = CType(e.Row.FindControl("TotalTransactAmount"), Label)
            TotalTransactAmount.Text = total
            Dim TotalQuantity As Label = CType(e.Row.FindControl("TotalQuantity"), Label)
            TotalQuantity.Text = totalsQuantity
        End If

    End Sub

    '<!------------- Delete Item --------------------->  
    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

        Dim si As New StockInventory
        si.DeleteCard(Request.QueryString("id").ToString)
        Response.Redirect("Stock.aspx")


    End Sub



End Class
