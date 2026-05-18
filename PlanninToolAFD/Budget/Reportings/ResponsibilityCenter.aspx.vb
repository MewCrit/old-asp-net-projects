Imports System.Data

Partial Class Budget_Reportings_ResponsibilityCenter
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
        End If
        lbldate.Text = String.Format("{0: MMM, dd, yyyy}", System.DateTime.Now)
        lblMonth.Text = Request.QueryString("day1").ToString
        lblyear.Text = Request.QueryString("day2").ToString


        Dim getme As String = lblMonth.Text + " to " + lblyear.Text

        '   Me.lblNumberofObligations.Text = GridView1.Rows.Count.ToString
        LeftSignatory.Text = Request.QueryString("left").ToString
        RightSignatory.Text = Request.QueryString("right").ToString
        lblSource.Text = Request.QueryString("rcenter").ToString


        GetObligation()

        'HttpContext.Current.Response.Clear()
        'HttpContext.Current.Response.ClearHeaders()
        'HttpContext.Current.Response.ClearContent()
        'HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=Obligation_of_" + Request.QueryString("rcenter").ToString + " " + getme.ToString + ".xls")
        'HttpContext.Current.Response.ContentType = "application/ms-excel"

        'Dim sw As New IO.StringWriter()
        'Dim hw As New HtmlTextWriter(sw)
        'Panel1.RenderControl(hw)
        'Response.Write(sw.ToString())
        'Response.Flush()
        'Response.End()
    End Sub


    Dim AmountTotal As Decimal = 0
    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        Dim gv As New Reporting

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim meied As String = GridView1.DataKeys(e.Row.RowIndex).Value.ToString()
            Dim GVME As GridView = TryCast(e.Row.FindControl("gvView"), GridView)
            GVME.DataSource = Reporting.FetchMebaby(String.Format(gv.Advance.ToString, meied))
            GVME.DataBind()

            Dim getAmounts As Label = CType(e.Row.FindControl("lblTotal"), Label)

            AmountTotal += getAmounts.Text

        ElseIf e.Row.RowType = DataControlRowType.Footer Then

            Dim getAmountsFooter As Label = CType(e.Row.FindControl("lblAllAmountTotal"), Label)
            getAmountsFooter.Text = AmountTotal.ToString("#,##0.00")
        End If

    End Sub


    Sub GetObligation()


        Dim go As New Reporting
        Dim ds As DataSet = go.ExtractObligationRCenter(Office.Text.ToString, Request.QueryString("rcenter").ToString, Request.QueryString("day1").ToString, Request.QueryString("day2").ToString)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()



    End Sub


    Public Overrides Sub VerifyRenderingInServerForm(control As Control)

    End Sub

End Class
