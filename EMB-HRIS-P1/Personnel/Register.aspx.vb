
Imports System.Data
Imports System.IO
Imports System.Security.Cryptography
Imports System.Web.Security

Partial Class Personnel_Register
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            'ViewOffice()
            'GetAppointments()
        End If

        'AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        'If AccessLevel.Value = 1 Then

        'Else
        '    Response.Redirect("~/Personnel/PDS.aspx?userID=" + UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString()))

        'End If
    End Sub



    'Sub ViewOffice()

    '    Dim ro As New Personnel
    '    Dim ds As DataSet = ro.BindOffice()
    '    ddlOffice.DataTextField = "Description"
    '    ddlOffice.DataValueField = "OfficeCode"
    '    ddlOffice.DataSource = ds
    '    ddlOffice.DataBind()



    'End Sub

    'Sub GetAppointments()

    '    Dim g As New Personnel
    '    Dim ds As DataSet = g.BindAppointment()
    '    ddlAppointmentStatus.DataTextField = "Appointment"
    '    ddlAppointmentStatus.DataValueField = "Appointment"
    '    ddlAppointmentStatus.DataSource = ds
    '    ddlAppointmentStatus.DataBind()

    'End Sub


    'Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click



    '    Dim newUser As MembershipUser = Membership.GetUser(txtUserName.Text)
    '    Dim newUserId As Guid = Guid.NewGuid

    '    UserProfile.InsertUsers("be72266b-842f-40c7-bb16-e941af573ee1", newUserId.ToString, txtUserName.Text, txtUserName.Text.ToLower, ddlRole.SelectedValue)
    '    UserProfile.InsertMembership("be72266b-842f-40c7-bb16-e941af573ee1", newUserId.ToString, UserProfile.Encrypt(txtPassword.Text), "1", UserProfile.Encrypt(txtPassword.Text), txtEmail.Text, txtEmail.Text.ToLower, Now)
    '    UserProfile.InsertUsersLedger(newUserId.ToString, txtUserName.Text, txtEmail.Text, ddlOffice.SelectedValue, ddlAppointmentStatus.SelectedItem.Text, txtIdNo.Text, txtDateHired.Text)
    '    UserProfile.InsertUsersPhotoDefault(newUserId.ToString)
    '    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    '    lblModalMessage.ForeColor = Drawing.Color.DarkGreen
    '    lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved: New User to the Database.."



    'End Sub




End Class
