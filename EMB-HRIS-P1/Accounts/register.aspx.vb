
Partial Class Accounts_register
    Inherits System.Web.UI.Page

    Protected Sub CreateUserWizard1_CreatedUser(sender As Object, e As EventArgs) Handles CreateUserWizard1.CreatedUser

        Dim up As UserProfile = DirectCast(UserProfile.Create(CreateUserWizard1.UserName, True), UserProfile)
        up.AccessLevel = DirectCast(CreateUserWizard1.CreateUserStep.ContentTemplateContainer.FindControl("AccessLevel"), DropDownList).SelectedValue
        up.Save()

    End Sub




End Class
