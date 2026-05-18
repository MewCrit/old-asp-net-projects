
Imports System.IO

Partial Class Inventory_MyItem
    Inherits System.Web.UI.Page


    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            ReadAttachments()
        End If

        Page.Header.Title = Product.Text

    End Sub

    '<!------------- User Profile ---------------------> 
    Sub LoadProfile()

        Try
            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOffice(hfGuid.Value)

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
                btnEdit.Visible = False
                ItemProfile()

            ElseIf hfRole.Value = 1 Then
                MultiView1.ActiveViewIndex = 0

                ' Admin Databinding

                GVEmployeeView()
                StatusView()
                OtherStatusView()
                GetAccountCode()
                GenerateYear()
                ItemProfile()
                EditProfile()


            Else
                Response.Redirect("~/Portal/Home.aspx")

            End If

        Catch ex As Exception

        End Try

    End Sub



    '<!------------- Displays Item Profile ---------------------> 
    Sub ItemProfile()

        Dim ip As New Inventory
        ip = Inventory.GetItemProfile(Request.QueryString("guid").ToString)
        If Not ip.guid Is Nothing Then

            ' Item
            lblPropertyNumber.Text = "Property Number - " + ip.PropertyNumber.ToString
            PropertyNumber.Text = ip.PropertyNumber.ToString
            lblitem.Text = ip.Product.ToString
            Product.Text = ip.Product.ToString
            Article.Text = ip.Article.ToString
            Price.Text = ip.Price.ToString("#,##.00")
            Years.Text = ip.Article.ToString
            unit.Text = ip.unit.ToString
            Status.Text = ip.Status.ToString

            If Status.Text = "Serviceable" Then
                Status.Text = "<label class='bg-green badge'>&nbsp;Serviceable&nbsp;</label>"

            ElseIf Status.Text = "Unserviceable" Then
                Status.Text = "<label class='bg-yellow badge'>&nbsp;Unserviceable&nbsp;</label>"
            Else
                Status.Text = "<label class='bg-red badge'>&nbsp;" + Status.Text + "&nbsp;</label>"
            End If

            AccountCode.Text = ip.AccountCode.ToString
            DateAcquired.Text = ip.DateAcquired.ToString.Replace("12:00:00 AM", " ")
            SerialNumber.Text = ip.SerialNumber.ToString
            ModelNumber.Text = ip.ModelNumber.ToString
            OtherStatus.Text = ip.OtherStatus.ToString
            LifeCycle.Text = ip.LifeCycle.ToString + " years"
            Description.Text = ip.Description.ToString
            Fullname.Text = ip.FullName.ToString
            IDNo.Text = ip.IDno.ToString
            Office.Text = ip.Office.ToString

            ' Item Photo
            ItemImage.ImageUrl = ip.FilePath.ToString

        End If

    End Sub

    '<!------------- Display for Edit Item Profile ---------------------> 
    Sub EditProfile()

        Dim ip As New Inventory
        ip = Inventory.GetItemProfile(Request.QueryString("guid").ToString)
        If Not ip.guid Is Nothing Then

            ' Item
            txtPropertyNumber.Text = ip.PropertyNumber.ToString
            txtProduct.Text = ip.Product.ToString
            txtArticle.Text = ip.Article.ToString
            txtPricing.Text = ip.Price
            ddlYear.SelectedItem.Text = ip.Year.ToString
            ddlUnit.SelectedItem.Text = ip.unit.ToString
            ddlStatus.SelectedItem.Text = ip.Status.ToString

            ddlAccountCode.SelectedItem.Text = ip.AccountCode.ToString
            txtAcquired.Text = ip.DateAcquired.ToString.Replace("12:00:00 AM", " ")
            txtSerial.Text = ip.SerialNumber.ToString
            txtModel.Text = ip.ModelNumber.ToString
            ddlOtherStatus.SelectedItem.Text = ip.OtherStatus.ToString
            txtLife.Text = ip.LifeCycle.ToString
            txtDescription.Text = ip.Description.ToString

            txtEmployee.Text = ip.FullName.ToString
            txtIdNo.Text = ip.IDno.ToString
            txtOffice.Text = ip.Office.ToString
            lblUserID.Text = ip.UserId.ToString

            ' Item Photo
            Image1.ImageUrl = ip.FilePath.ToString
            lblFilePath.Text = ip.FilePath.ToString
            lblFileSize.Text = ip.FileSize.ToString
            lblFileName.Text = ip.FileName.ToString
        End If

    End Sub



    '<!------------- File Validation ---------------------> 
    Private Function UploadFileAttachments(ByVal fu As FileUpload) As String

        If String.IsNullOrEmpty(fu.FileName) Or Records.PropertyCheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

        Else
            Dim sGUIDPath As String = "~/Inventory/ItemAttach/" + Guid.NewGuid.ToString + "-" + fu.FileName
            fu.SaveAs(MapPath(sGUIDPath.ToString))
            Return sGUIDPath.ToString
        End If

    End Function


    '<!------------- Displaying all Employees ---------------------> 
    Sub GVEmployeeView()

        GVEmployee.DataSource = Inventory.GetEmployee
        GVEmployee.DataBind()

    End Sub


    '<!------------- Bind Status ---------------------> 
    Sub StatusView()

        ddlStatus.DataSource = Inventory.GetStatus
        ddlStatus.DataTextField = "Status"
        ddlStatus.DataBind()

    End Sub

    '<!------------- Bind Other Status ---------------------> 
    Sub OtherStatusView()

        ddlOtherStatus.DataSource = Inventory.GetOtherStatus
        ddlOtherStatus.DataTextField = "OtherStatuses"
        ddlOtherStatus.DataBind()

    End Sub

    '<!------------- Generate Year ---------------------> 
    Sub GenerateYear()

        Me.ddlYear.Items.Add("")

        For i As Integer = 1975 To Year(Now)
            Me.ddlYear.Items.Add(i)
        Next

        Me.ddlYear.SelectedValue = Year(Now)

    End Sub

    '<!------------- Binding Account Codes ---------------------> 
    Sub GetAccountCode()

        Me.ddlAccountCode.DataSource = Inventory.GetAccountCode
        ddlAccountCode.DataTextField = "Description"
        ddlAccountCode.DataValueField = "AccountCode"
        Me.ddlAccountCode.DataBind()

    End Sub

    '<!------------- Generate Year ---------------------> 
    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Open Attachment Modal (*NotUsed) ---------------------> 
    Protected Sub btnAttachment_Click(sender As Object, e As EventArgs) Handles btnAttachment.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "atchModal();", True)

    End Sub

    '<!------------- Select an Employee ---------------------> 
    Protected Sub GVEmployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEmployee.SelectedIndexChanged
        lblUserID.Text = GVEmployee.SelectedRow.Cells(1).Text
        txtEmployee.Text = GVEmployee.SelectedRow.Cells(3).Text
        txtIdNo.Text = GVEmployee.SelectedRow.Cells(2).Text
        txtOffice.Text = GVEmployee.SelectedRow.Cells(4).Text

        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Upload File ---------------------> 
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
            MultiView1.ActiveViewIndex = 1
        End Try

    End Function

    '<!------------- Save Edit Item ---------------------> 
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Dim gd As String = Request.QueryString("guid").ToString
            Inventory.InsertNewItem(gd.ToString, txtPropertyNumber.Text, lblUserID.Text, txtEmployee.Text, txtIdNo.Text, txtOffice.Text, txtArticle.Text, txtProduct.Text, CType(txtPricing.Text, Decimal), ddlYear.SelectedValue, ddlUnit.SelectedItem.Text, ddlStatus.SelectedItem.Text, txtAcquired.Text, ddlAccountCode.SelectedItem.Text, txtSerial.Text, txtModel.Text, txtDescription.Text, ddlOtherStatus.SelectedItem.Text, CType(txtLife.Text, Integer), hfName.Value, Now, hfName.Value, Now)
            Inventory.InsertPhoto(gd.ToString, lblFileName.Text, lblFilePath.Text, lblFileSize.Text)

            MultiView1.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Success: <i class='fa fa-check'></i> Successfully added to the database. "
            lblMessages.ForeColor = System.Drawing.Color.Green
            ItemProfile()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1
        End Try

    End Sub

    '<!------------- Remove Item ---------------------> 
    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Inventory.DeleteItem(Request.QueryString("guid").ToString)
        Response.Redirect("Home.aspx")
    End Sub
    '<!------------- Upload FilePath ---------------------> 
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
            MultiView1.ActiveViewIndex = 1
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1
        End Try
    End Sub


    '<!------------- Save File ---------------------> 
    Protected Sub btnUploads_Click(sender As Object, e As EventArgs) Handles btnUploads.Click
        Try
            Dim fp As String = UploadFileAttachments(FuAttach).ToString
            Dim fs As String = FuAttach.FileContent.Length / 100
            Dim fn As String = FuAttach.FileName.ToString

            Inventory.InsertNewFile(Request.QueryString("guid").ToString, fn.ToString, fs.ToString, fp.ToString, Now.ToString)
            MultiView1.ActiveViewIndex = 1
            ReadAttachments()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1
        End Try

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "atchModal();", True)
    End Sub


    '<!-------------  Bind Attachments ---------------------> 
    Sub ReadAttachments()
        GVAttachments.DataSource = Inventory.GetAttachments
        GVAttachments.DataBind()

    End Sub

    '<!-------------  Remove Attachments --------------------->  
    Protected Sub GVAttachments_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            Inventory.DeleteFile(CType(e.CommandArgument, Integer))
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "atchModal();", True)
        End If
    End Sub



End Class
