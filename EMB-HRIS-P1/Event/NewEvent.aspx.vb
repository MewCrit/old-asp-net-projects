
Partial Class Event_NewEvent
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then



            LoadProfile()
            ApplicationAccess()






        End If


    End Sub


    Sub LoadProfile()

        Try

            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
            hfName.Value = UserProfile.GetFullName(hfGuid.Value)
            hfOffice.Value = UserProfile.GetOffice(hfGuid.Value)

        Catch ex As Exception

        End Try

    End Sub


    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            Dim App As String = a.EM
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, App.ToString)

            If hfRole.Value = 0 Then
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 1 Then
                ' Do Nothing
            ElseIf hfRole.Value = 2 Then
                ' Do Nothing
            Else

            End If

        Catch ex As Exception

        End Try

    End Sub


    Protected Sub SE1_Click(sender As Object, e As ImageClickEventArgs) Handles SE1.Click
        Response.Redirect("Special.aspx")
    End Sub




End Class
