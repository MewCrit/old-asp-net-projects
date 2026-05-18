
Partial Class AccountResetPassword_Reset
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load




        If Not Request.QueryString("id") Is Nothing Then



        End If



    End Sub




    Protected Sub btnResetPassword_Click(sender As Object, e As EventArgs) Handles btnResetPassword.Click

        ResetPassword.ResetPassword(ResetPassword.RetrieveResetID(Request.QueryString("id").ToString).ToString, txtNewPassword.Text.Trim)
        Response.Redirect("Success.aspx")

    End Sub



End Class
