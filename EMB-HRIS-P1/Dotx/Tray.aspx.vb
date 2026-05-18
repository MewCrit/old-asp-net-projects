Imports System.Data

Partial Class Dotx_Tray
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            GetForAction()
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


    Protected Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Response.Redirect("PrintDisposition.aspx")
    End Sub

    Sub GetForAction()
        GVTray.DataSource = Dotx.ForAction(hfName.Value)
        GVTray.DataBind()
        '     CountDocument.Text = GVTray.Rows.Count.ToString
        lblDocumentNo.Text = "Documents in the Tray of " + HttpContext.Current.User.Identity.Name.ToString + " - <label style='color:red; font-weight:bold;'>" + GVTray.Rows.Count.ToString + "</label>"
    End Sub


    Protected Sub GVTray_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Dotx.RemoveForAction(e.CommandArgument.ToString)
            GetForAction()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully removed."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green
            Dim lblDocCount As Label = Me.Master.FindControl("lblTray")
            Dim UserID As Label = Me.Master.FindControl("UserId")
            lblDocCount.Text = Dotx.CountForAction(hfName.Value)
        End If
    End Sub

    Protected Sub ck_CheckedChanged(sender As Object, e As EventArgs)

        For Each row As GridViewRow In GVTray.Rows
            Dim chk1 As CheckBox = CType(row.FindControl("chkRow"), CheckBox)
            If chk1.Checked = 0 Then
                chk1.Checked = 1
            Else
                chk1.Checked = 0
            End If
        Next

    End Sub


    Protected Sub btnClearTray_Click(sender As Object, e As EventArgs) Handles btnClearTray.Click
        Try
            For Each row As GridViewRow In GVTray.Rows
                Dotx.RemoveForActionAll(HttpContext.Current.User.Identity.Name.ToString())
            Next
            GetForAction()

            Dim lblDocCount As Label = Me.Master.FindControl("lblTray")
            lblDocCount.Text = Dotx.CountForAction(hfName.Value)

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Tray successfully cleared."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

    End Sub




End Class
