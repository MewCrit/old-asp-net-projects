
Imports System.Data

Partial Class Admin_UserProfile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Me.lblGid.Text = Request.QueryString("UserId").ToString

            ViewOffice()
            GetAppointments()
            ViewRegionalOffice()

            ReadModuleAccess()
            readModulesDropdown()
            readAccessDropdown()

            If ckLoeckedOut.Checked = False Then
                ckLoeckedOut.Checked = False
            Else
                ckLoeckedOut.Checked = True
            End If

            readAccessDropdown()
            lblDescription.Text = "<label style='color:blue; font-weight:bold;'>" + ddlAccessLevel.SelectedItem.Text + "</label> - " + UserProfile.GetRoleDescription(Trim(ddlAccessLevel.SelectedItem.Text))

            EditProfile()
        End If

        lblName.Text = UserProfile.GetUserName(Request.QueryString("UserId").ToString)
        Page.Header.Title = lblName.Text


    End Sub
    '<!------------- User Variables ---------------------> 
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    '<!------------- Bind Office ---------------------> 
    Sub ViewOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindOffice()

        ddlOffice1.DataTextField = "Description"
        ddlOffice1.DataValueField = "OfficeCode"
        ddlOffice1.DataSource = ds
        ddlOffice1.DataBind()

    End Sub
    '<!------------- Bind Regional Office ---------------------> 
    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()

        ddlRegionalOffice1.DataTextField = "Description"
        ddlRegionalOffice1.DataValueField = "Regional"
        ddlRegionalOffice1.DataSource = ds
        ddlRegionalOffice1.DataBind()


        If RegionalOffice = "CO" Then

        Else

            ddlRegionalOffice1.Enabled = False
            ddlRegionalOffice1.SelectedValue = RegionalOffice.ToString
        End If


    End Sub



    '<!------------- Bind Appointments ---------------------> 
    Sub GetAppointments()

        Dim g As New Personnel
        Dim ds As DataSet = g.BindAppointment()

        ddlAppointment1.DataTextField = "Appointment"
        ddlAppointment1.DataValueField = "Appointment"
        ddlAppointment1.DataSource = ds
        ddlAppointment1.DataBind()

    End Sub

    '<!------------- Select Access Level ---------------------> 
    Sub readAccessDropdown()

        ddlAccessLevel.DataSource = UserProfile.ReadAllAccessDropdown(Trim(ddlModuleRoles.SelectedItem.Text))
        ddlAccessLevel.DataTextField = "Role"
        ddlAccessLevel.DataValueField = "AccessLevel"
        ddlAccessLevel.DataBind()

    End Sub


    '<!------------- Select Modules ---------------------> 
    Sub readModulesDropdown()

        ddlModuleRoles.DataSource = UserProfile.ReadAllModulesDropdown
        ddlModuleRoles.DataTextField = "Application"
        ddlModuleRoles.DataBind()

    End Sub

    '<!------------- Reading Application Access Level per User ---------------------> 
    Sub ReadModuleAccess()

        GVModules.DataSource = UserProfile.ViewModuleAccess(lblGid.Text)
        GVModules.DataBind()

    End Sub

    '<!------------- Gets the information of the Access Level ---------------------> 
    Protected Sub ddlAccessLevel_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccessLevel.SelectedIndexChanged

        lblDescription.Text = "<label style='color:blue; font-weight:bold;'>" + ddlAccessLevel.SelectedItem.Text + "</label> - " + UserProfile.GetRoleDescription(Trim(ddlAccessLevel.SelectedItem.Text))
    End Sub


    '<!------------- Gets the information of the Modules ---------------------> 
    Protected Sub ddlModuleRoles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlModuleRoles.SelectedIndexChanged
        readAccessDropdown()
        lblDescription.Text = "<label style='color:blue; font-weight:bold;'>" + ddlAccessLevel.SelectedItem.Text + "</label> - " + UserProfile.GetRoleDescription(Trim(ddlAccessLevel.SelectedItem.Text))

    End Sub





    '<!------------- Reset Passwords back to default passwords ---------------------> 
    Protected Sub btnAutoReset_Click(sender As Object, e As EventArgs) Handles btnAutoReset.Click
        UserProfile.AutoResetPassword(lblGid.Text)
    End Sub


    '<!------------- Unlock or Lock a Users Access to HR ---------------------> 
    Protected Sub ckLoeckedOut_CheckedChanged(sender As Object, e As EventArgs) Handles ckLoeckedOut.CheckedChanged


        If ckLoeckedOut.Checked = False Then
            UserProfile.UserSwitchLock(lblGid.Text, 0)
            lblLockMessage.Text = "UnLocked"
            lblLockMessage.ForeColor = System.Drawing.Color.Green

        Else
            UserProfile.UserSwitchLock(lblGid.Text, 1)
            lblLockMessage.Text = "Locked"
            lblLockMessage.ForeColor = System.Drawing.Color.Red

        End If


    End Sub

    '<!------------- Edit Users ---------------------> 
    Sub EditProfile()
        Dim u As New UserProfile
        u = UserProfile.ReadUserLedger(lblGid.Text)
        txtIDNumber1.Text = u.EmployeeNumber.ToString
        ddlOffice1.SelectedValue = u.OfficeCode.ToString
        ddlRegionalOffice1.SelectedValue = u.RegionalOffice.ToString
        ddlRole1.SelectedValue = UserProfile.GetAccessLevel1(lblGid.Text)
        ddlAppointment1.SelectedValue = u.Appointment.ToString
        txtDateHired1.Text = u.DateHired.ToString.Replace(" 12:00:00 AM", "").Replace("01/01/1900", "")
        txtDateRegular1.Text = u.DateRegular.Replace(" 12:00:00 AM", "").Replace("01/01/1900", "")
        txtPosition1.Text = u.Position.ToString
        txtItemCode1.Text = u.ItemCode.ToString
        ddlSalaryGrade1.SelectedValue = u.SalaryGrade
        ckLoeckedOut.Checked = u.IsLockedOut
        Image2.ImageUrl = u.PhotoPath.ToString
        ckActive.Checked = u.Present
        txtActualSalary.Text = u.actualSalary
        If ckLoeckedOut.Checked = False Then
            lblLockMessage.Text = "UnLocked"
            lblLockMessage.ForeColor = System.Drawing.Color.Green


        Else
            lblLockMessage.Text = "Locked"
            lblLockMessage.ForeColor = System.Drawing.Color.Red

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



    '<!------------- Edit Users ---------------------> 
    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Try
            UserProfile.EditUsersLedger(lblGid.Text, txtIDNumber1.Text, ddlOffice1.SelectedValue, ddlRole1.SelectedValue, ddlRegionalOffice1.SelectedValue, ddlAppointment1.SelectedValue.ToString, txtDateHired1.Text, txtDateRegular1.Text, txtPosition1.Text, txtItemCode1.Text, ddlSalaryGrade1.SelectedValue, CType(txtActualSalary.Text, Decimal), ckActive.Checked)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved!"
            ReadModuleAccess()

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString

        End Try

    End Sub

    '<!------------- Saves a Users Module Access ---------------------> 
    Protected Sub btnSaveApp_Click(sender As Object, e As EventArgs) Handles btnSaveApp.Click

        UserProfile.AddUserAccess(lblGid.Text, ddlModuleRoles.SelectedItem.Text, ddlAccessLevel.SelectedValue)
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblModalMessage.ForeColor = Drawing.Color.DarkGreen
        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved User Access to " + ddlModuleRoles.SelectedItem.Text
        ReadModuleAccess()


    End Sub


End Class
