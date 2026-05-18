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
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString

            End If
           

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

        mpReportModal.Show()
    End Sub

    Protected Sub btnPrintChecks_Click(sender As Object, e As EventArgs) Handles btnPrintChecks.Click
        lbltitle.Text = "Checks"

        mpReportModal.Show()
    End Sub

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        Dim pck As New Reporting
        Response.BinaryWrite(pck.ADVICEofChecks(ddlAccountName.SelectedItem.Text, txtd1.Text, txtd2.Text).GetAsByteArray())
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=ADVICE_List-" + Guid.NewGuid.ToString + ".xlsx")

    End Sub

   
End Class
