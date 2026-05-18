
Partial Class Admin_MasterPage
    Inherits System.Web.UI.MasterPage




    '<!------------- On Page Load ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
        End If

    End Sub



    '<!------------- Loading User Profile ---------------------> 
    Sub LoadProfile()

        Try

            Username.Text = HttpContext.Current.User.Identity.Name.ToString()
            Username1.Text = HttpContext.Current.User.Identity.Name.ToString()
            UserId.Text = UserProfile.GetUserId(Username.Text)
            FullName.Text = UserProfile.GetFullName(UserId.Text)
            Image1.ImageUrl = UserProfile.GetPhoto(UserId.Text)
            IdNumber.Text = UserProfile.GetIdNumber(UserId.Text)
            Position.Text = UserProfile.GetPosition(UserId.Text)
            Office.Text = UserProfile.GetOffice(UserId.Text)

        Catch ex As Exception

        End Try
    End Sub




    ' Dec 28, 2017
    Protected Sub btnNewPDS_Click(sender As Object, e As EventArgs) Handles btnNewPDS.Click
        Response.Redirect("~/Personnel/PDS.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))

    End Sub

    Protected Sub btnMR_Click(sender As Object, e As EventArgs) Handles btnMR.Click
        Response.Redirect("~/Inventory/Home.aspx")

    End Sub

    Protected Sub btnMisc_Click(sender As Object, e As EventArgs) Handles btnMisc.Click
        Response.Redirect("~/Misc/Home.aspx")
    End Sub

    Protected Sub btnDotx_Click(sender As Object, e As EventArgs) Handles btnDotx.Click
        Response.Redirect("~/Dotx/Search.aspx")
    End Sub




End Class

