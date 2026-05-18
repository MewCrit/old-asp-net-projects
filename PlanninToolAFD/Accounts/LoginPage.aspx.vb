Imports System.IO 
Imports System.Threading.Tasks

Partial Class Accounts_LoginPage
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Protected Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click

        If txtNAM.Text.Contains("EMB-") Then

            Dim lg As New SeperateLogin
            lg.EmployeeID = Me.txtNAM.Text
            lg.Password = SeperateLogin.Encryption(txtPW.Text)
            lg.LoginVerification(lg)

            If lg.result >= 1 Then

                Session("Name") = txtNAM.Text
                Response.Redirect("~/Users/Home.aspx") ''''

            ElseIf txtNAM.Text = "" And txtPW.Text = "" Then
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append("  <i class='icon fa fa-close'></i> Specify your ID and password.")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString
            Else
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append("  <i class='icon fa fa-close'></i> Invalid Account ID.")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString
            End If
        Else

            Dim lg As New SeperateLogin
            lg.Name = Me.txtNAM.Text
            lg.Password = SeperateLogin.Encryption(Me.txtPW.Text)
            lg.Veri(lg)

            If lg.result >= 1 Then

                Session("Name") = txtNAM.Text
                Response.Redirect("Verifier.aspx") ''''

            ElseIf txtNAM.Text = "" And txtPW.Text = "" Then
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-close'></i> Please put your USERNAME and PASSWORD.")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString
            Else
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append("  <i class='icon fa fa-close'></i> Invalid Account Name.")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString
            End If


        End If



    End Sub

 
    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If String.IsNullOrEmpty(txtEmail.Text) Then

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb.Append(" <i class='icon fa fa-close'></i> Please put your valid email address when you are resetting your password.")
            sb.Append(" </div>")

            Literal1.Text = sb.ToString
        Else


            Dim chck As New SeperateLogin
            chck = SeperateLogin.IfNotAvailability(txtEmail.Text.Trim)

            Dim num As String = "1234567890ABCDEFGHIJKLMNOPQRSTUVWXYZ"

            Dim numx As String = num
            Dim length As Integer = 7
            Dim codez As String = String.Empty
            For i As Integer = 0 To length - 1
                Dim character As String = String.Empty
                Do
                    Dim index As Integer = New Random().Next(0, numx.Length)
                    character = numx.ToCharArray()(index).ToString()
                Loop While codez.IndexOf(character) <> -1
                codez += character
            Next

            Dim sg As String = codez.ToString
            Dim body As String = "<h3>Planning Tool: Admin and Finance Password Reset</h3><br/> <p>Here is your new password for PlanningTool system <b>" + sg.ToString + "<b/></p>"

            SeperateLogin.ResetPassword(txtEmail.Text, SeperateLogin.Encryption(sg.ToString))
            SeperateLogin.SendMail(txtEmail.Text, "Planning Tool: Admin and Finance Password Reset", body.ToString)

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully reset password kindly check your email for the new one.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString

        End If
    End Sub

End Class
