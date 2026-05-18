
Partial Class Event_Home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            LoadEvents()
        End If


    End Sub




    Sub LoadEvents()

        GvSpecialEvent.DataSource = PublishingEvents.Read
        GvSpecialEvent.DataBind()

    End Sub




    Protected Sub GvSpecialEvent_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        GvSpecialEvent.PageIndex = e.NewPageIndex
        LoadEvents()

    End Sub


    Protected Sub GvSpecialEvent_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GvSpecialEvent.SelectedIndexChanged
        Response.Redirect("ViewSpecial.aspx?id=" + GvSpecialEvent.SelectedValue.ToString)
    End Sub


    Protected Sub btnBirthdays_Click(sender As Object, e As EventArgs) Handles btnBirthdays.Click
        MultiView1.ActiveViewIndex = 1

        Dim rb As New PublishingEvents
        rptBirthDay.DataSource = rb.ReadBirthDays(Now.Month)
        rptBirthDay.DataBind()


    End Sub



End Class
