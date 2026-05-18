Imports System.Data

Partial Class Administrator_BankAccount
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

        ckDisbursement.Checked = True
        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            FundSource()
            LoadBankAccounts()
        End If


    End Sub

    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        MultiView1.ActiveViewIndex = 1
    End Sub


    Sub LoadBankAccounts()

        Dim lba As New Cashier
        Dim ds As DataSet = lba.ViewBankAccounts(txtSearch.Text.Trim, Office.Text)
        gvBankAccounts.DataSource = ds.Tables(0)
        gvBankAccounts.DataBind()

    End Sub



    Sub Refresh()

        '  Me.txtFundCode.Text = String.Empty
        Me.txtAccountNo.Text = String.Empty
        Me.txtAgencyCode.Text = String.Empty
        Me.txtAreaCode.Text = String.Empty
        Me.txtBankName.Text = String.Empty
        Me.txtDesignation.Text = String.Empty
        Me.txtManagers.Text = String.Empty
        Me.txtTitle.Text = String.Empty
        Literal1.Text = String.Empty


    End Sub


    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Refresh()
        MultiView1.ActiveViewIndex = 1
    End Sub

    Protected Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        Literal1.Text = String.Empty
        MultiView1.ActiveViewIndex = 0
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        '  Try
        Dim NonContinuing As Integer = If(CKContinue.Checked, 1, 0)
        Dim Deposit As Integer = If(ckDeposit.Checked, 1, 0)
        Dim Disbursement As Integer = If(ckDisbursement.Checked, 1, 0)
        Dim Collection As Integer = If(ckCollection.Checked, 1, 0)

        Dim ba As New Cashier
        ba.GUID = Guid.NewGuid.ToString
        ba.AccountNo = txtAccountNo.Text
        ba.AccountName = txtAccountName.Text.Trim + " (" + txtAccountNo.Text + ")"
        ba.BankName = txtBankName.Text
        ba.AccountType = ddlAccountType.SelectedItem.Text
        ba.AgencyCode = txtAgencyCode.Text
        ba.AreaCode = txtAreaCode.Text
        ba.BankManager = txtManagers.Text
        ba.BankManagerDesignation = txtDesignation.Text
        ba.BankManagerTitle = txtTitle.Text
        ba.BankAddress = "None"
        ba.UpdatedBy = Name.Text
        ba.UpdatedDate = System.DateTime.Now
        ba.CreatedBy = Name.Text
        ba.CreatedDate = System.DateTime.Now
        ba.FundCode = ddlAccountFund.SelectedItem.Text.Trim
        ba.Book = ddlBook.SelectedItem.Text
        ba.NonContinuing = NonContinuing
        ba.FundSource = ddlAccountFund.SelectedItem.Text.Trim
        ba.Deposit = Deposit
        ba.Disbursement = Disbursement
        ba.Collection = Collection
        ba.Office = Office.Text.Trim


        ba.InsertPostBankAccount(ba)
        MultiView1.ActiveViewIndex = 1
        LoadBankAccounts()

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved New Bank Account.")
        sb.Append(" </div>")
        Literal1.Text = sb.ToString


        'Catch ex As Exception

        '    Dim sb As New StringBuilder
        '    sb.Append(" <div class='alert alert-danger alert-dismissable'>")
        '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        '    sb.Append(" <h4> <i class='icon fa fa-exclamation-circle'></i> Alert!</h4>")
        '    sb.Append(" System ERROR: " + ex.Message.ToString + "")
        '    sb.Append(" </div>")
        '    Literal1.Text = sb.ToString

        '    MultiView1.ActiveViewIndex = 1
        'End Try

    End Sub


    Sub FundSource()

        Dim fs As New Obligation
        Dim ds As DataSet = fs.GetFundSource(Office.Text)
        ddlAccountFund.DataTextField = "FundSource"
        ddlAccountFund.DataValueField = "FundSource"
        ddlAccountFund.DataSource = ds.Tables(0)
        ddlAccountFund.DataBind()

    End Sub



    Protected Sub gvBankAccounts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvBankAccounts.SelectedIndexChanged
        Response.Redirect("ViewBank.aspx?guid=" + gvBankAccounts.SelectedValue.ToString)
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadBankAccounts()
    End Sub

    Protected Sub gvBankAccounts_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvBankAccounts.PageIndex = e.NewPageIndex
        LoadBankAccounts()
    End Sub




End Class
