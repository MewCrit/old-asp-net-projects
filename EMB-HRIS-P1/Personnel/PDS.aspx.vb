Imports System.Data
Imports System.IO

Partial Class Personnel_PDS
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If String.IsNullOrEmpty(Request.QueryString("userID").ToString) Then
            Response.Redirect("NotFound.aspx")
        End If


        If Not Page.IsPostBack Then

            ReadAvailableGuid()
            RetrieveBasicInfo()

            ValidateBasicInformation()
            ' ReadGovID()

            '   ViewPlantilla()

            ' Dropdowns

            GetCountries()
            GetCites()
            GetReligions()
            GetEthnicity()
            GetPoliticals()
            GetEducation()
            Appointments()
            '  GetUnit()

            Try
                PDSVersion.Text = Records.ActiveVersion.ToString
                lblPDSVersion2.Text = Records.ActiveVersion.ToString
            Catch ex As Exception

            End Try

        End If



        MultiView1.ActiveViewIndex = 0
        MultiView2.ActiveViewIndex = 0
        MultiView3.ActiveViewIndex = 0
        MultiView4.ActiveViewIndex = 0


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


    Sub ValidateBasicInformation()

        Dim BasicInfo As String = Firstname.Text + Middlename.Text + Surname.Text + BirthPlace.Text

        If String.IsNullOrEmpty(BasicInfo) Then
            ddlMenu.Enabled = False
        Else
            ddlMenu.Enabled = True
        End If

    End Sub


    ' Step by Step Button


    Protected Sub ddlMenu_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlMenu.SelectedIndexChanged

        If ddlMenu.SelectedItem.Text = "Basic Information".Trim Then
            MultiView1.ActiveViewIndex = 0

        ElseIf ddlMenu.SelectedItem.Text = "Family" Then
            RetieveFamily()
            MultiView1.ActiveViewIndex = 1
        ElseIf ddlMenu.SelectedItem.Text = "Education" Then
            MultiView1.ActiveViewIndex = 2
            ReadEducationalBackground()
        ElseIf ddlMenu.SelectedItem.Text = "Eligibility" Then
            GetEligibility()
            Ratings.Text = 0
            MultiView1.ActiveViewIndex = 3
        ElseIf ddlMenu.SelectedItem.Text = "Work Experience" Then
            GetWorExperience()
            MultiView1.ActiveViewIndex = 4
        ElseIf ddlMenu.SelectedItem.Text = "Trainings" Then
            GetTrainings()
            MultiView1.ActiveViewIndex = 5
        ElseIf ddlMenu.SelectedItem.Text = "Other Information" Then
            RetrieveSurveys()
            MultiView1.ActiveViewIndex = 6
        ElseIf ddlMenu.SelectedItem.Text = "Attachments" Then
            ReadAllAttachments()
            MultiView1.ActiveViewIndex = 8
            ReadAllAttachments()
        ElseIf ddlMenu.SelectedItem.Text = "Reference / Government IDs" Then
            ReadGovIDs()
            ReadReference()
            MultiView1.ActiveViewIndex = 7

        End If

    End Sub



    Protected Sub btnChildrenView_Click(sender As Object, e As EventArgs) Handles btnChildrenView.Click
        MultiView1.ActiveViewIndex = 1
        GetChildren()
        MultiView4.ActiveViewIndex = 1
    End Sub

    Protected Sub btnFamilyView_Click(sender As Object, e As EventArgs) Handles btnFamilyView.Click
        MultiView1.ActiveViewIndex = 1
        RetieveFamily()
        MultiView4.ActiveViewIndex = 0
    End Sub



    Protected Sub btnWorkView_Click(sender As Object, e As EventArgs) Handles btnWorkView.Click
        MultiView1.ActiveViewIndex = 4
        GetWorExperience()
        MultiView2.ActiveViewIndex = 0
    End Sub

    Protected Sub btnVoluntaryView_Click(sender As Object, e As EventArgs) Handles btnVoluntaryView.Click
        MultiView1.ActiveViewIndex = 4
        GetVoluntary()
        MultiView2.ActiveViewIndex = 1
    End Sub



    Protected Sub btnTrainingView_Click(sender As Object, e As EventArgs) Handles btnTrainingView.Click
        MultiView1.ActiveViewIndex = 5
        GetTrainings()
        MultiView3.ActiveViewIndex = 0
    End Sub


    Protected Sub btnOtherView_Click(sender As Object, e As EventArgs) Handles btnOtherView.Click
        MultiView1.ActiveViewIndex = 5
        GetSkills()
        GetRecognition()
        GetMembership()
        MultiView3.ActiveViewIndex = 1
    End Sub





    ' Dropdown Bindings

    Sub GetCountries()

        Dim c As New PDS
        Dim ds As DataSet = c.ViewCountries
        Me.Countries.DataSource = ds.Tables(0)
        Me.Countries.DataTextField = "Countries"
        Me.Countries.DataValueField = "Countries"
        Me.Countries.DataBind()

        ' Dec 9, 2017 
        Me.TrainingCountry.DataSource = ds.Tables(0)
        Me.TrainingCountry.DataTextField = "Countries"
        Me.TrainingCountry.DataValueField = "Countries"
        Me.TrainingCountry.DataBind()

        Me.TrainingCountry1.DataSource = ds.Tables(0)
        Me.TrainingCountry1.DataTextField = "Countries"
        Me.TrainingCountry1.DataValueField = "Countries"
        Me.TrainingCountry1.DataBind()

        TrainingCountry.SelectedValue = "Philippines"

    End Sub

    Sub GetCites()

        Dim c As New PDS

        Dim ds As DataSet = c.ViewCities
        Me.ResidentialCity.DataSource = ds.Tables(0)
        Me.ResidentialCity.DataTextField = "City"
        Me.ResidentialCity.DataValueField = "City"
        Me.ResidentialCity.DataBind()

        Me.PermanentCity.DataSource = ds.Tables(0)
        Me.PermanentCity.DataTextField = "City"
        Me.PermanentCity.DataValueField = "City"
        Me.PermanentCity.DataBind()


    End Sub

    Sub GetReligions()

        Dim r As New PDS

        Dim ds As DataSet = r.ViewReligion
        Me.Religions.DataSource = ds.Tables(0)
        Me.Religions.DataTextField = "Religion"
        Me.Religions.DataValueField = "Religion"
        Me.Religions.DataBind()

    End Sub

    Sub GetPoliticals()

        Dim r As New PDS

        Dim ds As DataSet = r.ViewPolitical
        'Me.Political.DataSource = ds.Tables(0)
        'Me.Political.DataTextField = "Political"
        'Me.Political.DataValueField = "Political"
        Me.Political.DataBind()

    End Sub

    ' Dec 8, 2017
    Sub GetEthnicity()

        Dim e As New PDS
        Ethnicity.DataSource = e.ViewEthnicity
        Ethnicity.DataTextField = "Ethnicity"
        Ethnicity.DataValueField = "Ethnicity"
        Ethnicity.DataBind()

    End Sub


    Sub GetEducation()

        Dim r As New PDS

        Dim ds As DataSet = r.ViewEducationLevel
        Me.SchoolLevel.DataSource = ds.Tables(0)
        Me.SchoolLevel.DataTextField = "EducationLevel"
        Me.SchoolLevel.DataValueField = "EducationLevel"
        Me.SchoolLevel.DataBind()

    End Sub


    ''' INSERT BASIC INFORMATION '''


    Sub InsertBasicInformation()

        Dim b As New PDS
        b.Guid = lblPDSguid.Text
        b.Surname = Me.Surname.Text
        b.Firstname = Me.Firstname.Text
        b.Middlename = Me.Middlename.Text
        b.Title = Me.Titles.Text
        b.Extension = Me.Extensioname.Text
        b.Birthdate = Trim(Me.DateofBirth.Text.ToString)
        b.PlaceofBirth = BirthPlace.Text
        b.Religion = Religions.SelectedItem.Text
        b.Political = Political.Text

        If String.IsNullOrEmpty(Height.Text) Then
            b.Height = 0
        Else
            b.Height = CType(Me.Height.Text, Decimal)
        End If
        If String.IsNullOrEmpty(Weight.Text) Then
            b.Weight = 0
        Else
            b.Weight = CType(Me.Weight.Text, Decimal)
        End If


        b.BloodType = Me.BloodType.SelectedValue
        b.GSISNo = Me.GSISNo.Text
        b.PagIBIGNo = Me.PagIBIGNo.Text
        b.PhilHealthNo = Me.PhilhealthNo.Text
        b.SSSNo = Me.SSSNo.Text
        b.TinNo = Me.TinNo.Text
        b.AgencyEmployeeNo = Me.AgencyNo.Text
        b.ShirtSize = Me.ShirtSize.SelectedValue.ToString
        b.ShoeSize = Me.ShoeSize.SelectedValue.ToString
        b.Colors = Me.Colors.SelectedItem.Text
        b.Ethnicity = Me.Ethnicity.SelectedItem.Text
        b.CreatedDate = System.DateTime.Now



        b.InsertBasicInfo(b)


    End Sub


    Sub InsertCitizenship()
        PDS.CheckCitizenship(lblPDSguid.Text, isFilipino.Checked, isDual.Checked, isBirth.Checked, isNaturralized.Checked, Countries.SelectedItem.Text)
    End Sub

    Sub InsertGender()
        PDS.CheckGender(lblPDSguid.Text, isMale.Checked, isFemale.Checked)
    End Sub

    Sub InsertCivilStatus()
        PDS.CheckCivilStatus(lblPDSguid.Text, isSingle.Checked, isMarried.Checked, isWidowed.Checked, isSeparated.Checked, isOthers.Checked, OthersRemark.Text.Trim)
    End Sub

    Sub InsertResidentialAddress()


        If String.IsNullOrEmpty(ResidentialLatitude.Text) And String.IsNullOrEmpty(Me.ResidentialLongitude.Text) Then
            ResidentialLatitude.Text = 0
            ResidentialLongitude.Text = 0
        End If

        PDS.InsertResidentialAddress(lblPDSguid.Text, ResidentialLotNo.Text, ResidentialStreet.Text, ResidentialSubdivision.Text, ResidentialBarangay.Text, ResidentialCity.SelectedItem.Text, ResidentialProvince.Text, ResidentialZipCode.Text, CDec(ResidentialLatitude.Text), CDec(ResidentialLongitude.Text), Now)
    End Sub

    Sub InserPermanentAddress()

        If String.IsNullOrEmpty(PermanentLatitude.Text) And String.IsNullOrEmpty(Me.PermanentLongitude.Text) Then
            PermanentLatitude.Text = 0
            PermanentLongitude.Text = 0
        End If

        PDS.InsertPermanentAddress(lblPDSguid.Text, PermanentLotNo.Text, PermanentStreet.Text, PermanentSubdivision.Text, PermanentBarangay.Text, PermanentCity.SelectedItem.Text, PermanentProvince.Text, PermanentZipCode.Text, CDec(PermanentLatitude.Text), CDec(PermanentLongitude.Text), Now)
    End Sub

    Sub InsertContacts()

        If String.IsNullOrEmpty(Email.Text) Then
            PDS.InsertEmail(lblPDSguid.Text, "environment.sample@gmail.com", Now)
        Else
            PDS.InsertEmail(lblPDSguid.Text, Email.Text, Now)
        End If


        PDS.InsertMobileNo(lblPDSguid.Text, Mobile.Text, Now)
        PDS.InsertPhoneNo(lblPDSguid.Text, PhoneContact.Text, Now)

    End Sub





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
            DateofBirth.Text = Trim(b.Birthdate.ToString.Replace("12:00:00 AM", ""))
            BirthPlace.Text = b.PlaceofBirth.ToString
            Religions.SelectedValue = b.Religion.ToString
            Political.Text = b.Political.ToString
            Height.Text = CType(b.Height, Decimal)
            Weight.Text = CType(b.Weight, Decimal)
            BloodType.SelectedValue = b.BloodType.ToString
            GSISNo.Text = b.GSISNo.ToString
            PagIBIGNo.Text = b.PagIBIGNo.ToString
            PhilhealthNo.Text = b.PhilHealthNo.ToString
            SSSNo.Text = b.SSSNo.ToString
            TinNo.Text = b.TinNo.ToString
            AgencyNo.Text = b.AgencyEmployeeNo.ToString
            ShirtSize.SelectedValue = b.ShirtSize.ToString
            ShoeSize.SelectedValue = b.ShoeSize.ToString
            Colors.SelectedValue = b.Colors.ToString
            Ethnicity.SelectedValue = b.Ethnicity.ToString



            ' Citizenship

            Dim ct As New PDS
            ct = PDS.GetCitizenship(lblPDSguid.Text)
            isFilipino.Checked = ct.Filipino
            isDual.Checked = ct.DualCitizenShip
            isBirth.Checked = ct.byBirth
            isNaturralized.Checked = ct.byNaturalization
            Countries.SelectedValue = ct.IndicateCountry.ToString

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
            Me.ResidentialCity.SelectedValue = ra.City.ToString
            Me.ResidentialProvince.Text = ra.Province.ToString
            Me.ResidentialZipCode.Text = ra.ZipCode.ToString
            Me.ResidentialLongitude.Text = ra.Longitude.ToString
            Me.ResidentialLatitude.Text = ra.Latitude.ToString

            ' Residential Address

            Dim pa As New PDS
            pa = PDS.GetPermanentAddress(lblPDSguid.Text)
            Me.PermanentLotNo.Text = pa.LotNo.ToString
            Me.PermanentStreet.Text = pa.Street.ToString
            Me.PermanentSubdivision.Text = pa.Subdivision.ToString
            Me.PermanentBarangay.Text = pa.Barangay.ToString
            Me.PermanentCity.SelectedValue = pa.City.ToString
            Me.PermanentProvince.Text = pa.Province.ToString
            Me.PermanentZipCode.Text = pa.ZipCode.ToString
            Me.PermanentLongitude.Text = pa.Longitude.ToString
            Me.PermanentLatitude.Text = pa.Latitude.ToString

            ' Contacts

            Dim c As New PDS
            c = PDS.GetContact(lblPDSguid.Text)
            Me.Email.Text = c.Email.ToString.Replace("environment.sample@gmail.com", "")
            Me.PhoneContact.Text = c.Telephone.ToString
            Me.Mobile.Text = c.MobileNo.ToString


        Catch ex As Exception
            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            'lblModalMessage.ForeColor = Drawing.Color.Red
            'lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
        End Try



    End Sub



    Protected Sub btnSaveBasicInfo_Click(sender As Object, e As EventArgs) Handles btnSaveBasicInfo.Click

        Try

            InsertBasicInformation()
            InsertCitizenship()
            InsertGender()
            InsertCivilStatus()
            InsertResidentialAddress()
            InserPermanentAddress()
            InsertContacts()
            '  InsertGovID()

            '   INSERT USER LEDGER 

            Dim i As Integer = CType(Year(DateofBirth.Text), Integer)
            Dim ca As Integer = (Now.Year - i)
            Dim Fullname As String = Firstname.Text + " " + Middlename.Text + " " + Surname.Text + " " + Extensioname.Text
            Dim ResidentialAddress As String = "Lot:" + ResidentialLotNo.Text + " " + ResidentialStreet.Text + " Street " + ResidentialSubdivision.Text + " " + ResidentialBarangay.Text + " " + ResidentialCity.SelectedValue + " " + ResidentialProvince.Text
            Dim PermanentAddress As String = "Lot:" + PermanentLotNo.Text + " " + PermanentStreet.Text + " Street " + PermanentSubdivision.Text + " " + PermanentBarangay.Text + " " + PermanentCity.SelectedValue + " " + PermanentProvince.Text

            UserProfile.InsertUserLedger(Request.QueryString("userID").ToString, AgencyNo.Text, Fullname.ToString, Mobile.Text, Email.Text, ResidentialAddress.ToString, PermanentAddress.ToString, DateofBirth.Text, ca, Now, Now)

            PDSRevision("Update", "Basic Information", "Basic Info")
            ' Substitute
            'Dim x As Integer = 0
            'x += CType(SalaryGrade.SelectedItem.Text, Integer)

            'PDS.AddWork(Request.QueryString("userID").ToString, Plantilla.Text, x, ItemNo.Text, Appointment.SelectedItem.Text)
            'InsertPlantilla()
            ValidateBasicInformation()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Basic Information to the Database.."

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 0
        End Try


    End Sub


    'Sub InsertPlantilla()

    '    Dim abbrev As String = Plantilla.Text.Substring(0, 3)
    '    abbrev.Split(" "c).ToList().ForEach(Function(c) (c(0) + " "))
    '    PDS.InsertCurrentWork(lblPDSguid.Text, Plantilla.Text, abbrev, ItemNo.Text, CType(SalaryGrade.SelectedItem.Text, Integer), Office.SelectedValue, Appointment.SelectedItem.Text, Guid.NewGuid.ToString)
    '    ViewPlantilla()
    'End Sub

    'Sub ViewPlantilla()
    '    Try

    '        Dim p As New PDS
    '        p = PDS.ShowCurrentWork(lblPDSguid.Text)
    '        Plantilla.Text = p.Position.ToString
    '        Office.SelectedValue = p.Unit.ToString
    '        SalaryGrade.SelectedValue = CInt(p.SalaryGrade)
    '        Appointment.SelectedValue = p.Appointment.ToString
    '        ItemNo.Text = p.ItemNo.ToString

    '    Catch ex As Exception

    '    End Try

    'End Sub



    '' Map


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



    'Protected Sub btnMeter_Click(sender As Object, e As EventArgs) Handles btnMeter.Click
    '    Try
    '        Dim i As Decimal = Decimal.Parse(Height.Text)
    '        Dim com As Decimal = i / 3.2808
    '        Height.Text = com.ToString("##.0")

    '    Catch ex As Exception
    '        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    '        lblModalMessage.ForeColor = Drawing.Color.Red
    '        lblModalMessage.Text = "<i class='fa fa-close'></i> Convert feet to meters eg: 5.4,  5.10"
    '        nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
    '        MultiView1.ActiveViewIndex = 0
    '    End Try

    'End Sub



    'Protected Sub btnKilograms_Click(sender As Object, e As EventArgs) Handles btnKilograms.Click
    '    'Try
    '    '    Dim i As Decimal = Decimal.Parse(Weight.Text)
    '    '    Dim com As Decimal = i * 0.45359237
    '    '    Weight.Text = com.ToString("#0.0")

    '    'Catch ex As Exception
    '    '    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    '    '    lblModalMessage.ForeColor = Drawing.Color.Red
    '    '    lblModalMessage.Text = "<i class='fa fa-close'></i> Convert pounds to kilograms please put a number value."
    '    '    nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
    '    '    MultiView1.ActiveViewIndex = 0
    '    'End Try

    'End Sub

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
            PDSRevision("Update", "Family", "Family")
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Family to the Database.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 1
            MultiView4.ActiveViewIndex = 0

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 1
        End Try

    End Sub


    Protected Sub btnAddChild_Click(sender As Object, e As EventArgs) Handles btnAddChild.Click
        Try

            PDS.InsertChildren(lblPDSguid.Text, ChildName.Text, ChildBirth.Text, Now)

            ' Dec 7, 2017
            PDSRevision("Insert", "Children", (ChildName.Text + " - " + ChildBirth.Text))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Child to the Database.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            GetChildren()

            MultiView1.ActiveViewIndex = 1
            MultiView4.ActiveViewIndex = 1

            ChildBirth.Text = String.Empty
            ChildName.Text = String.Empty

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 1
            MultiView4.ActiveViewIndex = 1

        End Try

    End Sub

    Protected Sub btnGenerateChild_Click(sender As Object, e As EventArgs) Handles btnGenerateChild.Click

    End Sub


    Protected Sub GVChildren_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            ' Dec 7, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = CType(row.Cells(0), DataControlFieldCell).Text + " - " + CType(row.Cells(1), DataControlFieldCell).Text
            PDSRevision("Delete", "Children", record)
            PDS.DeleteChild(e.CommandArgument)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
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
        Try

            lblAchievement.Text = "Education"
            lblAchievementGuid.Text = GVEducation.SelectedValue.ToString

            If lblAchievement.Text = "Education" Then

                MvEdit.ActiveViewIndex = 0

                SchoolLevel1.SelectedValue = GVEducation.SelectedRow.Cells(0).Text.Replace("&nbsp;", "")
                SchoolName1.Text = GVEducation.SelectedRow.Cells(1).Text.Replace("&nbsp;", "")
                SchoolFrom1.Text = GVEducation.SelectedRow.Cells(3).Text.Replace("&nbsp;", "")
                SchoolTo1.Text = GVEducation.SelectedRow.Cells(4).Text.Replace("PRESENT", "")
                HighestLevel1.Text = GVEducation.SelectedRow.Cells(5).Text.Replace("&nbsp;", "")
                YearGraduated1.Text = GVEducation.SelectedRow.Cells(6).Text.Replace("&nbsp;", "")
                DegreeCourse1.Text = GVEducation.SelectedRow.Cells(2).Text.Replace("&nbsp;", "")
                Scholarship1.Text = GVEducation.SelectedRow.Cells(7).Text.Replace("&nbsp;", "")

                Dim r As New PDS

                Dim ds As DataSet = r.ViewEducationLevel
                Me.SchoolLevel1.DataSource = ds.Tables(0)
                Me.SchoolLevel1.DataTextField = "EducationLevel"
                Me.SchoolLevel1.DataValueField = "EducationLevel"
                Me.SchoolLevel1.DataBind()

            End If

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "xModal();", True)

            MultiView1.ActiveViewIndex = 2
        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 2

        End Try

    End Sub

    Protected Sub GVEducation_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            e.Row.Cells(5).Text.Replace("&nbsp;", " ")
            If e.Row.Cells(4).Text = "&nbsp;" Or e.Row.Cells(4).Text = "" Then
                e.Row.Cells(4).Text = "PRESENT"

            End If


        End If

    End Sub


    Protected Sub btnAddAcademics_Click(sender As Object, e As EventArgs) Handles btnAddAcademics.Click
        Try


            PDS.InsertEducation(lblPDSguid.Text, SchoolLevel.SelectedItem.Text, Me.SchoolName.Text, Me.DegreeCourse.Text, SchoolFrom.Text, SchoolTo.Text, HighestLevel.Text, YearGraduated.Text, Scholarship.Text, DateTime.Now)

            ' Dec 7, 2017
            PDSRevision("Insert", "Education", ("Level - " + SchoolLevel.SelectedItem.Text + "* School - " + SchoolName.Text + "* Degree - " + DegreeCourse.Text + "* From - " + SchoolFrom.Text + "* To - " + SchoolTo.Text + "* Highest Level - " + HighestLevel.Text + "* Year - " + YearGraduated.Text + "* Scholarship - " + Scholarship.Text))
            ReadEducationalBackground()
            MultiView1.ActiveViewIndex = 2
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Education to the Database.."
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 2

        End Try

    End Sub


    Protected Sub GVEducation_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then


            ' Dec 7 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = "Level - " + row.Cells(0).Text + "* School - " + row.Cells(1).Text + "* Degree - " + row.Cells(2).Text + "* From - " + row.Cells(3).Text + "* To - " + row.Cells(4).Text + "* Highest Level - " + row.Cells(5).Text + "* Year - " + row.Cells(6).Text + "* Scholarship - " + row.Cells(7).Text
            PDSRevision("Delete", "Education", record)

            PDS.DeleteEducation(e.CommandArgument)


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."
            ReadEducationalBackground()
            MultiView1.ActiveViewIndex = 2

        ElseIf e.CommandName = "Upload" Then

            lbluploadMessage.Text = "Upload PDF, JPG, BMP, PNG attachments for this record. Attachments of diploma, certificates etc., <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Education"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 2

        End If

    End Sub



    '' ELIGIBILITY ''

    Protected Sub btnAddEligibility_Click(sender As Object, e As EventArgs) Handles btnAddEligibility.Click
        Try

            Dim rate As Decimal = 0
            rate += CDec(Ratings.Text)

            PDS.InsertEligibility(Guid.NewGuid.ToString, lblPDSguid.Text, Eligibility.Text, rate, ExaminationDate.Text, ExaminationPlace.Text, ExamNumber.Text, ExamValidDate.Text, Now)

            ' Dec 7, 2017
            PDSRevision("Insert", "Eligibility", ("Eligility - " + Eligibility.Text + "* Rate - " + Ratings.Text + "* Examination Date - " + ExaminationDate.Text + "* Place of Examinination - " + ExaminationPlace.Text + "* Exam Number - " + ExamNumber.Text + "* Valid Date - " + ExamValidDate.Text))

            GetEligibility()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Eligibility to the Database.."
            MultiView1.ActiveViewIndex = 3

        Catch ex As Exception
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            MultiView1.ActiveViewIndex = 3

        End Try

    End Sub


    Sub GetEligibility()

        Dim g As New PDS
        Dim ds As DataSet = g.GetEligibility(lblPDSguid.Text)
        GVEligibility.DataSource = ds
        GVEligibility.DataBind()


    End Sub


    Protected Sub GVEligibility_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEligibility.SelectedIndexChanged

        lblAchievement.Text = "Eligibility"
        lblAchievementGuid.Text = GVEligibility.SelectedValue.ToString

        Eligibility1.Text = GVEligibility.SelectedRow.Cells(0).Text

        Dim lblRating As String = TryCast(GVEligibility.SelectedRow.FindControl("Ratings"), Label).Text

        Ratings1.Text = lblRating.ToString
        ExaminationDate1.Text = GVEligibility.SelectedRow.Cells(2).Text.Replace("&nbsp;", "")
        ExaminationPlace1.Text = GVEligibility.SelectedRow.Cells(3).Text.Replace("&nbsp;", "")
        ExamNumber1.Text = GVEligibility.SelectedRow.Cells(4).Text.Replace("&nbsp;", "")
        ExamValidDate1.Text = GVEligibility.SelectedRow.Cells(5).Text.Replace("&nbsp;", "")


        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "xModal();", True)
        MvEdit.ActiveViewIndex = 1
        MultiView1.ActiveViewIndex = 3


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

            ' Dec 7, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = "Eligibility - " + row.Cells(0).Text + "* Ratings - " + row.Cells(6).Text + "%* Examination Date - " + row.Cells(2).Text + "* Place of Examinination - " + row.Cells(3).Text + "* Exam Number - " + row.Cells(4).Text + "Valid Date - " + row.Cells(5).Text
            PDSRevision("Delete", "Eligibility", record.ToString())

            ' PDS.RemoveEligibility(e.CommandArgument)
            GetEligibility()
            MultiView1.ActiveViewIndex = 3
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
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





    Protected Sub btnAddWorkExperience_Click(sender As Object, e As EventArgs) Handles btnAddWorkExperience.Click

        Try
            If String.IsNullOrEmpty(Paygrade.Text) Then
                Paygrade.Text = 0
            End If

            PDS.InsertWorkExperiences(lblPDSguid.Text, WorkFrom.Text.Trim, WorkTo.Text.Trim, PotistionTitle.Text, WorkDepartment.Text, CType(MonthlySalary.Text, Decimal), Paygrade.Text, WorkAppointment.SelectedItem.Text, isGov.Checked, DateTime.Now)

            ' Dec 8, 2017
            Dim ck As String = String.Empty
            If isGov.Checked = True Then
                ck = "Yes"
            Else
                ck = "No"
            End If

            PDSRevision("Insert", "Work Experience", ("From - " + WorkFrom.Text + "* To - " + WorkTo.Text + "* Position - " + PotistionTitle.Text + "* Department - " + WorkDepartment.Text + "* Monthly Salary - " + MonthlySalary.Text.ToString + "* Paygrade - " + Paygrade.Text + "* Appointment - " + WorkAppointment.SelectedItem.Text + "* Govt Service - " + ck))

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Work Experience to the Database.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            GetWorExperience()
            MultiView1.ActiveViewIndex = 4
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 4

        End Try

    End Sub


    Sub GetWorExperience()

        Dim we As New PDS
        Dim ds As DataSet = we.ReadWorkExperience(lblPDSguid.Text)
        GVWorkExperience.DataSource = ds
        GVWorkExperience.DataBind()


    End Sub

    'Sub GetUnit()

    '    Dim ro As New Personnel
    '    Dim ds As DataSet = ro.BindOffice()
    '    Office.DataTextField = "Description"
    '    Office.DataValueField = "OfficeCode"
    '    Office.DataSource = ds
    '    Office.DataBind()


    'End Sub


    Sub Appointments()

        WorkAppointment.DataSource = Records.ViewAppointment()
        WorkAppointment.DataTextField = "Appointment"
        WorkAppointment.DataValueField = "Appointment"
        WorkAppointment.DataBind()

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


            If e.Row.Cells(2).Text = "&nbsp;" Or e.Row.Cells(2).Text = "" Then
                e.Row.Cells(2).Text = "PRESENT"

            End If

        End If
    End Sub

    Protected Sub GVWorkExperience_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVWorkExperience.SelectedIndexChanged

        WorkAppointment1.DataSource = Records.ViewAppointment()
        WorkAppointment1.DataTextField = "Appointment"
        WorkAppointment1.DataValueField = "Appointment"
        WorkAppointment1.DataBind()


        lblAchievement.Text = "Work"
        lblAchievementGuid.Text = GVWorkExperience.SelectedValue.ToString

        PotistionTitle1.Text = GVWorkExperience.SelectedRow.Cells(3).Text.Replace("&nbsp;", "")
        WorkAppointment1.SelectedValue = GVWorkExperience.SelectedRow.Cells(7).Text.Replace("&nbsp;", "")
        WorkFrom1.Text = GVWorkExperience.SelectedRow.Cells(1).Text.Replace("&nbsp;", "")
        WorkTo1.Text = GVWorkExperience.SelectedRow.Cells(2).Text.Replace("PRESENT", "")
        WorkDepartment1.Text = GVWorkExperience.SelectedRow.Cells(4).Text.Replace("&nbsp;", "")

        If GVWorkExperience.SelectedRow.Cells(8).Text = "y".ToUpper Then
            isGov1.Checked = 1
        Else
            isGov1.Checked = 0
        End If

        MonthlySalary1.Text = GVWorkExperience.SelectedRow.Cells(5).Text.Replace("&nbsp;", "")
        Paygrade1.Text = GVWorkExperience.SelectedRow.Cells(6).Text.Replace("&nbsp;", "")

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "xModal();", True)
        MvEdit.ActiveViewIndex = 2
        MultiView1.ActiveViewIndex = 4

    End Sub

    Protected Sub GVWorkExperience_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then

            ' Dec 8, 2017   
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = "From - " + row.Cells(1).Text + "* To - " + row.Cells(2).Text + "* Position - " + row.Cells(3).Text + "* Department - " + row.Cells(4).Text + "* Monthly Salary - " + row.Cells(5).Text + "* Paygrade - " + row.Cells(6).Text + "* Appointment - " + row.Cells(7).Text + "* Govt Service - " + row.Cells(8).Text
            PDSRevision("Delete", "Work Experience", record.ToString)

            PDS.DeleteWorkExperience(e.CommandArgument)
            GetWorExperience()

            MultiView1.ActiveViewIndex = 4
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."


        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload PDF attachment for this record. Attachments of Work Experience certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "WorkExperience"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 4
        End If
    End Sub



    Protected Sub btnVoluntary_Click(sender As Object, e As EventArgs) Handles btnVoluntary.Click

        Try
            PDS.InsertVoluntary(Guid.NewGuid.ToString, lblPDSguid.Text, VoluntaryOrg.Text, VoluntaryFrom.Text.Trim, VoluntaryTo.Text.Trim, VoluntaryHours.Text, VoluntaryPosition.Text, Now)

            ' Dec 8, 2017
            PDSRevision("Insert", "Voluntary", ("Organization - " + VoluntaryOrg.Text + "* From - " + VoluntaryFrom.Text + "* To - " + VoluntaryTo.Text + "* Hours - " + VoluntaryHours.Text + "* Position - " + VoluntaryPosition.Text))

            GetVoluntary()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Voluntary Work to the Database.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1

        End Try

    End Sub


    Sub GetVoluntary()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadVoluntary(lblPDSguid.Text)
        GVVoluntaries.DataSource = ds
        GVVoluntaries.DataBind()

    End Sub


    Protected Sub GVVoluntaries_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            ' Dec 8, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = "Organization - " + row.Cells(1).Text + "* From - " + row.Cells(2).Text + "* To - " + row.Cells(3).Text + "* Hours - " + row.Cells(4).Text + "* Position - " + row.Cells(5).Text
            PDSRevision("Delete", "Voluntary", record)


            PDS.DeleteVoluntary(e.CommandArgument)
            GetVoluntary()
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload PDF attachment for this record. Attachments of Voluntary Works certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Voluntary"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1
        End If

    End Sub


    Protected Sub GVVoluntaries_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVVoluntaries.SelectedIndexChanged

        lblAchievement.Text = "Voluntary"
        lblAchievementGuid.Text = GVVoluntaries.SelectedValue.ToString

        VoluntaryOrg1.Text = GVVoluntaries.SelectedRow.Cells(1).Text.Replace("&nbsp;", "")
        VoluntaryFrom1.Text = GVVoluntaries.SelectedRow.Cells(2).Text.Replace("&nbsp;", "")
        VoluntaryTo1.Text = GVVoluntaries.SelectedRow.Cells(3).Text.Replace("PRESENT", "")
        VoluntaryHours1.Text = GVVoluntaries.SelectedRow.Cells(4).Text.Replace("&nbsp;", "")
        VoluntaryPosition1.Text = GVVoluntaries.SelectedRow.Cells(5).Text.Replace("&nbsp;", "")

        If lblAchievement.Text = "Voluntary" Then
            MvEdit.ActiveViewIndex = 3
        End If

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "xModal();", True)

        MultiView1.ActiveViewIndex = 4
        MultiView2.ActiveViewIndex = 1

    End Sub


    '' Training''
    ' Dec 9, 2017 - Add Country
    Protected Sub btnAddTraings_Click(sender As Object, e As EventArgs) Handles btnAddTraings.Click

        Try
            PDS.InsertTraining(Guid.NewGuid.ToString, lblPDSguid.Text, TrainingTitle.Text, TrainingFrom.Text.Trim, TrainingTo.Text.Trim, CType(TrainingHours.Text, Integer), TrainingLD.Text, TrainingCountry.SelectedItem.Text, TriningSponsors.Text, Now)

            ' Dec 8, 2017
            PDSRevision("Insert", "Trainings", ("Title - " + TrainingTitle.Text + "* From - " + TrainingFrom.Text + "* To - " + TrainingTo.Text + "* Hours - " + TrainingHours.Text.ToString + "* LD - " + TrainingLD.Text + "* Country - " + TrainingCountry.SelectedItem.Text + "* Sponsor - " + TriningSponsors.Text))

            GetTrainings()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Trainings to the Database.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 5
            MultiView2.ActiveViewIndex = 0

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 5
            MultiView2.ActiveViewIndex = 0

        End Try


    End Sub


    Sub GetTrainings()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadTrainings(lblPDSguid.Text)
        GVTrainings.DataSource = ds
        GVTrainings.DataBind()

    End Sub

    Protected Sub GVTrainings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVTrainings.SelectedIndexChanged


        lblAchievement.Text = "Trainings"
        lblAchievementGuid.Text = GVTrainings.SelectedValue.ToString

        TrainingTitle1.Text = GVTrainings.SelectedRow.Cells(1).Text.Replace("&nbsp;", "")
        TrainingFrom1.Text = GVTrainings.SelectedRow.Cells(2).Text.Replace("&nbsp;", "")
        TrainingTo1.Text = GVTrainings.SelectedRow.Cells(3).Text.Replace("PRESENT", "")
        TrainingHours1.Text = GVTrainings.SelectedRow.Cells(4).Text.Replace("&nbsp;", "")
        TrainingLD1.Text = GVTrainings.SelectedRow.Cells(5).Text.Replace("&nbsp;", "")
        TriningSponsors1.Text = GVTrainings.SelectedRow.Cells(6).Text.Replace("&nbsp;", "")

        ' Dec 9, 2017
        TrainingCountry1.SelectedValue = GVTrainings.SelectedRow.Cells(7).Text.Replace("&nbsp;", "")

        If lblAchievement.Text = "Trainings" Then
            MvEdit.ActiveViewIndex = 4
        End If

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "xModal();", True)


        MultiView1.ActiveViewIndex = 5
        MultiView3.ActiveViewIndex = 0



    End Sub

    Protected Sub GVTrainings_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            ' Dec 8, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = "Title - " + row.Cells(1).Text + "* From - " + row.Cells(2).Text + "* To - " + row.Cells(3).Text + "* Hours - " + row.Cells(4).Text + "* LD - " + row.Cells(5).Text + "* Sponsor - " + row.Cells(6).Text
            PDSRevision("Delete", "Trainings", record.ToString)


            PDS.DeleteTraining(e.CommandArgument)
            GetTrainings()
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 0
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload PDF attachment for this record. Attachments of Training certificate. <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Training"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 0
        End If

    End Sub


    '' INSERT SKILLS ''  

    Protected Sub btnAddSkills_Click(sender As Object, e As EventArgs) Handles btnAddSkills.Click
        Try
            PDS.InsertSkills(Guid.NewGuid.ToString, lblPDSguid.Text, SkillsHobbies.Text, "Skills", Now)

            'Dec 8, 2017
            PDSRevision("Insert", "Others", SkillsHobbies.Text)
            GetSkills()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
            SkillsHobbies.Text = String.Empty

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
        End Try

    End Sub

    Sub GetSkills()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadSkills(lblPDSguid.Text, "Skills")
        GVSkills.DataSource = ds
        GVSkills.DataBind()

    End Sub

    Protected Sub GVSkills_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then

            ' Dec 8, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            PDSRevision("Delete", "Others", row.Cells(1).Text)

            PDS.DeleteSkills(e.CommandArgument)
            GetSkills()
            GetRecognition()
            GetMembership()
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."

        ElseIf e.CommandName = "Upload" Then
            lbluploadMessage.Text = "Upload PDF attachment for this record.  <b>file must be under 1MB.</b>"
            lbluploadType.Text = "Other"
            lblcategoryguid.Text = e.CommandArgument.ToString
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
        End If
    End Sub


    Protected Sub btnAddRecognition_Click(sender As Object, e As EventArgs) Handles btnAddRecognition.Click
        Try
            PDS.InsertSkills(Guid.NewGuid.ToString, lblPDSguid.Text, NonAcademic.Text, "Recognition", Now)

            ' Dec 8, 2017
            PDSRevision("Insert", "Others", NonAcademic.Text)

            GetRecognition()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved:  .."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
            NonAcademic.Text = String.Empty

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
        End Try
    End Sub


    Sub GetRecognition()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadSkills(lblPDSguid.Text, "Recognition")
        GVRecognition.DataSource = ds
        GVRecognition.DataBind()

    End Sub



    Protected Sub btnAddAssociation_Click(sender As Object, e As EventArgs) Handles btnAddAssociation.Click
        Try
            PDS.InsertSkills(Guid.NewGuid.ToString, lblPDSguid.Text, MembershipInAssociation.Text, "Membership", Now)

            ' Dec 8, 2017
            PDSRevision("Insert", "Others", MembershipInAssociation.Text)

            GetMembership()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
            MembershipInAssociation.Text = String.Empty

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 1
        End Try
    End Sub


    Sub GetMembership()

        Dim v As New PDS
        Dim ds As DataSet = v.ReadSkills(lblPDSguid.Text, "Membership")
        GVMembership.DataSource = ds
        GVMembership.DataBind()

    End Sub



    ''' INSERT Surveys '''


    Protected Sub btnSaveSurvey_Click(sender As Object, e As EventArgs) Handles btnSaveSurvey.Click

        Try


            Dim p As New PDS
            p.Guid = lblPDSguid.Text
            p.ThirdDegree = ThirdDegree.SelectedValue
            p.DegreeRemark = DegreeRemark.Text
            p.FourthDegree = FourthDegree.SelectedValue
            p.OffenseRemarks = OffenseRemarks.Text
            p.Offense = Offense.SelectedValue
            p.CourtRemarks = CourtRemarks.Text
            p.Court = Court.SelectedValue
            p.CourtDate = CourtDate.Text
            p.TribunalRemarks = TribunalRemarks.Text
            p.Tribunal = Tribunal.SelectedValue
            p.PrivateSectorRemarks = PrivateSectorRemarks.Text
            p.PrivateSector = PrivateSector.SelectedValue
            p.BarangayElectionRemarks = BarangayElectionRemarks.Text
            p.BarangayElection = BarangayElection.SelectedValue
            p.LocalCandidateRemarks = LocalCandidateRemarks.Text
            p.LocalCandidate = LocalCandidate.SelectedValue
            p.AnotherCountryRemarks = AnotherCountryRemarks.Text
            p.AnotherCountry = AnotherCountry.SelectedValue
            p.IndigenousRemarks = IndigenousRemarks.Text
            p.Indigenous = Indigenous.SelectedValue
            p.DisabilityRemarks = DisabilityRemarks.Text
            p.Disability = Disability.SelectedValue
            p.SoloParentRemarks = SoloParentRemarks.Text
            p.SoloParent = SoloParent.SelectedValue
            p.InsertSurvey(p)

            Personnel.InsertAccomplish(lblPDSguid.Text, PDSVersion.Text)



            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved to the Database.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 6

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            MultiView1.ActiveViewIndex = 6

        End Try


    End Sub





    Sub RetrieveSurveys()
        Try

            Dim p As New PDS
            p = PDS.ReadSurveys(lblPDSguid.Text)

            ThirdDegree.SelectedValue = p.ThirdDegree
            DegreeRemark.Text = p.DegreeRemark.ToString
            FourthDegree.SelectedValue = p.FourthDegree
            OffenseRemarks.Text = p.OffenseRemarks
            Offense.SelectedValue = p.Offense
            CourtRemarks.Text = p.CourtRemarks
            Court.SelectedValue = p.Court
            CourtDate.Text = p.CourtDate.Replace("1/1/1900 12:00:00 AM", "")
            TribunalRemarks.Text = p.TribunalRemarks
            Tribunal.SelectedValue = p.Tribunal
            PrivateSectorRemarks.Text = p.PrivateSectorRemarks
            PrivateSector.SelectedValue = p.PrivateSector
            BarangayElectionRemarks.Text = p.BarangayElectionRemarks
            BarangayElection.SelectedValue = p.BarangayElection
            LocalCandidateRemarks.Text = p.LocalCandidateRemarks
            LocalCandidate.SelectedValue = p.LocalCandidate
            AnotherCountryRemarks.Text = p.AnotherCountryRemarks
            AnotherCountry.SelectedValue = p.AnotherCountry
            IndigenousRemarks.Text = p.IndigenousRemarks
            Indigenous.SelectedValue = p.Indigenous
            DisabilityRemarks.Text = p.DisabilityRemarks
            Disability.SelectedValue = p.Disability
            SoloParentRemarks.Text = p.SoloParentRemarks
            SoloParent.SelectedValue = p.SoloParent



        Catch ex As Exception

        End Try

    End Sub



    ' REFERENCES


    Protected Sub btnRefAdd_Click(sender As Object, e As EventArgs) Handles btnRefAdd.Click

        Try

            PDS.AddReference(lblPDSguid.Text, Me.RefName.Text, Me.RefAddress.Text, Me.RefTelNo.Text, Now)

            ' Dec 8, 2017
            PDSRevision("Insert", "Reference", ("Reference - " + RefName.Text + "* Address - " + RefAddress.Text + "* Contact - " + RefTelNo.Text))

            ReadReference()

            RefAddress.Text = String.Empty
            RefName.Text = String.Empty
            RefTelNo.Text = String.Empty

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Reference.."
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            MultiView1.ActiveViewIndex = 7

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            MultiView1.ActiveViewIndex = 7

        End Try

    End Sub

    Sub ReadReference()

        GVReference.DataSource = PDS.ReadReference(lblPDSguid.Text)
        GVReference.DataBind()

    End Sub

    Protected Sub GVReference_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            ' Dec 8, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim record As String = "Reference - " + row.Cells(0).Text + "* Address - " + row.Cells(1).Text + "* Contact - " + row.Cells(2).Text

            PDSRevision("Delete", "Reference", record)

            PDS.DeleteReference(CType(e.CommandArgument, Integer))
            ReadReference()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: Deleted Reference.."
            MultiView1.ActiveViewIndex = 7

        End If

    End Sub



    Protected Sub GVGovID_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVGovID.SelectedIndexChanged


        Dim Active As String = GVGovID.SelectedRow.Cells(3).Text

        If Active = "<span class='badge bg-green'>Active</span>" Then
            PDS.SetActiveGovId(GVGovID.SelectedValue.ToString, 0)
        Else
            PDS.SetActiveGovId(GVGovID.SelectedValue.ToString, 1)

        End If

        ReadGovIDs()
        MultiView1.ActiveViewIndex = 7
    End Sub

    Protected Sub btnAddGovId_Click(sender As Object, e As EventArgs) Handles btnAddGovId.Click
        Try
            InsertGovID()
            ReadGovIDs()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved Government ID.."
            MultiView1.ActiveViewIndex = 7
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString
            MultiView1.ActiveViewIndex = 7
        End Try

    End Sub


    Sub InsertGovID()
        Dim g As New PDS
        g.Guid = lblPDSguid.Text
        g.IDno = IDno.Text
        g.GovID = GovID.Text
        g.CreatedDate = IssuanceDate.Text
        g.InsertGovId(g)

        ' Dec 8, 2017
        PDSRevision("Insert", "ID", ("ID No. - " + IDno.Text + "* Gov Id - " + GovID.Text + "* Issuance Date - " + IssuanceDate.Text.ToString))


    End Sub

    Sub ReadGovID()

        Try
            Dim g As New PDS
            g = PDS.ReadGovID(lblPDSguid.Text)
            GovID.Text = g.GovID.ToString
            IDno.Text = g.IDno.ToString
            IssuanceDate.Text = g.CreatedDate.ToString.Replace(" 12:00:00 AM", "")
        Catch ex As Exception

        End Try

    End Sub



    Sub ReadGovIDs()

        Try

            GVGovID.DataSource = PDS.ReadGovIds(lblPDSguid.Text)
            GVGovID.DataBind()

        Catch ex As Exception

        End Try


    End Sub


    Protected Sub GVGovID_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(3).Text = "True" Then
                e.Row.Cells(3).Text = "<span class='badge bg-green'>Active</span>"
            Else
                e.Row.Cells(3).Text = "<span class='badge bg-red'>Disable</span>"

            End If
        End If


    End Sub

    Protected Sub GVGovID_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            ' Dec 8, 2017
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            PDSRevision("Delete", "ID", ("ID No. - " + row.Cells(0).Text + ", Gov Id - " + row.Cells(1).Text + ", Issuance Date - " + row.Cells(2).Text))

            PDS.DeleteGovID(CInt(e.CommandArgument))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved Government ID.."
            MultiView1.ActiveViewIndex = 7
            ReadGovIDs()
        End If

    End Sub



    ' Attachments

    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or PDS.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else

                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Personnel/Attachments/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If
            MultiView1.ActiveViewIndex = 8
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 8
        End Try

    End Function




    Protected Sub btnAddFile_Click(sender As Object, e As EventArgs) Handles btnAddFile.Click

        Try

            Dim fp As String = UploadFile(FileUpload1).ToString
            Dim fileSize As String = FileUpload1.FileContent.Length / 100
            Dim fileName As String = FileUpload1.FileName.ToString


            PDS.InsertFiles(lblPDSguid.Text, lblcategoryguid.Text, fileName, (fileName + "-" + Guid.NewGuid.ToString), fileSize, fp.ToString, ".pdf", lbluploadType.Text, Now)
            ReadAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)

            If lbluploadType.Text = "Education" Then
                ReadEducationalBackground()
                MultiView1.ActiveViewIndex = 2

            ElseIf lbluploadType.Text = "Eligibility" Then
                GetEligibility()
                MultiView1.ActiveViewIndex = 3
            ElseIf lbluploadType.Text = "WorkExperience" Then
                GetWorExperience()
                MultiView1.ActiveViewIndex = 4
            ElseIf lbluploadType.Text = "Voluntary" Then
                GetVoluntary()
                MultiView1.ActiveViewIndex = 4
                MultiView2.ActiveViewIndex = 1
            ElseIf lbluploadType.Text = "Training" Then
                GetTrainings()
                MultiView1.ActiveViewIndex = 5
            ElseIf lbluploadType.Text = "Other" Then
                GetSkills()
                GetRecognition()
                GetMembership()
                MultiView1.ActiveViewIndex = 5
                MultiView3.ActiveViewIndex = 1
            End If


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 0
        End Try


    End Sub



    Sub ReadAttachments()
        GVAttachments.DataSource = PDS.ReadAttachments(lblcategoryguid.Text.ToString)
        GVAttachments.DataBind()
    End Sub


    Sub ReadAllAttachments()
        GVAllAttachments.DataSource = PDS.ReadAllAttachments(lblPDSguid.Text.ToString)
        GVAllAttachments.DataBind()
    End Sub

    Protected Sub GVAllAttachments_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then

            PDS.DeleteAttachment(CType(e.CommandArgument, Integer))
            ReadAllAttachments()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)
            MultiView1.ActiveViewIndex = 8
        End If
    End Sub

    Protected Sub GVAttachments_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            PDS.DeleteAttachment(CType(e.CommandArgument, Integer))
            ReadAttachments()

            If lbluploadType.Text = "Education" Then
                ReadEducationalBackground()

                MultiView1.ActiveViewIndex = 2
            ElseIf lbluploadType.Text = "Eligibility" Then
                GetEligibility()

                MultiView1.ActiveViewIndex = 3
            ElseIf lbluploadType.Text = "WorkExperience" Then
                GetWorExperience()

                MultiView1.ActiveViewIndex = 4
            ElseIf lbluploadType.Text = "Voluntary" Then
                GetVoluntary()

                MultiView1.ActiveViewIndex = 4
                MultiView2.ActiveViewIndex = 1
            ElseIf lbluploadType.Text = "Training" Then
                GetTrainings()

                MultiView1.ActiveViewIndex = 5
            ElseIf lbluploadType.Text = "Other" Then
                MultiView1.ActiveViewIndex = 5
                MultiView3.ActiveViewIndex = 1
            End If


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "uModal();", True)

        End If

    End Sub






    ' Edit Modal

    Sub SuccessModal()

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
        lblModalMessage.ForeColor = Drawing.Color.DarkGreen
        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved "

    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        '  Try

        ' Education Command

        If lblAchievement.Text = "Education" Then

            PDS.EditEducation(lblAchievementGuid.Text, SchoolLevel1.SelectedValue, SchoolName1.Text, DegreeCourse1.Text, SchoolFrom1.Text, SchoolTo1.Text, HighestLevel1.Text, YearGraduated1.Text, Scholarship1.Text)

            ' Dec 8, 2017
            PDSRevision("Update", "Education", ("Level - " + SchoolLevel1.SelectedValue + "* School - " + SchoolName1.Text + "* Degree - " + DegreeCourse1.Text + "* From - " + SchoolFrom1.Text + "* To - " + SchoolTo1.Text + "* Highest Level - " + HighestLevel1.Text + "* Year - " + YearGraduated1.Text + "* Scholarship - " + Scholarship1.Text))

            ReadEducationalBackground()
            SuccessModal()
            MultiView1.ActiveViewIndex = 2

        ElseIf lblAchievement.Text = "Eligibility" Then


            PDS.EditEligibility(lblAchievementGuid.Text, Eligibility1.Text, CDec(Ratings1.Text), ExaminationDate1.Text, ExaminationPlace1.Text, ExamNumber1.Text, ExamValidDate1.Text)

            ' Dec 8, 2017
            PDSRevision("Update", "Eligibility", ("Eligility - " + Eligibility1.Text + "* Rate - " + Ratings1.Text + "* Examination Date - " + ExaminationDate1.Text + "* Place of Examinination - " + ExaminationPlace1.Text + "* Exam Number - " + ExamNumber1.Text + "* Valid Date - " + ExamValidDate1.Text))

            GetEligibility()
            SuccessModal()
            MultiView1.ActiveViewIndex = 3

            ElseIf lblAchievement.Text = "Work" Then

            PDS.EditWorkExperiences(lblAchievementGuid.Text, WorkFrom1.Text, WorkTo1.Text, PotistionTitle1.Text, WorkDepartment1.Text, CDec(MonthlySalary1.Text), Paygrade1.Text, WorkAppointment1.SelectedValue, isGov1.Checked)

            ' Dec 8, 2017
            PDSRevision("Update", "Work Experience", ("From - " + WorkFrom1.Text + "* To - " + WorkTo1.Text + "* Position - " + PotistionTitle1.Text + "* Department - " + WorkDepartment1.Text + "* Monthly Salary - " + MonthlySalary1.Text.ToString + "* Paygrade - " + Paygrade1.Text + "* Appointment - " + WorkAppointment1.SelectedItem.Text + "* Govt Service - " + isGov1.Checked.ToString))

            GetWorExperience()
            SuccessModal()
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 0

            ElseIf lblAchievement.Text = "Voluntary" Then

            PDS.EditVoluntary(lblAchievementGuid.Text, VoluntaryOrg1.Text, VoluntaryFrom1.Text, VoluntaryTo1.Text, CInt(VoluntaryHours1.Text), VoluntaryPosition1.Text)

            ' Dec 8, 2017
            PDSRevision("Update", "Voluntary", ("Organization - " + VoluntaryOrg1.Text + "* From - " + VoluntaryFrom1.Text + "* To - " + VoluntaryTo1.Text + "* Hours - " + VoluntaryHours1.Text + "* Position - " + VoluntaryPosition1.Text))

            GetVoluntary()
            SuccessModal()
            MultiView1.ActiveViewIndex = 4
            MultiView2.ActiveViewIndex = 1

            ElseIf lblAchievement.Text = "Trainings" Then

            ' Dec 9, 2017 - Add Country
            PDS.EditTraining(lblAchievementGuid.Text, TrainingTitle1.Text, TrainingFrom1.Text, TrainingTo1.Text, CInt(TrainingHours1.Text), TrainingLD1.Text, TrainingCountry1.SelectedItem.Text, TriningSponsors1.Text)

            ' Dec 8, 2017
            PDSRevision("Update", "Trainings", ("Title - " + TrainingTitle1.Text + "* From - " + TrainingFrom1.Text + "* To - " + TrainingTo1.Text + "* Hours - " + TrainingHours1.Text.ToString + "* LD - " + TrainingLD1.Text + "* Country - " + TrainingCountry1.SelectedItem.Text + "* Sponsor - " + TriningSponsors1.Text))




            GetTrainings()
            SuccessModal()
            MultiView1.ActiveViewIndex = 5
            MultiView3.ActiveViewIndex = 0


            ElseIf lblAchievement.Text = "Others" Then

                SuccessModal()
                MultiView1.ActiveViewIndex = 5
                MultiView3.ActiveViewIndex = 1

            End If


        'Catch ex As Exception
        '    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
        '    lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
        '    nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
        '    lblModalMessage.ForeColor = System.Drawing.Color.Red
        '    MultiView1.ActiveViewIndex = 0
        'End Try

    End Sub







    ' Printing

    Protected Sub btnPrintPDS_Click(sender As Object, e As EventArgs) Handles btnPrintPDS.Click

        Dim pck As New PrintPDS
        Response.BinaryWrite(pck.PersonalDatasheet(lblPDSguid.Text).GetAsByteArray())
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=032117 CS Form No. 212 revised PDS_" + Me.Firstname.Text + "_" + Surname.Text + ".xlsx")

    End Sub

    Sub XtraSheet()
        Dim pck As New PrintPDS
        Response.BinaryWrite(pck.ExtraSheet(lblPDSguid.Text).GetAsByteArray())
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=PDS_ExtraSheet_" + Me.Firstname.Text + "_" + Surname.Text + ".xlsx")

    End Sub

    Protected Sub btnGenerateAcademics_Click(sender As Object, e As EventArgs) Handles btnGenerateAcademics.Click
        XtraSheet()
    End Sub
    Protected Sub btnGenerateEligibility_Click(sender As Object, e As EventArgs) Handles btnGenerateEligibility.Click
        XtraSheet()
    End Sub
    Protected Sub btnGenerateWorkExperience_Click(sender As Object, e As EventArgs) Handles btnGenerateWorkExperience.Click
        XtraSheet()
    End Sub
    Protected Sub btnGenerateVoluntary_Click(sender As Object, e As EventArgs) Handles btnGenerateVoluntary.Click
        XtraSheet()
    End Sub
    Protected Sub btnGenerateTrainings_Click(sender As Object, e As EventArgs) Handles btnGenerateTrainings.Click
        XtraSheet()
    End Sub
    Protected Sub btnGenerateSkils_Click(sender As Object, e As EventArgs) Handles btnGenerateSkils.Click
        XtraSheet()
    End Sub


    Protected Sub btnFinalizePDS_Click(sender As Object, e As EventArgs) Handles btnFinalizePDS.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "fModal();", True)

    End Sub

    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Try

            Dim filepath As String = UploadFinalPDS(UploadPDS).ToString

            If String.IsNullOrEmpty(filepath) Then
                Throw New Exception("No File has been Uploaded.")
            Else


                Dim u As New UploadFinalPDS
                u.UserID = Request.QueryString("userID").ToString
                u.PDSVersion = PDSVersion.Text
                u.ExcelPath = filepath.ToString
                u.FileSize = UploadPDS.FileContent.Length / 1000
                u.FileName = UploadPDS.FileName.ToString
                u.SubmissionDate = Now.ToString
                u.UploadSubmission(u)



            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "<i class='fa fa-check'></i> PDS is Submitted to Personnel "
            nothead.Style.Add("style", "color:white; background-color:#2ecc71;")
            lblModalMessage.ForeColor = System.Drawing.Color.Green

            MultiView1.ActiveViewIndex = 0


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 0
        End Try

        'Dim pck As New PrintPDS
        'Response.BinaryWrite(pck.PersonalDatasheet(lblPDSguid.Text).GetAsByteArray())
        'Dim path As String = HttpContext.Current.Server.MapPath("~\Personnel\FinalizePDS\" + Guid.NewGuid.ToString + ".xlsx")
        'Dim fn As String = "032117 CS Form No. 212 revised PDS_" + Me.Firstname.Text + "_" + Surname.Text + ".xlsx"

        'Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        'Response.AddHeader("content-disposition", "attachment;  filename=032117 CS Form No. 212 revised PDS_" + Me.Firstname.Text + "_" + Surname.Text + ".xlsx")


    End Sub








    Private Function UploadFinalPDS(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or PDS.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                'Dim r As System.IO.BinaryReader = New System.IO.BinaryReader(fu.PostedFile.InputStream)
                'Dim fileclass As String = String.Empty
                'Dim Buffer As New Byte
                'Buffer = r.ReadByte()
                'fileclass = Buffer.ToString

                'Buffer = r.ReadByte()
                'fileclass += Buffer.ToString

                'If fileclass = "3780" Then
                '    Throw New Exception("The attachment should be in pdf with file size not larger than 1 Megabyte.")
                'End If

                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Personnel/FinalizePDS/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Style.Add("style", "color:white; background-color:#e74c3c;")
            lblModalMessage.ForeColor = System.Drawing.Color.Red

        End Try

    End Function



    Protected Sub GVVoluntaries_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(3).Text = "&nbsp;" Or e.Row.Cells(3).Text = "" Then
                e.Row.Cells(3).Text = "PRESENT"

            End If

        End If


    End Sub


    Protected Sub GVTrainings_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(3).Text = "&nbsp;" Or e.Row.Cells(3).Text = "" Then
                e.Row.Cells(3).Text = "PRESENT"

            End If

        End If
    End Sub




    ''''''''''''' PDS Accomplishment ''''''''''



    ' Dec 06, 2017
    ' Revision
    Sub PDSRevision(Action As String, Page As String, Record As String)

        Personnel.InsertPDSMonitoring(lblPDSguid.Text, Action.ToString, Page.ToString, Record, Now)
    End Sub











End Class
