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
