
Partial Class Personnel_AdvanceSearching
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView2.ActiveViewIndex = 0

        If Not Page.IsPostBack Then


            ApplicationAccess()
        End If

    End Sub

    Sub ApplicationAccess()

        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())

        If AccessLevel.Value = 1 Then

        ElseIf AccessLevel.Value = 0 Then
            Response.Redirect("NotFound.aspx")

        End If
    End Sub

    Sub Search()

        If String.IsNullOrEmpty(txtSearch.Text) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.Text = "Please fill out the Search box."
            lblModalMessage.ForeColor = System.Drawing.Color.Red

        Else
            If ddlSearching.SelectedItem.Text = "Trainings" Then
                GVTraining.DataSource = Dashboard.SearchTrainings(txtSearch.Text.Trim)
                GVTraining.DataBind()

                GVEducation.DataSource = Nothing
                GVEducation.DataBind()

                GVSkills.DataSource = Nothing
                GVSkills.DataBind()

                GVWorkExperience.DataSource = Nothing
                GVWorkExperience.DataBind()

                GVEligibility.DataSource = Nothing
                GVEligibility.DataBind()

                GVVoluntary.DataSource = Nothing
                GVVoluntary.DataBind()
            ElseIf ddlSearching.SelectedItem.Text = "Education" Then
                GVEducation.DataSource = Dashboard.SearchEducation(txtSearch.Text.Trim)
                GVEducation.DataBind()

                GVTraining.DataSource = Nothing
                GVTraining.DataBind()

                GVSkills.DataSource = Nothing
                GVSkills.DataBind()

                GVWorkExperience.DataSource = Nothing
                GVWorkExperience.DataBind()

                GVEligibility.DataSource = Nothing
                GVEligibility.DataBind()

                GVVoluntary.DataSource = Nothing
                GVVoluntary.DataBind()

            ElseIf ddlSearching.SelectedItem.Text = "Skills" Then
                GVSkills.DataSource = Dashboard.SearchSkills(txtSearch.Text.Trim, "Skills")
                GVSkills.DataBind()

                GVTraining.DataSource = Nothing
                GVTraining.DataBind()

                GVEducation.DataSource = Nothing
                GVEducation.DataBind()

                GVWorkExperience.DataSource = Nothing
                GVWorkExperience.DataBind()


                GVVoluntary.DataSource = Nothing
                GVVoluntary.DataBind()

                GVEligibility.DataSource = Nothing
                GVEligibility.DataBind()

            ElseIf ddlSearching.SelectedItem.Text = "Work Experience" Then

                GVWorkExperience.DataSource = Dashboard.SearchWorkExperience(txtSearch.Text)
                GVWorkExperience.DataBind()

                GVSkills.DataSource = Nothing
                GVSkills.DataBind()

                GVTraining.DataSource = Nothing
                GVTraining.DataBind()

                GVEducation.DataSource = Nothing
                GVEducation.DataBind()

                GVEligibility.DataSource = Nothing
                GVEligibility.DataBind()


                GVVoluntary.DataSource = Nothing
                GVVoluntary.DataBind()

            ElseIf ddlSearching.SelectedItem.Text = "Eligibility" Then

                GVEligibility.DataSource = Dashboard.SearchEligibility(txtSearch.Text)
                GVEligibility.DataBind()

                GVWorkExperience.DataSource = Nothing
                GVWorkExperience.DataBind()

                GVSkills.DataSource = Nothing
                GVSkills.DataBind()

                GVTraining.DataSource = Nothing
                GVTraining.DataBind()

                GVEducation.DataSource = Nothing
                GVEducation.DataBind()


                GVVoluntary.DataSource = Nothing
                GVVoluntary.DataBind()

            ElseIf ddlSearching.SelectedItem.Text = "Voluntary Works" Then
                GVVoluntary.DataSource = Dashboard.SearchVoluntary(txtSearch.Text)
                GVVoluntary.DataBind()

                GVEligibility.DataSource = Nothing
                GVEligibility.DataBind()

                GVWorkExperience.DataSource = Nothing
                GVWorkExperience.DataBind()

                GVSkills.DataSource = Nothing
                GVSkills.DataBind()

                GVTraining.DataSource = Nothing
                GVTraining.DataBind()

                GVEducation.DataSource = Nothing
                GVEducation.DataBind()
            Else
                EmptySearchResult()
            End If
        End If





    End Sub



    Sub EmptySearchResult()

        GVTraining.DataSource = Nothing
        GVTraining.DataBind()

        GVEducation.DataSource = Nothing
        GVEducation.DataBind()

        GVSkills.DataSource = Nothing
        GVSkills.DataBind()

        GVWorkExperience.DataSource = Nothing
        GVWorkExperience.DataBind()

        GVEligibility.DataSource = Nothing
        GVEligibility.DataBind()

        GVVoluntary.DataSource = Nothing
        GVVoluntary.DataBind()
    End Sub


    Sub LoadEmployeeRecords()

        Dim d As New Dashboard
        d = Dashboard.EmployeeProfile(lblGuid.Text)
        lblName.Text = d.FullName.ToString
        Image1.ImageUrl = d.Photo.ToString

        GVTrainings1.DataSource = Dashboard.UserTrainingsList(lblGuid.Text)
        GVTrainings1.DataBind()

        GVEducation1.DataSource = Dashboard.UserEducationList(lblGuid.Text)
        GVEducation1.DataBind()

        GVSkills1.DataSource = Dashboard.UserSkillList(lblGuid.Text, "Skills")
        GVSkills1.DataBind()

        GVRecognition1.DataSource = Dashboard.UserSkillList(lblGuid.Text, "Recognition")
        GVRecognition1.DataBind()

        GVMempership1.DataSource = Dashboard.UserSkillList(lblGuid.Text, "Membership")
        GVMempership1.DataBind()


        GVWork.DataSource = Dashboard.UserWorkList(lblGuid.Text)
        GVWork.DataBind()

        GVEligibility1.DataSource = Dashboard.UserEligibilityList(lblGuid.Text)
        GVEligibility1.DataBind()

        GVVoluntary1.DataSource = Dashboard.UserVoluntariesList(lblGuid.Text)
        GVVoluntary1.DataBind()

    End Sub

    Protected Sub GVTraining_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVTraining.SelectedIndexChanged
        lblGuid.Text = GVTraining.SelectedRow.Cells(2).Text

        LoadEmployeeRecords()

        MultiView2.ActiveViewIndex = 1
    End Sub

    Protected Sub GVEducation_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEducation.SelectedIndexChanged
        lblGuid.Text = GVEducation.SelectedRow.Cells(4).Text

        LoadEmployeeRecords()

        MultiView2.ActiveViewIndex = 1
    End Sub

    Protected Sub GVSkills_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVSkills.SelectedIndexChanged
        lblGuid.Text = GVSkills.SelectedRow.Cells(2).Text

        LoadEmployeeRecords()

        MultiView2.ActiveViewIndex = 1
    End Sub


    Protected Sub GVWorkExperience_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVWorkExperience.SelectedIndexChanged
        lblGuid.Text = GVWorkExperience.SelectedRow.Cells(4).Text

        LoadEmployeeRecords()

        MultiView2.ActiveViewIndex = 1
    End Sub


    Protected Sub btnGoback_Click(sender As Object, e As EventArgs) Handles btnGoback.Click

        MultiView2.ActiveViewIndex = 0

    End Sub

    Protected Sub GVEligibility_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEligibility.SelectedIndexChanged
        lblGuid.Text = GVEligibility.SelectedRow.Cells(2).Text

        LoadEmployeeRecords()

        MultiView2.ActiveViewIndex = 1
    End Sub


    Protected Sub GVVoluntary_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVVoluntary.SelectedIndexChanged
        lblGuid.Text = GVVoluntary.SelectedRow.Cells(2).Text

        LoadEmployeeRecords()

        MultiView2.ActiveViewIndex = 1
    End Sub


    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Search()
    End Sub

    Protected Sub GVWork_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(7).Text = "True" Then
                e.Row.Cells(7).Text = "Y"
                e.Row.Cells(7).ForeColor = System.Drawing.Color.Green
            Else
                e.Row.Cells(7).Text = "N"
                e.Row.Cells(7).ForeColor = System.Drawing.Color.Red
            End If

        End If


    End Sub

    Protected Sub btnAvanceSearch_Click(sender As Object, e As EventArgs) Handles btnAvanceSearch.Click
        Search()
    End Sub
End Class
