Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls
Imports System.Drawing
Imports System.IO

Partial Class Accounting_Site
    Inherits System.Web.UI.MasterPage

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
                lblguid.Text = sl.guid.ToString
                Me.Name2.Text = sl.Name.ToString
                Me.Email.Text = sl.Email.ToString
                Me.Unit.Text = sl.Modules.ToString
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString
                Me.ID.Text = sl.Idno.ToString
                Me.Image1.ImageUrl = sl.Avatar.ToString



                If sl.Locked = False Then
                    MessageBox("This Account has been deactivated")
                    Response.Redirect("~/Accounts/LoginPage.aspx")
                End If


            End If
           

            If Unit.Text.Trim = "Accounting" Then

            Else
                Response.Redirect("~/Accounts/LoginPage.aspx")
            End If


            Dim offt As String = Me.Office.Text.ToString.Trim()

        End If
    End Sub


    Private Sub MessageBox(ByVal msg As String)

        Dim sb As New StringBuilder()
        sb.Append("alert('")
        sb.Append(msg.Replace(vbLf, "\n").Replace(vbCr, "").Replace("'", "\'"))
        sb.Append("');")
        ScriptManager.RegisterStartupScript(Me.Page, Me.[GetType](), "showalert", sb.ToString(), True)

    End Sub

    Protected Sub Out_Click(sender As Object, e As EventArgs) Handles Out.Click
        Session("Name") = Nothing
        Response.Redirect("~/Accounts/LoginPage.aspx")
    End Sub

    Protected Sub EditProfile_Click(sender As Object, e As EventArgs) Handles EditProfile.Click
        Response.Redirect("EditProfile.aspx")
    End Sub

End Class

