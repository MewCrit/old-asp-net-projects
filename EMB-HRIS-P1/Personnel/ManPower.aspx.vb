Imports System.Data
Imports System.IO

Partial Class Admin_ManPower
    Inherits System.Web.UI.Page

    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then

            ApplicationAccess()
            ViewRegionalOffice()

            CountAppointies()
            ReadTables()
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


    '<!------------- Bind Data ---------------------> 
    Sub RegionalBinds()

        ReadTables()
        CountAppointies()
    End Sub


    '<!------------- Count Appointments Card Box ---------------------> 
    Sub CountAppointies()

        lblCountRegular.Text = Dashboard.CountAppointy(lblRegular.Text, ddlRegionalOffice.SelectedValue.ToString)
        lblCountContract.Text = Dashboard.CountAppointy(lblContractual.Text, ddlRegionalOffice.SelectedValue.ToString)
        lblCountCasual.Text = Dashboard.CountAppointy(lblCasual.Text, ddlRegionalOffice.SelectedValue.ToString)
        ' lblCountConsultant.Text = Dashboard.CountAppointy(lblConsultant.Text)
        lblCountConsultant.Text = Dashboard.CountAppointy(lblConsultant.Text, ddlRegionalOffice.SelectedValue.ToString)


    End Sub

    '<!------------- Read Man Power ---------------------> 
    Sub ReadTables()

        Dim rt As New Dashboard
        Dim ds As DataSet = rt.MainTable(ddlRegionalOffice.SelectedValue)
        Me.GridView1.DataSource = ds
        Me.GridView1.DataBind()

    End Sub

    '<!------------- Color Code Users --------------------->  
    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If String.IsNullOrEmpty(e.Row.Cells(8).Text) Or e.Row.Cells(8).Text = "&nbsp;" Then
                e.Row.Cells(8).Text = "0"

            End If

        End If

    End Sub













    '<!------------- Modal Filter for Appointments ---------------------> 
    Sub UserFilteringModal(title As String, color As String)

        lblAppotinmentTitle.Text = title.ToString

        GvUsers.DataSource = Dashboard.FilterUsers(title, ddlRegionalOffice.SelectedValue.ToString)
        GvUsers.DataBind()

        nothead.Attributes.Add("class", "modal-header " + color + "")
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
    End Sub

    '<!------------- Modal Popup ---------------------> 
    Protected Sub lblRegular_Click(sender As Object, e As EventArgs) Handles lblRegular.Click
        UserFilteringModal("Regular", "bg-blue")
    End Sub
    Protected Sub lblContractual_Click(sender As Object, e As EventArgs) Handles lblContractual.Click
        UserFilteringModal("Contractual", "bg-green")
    End Sub
    Protected Sub lblConsultant_Click(sender As Object, e As EventArgs) Handles lblConsultant.Click
        UserFilteringModal("Consultant", "bg-red")
    End Sub
    Protected Sub lblCasual_Click(sender As Object, e As EventArgs) Handles lblCasual.Click
        UserFilteringModal("Casual", "bg-yellow")
    End Sub


    '<!------------- Select Office ---------------------> 
    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        lblUserFilterOffice.Text = GridView1.SelectedRow.Cells(1).Text
        GVUsersOffice.DataSource = Dashboard.FilterUsersOffice(GridView1.SelectedRow.Cells(1).Text, ddlRegionalOffice.SelectedValue.ToString)
        GVUsersOffice.DataBind()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)

    End Sub

    '<!------------- Color Code for Appointment ---------------------> 
    Protected Sub GVUsersOffice_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim r As String = e.Row.Cells(3).Text

            Select Case r.ToLower()
                Case "regular"
                    e.Row.Cells(3).Text = "<span class='badge bg-blue'>Regular</span>"
                Case "contractual"
                    e.Row.Cells(3).Text = "<span class='badge bg-green'>Contractual</span>"
                Case "consultant"
                    e.Row.Cells(3).Text = "<span class='badge bg-red'>Consultant</span>"
                Case "casual"
                    e.Row.Cells(3).Text = "<span class='badge bg-yellow'>Casual</span>"
                Case Else

            End Select

        End If

    End Sub

End Class
