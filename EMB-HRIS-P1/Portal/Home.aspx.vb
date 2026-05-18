Imports System.Data



Partial Class Portal_Home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            MultiView1.ActiveViewIndex = 0
        End If

        UserId.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
        Username.Value = HttpContext.Current.User.Identity.Name.ToString()
        Dim acc As Integer = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())
        AccessLevel.Value = acc

        If AccessLevel.Value = 5 Then
            Response.Redirect("~/Admin/ManPower.aspx")
        End If



    End Sub






    Protected Sub btnNewPDS_Click(sender As Object, e As ImageClickEventArgs) Handles btnNewPDS.Click

        If AccessLevel.Value = 0 Then
            Response.Redirect("~/Personnel/PDS.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))
        ElseIf AccessLevel.Value = 1 Then
            Response.Redirect("~/Personnel/ManPower.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))
        End If

    End Sub



    Protected Sub btnDotx_Click(sender As Object, e As ImageClickEventArgs) Handles btnDotx.Click
        Response.Redirect("~/Dotx/Search.aspx")

    End Sub

    Protected Sub btnMR_Click(sender As Object, e As ImageClickEventArgs) Handles btnMR.Click
        Response.Redirect("~/Inventory/Home.aspx")

    End Sub


    Protected Sub btnFeedback_Click(sender As Object, e As ImageClickEventArgs) Handles btnFeedback.Click
        Response.Redirect("~/FeedBacks/Home.aspx")

    End Sub

    Protected Sub btnEvent_Click(sender As Object, e As ImageClickEventArgs) Handles btnEvent.Click
        Response.Redirect("~/Event/Home.aspx")
    End Sub


    Protected Sub btnMisc_Click(sender As Object, e As ImageClickEventArgs) Handles btnMisc.Click
        Response.Redirect("~/Misc/Home.aspx")
    End Sub


End Class
