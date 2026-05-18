
Partial Class Personnel_ViewCompetency
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            Accesibility()
            Competency()
            ReadOffice()
            ReadIndicators()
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

    '<!------------- Competency Profile ---------------------> 
    Sub Competency()

        Dim c As New Competency
        c = CompetencyRepositories.CompetencyProfile(Request.QueryString("id").ToString)
        lblCoreCompetency.Text = c.Code + " - " + c.Competency.ToString
        lblBasic.Text = c.Basic.ToString
        lblIntermediate.Text = c.Intermediate
        lblAdvance.Text = c.Advance.ToString
        lblSuperior.Text = c.Superior.ToString

        Code.Text = c.Code.ToString
        Competencies.Text = c.Competency
        Definition.Text = c.Definition.ToString
        Office.SelectedValue = c.Office.ToString

        Basic.Text = c.Basic.ToString
        Intermediate.Text = c.Intermediate.ToString
        Advance.Text = c.Advance.ToString
        Superior.Text = c.Superior.ToString

    End Sub

    '<!------------- Bind Office in Dropdown---------------------> 
    Sub ReadOffice()

        Dim off As New Personnel

        Office.DataSource = off.BindOffice
        Office.DataTextField = "Description"
        Office.DataValueField = "OfficeCode"
        Office.DataBind()

    End Sub

    '<!------------- Core Description ---------------------> 
    Protected Sub btnCoreDescription_Click(sender As Object, e As EventArgs) Handles btnCoreDescription.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    '<!------------- New ---------------------> 
    Protected Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Edit ---------------------> 
    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        MultiView1.ActiveViewIndex = 2
    End Sub

    '<!------------- Save Indicator ---------------------> 
    Protected Sub btnSaveIndicator_Click(sender As Object, e As EventArgs) Handles btnSaveIndicator.Click
        Dim c As New Competency
        c.CompetentGuid = Request.QueryString("id").ToString
        c.Levels = Me.Levels.SelectedItem.Text
        c.Indicators = Description.Text
        c.CreatedBy = User.Identity.Name.ToString
        c.CreatedDate = Now

        Dim cr As New CompetencyRepositories
        cr.InsertIndicator(c)
        ReadIndicators()
        MultiView1.ActiveViewIndex = 1
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblMessage.Text = "<i class='fa fa-check'></i> Sucessfully Saved the Indicator."
    End Sub


    '<!------------- Read Indicator ---------------------> 
    Sub ReadIndicators()

        GvBasic.DataSource = CompetencyRepositories.ReadIndicator(Request.QueryString("id").ToString, "BASIC")
        GvBasic.DataBind()

        GVIntermediate.DataSource = CompetencyRepositories.ReadIndicator(Request.QueryString("id").ToString, "INTERMEDIATE")
        GVIntermediate.DataBind()

        GVAdvance.DataSource = CompetencyRepositories.ReadIndicator(Request.QueryString("id").ToString, "ADVANCE")
        GVAdvance.DataBind()

        GVSuperior.DataSource = CompetencyRepositories.ReadIndicator(Request.QueryString("id").ToString, "SUPERIOR")
        GVSuperior.DataBind()

        CountBasic.Text = GvBasic.Rows.Count.ToString
        CountIntermediate.Text = GVIntermediate.Rows.Count.ToString
        CountAdvance.Text = GVAdvance.Rows.Count.ToString
        CountSuperior.Text = GVSuperior.Rows.Count.ToString

    End Sub


    '<!------------- Delete Competency from database---------------------> 
    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

        CompetencyRepositories.DeleteCompetency(Request.QueryString("id").ToString)
        Response.Redirect("Competency.aspx")

    End Sub


    '<!------------- Edit Competency from database---------------------> 
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Try
            Dim c As New Competency
            Dim guids As String = Request.QueryString("id").ToString

            c.Guid = guids
            c.Code = Me.Code.Text
            c.Competency = Me.Competencies.Text
            c.Definition = Me.Definition.Text
            c.Office = Me.Office.SelectedValue.ToString
            c.CompetencyType = ""
            c.Basic = Basic.Text
            c.Intermediate = Intermediate.Text
            c.Advance = Advance.Text
            c.Superior = Superior.Text
            c.CreatedBy = User.Identity.Name.ToString
            c.CreatedDate = Now
            c.RegionalOffice = RegionalOffice
            c.UpdatedBy = User.Identity.Name.ToString

            Dim cr As New CompetencyRepositories
            cr.InsertCompetency(c)
            Competency()
            MultiView1.ActiveViewIndex = 2
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Sucessfully Saved the Competency."
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessage.Text = "<i class='fa fa-close'></i> " + ex.ToString + "."
            MultiView1.ActiveViewIndex = 2
        End Try

    End Sub



    '<!------------- Remove Competency ---------------------> 
    Protected Sub GvBasic_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            CompetencyRepositories.DeleteIndicator(CInt(e.CommandArgument))
            ReadIndicators()
        End If
    End Sub

    Protected Sub GVIntermediate_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            CompetencyRepositories.DeleteIndicator(CInt(e.CommandArgument))
            ReadIndicators()
        End If
    End Sub

    Protected Sub GVAdvance_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            CompetencyRepositories.DeleteIndicator(CInt(e.CommandArgument))
            ReadIndicators()
        End If
    End Sub

    Protected Sub GVSuperior_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            CompetencyRepositories.DeleteIndicator(CInt(e.CommandArgument))
            ReadIndicators()
        End If
    End Sub

End Class
