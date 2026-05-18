Imports System.Data


Partial Class Users_MemorandumReciept
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If Session("Name").ToString Is Nothing Then

            Response.Redirect("~/Accounts/LoginPage.aspx")

        End If

         
        If Not Page.IsPostBack Then
            GenerateYear()
        End If


    End Sub


    Sub GenerateYear()


        ddlMRYear.Items.Add("")

        For i As Integer = 1990 To Year(Now)

            ddlMRYear.Items.Add(i.ToString) 

        Next
         
        ddlMRYear.SelectedValue = Year(Now)

         
    End Sub

     

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

    End Sub






End Class
