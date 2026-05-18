Imports System.Data

Partial Class Cashier_NCA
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
            LoadDeposits()
        End If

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

    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        MultiView1.ActiveViewIndex = 1
        Literal1.Text = String.Empty
    End Sub

    Protected Sub btnGoback_Click(sender As Object, e As EventArgs) Handles btnGoback.Click
        MultiView1.ActiveViewIndex = 0
        Literal1.Text = String.Empty
    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadDeposits()
    End Sub


    Sub LoadDeposits()

        Dim ld As New Cashier
        Dim ds As DataSet = ld.ViewBankDeposits(txtSearch.Text, Office.Text)
        gvDeposits.DataSource = ds.Tables(0)
        gvDeposits.DataBind()

    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try 
            Dim nca As New Cashier
            nca.GUID = Guid.NewGuid.ToString
            nca.AccountName = ddlAccount.SelectedItem.Text
            nca.TransactionNo = txtNCAControlNumber.Text
            nca.TransactionDate = txtTransactionDate.Text
            nca.Remarks = txtRemarks.Text
            nca.UpdatedBy = Name.Text
            nca.CreatedBy = Name.Text
            nca.Office = Office.Text.Trim

            nca.InsertNCA(nca)
            LoadDeposits()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>  Successfully Saved a NCA Deposit CkeckBook.")
            sb.Append("</div>")

            Literal1.Text = sb.ToString

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-exclamation-circle'></i>  " + ex.Message.ToString + "")
            sb.Append("</div>")

            Literal1.Text = sb.ToString
        End Try

    End Sub

    Protected Sub gvDeposits_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvDeposits.SelectedIndexChanged
        Response.Redirect("ViewNCA.aspx?guid=" + gvDeposits.SelectedValue.ToString)
    End Sub

    Protected Sub gvDeposits_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvDeposits.PageIndex = e.NewPageIndex
        LoadDeposits()
    End Sub
End Class


