Imports System.Data
Imports System.IO
Imports System.Web.HttpContext

Partial Class Personnel_site
    Inherits System.Web.UI.MasterPage

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadProfile()


        '   MsgBox(HttpContext.Current.User.Identity.Name.ToString())
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())

        If AccessLevel.Value = 1 Then

            hlEmployee.Visible = True
            ' btnDashboard.Visible = True
            btnContactManage.Visible = True
            btnRecords.Visible = True
            btnReports.Visible = True
            btnSimpleSearch.Visible = False
            btnPlantilla.Visible = True
            hlLocations.Visible = True
            hlInfoGraph.Visible = True
            hlManPower.Visible = True
            hlStat.Visible = True
            ' Dec 19, 2017
            btnOtherCompetency.Visible = True
            btnPositionProfile.Visible = True

        ElseIf AccessLevel.Value = 0 Then
            btnSimpleSearch.Visible = True
            btnReports.Visible = False
            hlEmployee.Visible = False
            ' btnDashboard.Visible = False
            btnContactManage.Visible = False
            btnRecords.Visible = False
            btnPlantilla.Visible = False
            hlLocations.Visible = False
            hlInfoGraph.Visible = False
            hlManPower.Visible = False
            btnOtherCompetency.Visible = False
            dashboard.Attributes.Add("style", "display:none")
            ' Dec 14, 2017
            positions.Attributes.Add("style", "display:none")
            btnCompetency.Visible = False
            hlStat.Visible = False
            btnPositionProfile.Visible = False
        ElseIf AccessLevel.Value = 5 Then
            btnSimpleSearch.Visible = True
            btnReports.Visible = False
            hlEmployee.Visible = False
            ' btnDashboard.Visible = False
            btnContactManage.Visible = False
            btnRecords.Visible = False
            btnPlantilla.Visible = False
            hlLocations.Visible = False
            hlInfoGraph.Visible = False
            hlManPower.Visible = False
            ' Dec 19, 2017
            btnOtherCompetency.Visible = False
            btnPositionProfile.Visible = False
            dashboard.Attributes.Add("style", "display:none")
            ' Dec 14, 2017
            positions.Attributes.Add("style", "display:none")
            btnCompetency.Visible = False
            hlStat.Visible = False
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

        Catch ex As Exception

        End Try

    End Sub



    Protected Sub btnPDS_Click(sender As Object, e As EventArgs) Handles btnPDS.Click
        Response.Redirect("PDS.aspx?userID=" + UserId.Text)
    End Sub


    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Response.Redirect("Profile.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))
    End Sub





    ' Dec 28, 2017
    Protected Sub btnNewPDS_Click(sender As Object, e As EventArgs) Handles btnDotx.Click
        Response.Redirect("~/Dotx/Search.aspx")

    End Sub

    Protected Sub btnMR_Click(sender As Object, e As EventArgs) Handles btnMR.Click
        Response.Redirect("~/Inventory/Home.aspx")

    End Sub

    Protected Sub btnMisc_Click(sender As Object, e As EventArgs) Handles btnMisc.Click
        Response.Redirect("~/Misc/Home.aspx")
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim f As New FeedBacks

        f.Guid = Guid.NewGuid.ToString

        If isLIKE.Checked = True Then
            f.Category = "LIKE"
        ElseIf isSUGGESTION.Checked = True Then
            f.Category = "SUGGESTION"
        ElseIf isCONCERN.Checked = True Then
            f.Category = "CONCERN"
        ElseIf isBAD.Checked = True Then
            f.Category = "BAD"
        Else
            f.Category = "NONE"
        End If

        f.Remarks = txtRemarks.Text
        f.Modules = "HR"
        f.CreatedDate = Now
        f.CreatedBy = HttpContext.Current.User.Identity.Name.ToString()

        Dim fb As New FeedBackRepository
        fb.InsertQuickFeedBack(f)

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "notifyModal();", True)


    End Sub




End Class

