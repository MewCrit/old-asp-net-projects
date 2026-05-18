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
                Me.Office.Text = sl.office.ToString
                Me.Date.Text = sl.DateRegistered.ToString
                Me.Office1.Text = sl.office.ToString

            End If
            Dim lb As String = Office.Text.ToString.Trim()

            If lb = "CO" Then
                Me.Office.Text = "Central Office"

                ElseIf lb = "R01" Then
                    Me.Office.Text = "Region1"
                ElseIf lb = "R02" Then
                    Me.Office.Text = "Region2"
                ElseIf lb = "R03" Then
                    Me.Office.Text = "Region3"
                ElseIf lb = "R4A" Then
                    Me.Office.Text = "Region4"
                ElseIf lb = "R4B" Then
                    Me.Office.Text = "Region4"
                ElseIf lb = "R05" Then
                    Me.Office.Text = "Region5"
                ElseIf lb = "R06" Then
                    Me.Office.Text = "Region6"
                ElseIf lb = "R07" Then
                    Me.Office.Text = "Region7"
                ElseIf lb = "R08" Then
                    Me.Office.Text = "Region8"
                ElseIf lb = "R09" Then
                    Me.Office.Text = "Region9"
                ElseIf lb = "R10" Then
                    Me.Office.Text = "Region10"
                ElseIf lb = "R11" Then
                    Me.Office.Text = "Region11"
                ElseIf lb = "R12" Then
                    Me.Office.Text = "Region12"
                ElseIf lb = "R13" Then
                    Me.Office.Text = "Region13"
                ElseIf lb = "R4A" Then
                    Me.Office.Text = "Region4A"
                ElseIf lb = "R4B" Then
                    Me.Office.Text = "Region4B"
                ElseIf lb = "NCR" Then
                    Me.Office.Text = "National Capital Region"
                ElseIf lb = "CAR" Then
                    Me.Office.Text = "Cordillera Administrative Region"
                ElseIf lb = "NIR" Then
                    Me.Office.Text = "Negros Island Region"
                End If
            End If

         If Not Page.IsPostBack Then
            LoadPRprofile()

            LoadMultipleItems()
            GetSignatories()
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


            Dim lb As String = String.Empty

            If lblRcenter1.Text = "Statistics & Information Systems Management Section" Then
                lb = "SISMS"
            ElseIf lblRcenter1.Text = "Planning, Policy & Program Development Division" Then
                lb = "PPPDD"
            ElseIf lblRcenter1.Text = "Climate Change Division" Then
                lb = "CCD"
            ElseIf lblRcenter1.Text = "Pollution Adjudication Board" Then
                lb = "PAB"
            ElseIf lblRcenter1.Text = "Environmental Impact Assessment & Management Division" Then
                lb = "EIAMD"
            ElseIf lblRcenter1.Text = "Solid Waste Mgt. Division" Then
                lb = "SWMD"
            ElseIf lblRcenter1.Text = "Environmental Education and Information Divison" Then
                lb = "EEID"
            ElseIf lblRcenter1.Text = "Administrative & Finance Division" Then
                lb = "AFD"
            ElseIf lblRcenter1.Text = "Office of the Director" Then
                lb = "OD"
            ElseIf lblRcenter1.Text = "Office of the Assistant Director" Then
                lb = "OAD"
            ElseIf lblRcenter1.Text = "Environment Quality Division" Then
                lb = "EQD"
            ElseIf lblRcenter1.Text = "Water Quality Management Section" Then
                lb = "WQMS"
            ElseIf lblRcenter1.Text = "Air Quality Management Section" Then
                lb = "AQMS"
            ElseIf lblRcenter1.Text = "Chemical Management Section" Then
                lb = "CMS"
            ElseIf lblRcenter1.Text = "HazWaste Management Section" Then
                lb = "HWMS"
            ElseIf lblRcenter1.Text = "Environmental Compliance Assistance Center" Then
                lb = "ECAC"
            ElseIf lblRcenter1.Text = "Environmental Research & Laboratory Services Division" Then
                lb = "RDD"
            ElseIf lblRcenter1.Text = "Philippine Environment Partnership Program" Then
                lb = "PEPP"
            ElseIf lblRcenter1.Text = "Manila Bay Office" Then
                lb = "MBO"
            ElseIf lblRcenter1.Text = "Legal Division" Then
                lb = "LD"
            ElseIf lblRcenter1.Text = "Manila Bay Office" Then
                lb = "MBO"
            ElseIf lblRcenter1.Text = "Cashier" Then
                lb = "AFD-Cashier"
            ElseIf lblRcenter1.Text = "Budget" Then
                lb = "AFD-Budget"
            ElseIf lblRcenter1.Text = "Accounting" Then
                lb = "AFD-Accounting"
            ElseIf lblRcenter1.Text = "Records" Then
                lb = "AFD-Records"
            ElseIf lblRcenter1.Text = "Personnel" Then
                lb = "AFD-Personnel"
            ElseIf lblRcenter1.Text = "Property" Then
                lb = "AFD-Property"
            ElseIf lblRcenter1.Text = "Region1" Then
                lb = "R01"
            ElseIf lblRcenter1.Text = "Region2" Then
                lb = "R02"
            ElseIf lblRcenter1.Text = "Region3" Then
                lb = "R03"
            ElseIf lblRcenter1.Text = "Region4A" Then
                lb = "R4A"
            ElseIf lblRcenter1.Text = "Region4B" Then
                lb = "R4B"
            ElseIf lblRcenter1.Text = "Region5" Then
                lb = "R05"
            ElseIf lblRcenter1.Text = "Region6" Then
                lb = "R06"
            ElseIf lblRcenter1.Text = "Region7" Then
                lb = "R07"
            ElseIf lblRcenter1.Text = "Region8" Then
                lb = "R08"
            ElseIf lblRcenter1.Text = "Region9" Then
                lb = "R09"
            ElseIf lblRcenter1.Text = "Region10" Then
                lb = "R10"
            ElseIf lblRcenter1.Text = "Region11" Then
                lb = "R11"
            ElseIf lblRcenter1.Text = "Region12" Then
                lb = "R12"
            ElseIf lblRcenter1.Text = "Region13" Then
                lb = "R13"
            ElseIf lblRcenter1.Text = "Negros Island Region" Then
                lb = "NIR"
            ElseIf lblRcenter1.Text = "Cordeillera Administrative Region" Then
                lb = "CAR"
            ElseIf lblRcenter1.Text = "National Capital Region" Then
                lb = "NCR"

            End If




            Dim gs As New PurchaseRequest
            gs = PurchaseRequest.GetSignatoryPlace(lb, "Right")
            lblrightName.Text = "<b>" + gs.Name.ToString + "<b/>"
            lblrightdesignation.Text = gs.Designation.ToString


            Dim gs1 As New PurchaseRequest
            gs1 = PurchaseRequest.GetSignatoryPlace(lb, "Left")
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

        Dim qr As New PurchaseRequest
        qr = PurchaseRequest.RetrieveQrCode(Request.QueryString("guid").ToString)
        Image1.ImageUrl = qr.Data.ToString

    End Sub

End Class
