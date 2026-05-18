
Partial Class Event_MyEvents
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            GetEvents()
            lblOffice.Text = hfOffice.Value
        End If

    End Sub



    Sub LoadProfile()

        Try

            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)

        Catch ex As Exception

        End Try

    End Sub

    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            Dim App As String = a.EM
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, App.ToString)

            If hfRole.Value = 0 Then

                Dim btnEvent As LinkButton = CType(GVEvents.SelectedRow.Cells(0).FindControl("btnEvent"), LinkButton)
                btnEvent.Enabled = False

            ElseIf hfRole.Value = 1 Then
                ' Do Nothing
            ElseIf hfRole.Value = 2 Then
                ' Do Nothing
            Else

            End If

        Catch ex As Exception

        End Try

    End Sub


    Sub GetEvents()

        GVEvents.DataSource = SpecialEvent.ReadSpecialEvent(hfOffice.Value, txtSearch.Text)
        GVEvents.DataBind()

    End Sub


    Protected Sub GVEvents_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim cat As String = e.Row.Cells(2).Text

            Select Case cat.ToLower()
                Case "special event"
                    e.Row.Cells(2).Text = "<span class='badge bg-green'>Special Event</span>"
                Case "meeting"
                    e.Row.Cells(2).Text = "<span class='badge bg-blue'>Meeting</span>"
                Case "work shop"
                    e.Row.Cells(2).Text = "<span class='badge bg-red'>Workshop</span>"
                Case Else
                    e.Row.Cells(2).Text = "<span class='badge bg-purple'>Other</span>"

            End Select


        End If

    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        GetEvents()
    End Sub

    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        GetEvents()
    End Sub

    Protected Sub GVEvents_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVEvents.SelectedIndexChanged

        Dim eventCategory As String = GVEvents.SelectedRow.Cells(2).Text

        Select Case eventCategory
            Case "<span class='badge bg-green'>Special Event</span>"
                Response.Redirect("EditSpecial.aspx?id=" + GVEvents.SelectedValue.ToString)
            Case "<span class='badge bg-blue'>Meeting</span>"
                Response.Redirect("EditMeeting.aspx?id=" + GVEvents.SelectedValue.ToString)
            Case "<span class='badge bg-red'>Workshop</span>"
                Response.Redirect("EditWorkshop.aspx?id=" + GVEvents.SelectedValue.ToString)
            Case Else
                Response.Redirect("EditOthers.aspx?id=" + GVEvents.SelectedValue.ToString)
        End Select

    End Sub





End Class
