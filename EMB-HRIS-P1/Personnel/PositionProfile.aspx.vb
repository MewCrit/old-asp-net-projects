
Imports System.Data

Partial Class Personnel_PositionProfile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            ViewRegionalOffice()
            ReadOffice()

        End If

    End Sub

    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    '<!------------- Accessibility ---------------------> 
    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        If AccessLevel.Value = 1 Then

        Else
            Response.Redirect("NotFound.aspx")
        End If

    End Sub

    '<!------------- Bind Regional Office ---------------------> 
    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        ddlRegionalOffice.SelectedValue = RegionalOffice

        If RegionalOffice = "CO" Then
            ddlRegionalOffice.Visible = True
        Else
            ddlRegionalOffice.Visible = False
        End If

    End Sub


    '<!------------- Bind Office ---------------------> 
    Sub ReadOffice()

        GVOffive.DataSource = CompetencyRepositories.ReadOffice(Me.ddlRegionalOffice.SelectedValue.ToString)
        GVOffive.DataBind()

    End Sub


    '<!------------- Bind Database in Selected Value ---------------------> 
    Protected Sub ddlRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRegionalOffice.SelectedIndexChanged
        ReadOffice()
    End Sub

    '<!------------- Redirect to Office with its list of plantilla ---------------------> 
    Protected Sub GVOffive_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVOffive.SelectedIndexChanged

        lblOffice.Text = GVOffive.SelectedRow.Cells(1).Text
        lblRegion.Text = ddlRegionalOffice.SelectedValue.ToString
        ReadCareer()
        ReadCompetency()
        ReadOfficeCompetency()

        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Read list of careers in each office ---------------------> 
    Sub ReadCareer()
        GvPosition.DataSource = CompetencyRepositories.ReadCareers(Trim(lblOffice.Text), lblRegion.Text)
        GvPosition.DataBind()
    End Sub



    '<!------------- Select a Job Position and filter the list of its position---------------------> 
    Protected Sub GvPosition_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GvPosition.SelectedIndexChanged
        MultiView1.ActiveViewIndex = 2
        lblCareerGuid.Text = GvPosition.SelectedValue.ToString
        lblPlantilla.Text = GvPosition.SelectedRow.Cells(3).Text
        ReadGrade()
    End Sub



    '<!------------- Select a Job Position and filter the list of its position--------------------->  
    Sub ReadCompetency()

        Competency.DataSource = CompetencyRepositories.ReadComptency(RegionalOffice)
        Competency.DataTextField = "Description"
        Competency.DataValueField = "Code"
        Competency.DataBind()

    End Sub


    '<!------------- Save Competency for office--------------------->  
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim c As New Competency

        c.Code = Me.Competency.SelectedValue.ToString
        c.Office = Me.lblOffice.Text

        Dim cr As New CompetencyRepositories
        cr.InsertCompetencyOffice(c)

        For Each row As GridViewRow In GvPosition.Rows

            Dim cc As New Competency

            cc.PlantillaGuid = row.Cells(2).Text
            cc.Code = Me.Competency.SelectedValue.ToString

            Dim cv As New CompetencyRepositories
            cv.InsertCode(cc)

        Next
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved."
        ReadOfficeCompetency()
        MultiView1.ActiveViewIndex = 1


    End Sub

    '<!------------- Read List of office competency --------------------->  
    Sub ReadOfficeCompetency()

        GVCode.DataSource = CompetencyRepositories.ReadCompetencyOffice(lblOffice.Text)
        GVCode.DataBind()

    End Sub

    '<!------------- Read Grade Offices --------------------->  
    Sub ReadGrade()
        GvFunctional.DataSource = CompetencyRepositories.ReadplantillaCompetency(Trim(lblCareerGuid.Text))
        GvFunctional.DataBind()
    End Sub



    '<!------------- Go back to home page of Position Profile--------------------->  
    Protected Sub btnBack1_Click(sender As Object, e As EventArgs) Handles btnBack1.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    '<!------------- Go back to list of plantilla --------------------->  
    Protected Sub btnBack2_Click(sender As Object, e As EventArgs) Handles btnBack2.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- dropdown grade --------------------->  
    Protected Sub GvFunctional_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lblGrade As Label = CType(e.Row.FindControl("lblGrade"), Label)
            Dim ddlGrade As DropDownList = CType(e.Row.FindControl("ddlGrade"), DropDownList)

            ddlGrade.SelectedValue = lblGrade.Text

        End If

    End Sub


    '<!------------- Bulk Saving for Grading the Competency -------------------->  
    Protected Sub btnSaves_Click(sender As Object, e As EventArgs) Handles btnSaves.Click


        ' Save Functional Core Competency
        For Each row As GridViewRow In GvFunctional.Rows

            Dim c As New Competency
            Dim cr As New CompetencyRepositories

            Dim ddlGrade As DropDownList = CType(row.FindControl("ddlGrade"), DropDownList)
            Dim id As Integer = CType(row.Cells(2).Text, Integer)

            c.id = id
            c.Grade = ddlGrade.SelectedValue.ToString

            cr.GradeCompetency(c)


        Next

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved Competency Grades."

        MultiView1.ActiveViewIndex = 2

    End Sub





    Protected Sub btnAddCross_Click(sender As Object, e As EventArgs) Handles btnAddCross.Click

        MultiView1.ActiveViewIndex = 2
    End Sub

    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click

        MultiView1.ActiveViewIndex = 2
    End Sub

    Protected Sub LinkButton2_Click(sender As Object, e As EventArgs) Handles LinkButton2.Click
        MultiView1.ActiveViewIndex = 2
    End Sub






End Class
