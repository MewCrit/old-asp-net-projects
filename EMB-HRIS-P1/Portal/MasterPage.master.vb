
Partial Class Portal_MasterPage
    Inherits System.Web.UI.MasterPage


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadProfile()
    End Sub



    Sub LoadProfile()
        Try

            Username.Text = HttpContext.Current.User.Identity.Name.ToString()
            Username1.Text = HttpContext.Current.User.Identity.Name.ToString()
            UserId.Text = UserProfile.GetUserId(Username.Text)
            FullName.Text = UserProfile.GetFullName(UserId.Text)
            AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())
            Image1.ImageUrl = UserProfile.GetPhoto(UserId.Text)
            IdNumber.Text = UserProfile.GetIdNumber(UserId.Text)
            Position.Text = UserProfile.GetPosition(UserId.Text)
            Office.Text = UserProfile.GetOffice(UserId.Text)

        Catch ex As Exception

        End Try

    End Sub

End Class

