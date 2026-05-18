
Partial Class Event_ViewSpecial
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            LoadProfile()
            EventProfile()
            ReadFiles()

        End If
        lblName.Text = hfName.Value
        lblOffice.Text = hfOffice.Value
        lblEmail.Text = hfEmail.Value
        lblContact.Text = hfContact.Value
        lblPosition.Text = UserProfile.GetPosition(hfGuid.Value)



    End Sub


    Sub LoadProfile()

        Try

            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)
            hfEmail.Value = UserProfile.GetEmail(hfGuid.Value)
            hfContact.Value = UserProfile.GetContact(hfGuid.Value)


        Catch ex As Exception

        End Try

    End Sub


    Sub ReadFiles()


        GVAttachment.DataSource = EventAttachments.Read(Request.QueryString("id").ToString)
        GVAttachment.DataBind()

    End Sub


    Sub ReadParticipants()

        GVparticipants.DataSource = EventParticipants.Read(Request.QueryString("id").ToString)
        GVparticipants.DataBind()



    End Sub

    Sub EventProfile()


        Dim em As New EventManager
        em = EventManager.Read(Request.QueryString("id").ToString)
        EventName.Text = em.EventName.ToString

        Dim ed As New EventDetails
        ed = EventDetails.Read(Request.QueryString("id").ToString)
        Remarks.Text = ed.Remarks.ToString

        If String.Compare(ed.StartingDate, ed.EndingDate) = False Then
            lblInfo.Text = "From " + Convert.ToDateTime(ed.StartingDate).ToString("MMMM dd, yyyy") + " with a Duration of " + ed.Duration.ToString + " hours and it will be Hosted by " + ed.HostOffice.ToString + "."
        Else
            lblInfo.Text = "From " + Convert.ToDateTime(ed.StartingDate).ToString("MMMM dd, yyyy") + " to " + Convert.ToDateTime(ed.EndingDate).ToString("MMMM dd, yyyy") + " will be Hosted by " + ed.HostOffice.ToString + "."
        End If

        lblAddress.Text = ed.Address.ToString + " , " + ed.Venue.ToString
        CreatedDate.Text = Convert.ToDateTime(ed.CreatedDate.ToString).ToString("MMMM dd, yyyy")

        Dim eb As New EventBanner
        eb = EventBanner.Read(Request.QueryString("id").ToString)
        Banner.ImageUrl = eb.FilePath.ToString

        Dim se As New SpecialEvent
        se = SpecialEvent.Read(Request.QueryString("id").ToString)

        lblMaximumParticipants.Text = "<label style='color:red'>" + se.MaxParticipants.ToString + "</label> / <label style='color:blue'> " + (GVparticipants.Rows.Count).ToString + "</label>"
        lblDate.Text = "From <label style='color:blue'>" + CDate(se.RegistrationStart).ToString("MMMM dd, yyyy") + "</label>&nbsp; To&nbsp; <label style='color:blue'>" + CDate(se.RegistrationEnd).ToString("MMMM dd, yyyy") + "</label>"

        hfDate1.Value = CDate(se.RegistrationStart).ToString("MMM dd, yyyy hh:mm:ss")
        hfDate2.Value = CDate(se.RegistrationEnd).ToString("MMM dd, yyyy hh:mm:ss")

        If se.OpenRegistration = False Then
            btnregister.Text = "Open For Everyone"
            btnregister.Enabled = False
        Else
            btnregister.Text = "<i class='fa fa-pencil-square'></i> Click Here to Register"
            btnregister.Enabled = True
        End If


        txtlat.Text = CDec(ed.Latitude)
        txtlong.Text = CDec(ed.Longitude)


    End Sub

    Sub ValidateName()


        Dim fullName As String = String.Empty

        For Each row As GridViewRow In GVparticipants.Rows

            If row.Cells(0).Text = hfName.Value Then

                btnRegisterModal.Attributes.Add("style", "display:none")
            End If

        Next


    End Sub



    Protected Sub btnregister_Click(sender As Object, e As EventArgs) Handles btnregister.Click
        MultiView1.ActiveViewIndex = 1
        ReadParticipants()
        EventProfile()
        ValidateName()
    End Sub


    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try
            EventParticipants.Insert(Guid.NewGuid.ToString(), hfGuid.Value, Request.QueryString("id").ToString, lblName.Text, lblPosition.Text, lblOffice.Text, lblEmail.Text, lblContact.Text, 0, txtReasons.Text, Now, lblName.Text)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i class='fa fa-check'></i> Successfully Saved!"
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try
        MultiView1.ActiveViewIndex = 1

    End Sub



    Protected Sub GVparticipants_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(6).Text = "True" Then
                e.Row.Cells(6).Text = "<span class='badge bg-green'><i class='fa fa-check'></i> </span> "
            Else
                e.Row.Cells(6).Text = "<span class='badge bg-red'><i class='fa fa-close'></i> </span> "
            End If

        End If

    End Sub



End Class
