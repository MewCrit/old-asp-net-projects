
Partial Class FeedBacks_Home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            ReadModules()
        End If

    End Sub
    '<!------------- User Variables ---------------------> 
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString
    Dim MyOffice As String = UserProfile.GetOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    Sub ReadModules()

        Repeater1.DataSource = FeedBackRepository.ReadModule
        Repeater1.DataBind()

    End Sub



    Protected Sub Repeater1_ItemCommand(source As Object, e As RepeaterCommandEventArgs)
        If e.CommandName = "SelectMe" Then
            Response.Redirect("Feedback.aspx?id=" + e.CommandArgument.ToString)
        End If
    End Sub




End Class
