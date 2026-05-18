
Imports System.Web.Configuration
Imports System.Configuration

Partial Class Dotx_Site
    Inherits System.Web.UI.MasterPage


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If String.IsNullOrEmpty(Username1.Text) Then
            Response.Redirect("~/Accounts/Login.aspx")
        End If


        If Not Page.IsPostBack Then

            LoadProfile()
            ApplicationAccess()

        End If

        lblTray.Text = Dotx.CountForAction(Username.Text)
        If lblTray.Text = "0" Then
            lblTray.Style.Add("CssClass", "")
            lblTray.Text = String.Empty
        End If

        If Not Me.Page.User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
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


    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            hfApplication.Value = a.Dotx '(0,1,2)
            hfRole.Value = AppAccess.ApplicationAccess(UserId.Text, hfApplication.Value)

            If hfRole.Value = 0 Then

                Me.Route.Attributes.Add("class", "hidden")
                Me.Tray.Attributes.Add("class", "hidden")
                Me.Receipts.Attributes.Add("class", "hidden")
                Me.GlobalSearch.Attributes.Add("class", "hidden")
                Me.Dashboard.Attributes.Add("class", "hidden")
                Me.RecordManage.Attributes.Add("class", "hidden")

            ElseIf hfRole.Value = 1 Then
                Me.GlobalSearch.Attributes.Add("class", "hidden")
                Me.Dashboard.Attributes.Add("class", "hidden")
                Me.RecordManage.Attributes.Add("class", "hidden")

            ElseIf hfRole.Value = 2 Then
                Me.GlobalSearch.Attributes.Add("class", " ")
                Me.NormalSearch.Attributes.Add("class", "hidden")

            Else
                Response.Redirect("~/Portal/Home.aspx")

            End If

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
        f.Modules = "Dotx"
        f.CreatedDate = Now
        f.CreatedBy = HttpContext.Current.User.Identity.Name.ToString()

        Dim fb As New FeedBackRepository
        fb.InsertQuickFeedBack(f)

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "notifyModal();", True)


    End Sub





End Class

