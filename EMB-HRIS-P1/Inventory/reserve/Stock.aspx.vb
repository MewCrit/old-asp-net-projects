Imports System.Data
Imports System.IO

Partial Class Inventory_Stock
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            StocktView()

            ' View
            ReadOffice()
        End If

    End Sub

    Sub LoadProfile()

        Try

            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOffice(hfGuid.Value)

        Catch ex As Exception

        End Try

    End Sub

    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            Dim App As String = a.Propertys
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, App.ToString)

            If hfRole.Value = 0 Then
                btnAdd.Visible = False

            ElseIf hfRole.Value = 1 Then

            Else
                Response.Redirect("~/Portal/Home.aspx")
            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        btnRemove.Visible = False
        hiddenGuid.Text = Guid.NewGuid.ToString
        lblModalTitle.Text = "<i class='fa fa-plus'></i> ADD ITEM"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    End Sub


    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or Inventory.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Inventory/Image/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "myModal2();", True)
            'lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            'lblMessages.ForeColor = System.Drawing.Color.Red
            'MultiView1.ActiveViewIndex = 2
        End Try

    End Function



    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        Try

            Dim fp As String = UploadFile(imgUpload).ToString
            Image1.ImageUrl = fp.ToString
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        Catch ex As Exception

        End Try

    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        StocktView()
    End Sub


    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try

            Stocking.InsertStocks(hiddenGuid.Text.ToString, txtProduct.Text, txtDescription.Text, CInt(txtAvailable.Text), CDec(txtPricing.Text), Image1.ImageUrl.ToString, Now, txtAsoff.Text, hfName.Value, hfName.Value, Now)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
            lblMessages.Text = "Success: <i class='fa fa-check'></i> Successfully Saved to the database. "
            lblMessages.ForeColor = System.Drawing.Color.Green

            txtProduct.Text = String.Empty
            txtDescription.Text = String.Empty
            txtAvailable.Text = String.Empty
            txtPricing.Text = String.Empty
            Image1.ImageUrl = String.Empty
            txtAsoff.Text = String.Empty
            StocktView()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

    End Sub

    Sub StocktView()

        rptProducts.DataSource = Stocking.ReadStock(txtSearch.Text)
        rptProducts.DataBind()


    End Sub

    Sub ReadOffice()
        Dim o As New Personnel
        Dim ds As DataSet = o.BindOffice
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()

    End Sub



    Protected Sub rptProducts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rptProducts.SelectedIndexChanged
        lblModalTitle.Text = "<i class='fa fa-edit'></i> EDIT ITEM"

        Dim item As DataListItem = rptProducts.SelectedItem
        Dim lblhiddenGuid As Label = CType(item.FindControl("hiddenGuid"), Label)
        Dim lblProduct As Label = CType(item.FindControl("lblProduct"), Label)
        Dim lblAvailable As Label = CType(item.FindControl("lblAvailable"), Label)
        Dim lblAsoff As Label = CType(item.FindControl("lblAsoff"), Label)
        Dim lblDescription As Label = CType(item.FindControl("lblDescription"), Label)
        Dim lblPrice As Label = CType(item.FindControl("lblPrice"), Label)
        Dim image1s As Image = CType(item.FindControl("Image1"), Image)

        txtProduct.Text = lblProduct.Text
        txtDescription.Text = lblDescription.Text
        txtAvailable.Text = CType(lblAvailable.Text, Integer)
        txtPricing.Text = String.Format(CType(lblPrice.Text, Decimal), "0.0##")
        txtAsoff.Text = lblAsoff.Text
        Image1.ImageUrl = image1s.ImageUrl.ToString
        hiddenGuid.Text = lblhiddenGuid.Text
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    End Sub


    Protected Sub rptProducts_ItemCommand(source As Object, e As DataListCommandEventArgs)

        If e.CommandName = "Client" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModalz();", True)

            rptProducts.SelectedIndex = e.Item.ItemIndex
            Dim lblGuid As Label = CType(rptProducts.SelectedItem.FindControl("hiddenGuid"), Label)
            Dim lblAvailable As Label = CType(rptProducts.SelectedItem.FindControl("lblAvailable"), Label)

            ItemGuid.Text = lblGuid.Text
            txtAvailableTake.Text = CInt(lblAvailable.Text)

        ElseIf e.CommandName = "ClientList" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModalx();", True)

            rptProducts.SelectedIndex = e.Item.ItemIndex
            Dim lblGuid As Label = CType(rptProducts.SelectedItem.FindControl("hiddenGuid"), Label)
            lblItemGuid.Text = lblGuid.Text
            ReadRequest(lblItemGuid.Text)


        End If

    End Sub

    Sub ReadRequest(Guid As String)

        GVClientRequest.DataSource = Stocking.ReadClientRequest(Guid)
        GVClientRequest.DataBind()

    End Sub


    Protected Sub rptProducts_ItemDataBound(sender As Object, e As DataListItemEventArgs)

        If e.Item.ItemType = ListItemType.Item Then

            Dim btnRequest As LinkButton = CType(e.Item.FindControl("btnRequest"), LinkButton)
            Dim btnEdit As LinkButton = CType(e.Item.FindControl("btnEdit"), LinkButton)

            If hfRole.Value = 0 Then
                btnRequest.Visible = False
                btnEdit.Visible = False
            Else
                btnRequest.Visible = True
                btnEdit.Visible = True

            End If

        ElseIf e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim btnRequest As LinkButton = CType(e.Item.FindControl("btnRequest"), LinkButton)
            Dim btnEdit As LinkButton = CType(e.Item.FindControl("btnEdit"), LinkButton)

            If hfRole.Value = 0 Then
                btnRequest.Visible = False
                btnEdit.Visible = False
            Else
                btnRequest.Visible = True
                btnEdit.Visible = True

            End If
        End If

    End Sub

    Protected Sub btnSaveClient_Click(sender As Object, e As EventArgs) Handles btnSaveClient.Click

        Try

            Stocking.InsertClient(ItemGuid.Text, txtClient.Text, txtEmployeeNo.Text, ddlOffice.SelectedValue.ToString, CInt(txtQuantity.Text), txtRemarks.Text, Now, hfName.Value)
            Stocking.UpdateAvailableStocks(ItemGuid.Text, -CInt(txtQuantity.Text))
            StocktView()

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
            lblMessages.Text = "Success: <i class='fa fa-check'></i> Successfully Saved to the database. "
            lblMessages.ForeColor = System.Drawing.Color.Green


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

    End Sub



    Protected Sub GVClientRequest_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVClientRequest.PageIndex = e.NewPageIndex
        ReadRequest(lblItemGuid.Text)
    End Sub

    Protected Sub GVClientRequest_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then


            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = GVClientRequest.Rows(rowIndex)

            Dim id As Integer = CType(GVClientRequest.Rows(rowIndex).Cells(6).Text, Integer)
            Dim stockGuid As String = GVClientRequest.Rows(rowIndex).Cells(7).Text.ToString
            Dim quantity As Integer = CInt(GVClientRequest.Rows(rowIndex).Cells(4).Text.ToString)

            Stocking.DeleteClientRequest(id)
            Stocking.UpdateAvailableStocks(stockGuid, +CInt(quantity))
            StocktView()

        End If

    End Sub


    Protected Sub GVClientRequest_RowDataBound(sender As Object, e As GridViewRowEventArgs)


        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim btnDelete As LinkButton = CType(e.Row.FindControl("btnDelete"), LinkButton)

            If hfRole.Value = 0 Then
                btnDelete.Visible = False

            Else
                btnDelete.Visible = True

            End If

        End If

    End Sub


    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try

            Stocking.DeleteStock(hiddenGuid.Text)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
            lblMessages.Text = "Success: <i class='fa fa-check'></i> Item Successfully Removed. "
            lblMessages.ForeColor = System.Drawing.Color.Green
            StocktView()

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try
    End Sub



End Class
