Imports System.Data

Partial Class Administrator_ViewBank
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
            FundSource()
            LoadBankProfile()
            ViewbankTransactions()
        End If


    End Sub

    Sub LoadBankProfile()

        Dim lbp As New Cashier
        lbp = Cashier.ViewBankAccountProfile(Request.QueryString("guid").ToString, "")
        If Not lbp.GUID Is Nothing Then

            lblAccountName.Text = lbp.AccountName.ToString

            txtAccountName.Text = lblAccountName.Text
            txtAccountNo.Text = lbp.AccountNo.ToString
            ddlAccountType.SelectedItem.Text = lbp.AccountType.ToString
            txtBankName.Text = lbp.BankName.ToString
            txtAgencyCode.Text = lbp.AgencyCode.ToString
            txtAreaCode.Text = lbp.AreaCode.ToString
            txtManagers.Text = lbp.BankManager.ToString
            txtDesignation.Text = lbp.BankManagerDesignation.ToString
            txtTitle.Text = lbp.BankManagerTitle.ToString
             ddlAccountFund.SelectedValue = lbp.FundSource.ToString
            ddlBook.SelectedItem.Text = lbp.Book.ToString
            CKContinue.Checked = lbp.NonContinuing
            ckDeposit.Checked = lbp.Deposit
            ckDisbursement.Checked = lbp.Disbursement
            ckCollection.Checked = lbp.Collection

        End If


    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Try

            Dim NonContinuing As Integer = If(CKContinue.Checked, 1, 0)
            Dim Deposit As Integer = If(ckDeposit.Checked, 1, 0)
            Dim Disbursement As Integer = If(ckDisbursement.Checked, 1, 0)
            Dim Collection As Integer = If(ckCollection.Checked, 1, 0)


            Dim ed As New Cashier
            ed.GUID = Request.QueryString("guid").ToString
            ed.AccountNo = txtAccountNo.Text
            ed.AccountName = txtAccountName.Text.Trim
            ed.BankName = txtBankName.Text
            ed.AccountType = ddlAccountType.SelectedItem.Text
            ed.AgencyCode = txtAgencyCode.Text
            ed.AreaCode = txtAreaCode.Text
            ed.BankManager = txtManagers.Text
            ed.BankManagerDesignation = txtDesignation.Text
            ed.BankManagerTitle = txtTitle.Text
            ed.BankAddress = "None"
            ed.UpdatedBy = Name.Text
            ed.UpdatedDate = System.DateTime.Now
            ed.CreatedBy = Name.Text
            ed.CreatedDate = System.DateTime.Now
            ed.FundCode = ddlAccountFund.SelectedValue.ToString
            ed.Book = ddlBook.SelectedValue.ToString
            ed.NonContinuing = NonContinuing

            ed.Deposit = Deposit
            ed.Disbursement = Disbursement
            ed.Collection = Collection
            ed.FundSource = ddlAccountFund.SelectedItem.Text
            ed.UpdatePostBankAccount(ed)
            LoadBankProfile()


            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Edited Bank Account.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append("<i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + " ")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
        End Try

    End Sub


    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim del As New Cashier
            del.DeletePostBankAccount(Request.QueryString("guid").ToString)
            Response.Redirect("BankAccounts.aspx")
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-exclamation-circle'></i> This Account May have some transactions it cannot be deleted.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
        End Try


    End Sub

    Sub FundSource()

        Dim fs As New Obligation
        Dim ds As DataSet = fs.GetFundSource(Office.Text)
        ddlAccountFund.DataTextField = "FundSource"
        ddlAccountFund.DataValueField = "FundSource"
        ddlAccountFund.DataSource = ds.Tables(0)
        ddlAccountFund.DataBind()

    End Sub


    Sub ViewbankTransactions()

        Dim vt As New Cashier
        Dim ds As DataSet = vt.ViewBankAccountTransactions(lblAccountName.Text.Trim)
        gvTransactions.DataSource = ds.Tables(0)
        gvTransactions.DataBind()

    End Sub


    Dim TotalAmount As Decimal = 0

    Protected Sub gvTransactions_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles gvTransactions.RowDataBound


        'If e.Row.RowType = DataControlRowType.Header Then 
        '    TotalAmount = 0 
        'End If

        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    Dim AmountsTotal As Label = CType(e.Row.FindControl("lblAmountDue"), Label)
        '    TotalAmount += CType(AmountsTotal.Text, Decimal)

        'End If

        'If e.Row.RowType = DataControlRowType.Footer Then
        '    Dim lblTotalAmount As Label = CType(e.Row.FindControl("lblTotalAmount"), Label)
        '    lblTotalAmount.Text = TotalAmount.ToString("#,##0.00")
        'End If

    End Sub


End Class
