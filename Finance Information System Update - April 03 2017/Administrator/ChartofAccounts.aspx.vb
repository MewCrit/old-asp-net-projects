Imports System.Data


Partial Class Administrator_ChartofAccounts
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") IsNot Nothing Then
            Name.Text = Session("Name").ToString()
        Else
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If

        readCodes()
        readExpense()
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

        If ddlType.SelectedItem.Text = "MOOE" Then
            lblType.Text = "Maintenance Other Operating Expenses"
            lblType.ForeColor = Drawing.Color.Blue

        ElseIf ddlType.SelectedItem.Text = "PS" Then
            lblType.Text = "Personnal Service"
            lblType.ForeColor = Drawing.Color.Green

        ElseIf ddlType.SelectedItem.Text = "CO" Then
            lblType.Text = "Capital Outlay"
            lblType.ForeColor = Drawing.Color.Red

        End If


    End Sub


    Sub readCodes()

        Dim rc As New AllocationBudget
        Dim ds As DataSet = rc.ViewObjectsCodes(txtSearch.Text.Trim, ddlType.SelectedItem.Value.ToString.Trim, ddlClass.SelectedItem.Text)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()


    End Sub

    Sub readExpense() 
        Dim rc As New AllocationBudget
        Dim ds As DataSet = rc.ViewExpenditureCodes
        GridView2.DataSource = ds.Tables(0)
        GridView2.DataBind()  
    End Sub
     
    Protected Sub ddlClass_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlClass.SelectedIndexChanged
        readCodes()
    End Sub


End Class
