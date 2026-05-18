Imports System.Data
 
Partial Class Budget_BudgetReport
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
            LoadLeftSignatory()
            LoadRightSignatory()
            ViewResponsibiltyCenter()
            GenerateYear()

        End If

     
    End Sub



    Sub LoadLeftSignatory()

        Dim lls As New Signatories
        Dim ds As DataSet = lls.GetAllSignatoryLeft(Unit.Text.Trim, Office.Text)
        ddlSignatoryLeft.DataTextField = "Name"
        ddlSignatoryLeft.DataSource = ds.Tables(0)
        ddlSignatoryLeft.DataBind()

    End Sub

   



    Sub LoadRightSignatory()

        Dim lls As New Signatories
        Dim ds As DataSet = lls.GetAllSignatoryRight(Unit.Text.Trim, Office.Text)
        ddlSignatoryRight.DataTextField = "Name"
        ddlSignatoryRight.DataSource = ds.Tables(0)
        ddlSignatoryRight.DataBind()

    End Sub


    Protected Sub lnk1_Click(sender As Object, e As EventArgs) Handles lnk1.Click
        mpReportModal.Show() 
        lbltitle.Text = "Extract Obligation Report"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False
        ddlYear.Visible = False
    End Sub

    Protected Sub lnk2_Click(sender As Object, e As EventArgs) Handles lnk2.Click
        mpReportModal.Show() 
        lbltitle.Text = "Extract Obligation Report of Personnel Service"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False
        ddlYear.Visible = False
    End Sub

    Protected Sub lnk3_Click(sender As Object, e As EventArgs) Handles lnk3.Click
        mpReportModal.Show()
        lbltitle.Text = "Extract Obligation Report of Maintenance Other Operating Expenses"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False
        ddlYear.Visible = False
    End Sub

    Protected Sub lnk4_Click(sender As Object, e As EventArgs) Handles lnk4.Click
        mpReportModal.Show()
        lbltitle.Text = "Extract Obligation Report of Capital Outlay"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False
        ddlYear.Visible = False
    End Sub

    'Protected Sub btSourceDocuments_Click(sender As Object, e As EventArgs) Handles btSourceDocuments.Click
    '    mpReportModal.Show()
    '    lbltitle.Text = "Obligation Report per Source Documents"
    '    ddlSourceDocuments.Visible = True
    '    ddlResponsibilityCenter.Visible = False
    '    ddlYear.Visible = False
    'End Sub


    Protected Sub btnResponibilityCenter_Click(sender As Object, e As EventArgs) Handles btnResponibilityCenter.Click
        mpReportModal.Show()
        lbltitle.Text = "Responsibility Center obligation"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = True
        ddlYear.Visible = False
    End Sub


     
    Protected Sub btnBUR_Click(sender As Object, e As EventArgs) Handles btnBUR.Click
        mpReportModal.Show()
        ddlSourceDocuments.Visible = True
        lbltitle.Text = "Budget Utilization Rate"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False

    End Sub



    Protected Sub btnYear_Click(sender As Object, e As EventArgs) Handles btnYear.Click
        mpReportModal.Show()
        lbltitle.Text = "Yearly Obligation"
         
        ddlYear.Visible = True
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False

    End Sub


    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        If lbltitle.Text = "Extract Obligation Report" Then
            Response.Redirect("Reportings/ExtractAll.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text)
        ElseIf lbltitle.Text = "Extract Obligation Report of Personnel Service" Then
            Response.Redirect("Reportings/PS.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text)
        ElseIf lbltitle.Text = "Extract Obligation Report of Maintenance Other Operating Expenses" Then
            Response.Redirect("Reportings/MOOE.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text)
        ElseIf lbltitle.Text = "Extract Obligation Report of Capital Outlay" Then
            Response.Redirect("Reportings/CO.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text)


        ElseIf lbltitle.Text = "Obligation Report per Source Documents" Then
            Response.Redirect("Reportings/Documents.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text + "&doc=" + ddlSourceDocuments.SelectedItem.Text)

        ElseIf lbltitle.Text = "Responsibility Center obligation" Then
            Response.Redirect("Reportings/ResponsibilityCenter.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text + "&rcenter=" + ddlResponsibilityCenter.SelectedValue.ToString)

        ElseIf lbltitle.Text = "Yearly Obligation" Then
            Response.Redirect("Reportings/YearObligate.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text + "&left=" + ddlSignatoryLeft.SelectedItem.Text + "&right=" + ddlSignatoryRight.SelectedItem.Text + "&year=" + ddlYear.SelectedValue.ToString)

        End If
         
    End Sub
 
    Public Sub ViewResponsibiltyCenter()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.ViewDDlOffice()  
        Me.ddlResponsibilityCenter.DataSource = Ds.Tables(0)
        Me.ddlResponsibilityCenter.DataTextField = "Description"
        Me.ddlResponsibilityCenter.DataValueField = "Code"
        Me.ddlResponsibilityCenter.DataBind()


    End Sub


    Sub GenerateYear()
        ddlYear.Items.Add("")
        For i As Integer = 2015 To Year(Now.AddYears(2))
            ddlYear.Items.Add(i.ToString)
        Next
        ddlYear.SelectedValue = Year(Now)

    End Sub


End Class

