Imports System.Data
Imports System.IO
Imports System.Security.Cryptography

Partial Class Personnel_Profile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Me.Multiview1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then

            RetrieveUserLedger()

            GetAppointments()
            '   GetPlantilla()
            RetrieveOffice()
            OnPointSystem()

        End If
        Page.Header.Title = lblName.Text

        Accesibility()
    End Sub


    Sub RetrieveUserLedger()

        Try

            Dim r As New UserProfile


            If String.IsNullOrEmpty(Request.QueryString("userID").ToString) Then

                r = UserProfile.ReadUserLedger(UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))


            Else
                r = UserProfile.ReadUserLedger(Request.QueryString("userID").ToString)

            End If

            txtFullName.Text = r.FullName.ToString
            lblName.Text = r.FullName.ToString
            lblSalaryGrade.Text = r.SalaryGrade
            txtContact.Text = r.Contact.ToString
            lblEmail.Text = r.Email.ToString
            lblContact.Text = r.Contact.ToString
            txtEmail.Text = r.Email.ToString
            txtAbout.Text = r.About.ToString
            lblAbout.Text = r.About.ToString
            lblID.Text = r.EmployeeNumber.ToString
            txtEmployeeNumber.Text = r.EmployeeNumber.ToString
            ddlAppointmentStatus.SelectedValue = r.Appointment.ToString
            lblPosition.Text = r.Position.ToString
            lblOffice.Text = r.Office.ToString
            txtPosition.Text = r.Position.ToString
            txtItemNo.Text = r.ItemCode.ToString
            ddlSalaryGrade.SelectedValue = lblSalaryGrade.Text
            txtActualSalary.Text = r.actualSalary


            ' Dec 23, 2017
            Select Case r.Appointment.ToLower()
                Case "regular"
                    lblHired.Text = r.DateRegular.ToString.Replace("12:00:00 AM", "")
                Case Else
                    lblHired.Text = r.DateHired.ToString.Replace("12:00:00 AM", "")
            End Select


            txtDateAppointment.Text = r.DateofAppointment.ToString
            txtDateLastAppointment.Text = r.DateofLastAppointment.ToString

            lblStatus.Text = r.Appointment.ToString
            Dim appStat As String = Trim(r.Appointment.ToString)

            Select Case appStat.ToLower()

                Case "Contractual"
                    lblStatus.Attributes.Add("CssClass", "badge bg-green")
                Case "Regular"
                    lblStatus.Attributes.Add("CssClass", "badge bg-blue")
                Case "Consultant"
                    lblStatus.Attributes.Add("CssClass", "badge bg-red")
                Case Else
                    lblStatus.Attributes.Add("CssClass", "badge bg-violet")

            End Select

            ddlOffice.SelectedValue = r.OfficeCode.ToString
            ckPresent.Checked = r.Present
            txtDateHired.Text = r.DateHired.ToString.Replace("12:00:00 AM", "")
            UserImage.ImageUrl = r.PhotoPath.ToString

            ' Dec 12, 2017

            Dim appointDate As String = String.Empty

            If r.Appointment = "Regular" Then
                appointDate = r.DateRegular
            Else
                appointDate = r.DateHired
            End If

            Dim yr As Integer = DateDiff(DateInterval.Year, Convert.ToDateTime(appointDate), Now) - 1
            Dim month As Integer = DateDiff(DateInterval.Month, Convert.ToDateTime(appointDate), Now) Mod 12
            Dim day As Integer = DateDiff(DateInterval.Day, Convert.ToDateTime(appointDate), Now) Mod 30 - 10
            If yr.ToString.Contains("-1") Then
                yr = 0
            End If
            lblYearsService.Text = (yr + 1) & " Years, " & month & " Months "


        Catch ex As Exception

        End Try


    End Sub











    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        If AccessLevel.Value = 1 Then
            PanelAdmin.Visible = True
        Else
            PanelAdmin.Visible = False
        End If
    End Sub


    Protected Sub btnSaveProfile_Click(sender As Object, e As EventArgs) Handles btnSaveProfile.Click

        UserProfile.InsertUserLedgerinProfile(Request.QueryString("userID").ToString, txtEmployeeNumber.Text, txtFullName.Text, txtContact.Text, txtEmail.Text, ddlOffice.SelectedValue, ddlAppointmentStatus.SelectedItem.Text, txtPosition.Text, txtItemNo.Text, ddlSalaryGrade.SelectedItem.Text, CType(txtActualSalary.Text, Decimal), txtAbout.Text, txtDateHired.Text, txtDateAppointment.Text, txtDateLastAppointment.Text, ckPresent.Checked, Now, Now)
        RetrieveUserLedger()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
        lblModalMessage.ForeColor = Drawing.Color.Green
        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved User Profile"

    End Sub


    Sub GetAppointments()

        Dim g As New Personnel
        Dim ds As DataSet = g.BindAppointment()
        ddlAppointmentStatus.DataTextField = "Appointment"
        ddlAppointmentStatus.DataValueField = "Appointment"
        ddlAppointmentStatus.DataSource = ds
        ddlAppointmentStatus.DataBind()

    End Sub


    Sub GetPlantilla()

        Dim g As New Personnel
        Dim ds As DataSet = g.BindPlantilla()
        'ddlPlantilla.DataTextField = "Plantilla"
        'ddlPlantilla.DataValueField = "SalaryGrade"
        'ddlPlantilla.DataSource = ds
        'ddlPlantilla.DataBind()

    End Sub



    Sub RetrieveOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindOffice()
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()

    End Sub


    Protected Sub btnChangePassword_Click(sender As Object, e As EventArgs) Handles btnChangePassword.Click
        Me.Multiview1.ActiveViewIndex = 1

    End Sub
    Protected Sub ChangePassword_Click(sender As Object, e As EventArgs) Handles ChangePassword.Click
        Try

            If Me.NewPassword.Text <> Me.ConfirmPassword.Text Then
                Throw New Exception()
            Else
                'verify password length
                If Len(Me.NewPassword.Text) < 7 Then
                    Throw New Exception()
                Else
                    If Me.NewPassword.Text <> Me.ConfirmPassword.Text Then
                        Throw New Exception("didntmatch")
                        Exit Sub

                    End If

                    Dim hashedProvider As SqlMembershipProvider = DirectCast(Membership.Providers("HashedProvider"), SqlMembershipProvider)
                    Dim encryptedProvider As SqlMembershipProvider = DirectCast(Membership.Providers("EncryptedProvider"), SqlMembershipProvider)

                    Dim xPassword As String = HashPassword(NewPassword.Text, GenerateSalt)

                    Dim xUser As MembershipUser = Membership.GetUser(User.Identity.Name)
                    If xUser.ChangePassword(Me.OldPassword.Text, NewPassword.Text) = True Then

                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                        lblModalMessage.ForeColor = Drawing.Color.Green
                        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Changed Password. Please never forget your password."
                        ErrorMessage.ForeColor = Drawing.Color.Green
                    Else
                        Throw New Exception()
                    End If
                End If
            End If
            Me.Multiview1.ActiveViewIndex = 1

        Catch ex As Exception
            If ex.Message = "didntmatch" Then
                ClientScript.RegisterStartupScript(Me.GetType, "AddFail", "alert('New password value did not match with confirm field value.');", True)

            Else
                ClientScript.RegisterStartupScript(Me.GetType, "AddFail", "alert('Minimum required password length is 7 with at least 1 Non-alphanumeric Characters.');", True)
            End If
            Me.Multiview1.ActiveViewIndex = 1

        End Try

    End Sub

    Protected Sub btnGoback1_Click(sender As Object, e As EventArgs) Handles btnGoback1.Click
        Me.Multiview1.ActiveViewIndex = 0

    End Sub



    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or Inventory.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Personnel/MiscPhoto/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("Style", "background-color:#e74c3c")
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            Multiview1.ActiveViewIndex = 2
        End Try

    End Function




    Public Function HashPassword(pass As String, salt As String) As String
        Dim bIn As Byte() = Encoding.Unicode.GetBytes(pass)
        Dim bSalt As Byte() = Convert.FromBase64String(salt)
        Dim bAll As Byte() = New Byte(bSalt.Length + (bIn.Length - 1)) {}
        Dim bRet As Byte() = Nothing

        System.Buffer.BlockCopy(bSalt, 0, bAll, 0, bSalt.Length)
        System.Buffer.BlockCopy(bIn, 0, bAll, bSalt.Length, bIn.Length)

        ' this assumes a Hashed password (PasswordFormat = 1)
        Dim s As HashAlgorithm = HashAlgorithm.Create(Membership.HashAlgorithmType)
        bRet = s.ComputeHash(bAll)

        Return Convert.ToBase64String(bRet)
    End Function


    Public Function GenerateSalt() As String
        Dim rng As RNGCryptoServiceProvider = New RNGCryptoServiceProvider
        Dim buff As Byte() = {128}
        rng.GetBytes(buff)
        Return Convert.ToBase64String(buff)
    End Function


    ''''''''''''''''''' POINT SYSTEM '''''''''''''''''''



    Sub OnPointSystem()

        Dim UserId As String = Request.QueryString("userID").ToString

        '' Breakdowns
        lblEducation.Text = "Education:  &nbsp;<b>" + PointSystem.PointEducation(UserId.ToString).ToString + "</b>"
        lblEligibility.Text = "Eligibility:  &nbsp;<b>" + PointSystem.PointEligibility(UserId.ToString).ToString + "</b>"
        lblWorkExperience.Text = "Work Experience:  &nbsp;<b>" + PointSystem.PointWorkExperience(UserId.ToString).ToString + "</b>"
        lblVoluntary.Text = "Voluntary Work:  &nbsp;<b>" + PointSystem.PointVoluntaries(UserId.ToString).ToString + "</b>"
        lblTraining.Text = "Trainings:  &nbsp;<b>" + PointSystem.PointTrainings(UserId.ToString).ToString + "</b>"
        lblOthers.Text = "Others:  &nbsp;<b> " + PointSystem.PointOthers(UserId.ToString).ToString + "</b>"

        lblPercent.Text = Math.Abs(CInt(PointSystem.GetPoints(UserId.ToString) / 3))

        If CInt(lblPercent.Text) <= 10 Then

            lblRank.Text = "<i class='fa  fa-child'></i> Intern "
            lblRank.Attributes.Add("style", "color:#2ecc71")
            divPercentage.Attributes.Add("class", "c100 p10 big")

        ElseIf CInt(lblPercent.Text) <= 20 Then

            lblRank.Text = "<i class='fa  fa-child'></i> Intern "
            lblRank.Attributes.Add("style", "color:#2ecc71")
            divPercentage.Attributes.Add("class", "c100 p20 big")

        ElseIf CInt(lblPercent.Text) <= 30 Then

            lblRank.Text = "<i class='fa  fa-child'></i> Intern "
            lblRank.Attributes.Add("style", "color:#2ecc71")
            divPercentage.Attributes.Add("class", "c100 p30 big")

        ElseIf CInt(lblPercent.Text) <= 40 Then

            lblRank.Text = "<i class='fa  fa-black-tie'></i> Performer"
            lblRank.Attributes.Add("style", "color:#3498db")
            divPercentage.Attributes.Add("class", "c100 p40 big")

        ElseIf CInt(lblPercent.Text) <= 50 Then

            lblRank.Text = "<i class='fa  fa-black-tie'></i> Performer"
            lblRank.Attributes.Add("style", "color:#3498db")
            divPercentage.Attributes.Add("class", "c100 p50 big")

        ElseIf CInt(lblPercent.Text) <= 60 Then

            lblRank.Text = "<i class='glyphicon glyphicon-thumbs-up'></i> Outstanding"
            lblRank.Attributes.Add("style", "color:#9b59b6")
            divPercentage.Attributes.Add("class", "c100 p60 big")

        ElseIf CInt(lblPercent.Text) <= 70 Then

            lblRank.Text = "<i class='glyphicon glyphicon-thumbs-up'></i> Outstanding"
            lblRank.Attributes.Add("style", "color:#9b59b6")
            divPercentage.Attributes.Add("class", "c100 p70 big")

        ElseIf CInt(lblPercent.Text) <= 80 Then

            lblRank.Text = "<i class='glyphicon glyphicon-star'></i> Leader"
            lblRank.Attributes.Add("style", "color:#e74c3c")
            divPercentage.Attributes.Add("class", "c100 p80 big")

        ElseIf CInt(lblPercent.Text) <= 90 Then

            lblRank.Text = "<i class='glyphicon glyphicon-star'></i> Leader"
            lblRank.Attributes.Add("style", "color:#e74c3c")
            divPercentage.Attributes.Add("class", "c100 p90 big")
        Else

            lblRank.Text = "<i class='glyphicon glyphicon-star'></i> <i class='glyphicon glyphicon-star'></i> Director"
            lblRank.Attributes.Add("style", "color:#1abc9c")
            divPercentage.Attributes.Add("class", "c100 p100 big")

        End If




    End Sub






End Class
