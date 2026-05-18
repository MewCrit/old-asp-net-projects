Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates
Imports System.Web.Configuration
Imports Microsoft.SqlServer

Public Class SendEmail


    Shared Function SendEmail(rpt As String, sbj As String, body As String) As Boolean

        Dim mailMessage As MailMessage = New MailMessage
        mailMessage.From = New MailAddress(ConfigurationManager.AppSettings("UserName"))
        mailMessage.Subject = sbj
        mailMessage.Body = body
        mailMessage.IsBodyHtml = True
        mailMessage.To.Add(New MailAddress(rpt))
        Dim smtp As SmtpClient = New SmtpClient
        smtp.Host = ConfigurationManager.AppSettings("Host")
        smtp.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSettings("EnableSsl"))
        Dim NetworkCred As System.Net.NetworkCredential = New System.Net.NetworkCredential
        NetworkCred.UserName = ConfigurationManager.AppSettings("UserName")
        NetworkCred.Password = ConfigurationManager.AppSettings("Password")
        smtp.UseDefaultCredentials = True
        smtp.Credentials = NetworkCred
        smtp.Port = Integer.Parse(ConfigurationManager.AppSettings("Port"))
        ServicePointManager.ServerCertificateValidationCallback = Function(s As Object, certificate As System.Security.Cryptography.X509Certificates.X509Certificate, chain As X509Chain, sslPolicyErrors As SslPolicyErrors) True

        smtp.Send(mailMessage)

        ' EMB.HumanResource@gmail.com 
        ' 3mbhum@nresource 

        Return True

    End Function







    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    Shared Function ReadThroughEmails(email As String) As String

        Dim con As New SqlConnection(conString.ToString())
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        Using con
            con.Open()

            cmd.CommandText = "SELECT Email FROM UsersLedger WHERE Email=@Email"
            cmd.Parameters.AddWithValue("@Email", email.ToString)

            email = cmd.ExecuteScalar.ToString()

            If email = "0" Then
                Throw New Exception("Error: Email Not Found!")
            End If

            con.Close()
        End Using

        Return email

    End Function


    Shared Function RetrieveName(email As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT FullName FROM UsersLedger WHERE Email=@Email"
        cmd.Parameters.AddWithValue("@Email", email.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function

    Shared Sub InsertOTP(Email As String, Otp As String, DateGenerated As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UserId FROM UsersLedger  WHERE Email=@Email"
        cmd.Parameters.AddWithValue("@Email", Email.ToString)

        Using con
            con.Open()

            Dim id As String = cmd.ExecuteScalar().ToString

            cmd.CommandText = "INSERT INTO aspnet_OTPResetPassword(UserId, Otp, active, DateGenerated) VALUES(@UserId, @Otp, 1, @DateGenerated)"

            cmd.Parameters.AddWithValue("@UserId", id.ToString)
            cmd.Parameters.AddWithValue("@Otp", Otp.ToString)
            cmd.Parameters.AddWithValue("@DateGenerated", Now)
            cmd.ExecuteNonQuery()

            con.Close()

        End Using

    End Sub






End Class
