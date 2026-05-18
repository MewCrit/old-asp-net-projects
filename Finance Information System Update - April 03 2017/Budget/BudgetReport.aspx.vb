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
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString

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

    'Protected Sub lnk2_Click(sender As Object, e As EventArgs) Handles lnk2.Click
    '    mpReportModal.Show() 
    '    lbltitle.Text = "Extract Obligation Report of Personnel Service"
    '    ddlSourceDocuments.Visible = False
    '    ddlResponsibilityCenter.Visible = False
    '    ddlYear.Visible = False
    'End Sub

    'Protected Sub lnk3_Click(sender As Object, e As EventArgs) Handles lnk3.Click
    '    mpReportModal.Show()
    '    lbltitle.Text = "Extract Obligation Report of Maintenance Other Operating Expenses"
    '    ddlSourceDocuments.Visible = False
    '    ddlResponsibilityCenter.Visible = False
    '    ddlYear.Visible = False
    'End Sub

    'Protected Sub lnk4_Click(sender As Object, e As EventArgs) Handles lnk4.Click
    '    mpReportModal.Show()
    '    lbltitle.Text = "Extract Obligation Report of Capital Outlay"
    '    ddlSourceDocuments.Visible = False
    '    ddlResponsibilityCenter.Visible = False
    '    ddlYear.Visible = False
    'End Sub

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



    'Protected Sub btnYear_Click(sender As Object, e As EventArgs) Handles btnYear.Click
    '    mpReportModal.Show()
    '    lbltitle.Text = "Yearly Obligation"

    '    ddlYear.Visible = True
    '    ddlSourceDocuments.Visible = False
    '    ddlResponsibilityCenter.Visible = False

    'End Sub


    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        If lbltitle.Text = "Extract Obligation Report" Then
            Dim pck As New Reporting
            Response.BinaryWrite(pck.GenerateObligationList(txtd1.Text, txtd2.Text).GetAsByteArray())
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            Response.AddHeader("content-disposition", "attachment;  filename=Obligation_List-" + Guid.NewGuid.ToString + ".xlsx")


        End If


        If lbltitle.Text = "Allocation DBM" Then

            Dim pck As New Reporting
            Response.BinaryWrite(pck.GenerateDBMAllocation(txtd1.Text, txtd2.Text).GetAsByteArray())
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            Response.AddHeader("content-disposition", "attachment;  filename=dbm_Allocation-" + Guid.NewGuid.ToString + ".xlsx")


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


    Protected Sub lnk2_Click(sender As Object, e As EventArgs) Handles lnk2.Click
        mpReportModal.Show()
        lbltitle.Text = "Allocation DBM"
        ddlSourceDocuments.Visible = False
        ddlResponsibilityCenter.Visible = False

        ddlYear.Visible = False
    End Sub




End Class

