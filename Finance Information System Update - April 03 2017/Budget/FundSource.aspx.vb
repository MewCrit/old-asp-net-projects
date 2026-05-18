Imports System.Data

Partial Class Budget_FundSource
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
            
        End If


        If Not Page.IsPostBack Then
            GetFundSource()

        End If

    End Sub

    Sub GetFundSource() 
        Dim fs As New Obligation
        Dim ds As DataSet = fs.GetFundSource(Office.Text)
        GVFundSource.DataSource = ds.Tables(0)
        GVFundSource.DataBind() 
    End Sub

    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        Obligation.InsertFund(txtFund.Text, txtCoders.Text, txtDescription.Text, Office.Text)
        GetFundSource()

        txtFund.Text = String.Empty
        txtCoders.Text = String.Empty
        txtDescription.Text = String.Empty


        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
         sb.Append(" <i class='icon fa fa-check'></i> Successfully Added new Fund in the database")
        sb.Append("</div>")
        lt1.Text = sb.ToString
    End Sub



    Protected Sub GVFundSource_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVFundSource.SelectedIndexChanged
        lt1.Text = String.Empty
        txtFunders.Text = GVFundSource.SelectedRow.Cells(0).Text
        txtCode.Text = GVFundSource.SelectedRow.Cells(1).Text
        txtDescriptions.Text = GVFundSource.SelectedRow.Cells(2).Text
        mfor.Show()
    End Sub


    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try
            Obligation.EditFund(GVFundSource.SelectedValue.ToString, txtFunders.Text, txtCode.Text, txtDescriptions.Text)
            GetFundSource()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Edited Fund in the database")
            sb.Append("</div>")
            lt1.Text = sb.ToString
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> An Internal Allocation is already placed it can't be altered.")
            sb.Append("</div>")
            lt1.Text = sb.ToString
        End Try

    End Sub

    Protected Sub GVFundSource_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Try

                Obligation.DeleteFund(e.CommandArgument)
                GetFundSource()
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Fund in the database")
                sb.Append("</div>")
                lt1.Text = sb.ToString

            Catch ex As Exception
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-close'></i> An Internal Allocation is already placed it can't be altered.")
                sb.Append("</div>")
                lt1.Text = sb.ToString
            End Try
        End If

    End Sub



End Class
