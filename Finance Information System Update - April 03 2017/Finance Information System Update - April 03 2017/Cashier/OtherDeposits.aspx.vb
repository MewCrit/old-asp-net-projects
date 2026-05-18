Imports System.Data


Partial Class Cashier_OtherDeposits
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

            End If
            Dim lb As String = Office.Text.ToString.Trim()


        End If

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            BankAccount()
            Deposits()
        End If

        lblGUID.Text = Guid.NewGuid.ToString

    End Sub
     
    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        Literal1.Text = String.Empty
        MultiView1.ActiveViewIndex = 1
    End Sub
     
    Protected Sub btnGoback_Click(sender As Object, e As EventArgs) Handles btnGoback.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    Sub BankAccount()

        Dim ba As New Cashier
        Dim ds As DataSet = ba.BankDeposits(Office.Text.Trim)
        ddlAccount.DataTextField = "AccountName"
        ddlAccount.DataValueField = "AccountName"

        ddlAccountName2.DataTextField = "AccountName"
        ddlAccountName2.DataValueField = "AccountName"
        ddlAccount.DataSource = ds.Tables(0)
        ddlAccount.DataBind()

        ddlAccountName2.DataSource = ds.Tables(0)
        ddlAccountName2.DataBind()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try
            InsertTransation()
            InserDeposit()
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append("  <i class='icon fa fa-check '></i>  Successfully added a new Record.")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString
            Deposits()

        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <h4> <i class='icon fa fa-exclamation-circle'></i>  " + ex.Message.ToString + " ")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString
        End Try


        

    End Sub


    Sub InsertTransation()


        Dim aCredited As Decimal = 0
        If IsNumeric(Trim(Me.txtAmountInCash.Text)) Then
            aCredited += Replace(Replace(Trim(Me.txtAmountInCash.Text), ",", ""), " ", "")
        End If

        If IsNumeric(Trim(Me.txtAmountCheck.Text)) Then
            aCredited += Replace(Replace(Trim(Me.txtAmountCheck.Text), ",", ""), " ", "")
        End If


        Dim c1 As New Cashier
        c1.GUID = lblGUID.Text
        c1.TransactionModule = "Other Deposits"
        c1.AccountName = ddlAccount.SelectedItem.Text
        c1.TransactionDate = txtTransactionDate.Text
        c1.Credited = aCredited
        c1.Debited = 0
        c1.UpdatedBy = Name.Text
        c1.CreatedBy = Name.Text
        c1.BankFlow = 1
        c1.InsertTransaction(c1)


    End Sub



    Sub EditTransation()


        Dim aCredited As Decimal = 0
        If IsNumeric(Trim(Me.txtAmountinCash2.Text)) Then
            aCredited += Replace(Replace(Trim(Me.txtAmountinCash2.Text), ",", ""), " ", "")
        End If

        If IsNumeric(Trim(Me.txtAmountinCheck2.Text)) Then
            aCredited += Replace(Replace(Trim(Me.txtAmountinCheck2.Text), ",", ""), " ", "")
        End If


        Dim c1 As New Cashier
        c1.GUID = lblDepositGuid.Text
        c1.TransactionModule = "Other Deposits"
        c1.AccountName = ddlAccountName2.SelectedValue
        c1.TransactionDate = txtTransactionDate2.Text
        c1.Credited = aCredited
        c1.Debited = 0
        c1.UpdatedBy = Name.Text
        c1.EditTransaction(c1)


    End Sub


    Sub InserDeposit()

        Dim cs As New Cashier
        cs.GUID = lblGUID.Text
        cs.AccountName = ddlAccount.SelectedItem.Text
        cs.TransactionNo = txtTransactionNo.Text
        cs.TransactionDate = txtTransactionDate.Text
        cs.AmountInCash = CType(txtAmountInCash.Text, Decimal)
        cs.AmountInCheck = CType(txtAmountCheck.Text, Decimal)
        cs.Remarks = "None"
        cs.TransactionGUID = lblGUID.Text
        cs.UpdatedBy = Name.Text
        cs.CreatedBy = Name.Text
        cs.Source = ddlSource.SelectedItem.Text
        cs.Office = Office.Text
        cs.InsertDeposit(cs)
          
    End Sub

    Sub Deposits()

        Dim d As New Cashier
        Dim ds As DataSet = d.getDeposits(txtSearch.Text)
        gvDeposits.DataSource = ds.Tables(0)
        gvDeposits.DataBind()

    End Sub



    Protected Sub gvDeposits_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            Dim c As New Cashier 
            c.DeleteDepositTransaction(e.CommandArgument)
            c.DeleteDeposit(e.CommandArgument)
            Deposits()

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")

            sb1.Append("  <i class='icon fa fa-check '></i>  Successfully Deleted Record")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString

        End If

    End Sub

    
    Protected Sub gvDeposits_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvDeposits.PageIndex = e.NewPageIndex
        Deposits() 
    End Sub



    Protected Sub gvDeposits_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvDeposits.SelectedIndexChanged

        MultiView1.ActiveViewIndex = 2
        lblDepositGuid.Text = gvDeposits.SelectedValue.ToString
        txtTransaction2.Text = gvDeposits.SelectedRow.Cells(7).Text
        ddlAccountName2.SelectedValue = gvDeposits.SelectedRow.Cells(2).Text
        ddlFund2.SelectedValue = gvDeposits.SelectedRow.Cells(10).Text
        txtTransactionDate2.Text = gvDeposits.SelectedRow.Cells(1).Text
        txtAmountinCash2.Text = gvDeposits.SelectedRow.Cells(8).Text
        txtAmountinCheck2.Text = gvDeposits.SelectedRow.Cells(9).Text
    End Sub


    Protected Sub btnGoBack2_Click(sender As Object, e As EventArgs) Handles btnGoBack2.Click
        MultiView1.ActiveViewIndex = 0
    End Sub
    Protected Sub btnEditDeposit_Click(sender As Object, e As EventArgs) Handles btnEditDeposit.Click
        Dim cs As New Cashier
        cs.GUID = lblDepositGuid.Text
        cs.AccountName = ddlAccountName2.SelectedValue
        cs.TransactionNo = txtTransaction2.Text
        cs.TransactionDate = txtTransactionDate2.Text
        cs.AmountInCash = CType(txtAmountinCash2.Text, Decimal)
        cs.AmountInCheck = CType(txtAmountinCheck2.Text, Decimal)
        cs.Remarks = "None"
        cs.TransactionGUID = lblDepositGuid.Text
        cs.UpdatedBy = Name.Text
        cs.CreatedBy = Name.Text
        cs.Source = ddlFund2.SelectedValue
        cs.Office = Office.Text
        cs.UpdateDeposits(cs)
        EditTransation()
        Dim sb1 As New StringBuilder
        sb1.Append(" <div class='alert alert-success alert-dismissable'>")
        sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb1.Append("  <i class='icon fa fa-check '></i>  Successfully Edited Deposit.")
        sb1.Append(" </div>")
        Literal1.Text = sb1.ToString
        Deposits()
        MultiView1.ActiveViewIndex = 2

    End Sub
    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        Cashier.DeleteDeposit(lblDepositGuid.Text)

        Dim del As New Cashier
        del.DeleteTransaction(lblDepositGuid.Text)

        Dim sb1 As New StringBuilder
        sb1.Append(" <div class='alert alert-success alert-dismissable'>")
        sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb1.Append("  <i class='icon fa fa-check '></i>  Successfully Deleted Deposit.")
        sb1.Append(" </div>")
        Literal1.Text = sb1.ToString
        Deposits()

    End Sub
End Class
