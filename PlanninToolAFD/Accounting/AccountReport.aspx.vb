Imports System.Data

Partial Class Accounting_AccountReport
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
        End If

        If Not Page.IsPostBack Then
            LoadLeftSignatory()
            LoadRightSignatory()
        End If


    End Sub


    Protected Sub lnk1_Click(sender As Object, e As EventArgs) Handles lnk1.Click
        lbltitle.Text = "Extract Disbursement"
        Me.mpReportModal.Show()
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

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        If lbltitle.Text = "Extract Disbursement" Then 
            Response.Redirect("Reports/Disbursements.aspx?day1=" + txtd1.Text + "&day2=" + txtd2.Text)

        End If


    End Sub



End Class
