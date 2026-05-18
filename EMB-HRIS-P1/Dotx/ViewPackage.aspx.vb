Imports System.Data

Partial Class Dotx_ViewPackage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If String.IsNullOrEmpty(Request.QueryString("dotx")) Then
            Response.Redirect("NotFound.aspx")
        End If




        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()

            PackageInfo()

        End If


        If String.IsNullOrEmpty(lblAcknowlede.Text) Then
            btnRemove.Visible = True
        Else
            btnRemove.Visible = False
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



    Sub PackageInfo()

        Dim p As New Dotx
        p = Dotx.InsidePackage(Request.QueryString("dotx").ToString)
        lblGuid.Text = p.Guid.ToString
        Me.DotxNo.Text = "PACKAGE No. <label style='color:red'>" + p.PackageNumber.ToString + "</label>"
        Page.Header.Title = p.PackageNumber.ToString
        lblDate.Text = "Generated on - " + String.Format(p.CreatedDate, "MMM dd, yyyy") + ""


        If String.IsNullOrEmpty(p.AcknowledgeBy) Then
            lblAcknowlede.Text = String.Empty
        Else
            lblAcknowlede.Text = "Acknowledged by " + p.AcknowledgeBy.ToString + " on " + p.AcknowledgeDate.ToString
        End If


        If CType(String.Compare(hfName.Value, p.CreatedBy), Boolean) = True Then
            btnRemove.Visible = False
        Else
            btnRemove.Visible = True
        End If

        GVDocuments.DataSource = Dotx.PackageDocuments(p.Guid)
        GVDocuments.DataBind()
    End Sub



    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

        Dotx.DeletePackage(lblGuid.Text)
        Response.Redirect("Receipt.aspx")

    End Sub

    Protected Sub GVDocuments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDocuments.SelectedIndexChanged

        Response.Redirect("Document.aspx?dotx=" + GVDocuments.SelectedValue.ToString)

    End Sub



    Protected Sub GVDocuments_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "TakeOut" Then
            Dotx.RemoveFromPackage(e.CommandArgument.ToString)
            PackageInfo()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully Removed from Package."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green
        End If

    End Sub




    Protected Sub GVDocuments_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        Dim p As New Dotx
        p = Dotx.InsidePackage(Request.QueryString("dotx").ToString)
        If e.Row.RowType = DataControlRowType.DataRow Then

            If CType(String.Compare(hfName.Value, p.CreatedBy), Boolean) = True Then
                e.Row.Cells(5).Visible = False
            ElseIf CType(String.Compare(hfName.Value, p.CreatedBy), Boolean) = False Then
                e.Row.Cells(5).Visible = True
            End If

        ElseIf e.Row.RowType = DataControlRowType.Header Then

            If CType(String.Compare(hfName.Value, p.CreatedBy), Boolean) = True Then
                e.Row.Cells(5).Visible = False
            ElseIf CType(String.Compare(hfName.Value, p.CreatedBy), Boolean) = False Then
                e.Row.Cells(5).Visible = True

            End If
        End If

    End Sub







End Class
