
Partial Class FeedBacks_Feedback
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            ReadFeedBacks()
        End If
    End Sub

    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString
    Dim MyOffice As String = UserProfile.GetOffice(Membership.GetUser().ProviderUserKey.ToString).ToString

    Sub ReadFeedBacks()

        GvFeedback.DataSource = FeedBackRepository.ReadFeedBack(Request.QueryString("id").ToString)
        GvFeedback.DataBind()
    End Sub


    Protected Sub GvFeedback_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lblUserId As Label = CType(e.Row.FindControl("lblUserId"), Label)
            Dim lblName As Label = CType(e.Row.FindControl("lblName"), Label)
            Dim Image1 As Image = CType(e.Row.FindControl("Image1"), Image)
            Dim lblFeedBack As Label = CType(e.Row.FindControl("lblFeedBack"), Label)

            Dim p As New PDS
            p = FeedBackRepository.ReadUsers(lblUserId.Text)
            lblName.Text = p.Firstname.ToString
            Image1.ImageUrl = p.TinNo.ToString

            Select Case lblFeedBack.Text.ToUpper
                Case "LIKE"
                    lblFeedBack.Text = "<i class='fa fa-thumbs-up fa-3x'></i> <br/><b>I LIKE IT!</b>"
                    lblFeedBack.ForeColor = Drawing.Color.LightGreen
                Case "SUGGESTION"
                    lblFeedBack.Text = "<i class='fa fa-lightbulb-o fa-3x'></i><br/> <b>SUGGESTION</b>"
                    lblFeedBack.ForeColor = Drawing.Color.Yellow
                Case "BAD"
                    lblFeedBack.Text = "<i class='fa fa-frown-o fa-3x'></i><br/> <b>BAD</b>"
                    lblFeedBack.ForeColor = Drawing.Color.Red
                Case "CONCERN"
                    lblFeedBack.Text = "<i class='fa  fa-meh-o fa-3x'></i><br/> <b>CONCERN</b>"
                    lblFeedBack.ForeColor = Drawing.Color.Orange
                Case Else
                    lblFeedBack.Text = "<i class='fa  fa-minus fa-3x'></i><br/> <b>NONE</b>"
                    lblFeedBack.ForeColor = Drawing.Color.LightGray
            End Select



        End If

    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim f As New FeedBacks

        f.Guid = Guid.NewGuid.ToString
        f.FeedBackGuid = Request.QueryString("id").ToString
        f.UserId = Membership.GetUser().ProviderUserKey.ToString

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
        f.CreatedDate = Now
        f.CreatedBy = ""


        Dim fr As New FeedBackRepository
        fr.InsertFeedBack(f)
        ReadFeedBacks()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "xModal();", True)
        lblMessage.Text = "Thankyou for your feedback <i class='fa fa-check'></i>"


    End Sub


    Protected Sub GvFeedback_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GvFeedback.PageIndex = e.NewPageIndex
        ReadFeedBacks()
    End Sub


End Class
