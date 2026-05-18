Imports System.Data

Partial Class Budget_Signatories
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

        Me.txtModule.Text = "Budget"
        DisplaySignatories()
    End Sub

    Sub DisplaySignatories()

        Dim s As New Signatories
        Dim ds As DataSet = s.ReadSignatories(Unit.Text, Office.Text)
        gvSignatories.DataSource = ds
        gvSignatories.DataBind()

    End Sub



    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtDesignation.Text = String.Empty And txtModule.Text = String.Empty Then

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb.Append("  <i class='icon fa fa-exclamation-circle'></i> Please Fill out the Empty Fields.  ")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString

        Else

            Signatories.NewSignatory(Guid.NewGuid.ToString, txtName.Text, txtDesignation.Text, txtModule.Text, Office.Text, ddlDirection.SelectedItem.Text, Name.Text, Now())
            DisplaySignatories()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb.Append(" <i class='icon fa fa-check'></i> Successfully added new signatory  ")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString

        End If

    End Sub


    Protected Sub gvSignatories_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSignatories.SelectedIndexChanged
        Literal1.Text = String.Empty
        txtOffice01.Enabled = False

        lblguids.Text = gvSignatories.SelectedValue.ToString
        txtName01.Text = gvSignatories.SelectedRow.Cells(0).Text.Trim
        txtDesignatin01.Text = gvSignatories.SelectedRow.Cells(1).Text.Trim
        '   txtOffice01.Text = gvSignatories.SelectedRow.Cells(2).Text.Trim
        ddlDirection01.SelectedValue = gvSignatories.SelectedRow.Cells(2).Text.Trim
         mp3.Show()
    End Sub



    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
 

        Signatories.EditSignatory(lblguids.Text, txtName01.Text, txtDesignatin01.Text, ddlDirection01.SelectedItem.Text, Name.Text, Now)

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
         sb.Append(" <i class='icon fa fa-check'></i> Successfully Edited The Signatory  ")
        sb.Append(" </div>")
        Literal1.Text = sb.ToString

        DisplaySignatories()
    End Sub




  
     
    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Signatories.DeleteSignatory(lblguids.Text.ToString)
            DisplaySignatories()
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> " + ex.Message.ToString + ".")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
        End Try
    End Sub

     

    Protected Sub gvSignatories_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        'If e.Row.RowType = DataControlRowType.DataRow Then

        '    If e.Row.Cells(2).Text = "Left" Then
        '        e.Row.Cells(2).Text = "<span class='badge bg-blue'> Left </span>"
        '    ElseIf e.Row.Cells(2).Text = "Right" Then
        '        e.Row.Cells(2).Text = "<span class='badge bg-green'> Right </span>"
        '    End If


        'End If


    End Sub



End Class
