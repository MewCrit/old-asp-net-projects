Imports System.Data
Imports QRCoder
Imports System.IO
Imports System.Drawing
Partial Class Users_PurchaseRequest
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") Is Nothing Then
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then

            Dim up As New SeperateLogin
            up = SeperateLogin.UserEmployeeProfile(Session("Name").ToString)
            lbloffice.Text = up.Modules
            lblPayee.Text = up.Name.ToString
            lblRCenter.Text = up.department.ToString
            lblOfficeCode.Value = up.OfficeCode.ToString

        End If

     


        If Not Page.IsPostBack Then
            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(5) {New DataColumn("Qty"), New DataColumn("Unit"), New DataColumn("Description"), New DataColumn("StockNo"), New DataColumn("Cost"), New DataColumn("TotalCost")})
            ViewState("PR") = dt
            Me.PRGrid()
        End If


        If Not Page.IsPostBack Then
            lblTotalEsitmated.Text = "0.00"
            lblTotalQTY.Text = "0"
            GenerateYear()
            ReadPR()
            SignatoryList()
        End If
        

    End Sub

    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        MultiView1.ActiveViewIndex = 1
        Literal1.Text = String.Empty
    End Sub

    Protected Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        MultiView1.ActiveViewIndex = 0
        Literal1.Text = String.Empty
    End Sub

    Protected Sub btnSignatories_Click(sender As Object, e As EventArgs) Handles btnSignatories.Click
        MultiView1.ActiveViewIndex = 2
        Literal1.Text = String.Empty
    End Sub

    Protected Sub btnGoBack2_Click(sender As Object, e As EventArgs) Handles btnGoBack2.Click
        MultiView1.ActiveViewIndex = 0
        Literal1.Text = String.Empty
    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtQuantity.Text = String.Empty And txtUnit.Text = String.Empty Then
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> Please fill out the boxes.")
            sb.Append(" </div>")

            Literal1.Text = sb.ToString
            MultiView1.ActiveViewIndex = 1

        Else
            Dim dt As DataTable = DirectCast(ViewState("PR"), DataTable)

            Dim insertEstimation As String = CType(txtQuantity.Text, Integer) * CType(txtCost.Text, Integer)

            dt.Rows.Add(txtQuantity.Text.Trim(), txtUnit.Text.Trim(), txtDescription.Text.Trim(), txtStockNo.Text.Trim(), txtCost.Text.Trim(), insertEstimation)
            ViewState("PR") = dt
            PRGrid()
            MultiView1.ActiveViewIndex = 1

        End If



    End Sub

    Protected Sub PRGrid()
        GridView1.DataSource = DirectCast(ViewState("PR"), DataTable)
        GridView1.DataBind()
    End Sub


    Sub InsertPR()

        Dim num As String = "1234567890"

        Dim numx As String = num
        Dim length As Integer = 3
        Dim codez As String = String.Empty
        For i As Integer = 0 To length - 1
            Dim character As String = String.Empty
            Do
                Dim index As Integer = New Random().Next(0, numx.Length)
                character = numx.ToCharArray()(index).ToString()
            Loop While codez.IndexOf(character) <> -1
            codez += character
        Next

        Dim codez1 As String = String.Empty
        For i As Integer = 0 To length - 1
            Dim character As String = String.Empty
            Do
                Dim index As Integer = New Random().Next(0, numx.Length)
                character = numx.ToCharArray()(index).ToString()
            Loop While codez1.IndexOf(character) <> -1
            codez1 += character
        Next

        Dim codez2 As String = String.Empty
        For i As Integer = 0 To length - 1
            Dim character As String = String.Empty
            Do
                Dim index As Integer = New Random().Next(0, numx.Length)
                character = numx.ToCharArray()(index).ToString()
            Loop While codez2.IndexOf(character) <> -1
            codez2 += character
        Next

        Dim sg As String = codez.ToString + "-" + codez1.ToString + "-" + codez2.ToString
         

        Dim newID As String = Guid.NewGuid.ToString

        Dim pr As New UserPR
        pr.guid = newID.ToString
        pr.Type = "Purchase Request"
        pr.ReferenceNo = sg.ToString
        pr.PRNo = "None"
        pr.SAIno = "None"
        pr.ALOBSno = "None"
        pr.Payee = lblPayee.Text
        pr.ResponsibilityCenter = lblRCenter.Text
        pr.Particulars = txtParticulars.Text
        ' pr. = lblTotalEsitmated.Text
        pr.TotalQTY = lblTotalQTY.Text
        pr.Total = lblTotalEsitmated.Text
        pr.QR = "Hide"

        If lbloffice.Text.Contains("R0") Then
            pr.Office = lbloffice.Text
        ElseIf lbloffice.Text.Contains("R4") Then
            pr.Office = lbloffice.Text
        ElseIf lbloffice.Text.Contains("R1") Then
            pr.Office = lbloffice.Text
        ElseIf lbloffice.Text.Contains("NCR") Then
            pr.Office = lbloffice.Text
        ElseIf lbloffice.Text.Contains("CAR") Then
            pr.Office = lbloffice.Text
        ElseIf lbloffice.Text.Contains("NIR") Then
            pr.Office = lbloffice.Text
        Else
            pr.Office = "CO"
        End If

        pr.Status = "PENDING"
        pr.Obligated = 0
        pr.CreatedDate = Now
        pr.CreatedBy = lblPayee.Text

        pr.InsertNewPR(pr)

        For Each r As GridViewRow In GridView1.Rows

            Dim qty As Integer = r.Cells(0).Text
            Dim unit As String = r.Cells(1).Text
            Dim description As String = r.Cells(2).Text
            Dim stockno As Integer = r.Cells(3).Text
            Dim cost As Decimal = r.Cells(4).Text
            Dim totalcost As Decimal = r.Cells(5).Text

            UserPR.InsertMultipleItems(newID.ToString, qty, description, stockno, unit, cost, totalcost)

        Next

        Dim code As String = sg.ToString
        Dim qrGenerator As New QRCodeGenerator()
        Dim qrCode As QRCodeGenerator.QRCode = qrGenerator.CreateQrCode(code, QRCodeGenerator.ECCLevel.Q)
        Dim imgBarCode As New System.Web.UI.WebControls.Image()
        imgBarCode.Height = 150
        imgBarCode.Width = 150
        Using bitMap As Bitmap = qrCode.GetGraphic(20)
            Using ms As New MemoryStream()

                bitMap.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                Dim byteImage As Byte() = ms.ToArray()
                ' imgBarCode.ImageUrl = "data:image/png;base64," + Convert.ToBase64String(byteImage)

                UserPR.GenerateQRCode(newID.ToString, sg.ToString, "image/png", byteImage)

            End Using

        End Using


        Dim fup As New UserPR

        If String.IsNullOrEmpty(HyperLink1.NavigateUrl) Then
        Else
            fup.prguid = newID
            fup.FileName = filename.Text
            fup.FileSize = filesize.Text
            fup.FilePath = HyperLink1.NavigateUrl.ToString
            fup.DateUploaded = Now
            fup.UploadNewFile(fup)

        End If

        HyperLink1.NavigateUrl = String.Empty


         
        ReadPR()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
         sb.Append(" <i class='icon fa fa-check'></i> Successfully Submitted Purchase Request ")
        sb.Append(" </div>")

        Literal1.Text = sb.ToString

    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        InsertPR()
    End Sub


    Dim AmountTotal As Decimal = 0
    Dim TotalQuanitity As Integer = 0

    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs)


        If e.Row.RowType = DataControlRowType.DataRow Then

            AmountTotal += Decimal.Parse(e.Row.Cells(5).Text)
            String.Format("0:C", Me.lblTotalEsitmated.Text)
            Me.lblTotalEsitmated.Text = AmountTotal.ToString - 0

            TotalQuanitity += Integer.Parse(e.Row.Cells(0).Text)
            Me.lblTotalQTY.Text = TotalQuanitity.ToString - 0

        End If


    End Sub


    Sub ReadPR()

        Dim rpr As New UserPR
        Dim ds As DataSet = rpr.GetListofPR(txtSearch.Text.Trim, lblRCenter.Text.Trim, ddlYear.SelectedValue)
        Me.GVPurchaseRequest.DataSource = ds.Tables(0)
        Me.GVPurchaseRequest.DataBind()


    End Sub

    Protected Sub OnRowDataBound(sender As Object, e As GridViewRowEventArgs)
         
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(3).Text.Trim = "True" Then
                e.Row.Cells(3).Text = "<span class='badge bg-green'>Active</span>"
            ElseIf e.Row.Cells(3).Text.Trim = "False" Then
                e.Row.Cells(3).Text = "<span class='badge bg-red'>Not Active</span>"
            ElseIf e.Row.Cells(2).Text.Trim = "Left" Then
                e.Row.Cells(2).Text = "<span class='badge bg-blue'>Left</span>"
            ElseIf e.Row.Cells(2).Text.Trim = "Right" Then
                e.Row.Cells(2).Text = "<span class='badge bg-purple'>Right</span>"
            End If
        End If
    End Sub

    Protected Sub GridView1_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("PR"), DataTable)
        dt.Rows(index).Delete()
        ViewState("PR") = dt
        PRGrid()
        MultiView1.ActiveViewIndex = 1
        If GridView1.Rows.Count = 0 Then
            lblTotalQTY.Text = "0"
            lblTotalEsitmated.Text = "0.00"
        End If


    End Sub


    Sub LoadPRprofile()

        Dim pr As New UserPR
        pr = UserPR.PurchaseRequestProfile(lblGUID.Text)
        If Not pr.guid Is Nothing Then

            lblRcenter1.Text = pr.ResponsibilityCenter.ToString
            lblParticulars1.Text = pr.Particulars.ToString
            lblpr1.Text = pr.PRNo.ToString
            lblsai1.Text = pr.SAIno.ToString
            lblalobs1.Text = pr.ALOBSno.ToString
            lbltotalqty1.Text = "Total Quantity: " + "<b>" + pr.TotalQTY.ToString + "<b/>"
            lbltotalcost1.Text = "Total Cost: " + "<b>" + pr.Total.ToString("#,##0.00") + "<b/>"
        End If


    End Sub


    Sub LoadMultipleItems()

        Dim lm As New UserPR
        Dim ds As DataSet = lm.GetMultipleEntries(lblGUID.Text)
        gvMultipleItems.DataSource = ds.Tables(0)
        gvMultipleItems.DataBind()


    End Sub


    Sub SignatoryList()

        Dim lm As New UserPR
        Dim ds As DataSet = lm.GetPRSignatoriesbyOffice(lblOfficeCode.Value)
        gvSignatoryList.DataSource = ds.Tables(0)
        gvSignatoryList.DataBind()


    End Sub

    Sub GenerateYear()

        ddlYear.Items.Add("")
        For i As Integer = 2015 To Year(Now.AddYears(2))
            ddlYear.Items.Add(i.ToString)
        Next

        ddlYear.SelectedItem.Value = Year(Now)
       
    End Sub





    Protected Sub GVPurchaseRequest_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVPurchaseRequest.SelectedIndexChanged

        Literal1.Text = String.Empty
        lblGUID.Text = GVPurchaseRequest.SelectedValue.ToString
        GetSignatories()
        lblReference1.Text = "Reference No. <b>" + GVPurchaseRequest.SelectedRow.Cells(2).Text + "</b>"
        LoadPRprofile()
        LoadMultipleItems()
        GetComments()
         RetrieveQR()
        mp3.Show()

    End Sub

    Sub GetComments()

        Dim ss As New PurchaseRequest
        Dim ds As DataSet = ss.ReadComments(lblGUID.Text)
        Me.GVRemark.DataSource = ds.Tables(0)
        GVRemark.DataBind()


    End Sub
    Protected Sub btnSave1_Click(sender As Object, e As EventArgs) Handles btnSave1.Click

        Dim pr As New UserPR
        pr.Name = txtName.Text
        pr.Designation = txtDesignation.Text

        If lbloffice.Text.Contains("R0") Then
            pr.unit = lbloffice.Text
        ElseIf lbloffice.Text.Contains("R4") Then
            pr.unit = lbloffice.Text
        ElseIf lbloffice.Text.Contains("R1") Then
            pr.unit = lbloffice.Text
        ElseIf lbloffice.Text.Contains("NCR") Then
            pr.unit = lbloffice.Text
        ElseIf lbloffice.Text.Contains("CAR") Then
            pr.unit = lbloffice.Text
        ElseIf lbloffice.Text.Contains("NIR") Then
            pr.unit = lbloffice.Text
        Else
            pr.unit = "CO"
        End If

        pr.Office = lbloffice.Text
        pr.Direction = ddlDirection.SelectedItem.Text
        pr.CreatedBy = lblPayee.Text
        pr.CreatedDate = Now
        pr.Active = 1
        pr.AddNewSignatory(pr)
        Me.SignatoryList()
        MultiView1.ActiveViewIndex = 2

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved new Signatory.")
        sb.Append(" </div>")

        Literal1.Text = sb.ToString

    End Sub


    Protected Sub gvSignatoryList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSignatoryList.SelectedIndexChanged

        lblid1.Text = gvSignatoryList.SelectedValue.ToString
        txtName1.Text = gvSignatoryList.SelectedRow.Cells(0).Text
        txtDesignation1.Text = gvSignatoryList.SelectedRow.Cells(1).Text
        ddlDirection1.SelectedItem.Text = gvSignatoryList.SelectedRow.Cells(2).Text

        If gvSignatoryList.SelectedRow.Cells(3).Text = "<span class='badge bg-red'>Not Active</span>" Then
            CheckBox1.Checked = 0
        Else
            CheckBox1.Checked = 1
        End If

        mp5.Show()
        MultiView1.ActiveViewIndex = 2
    End Sub



    Sub GetSignatories()

        Try
            Dim gs As New UserPR
            gs = UserPR.GetSignatoryPlace(lblOfficeCode.Value, "Right")
            lblrightName.Text = "<b>" + gs.Name.ToString + "<b/>"
            lblrightdesignation.Text = gs.Designation.ToString


            Dim gs1 As New UserPR
            gs1 = UserPR.GetSignatoryPlace(lblOfficeCode.Value, "Left")
            lblleftName.Text = "<b>" + gs1.Name.ToString + "<b/>"
            lblleftdesignation.Text = gs1.Designation.ToString
        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-close'></i> Your signatory is Incomplete.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString
        End Try




    End Sub



    Protected Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged


        mp5.Show()
    End Sub



    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Dim pr As New UserPR
        pr.id = lblid1.Text
        pr.Name = txtName1.Text
        pr.Designation = txtDesignation1.Text
        pr.Direction = ddlDirection1.SelectedItem.Text
        pr.Active = CheckBox1.Checked
        pr.EditSignatory(pr)

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Edited Signatory.")
        sb.Append(" </div>")

        Literal1.Text = sb.ToString
        SignatoryList()
        MultiView1.ActiveViewIndex = 2
    End Sub

    Protected Sub btnDeletePR_Click(sender As Object, e As EventArgs) Handles btnDeletePR.Click

    End Sub



    Protected Sub bnDelete2_Click(sender As Object, e As EventArgs) Handles bnDelete2.Click

        If lblpr1.Text = "None" Then
            Dim pr As New UserPR
            pr.DeletePR(lblGUID.Text.ToString)

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted PR")
            sb.Append(" </div>")

            Literal1.Text = sb.ToString
            ReadPR()
        Else

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-close'></i> This PR has already have a number it can't be deleted.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString


        End If


    End Sub

    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

    End Sub

    Protected Sub btnRemove1_Click(sender As Object, e As EventArgs) Handles btnRemove1.Click

        Dim pr As New UserPR
        pr.DeleteSignatory(CType(lblid1.Text, Integer))

        SignatoryList()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Signatory")
        sb.Append(" </div>")
        MultiView1.ActiveViewIndex = 2
        Literal1.Text = sb.ToString
    End Sub



    Private Function UploadFile(ByVal fu As FileUpload) As String

        If String.IsNullOrEmpty(fu.FileName) Or UserPR.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-close'></i> The Format of your file is not allowed.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString

        Else

            Dim sGUID As String = Guid.NewGuid.ToString
            Dim sGUIDPath As String = "~/PlanningTool-AFD/Extra/" + fu.FileName + "-" + Guid.NewGuid.ToString
            fu.SaveAs(MapPath(sGUIDPath.ToString))
            Return sGUIDPath.ToString


        End If

    End Function



    Protected Sub btnUploads_Click(sender As Object, e As EventArgs) Handles btnUploads.Click

        HyperLink1.NavigateUrl = UploadFile(fu1).ToString
        Me.filename.Text = fu1.FileName.ToString
        Me.filesize.Text = fu1.FileContent.Length.ToString

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Uploaded")
        sb.Append(" </div>")
        MultiView1.ActiveViewIndex = 1
        Literal1.Text = sb.ToString
    End Sub

    Protected Sub GVPurchaseRequest_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            If e.Row.Cells(4).Text.Trim = "RETURN" Then
                e.Row.Cells(4).Text = "<span class='badge bg-blue'>Return</span>"
            ElseIf e.Row.Cells(4).Text.Trim = "PENDING" Then
                e.Row.Cells(4).Text = "<span class='badge bg-yellow'>Pending</span>"
            ElseIf e.Row.Cells(4).Text.Trim = "APPROVED" Then
                e.Row.Cells(4).Text = "<span class='badge bg-green'>Approved</span>"
            Else
                e.Row.Cells(4).Text = "<span class='badge bg-purple'>" + e.Row.Cells(4).Text + "</span>"
            End If
        End If

    End Sub

 


    Sub RetrieveQR()

        Dim qr As New UserPR
        qr = UserPR.RetrieveQrCode(lblGUID.Text)
        Image1.ImageUrl = qr.Data.ToString

    End Sub



    Protected Sub ddlYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlYear.SelectedIndexChanged
        ReadPR()
    End Sub



End Class
