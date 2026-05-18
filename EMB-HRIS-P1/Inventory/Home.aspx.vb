
Imports System.Data
Imports System.IO

Partial Class Inventory_Home
    Inherits System.Web.UI.Page




    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.ActiveViewIndex = 1

        If Not Page.IsPostBack Then

            LoadProfile()
            GetAccountCode()
            GenerateYear()
            ApplicationAccess()
            ReadAttachments()

        End If


    End Sub


    '<!------------- User Profile ---------------------> 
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

                btnAddNewItem.Visible = False
                MultiView1.ActiveViewIndex = 1

                GVMyItemView()


            ElseIf hfRole.Value = 1 Then

                btnAddNewItem.Visible = True
                MultiView1.ActiveViewIndex = 0

                ' Admin Databinding
                GVEmployeeView()
                GetPropertyItems()
                StatusView()
                OtherStatusView()
                GVMyItemView()

            Else
                Response.Redirect("~/Portal/Home.aspx")

            End If

        Catch ex As Exception

        End Try

    End Sub


    '<!------------- Search ---------------------> 
    Protected Sub SearchBox_TextChanged(sender As Object, e As EventArgs) Handles SearchBox.TextChanged
        GetPropertyItems()
        MultiView1.ActiveViewIndex = 0

    End Sub


    '<!------------- Bind Property Items ---------------------> 
    Sub GetPropertyItems()
        GVItems.DataSource = Inventory.DisplayAllItems(Trim(SearchBox.Text), ddlAccountCodeS.SelectedValue.ToString)
        GVItems.DataBind() '
    End Sub


    '<!------------- View Clients Item ---------------------> 
    Sub GVMyItemView()
        GVMyItem.DataSource = Inventory.DisplayMyItems(hfGuid.Value)
        GVMyItem.DataBind()
    End Sub


    '<!------------- View Employees ---------------------> 
    Sub GVEmployeeView()

        GVEmployee.DataSource = Inventory.GetEmployee
        GVEmployee.DataBind()

    End Sub

    '<!------------- Bind Status of Item  ---------------------> 
    Sub StatusView()

        ddlStatus.DataSource = Inventory.GetStatus
        ddlStatus.DataTextField = "Status"
        ddlStatus.DataBind()

    End Sub

    '<!------------- Bind Other Status of Item   ---------------------> 
    Sub OtherStatusView()

        ddlOtherStatus.DataSource = Inventory.GetOtherStatus
        ddlOtherStatus.DataTextField = "OtherStatuses"
        ddlOtherStatus.DataBind()

    End Sub


    '<!------------- Generate Year  ---------------------> 
    Sub GenerateYear()

        Me.ddlYear.Items.Add("")

        For i As Integer = 1975 To Year(Now)
            Me.ddlYear.Items.Add(i)
        Next

        Me.ddlYear.SelectedValue = Year(Now)

    End Sub


    '<!------------- Account Code Binding ---------------------> 
    Sub GetAccountCode()

        Me.ddlAccountCode.DataSource = Inventory.GetAccountCode
        ddlAccountCode.DataTextField = "Description"
        ddlAccountCode.DataValueField = "AccountCode"
        Me.ddlAccountCode.DataBind()


        Me.ddlAccountCodeS.DataSource = Inventory.GetAccountCode
        ddlAccountCodeS.DataTextField = "Description"
        ddlAccountCodeS.DataValueField = "AccountCode"
        Me.ddlAccountCodeS.DataBind()


    End Sub


    '<!------------- Redirects you to Add new Item --------------------->  
    Protected Sub btnAddNewItem_Click(sender As Object, e As EventArgs) Handles btnAddNewItem.Click
        MultiView1.ActiveViewIndex = 2

    End Sub

    '<!------------- ??? --------------------->  
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        MultiView1.ActiveViewIndex = 2
    End Sub


    '<!------------- Read Attachments --------------------->  
    Sub ReadAttachments()

        GVAttachments.DataSource = Records.GetAttachments
        GVAttachments.DataBind()

    End Sub

    '<!------------- Select Employee from Add New Item --------------------->  
    Protected Sub GVEmployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEmployee.SelectedIndexChanged

        lblUserID.Text = GVEmployee.SelectedRow.Cells(1).Text
        txtEmployee.Text = GVEmployee.SelectedRow.Cells(3).Text
        txtIdNo.Text = GVEmployee.SelectedRow.Cells(2).Text
        txtOffice.Text = GVEmployee.SelectedRow.Cells(4).Text

        MultiView1.ActiveViewIndex = 2
    End Sub



    '<!------------- Upload Image for Item --------------------->  
    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Try
            If String.IsNullOrEmpty(FileUpload1.ToString) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
                lblMessages.Text = "Please Upload an Image File eg: .png, .jpeg, .bmp ."
                lblMessages.ForeColor = System.Drawing.Color.Red
            Else

                Dim fp As String = UploadFile(FileUpload1).ToString
                Image1.ImageUrl = fp.ToString
                lblFilePath.Text = fp.ToString
                lblFileName.Text = FileUpload1.FileName.ToString
                lblFileSize.Text = FileUpload1.FileContent.Length / 100

            End If
            MultiView1.ActiveViewIndex = 2
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2
        End Try

    End Sub


    '<!------------- File Validation --------------------->  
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
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2
        End Try

    End Function


    '<!------------- Save Item --------------------->  
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try
            Dim gd As String = Guid.NewGuid.ToString
            Inventory.InsertNewItem(gd.ToString, txtPropertyNumber.Text, lblUserID.Text, txtEmployee.Text, txtIdNo.Text, txtOffice.Text, txtArticle.Text, txtProduct.Text, CType(txtPricing.Text, Decimal), ddlYear.SelectedValue, ddlUnit.SelectedItem.Text, ddlStatus.SelectedItem.Text, txtAcquired.Text, ddlAccountCode.SelectedItem.Text, txtSerial.Text, txtModel.Text, txtDescription.Text, ddlOtherStatus.SelectedItem.Text, CType(txtLife.Text, Integer), hfName.Value, Now, hfName.Value, Now)
            Inventory.InsertPhoto(gd.ToString, lblFileName.Text, lblFilePath.Text, lblFileSize.Text)
            RefreshBox()
            MultiView1.ActiveViewIndex = 2
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Success: <i class='fa fa-check'></i> Successfully added to the database. "
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2
        End Try

    End Sub


    '<!------------- Clear Add New Item Form --------------------->  
    Sub RefreshBox()

        Image1.ImageUrl = String.Empty
        lblFilePath.Text = String.Empty
        lblFileName.Text = String.Empty
        lblFileSize.Text = String.Empty
        txtPropertyNumber.Text = String.Empty
        lblUserID.Text = String.Empty
        txtEmployee.Text = String.Empty
        txtIdNo.Text = String.Empty
        txtOffice.Text = String.Empty
        txtArticle.Text = String.Empty
        txtProduct.Text = String.Empty
        txtPricing.Text = String.Empty
        txtAcquired.Text = String.Empty
        txtSerial.Text = String.Empty
        txtModel.Text = String.Empty
        txtDescription.Text = String.Empty
        txtLife.Text = String.Empty

    End Sub

    '<!------------- Returns to Admin View --------------------->  
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        MultiView1.ActiveViewIndex = 0
    End Sub


    '<!------------- Item Paging --------------------->  
    Protected Sub GVItems_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVItems.PageIndex = e.NewPageIndex
        GetPropertyItems()
    End Sub

    '<!------------- Status Color Code --------------------->  
    Protected Sub GVItems_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(4).Text = "Serviceable" Then
                e.Row.Cells(4).Text = "<label class='bg-green badge'>&nbsp;Serviceable&nbsp;</label>"
            ElseIf e.Row.Cells(4).Text = "Unserviceable" Then
                e.Row.Cells(4).Text = "<label class='bg-yellow badge'>&nbsp;Unserviceable&nbsp;</label>"
            Else
                e.Row.Cells(4).Text = "<label class='bg-red badge'>&nbsp;" + e.Row.Cells(4).Text + "&nbsp;</label>"
            End If

        End If
    End Sub

    '<!------------- Search an Item --------------------->  
    Protected Sub Search_Click(sender As Object, e As EventArgs) Handles Search.Click
        GetPropertyItems()
        MultiView1.ActiveViewIndex = 0
    End Sub

    '<!------------- Filter per AccountCodes (*Not Used) --------------------->  
    Protected Sub ddlAccountCodeS_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccountCodeS.SelectedIndexChanged
        Me.GetPropertyItems()
        MultiView1.ActiveViewIndex = 0
    End Sub


    '<!------------- Display my own Items --------------------->  
    Protected Sub btnMyItems_Click(sender As Object, e As EventArgs) Handles btnMyItems.Click
        MultiView1.ActiveViewIndex = 1
    End Sub


    '<!------------- Admin Select Item --------------------->  
    Protected Sub GVItems_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVItems.SelectedIndexChanged
        Response.Redirect("MyItem.aspx?guid=" + GVItems.SelectedValue.ToString)
    End Sub

    '<!------------- Clients Select Item --------------------->  
    Protected Sub GVMyItem_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVMyItem.SelectedIndexChanged
        Response.Redirect("MyItem.aspx?guid=" + GVMyItem.SelectedValue.ToString)
    End Sub


    '<!------------- Open Attachment Modal (*Not Used) --------------------->  
    Protected Sub btnlistofAttachments_Click(sender As Object, e As EventArgs) Handles btnlistofAttachments.Click
        MultiView1.ActiveViewIndex = 1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal1();", True)
    End Sub





End Class
