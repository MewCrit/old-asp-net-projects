Imports System.Data

Partial Class Administrator_OfficeRecord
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
            ViewResponsibiltyCenter()
        End If


    End Sub

    Protected Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click
        Try
            Obligation.AddOffice(txtCode.Text, txtDescription.Text, ddlCentral.SelectedItem.Text)
            ViewResponsibiltyCenter()
            txtCode.Text = String.Empty
            txtDescription.Text = String.Empty

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Added new Office.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
        Catch ex As Exception 

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> Can't Insert duplicate record.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
        End Try
       
    End Sub


    Public Sub ViewResponsibiltyCenter()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.GridOffice()
        Me.GVOffice.DataSource = Ds.Tables(0) 
        Me.GVOffice.DataBind()
  

    End Sub
 
    Protected Sub GVOffice_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Try

                Obligation.DeleteOffice(e.CommandArgument)
                Dim sb As New StringBuilder
                ViewResponsibiltyCenter()
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Office.")
                sb.Append("</div>")
                Literal1.Text = sb.ToString
            Catch ex As Exception

                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-close'></i> An Obligation has already been set for this Responsibility Center.")
                sb.Append("</div>")
                Literal1.Text = sb.ToString
            End Try

        End If

    End Sub
End Class
