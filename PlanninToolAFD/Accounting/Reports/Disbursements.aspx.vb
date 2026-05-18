Imports System.Data

Partial Class Accounting_Reports_Disbursements
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") IsNot Nothing Then
            lblreportedby.Text = Session("Name").ToString()
        Else
            Response.Redirect("~/Reportings/LoginPage.aspx")
        End If

        If Not Page.IsPostBack Then
            Dim sl As New SeperateLogin
            sl = SeperateLogin.UserProf(Session("Name").ToString)
            If Not sl.Name Is Nothing Then
                Me.Email.Text = sl.Email.ToString
                Me.Unit.Text = sl.department.ToString
                Me.Office.Text = sl.office.ToString
                Me.Date.Text = sl.DateRegistered.ToString

            End If
            Dim lb As String = Office.Text.ToString.Trim()

            If lb = "CO" Then
                Me.Office.Text = "Central Office"
            ElseIf lb = "RO1" Then
                Me.Office.Text = "Region1"
            ElseIf lb = "RO2" Then
                Me.Office.Text = "Region2"
            ElseIf lb = "RO3" Then
                Me.Office.Text = "Region3"
            ElseIf lb = "RO4" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "RO5" Then
                Me.Office.Text = "Region5"
            ElseIf lb = "RO6" Then
                Me.Office.Text = "Region6"
            ElseIf lb = "RO7" Then
                Me.Office.Text = "Region7"
            ElseIf lb = "RO8" Then
                Me.Office.Text = "Region8"
            ElseIf lb = "RO9" Then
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
            End If
        End If


        ReadDisbursement()
        lblDateExtracted.Text = "Date Generated: " + System.DateTime.Now

        HttpContext.Current.Response.Clear()
        HttpContext.Current.Response.ClearHeaders()
        HttpContext.Current.Response.ClearContent()
        HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=Disbursement.xls")
        HttpContext.Current.Response.ContentType = "application/ms-excel"

        Dim sw As New IO.StringWriter()
        Dim hw As New HtmlTextWriter(sw)
        Panel1.RenderControl(hw)
        Response.Write(sw.ToString())
        Response.Flush()
        Response.End()
         
    End Sub


    Dim AmountTotal As Decimal = 0
    Dim DeductAmountTotal As Decimal = 0
    Dim FinalTotal As Decimal = 0

    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs) Handles GridView1.RowDataBound

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim lblGrossAmount As Label = CType(e.Row.FindControl("lblGrossAmount"), Label)
            Dim lblDeductAmount As Label = CType(e.Row.FindControl("lblDeductAmount"), Label)
            Dim lblDisAmountTotal As Label = CType(e.Row.FindControl("lblDisAmountTotal"), Label)

            AmountTotal += CType(lblGrossAmount.Text, Decimal)
            DeductAmountTotal += CType(lblDeductAmount.Text, Decimal)
            FinalTotal += CType(lblDisAmountTotal.Text, Decimal)

        ElseIf e.Row.RowType = DataControlRowType.Footer Then
             
            Dim lbltotal1 As Label = CType(e.Row.FindControl("lbltotal1"), Label)
            Dim lbltotal2 As Label = CType(e.Row.FindControl("lbltotal2"), Label)
            Dim lbltotal3 As Label = CType(e.Row.FindControl("lbltotal3"), Label)

            lbltotal1.Text = AmountTotal.ToString("#,##0.00")
            lbltotal2.Text = DeductAmountTotal.ToString("#,##0.00")
            lbltotal3.Text = FinalTotal.ToString("#,##0.00")


        End If
         

    End Sub



    Sub ReadDisbursement()
         
        Dim rd As New Reporting
        Dim ds As DataSet = rd.ExtractDisbursement(Request.QueryString("day1").ToString, Request.QueryString("day2").ToString, Office.Text.ToString)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()

    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(control As Control)

    End Sub

End Class
