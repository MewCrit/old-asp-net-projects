Imports System.Data


Partial Class Cashier_CashOnHand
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

        LoadCashonHand()

    End Sub



    Sub LoadCashonHand()

        Dim lc As New Reciept
        Dim ds As DataSet = lc.ViewCashonhands(Office.Text)
        gvCashOnHand.DataSource = ds.Tables(0)
        gvCashOnHand.DataBind()


    End Sub






    Protected Sub gvCashOnHand_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvCashOnHand.PageIndex = e.NewPageIndex
        LoadCashonHand()
    End Sub
End Class
