Imports System.Web.Services
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration




Partial Class Dotx_Acknowledgement
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            LoadProfile()
            ' ApplicationAccess()
            ViewDocuments()
            OfficePackage()
        End If

    End Sub

    Sub LoadProfile()
        Try
            hfName.Value = HttpContext.Current.User.Identity.Name.ToString()
            hfGuid.Value = UserProfile.GetUserId(hfName.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)
        Catch ex As Exception
        End Try
    End Sub
    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            hfRole.Value = a.Dotx '(0,1,2)
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, hfRole.Value)

            If hfRole.Value = 0 Then
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 1 Then

            End If

        Catch ex As Exception

        End Try

    End Sub



    Sub ButtonActive()

        Dim m As Integer = CType(MultiView1.ActiveViewIndex, Integer)

        Select Case m
            Case m = 0
                btnDocument.Attributes.Add("CssClass", "btn btn-default btn-flat active")
            Case m = 1
                btnPackage.Attributes.Add("CssClass", "btn btn-default btn-flat active")
            Case Else
                btnPackage.Attributes.Add("CssClass", "btn btn-default btn-flat ")
                btnDocument.Attributes.Add("CssClass", "btn btn-default btn-flat ")
        End Select

    End Sub


    Sub OfficePackage()

        GVPackage.DataSource = Dotx.OfficePackage(hfOffice.Value)
        GVPackage.DataBind()


    End Sub




    Sub ViewDocuments()
        GVDocument.DataSource = Dotx.ViewForAcknowledgeDocuments(hfOffice.Value)
        GVDocument.DataBind()
    End Sub


    Protected Sub btnPackage_Click(sender As Object, e As EventArgs) Handles btnPackage.Click
        MultiView1.ActiveViewIndex = 1
    End Sub


    Protected Sub GVDocument_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDocument.SelectedIndexChanged

        lblGuid.Text = GVDocument.SelectedValue.ToString
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
        MultiView1.ActiveViewIndex = 0

    End Sub






    Protected Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Try

            txtAcknowledge.Text = hfName.Value
            If String.IsNullOrEmpty(txtAcknowledge.Text) Then
                Throw New Exception("Please Put your name in the box.")
            End If

            Dotx.Acknowledge(lblGuid.Text, txtAcknowledge.Text)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Document Successfully Acknowledged."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green
            ViewDocuments()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try


    End Sub



    Protected Sub GVPackage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVPackage.SelectedIndexChanged

        Response.Redirect("ViewPackage.aspx?dotx=" + GVPackage.SelectedValue.ToString)


    End Sub



    Protected Sub GVPackage_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lblPackageNumber As LinkButton = CType(e.Row.FindControl("btnPackageNumber"), LinkButton)
            Dim btnAcknowledgement As LinkButton = CType(e.Row.FindControl("btnAcknowledgement"), LinkButton)

            If e.Row.Cells(6).Text = "&nbsp;" Then
                e.Row.Cells(6).Text = "<span class='badge bg-red'><i class='fa fa-close'></i></span>"
                lblPackageNumber.Enabled = False
                btnAcknowledgement.Visible = True
            Else
                e.Row.Cells(6).Text = "<span class='badge bg-green'><i class='fa fa-check'></i></span>"
                lblPackageNumber.Enabled = True
                btnAcknowledgement.Visible = False
            End If

        End If


    End Sub

    Protected Sub GVAcknowledgePacDoc_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(4).Text = "&nbsp;" Then
                e.Row.Cells(4).Text = "<span class='badge bg-red'><i class='fa fa-close'></i></span>"
            Else
                e.Row.Cells(4).Text = "<span class='badge bg-green'><i class='fa fa-check'></i></span>"

            End If
        End If


    End Sub



    Protected Sub GVPackage_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Package" Then

            packageGuid.Value = e.CommandArgument.ToString


            Dim p As New Dotx
            p = Dotx.InsidePackage(packageGuid.Value)
            lblPackageNumber.Text = p.PackageNumber.ToString
            otphidden.Value = p.OTP.ToString
            GVPacDoc.DataSource = Dotx.PackageDocuments(packageGuid.Value)
            GVPacDoc.DataBind()
            MultiView1.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)


        End If

    End Sub


    Protected Sub btnAcknowledge_Click(sender As Object, e As EventArgs) Handles btnAcknowledge.Click
        Try

            ' Dim otp As String = Dotx.ConfirmOTP(lblPackageNumber.Text)

            'If txtOTP.Text <> otp Then
            '    Throw New Exception("One Time Password does not Match.")

            'Else
            Dotx.OTPUpdate(lblPackageNumber.Text, otphidden.Value, hfName.Value, Now.ToString)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Acknowledged Package."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green

            'End If
            MultiView1.ActiveViewIndex = 1
            OfficePackage()
        Catch ex As Exception
            MultiView1.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try
    End Sub




    Protected Sub ck_CheckedChanged(sender As Object, e As EventArgs)

        ' It works but it is useless because it relies too much on postbacks.

        For Each row As GridViewRow In GVDocument.Rows

            Dim chk1 As CheckBox = CType(row.FindControl("chkRow"), CheckBox)

            If chk1.Checked = 0 Then
                chk1.Checked = 1
            Else
                chk1.Checked = 0
            End If

        Next

        MultiView1.ActiveViewIndex = 0
    End Sub


    Protected Sub ck_CheckedChanged1(sender As Object, e As EventArgs)

        ' It works but it is useless because it relies too much on postbacks.

        For Each row As GridViewRow In GVPackage.Rows

            Dim chk1 As CheckBox = CType(row.FindControl("chkRow1"), CheckBox)

            If chk1.Checked = 0 Then
                chk1.Checked = 1
            Else
                chk1.Checked = 0
            End If

        Next

        MultiView1.ActiveViewIndex = 1
    End Sub
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            For Each row As GridViewRow In GVDocument.Rows


                Dim ckbox As CheckBox = CType(row.FindControl("chkRow"), CheckBox)

                If ckbox.Checked Then

                    Dim guid As String = row.Cells(6).Text
                    Dim name As String = hfName.Value

                    Dotx.Acknowledge(guid, name.ToString)
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
                    lblMessages.Text = "<i Class='fa fa-check'></i> Selected Documents have been Acknowledged."
                    nothead.Attributes.Add("style", "background-color:#2ecc71")
                    lblMessages.ForeColor = System.Drawing.Color.Green
                    ViewDocuments()
                    MultiView1.ActiveViewIndex = 0
                Else
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
                    lblMessages.Text = "<i Class='fa fa-close'></i> No Documents have been selected."
                    nothead.Attributes.Add("style", "background-color:#e74c3c")
                    lblMessages.ForeColor = System.Drawing.Color.Red
                End If

            Next

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try
    End Sub



    Protected Sub btnAcknowledgePackage_Click(sender As Object, e As EventArgs) Handles btnAcknowledgePackage.Click


        For Each row As GridViewRow In GVPackage.Rows

            Dim ckrow As CheckBox = CType(row.FindControl("chkRow1"), CheckBox)

            If ckrow.Checked Then

                Dim guid As String = row.Cells(9).Text

                Dim p As New Dotx
                p = Dotx.InsidePackage(guid)
                Dim pk As String = p.PackageNumber.ToString
                Dim otps As String = p.OTP.ToString
                Dim name As String = hfName.Value
                Dim ackDate As String = Now

                Dotx.OTPUpdate(pk, otps, name, ackDate)

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
                lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Acknowledged Selected Package."
                nothead.Attributes.Add("style", "background-color:#2ecc71")
                lblMessages.ForeColor = System.Drawing.Color.Green

            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
                lblMessages.Text = "<i Class='fa fa-close'></i> No Documents have been selected."
                nothead.Attributes.Add("style", "background-color:#e74c3c")
                lblMessages.ForeColor = System.Drawing.Color.Red
            End If

        Next



        MultiView1.ActiveViewIndex = 1
    End Sub







End Class
