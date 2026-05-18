Imports System.IO 
Imports System.Data

Partial Class Administrator_ViewMember
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") IsNot Nothing Then
            Name.Text = Session("Name").ToString()
        Else
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If

        ReloadProfile()

        MultiView1.ActiveViewIndex = 0


    End Sub


    Sub ReloadProfile()

        If Not Page.IsPostBack Then
            Dim sl As New SeperateLogin
            sl = SeperateLogin.UserProfile(Request.QueryString("guid").ToString)
            If Not sl.Name Is Nothing Then
                guid.Text = sl.guid.ToString
                Me.Name1.Text = sl.Name.ToString
                Me.Email.Text = "Email:<div class='pull-right'>" + sl.Email.ToString + "</div>"
                Me.Unit.Text = "Module:<div class='pull-right'>" + sl.Modules.ToString + "</div>"
                Me.Office.Text = "Office:<div class='pull-right'>" + sl.office.ToString + "</div>"
                Me.Date.Text = "Member Since:<div class='pull-right'>" + sl.DateRegistered.ToString + "</div>"
                Me.lblID.Text = "Employee Number:<div class='pull-right'>" + sl.Idno.ToString + "</div>"
                Me.lbldepartment.Text = "Unit:<div class='pull-right'>" + sl.department.ToString + "</div>"
                lblPrevilege.Text = "Previlege:<div class='pull-right'>" + sl.Previlege.ToString + "</div>"
                Mobile.Text = "Mobile:<div class='pull-right'>" + sl.Mobile.ToString + "</div>"

                ' Edit Section

                txtEmail.Text = sl.Email.ToString
                txtIDNo.Text = sl.Idno.ToString
                txtMobile.Text = sl.Mobile.ToString
                txtName.Text = sl.Name.ToString
                ddlModules.SelectedItem.Text = sl.Modules.ToString
                ddlOffice.SelectedValue = sl.office.ToString
                Image1.ImageUrl = sl.Avatar.ToString
                ddlDivision.SelectedValue = sl.department.ToString
                ddlPrevilege.SelectedValue = sl.Previlege.ToString
                ckActive.Checked = sl.Locked

                If ckActive.Checked Then
                    lblStatus.Text = "Status:<div class='pull-right'>" + "<span class='badge bg-green'>Active</span>" + "</div>"
                Else
                    lblStatus.Text = "Status:<div class='pull-right'>" + "<span class='badge bg-red'>Deactivated</span>" + "</div>"
                End If


            End If
            Dim lb As String = Me.Office.Text

            If lb = "CO" Then
                Me.Office.Text = "Central Office"
            ElseIf lb = "RO1" Then
                Me.Office.Text = "Region1"
            ElseIf lb = "RO2" Then
                Me.Office.Text = "Region2"
            ElseIf lb = "RO3" Then
                Me.Office.Text = "Region3"
            ElseIf lb = "RO4" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "RO5" Then
                Me.Office.Text = "Region5"
            ElseIf lb = "RO6" Then
                Me.Office.Text = "Region6"
            ElseIf lb = "RO7" Then
                Me.Office.Text = "Region7"
            ElseIf lb = "RO8" Then
                Me.Office.Text = "Region8"
            ElseIf lb = "RO9" Then
                Me.Office.Text = "Region9"
            ElseIf lb = "R10" Then
                Me.Office.Text = "Region10"
            ElseIf lb = "R11" Then
                Me.Office.Text = "Region11"
            ElseIf lb = "R12" Then
                Me.Office.Text = "Region12"
            ElseIf lb = "R13" Then
                Me.Office.Text = "Region13"
            ElseIf lb = "R4A" Then
                Me.Office.Text = "Region4A"
            ElseIf lb = "R4B" Then
                Me.Office.Text = "Region4B"
            End If


            ckActive.InputAttributes.Add("class", "minimal")
            Dim offt As String = Me.Office.Text.ToString.Trim()
            ' Me.ViewObligation()
            CountUSerActivity()
            ViewResponsibiltyCenter()
        End If
    End Sub

    Sub CountUSerActivity()

        Dim ca As New SeperateLogin
        ca = SeperateLogin.CountUserActivities(Name1.Text.Trim)
        NumberActivities.Text = ca.Name.ToString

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
            ReloadProfile()
        Catch ex As Exception
            MessageBox(ex.Message.ToString)
        End Try

    End Function


    Public Sub ViewResponsibiltyCenter() 
        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.GridOffice()
        ddlDivision.DataTextField = "Description"
        ddlDivision.DataValueField = "Code"
        Me.ddlDivision.DataSource = Ds.Tables(0)
        Me.ddlDivision.DataBind() 
    End Sub

    Protected Sub btnEditProfile_Click(sender As Object, e As EventArgs) Handles btnEditProfile.Click
        SeperateLogin.EditProfile(Request.QueryString("guid").ToString, txtEmail.Text, txtName.Text, txtIDNo.Text, ddlModules.SelectedItem.Text, ddlPrevilege.SelectedValue, ddlDivision.SelectedValue, DateTime.Now, ddlOffice.SelectedValue, txtMobile.Text, ckActive.Checked)

        MessageBox("Successfully Edited User Profile..")
        MultiView1.ActiveViewIndex = 1

    End Sub



    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        SeperateLogin.EditAvatar(guid.Text, UploadImage(FileUpload1).ToString)
        ReloadProfile()
    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        MultiView1.ActiveViewIndex = 1

         
    End Sub

    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ReloadProfile()
        MultiView1.ActiveViewIndex = 0
    End Sub



End Class
