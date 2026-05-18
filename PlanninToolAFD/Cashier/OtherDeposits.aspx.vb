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
        ddlAccount.DataSource = ds.Tables(0)
        ddlAccount.DataBind()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try
            InsertTransation()
            InserDeposit()
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <h4> <i class='icon fa fa-check '></i> Alert!</h4>")
            sb1.Append(" Successfully added a new Record.")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString
            Deposits()

        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <h4> <i class='icon fa fa-exclamation-circle'></i> Alert!</h4>")
            sb1.Append(" " + ex.Message.ToString + " ")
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
        Dim ds As DataSet = d.getDeposits(txtSearch.Text, Office.Text)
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
            sb1.Append(" <h4> <i class='icon fa fa-check '></i> Alert!</h4>")
            sb1.Append(" Successfully Deleted Record")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString

        End If

    End Sub

    
    Protected Sub gvDeposits_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvDeposits.PageIndex = e.NewPageIndex
        Deposits() 
    End Sub



End Class
