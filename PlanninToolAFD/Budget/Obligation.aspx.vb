Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls
Imports System.Drawing
Imports System.IO
Imports OfficeOpenXml
Partial Class Budget_Obligation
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

            Dim offt As String = Me.Office.Text.ToString.Trim()
           
        End If 

        If Not Page.IsPostBack Then
            GenerateYear()
            ViewObligationNow
            TOTALZ()
        End If


    End Sub


    Protected Sub Search_TextChanged(sender As Object, e As EventArgs) Handles Search.TextChanged
        SearchObligation()

    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        SearchObligation()
    End Sub
    Protected Sub ddlFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFilter.SelectedIndexChanged
        SearchObligation()
    End Sub
    Protected Sub ddlyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlyear.SelectedIndexChanged
        SearchObligation()
    End Sub

    Protected Sub btnGetDateRange_Click(sender As Object, e As EventArgs) Handles btnGetDateRange.Click
        SearchObligationDate()
    End Sub

    Sub SearchObligation()

        Dim mr As New Obligation
        Dim ds As DataSet = mr.AdvanceSearching(Me.Search.Text.Trim, Me.ddlFilter.SelectedValue, Me.ddlyear.SelectedItem.Text, Office.Text.ToString.Trim())
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()

    End Sub


    Sub ViewObligationNow()

        Dim mr As New Obligation
        Dim ds As DataSet = mr.AdvanceSearchingNow(Me.Search.Text.Trim, Me.ddlFilter.SelectedValue, Me.ddlyear.SelectedItem.Text, Office.Text.ToString.Trim())
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()


    End Sub

    Sub SearchObligationDate()

        Dim mr As New Obligation
        Dim ds As DataSet = mr.GetObligationDateRange(Me.Search.Text.Trim, Me.ddlFilter.SelectedValue, Me.ddlyear.SelectedItem.Text, Office.Text.ToString.Trim(), txtDate1.Text, txtDate2.Text)
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()

    End Sub

    Protected Sub ddlAllocationYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAllocationYear.SelectedIndexChanged
        TOTALZ()
        mpStat.Show()
    End Sub

    Sub GenerateYear()
        ddlyear.Items.Add("")
        ddlAllocationYear.Items.Add("")
        For i As Integer = 2015 To Year(Now)
            ddlyear.Items.Add(i.ToString)
            ddlAllocationYear.Items.Add(i.ToString)
        Next
        ddlYear.SelectedValue = Year(Now).ToString
        ddlAllocationYear.SelectedValue = Year(Now).ToString


    End Sub

    Protected Sub OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVObligations.PageIndex = e.NewPageIndex
        Me.SearchObligation()
    End Sub


    Protected Sub GVT_RowDataBound(sender As Object, e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GVT.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            If e.Row.Cells(0).Text = "PS" Then
                CType(e.Row.FindControl("lblexpclass"), Label).ForeColor = Color.Green
                CType(e.Row.FindControl("lblexpclass"), Label).Font.Bold = True
            ElseIf e.Row.Cells(0).Text = "MOOE" Then
                CType(e.Row.FindControl("lblexpclass"), Label).ForeColor = Color.Blue
                CType(e.Row.FindControl("lblexpclass"), Label).Font.Bold = True
            ElseIf e.Row.Cells(0).Text = "CO" Then
                CType(e.Row.FindControl("lblexpclass"), Label).ForeColor = Color.Red
                CType(e.Row.FindControl("lblexpclass"), Label).Font.Bold = True
            ElseIf e.Row.Cells(0).Text = "SUM" Then
                CType(e.Row.FindControl("lblexpclass"), Label).ForeColor = Color.Black
                CType(e.Row.FindControl("lblexpclass"), Label).Text = "Total:"

            End If
        End If
    End Sub

   
    Protected Sub GVObligations_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(0).Text = "PS" Then
                e.Row.Cells(0).Text = "<span class='badge bg-green'>PS</span>"
            ElseIf e.Row.Cells(0).Text = "MOOE" Then
                e.Row.Cells(0).Text = "<span class='badge bg-blue'>MOOE</span>"
            ElseIf e.Row.Cells(0).Text = "CO" Then
                e.Row.Cells(0).Text = "<span class='badge bg-red'>CO</span>"

            End If
          
            
            lblObligationGuid.Text = e.Row.Cells(6).Text

        End If
    End Sub
    

    Protected Sub GVObligations_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "ViewExpense" Then
           
            Dim ve As New Obligation
            Dim ds As DataSet = ve.GetExpenses(e.CommandArgument)
            GVExpenses.DataSource = ds.Tables(0)
            GVExpenses.DataBind()
             
            Dim getSum As Decimal = 0
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow) 
            Dim totalDecimal As Decimal = CType(row.Cells(4).Text, Decimal)
             
            getSum += totalDecimal
            GVExpenses.FooterRow.Cells(3).Text = "<b>Total<b/>"
            GVExpenses.FooterRow.Cells(3).HorizontalAlign = HorizontalAlign.Right
            GVExpenses.FooterRow.Cells(4).Text = "<b>" + getSum.ToString("#,##0.00") + "<b/>"
             
            lblexpensecount.Text = GVExpenses.Rows.Count.ToString


            Dim ds1 As DataSet = ve.GetDocuments(e.CommandArgument)
            GVDocuments.DataSource = ds1.Tables(0)
            GVDocuments.DataBind() 
            lblprcount.Text = GVDocuments.Rows.Count.ToString 
            mpExpenses.Show()
              
            'ElseIf e.CommandName = "Generate" Then 
          
        End If


         
    End Sub

    Protected Sub GVObligations_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVObligations.SelectedIndexChanged
        Response.Redirect("DisplayObligation.aspx?guid=" + GVObligations.SelectedValue.ToString)
    End Sub

    Public Sub TOTALZ()

        Dim rm As New Obligation
        Dim ds As DataSet = rm.SumEXP(Office.Text.ToString.Trim(), Me.ddlAllocationYear.SelectedValue)
        GVT.DataSource = ds.Tables(0)
        GVT.DataBind()

    End Sub
     
    

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        Dim pck As New Reporting
        Response.BinaryWrite(pck.GenerateCVSSM(lblObligationGuid.Text).GetAsByteArray())
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        Response.AddHeader("content-disposition", "attachment;  filename=Obligation-" + Guid.NewGuid.ToString + ".xlsx")

    End Sub



End Class
