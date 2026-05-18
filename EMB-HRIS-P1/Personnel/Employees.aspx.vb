Imports System.Data

Partial Class Personnel_Employees
    Inherits System.Web.UI.Page



    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Accesibility()

        If Not Page.IsPostBack Then

            RetrieveOffice()
            RetrieveAppointment()
            RetrieveEmployees()

        End If

        lblCountEmployee.Text = "Number of Active Employees :    &nbsp;&nbsp;&nbsp; <label style='color:red'>" + Personnel.CountEmployee(RegionalOffice.ToString).ToString + "</label>"
        lblAllEmployee.Text = "Number of Employees :    &nbsp;&nbsp;&nbsp; <label style='color:red'>" + Personnel.CountAllEmployee(RegionalOffice.ToString).ToString + "</label>"

    End Sub
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        If AccessLevel.Value = 1 Then

        Else
            Response.Redirect("NotFound.aspx")
        End If

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        RetrieveEmployees()
        lblSearchResult.Text = "<i class='fa fa-search'></i> Search Result: <label style='color:red;'>" + GVEmployee.Rows.Count.ToString + "</label>"

    End Sub

    Sub RetrieveEmployees()

        Dim r As New Personnel
        Dim ds As DataSet = r.DisplayEmployee(txtSearch.Text, RegionalOffice)
        GVEmployee.DataSource = ds
        GVEmployee.DataBind()

    End Sub


    Sub RetrieveOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindOffice()
        ddloffice.DataTextField = "Description"
        ddloffice.DataValueField = "OfficeCode"
        ddloffice.DataSource = ds
        ddloffice.DataBind()

    End Sub

    Sub RetrieveAppointment()

        Dim ap As New Personnel
        Dim ds As DataSet = ap.BindAppointment()
        ddlAppointment.DataTextField = "Appointment"
        ddlAppointment.DataValueField = "Appointment"
        ddlAppointment.DataSource = ds
        ddlAppointment.DataBind()

    End Sub




    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        RetrieveEmployees()
        lblSearchResult.Text = "<i class='fa fa-search'></i> Search Result: <label style='color:red;'>" + GVEmployee.Rows.Count.ToString + "</label>"

    End Sub


    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        RetrieveEmployees()
        lblSearchResult.Text = "<i class='fa fa-search'></i> Search Result: <label style='color:red;'>" + GVEmployee.Rows.Count.ToString + "</label>"

    End Sub

    Protected Sub GVEmployee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEmployee.SelectedIndexChanged
        Response.Redirect("EmployeePDS.aspx?userID=" + GVEmployee.SelectedValue.ToString)
    End Sub

    Protected Sub GVEmployee_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lblpresent As Label = CType(e.Row.FindControl("lblpresent"), Label)

            If lblpresent.Text = "True" Then
                lblpresent.Text = "<label class='badge bg-green'>&nbsp;ACTIVE&nbsp;</label>"
            Else
                lblpresent.Text = "<label class='badge bg-red'>&nbsp;INACTIVE&nbsp;</label>"
            End If

        End If

    End Sub


    Protected Sub GVEmployee_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        GVEmployee.PageIndex = e.NewPageIndex
        RetrieveEmployees()

    End Sub





    Protected Sub GVEmployee_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Profile" Then
            Response.Redirect("Profile.aspx?userID=" + e.CommandArgument.ToString)
        End If

    End Sub



End Class
