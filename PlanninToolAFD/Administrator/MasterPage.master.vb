Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls
Imports System.Drawing
Imports System.IO

Partial Class Administrator_MasterPage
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
                Me.Office.Text = sl.office.ToString
                Me.Date.Text = sl.DateRegistered.ToString
                Me.ID.Text = sl.Idno.ToString
                Me.Image1.ImageUrl = sl.Avatar.ToString 
            End If

            If Unit.Text.Trim = "Administrator" Then

            Else
                Response.Redirect("~/Accounts/LoginPage.aspx")
            End If

            Dim lb As String = Office.Text.ToString.Trim()

            If lb = "CO" Then
                Me.Office.Text = "Central Office"
            ElseIf lb = "RO1" Then
                Me.Office.Text = "Region1"
            ElseIf lb = "RO2" Then
                Me.Office.Text = "Region2"
            ElseIf lb = "RO3" Then
                Me.Office.Text = "Region3"
            ElseIf lb = "RO4" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "RO5" Then
                Me.Office.Text = "Region5"
            ElseIf lb = "RO6" Then
                Me.Office.Text = "Region6"
            ElseIf lb = "RO7" Then
                Me.Office.Text = "Region7"
            ElseIf lb = "RO8" Then
                Me.Office.Text = "Region8"
            ElseIf lb = "RO9" Then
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
            End If

            Dim offt As String = Me.Office.Text.ToString.Trim()

        End If

    End Sub

    Protected Sub Out_Click(sender As Object, e As EventArgs) Handles Out.Click
        Session("Name") = Nothing
        Response.Redirect("~/Accounts/LoginPage.aspx")
    End Sub

 


End Class

