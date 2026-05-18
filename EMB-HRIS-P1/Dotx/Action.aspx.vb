
Imports System.Data

Partial Class Dotx_Action
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            GetTrackNumber()
            GetForAction()

        End If
        DocumentCount()





    End Sub


    Protected Sub FilterControlNumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles FilterControlNumber.SelectedIndexChanged
        GetForAction()
    End Sub


    Sub DocumentCount()

        lblPendingDocument.Text = "Documents in Tray of <b>" + HttpContext.Current.User.Identity.Name.ToString() + "</b> - <label style='color:red; font-weight:bold'>" + Dotx.CountForAction(hfOffice.Value, hfName.Value).ToString + "</label>"
        If Dotx.CountForAction(hfOffice.Value, hfName.Value).ToString = "0" Then
            Page.Header.Title = "For Action "
        Else
            Page.Header.Title = "(" + Dotx.CountForAction(hfOffice.Value, hfName.Value).ToString + ") For Action"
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
                Response.Redirect("~/Portal/Home.aspx")
            ElseIf hfRole.Value = 1 Then

            End If
        Catch ex As Exception

        End Try
    End Sub


    Sub GetForAction()
        GVPendingDocument.DataSource = Dotx.ForAction(Trim(FilterControlNumber.SelectedItem.Text))
        GVPendingDocument.DataBind()
    End Sub

    Sub GetTrackNumber()
        FilterControlNumber.DataSource = Dotx.FilterTackNumber(hfName.Value)
        FilterControlNumber.Items.Add("")
        FilterControlNumber.DataTextField = "TrackNumber"
        FilterControlNumber.DataValueField = "TrackNumber"
        FilterControlNumber.DataBind()
    End Sub
    Protected Sub GVPendingDocument_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVPendingDocument.SelectedIndexChanged

        MultiView1.ActiveViewIndex = 1
        Dim d As String = GVPendingDocument.SelectedValue.ToString

        DocumentNo.Text = d

        Dim c As New Dotx
        c = Dotx.ReadDocumentInformation(d)
        Subject.Text = c.Subject.ToString
        DocumentDate.Text = c.DateRecieved.ToString("MMM dd, yyyy")

        Dim guids As String = c.Guid.ToString

        Dim h As New Dotx
        h = Dotx.RetrieveRoutings(guids.ToString)

        Dim r As New TableRow

        Dim c1 As New TableCell
        c1.Text = h.Office.ToString
        c1.Style.Add("border-bottom", "Dashed 1px Black")
        c1.Style.Add("vertical-align", "Middle")
        c1.Style.Add("width", "15%")
        c1.Style.Add("height", "50px")
        r.Cells.Add(c1)

        Dim c2 As New TableCell
        c2.Text = h.Remarks.ToString + " - " + h.RoutedBy.ToString
        c2.Style.Add("border-bottom", "Dashed 1px Black")
        c2.Style.Add("width", "63%")
        c2.Style.Add("height", "50px")
        c2.Style.Add("vertical-align", "Middle")
        r.Cells.Add(c2)

        Dim c3 As New TableCell
        c3.Text = h.RoutedDate.ToString
        c3.Style.Add("border-bottom", "Dashed 1px Black")
        c3.Style.Add("width", "22%")
        c3.Style.Add("height", "50px")
        c3.Style.Add("vertical-align", "Middle")
        c3.Style.Add("horizontal-align", "right")
        r.Cells.Add(c3)
        tblRouting.Rows.Add(r)


    End Sub


    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        Try
            For Each row As GridViewRow In GVPendingDocument.Rows
                Dotx.RemoveForAction(row.Cells(6).Text)
            Next
            GetForAction()
            DocumentCount()

            Dim lblDocCount As Label = Me.Master.FindControl("lblDocCount")
            Dim UserID As Label = Me.Master.FindControl("UserId")
            lblDocCount.Text = Dotx.CountForAction(UserProfile.GetOfficeCode(UserID.Text).ToString, hfName.Value)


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
    Protected Sub GVPendingDocument_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Dotx.RemoveForAction(e.CommandArgument.ToString)
            GetForAction()
            DocumentCount()
            Dim lblDocCount As Label = Me.Master.FindControl("lblDocCount")
            Dim UserID As Label = Me.Master.FindControl("UserId")
            lblDocCount.Text = Dotx.CountForAction(UserProfile.GetOfficeCode(UserID.Text).ToString, hfName.Value)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Successfully removed."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green
        End If

    End Sub



    Protected Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    Protected Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        MultiView1.ActiveViewIndex = 0
    End Sub






End Class
