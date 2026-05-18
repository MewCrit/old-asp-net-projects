
Imports System.Data

Partial Class Personnel_Submitted
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Accesibility()
            ViewRegionalOffice()
            PDSVersions()
            ReadAccomplished()
            lblTotalization.Text = "Employee: <label class='badge bg-red'>" + Personnel.CountAllEmployees(ddlRegionalOffice.SelectedValue.ToString).ToString + "</label> / Submitted : <label class='badge bg-blue'>" + GVAccomplished.Rows.Count.ToString + "</label>"



        End If


    End Sub

    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString

    Protected Sub ddlRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRegionalOffice.SelectedIndexChanged

        ' lblTotalization.Text = "Employee: <label class='badge bg-red'>" + Personnel.CountAllEmployees(ddlRegionalOffice.SelectedValue.ToString).ToString + "</label> / Submitted : <label class='badge bg-blue'>" + GVAccomplished.Rows.Count.ToString + "</label>"
        ReadAccomplished()
        PDSVersions()

    End Sub


    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        If RegionalOffice = "CO" Then
            ddlRegionalOffice.Visible = True

        Else
            ddlRegionalOffice.Enabled = False
            ddlRegionalOffice.SelectedValue = RegionalOffice.ToString
        End If

        ddlRegionalOffice.SelectedValue = RegionalOffice.ToString

    End Sub

    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())
        If AccessLevel.Value = 1 Then
        Else
            Response.Redirect("NotFound.aspx")
        End If
    End Sub


    Sub PDSVersions()
        ddlVesion.DataSource = Personnel.PDSVersions
        ddlVesion.DataTextField = "PDSVersion"
        ddlVesion.DataValueField = "PDSVersion"
        ddlVesion.DataBind()
    End Sub


    Protected Sub ddlVesion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlVesion.SelectedIndexChanged
        ReadAccomplished()

    End Sub

    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ReadAccomplished()
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ReadAccomplished()
    End Sub

    Sub ReadAccomplished()

        GVAccomplished.DataSource = Personnel.DisplayAccomplishedPDS(ddlVesion.SelectedItem.Text, Trim(txtSearch.Text), ddlRegionalOffice.SelectedValue)
        GVAccomplished.DataBind()
        lblTotalization.Text = "Employee: <label class='badge bg-red'>" + Personnel.CountAllEmployees(ddlRegionalOffice.SelectedValue).ToString + "</label> / Submitted : <label class='badge bg-blue'>" + GVAccomplished.Rows.Count.ToString + "</label>"

    End Sub



    Protected Sub GVAccomplished_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVAccomplished.SelectedIndexChanged
        Response.Redirect("EmployeePDS.aspx?userID=" + GVAccomplished.SelectedValue.ToString)
    End Sub


    Protected Sub GVAccomplished_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVAccomplished.PageIndex = e.NewPageIndex
        ReadAccomplished()
    End Sub


End Class
