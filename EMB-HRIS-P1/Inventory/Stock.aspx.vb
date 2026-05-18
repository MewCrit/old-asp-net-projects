
Imports System.Data
Imports System.IO

Partial Class Inventory_Stock
    Inherits System.Web.UI.Page




    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 1

        If Not Page.IsPostBack Then

            LoadProfile()
            ApplicationAccess()
            StocksInventory()
            GetMyRequestList()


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
                MultiView1.ActiveViewIndex = 0
            ElseIf hfRole.Value = 1 Then
                MultiView1.ActiveViewIndex = 1
            Else
                Response.Redirect("NotFound.aspx")
            End If

        Catch ex As Exception

        End Try

    End Sub



    '<!------------- Reading Stock Cards ---------------------> 
    Sub StocksInventory()


        Dim stock As New StockInventory
        Me.GvStockCards.DataSource = stock.ReadCard(Trim(txtSearchStock.Text))
        GvStockCards.DataBind()

        GVStockRequest.DataSource = stock.ReadCard(Trim(txtSearch1.Text))
        GVStockRequest.DataBind()

    End Sub








    '<!------------- GridView Stock RowCommands ---------------------> 
    Protected Sub GvStockCards_RowCommand(sender As Object, e As GridViewCommandEventArgs)


    End Sub


    '<!------------- Select a Stock for Editing ---------------------> 
    Protected Sub GvStockCards_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GvStockCards.SelectedIndexChanged
        Response.Redirect("Item.aspx?id=" + GvStockCards.SelectedValue.ToString)

    End Sub


    '<!------------- Search Stock ---------------------> 
    Protected Sub btnSearch1_Click(sender As Object, e As EventArgs) Handles btnSearch1.Click
        MultiView1.ActiveViewIndex = 0
        StocksInventory()
    End Sub


    '<!------------- Select Stock ---------------------> 
    Protected Sub GVStockRequest_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVStockRequest.SelectedIndexChanged
        MultiView1.ActiveViewIndex = 0
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal3();", True)
        lblStockGuid.Text = GVStockRequest.SelectedValue.ToString

    End Sub

    '<!------------- Search Stock ---------------------> 
    Protected Sub btnSearchStock_Click(sender As Object, e As EventArgs) Handles btnSearchStock.Click
        StocksInventory()
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Search Stock ---------------------> 
    Protected Sub txtSearchStock_TextChanged(sender As Object, e As EventArgs) Handles txtSearchStock.TextChanged
        StocksInventory()
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Search Stock ---------------------> 
    Protected Sub txtSearch1_TextChanged(sender As Object, e As EventArgs) Handles txtSearch1.TextChanged
        StocksInventory()
        MultiView1.ActiveViewIndex = 0
    End Sub


    '<!------------- Redirects you to List of Requests ---------------------> 
    Protected Sub btnListRequest_Click(sender As Object, e As EventArgs) Handles btnListRequest.Click
        MultiView1.ActiveViewIndex = 2

    End Sub

    '<!------------- Go back to First View ---------------------> 
    Protected Sub btnBack1_Click(sender As Object, e As EventArgs) Handles btnBack1.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Save New Request ---------------------> 
    Protected Sub btnSaveRequest_Click(sender As Object, e As EventArgs) Handles btnSaveRequest.Click

        Try

            Dim stockId As String = Guid.NewGuid.ToString

            Dim st As New StockInventory

            ' Stock Transaction
            st.Guid = stockId.ToString
            st.StockGuid = lblStockGuid.Text
            st.StockCode = ""
            st.TransactionDate = Now.ToString
            st.TransactAmount = 0
            st.Quantity = -CInt(StockQuantity.Text)
            st.RequestedBy = hfName.Value
            st.RequestedOffice = hfOffice.Value
            st.RequestedDate = Now
            st.Accepted = 0

            ' Stock Remarks
            st.Transactguid = stockId.ToString
            st.Name = hfName.Value
            st.EmployeeNo = StockEmployeeNo.Text
            st.Office = hfOffice.Value
            st.Remarks = StockRemarks.Text
            st.CreatedDate = Now.ToString
            st.InsertStockTransaction(st, "request")

            GetMyRequestList()

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Successfully Saved."
            lblMessages.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 0

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 0
        End Try

    End Sub

    '<!------------- Gets Clients List of request ---------------------> 
    Sub GetMyRequestList()

        Me.GVMyRequestList.DataSource = StockInventory.MyListofRequest(hfOffice.Value, Trim(txtSearchMyRequest.Text))
        GVMyRequestList.DataBind()

        GVRequestList.DataSource = StockInventory.MyListofRequest(Trim(txtSearchRequest.Text))
        GVRequestList.DataBind()


    End Sub
    '<!------------- Search Clients List of request ---------------------> 
    Protected Sub btnSearchMyRequest_Click(sender As Object, e As EventArgs) Handles btnSearchMyRequest.Click
        GetMyRequestList()
        MultiView1.ActiveViewIndex = 3
    End Sub

    '<!------------- Gets Clients List of request ---------------------> 
    Protected Sub btnMyStock_Click(sender As Object, e As EventArgs) Handles btnMyStock.Click
        MultiView1.ActiveViewIndex = 3
        lblMyOffice.Text = hfOffice.Value + " list of Stock request"
        GetMyRequestList()
    End Sub


    '<!------------- Check / Close Icons ---------------------> 
    Protected Sub GVMyRequestList_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(4).Text = "False" Then
                e.Row.Cells(4).Text = "<i class='fa fa-close' style='color:red'></i>"
            Else
                e.Row.Cells(4).Text = "<i class='fa fa-check' style='color:green'></i>"
            End If
        End If

    End Sub





    '<!------------- ??? ---------------------> 
    Protected Sub GVRequestList_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Actions" Then



        End If

    End Sub


    '<!------------- Editing Transaction ---------------------> 
    Protected Sub btnEditTransact_Click(sender As Object, e As EventArgs) Handles btnEditTransact.Click

        Try

            For Each row As GridViewRow In Me.GVRequestList.Rows
                StockInventory.UpdateQuantity(row.Cells(7).Text, CInt(CType(row.FindControl("Quantity"), TextBox).Text))
            Next
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Successfully Saved."
            lblMessages.ForeColor = System.Drawing.Color.Green

            MultiView1.ActiveViewIndex = 2
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2
        End Try

    End Sub

    '<!------------- Selecting The Requet List ---------------------> 
    Protected Sub GVRequestList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVRequestList.SelectedIndexChanged

        Dim clientRequest As String = GVRequestList.SelectedRow.Cells(4).Text

        If clientRequest = "<i class='fa fa-close' style='color:red'></i>" Then
            StockInventory.ApprovedTransaction(GVRequestList.SelectedRow.Cells(7).Text, 1)
        Else
            StockInventory.ApprovedTransaction(GVRequestList.SelectedRow.Cells(7).Text, 0)
        End If
        GetMyRequestList()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblMessages.Text = "Successfully Saved."
        lblMessages.ForeColor = System.Drawing.Color.Green

        MultiView1.ActiveViewIndex = 2
    End Sub

    '<!------------- Request Paging ---------------------> 
    Protected Sub GVRequestList_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        Me.GVMyRequestList.PageIndex = e.NewPageIndex
        GetMyRequestList()
        MultiView1.ActiveViewIndex = 2
    End Sub



    '<!------------- Search Client ---------------------> 
    Protected Sub btnSearchRequest_Click(sender As Object, e As EventArgs) Handles btnSearchRequest.Click
        MultiView1.ActiveViewIndex = 2
        GetMyRequestList()
    End Sub




End Class
