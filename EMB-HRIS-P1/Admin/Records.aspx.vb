Imports System.Data
Imports System.IO

Partial Class Personnel_Records
    Inherits System.Web.UI.Page


    '<!------------- On Page Load ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then


            LoadOffice()
            ReadOffice()
            ApplicationAccess()

        End If
        lblCountOffice.Text = "Number of Offices: <label style='color:red'>" + GVOffice.Rows.Count.ToString + "</label>"



    End Sub


    '<!------------- Application Access ---------------------> 
    Sub ApplicationAccess()

        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())
        If AccessLevel.Value = 1 Then

        ElseIf AccessLevel.Value = 0 Then
            Response.Redirect("NotFound.aspx")

        End If

    End Sub


    '<!------------- Office View ---------------------> 
    Protected Sub btnOffice_Click(sender As Object, e As EventArgs) Handles btnOffice.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    '<!------------- Appointment View ---------------------> 
    Protected Sub btnAppointment_Click(sender As Object, e As EventArgs) Handles btnAppointment.Click
        MultiView1.ActiveViewIndex = 2
        ReadAppointment()
        lblCountAppointment.Text = "Number of Employee Appointment Status: <label style='color:red'>" + GVAppointment.Rows.Count.ToString + "</label>"


    End Sub

    '<!------------- PDS View ---------------------> 
    Protected Sub btnPDSVerions_Click(sender As Object, e As EventArgs) Handles btnPDSVerions.Click
        MultiView1.ActiveViewIndex = 3
        ReadVersions()
        lblPDSCount.Text = "Number of PDS Version: <label style='color:red'>" + GVPDSVersion.Rows.Count.ToString + "</label>"

    End Sub



    '<!------------- Bind Drop View ---------------------> 
    Sub LoadOffice()

        Dim p As New Personnel
        Dim ds As DataSet = p.BindOffice

        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()

    End Sub

    '<!------------- Add New Office ---------------------> 
    Protected Sub btnAddOffice_Click(sender As Object, e As EventArgs) Handles btnAddOffice.Click

        Try
            If txtOfficeCode.Text = String.Empty And txtDescription.Text = String.Empty Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                lblMessage.Text = "<i class='fa fa-close'></i> Please fill out the fields below."
                lblMessage.ForeColor = Drawing.Color.Red
                MultiView1.ActiveViewIndex = 0
            Else
                Records.NewOffice(txtOfficeCode.Text, txtDescription.Text)
                MultiView1.ActiveViewIndex = 0
                ReadOffice()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved New Office.."
                lblMessage.ForeColor = Drawing.Color.Green
            End If
            txtOfficeCode.Text = String.Empty
            txtDescription.Text = String.Empty

            lblCountOffice.Text = "Number of Offices: <label style='color:red'>" + GVOffice.Rows.Count.ToString + "</label>"

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            lblMessage.ForeColor = Drawing.Color.Red
            MultiView1.ActiveViewIndex = 0
        End Try



    End Sub

    '<!------------- Read Office ---------------------> 
    Sub ReadOffice()

        GVOffice.DataSource = Records.ViewOffice
        GVOffice.DataBind()

    End Sub


    '<!------------- Removing Office ---------------------> 
    Protected Sub GVOffice_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            Records.DeleteOffice(e.CommandArgument)
            MultiView1.ActiveViewIndex = 0
            lblCountOffice.Text = "Number of Offices: <label style='color:red'>" + GVOffice.Rows.Count.ToString + "</label>"
            ReadOffice()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Successfully Removed Office.."
            lblMessage.ForeColor = Drawing.Color.Green
        End If

    End Sub




    '<!------------- Reading Appointments --------------------> 
    Sub ReadAppointment()

        GVAppointment.DataSource = Records.ViewAppointment
        GVAppointment.DataBind()
        GVAppointment.UseAccessibleHeader = True
        GVAppointment.HeaderRow.TableSection = TableRowSection.TableHeader

    End Sub


    '<!------------- Add New Appointments --------------------> 
    Protected Sub btnAddAppointment_Click(sender As Object, e As EventArgs) Handles btnAddAppointment.Click

        Try
            If txtAppointment.Text = String.Empty Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                lblMessage.Text = "<i class='fa fa-close'></i> Please fill out the field below."
                lblMessage.ForeColor = Drawing.Color.Red
                MultiView1.ActiveViewIndex = 2
            Else
                Records.NewAppointment(txtAppointment.Text)
                MultiView1.ActiveViewIndex = 2
                ReadAppointment()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved New Appointment Status.."
                lblMessage.ForeColor = Drawing.Color.Green
            End If
            txtAppointment.Text = String.Empty
            lblCountAppointment.Text = "Number of Employee Appointment Status: <label style='color:red'>" + GVAppointment.Rows.Count.ToString + "</label>"


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            lblMessage.ForeColor = Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2
        End Try
    End Sub

    '<!------------- Delete Appointments --------------------> 
    Protected Sub GVAppointment_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then

            Records.DeleteAppointment(e.CommandArgument)
            MultiView1.ActiveViewIndex = 2
            lblCountAppointment.Text = "Number of Employee Appointment Status: <label style='color:red'>" + GVAppointment.Rows.Count.ToString + "</label>"

            ReadAppointment()

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Successfully Removed Appointment.."
            lblMessage.ForeColor = Drawing.Color.Green
        End If
    End Sub


    '<!------------- Save PDS Version --------------------> 
    Protected Sub btnSavePDS_Click(sender As Object, e As EventArgs) Handles btnSavePDS.Click

        Try
            If txtPDSVersions.Text = String.Empty Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                lblMessage.Text = "<i class='fa fa-close'></i> Please fill out the fields below."
                lblMessage.ForeColor = Drawing.Color.Red
                MultiView1.ActiveViewIndex = 3
            Else

                Dim fp As String = UploadFile(FileUpload1).ToString
                Dim fs As String = FileUpload1.FileContent.Length / 100

                Records.InsertPDSVerion(txtPDSVersions.Text, 0, fp, fs, Now)
                MultiView1.ActiveViewIndex = 3
                ReadVersions()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
                lblMessage.Text = "<i class='fa fa-check'></i> Successfully Added New PDS Version.."
                lblMessage.ForeColor = Drawing.Color.Green
            End If
            txtOfficeCode.Text = String.Empty
            txtDescription.Text = String.Empty
            lblPDSCount.Text = "Number of PDS Version: <label style='color:red'>" + GVPDSVersion.Rows.Count.ToString + "</label>"


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            lblMessage.ForeColor = Drawing.Color.Red
            MultiView1.ActiveViewIndex = 3
        End Try
    End Sub


    '<!------------- Reading PDS Versions --------------------> 
    Sub ReadVersions()

        GVPDSVersion.DataSource = Records.ReadPDSVersions
        GVPDSVersion.DataBind()


    End Sub

    '<!------------- Color Code PDS Versions --------------------> 
    Protected Sub GVPDSVersion_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim btnActives As LinkButton = CType(e.Row.FindControl("btnActives"), LinkButton)

            If e.Row.Cells(1).Text = False Then
                e.Row.Cells(1).Text = "<span class='badge bg-red'>Disabled</span>"
                btnActives.Text = "Enable"
                btnActives.ToolTip = "Enable this Version?"
                btnActives.CssClass = "btn btn-xs btn-success"
            Else
                e.Row.Cells(1).Text = "<span class='badge bg-green'>Enabled</span>"
                btnActives.Text = "Disable"
                btnActives.ToolTip = "Disable this Version?"
                btnActives.CssClass = "btn btn-xs btn-danger"
            End If

        End If

    End Sub

    '<!------------- Enable / Disable PDS Versions --------------------> 
    Protected Sub GVPDSVersion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVPDSVersion.SelectedIndexChanged

        If GVPDSVersion.SelectedRow.Cells(1).Text = "<span class='badge bg-red'>Disabled</span>" Then
            Records.SetActivePDSVerion(GVPDSVersion.SelectedValue, 1)
        Else
            Records.SetActivePDSVerion(GVPDSVersion.SelectedValue, 0)
        End If

        ReadVersions()
        MultiView1.ActiveViewIndex = 3

    End Sub


    '<!------------- Remove PDS Versions --------------------> 
    Protected Sub GVPDSVersion_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Records.RemoveVersion(e.CommandArgument)
            ReadVersions()

            MultiView1.ActiveViewIndex = 3
        End If

    End Sub

    '<!------------- Upload PDs --------------------> 
    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or Records.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                Dim sGUIDPath As String = "~/Personnel/Reports/" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception

        End Try

    End Function

    '<!------------- View Regional Office --------------------> 
    Protected Sub btnRegionalOffice_Click(sender As Object, e As EventArgs) Handles btnRegionalOffice.Click
        MultiView1.ActiveViewIndex = 1
        ReadRegionalOffice()
        lblRegionalCount.Text = "Number of Regional Office: <label style='color:red;'>" + GVRegional.Rows.Count.ToString + "</label>"
    End Sub



    Protected Sub GVRegional_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVRegional.SelectedIndexChanged

    End Sub

    '<!------------- Remove Regional Office --------------------> 
    Protected Sub GVRegional_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Records.DeleteRegionalOffice(CInt(e.CommandArgument))
            ReadRegionalOffice()
            MultiView1.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Successfully Deleted.."
            lblMessage.ForeColor = Drawing.Color.Green
        End If

    End Sub

    '<!------------- Save Regional Office --------------------> 
    Protected Sub btnSaveRegional_Click(sender As Object, e As EventArgs) Handles btnSaveRegional.Click
        Try

            Records.InsertRegionalOffice(txtRegionalCode.Text, txtRegionalDescription.Text, Now, HttpContext.Current.User.Identity.Name.ToString)
            ReadRegionalOffice()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-check'></i> Successfully Saved Regional Office.."
            lblMessage.ForeColor = Drawing.Color.Green
            MultiView1.ActiveViewIndex = 1
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            lblMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""
            lblMessage.ForeColor = Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1
        End Try
    End Sub

    '<!------------- View Regional Office --------------------> 
    Sub ReadRegionalOffice()

        GVRegional.DataSource = Records.ViewRegionalOffice()
        GVRegional.DataBind()

    End Sub


End Class
