
Partial Class Dotx_Logbook
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView2.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            LoadProfile()
            ' ApplicationAccess()
            GVAcknowlwedgeLog()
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



    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        GVAcknowlwedgeLog()
        MultiView2.ActiveViewIndex = 0
    End Sub


    Sub GVAcknowlwedgeLog()

        Dim ack As New Dotx
        GVActivityLog.DataSource = ack.AcknowledgeLog(Trim(txtDocSearch.Text), hfOffice.Value)
        GVActivityLog.DataBind()

    End Sub

    Sub AcknowledgePackage()
        GVAcknowledgePacDoc.DataSource = Dotx.AcknowledgedPackage(Trim(txtPacSearch.Text), hfOffice.Value)
        GVAcknowledgePacDoc.DataBind()
    End Sub


    Protected Sub GVActivityLog_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVActivityLog.PageIndex = e.NewPageIndex
        GVAcknowlwedgeLog()
        MultiView2.ActiveViewIndex = 0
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


    Protected Sub btnDocLog_Click(sender As Object, e As EventArgs) Handles btnDocLog.Click
        MultiView2.ActiveViewIndex = 0
        GVAcknowlwedgeLog()
        txtDocSearch.Text = String.Empty
    End Sub
    Protected Sub btnPacLog_Click(sender As Object, e As EventArgs) Handles btnPacLog.Click
        MultiView2.ActiveViewIndex = 1
        AcknowledgePackage()
        txtPacSearch.Text = String.Empty
    End Sub



    Protected Sub GVAcknowledgePacDoc_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVAcknowledgePacDoc.PageIndex = e.NewPageIndex
        AcknowledgePackage()
        MultiView2.ActiveViewIndex = 1
    End Sub


    Protected Sub btnPacSearch_Click(sender As Object, e As EventArgs) Handles btnPacSearch.Click
        AcknowledgePackage()
        MultiView2.ActiveViewIndex = 1
    End Sub


    Protected Sub btnMyLog_Click(sender As Object, e As EventArgs) Handles btnMyLog.Click
        MultiView2.ActiveViewIndex = 2
        MyOfficeLog()
        txtMyLogSearch.Text = String.Empty
    End Sub



    Protected Sub GVAcknowledgePacDoc_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVAcknowledgePacDoc.SelectedIndexChanged
        Response.Redirect("ViewPackage.aspx?dotx=" + GVAcknowledgePacDoc.SelectedValue.ToString)
    End Sub

    Protected Sub GVMyLog_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVMyLog.PageIndex = e.NewPageIndex
        MyOfficeLog()

    End Sub

    Sub MyOfficeLog()
        GVMyLog.DataSource = Dotx.OfficeAcknowledgeLog(txtMyLogSearch.Text, hfOffice.Value)
        GVMyLog.DataBind()
    End Sub



    Protected Sub btnMylogSearch_Click(sender As Object, e As EventArgs) Handles btnMylogSearch.Click
        MyOfficeLog()
        MultiView2.ActiveViewIndex = 2
        txtMyLogSearch.Text = String.Empty
    End Sub





End Class
