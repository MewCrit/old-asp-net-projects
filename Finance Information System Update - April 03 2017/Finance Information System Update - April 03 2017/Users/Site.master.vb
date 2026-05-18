
Partial Class Users_Site
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") Is Nothing Then
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If


        If Not Page.IsPostBack Then

            Dim up As New SeperateLogin
            up = SeperateLogin.UserEmployeeProfile(Session("Name").ToString)
            lblName.Text = up.Name
            lblName2.Text = up.Name
            lblID.Text = up.EmployeeID
            lblOffice.Text = up.department

            'If up.Locked = False Then
            '    Response.Redirect("~/Accounts/LoginPage.aspx")
            'End If



        End If
 

    End Sub




    Protected Sub Out_Click(sender As Object, e As EventArgs) Handles Out.Click
        Session("ID") = Nothing
        Response.Redirect("~/Accounts/LoginPage.aspx")
    End Sub

    Protected Sub EditProfile_Click(sender As Object, e As EventArgs) Handles EditProfile.Click
        Response.Redirect("Manage.aspx")

    End Sub
End Class

