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
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString
                Modulz.Text = sl.Modules.ToString
            End If
            Dim lb As String = Office.Text.ToString.Trim()
             
        End If
        GetChecks()
    End Sub


    Sub GetChecks()

        Dim gc As New Reporting
        Dim ds As DataSet = gc.GetChecks(Request.QueryString("guid").ToString, Request.QueryString("acc").ToString)
        Repeater1.DataSource = ds.Tables(0)
        Repeater1.DataBind()

    End Sub



    Protected Sub Repeater1_ItemDataBound(sender As Object, e As RepeaterItemEventArgs)

        Dim lblAmount As Label = CType(e.Item.FindControl("lblAmount"), Label)


        Dim lblFundCode As Label = CType(e.Item.FindControl("lblFundCode"), Label)


        Dim ao As New NumericCurrencyToWord

        lblAmount.Text = ao.Convert(lblAmount.Text, "Peso", "Centavo").ToUpper



        Dim lblRight As Label = CType(e.Item.FindControl("lblRight"), Label)
        Dim lbleft As Label = CType(e.Item.FindControl("lblLeft"), Label)
        Dim lblDesignationRight As Label = CType(e.Item.FindControl("lblDesignationRight"), Label)
        Dim lblDesignationLeft As Label = CType(e.Item.FindControl("lblDesignationLeft"), Label)



        Dim r As New Signatories
        r = Signatories.GetSignatoryRight(Modulz.Text.Trim, Office.Text.Trim)
        If Not r.Modules And r.Office Is Nothing Then
            lblRight.Text = r.Name.ToString
            lblDesignationRight.Text = r.Designation.ToString

        End If

        Dim l As New Signatories
        l = Signatories.GetSignatoryLeft(Modulz.Text.Trim, Office.Text.Trim)
        If Not l.Modules And l.Office Is Nothing Then
            lbleft.Text = l.Name.ToString
            lblDesignationLeft.Text = l.Designation.ToString

        End If


        '  Label1.Text = ao.Convert(Label1.Text, "Peso", "Centavo")
    End Sub




    Public Overrides Sub VerifyRenderingInServerForm(control As Control)

    End Sub
 

End Class
