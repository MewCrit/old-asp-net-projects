
Imports System.Data
Imports System.IO

Partial Class Event_Special
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            ViewOffice()



            ddlOffice.SelectedValue = hfOffice.Value


        End If


        hiddenGuid.Text = Guid.NewGuid.ToString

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
                Response.Redirect("NotFound.aspx")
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



    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or EventBanner.FileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Event/banner/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try

    End Function


    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        Try
            Dim fp As String = UploadFile(FileUpload1).ToString
            Image1.ImageUrl = fp.ToString

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try

    End Sub



    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("NewEvent.aspx")
    End Sub


    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        CreateEvent()
    End Sub


    Sub CreateEvent()

        '' Event '' 

        Dim em As New EventManager
        em.Guid = hiddenGuid.Text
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
        ed.EventGuid = hiddenGuid.Text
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
        eb.EventGuid = hiddenGuid.Text
        eb.FileName = FileUpload1.FileName.ToString
        eb.FileSize = FileUpload1.FileContent.Length / 100
        eb.FilePath = Image1.ImageUrl.ToString
        eb.Upload(eb)

        '' Special Event ''


        Select Case RegConfirm.Value
            Case "Open"
                SpecialEvent.Create(hiddenGuid.Text, EventName.Text, RegStart.Text, RegEnd.Text, CInt(MaxParticipants.Text), RegRemark.Text, 1, hfName.Value, Now)
            Case Else
                SpecialEvent.Create(hiddenGuid.Text, EventName.Text, RegStart.Text, RegEnd.Text, CInt(MaxParticipants.Text), "Open for everyone", 0, hfName.Value, Now)
        End Select

        Response.Redirect("EditSpecial.aspx?id=" + hiddenGuid.Text)


    End Sub







End Class
