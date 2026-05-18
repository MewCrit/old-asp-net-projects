Imports System.Data

Partial Class Admin_Home
    Inherits System.Web.UI.Page

    '<!------------- On Page Load ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        Page.Header.Title = "User Management"
        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then


            ViewOffice()
            GetAppointments()
            ViewRegionalOffice()
            Repeater1.Visible = False


            ' Dec 23 2017
            If RegionalOffice = "CO" Then
                ddlFilterRegionalOffice.Visible = True

            Else
                ddlFilterRegionalOffice.Visible = False
                LoadUsers()
            End If



        End If

    End Sub


    '<!------------- User Variables ---------------------> 
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString



    '<!------------- Redirects to Add New User Form ---------------------> 
    Protected Sub btnAduUser_Click(sender As Object, e As EventArgs) Handles btnAduUser.Click
        MultiView1.ActiveViewIndex = 1
        txtActualSalary.Text = 0
    End Sub

    '<!------------- Search Employee ---------------------> 
    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadUsers()
    End Sub

    '<!------------- Search Employee on Button Click ---------------------> 
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadUsers()
    End Sub


    '<!------------- Change View to GridView---------------------> 
    Protected Sub btnGrid_Click(sender As Object, e As EventArgs) Handles btnGrid.Click
        GridView1.Visible = True
        Repeater1.Visible = False

    End Sub

    '<!------------- Change View to Portfolio---------------------> 
    Protected Sub btnPortfolio_Click(sender As Object, e As EventArgs) Handles btnPortfolio.Click
        Repeater1.Visible = True
        GridView1.Visible = False
    End Sub

    '<!-------------  Load Users per Regional Office ---------------------> 
    Protected Sub ddlFilterRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFilterRegionalOffice.SelectedIndexChanged
        LoadUsers()
    End Sub

    '<!------------- Loading Users in a GridView ---------------------> 
    Sub LoadUsers()

        If RegionalOffice = "CO" Then

            Repeater1.DataSource = UserProfile.ReadUsers(txtSearch.Text.Trim, ddlFilterRegionalOffice.SelectedValue.ToString)
            Repeater1.DataBind()
            GridView1.DataSource = UserProfile.ReadUsers(txtSearch.Text.Trim, ddlFilterRegionalOffice.SelectedValue.ToString)
            GridView1.DataBind()

        Else

            Repeater1.DataSource = UserProfile.ReadUsers(txtSearch.Text.Trim, RegionalOffice.ToString)
            Repeater1.DataBind()
            GridView1.DataSource = UserProfile.ReadUsers(txtSearch.Text.Trim, RegionalOffice.ToString)
            GridView1.DataBind()

        End If

    End Sub


    '<!------------- Bind Office ---------------------> 
    Sub ViewOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindOffice()
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()


    End Sub

    '<!------------- Bind Regional Office ---------------------> 
    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        ddlFilterRegionalOffice.DataTextField = "Description"
        ddlFilterRegionalOffice.DataValueField = "Regional"
        ddlFilterRegionalOffice.DataSource = ds
        ddlFilterRegionalOffice.DataBind()


        If RegionalOffice = "CO" Then
            ddlFilterRegionalOffice.Visible = True

        Else
            ddlRegionalOffice.Enabled = False
            ddlRegionalOffice.SelectedValue = RegionalOffice.ToString
            ddlFilterRegionalOffice.Visible = False
        End If


    End Sub

    '<!------------- Bind Appointments ---------------------> 
    Sub GetAppointments()

        Dim g As New Personnel
        Dim ds As DataSet = g.BindAppointment()
        ddlAppointmentStatus.DataTextField = "Appointment"
        ddlAppointmentStatus.DataValueField = "Appointment"
        ddlAppointmentStatus.DataSource = ds
        ddlAppointmentStatus.DataBind()

    End Sub





    '<!------------- Search Employee on Button Click ---------------------> 
    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(8).Text = "True" Then
                e.Row.Cells(8).Text = "<span class='badge bg-green'>Active</span>   "
            Else
                e.Row.Cells(8).Text = "<span class='badge bg-red'>Disabled</span>   "
            End If

        End If
    End Sub


    '<!------------- Employee Paging ---------------------> 
    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GridView1.PageIndex = e.NewPageIndex
        LoadUsers()
    End Sub

    '<!------------- Employee Gridview Row Command (*Not Used) ---------------------> 
    Protected Sub GridView1_RowCommand(sender As Object, e As GridViewCommandEventArgs)

    End Sub


    '<!------------- Employee Gridview Select to redirect to edit user page ---------------------> 
    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

        Response.Redirect("UserProfile.aspx?UserId=" + GridView1.SelectedValue.ToString)

        MultiView1.ActiveViewIndex = 2



    End Sub


    '<!------------- Add New Employee ---------------------> 
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim newUser As MembershipUser = Membership.GetUser(txtUserName.Text)
        Dim newUserId As Guid = Guid.NewGuid

        ' Application ID
        Dim apps As New UserProfile
        Dim g As String = apps.AppID.ToString

        UserProfile.InsertUsers(g, newUserId.ToString, txtUserName.Text, txtUserName.Text.ToLower, ddlRole.SelectedValue)
        UserProfile.InsertMembership(g, newUserId.ToString, txtPassword.Text, 0, txtPassword.Text, txtEmail.Text, txtEmail.Text.ToLower, Now)
        UserProfile.InsertUsersLedger(newUserId.ToString, txtUserName.Text, txtEmail.Text, ddlOffice.SelectedValue, ddlAppointmentStatus.SelectedItem.Text, txtIdNo.Text, txtDateHired.Text, txtDateRegular.Text, txtPlantilla.Text, txtItemCode.Text, CInt(ddlSalaryGrade.SelectedItem.Text), txtActualSalary.Text, ddlRegionalOffice.SelectedValue.ToString)
        UserProfile.InsertUsersPhotoDefault(newUserId.ToString)
        LoadUsers()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblModalMessage.ForeColor = Drawing.Color.DarkGreen
        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: New User to the Database.."

    End Sub



    '<!------------- Access Level Color Code ---------------------> 
    Protected Sub GVModules_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(1).Text = 0 Then
                e.Row.Cells(1).Text = "<span class='badge bg-green'>Viewer</span>"
            ElseIf e.Row.Cells(1).Text = 1 Then
                e.Row.Cells(1).Text = "<span class='badge bg-blue'>User</span>"
            ElseIf e.Row.Cells(1).Text = 2 Then
                e.Row.Cells(1).Text = "<span class='badge bg-red'>Admin</span>"
            ElseIf e.Row.Cells(1).Text = 110 Then
                e.Row.Cells(1).Text = "<span class='badge bg-violet'>Super Admin</span>"
            End If

        End If

    End Sub




    '<!------------- Remove a Users Module Access ---------------------> 
    Protected Sub GVModules_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            UserProfile.DeleteModuleAccess(CType(e.CommandArgument, Integer))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: New User to the Database.."

        End If

    End Sub











    '<!------------- User Portfolio View ---------------------> 
    Protected Sub Repeater1_ItemDataBound(sender As Object, e As RepeaterItemEventArgs)

        If e.Item.ItemType = ListItemType.Item Then

            Dim lblPresent As Label = CType(e.Item.FindControl("lblPresent"), Label)

            If lblPresent.Text = "True" Then
                lblPresent.Text = "<span class='badge bg-green'>Active</span>"
            Else

                lblPresent.Text = "<span class='badge bg-red'>Inactive</span>"
            End If

        End If

        If e.Item.ItemType = ListItemType.AlternatingItem Then


            Dim lblPresent As Label = CType(e.Item.FindControl("lblPresent"), Label)

            If lblPresent.Text = "True" Then
                lblPresent.Text = "<span class='badge bg-green'>Active</span>"
            Else

                lblPresent.Text = "<span class='badge bg-red'>Inactive</span>"
            End If

        End If

    End Sub

    '<!------------- Curtail (*Not Used) ---------------------> 
    Protected Function CutText(text As Object, length As Integer) As String
        If DBNull.Value = text OrElse text Is Nothing Then
            Return ""
        End If
        Dim txt As String = text.ToString()
        If txt.Length <= length Then
            Return txt
        End If
        Return txt.Substring(0, length)
    End Function



    '<!------------- Select an Employee i Portfolio View ---------------------> 
    Protected Sub Repeater1_ItemCommand(source As Object, e As RepeaterCommandEventArgs) Handles Repeater1.ItemCommand


        If e.CommandName = "ViewProfile" Then

            Response.Redirect("UserProfile.aspx?UserId=" + e.CommandArgument.ToString)
            'Me.lblGid.Text = e.CommandArgument.ToString

            'lblName.Text = CType(e.Item.FindControl("lblUsers"), Label).Text

            'ReadModuleAccess()
            'readModulesDropdown()
            'readAccessDropdown()

            'readAccessDropdown()
            'lblDescription.Text = "<label style='color:blue; font-weight:bold;'>" + ddlAccessLevel.SelectedItem.Text + "</label> - " + UserProfile.GetRoleDescription(Trim(ddlAccessLevel.SelectedItem.Text))

            'EditProfile()


        End If


    End Sub






End Class
