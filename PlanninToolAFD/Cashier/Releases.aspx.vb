Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Drawing
Partial Class Cashier_Releases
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

            Me.GenerateYear()

            Me.AllNAll()

            Dim offt As String = Me.Office.Text.ToString.Trim()
  

        End If



    End Sub

    
    Public Sub ViewDisbursementVouchers()
        Dim dsx As New Disbursement
        Dim ds As DataSet = dsx.ViewDisbursementVouchers(Me.Search.Text.Trim, Office.Text.ToString.Trim(), ddlyear.SelectedValue)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
    End Sub

    Public Sub ViewDisbursementVouchersRange()
        Dim dsx As New Disbursement
        Dim ds As DataSet = dsx.ViewDisbursementVouchersDateRange(Me.Search.Text.Trim, Office.Text.ToString.Trim(), ddlyear.SelectedValue, txtDate1.Text, txtDate2.Text)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
    End Sub

    Sub GenerateYear()
        ddlyear.Items.Add("")
        For i As Integer = 2015 To Year(Now.AddYears(2))
            ddlyear.Items.Add(i.ToString)
            ddlReleaseYear.Items.Add(i.ToString)
        Next

        ddlReleaseYear.SelectedValue = Year(Now)

    End Sub


    Protected Sub OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

        For Each row As GridViewRow In GridView1.Rows
            If row.RowIndex = GridView1.SelectedIndex Then
                row.BackColor = ColorTranslator.FromHtml("#A1DCF2")
                row.ToolTip = String.Empty
            Else
                row.BackColor = ColorTranslator.FromHtml("#FFFFFF")
                row.ToolTip = "Click to select this row."
            End If
        Next

        Response.Redirect("Release.aspx?guid=" + GridView1.SelectedValue.ToString)
 

    End Sub
      
    Protected Sub OnRowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes("onclick") = Page.ClientScript.GetPostBackClientHyperlink(Me.GridView1, "Select$" & e.Row.RowIndex)
            e.Row.ToolTip = "Click to select this row"


            If e.Row.Cells(3).Text = "MDS Check" Then
                e.Row.Cells(3).Text = "<span class='badge bg-green'>Mds Check</span>"
            ElseIf e.Row.Cells(3).Text = "ADA" Then
                e.Row.Cells(3).Text = "<span class='badge bg-red'>ADA</span>"
            Else
                e.Row.Cells(3).Text = "<span class='badge bg-blue'>Commercial Check</span>"

            End If


        End If

    End Sub

    Protected Sub OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GridView1.PageIndex = e.NewPageIndex
        Me.ViewDisbursementVouchers()
    End Sub


    Private Sub MessageBox(ByVal msg As String)

        Dim sb As New StringBuilder()
        sb.Append("alert('")
        sb.Append(msg.Replace(vbLf, "\n").Replace(vbCr, "").Replace("'", "\'"))
        sb.Append("');")
        ScriptManager.RegisterStartupScript(Me.Page, Me.[GetType](), "showalert", sb.ToString(), True)

    End Sub

    Public Sub SearchS()

        Dim mr As New Disbursement
        mr.DisburseCN = Search.Text
        mr.Payee = Search.Text
        Dim ds As DataSet = mr.SearchRes(mr, Office.Text.ToString.Trim())
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()

    End Sub


    Sub AllNAll()

        Dim ana As New Disbursement
        Dim ds As DataSet = ana.AllRes(Office.Text, ddlReleaseYear.SelectedValue)
        GVT.DataSource = ds.Tables(0)
        GVT.DataBind()

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ViewDisbursementVouchers()
        ' Me.SearchS()
        'Me.GridView1.Visible = True
    End Sub

     
  

    Protected Sub ddlyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlyear.SelectedIndexChanged
        ViewDisbursementVouchers()
    End Sub


    'Protected Sub ddlPayment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlPayment.SelectedIndexChanged
    '    ViewDisbursementVouchers()

    'End Sub

    Protected Sub btnDateRange_Click(sender As Object, e As EventArgs) Handles btnDateRange.Click
        ViewDisbursementVouchersRange()
    End Sub


    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        Response.Redirect("NewRelease.aspx")
    End Sub

    Protected Sub ddlReleaseYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlReleaseYear.SelectedIndexChanged
        AllNAll()
        mp2.Show()
    End Sub
End Class
