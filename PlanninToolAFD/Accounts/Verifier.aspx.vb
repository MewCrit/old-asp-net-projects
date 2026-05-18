Imports System.Web.UI.HtmlControls

Partial Class Accounts_Verifier
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Session("Name") IsNot Nothing Then
            lblEmail.Text = Session("Name").ToString()
        Else
            Response.Redirect("LoginPage.aspx")
        End If

        If Not Page.IsPostBack Then
            Dim sl As New SeperateLogin
            sl = SeperateLogin.UserProf(Session("Name").ToString)
            If Not sl.Name Is Nothing Then
                lblEmail.Text = sl.Email.ToString
                lbldepartment.Text = sl.Modules.ToString
            End If

            Dim bdg As String = lbldepartment.Text.ToString.Trim()

            If bdg = "Budget" Then
                Response.Redirect("~/Budget/Obligation.aspx?user=" + Session("Name").ToString)
            ElseIf bdg = "Accounting" Then
                Response.Redirect("~/Accounting/Disbursement.aspx?user=" + Session("Name").ToString)
            ElseIf bdg = "Cashier" Then
                Response.Redirect("~/Cashier/BankAccounts.aspx?user=" + Session("Name").ToString)
            ElseIf bdg = "Property" Then
                Response.Redirect("~/PropertyPurchase/PurchaseRequest.aspx?user=" + Session("Name").ToString)
            ElseIf bdg = "Planning" Then
                Response.Redirect("~/Planning/InternalAllocation.aspx?user=" + Session("Name").ToString)
            ElseIf bdg = "Administrator" Then
                Response.Redirect("~/Administrator/Users.aspx?user=" + Session("Name").ToString)
                'ElseIf bdg = "Common-User" Then
                '    Response.Redirect("~/Users/Home.aspx?user=" + Session("Name").ToString)
            Else
                Response.Redirect("Login.aspx")

            End If
        End If

    End Sub




End Class
