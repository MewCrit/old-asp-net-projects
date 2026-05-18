
Partial Class Dotx_Records
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then

            LoadProfile()
            ApplicationAccess()

            ReadDocumentType()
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
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 2 Then

            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub btnDocumentType_Click(sender As Object, e As EventArgs) Handles btnDocumentType.Click
        MultiView1.ActiveViewIndex = 0
        ReadDocumentType()
    End Sub
    Protected Sub btnCourier_Click(sender As Object, e As EventArgs) Handles btnCourier.Click
        MultiView1.ActiveViewIndex = 1
        ReadCourier()
    End Sub




    Sub ReadDocumentType()

        Me.GVDocumentType.DataSource = DotxAdmin.GetDocumentType()
        Me.GVDocumentType.DataBind()
    End Sub




    Protected Sub GVDocumentType_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            DotxAdmin.DeleteDocument(CInt(e.CommandArgument))
            ReadDocumentType()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#2ecc71; ")
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Removed "
            lblMessages.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 0
        End If

    End Sub


    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            DotxAdmin.InsertDocumentType(txtDocumentType.Text, txtDescription.Text)
            ReadDocumentType()
            MultiView1.ActiveViewIndex = 0
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#2ecc71; ")
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Saved "
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#e74c3c; ")
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 0
        End Try
    End Sub

    Protected Sub GVCourier_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            DotxAdmin.DeleteCourier(CInt(e.CommandArgument))
            ReadCourier()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#2ecc71; ")
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Removed "
            lblMessages.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 1
        End If
    End Sub
    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            DotxAdmin.InsertCourier(txtCourier.Text, ddlCourierType.SelectedItem.Text, hfName.Value, Now)
            ReadCourier()
            MultiView1.ActiveViewIndex = 1
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#2ecc71; ")
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Saved "
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#e74c3c; ")
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1
        End Try
    End Sub


    Sub ReadCourier()

        Me.GVCourier.DataSource = DotxAdmin.GetCouriers()
        Me.GVCourier.DataBind()


    End Sub



End Class
