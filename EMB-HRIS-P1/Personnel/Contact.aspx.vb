Imports System.Data
Imports System.IO
Imports System.Threading.Tasks




Partial Class Personnel_Contact
    Inherits System.Web.UI.Page


    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then
            ReadContact()
            Readappoitnments()
            ReadOffice()
            ApplicationAccess()


        End If


    End Sub

    '<!------------- User Variables ---------------------> 
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString
    Dim MyOffice As String = UserProfile.GetOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    '<!------------- Application Acess only to admins ---------------------> 
    Sub ApplicationAccess()

        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())

        If AccessLevel.Value = 1 Then

        ElseIf AccessLevel.Value = 0 Then
            Response.Redirect("NotFound.aspx")

        End If

    End Sub


    '<!------------- Reading Contacts ---------------------> 
    Sub ReadContact()

        GVEmployeeContact.DataSource = Personnel.GetEmployeeContact(txtSearch.Text.Trim, ddlAppointment.SelectedValue, ddlOffice.SelectedValue, RegionalOffice)
        GVEmployeeContact.DataBind()


    End Sub

    '<!------------- Unused dropdown ---------------------> 
    Protected Sub GVEmployeeContact_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEmployeeContact.SelectedIndexChanged

    End Sub

    '<!------------- Search ---------------------> 
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ReadContact()
    End Sub

    '<!------------- Search box ---------------------> 
    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ReadContact()
    End Sub

    '<!------------- Appointment Color Code ---------------------> 
    Protected Sub GVEmployeeContact_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(5).Text = "Regular" Then
                e.Row.Cells(5).Text = "<label class='badge bg-blue'>&nbsp;REGULAR&nbsp;</label>"
            ElseIf e.Row.Cells(5).Text = "Consultant" Then
                e.Row.Cells(5).Text = "<label class='badge bg-red'>&nbsp;CONSULTANT&nbsp;</label>"
            ElseIf e.Row.Cells(5).Text = "Contractual" Then
                e.Row.Cells(5).Text = "<label class='badge bg-green'>&nbsp;CONTRACTUAL&nbsp;</label>"
            Else
                e.Row.Cells(5).Text = "<label class='badge bg-yellow'>&nbsp;OTHER&nbsp;</label>"
            End If

        End If


    End Sub


    '<!------------- Read Appointment dropdown ---------------------> 
    Sub Readappoitnments()

        Dim r As New Personnel
        Dim ds As DataSet = r.BindAppointment
        ddlAppointment.DataTextField = "Appointment"
        ddlAppointment.DataValueField = "Appointment"
        ddlAppointment.DataSource = ds
        ddlAppointment.DataBind()


    End Sub

    '<!------------- Read Office dropdown ---------------------> 
    Sub ReadOffice()

        Dim r As New Personnel
        Dim ds As DataSet = r.BindOffice
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()


    End Sub


    '<!------------- Dropdown filtering ---------------------> 
    Protected Sub ddlOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlOffice.SelectedIndexChanged
        ReadContact()
    End Sub

    '<!------------- Dropdown filtering ---------------------> 
    Protected Sub ddlAppointment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAppointment.SelectedIndexChanged
        ReadContact()
    End Sub


    '<!------------- Email Modal ---------------------> 
    Protected Sub btnBulkMessage_Click(sender As Object, e As EventArgs) Handles btnBulkMessage.Click
        Panel1.Visible = True
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)

    End Sub


    '<!------------- Email Modal ---------------------> 
    Protected Sub btnMessage_Click(sender As Object, e As EventArgs) Handles btnMessage.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)

    End Sub


    '<!------------- Email Template ---------------------> 
    Private Function htmlTemplate(ByVal userName As String, ByVal title As String, ByVal description As String, name As String, section As String) As String
        Dim body As String = String.Empty
        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/Personnel/emails.html"))
        body = reader.ReadToEnd
        body = body.Replace("{UserName}", userName)
        body = body.Replace("{Title}", title)
        body = body.Replace("{Description}", description)
        body = body.Replace("{Name}", name)
        body = body.Replace("{Section}", section)
        Return body
    End Function


    '<!------------- Send Email on selected recipient ---------------------> 
    Protected Sub btnEmail_Click(sender As Object, e As EventArgs) Handles btnEmail.Click

        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(1) {New DataColumn("FullName", GetType(String)), New DataColumn("Email", GetType(String))})


        For Each row As GridViewRow In GVEmployeeContact.Rows

            If DirectCast(row.FindControl("chkSelect"), CheckBox).Checked Then
                dt.Rows.Add(row.Cells(1).Text, TryCast(row.FindControl("lnkEmail"), HyperLink).Text)
            End If

        Next

        Dim user As String = HttpContext.Current.User.Identity.Name.ToString

        Parallel.ForEach(dt.AsEnumerable(),
                Function(row)



                    Dim body As String = Me.htmlTemplate(row("FullName").ToString(),
                                        txtSubject.Text,
                                        txtDescription.Text,
                                        user.ToString, MyOffice.ToString)

                    Return SendEmail.SendEmail(row("Email").ToString(), txtSubject.Text, body)
                End Function)

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal3();", True)
        lblModalMessage.ForeColor = Drawing.Color.DarkGreen
        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Sent"
    End Sub


    '<!------------- Bulk Email ---------------------> 
    Protected Sub btnMail_Click(sender As Object, e As EventArgs) Handles btnMail.Click
        Dim dt As DataTable = Personnel.BulkMessageEmail
        ''Dim dt As New DataTable()
        ''dt.Columns.AddRange(New DataColumn(1) {New DataColumn("FullName", GetType(String)), New DataColumn("Email", GetType(String))})

        'Parallel.ForEach(dt.AsEnumerable(),
        '        Function(row)
        '            Return SendEmail.SendEmail(row("Email").ToString(), txtSubject.Text, txtDescription.Text)
        '        End Function)


        ''Dim dts As New DataTable
        ''dts.Columns.Add("FullName", GetType(String))
        ''dts.Columns.Add("Email", GetType(String))
        ''dts.Rows.Add("James Bondoc", "ciel259@gmail.com")
        ''dts.Rows.Add("Ritz Cute", "ritzu.cute@gmail.com")
        ''dts.Rows.Add("Mr. Planning Tool", "planningtool.sender@gmail.com")
        Dim user As String = HttpContext.Current.User.Identity.Name.ToString


        For Each row As DataRow In dt.Rows

            Dim body As String = Me.htmlTemplate(row("FullName").ToString, txtSubject.Text, txtDescription.Text, user.ToString, MyOffice.ToString)
            SendEmail.SendEmail(row("Email").ToString, txtSubject.Text, body)

        Next

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal3();", True)
        lblModalMessage.ForeColor = Drawing.Color.DarkGreen
        lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Sent"

    End Sub


    '<!------------- Modal ---------------------> 
    Protected Sub btnMessaging_Click(sender As Object, e As EventArgs) Handles btnMessaging.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)

    End Sub

End Class
