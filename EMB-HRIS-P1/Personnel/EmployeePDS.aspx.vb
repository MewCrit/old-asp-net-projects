Imports System.Data
Imports System.IO

Partial Class Personnel_EmployeePDS
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        If Not Page.IsPostBack Then
            Accesibility()
            ReadAvailableGuid()
            ReadData()
            ViewRegionalOffice()
            ReadTags()
            UserImage.ImageUrl = UserProfile.GetPhoto(Request.QueryString("userID").ToString)
        End If
        Page.Header.Title = Titles.Text + " " + Firstname.Text + " " + Surname.Text
        lblName.Text = Titles.Text + " " + Firstname.Text + " " + Surname.Text + "  "
        lblPosition.Text = UserProfile.GetPosition(Request.QueryString("userID").ToString)
        lblOffice.Text = UserProfile.GetOffice(Request.QueryString("userID").ToString)
        MultiView1.ActiveViewIndex = 0
        MultiView2.ActiveViewIndex = 0
        MultiView3.ActiveViewIndex = 0
        MultiView4.ActiveViewIndex = 0


    End Sub

    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        If AccessLevel.Value = 1 Then

        Else
            Response.Redirect("~/Personnel/PDS.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))

        End If
    End Sub

    Sub ReadData()
        RetrieveBasicInfo()
        RetieveFamily()
        GetChildren()
        ReadEducationalBackground()
        GetEligibility()
        GetWorExperience()
        GetVoluntary()
        GetTrainings()
        GetSkills()
        GetRecognition()
        GetMembership()
        RetrieveSurveys()
        ReadReference()
        ReadAllAttachments()
        ReadGovIDs()
    End Sub

    ' Read and Insert new Guid

    Sub ReadAvailableGuid()

        Try
            PDS.InsertPDSGuid(Request.QueryString("userID").ToString, Guid.NewGuid.ToString)
            lblPDSguid.Text = PDS.ReadPDSGuid(Request.QueryString("userID").ToString)

        Catch ex As Exception

            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            'lblModalMessage.ForeColor = Drawing.Color.Red
            'lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""

        End Try


    End Sub


    ' Step by Step Button


    Protected Sub ddlMenu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlMenu.SelectedIndexChanged

        If ddlMenu.SelectedItem.Text = "Basic Information".Trim Then
            MultiView1.ActiveViewIndex = 0
        ElseIf ddlMenu.SelectedItem.Text = "Family" Then
            MultiView1.ActiveViewIndex = 1
        ElseIf ddlMenu.SelectedItem.Text = "Education" Then
            MultiView1.ActiveViewIndex = 2
        ElseIf ddlMenu.SelectedItem.Text = "Eligibility" Then
            MultiView1.ActiveViewIndex = 3
        ElseIf ddlMenu.SelectedItem.Text = "Work Experience" Then
            MultiView1.ActiveViewIndex = 4
        ElseIf ddlMenu.SelectedItem.Text = "Trainings" Then
            MultiView1.ActiveViewIndex = 5
        ElseIf ddlMenu.SelectedItem.Text = "Other Information" Then
            MultiView1.ActiveViewIndex = 6
        ElseIf ddlMenu.SelectedItem.Text = "Attachments" Then
            MultiView1.ActiveViewIndex = 8
            ReadAllAttachments()
        ElseIf ddlMenu.SelectedItem.Text = "Reference / Government IDs" Then
            MultiView1.ActiveViewIndex = 7

        End If

    End Sub



    Protected Sub btnChildrenView_Click(sender As Object, e As EventArgs) Handles btnChildrenView.Click
        MultiView1.ActiveViewIndex = 1
        MultiView4.ActiveViewIndex = 1
    End Sub

    Protected Sub btnFamilyView_Click(sender As Object, e As EventArgs) Handles btnFamilyView.Click
        MultiView1.ActiveViewIndex = 1
        MultiView4.ActiveViewIndex = 0
    End Sub



    Protected Sub btnWorkView_Click(sender As Object, e As EventArgs) Handles btnWorkView.Click
        MultiView1.ActiveViewIndex = 4
        MultiView2.ActiveViewIndex = 0
    End Sub

    Protected Sub btnVoluntaryView_Click(sender As Object, e As EventArgs) Handles btnVoluntaryView.Click
        MultiView1.ActiveViewIndex = 4
        MultiView2.ActiveViewIndex = 1
    End Sub



    Protected Sub btnTrainingView_Click(sender As Object, e As EventArgs) Handles btnTrainingView.Click
        MultiView1.ActiveViewIndex = 5
        MultiView3.ActiveViewIndex = 0
    End Sub


    Protected Sub btnOtherView_Click(sender As Object, e As EventArgs) Handles btnOtherView.Click
        MultiView1.ActiveViewIndex = 5
        MultiView3.ActiveViewIndex = 1
    End Sub





    ' Dropdown Bindings









    ''' RETRIEVING BAIC INFO '''

    Sub RetrieveBasicInfo()

        Try

            ' Basic Information

            Dim b As New PDS
            b = PDS.GetPersonalDataSheet(lblPDSguid.Text)

            Surname.Text = b.Surname.ToString
            Firstname.Text = b.Firstname.ToString
            Middlename.Text = b.Middlename.ToString
            Titles.Text = b.Title.ToString
            Extensioname.Text = b.Extension.ToString
            DateofBirth.Text = b.Birthdate.ToString.Replace("12:00:00 AM", "")
            BirthPlace.Text = b.PlaceofBirth.ToString
            Religions.Text = b.Religion.ToString
            Political.Text = b.Political.ToString
            Height.Text = CType(b.Height, Decimal)
            Weight.Text = CType(b.Weight, Decimal)
            BloodType.Text = b.BloodType.ToString
            GSISNo.Text = b.GSISNo.ToString
            PagIBIGNo.Text = b.PagIBIGNo.ToString
            PhilhealthNo.Text = b.PhilHealthNo.ToString
            SSSNo.Text = b.SSSNo.ToString
            TinNo.Text = b.TinNo.ToString
            AgencyNo.Text = b.AgencyEmployeeNo.ToString
            ShirtSize.Text = b.ShirtSize.ToString
            ShoeSize.Text = b.ShoeSize.ToString
            Colors.Text = PDS.Colorways(b.Colors.ToString)




            ' Citizenship

            Dim ct As New PDS
            ct = PDS.GetCitizenship(lblPDSguid.Text)
            isFilipino.Checked = ct.Filipino
            isDual.Checked = ct.DualCitizenShip
            isBirth.Checked = ct.byBirth
            isNaturralized.Checked = ct.byNaturalization
            Countries.Text = ct.IndicateCountry.ToString

            ' Gender

            Dim g As New PDS
            g = PDS.GetGender(lblPDSguid.Text)
            isMale.Checked = g.Male
            isFemale.Checked = g.Female


            ' Civil Status

            Dim cs As New PDS
            cs = PDS.GetCivilStatus(lblPDSguid.Text)
            isSingle.Checked = cs.Singles
            isMarried.Checked = cs.Married
            isWidowed.Checked = cs.Widowed
            isSeparated.Checked = cs.Separated
            isOthers.Checked = cs.Others

            ' Residential Address

            Dim ra As New PDS
            ra = PDS.GetResidentialAddress(lblPDSguid.Text)
            Me.ResidentialLotNo.Text = ra.LotNo.ToString
            Me.ResidentialStreet.Text = ra.Street.ToString
            Me.ResidentialSubdivision.Text = ra.Subdivision.ToString
            Me.ResidentialBarangay.Text = ra.Barangay.ToString
            Me.ResidentialCity.Text = ra.City.ToString
            Me.ResidentialProvince.Text = ra.Province.ToString
            Me.ResidentialZipCode.Text = ra.ZipCode.ToString
            Me.ResidentialLongitude.Text = ra.Longitude.ToString
            Me.ResidentialLatitude.Text = ra.Latitude.ToString


            ' Permanent Address

            Dim pa As New PDS
            pa = PDS.GetPermanentAddress(lblPDSguid.Text)
            Me.PermanentLotNo.Text = pa.LotNo.ToString
            Me.PermanentStreet.Text = pa.Street.ToString
            Me.PermanentSubdivision.Text = pa.Subdivision.ToString
            Me.PermanentBarangay.Text = pa.Barangay.ToString
            Me.PermanentCity.Text = pa.City.ToString
            Me.PermanentProvince.Text = pa.Province.ToString
            Me.PermanentZipCode.Text = pa.ZipCode.ToString
            Me.PermanentLongitude.Text = pa.Longitude.ToString
            Me.PermanentLatitude.Text = pa.Latitude.ToString

            ' Contacts

            Dim c As New PDS
            c = PDS.GetContact(lblPDSguid.Text)
            Me.Email.Text = c.Email.ToString
            Me.PhoneContact.Text = c.Telephone.ToString
            Me.Mobile.Text = c.MobileNo.ToString


        Catch ex As Exception
            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            'lblModalMessage.ForeColor = Drawing.Color.Red
            'lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
        End Try



    End Sub



    Protected Sub btnResidentialMap_Click(sender As Object, e As EventArgs) Handles btnResidentialMap.Click
        MapIndicator.Text = "Residential Address"
        lblAddress.Text = "Residential"
        lblLatitude.Text = ResidentialLatitude.Text
        lblLongitude.Text = ResidentialLongitude.Text

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "zModal();", True)
    End Sub

    Protected Sub btnPermanentMap_Click(sender As Object, e As EventArgs) Handles btnPermanentMap.Click
        MapIndicator.Text = "Permanent Address"
        lblAddress.Text = "Permanent"
        lblLatitude.Text = PermanentLatitude.Text
        lblLongitude.Text = PermanentLongitude.Text

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "zModal();", True)
    End Sub



    '' RETRIEVE FAMILY ''

    Sub RetieveFamily()

        Try
            'Spouse

            Dim rs As New PDS
            rs = PDS.GetSpouse(lblPDSguid.Text)
            Me.SpouseSurname.Text = rs.Surname.ToString
            Me.SpouseFirstName.Text = rs.Firstname.ToString
            Me.SpouseExtension.Text = rs.Extension.ToString
            Me.SpouseMiddleName.Text = rs.Middlename.ToString
            Me.SpouseOcupation.Text = rs.Occupation.ToString
            Me.SpouseEmployer.Text = rs.Employer.ToString
            Me.SpouseBuisinessAddress.Text = rs.BuisinessAddress.ToString
            Me.SpouseTelephone.Text = rs.TelephoneNo.ToString

            ' Father

            Dim f As New PDS
            f = PDS.GetFather(lblPDSguid.Text)
            Me.FatherSurname.Text = f.Surname.ToString
            Me.FatherFirstName.Text = f.Firstname.ToString
            Me.FatherExtension.Text = f.Extension.ToString
            Me.FatherMiddleName.Text = f.Middlename.ToString

            ' Mother

            Dim m As New PDS
            m = PDS.GetMother(lblPDSguid.Text)
            Me.MotherMaidenName.Text = m.MaidenName.ToString
            Me.MotherSurname.Text = m.Surname.ToString
            Me.MotherFirstName.Text = m.Firstname.ToString
            Me.MotherExtension.Text = m.Extension.ToString
            Me.MotherMiddleName.Text = m.Middlename.ToString


        Catch ex As Exception

        End Try



    End Sub


    Sub GetChildren()

        Dim c As New PDS
        Dim ds As DataSet = c.GetChildrens(lblPDSguid.Text)
        GVChildren.DataSource = ds
        GVChildren.DataBind()

    End Sub



    Protected Sub btnSaveFamily_Click(sender As Object, e As EventArgs) Handles btnSaveFamily.Click
        Try

            PDS.InsertSpouse(lblPDSguid.Text, Me.SpouseSurname.Text, SpouseFirstName.Text, SpouseExtension.Text, SpouseMiddleName.Text, SpouseOcupation.Text, SpouseEmployer.Text, SpouseBuisinessAddress.Text, SpouseTelephone.Text)
            PDS.InsertFather(lblPDSguid.Text, Me.FatherSurname.Text, FatherFirstName.Text, FatherExtension.Text, FatherMiddleName.Text)
            PDS.InsertMother(lblPDSguid.Text, Me.MotherMaidenName.Text, Me.MotherSurname.Text, MotherFirstName.Text, MotherExtension.Text, MotherMiddleName.Text)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Family to the Database.."

            MultiView1.ActiveViewIndex = 1
            MultiView4.ActiveViewIndex = 0

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            MultiView1.ActiveViewIndex = 1
        End Try

    End Sub






    Protected Sub GVChildren_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            PDS.DeleteChild(e.CommandArgument)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

            GetChildren()

            MultiView1.ActiveViewIndex = 1
            MultiView4.ActiveViewIndex = 1

        End If

    End Sub



    '' EDUCATION ''



    Sub ReadEducationalBackground()

        Dim r As New PDS
        Dim ds As DataSet = r.GetEducationalBackground(lblPDSguid.Text)
        GVEducation.DataSource = ds
        GVEducation.DataBind()

    End Sub

    Protected Sub GVEducation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEducation.SelectedIndexChanged


    End Sub

    Protected Sub GVEducation_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Cells(4).Text.Replace("1900-01-01", " ")
        End If

    End Sub





    Protected Sub GVEducation_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            PDS.DeleteEducation(e.CommandArgument)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."
            ReadEducationalBackground()
            MultiView1.ActiveViewIndex = 2

        ElseIf e.CommandName = "Upload" Then

            lbluploadMessage.Text = "Upload attachments for this record. Attachments of diploma, certificates etc., <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Education"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 2

        End If

    End Sub



    '' ELIGIBILITY ''




    Sub GetEligibility()

        Dim g As New PDS
        Dim ds As DataSet = g.GetEligibility(lblPDSguid.Text)
        GVEligibility.DataSource = ds
        GVEligibility.DataBind()


    End Sub


    Protected Sub GVEligibility_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEligibility.SelectedIndexChanged


    End Sub


    Protected Sub GVEligibility_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(5).Text = "Jan 1 1900 12:00AM".Trim Then
                e.Row.Cells(5).Text = "None"
            End If

            Dim lblrating As Label = CType(e.Row.FindControl("Ratings"), Label)


            'If CType(lblrating.Text, Decimal) > 0 Then
            '    lblrating.ForeColor = Drawing.Color.Red

            'End If



        End If

    End Sub


    Protected Sub GVEligibility_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            PDS.RemoveEligibility(e.CommandArgument)
            GetEligibility()
            MultiView1.ActiveViewIndex = 3
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."


        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload attachment for this record. Attachments of eligibility certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Eligibility"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 3

        End If

    End Sub


    ''' Work Experience '''






    Sub GetWorExperience()

        Dim we As New PDS
        Dim ds As DataSet = we.ReadWorkExperience(lblPDSguid.Text)
        GVWorkExperience.DataSource = ds
        GVWorkExperience.DataBind()


    End Sub


    Protected Sub GVWorkExperience_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            If e.Row.Cells(8).Text = "False" Then
                e.Row.Cells(8).Text = "N"
                e.Row.Cells(8).ForeColor = Drawing.Color.Red
            Else
                e.Row.Cells(8).Text = "Y"
                e.Row.Cells(8).ForeColor = Drawing.Color.Green
            End If

        End If
    End Sub

    Protected Sub GVWorkExperience_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVWorkExperience.SelectedIndexChanged

    End Sub

    Protected Sub GVWorkExperience_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            PDS.DeleteWorkExperience(e.CommandArgument)
            GetWorExperience()

            MultiView1.ActiveViewIndex = 4
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."


        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload attachment for this record. Attachments of Work Experience certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "WorkExperience"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 4
        End If
    End Sub






    Sub GetVoluntary()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadVoluntary(lblPDSguid.Text)
        GVVoluntaries.DataSource = ds
        GVVoluntaries.DataBind()

    End Sub


    Protected Sub GVVoluntaries_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            PDS.DeleteVoluntary(e.CommandArgument)
            GetVoluntary()
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload attachment for this record. Attachments of Voluntary Works certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Voluntary"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1
        End If

    End Sub


    Protected Sub GVVoluntaries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVVoluntaries.SelectedIndexChanged



    End Sub


    '' Training''




    Sub GetTrainings()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadTrainings(lblPDSguid.Text)
        GVTrainings.DataSource = ds
        GVTrainings.DataBind()

    End Sub

    Protected Sub GVTrainings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVTrainings.SelectedIndexChanged

    End Sub

    Protected Sub GVTrainings_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            PDS.DeleteTraining(e.CommandArgument)
            GetTrainings()
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 0
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload attachment for this record. Attachments of Training certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Training"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 0
        End If

    End Sub


    '' INSERT SKILLS ''  



    Sub GetSkills()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadSkills(lblPDSguid.Text, "Skills")
        GVSkills.DataSource = ds
        GVSkills.DataBind()

    End Sub

    Protected Sub GVSkills_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            PDS.DeleteSkills(e.CommandArgument)
            GetSkills()
            GetRecognition()
            GetMembership()
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload attachment for this record.  <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Other"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
        End If
    End Sub





    Sub GetRecognition()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadSkills(lblPDSguid.Text, "Recognition")
        GVRecognition.DataSource = ds
        GVRecognition.DataBind()

    End Sub






    Sub GetMembership()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadSkills(lblPDSguid.Text, "Membership")
        GVMembership.DataSource = ds
        GVMembership.DataBind()

    End Sub

    Sub ReadGovIDx()

        Try
            Dim g As New PDS
            g = PDS.ReadGovID(lblPDSguid.Text)
            GovID.Text = g.GovID.ToString
            IDno.Text = g.IDno.ToString
            IssuanceDate.Text = g.CreatedDate.ToString.Replace(" 12:00:00 AM", "")
        Catch ex As Exception

        End Try

    End Sub

    ''' INSERT Surveys '''






    Sub RetrieveSurveys()
        Try

            Dim p As New PDS
            p = PDS.ReadSurveys(lblPDSguid.Text)

            ThirdDegree.Text = p.ThirdDegree
            DegreeRemark.Text = p.DegreeRemark.ToString
            FourthDegree.Text = p.FourthDegree
            OffenseRemarks.Text = p.OffenseRemarks
            Offense.Text = p.Offense
            CourtRemarks.Text = p.CourtRemarks
            Court.Text = p.Court
            CourtDate.Text = p.CourtDate
            TribunalRemarks.Text = p.TribunalRemarks
            Tribunal.Text = p.Tribunal
            PrivateSectorRemarks.Text = p.PrivateSectorRemarks
            PrivateSector.Text = p.PrivateSector
            BarangayElectionRemarks.Text = p.BarangayElectionRemarks
            BarangayElection.Text = p.BarangayElection
            LocalCandidateRemarks.Text = p.LocalCandidateRemarks
            LocalCandidate.Text = p.LocalCandidate
            AnotherCountryRemarks.Text = p.AnotherCountryRemarks
            AnotherCountry.Text = p.AnotherCountry
            IndigenousRemarks.Text = p.IndigenousRemarks
            Indigenous.Text = p.Indigenous
            DisabilityRemarks.Text = p.DisabilityRemarks
            Disability.Text = p.Disability
            SoloParentRemarks.Text = p.SoloParentRemarks
            SoloParent.Text = p.SoloParent



        Catch ex As Exception

        End Try

    End Sub


    ' REFERENCES

    Sub ReadGovIDs()

        Try

            GVGovID.DataSource = PDS.ReadGovIds(lblPDSguid.Text)
            GVGovID.DataBind()

        Catch ex As Exception

        End Try


    End Sub




    Sub ReadReference()

        GVReference.DataSource = PDS.ReadReference(lblPDSguid.Text)
        GVReference.DataBind()

    End Sub

    Protected Sub GVReference_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            PDS.DeleteReference(CType(e.CommandArgument, Integer))
            ReadReference()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Deleted Reference.."
            MultiView1.ActiveViewIndex = 7

        End If

    End Sub

    Sub ReadAttachments()
        GVAttachments.DataSource = PDS.ReadAttachments(lblcategoryguid.Text.ToString)
        GVAttachments.DataBind()
    End Sub


    Sub ReadAllAttachments()
        GVAllAttachments.DataSource = PDS.ReadAllAttachments(lblPDSguid.Text.ToString)
        GVAllAttachments.DataBind()
    End Sub

    Protected Sub GVAttachments_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            PDS.DeleteAttachment(CType(e.CommandArgument, Integer))
            ReadAttachments()

            If lbluploadType.Text = "Education" Then
                MultiView1.ActiveViewIndex = 2
            ElseIf lbluploadType.Text = "Eligibility" Then
                MultiView1.ActiveViewIndex = 3
            ElseIf lbluploadType.Text = "WorkExperience" Then
                MultiView1.ActiveViewIndex = 4
            ElseIf lbluploadType.Text = "Voluntary" Then
                MultiView1.ActiveViewIndex = 4
                MultiView2.ActiveViewIndex = 1
            ElseIf lbluploadType.Text = "Training" Then
                MultiView1.ActiveViewIndex = 5
            ElseIf lbluploadType.Text = "Other" Then
                MultiView1.ActiveViewIndex = 5
                MultiView3.ActiveViewIndex = 1
            End If


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)

        End If

    End Sub


    ' October 26, 2017 

    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        DetailedOffice.DataTextField = "Description"
        DetailedOffice.DataValueField = "Regional"
        DetailedOffice.DataSource = ds
        DetailedOffice.DataBind()

    End Sub


    Sub ReadTags()

        Try
            Dim u As New UserTags
            u = UserTags.ReadUserTag(Request.QueryString("UserId").ToString)
            ckKeyPersonnel.Checked = u.KeyPersonnel
            ckSubKeyPersonnel.Checked = u.SubKeyPersonnel
            ckDetailed.Checked = u.Detailed
            DetailedOffice.SelectedValue = u.DetailedOffice.ToString
            ckRetired.Checked = u.Retired
            txtRetired.Text = u.DateRetired.ToString.Replace(" 12:00:00 AM", "").Replace("01/01/1900", "")
            ckResigned.Checked = u.Resigned.ToString
            txtResigned.Text = u.DateResigned.ToString.Replace(" 12:00:00 AM", "").Replace("01/01/1900", "")
            ckPreviousSubKeyPersonnel.Checked = u.SubKeyPersonnel1
            ckPreviousKeyPersonnel.Checked = u.KeyPersonnel1

        Catch ex As Exception

        End Try

    End Sub


    Protected Sub btnSaveTags_Click(sender As Object, e As EventArgs) Handles btnSaveTags.Click
        Try
            Dim u As New UserTags
            u.UserId = Request.QueryString("userID").ToString
            u.KeyPersonnel = ckKeyPersonnel.Checked
            u.SubKeyPersonnel = ckSubKeyPersonnel.Checked
            u.Detailed = ckDetailed.Checked
            u.DetailedOffice = DetailedOffice.SelectedValue.ToString
            u.Retired = ckRetired.Checked

            If ckRetired.Checked = False Then
                u.DateRetired = DBNull.Value.ToString
            Else
                u.DateRetired = txtRetired.Text
            End If
            u.Resigned = ckResigned.Checked

            If ckResigned.Checked = False Then
                u.DateResigned = DBNull.Value.ToString
            Else
                u.DateResigned = txtResigned.Text
            End If

            u.KeyPersonnel1 = ckPreviousKeyPersonnel.Checked
            u.SubKeyPersonnel1 = ckPreviousSubKeyPersonnel.Checked

            u.TagUser(u)
            ReadTags()
        Catch ex As Exception

        End Try
    End Sub


    ' Dec 6, 2017
    Protected Sub btnPdsActions_Click(sender As Object, e As EventArgs) Handles btnPdsActions.Click
        Response.Redirect("PDSActions.aspx?userID=" + Request.QueryString("userID").ToString)
    End Sub


End Class
