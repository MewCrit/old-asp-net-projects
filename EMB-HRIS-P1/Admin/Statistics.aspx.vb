
Imports System.Data

Partial Class Admin_Statistics
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            ApplicationAccess()
            ViewRegionalOffice()
            RegionalBinds()
        End If

    End Sub

    '<!------------- User Variables ---------------------> 
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    '<!------------- Application Access ---------------------> 
    Sub ApplicationAccess()

        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())

        If AccessLevel.Value = 1 Then
        ElseIf AccessLevel.Value = 0 Then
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

    '<!------------- Regional Office Filtering ---------------------> 
    Protected Sub ddlRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRegionalOffice.SelectedIndexChanged
        RegionalBinds()
    End Sub

    '<!------------- Regional Binding ---------------------> 
    Sub RegionalBinds()
        GetKeyPersonnel()
        GetDetailedPersonnel()
        GetSubKeyPersonnel()
        GetRetiredPersonnel()
        GetResingedPersonnel()
    End Sub


    '<!------------- Retrieve Key Personnels ---------------------> 
    Sub GetKeyPersonnel()

        GvKeyPersonnels.DataSource = Dashboard.GetUserTags("KeyPersonnel", ddlRegionalOffice.SelectedValue.ToString)
        GvKeyPersonnels.DataBind()
        lblkey.Text = GvKeyPersonnels.Rows.Count.ToString
    End Sub


    '<!------------- Retrieve Sub Key Personnels ---------------------> 
    Sub GetSubKeyPersonnel()

        GVSubKey.DataSource = Dashboard.GetUserTags("SubKeyPersonnel", ddlRegionalOffice.SelectedValue.ToString)
        GVSubKey.DataBind()
        lblkeySub.Text = GVSubKey.Rows.Count.ToString
    End Sub

    '<!------------- Retrieve Detailed Personnels ---------------------> 
    Sub GetDetailedPersonnel()

        GvDetailed.DataSource = Dashboard.GetUserTags("Detailed", ddlRegionalOffice.SelectedValue.ToString)
        GvDetailed.DataBind()
        lbldetailed.Text = GvDetailed.Rows.Count.ToString

    End Sub



    '<!------------- Retrieve Retired Personnels ---------------------> 
    Sub GetRetiredPersonnel()

        GVRetired.DataSource = Dashboard.GetUserTags("Retired", ddlRegionalOffice.SelectedValue.ToString)
        GVRetired.DataBind()
        lblRetired.Text = GVRetired.Rows.Count.ToString

    End Sub


    '<!------------- Retrieve Resigned Personnels ---------------------> 
    Sub GetResingedPersonnel()

        GVResigned.DataSource = Dashboard.GetUserTags("Resigned", ddlRegionalOffice.SelectedValue.ToString)
        GVResigned.DataBind()
        lblResigned.Text = GVResigned.Rows.Count.ToString

    End Sub

End Class
