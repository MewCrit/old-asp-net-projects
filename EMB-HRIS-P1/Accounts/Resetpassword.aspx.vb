Imports System.Data
Imports System.IO
Imports System.Threading.Tasks


Partial Class Accounts_Resetpassword
    Inherits System.Web.UI.Page




    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Try


            Dim guidID As String = Guid.NewGuid.ToString

            SendEmail.InsertOTP(txtEmail.Text.Trim, guidID, Now)

            Dim otpLink As String = "http://localhost:49886/AccountResetPassword/Reset.aspx?id=" + guidID.ToString

            Dim des As String = "Click here to Change your password. <a href='" + otpLink + "'>Password Reset</a> "
            Dim body As String = Me.htmlTemplate(SendEmail.RetrieveName(txtEmail.Text.Trim), "Password Reset", des.ToString, " ")
            SendEmail.SendEmail(SendEmail.ReadThroughEmails(txtEmail.Text.Trim).ToString, "Password Reset", body)


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "fModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.DarkGreen
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully sent please check your Email."



        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "fModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> Email does not exist in the System! "
        End Try

    End Sub


    Function htmlTemplate(ByVal userName As String, ByVal title As String, ByVal description As String, section As String) As String
        Dim body As String = String.Empty
        userName = "Environment Management Bureau"

        Dim reader As StreamReader = New StreamReader(Server.MapPath("~/Personnel/emails.html"))
        body = reader.ReadToEnd
        body = body.Replace("{UserName}", userName)
        body = body.Replace("{Title}", title)
        body = body.Replace("{Description}", description)
        body = body.Replace("{Section}", section)
        Return body
    End Function






End Class
