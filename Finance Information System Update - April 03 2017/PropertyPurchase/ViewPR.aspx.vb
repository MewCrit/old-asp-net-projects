Imports System.Data


Partial Class PropertyPurchase_ViewPR
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") IsNot Nothing Then
            Name.Text = Session("Name").ToString()
        Else
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If


        If Not Page.IsPostBack Then


            Dim sl As New SeperateLogin
            sl = SeperateLogin.UserProf(Session("Name").ToString)
            If Not sl.Name Is Nothing Then
                Me.Email.Text = sl.Email.ToString
                Me.Unit.Text = sl.Modules.ToString
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString
                Me.Office1.Text = sl.office.ToString

            End If
            
            End If

         If Not Page.IsPostBack Then
            LoadPRprofile()

            LoadMultipleItems()
            '  GetSignatories()
            LoadAttachments()
            GetComments()
            RetrieveQR()
        End If



    End Sub


    Sub LoadMultipleItems() 
        Dim lm As New PurchaseRequest
        Dim ds As DataSet = lm.GetMultipleEntries(Request.QueryString("guid").ToString)
        gvMultipleItems.DataSource = ds.Tables(0)
        gvMultipleItems.DataBind() 
    End Sub

    Sub LoadPRprofile() 
        Dim pr As New PurchaseRequest
        pr = PurchaseRequest.PurchaseRequestProfile(Request.QueryString("guid").ToString)
        If Not pr.guid Is Nothing Then 
            lblRcenter1.Text = pr.ResponsibilityCenter.ToString
            lblParticulars1.Text = pr.Particulars.ToString
            lblpr1.Text = pr.PRNo.ToString
            lblsai1.Text = pr.SAIno.ToString
            lblalobs1.Text = pr.ALOBSno.ToString
            lblReference1.Text = "  Reference No#  &nbsp; " + pr.ReferenceNo.ToString
            lbltotalqty1.Text = "Total Quantity: " + "<b>" + pr.TotalQTY.ToString + "<b/>"
            lbltotalcost1.Text = "Total Cost: " + "<b>" + pr.Total.ToString("#,##0.00") + "<b/>"

            If pr.Status = "PENDING" Then
                lblStatus.Text = "<span class='badge bg-yellow'>Pending</span>"
            ElseIf pr.Status = "APPROVED" Then
                lblStatus.Text = "<span class='badge bg-green'>Approved</span>"
            ElseIf pr.Status = "RETURN" Then
                lblStatus.Text = "<span class='badge bg-blue'>Returned</span>"
            ElseIf pr.Status = "Bidding".Trim Then
                lblStatus.Text = "<span class='badge bg-violet'>Bidding</span>"

            End If


        End If
    End Sub


    Sub GetSignatories()

        Try


            Dim gs As New PurchaseRequest
            gs = PurchaseRequest.GetSignatoryPlace(lblRcenter1.Text, "Right")
            lblrightName.Text = "<b>" + gs.Name.ToString + "<b/>"
            lblrightdesignation.Text = gs.Designation.ToString


            Dim gs1 As New PurchaseRequest
            gs1 = PurchaseRequest.GetSignatoryPlace(lblRcenter1.Text, "Left")
            lblleftName.Text = "<b>" + gs1.Name.ToString + "<b/>"
            lblleftdesignation.Text = gs1.Designation.ToString
        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-close'></i> Signatory is Incomplete.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString
        End Try




    End Sub
     
    
    Protected Sub btnSave1_Click(sender As Object, e As EventArgs) Handles btnSave1.Click
        Try
            PurchaseRequest.AddNewPRNumber(Request.QueryString("guid").ToString, txtPRNumber.Text)
            PurchaseRequest.UpdatePRStatus(Request.QueryString("guid").ToString, "APPROVED")

            LoadPRprofile()

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb1.Append(" <i class='icon fa fa-close'></i> PR Number Sucessfully Added.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString


        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb1.Append("  <i class='icon fa fa-check'></i> " + ex.Message.ToString + "")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString
        End Try
    End Sub

    Protected Sub btnRevertPRNumber_Click(sender As Object, e As EventArgs) Handles btnRevertPRNumber.Click

        PurchaseRequest.AddNewPRNumber(Request.QueryString("guid").ToString, "PR Removed")
        PurchaseRequest.UpdatePRStatus(Request.QueryString("guid").ToString, "RETURN")
        LoadPRprofile()
        Dim sb1 As New StringBuilder
        sb1.Append(" <div class='alert alert-success alert-dismissable'>")
        sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
         sb1.Append(" <i class='icon fa fa-check'></i> PR Number Removed Sucessfully.")
        sb1.Append(" </div>")

        Literal1.Text = sb1.ToString
    End Sub


    Sub LoadAttachments()

        Dim la As New PurchaseRequest
        Dim ds As DataSet = la.getAllAttachments(Request.QueryString("guid").ToString)
        Me.GVAttachments.DataSource = ds.Tables(0)
        GVAttachments.DataBind()


    End Sub

    Sub GetComments()

        Dim ss As New PurchaseRequest
        Dim ds As DataSet = ss.ReadComments(Request.QueryString("guid").ToString)
        Me.GVRemark.DataSource = ds.Tables(0)
        GVRemark.DataBind()


    End Sub
     
    Protected Sub btnSave2_Click(sender As Object, e As EventArgs) Handles btnSave2.Click
        PurchaseRequest.AddComments(Request.QueryString("guid").ToString, Name.Text, txtRemarks.Text, txtDate.Text, Now)
        PurchaseRequest.UpdatePRStatus(Request.QueryString("guid").ToString, ddlStatus.SelectedItem.Text)
        txtDate.Text = String.Empty
        txtRemarks.Text = String.Empty
        GetComments()

        Dim sb1 As New StringBuilder
        sb1.Append(" <div class='alert alert-success alert-dismissable'>")
        sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
         sb1.Append(" <i class='icon fa fa-check'></i> Remark Posted.")
        sb1.Append(" </div>")

        Literal1.Text = sb1.ToString

    End Sub



    Protected Sub GVRemark_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            PurchaseRequest.DeleteComment(e.CommandArgument)
            GetComments()

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-check'></i> Remark Deleted.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString
        End If

    End Sub

    Sub RetrieveQR()

        'Dim qr As New PurchaseRequest
        'qr = PurchaseRequest.RetrieveQrCode(Request.QueryString("guid").ToString)
        'Image1.ImageUrl = qr.Data.ToString

    End Sub

    Protected Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        Dim pck As New Reporting
        Response.BinaryWrite(pck.PRDraft(Request.QueryString("guid").ToString).GetAsByteArray())
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=Purchase_Request-" + Guid.NewGuid.ToString + ".xlsx")

    End Sub
End Class
