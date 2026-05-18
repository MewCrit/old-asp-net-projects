Imports System.Data


Partial Class Administrator_Users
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
                Me.Email.Text = sl.Email.ToString
                Me.Unit.Text = sl.Modules.ToString
                Me.Office.Text = sl.office.ToString
                Me.Date.Text = sl.DateRegistered.ToString

            End If

            Dim lb As String = Office.Text.ToString.Trim()
            ddlOffice.SelectedValue = lb.ToString
            If lb = "CO" Then
                Me.Office.Text = "Central Office"
            ElseIf lb = "R01" Then
                Me.Office.Text = "Region1"
            ElseIf lb = "R02" Then
                Me.Office.Text = "Region2"
            ElseIf lb = "R03" Then
                Me.Office.Text = "Region3"
            ElseIf lb = "R4A" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "R4B" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "R05" Then
                Me.Office.Text = "Region5"
            ElseIf lb = "R06" Then
                Me.Office.Text = "Region6"
            ElseIf lb = "R07" Then
                Me.Office.Text = "Region7"
            ElseIf lb = "R08" Then
                Me.Office.Text = "Region8"
            ElseIf lb = "R09" Then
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
            ElseIf lb = "NCR" Then
                Me.Office.Text = "National Capital Region"
            ElseIf lb = "CAR" Then
                Me.Office.Text = "Cordillera Administrative Region"
            ElseIf lb = "NIR" Then
                Me.Office.Text = "Negros Island Region"
            End If
        End If

        If Not Page.IsPostBack Then 
            LoadUsers()
            ViewResponsibiltyCenter()
         End If

    End Sub


    Sub LoadUsers()

        Dim lu As New SeperateLogin
        Dim ds As DataSet = lu.ViewBudg
        DVMembers.DataSource = ds.Tables(0)
        DVMembers.DataBind() 
    End Sub


    Public Sub ViewResponsibiltyCenter()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.GridOffice()
        ddlUnit.DataTextField = "Description"
        ddlUnit.DataValueField = "Code"
        Me.ddlUnit.DataSource = Ds.Tables(0)
        Me.ddlUnit.DataBind()


    End Sub

     
    Protected Sub DVMembers_ItemCommand(source As Object, e As DataListCommandEventArgs)

        If e.CommandName = "GetValue" Then
            Response.Redirect("ViewMember.aspx?guid=" + e.CommandArgument.ToString)

        End If

    End Sub



    Protected Sub btnAddMember_Click(sender As Object, e As EventArgs) Handles btnAddMember.Click

        Try
            Dim pass As String = "1234567890"
            Dim defaultImage As String = "~/Budget/avatar/DENR_Logo.png"
            Dim ID As String = ("EMB-" + txtID.Text)

            SeperateLogin.InsertProfile(Guid.NewGuid.ToString, txtEmail.Text, SeperateLogin.Encryption(pass), txtName.Text, ddlOffice.SelectedValue, ID.ToString, ddlDepartment.SelectedItem.Text, defaultImage, txtMobile.Text, ddlPrevilege.SelectedItem.Text, ddlUnit.SelectedValue, Now, 1)

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
             sb.Append(" <i class='icon fa fa-check'></i> Successfully Added new member to EMB Finance System")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
            LoadUsers()
        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <h4> <i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + "</h4>")
             sb.Append("</div>")

            Literal1.Text = sb.ToString
        End Try


    End Sub



    Protected Sub DVMembers_ItemDataBound(sender As Object, e As DataListItemEventArgs)
 
        Dim lblStatus As Label = CType(e.Item.FindControl("lblStatus"), Label)

        If lblStatus.Text = "True" Then
            lblStatus.Text = "<span class='badge bg-green'>Active</span>"
        Else
            lblStatus.Text = "<span class='badge bg-red'>Deactivated</span>"
        End If 

    End Sub


End Class
