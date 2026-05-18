Imports System.Data

Partial Class Cashier_ViewCheckBooks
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
            BankAccount()
            LoadCheckList()
            LoadCheckBookProfile()
        End If

    End Sub


    Sub LoadCheckBookProfile()

        ddlAccount.Enabled = False
        txtSerialEnd.Enabled = False
        txtSerialStart.Enabled = False
        '  txtFund.Enabled = False

        Dim lcp As New Cashier
        lcp = Cashier.ViewCheckBookProfile(Request.QueryString("guid").ToString)
        If Not lcp.GUID Is Nothing Then

            ddlAccount.SelectedItem.Text = lcp.AccountName.ToString
            txtSerialStart.Text = lcp.SerialNoStart.ToString
            txtSerialEnd.Text = lcp.SerialNoEnd.ToString
            txtFund.Text = lcp.FaceValue.ToString
            txtDateReceived.Text = lcp.DateReceived.ToString.Replace("12:00:00 AM", "")
        End If

    End Sub
    Sub BankAccount()

        Dim ba As New Cashier
        Dim ds As DataSet = ba.AccountBooks(Office.Text)
        ddlAccount.DataTextField = "AccountName"
        ddlAccount.DataValueField = "AccountName"
        ddlAccount.DataSource = ds.Tables(0)
        ddlAccount.DataBind()

    End Sub
    Sub LoadCheckList() 
        Dim lcl As New Cashier
        Dim ds As DataSet = lcl.GetCheckList(Request.QueryString("guid").ToString, txtSearch.Text)
        gvCheckStatus.DataSource = ds.Tables(0)
        gvCheckStatus.DataBind()
    End Sub

    Protected Sub gvCheckStatus_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        Me.gvCheckStatus.PageIndex = e.NewPageIndex
        LoadCheckList()
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadCheckList()
    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Try

            Dim eo As New Cashier
            eo.GUID = Request.QueryString("guid").ToString
            eo.AccountName = ddlAccount.SelectedItem.Text
            eo.SerialNoStart = txtSerialStart.Text
            eo.SerialNoEnd = txtSerialEnd.Text
            eo.FaceValue = txtFund.Text
            eo.DateReceived = txtDateReceived.Text
            eo.UpdatedBy = Name.Text
            eo.UpdatedDate = Now
            eo.CreatedBy = Name.Text
            eo.CreatedDate = Now
            eo.UpdateCheckBooks(eo)

            Dim ed As New Cashier
            ed.CheckbookGUID = Request.QueryString("guid").ToString
            ed.TransactionDate = txtDateReceived.Text
            ed.UpdateCashRegistry(ed)

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Edited a new CkeckBook.")
            sb.Append("</div>")

            Literal1.Text = sb.ToString

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + "")
            sb.Append("</div>")

            Literal1.Text = sb.ToString
        End Try

    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim del As New Cashier
            del.DeleteCheckBooks(Request.QueryString("guid").ToString)
            Response.Redirect("CheckBooks.aspx")
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb.Append(" <i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + "")
            sb.Append("</div>")

            Literal1.Text = sb.ToString
        End Try


    End Sub

    Protected Sub gvCheckStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvCheckStatus.SelectedIndexChanged

        If gvCheckStatus.SelectedRow.Cells(3).Text = "Used" Then

            'Dim deletebutton As LinkButton = CType(FindControl("btnCancelCheck"), LinkButton)
            'deletebutton.OnClientClick = "return confirm ('Do you want to cancel this check?')"

            Dim up1 As New Cashier
            up1.ReleaseGUID = gvCheckStatus.SelectedValue.ToString
            up1.Status = "Cancel"
            up1.UpdatedBy = Name.Text
            up1.UpdatedDate = Now
            up1.CancelCheck(up1)

            Dim up2 As New Cashier
            up2.GUID = gvCheckStatus.SelectedValue.ToString
            up2.UpdatedBy = Name.Text
            up2.UpdatedDate = Now
            up2.DebitedFromCancelCheck(up2)

            Dim up3 As New Disbursement
            up3.Guid = gvCheckStatus.SelectedValue.ToString
            up3.Status = "Cancel"
            up3.RelCreated = Name.Text
            up3.UpdateRelease(up3)

            Cashier.UpdateReleaseAmount(gvCheckStatus.SelectedRow.Cells(1).Text)
            Cashier.UpdateAmountofSchedule(gvCheckStatus.SelectedRow.Cells(0).Text, +CType(gvCheckStatus.SelectedRow.Cells(5).Text, Decimal))

            LoadCheckList()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Status Changed Successfully")
            sb.Append("</div>")

            Literal1.Text = sb.ToString

        ElseIf gvCheckStatus.SelectedRow.Cells(3).Text = "Cancel" Then

            'Dim deletebutton As LinkButton = CType(FindControl("btnCancelCheck"), LinkButton)
            'deletebutton.OnClientClick = "return confirm ('Do you want to set this check back to Used?')"


            Dim up1 As New Cashier
            up1.ReleaseGUID = gvCheckStatus.SelectedValue.ToString
            up1.Status = "Used"
            up1.UpdatedBy = Name.Text
            up1.UpdatedDate = Now
            up1.RevertCheck(up1)

            Dim up2 As New Cashier
            up2.GUID = gvCheckStatus.SelectedValue.ToString
            up2.UpdatedBy = Name.Text
            up2.UpdatedDate = Now
            up2.ReverttoCreditCheck(up2)

            Dim up3 As New Disbursement
            up3.Guid = gvCheckStatus.SelectedValue.ToString
            up3.Status = "Release"
            up3.RelCreated = Name.Text
            up3.UpdateRelease(up3)


            Cashier.ReturnReleaseAmount(gvCheckStatus.SelectedRow.Cells(1).Text)
            Cashier.UpdateAmountofSchedule(gvCheckStatus.SelectedRow.Cells(0).Text, -CType(gvCheckStatus.SelectedRow.Cells(6).Text, Decimal))


            LoadCheckList()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Status Changed Successfully")
            sb.Append("</div>")

            Literal1.Text = sb.ToString

        End If

    End Sub



    Protected Sub gvCheckStatus_RowDataBound(sender As Object, e As GridViewRowEventArgs)


        If e.Row.RowType = DataControlRowType.DataRow Then

            'If e.Row.Cells(1).Text = "Available" Then
            '    e.Row.Cells(1).Text = "<span class='badge bg-green'>Available</span>"
            'ElseIf e.Row.Cells(1).Text = "Cancel" Then
            '    e.Row.Cells(1).Text = "<span class='badge bg-red'>Cancel</span>"
            'Else
            '    e.Row.Cells(1).Text = "<span class='badge bg-blue'>Used</span>"


            'End If

        End If

    End Sub



End Class
