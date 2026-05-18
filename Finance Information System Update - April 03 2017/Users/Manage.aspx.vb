
Partial Class Users_Manage
    Inherits System.Web.UI.Page



    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") Is Nothing Then
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If

        Me.LoadProfile()
        'If lblOffice.Text = "SISMS" Then
        '    lblOffice.Text = "Statistics Information System Management Services"
        'ElseIf lblOffice.Text = "PPPDD" Then
        '    lblOffice.Text = "Policy, Planning and Program Development Division"
        'ElseIf lblOffice.Text = "CCD" Then
        '    lblOffice.Text = "Climate Change Adaptation and Mitigation"
        'ElseIf lblOffice.Text = "PAB" Then
        '    lblOffice.Text = "Pollution Adjudication Board"
        'ElseIf lblOffice.Text = "EIAMD" Then
        '    lblOffice.Text = "Environmental Impact Assessment"
        'ElseIf lblOffice.Text = "SWMD" Then
        '    lblOffice.Text = "Solid Waste Management Division"
        'ElseIf lblOffice.Text = "EEID" Then
        '    lblOffice.Text = "Environmental Education and Information Divison"
        'ElseIf lblOffice.Text = "AFD" Then
        '    lblOffice.Text = "Admin and Finance Management Division"
        'ElseIf lblOffice.Text = "OD" Then
        '    lblOffice.Text = "Office of the Director"
        'ElseIf lblOffice.Text = "OAD" Then
        '    lblOffice.Text = "Office of the Assistant Director"
        'ElseIf lblOffice.Text = "EQD" Then
        '    lblOffice.Text = "Environment Quality Division"
        'ElseIf lblOffice.Text = "WQMS" Then
        '    lblOffice.Text = "Water Quality Management Section"
        'ElseIf lblOffice.Text = "AQMS" Then
        '    lblOffice.Text = "Air Quality Management Section"
        'ElseIf lblOffice.Text = "CMS" Then
        '    lblOffice.Text = "Chemical Management Section"
        'ElseIf lblOffice.Text = "HWMS" Then
        '    lblOffice.Text = "Hazardous Waste Management Section"
        'ElseIf lblOffice.Text = "ECAC" Then
        '    lblOffice.Text = "Environmental Compliance Assistance Center "
        'ElseIf lblOffice.Text = "RDD" Then
        '    lblOffice.Text = "Environmental Research and Laboratory Services Division"
        'ElseIf lblOffice.Text = "PEPP" Then
        '    lblOffice.Text = "Philippine Environment Partnership Program and Ecowatch"
        'ElseIf lblOffice.Text = "MBO" Then
        '    lblOffice.Text = "Manila Bay Office"
        'ElseIf lblOffice.Text = "LD" Then
        '    lblOffice.Text = "Legal Division"
        'ElseIf lblOffice.Text = "MBO" Then
        '    lblOffice.Text = "Manila Bay Office"
        'ElseIf lblOffice.Text = "AFD-Cashier" Then
        '    lblOffice.Text = "AFD-Cashier"
        'ElseIf lblOffice.Text = "AFD-Budget" Then
        '    lblOffice.Text = "AFD-Budget"
        'ElseIf lblOffice.Text = "AFD-Accounting" Then
        '    lblOffice.Text = "AFD-Accounting"
        'ElseIf lblOffice.Text = "AFD-Records" Then
        '    lblOffice.Text = "AFD-Records"
        'ElseIf lblOffice.Text = "AFD-Personnel" Then
        '    lblOffice.Text = "AFD-Personnel"
        'ElseIf lblOffice.Text = "AFD-Property" Then
        '    lblOffice.Text = "AFD-Property"
        'ElseIf lblOffice.Text = "R01" Then
        '    lblOffice.Text = "EMB Region 1"
        'ElseIf lblOffice.Text = "R02" Then
        '    lblOffice.Text = "EMB Region 2"
        'ElseIf lblOffice.Text = "R03" Then
        '    lblOffice.Text = "EMB Region 3"
        'ElseIf lblOffice.Text = "R4A" Then
        '    lblOffice.Text = "EMB Region 4A"
        'ElseIf lblOffice.Text = "R4B" Then
        '    lblOffice.Text = "EMB Region 4B"
        'ElseIf lblOffice.Text = "R05" Then
        '    lblOffice.Text = "EMB Region 5"
        'ElseIf lblOffice.Text = "R06" Then
        '    lblOffice.Text = "EMB Region 6"
        'ElseIf lblOffice.Text = "R07" Then
        '    lblOffice.Text = "EMB Region 7"
        'ElseIf lblOffice.Text = "R08" Then
        '    lblOffice.Text = "EMB Region 8"
        'ElseIf lblOffice.Text = "R09" Then
        '    lblOffice.Text = "EMB Region 9"
        'ElseIf lblOffice.Text = "R10" Then
        '    lblOffice.Text = "EMB Region 10"
        'ElseIf lblOffice.Text = "R11" Then
        '    lblOffice.Text = "EMB Region 11"
        'ElseIf lblOffice.Text = "R12" Then
        '    lblOffice.Text = "EMB Region 12"
        'ElseIf lblOffice.Text = "R13" Then
        '    lblOffice.Text = "EMB Region 13"
        'ElseIf lblOffice.Text = "NCR" Then
        '    lblOffice.Text = "EMB National Capital Region"
        'ElseIf lblOffice.Text = "CAR" Then
        '    lblOffice.Text = "EMB Cordillera Administrative Region"
        'ElseIf lblOffice.Text = "NIR" Then
        '    lblOffice.Text = "EMB Negros Island Region"

        'End If

    End Sub


    Sub LoadProfile()

        If Not Page.IsPostBack Then

            Dim up As New SeperateLogin
            up = SeperateLogin.UserEmployeeProfile(Session("Name").ToString)
            lblName.Text = up.Name
            lblId.Text = up.EmployeeID
            lblOffice.Text = up.department
            lblEmail.Text = up.Email.ToString
            txtEmail.Text = up.Email.ToString
            txtMobile.Text = up.Mobile.ToString
            lblMobile.Text = up.Mobile.ToString
            Page.Header.Title = up.Name
        End If

    End Sub


    Protected Sub btnSave1_Click(sender As Object, e As EventArgs) Handles btnSave1.Click

        'Try

        '    Logins.ManageContact(lblId.Text.Trim, txtEmail.Text, txtMobile.Text)

        '    Dim sb As New StringBuilder
        '    sb.Append(" <div class='alert alert-success alert-dismissable'>")
        '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        '    sb.Append(" <h4> <i class='icon fa fa-check'></i> Alert!</h4>")
        '    sb.Append(" Successfully Updated Notification.")
        '    sb.Append(" </div>")

        '    Literal1.Text = sb.ToString
        'Catch ex As Exception
        '    Dim sb As New StringBuilder
        '    sb.Append(" <div class='alert alert-danger alert-dismissable'>")
        '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        '    sb.Append(" <h4> <i class='icon fa fa-close'></i> Alert!</h4>")
        '    sb.Append(" " + ex.Message.ToString + "")
        '    sb.Append(" </div>")

        '    Literal1.Text = sb.ToString
        ' End Try
        LoadProfile()
    End Sub

    Protected Sub btnMembers_Click(sender As Object, e As EventArgs) Handles btnMembers.Click
        Response.Redirect("Members.aspx")
    End Sub
End Class
