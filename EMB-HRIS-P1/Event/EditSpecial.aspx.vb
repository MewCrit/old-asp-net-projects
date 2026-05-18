
Imports System.Data
Imports System.IO

Partial Class Event_EditSpecial
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0
        If String.IsNullOrEmpty(Request.QueryString("id").ToString) Then

            Response.Redirect("NotFound.aspx")
        End If

        If Not Page.IsPostBack Then

            LoadProfile()
            ApplicationAccess()
            ReadSpecialEvent()
            ViewOffice()

        End If




    End Sub



    Sub LoadProfile()

        Try

            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)

        Catch ex As Exception

        End Try

    End Sub


    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            Dim App As String = a.EM
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, App.ToString)

            If hfRole.Value = 0 Then
                btnSave.Visible = False
                btnBack.Visible = False
                FuAttachments.Visible = False
                btnUpload1.Visible = False
            ElseIf hfRole.Value = 1 Then
                ' Do Nothing
            ElseIf hfRole.Value = 2 Then
                ' Do Nothing
            Else

            End If

        Catch ex As Exception

        End Try

    End Sub
    Sub ViewOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindOffice()
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()

    End Sub

    Protected Sub btnEvent_Click(sender As Object, e As EventArgs) Handles btnEvent.Click
        MultiView1.ActiveViewIndex = 0
    End Sub


    Protected Sub btnAttachments_Click(sender As Object, e As EventArgs) Handles btnAttachments.Click
        MultiView1.ActiveViewIndex = 1
        ReadFiles()
    End Sub




    Protected Sub btnRegistration_Click(sender As Object, e As EventArgs) Handles btnRegistration.Click
        MultiView1.ActiveViewIndex = 2
    End Sub

    Sub ReadSpecialEvent()


        Dim em As New EventManager
        em = EventManager.Read(Request.QueryString("id").ToString)

        lblEventNames.Text = em.EventName.ToString
        EventName.Text = em.EventName.ToString
        lblEventCode.Text = "Event Reference No:&nbsp; <label style='color:blue'>" + em.EventReferenceNo.ToString + "</label> "
        lblEventCategory.Text = "Category: &nbsp;<span class='badge bg-green'>" + em.EventCategory.ToString + "</span>"
        lblCreatedBy.Text = "Created By: &nbsp;" + em.CreatedBy.ToString
        lblCreatedDate.Text = "Created Date: &nbsp;" + CDate(em.CreatedDate).ToString("MMM dd, yyyy")
        lblOffice.Text = "Office: &nbsp;" + em.Office.ToString
        ddlOffice.SelectedValue = em.Office.ToString

        Dim ed As New EventDetails
        ed = EventDetails.Read(Request.QueryString("id").ToString)
        StartDate.Text = CDate(ed.StartingDate).ToString("MMM dd, yyyy")
        EndDate.Text = CDate(ed.EndingDate).ToString("MMM dd, yyyy")
        Duration.Text = ed.Duration
        Host.Text = ed.Host.ToString
        Venue.Text = ed.Venue.ToString
        Address.Text = ed.Address.ToString
        Latitude.Text = ed.Latitude.ToString
        Longitude.Text = ed.Longitude.ToString
        Remarks.Text = ed.Remarks.ToString


        Dim es As New SpecialEvent
        es = SpecialEvent.Read(Request.QueryString("id").ToString)
        RegStart.Text = es.RegistrationStart.ToString.Replace("12:00:00 AM", "")
        RegEnd.Text = es.RegistrationEnd.ToString.Replace("12:00:00 AM", "")
        RegRemark.Text = es.Remarks.ToString
        MaxParticipants.Text = CInt(es.MaxParticipants)





        hfRegistration.Value = es.OpenRegistration



        Dim publish As String = em.Post.ToString

        Select Case publish
            Case "True"
                lblPost.Text = "<span class='badge bg-green'>Published</span>"
                pnlRegistration.Visible = True
            Case Else
                lblPost.Text = "<span class='badge bg-red'>Pending for Publish</span>"
                pnlRegistration.Visible = False
        End Select


        Dim eb As New EventBanner
        eb = EventBanner.Read(Request.QueryString("id").ToString)
        Image1.ImageUrl = eb.FilePath.ToString


    End Sub

    Private Function UploadFileAttachments(ByVal fu As FileUpload) As String

        If String.IsNullOrEmpty(fu.FileName) Or EventAttachments.CheckPDF(Path.GetExtension(fu.FileName).ToString) = False Then

        Else
            Dim sGUIDPath As String = "~/Event/attachments/" + Guid.NewGuid.ToString + "-" + fu.FileName
            fu.SaveAs(MapPath(sGUIDPath.ToString))
            Return sGUIDPath.ToString
        End If

    End Function


    Sub UploadFile()

        Dim ea As New EventAttachments
        ea.EventGuid = Request.QueryString("id").ToString
        ea.FileName = FuAttachments.FileName.ToString
        ea.FileSize = FuAttachments.FileContent.Length / 1000
        ea.FilePath = UploadFileAttachments(FuAttachments).ToString
        ea.FileType = "pdf"
        ea.DateUploaded = Now
        ea.UploadedBy = hfName.Value
        ea.Upload(ea)

        ReadFiles()
    End Sub


    Sub ReadFiles()


        GVAttachment.DataSource = EventAttachments.Read(Request.QueryString("id").ToString)
        GVAttachment.DataBind()

    End Sub

    Protected Sub btnUpload1_Click(sender As Object, e As EventArgs) Handles btnUpload1.Click
        Try
            UploadFile()
            MultiView1.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = " <i Class='fa fa-check'></i> File Successfully Uploaded."
            lblMessages.ForeColor = System.Drawing.Color.Green
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

    End Sub


    Protected Sub GVAttachment_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            EventAttachments.Delete(CInt(e.CommandArgument))
            ReadFiles()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = " <i class='fa fa-check'></i> Sucessfully Deleted."
            lblMessages.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 1
        End If

    End Sub


    Protected Sub GVAttachment_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(2).Text = "pdf" Then
                e.Row.Cells(2).Text = "<span class='badge bg-red'>pdf</span>"
            End If

        End If

    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        CreateEvent()
        ReadSpecialEvent()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblMessages.Text = " <i class='fa fa-check'></i> Sucessfully Save."
        lblMessages.ForeColor = System.Drawing.Color.Green
    End Sub


    Sub CreateEvent()
        '' Event '' 

        Dim em As New EventManager
        em.Guid = Request.QueryString("id").ToString
        em.EventName = EventName.Text
        em.EventCategory = "Special Event"
        em.EventReferenceNo = "SE-" + EventCodes.EventReferenceCode.ToString
        em.Status = ""
        em.Office = hfOffice.Value
        em.CreatedDate = Now
        em.CreatedBy = hfName.Value
        em.UpdatedDate = Now
        em.UpdatedBy = hfName.Value
        em.Create(em)

        '' EventDetails ''

        Dim ed As New EventDetails
        ed.Guid = Guid.NewGuid.ToString
        ed.EventGuid = Request.QueryString("id").ToString
        ed.StartingDate = StartDate.Text
        ed.EndingDate = EndDate.Text
        ed.Duration = CInt(Duration.Text)
        ed.Host = Host.Text
        ed.HostOffice = HostOffice.Text
        ed.Venue = Venue.Text
        ed.Address = Address.Text
        ed.Latitude = Decimal.Parse(Latitude.Text)
        ed.Longitude = Decimal.Parse(Longitude.Text)
        ed.NumberofParticioants = 0
        ed.TotalCost = 0
        ed.Remarks = Remarks.Text
        ed.CreatedDate = Now
        ed.CreatedBy = hfName.Value
        ed.UpdatedDate = Now
        ed.UpdatedBy = hfName.Value
        ed.VenueGuid = Guid.NewGuid.ToString
        ed.Create(ed)

        '' Event Banner ''

        Dim eb As New EventBanner
        eb.EventGuid = Request.QueryString("id").ToString
        eb.FileName = FileUpload1.FileName.ToString
        eb.FileSize = FileUpload1.FileContent.Length / 100
        eb.FilePath = Image1.ImageUrl.ToString
        eb.Upload(eb)

        '' Special Event '' 

        Select Case RegConfirm.Value
            Case "Open"
                SpecialEvent.Create(Request.QueryString("id").ToString, EventName.Text, RegStart.Text, RegEnd.Text, CInt(MaxParticipants.Text), RegRemark.Text, 1, hfName.Value, Now)
            Case Else
                SpecialEvent.Create(Request.QueryString("id").ToString, EventName.Text, String.Empty, String.Empty, 0, "Open for everyone", 0, hfName.Value, Now)
                RegStart.Text = String.Empty
                RegEnd.Text = String.Empty
                MaxParticipants.Text = String.Empty
                Remarks.Text = String.Empty

        End Select



    End Sub



    Protected Sub btnPublic_Click(sender As Object, e As EventArgs) Handles btnPublic.Click

        Try

            If lblPost.Text = "<span class='badge bg-green'>Published</span>" Then
                PublishingEvents.PublishEvent(Request.QueryString("id").ToString, 0)
            Else
                PublishingEvents.PublishEvent(Request.QueryString("id").ToString, 1)
            End If

            Me.ReadSpecialEvent()


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = " <i class='fa fa-check'></i> Sucessfully Changed."
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = " <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

    End Sub
End Class
