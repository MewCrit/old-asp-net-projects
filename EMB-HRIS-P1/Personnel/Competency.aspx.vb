
Imports System.Data

Partial Class Personnel_Competency
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then


            ViewRegionalOffice()
            Accesibility()
            ReadOffice()
            ReadCompetency()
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

        Dim off As New Personnel

        Office.DataSource = off.BindOffice
        Office.DataTextField = "Description"
        Office.DataValueField = "OfficeCode"
        Office.DataBind()

    End Sub


    '<!------------- Redirect to Competency ---------------------> 
    Protected Sub btnManage_Click(sender As Object, e As EventArgs) Handles btnManage.Click
        MultiView1.ActiveViewIndex = 1

    End Sub

    '<!------------- Insert New to Competency ---------------------> 
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            Dim c As New Competency

            Dim guids As String = Guid.NewGuid.ToString()

            c.Guid = guids
            c.Code = Me.Code.Text
            c.Competency = Me.Competency.Text
            c.Definition = Me.Definition.Text
            c.Office = Me.Office.SelectedValue.ToString
            c.CompetencyType = ""
            c.Basic = Basic.Text
            c.Intermediate = Intermediate.Text
            c.Advance = Advance.Text
            c.Superior = Superior.Text
            c.CreatedBy = User.Identity.Name.ToString
            c.CreatedDate = Now
            c.RegionalOffice = RegionalOffice.ToString
            c.UpdatedBy = User.Identity.Name.ToString

            Dim cr As New CompetencyRepositories
            cr.InsertCompetency(c)

            ClearText()
            ReadCompetency()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved new competency in the database."
            MultiView1.ActiveViewIndex = 0


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessage.Text = "<i class='fa fa-close'></i> " + ex.ToString + "."
            MultiView1.ActiveViewIndex = 1
        End Try

    End Sub


    Sub ClearText()

        Me.Code.Text = String.Empty
        Me.Competency.Text = String.Empty
        Me.Definition.Text = String.Empty
        Basic.Text = String.Empty
        Intermediate.Text = String.Empty
        Advance.Text = String.Empty
        Superior.Text = String.Empty

    End Sub

    Sub ReadCompetency()

        Dim r As New CompetencyRepositories

        GvCompetency.DataSource = r.ReadCompetency(ddlRegionalOffice.SelectedValue.ToString, Trim(txtSearch.Text))
        GvCompetency.DataBind()


    End Sub
    '<!------------- Insert New to Competency ---------------------> 
    Protected Sub ddlRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRegionalOffice.SelectedIndexChanged
        RegionalBind()
    End Sub

    Sub RegionalBind()
        ReadCompetency()
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        MultiView1.ActiveViewIndex = 0
    End Sub


    Protected Sub GvCompetency_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GvCompetency.SelectedIndexChanged
        Response.Redirect("ViewCompetency.aspx?id=" + GvCompetency.SelectedValue.ToString)
    End Sub





End Class
