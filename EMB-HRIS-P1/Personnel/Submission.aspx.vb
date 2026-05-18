

Imports System.Data
Imports System.IO

Partial Class Personnel_Submission
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Accesibility()
        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then

            PDSToday()

            ' Dropdown

            Office()
            PDSVersions()
            totalfunction()
            Submisions()
            ViewRegionalOffice()
        End If

        lblTodaySubmssionCount.Text = GVToday.Rows.Count.ToString

    End Sub

    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString

    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        If RegionalOffice = "CO" Then
            ddlRegionalOffice.Visible = True

        Else
            ddlRegionalOffice.Enabled = False
            ddlRegionalOffice.SelectedValue = RegionalOffice.ToString
        End If

        ddlRegionalOffice.SelectedValue = RegionalOffice.ToString

    End Sub

    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())
        If AccessLevel.Value = 1 Then
            ' Do Nothing
        Else
            Response.Redirect("~/Personnel/PDS.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))
        End If
    End Sub

    Protected Sub btnOffice_Click(sender As Object, e As EventArgs) Handles btnOffice.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    Sub Office()
        Dim off As New Personnel
        ddlOffice.DataSource = off.BindOffice
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataBind()
    End Sub

    Sub PDSVersions()
        Me.ddlVesion.DataSource = Personnel.PDSVersions
        ddlVesion.DataTextField = "PDSVersion"
        ddlVesion.DataBind()
    End Sub
    Sub totalfunction()
        Dim i As Integer = Personnel.OfficeSubmission(ddlOffice.SelectedValue, ddlRegionalOffice.SelectedValue.ToString)
        Dim c As Integer = Personnel.OfficeSubmitted(ddlOffice.SelectedValue, ddlVesion.SelectedItem.Text, ddlRegionalOffice.SelectedValue.ToString)
        lblCounting.Text = "  No. of Employees: &nbsp;&nbsp;&nbsp; <b>" + i.ToString + "</b>  / Submitted: &nbsp;&nbsp;&nbsp;  <b>" + c.ToString + "</b>"

    End Sub
    Protected Sub ddlOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlOffice.SelectedIndexChanged
        totalfunction()
        Submisions()
        MultiView1.ActiveViewIndex = 1
    End Sub
    Protected Sub ddlVesion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVesion.SelectedIndexChanged
        totalfunction()
        Submisions()
        MultiView1.ActiveViewIndex = 1
    End Sub
    Sub PDSToday()
        GVToday.DataSource = Personnel.TodaysSubmissions(ddlRegionalOffice.SelectedValue.ToString)
        GVToday.DataBind()
    End Sub
    Sub Submisions()
        GVSubmisions.DataSource = Personnel.GetSubmissions(ddlOffice.SelectedValue, ddlVesion.SelectedItem.Text, ddlRegionalOffice.SelectedValue)
        GVSubmisions.DataBind()
    End Sub
    Protected Sub GVToday_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVToday.SelectedIndexChanged
        Response.Redirect("EmployeePDS.aspx?userID=" + GVToday.SelectedValue.ToString)
    End Sub
    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        MultiView1.ActiveViewIndex = 0
    End Sub
    Protected Sub GVSubmisions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVSubmisions.SelectedIndexChanged

        Response.Redirect("EmployeePDS.aspx?userID=" + GVSubmisions.SelectedValue.ToString)
    End Sub


    Protected Sub GVToday_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = GVToday.Rows(rowIndex)
            UploadFinalPDS.DeleteSubmissions(row.Cells(7).Text)
            Dim Title As String = "Re-Upload your Personnal Data Sheet"
            Dim Subject As String = "You have uploaded a wrong file Please Re upload your Personnal Data Sheet."
            Dim body As String = Me.htmlTemplate(row.Cells(6).Text, Title, Subject.ToString)
            Dim email As String = UserProfile.GetEmail(row.Cells(7).Text)
            SendEmail.SendEmail(email, Subject, body)
            PDSToday()
            MultiView1.ActiveViewIndex = 0
        End If


    End Sub


    Private Function htmlTemplate(ByVal userName As String, ByVal title As String, ByVal description As String) As String
        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/Personnel/emails.html"))
        body = reader.ReadToEnd
        body = body.Replace("{UserName}", userName)
        body = body.Replace("{Title}", title)
        body = body.Replace("{Description}", description)
        Return body
    End Function


    Protected Sub GVSubmisions_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = GVToday.Rows(rowIndex)
            UploadFinalPDS.DeleteSubmissions(row.Cells(7).Text)
            Dim Title As String = "Re-Upload your Personnal Data Sheet"
            Dim Subject As String = "You have uploaded a wrong file Please Re upload your Personnal Data Sheet."
            Dim body As String = Me.htmlTemplate(row.Cells(6).Text, Title, Subject.ToString)
            Dim email As String = UserProfile.GetEmail(row.Cells(7).Text)
            SendEmail.SendEmail(email, Subject, body)
            Submisions()
            MultiView1.ActiveViewIndex = 1
        End If

    End Sub




End Class

