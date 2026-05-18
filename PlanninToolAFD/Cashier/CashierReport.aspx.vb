Imports System.Data

Partial Class Cashier_CashierReport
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

            Dim offt As String = Me.Office.Text.ToString.Trim()

        End If
        If Not Page.IsPostBack Then
            GetAccountName()
        End If

    End Sub

     
    Sub GetAccountName()

        Dim ga As New Reporting
        Dim ds As DataSet = ga.GetAccountNames
        ddlAccountName.DataTextField = "AccountName"
        ddlAccountName.DataSource = ds.Tables(0)
        ddlAccountName.DataBind()
    End Sub
     
    'Protected Sub AdaReport_Click(sender As Object, e As EventArgs) Handles AdaReport.Click
    '    Response.Redirect("Report/Ada.aspx?d1=" + Ada1.Text + "&d2=" + Ada2.Text + "&aname=" + ddlAccountName.SelectedItem.Text)
    'End Sub
     
    Protected Sub lnk1_Click(sender As Object, e As EventArgs) Handles lnk1.Click
        lbltitle.Text = "Release / Check Issuances"
        ddlModeofPayment.Visible = True
        mpReportModal.Show()
    End Sub

    Protected Sub btnPrintChecks_Click(sender As Object, e As EventArgs) Handles btnPrintChecks.Click
        lbltitle.Text = "Checks"
        ddlModeofPayment.Visible = False
        mpReportModal.Show()
    End Sub

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        If lbltitle.Text = "Release / Check Issuances" Then
            Response.Redirect("Report/Release.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&acc=" + ddlAccountName.SelectedItem.Text + "&mp=" + ddlModeofPayment.SelectedItem.Text)

        ElseIf lbltitle.Text = "Checks" Then
            Response.Redirect("Report/Checks.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&acc=" + ddlAccountName.SelectedItem.Text)
        End If

    End Sub

   
End Class
