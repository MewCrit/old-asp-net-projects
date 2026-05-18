Imports System.Data

Partial Class Budget_Members
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
 
        End If

        LoadMembers()
    End Sub


    Sub LoadMembers()
        Dim lo As New SeperateLogin
        Dim ds As DataSet = lo.DisplayMember(txtSearch.Text)
        DVMembers.DataSource = ds.Tables(0)
        DVMembers.DataBind()

    End Sub


    

End Class
