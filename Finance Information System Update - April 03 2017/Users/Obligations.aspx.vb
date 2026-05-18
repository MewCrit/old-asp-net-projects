Imports System.Data

Partial Class Users_Obligations
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") Is Nothing Then
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If


        If Not Page.IsPostBack Then

            Dim up As New SeperateLogin
            up = SeperateLogin.UserEmployeeProfile(Session("Name").ToString)

            lblOffice.Value = up.Modules.ToString 
            lblTitle.Text = up.department.ToString
            lblDepartment.Value = up.OfficeCode.ToString

        End If

   
 
        'Retrievings 

        If Not Page.IsPostBack Then
            GenerateYear()
            ViewObligation()

        End If


    End Sub


    Sub GenerateYear()

        ddlYear.Items.Add("")
        For i As Integer = 2015 To Year(Now.AddYears(2))
            ddlYear.Items.Add(i.ToString)
        Next

        ddlYear.SelectedValue = Year(Now).ToString


    End Sub
     

    Public Sub ViewObligation()
        Dim vo As New MyObligation
        Dim ds As DataSet = vo.AdvanceSearching(Me.txtSearch.Text.Trim, ddlType.SelectedValue, ddlYear.SelectedItem.Text, lblDepartment.Value)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
    End Sub


    Protected Sub OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GridView1.PageIndex = e.NewPageIndex
        Me.ViewObligation()
    End Sub

    Protected Sub OnRowDataBound(sender As Object, e As GridViewRowEventArgs)

        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    e.Row.Attributes("onclick") = Page.ClientScript.GetPostBackClientHyperlink(Me.GridView1, "Select$" & e.Row.RowIndex)
        '    e.Row.ToolTip = "Click to select this row"
        'End If

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(1).Text.Trim = "CO" Then
                e.Row.Cells(1).Text = "<span class='badge bg-red'>CO</span>"
            ElseIf e.Row.Cells(1).Text.Trim = "PS" Then
                e.Row.Cells(1).Text = "<span class='badge bg-green'>PS</span>"
            ElseIf e.Row.Cells(1).Text.Trim = "MOOE" Then
                e.Row.Cells(1).Text = "<span class='badge bg-blue'>MOOE</span>"
            End If
        End If

    End Sub



    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Response.Redirect("ViewObligation.aspx?guid=" + GridView1.SelectedValue.ToString)
    End Sub

      


    Protected Sub ddlType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlType.SelectedIndexChanged
        ViewObligation()
    End Sub

    Protected Sub ddlYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlYear.SelectedIndexChanged
        ViewObligation()

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ViewObligation()

    End Sub
End Class
