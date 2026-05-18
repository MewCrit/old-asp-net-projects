Imports System.Data
Imports NumericCurrencyWord

Partial Class Cashier_Report_Checks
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
                Modulz.Text = sl.Modules.ToString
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
        GetChecks()
    End Sub


    Sub GetChecks()

        Dim gc As New Reporting
        Dim ds As DataSet = gc.GetAllChecks(Request.QueryString("day1").ToString, Request.QueryString("day2").ToString, Request.QueryString("acc").ToString, Office.Text.Trim)
        Repeater1.DataSource = ds.Tables(0)
        Repeater1.DataBind()

    End Sub



    Protected Sub Repeater1_ItemDataBound(sender As Object, e As RepeaterItemEventArgs)

        Dim lblAmount As Label = CType(e.Item.FindControl("lblAmount"), Label)
        Dim lblAmount2 As Label = CType(e.Item.FindControl("lblAmount2"), Label)
        Dim lblAmount3 As Label = CType(e.Item.FindControl("lblAmount3"), Label)


        Dim lblFundCode As Label = CType(e.Item.FindControl("lblFundCode"), Label)
        Dim lblFundCode2 As Label = CType(e.Item.FindControl("lblFundCode2"), Label)
        Dim lblFundCode3 As Label = CType(e.Item.FindControl("lblFundCode3"), Label)


        Dim ao As New NumericCurrencyToWord

        lblAmount.Text = ao.Convert(lblAmount.Text, "Peso", "Centavo").ToUpper
        lblAmount2.Text = ao.Convert(lblAmount2.Text, "Peso", "Centavo").ToUpper
        lblAmount3.Text = ao.Convert(lblAmount3.Text, "Peso", "Centavo").ToUpper


        If lblFundCode.Text.Contains("101") And lblFundCode2.Text.Contains("101") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "101"
            lblFundCode2.Text = "101"
            lblFundCode3.Text = "101"
        ElseIf lblFundCode.Text.Contains("102") And lblFundCode2.Text.Contains("102") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "102"
            lblFundCode2.Text = "102"
            lblFundCode3.Text = "102"

        ElseIf lblFundCode.Text.Contains("103") And lblFundCode2.Text.Contains("103") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "103"
            lblFundCode2.Text = "103"
            lblFundCode3.Text = "103"
        ElseIf lblFundCode.Text.Contains("104") And lblFundCode2.Text.Contains("104") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "104"
            lblFundCode2.Text = "104"
            lblFundCode3.Text = "104"
        ElseIf lblFundCode.Text.Contains("105") And lblFundCode2.Text.Contains("105") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "105"
            lblFundCode2.Text = "105"
            lblFundCode3.Text = "105"
        ElseIf lblFundCode.Text.Contains("106") And lblFundCode2.Text.Contains("106") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "106"
            lblFundCode2.Text = "106"
            lblFundCode3.Text = "106"
        ElseIf lblFundCode.Text.Contains("107") And lblFundCode2.Text.Contains("107") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "107"
            lblFundCode2.Text = "107"
            lblFundCode3.Text = "107"
        ElseIf lblFundCode.Text.Contains("108") And lblFundCode2.Text.Contains("108") And lblFundCode3.Text.Contains("101") Then
            lblFundCode.Text = "108"
            lblFundCode2.Text = "108"
            lblFundCode3.Text = "108"
        End If
         

        Dim lblRight As Label = CType(e.Item.FindControl("lblRight"), Label)
        Dim lbleft As Label = CType(e.Item.FindControl("lblLeft"), Label)
        Dim lblDesignationRight As Label = CType(e.Item.FindControl("lblDesignationRight"), Label)
        Dim lblDesignationLeft As Label = CType(e.Item.FindControl("lblDesignationLeft"), Label)

        Dim lblRight2 As Label = CType(e.Item.FindControl("lblRight2"), Label)
        Dim lbleft2 As Label = CType(e.Item.FindControl("lbleft2"), Label)
        Dim lblDesignationRight2 As Label = CType(e.Item.FindControl("lblDesignationRight2"), Label)
        Dim lblDesignationLeft2 As Label = CType(e.Item.FindControl("lblDesignationLeft2"), Label) 

        Dim lblRight3 As Label = CType(e.Item.FindControl("lblRight3"), Label)
        Dim lbleft3 As Label = CType(e.Item.FindControl("lbleft3"), Label)
        Dim lblDesignationRight3 As Label = CType(e.Item.FindControl("lblDesignationRight3"), Label)
        Dim lblDesignationLeft3 As Label = CType(e.Item.FindControl("lblDesignationLeft3"), Label)


        Dim r As New Signatories
        r = Signatories.GetSignatoryRight(Modulz.Text.Trim, Office.Text.Trim)
        If Not r.Modules And r.Office Is Nothing Then
            lblRight.Text = r.Name.ToString
            lblDesignationRight.Text = r.Designation.ToString
            lblRight2.Text = r.Name.ToString
            lblDesignationRight2.Text = r.Designation.ToString
            lblRight3.Text = r.Name.ToString
            lblDesignationRight3.Text = r.Designation.ToString

        End If

        Dim l As New Signatories
        l = Signatories.GetSignatoryLeft(Modulz.Text.Trim, Office.Text.Trim)
        If Not l.Modules And l.Office Is Nothing Then
            lbleft.Text = l.Name.ToString
            lblDesignationLeft.Text = l.Designation.ToString
            lbleft2.Text = l.Name.ToString
            lblDesignationLeft2.Text = l.Designation.ToString
            lbleft3.Text = l.Name.ToString
            lblDesignationLeft3.Text = l.Designation.ToString

        End If


        '  Label1.Text = ao.Convert(Label1.Text, "Peso", "Centavo")
    End Sub




    Public Overrides Sub VerifyRenderingInServerForm(control As Control)

    End Sub
 

End Class
