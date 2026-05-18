
Partial Class Personnel_OtherCompetency
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            Accesibility()
            ReadOtherCompetency()

            Select Case RegionalOffice.ToLower
                Case "co"
                    Me.btnAddCompetency.Visible = True
                Case Else
                    Me.btnAddCompetency.Visible = False

            End Select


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


    Protected Sub btnAddCompetency_Click(sender As Object, e As EventArgs) Handles btnAddCompetency.Click
        MultiView1.ActiveViewIndex = 1
    End Sub




    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        MultiView1.ActiveViewIndex = 0
    End Sub





    Protected Sub GVCROSS_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim bt As LinkButton = CType(e.Row.FindControl("btnRemove"), LinkButton)


            Select Case RegionalOffice.ToLower
                Case "co"
                    bt.Visible = True
                Case Else
                    bt.Visible = False
            End Select

        ElseIf e.Row.RowType = DataControlRowType.Header Then



        End If


    End Sub

    Sub ReadOtherCompetency()

        GVCROSS.DataSource = CompetencyRepositories.ReadOtherCompetencies("CROSS-CUTTING")
        GVCROSS.DataBind()

        GVCore.DataSource = CompetencyRepositories.ReadOtherCompetencies("CORE/ORGANIZATIONAL")
        GVCore.DataBind()

        GVLeader.DataSource = CompetencyRepositories.ReadOtherCompetencies("LEADERSHIP")
        GVLeader.DataBind()


    End Sub





    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim c As New Competency
        c.Guid = Guid.NewGuid.ToString
        c.Type = Me.Types.SelectedValue.ToString
        c.Code = Me.Code.Text
        c.Description = Me.Description.Text
        c.CreatedDate = Now
        c.CreatedBy = User.Identity.Name.ToString

        Dim cr As New CompetencyRepositories
        cr.InsertOtherCompetency(c)
        ReadOtherCompetency()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved new competency in the database."

    End Sub



    Protected Sub GVCROSS_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            CompetencyRepositories.DeleteOtherCompetencies(e.CommandArgument.ToString)
            ReadOtherCompetency()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Successfully Removed from the database."

        End If
    End Sub






End Class
