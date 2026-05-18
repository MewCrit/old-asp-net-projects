Imports System.IO
Imports System.Data

Partial Class Budget_EditProfile
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") IsNot Nothing Then
            Name.Text = Session("Name").ToString()
        Else
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If


        If Not Page.IsPostBack Then
            Dim sl As New SeperateLogin
            sl = SeperateLogin.UserProf(Session("Name").ToString)
            If Not sl.Name Is Nothing Then
                guid.Text = sl.guid.ToString
                Me.Email.Text = "Email:<div class='pull-right'>" + sl.Email.ToString + "</div>"
                Me.Unit.Text = "Module:<div class='pull-right'>" + sl.Modules.ToString + "</div>"
                Me.Office.Text = "Office:<div class='pull-right'>" + sl.office.ToString + "</div>"
                Me.Date.Text = "Member Since:<div class='pull-right'>" + sl.DateRegistered.ToString + "</div>"
                Me.lblID.Text = "Employee Number:<div class='pull-right'>" + sl.Idno.ToString + "</div>"
                Division.Text = "Unit:<div class='pull-right'>" + sl.department.ToString + "</div>"
                ' Edit Section

                txtEmail.Text = sl.Email.ToString
                txtIDNo.Text = sl.Idno.ToString
                txtName.Text = sl.Name.ToString
                Unit1.Text = sl.Modules.ToString
                Office1.Text = sl.Agency.ToString
                Image1.ImageUrl = sl.Avatar.ToString
            End If
           

            Dim offt As String = Me.Office.Text.ToString.Trim()
            ' Me.ViewObligation()

        End If

        Page.Header.Title = txtName.Text

        MultiView1.ActiveViewIndex = 0


    End Sub


    Private Sub MessageBox(ByVal msg As String)

        Dim sb As New StringBuilder()
        sb.Append("alert('")
        sb.Append(msg.Replace(vbLf, "\n").Replace(vbCr, "").Replace("'", "\'"))
        sb.Append("');")
        ScriptManager.RegisterStartupScript(Me.Page, Me.[GetType](), "showalert", sb.ToString(), True)

    End Sub

    Private Function UploadImage(ByVal fu As FileUpload) As String
        Try

            If String.IsNullOrEmpty(fu.FileName) Or MyControls.CheckImage(Path.GetExtension(fu.FileName).ToString) = False Then
                MessageBox("File not required")
            Else
                Dim sGUIDPath As String = "~/Budget/avatar/" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))
                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            MessageBox(ex.Message.ToString)
        End Try

    End Function



    Protected Sub btnEditProfile_Click(sender As Object, e As EventArgs) Handles btnEditProfile.Click
        '  SeperateLogin.EditProfile(guid.Text, txtEmail.Text, txtName.Text, Office1.Text, txtIDNo.Text, Unit1.Text, DateTime.Now)
        Response.Redirect("~/Accounts/LoginPage.aspx")
    End Sub



    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        SeperateLogin.EditAvatar(guid.Text, UploadImage(FileUpload1).ToString)
    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        MultiView1.ActiveViewIndex = 0
    End Sub
End Class
