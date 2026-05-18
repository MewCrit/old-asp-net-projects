Imports System.Data
Imports System.Text


Partial Class Accounting_Disbursement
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

            '   GridView1.Visible = False

        End If

        If Not Page.IsPostBack Then

            MultiView1.ActiveViewIndex = 0

            GenerateYear()

            'DisbursedObligations()
        End If


    End Sub

  

    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click

        MultiView1.ActiveViewIndex = 1

    End Sub

     
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
       

        Dim newGuids As String = Guid.NewGuid.ToString

        Dim vb As New Disbursement
        vb.Guid = newGuids.ToString
         vb.Payee = DBNull.Value.ToString
        vb.DisburseDate = Me.txtDate.Text
        vb.DisburseCN = Me.txtVoucherNumber.Text
        

        vb.Remarks = txtRemarks.Text
        vb.Office = Me.Office.Text
        vb.CreatedBy = Me.Name.Text

        vb.InsertDisburse(vb)
        Response.Redirect("ViewDisbursement.aspx?guid=" + newGuids.ToString)
       
          
    End Sub



    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        ViewDisbursement()
    End Sub


    Sub ViewDisbursement()

        Dim vd As New Obligation
        Dim ds As DataSet = vd.SearchVoucher(Search.Text.Trim, Office.Text, ddlyear.SelectedValue)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()

    End Sub

    Sub ViewDisbursementDate()

        Dim vd As New Obligation
        Dim ds As DataSet = vd.SearchVoucherDate(Search.Text.Trim, Office.Text, ddlyear.SelectedValue, txtDate1.Text, txtDate2.Text)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()

    End Sub
    Sub GenerateYear()

        ddlyear.Items.Add("")
         
        For i As Integer = 2015 To Year(Now) 
            ddlyear.Items.Add(i) 
        Next 
        ddlyear.SelectedValue = Year(Now) 

    End Sub


    Protected Sub OnPageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GridView1.PageIndex = e.NewPageIndex


    End Sub
     
    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

        Response.Redirect("ViewDisbursement.aspx?guid=" + GridView1.SelectedValue.ToString)

    End Sub



    Protected Sub LinkButton1_Click(sender As Object, e As EventArgs) Handles LinkButton1.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    Protected Sub ddlyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlyear.SelectedIndexChanged
        ViewDisbursement()
    End Sub

    Protected Sub btnDateRange_Click(sender As Object, e As EventArgs) Handles btnDateRange.Click
        ViewDisbursementDate()
    End Sub
End Class
