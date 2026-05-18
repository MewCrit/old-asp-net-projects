
Partial Class Event_site
    Inherits System.Web.UI.MasterPage


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()

        End If
    End Sub

    Sub LoadProfile()

        Try

            Username.Text = HttpContext.Current.User.Identity.Name.ToString()
            Username1.Text = HttpContext.Current.User.Identity.Name.ToString()
            UserId.Text = UserProfile.GetUserId(Username.Text)
            FullName.Text = UserProfile.GetFullName(UserId.Text)
            Image1.ImageUrl = UserProfile.GetPhoto(UserId.Text)
            Image2.ImageUrl = UserProfile.GetPhoto(UserId.Text)
            IdNumber.Text = UserProfile.GetIdNumber(UserId.Text)
            Position.Text = UserProfile.GetPosition(UserId.Text)
            Office.Text = UserProfile.GetOffice(UserId.Text)
            lblOfficeCode.Text = UserProfile.GetOfficeCode(UserId.Text)

        Catch ex As Exception

        End Try

    End Sub

    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            hfApplication.Value = a.EM  '(0,1,2)

            hfRole.Value = AppAccess.ApplicationAccess(UserId.Text, hfApplication.Value)

            If hfRole.Value = 0 Or IsDBNull(hfRole.Value) Then
                hlNewEvent.Visible = False

            ElseIf hfRole.Value = 1 Then
                hlNewEvent.Visible = True

            ElseIf hfRole.Value = 2 Then

            Else
                Response.Redirect("~/Portal/Home.aspx")

            End If

        Catch ex As Exception

        End Try

    End Sub



End Class

