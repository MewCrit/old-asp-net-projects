Imports System.Data
Imports System.Drawing

Partial Class Users_ViewObligation
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") Is Nothing Then
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If


        If Not Page.IsPostBack Then

            Dim up As New SeperateLogin
            up = SeperateLogin.UserEmployeeProfile(Session("Name").ToString)

            lblOffice.Value = up.office

            LoadObligation()
            ViewExpenses()
            Me.ViewPRs()
            'Me.DisplayDisbursements()


            ''   Checker()

        End If




    End Sub

    Sub Checker()

        If GVObligations.Rows.Count = 0 Then
            lblCheckExpense.ForeColor = Color.Red 
            lblCheckExpense.Text = "<i class='glyphicon glyphicon-remove'></i>"
        Else
            lblCheckExpense.ForeColor = Color.Green
            lblCheckExpense.Text = "<i class='glyphicon glyphicon-ok'></i>"

        End If

        If GVPurchaseRequest.Rows.Count = 0 Then
            lblCheckPR.ForeColor = Color.Red
            lblCheckPR.Text = "<i class='glyphicon glyphicon-remove'></i>"
        Else
            lblCheckPR.ForeColor = Color.Green
            lblCheckPR.Text = "<i class='glyphicon glyphicon-ok'></i>"

        End If
        If GVDisbursements.Rows.Count = 0 Then
            lblCheckDisbursement.ForeColor = Color.Red
            lblCheckDisbursement.Text = "<i class='glyphicon glyphicon-remove'></i>"
        Else
            lblCheckDisbursement.ForeColor = Color.Green
            lblCheckDisbursement.Text = "<i class='glyphicon glyphicon-ok'></i>"

        End If

    End Sub


    Sub LoadObligation()
        Dim gop As New Obligation
        gop = Obligation.getObligationProfile(Request.QueryString("guid").ToString)
        If Not gop.GUIDed Is Nothing Then


            lblExpenseClass.Text = gop.Type.ToString

            If lblExpenseClass.Text = "MOOE" Then
                lblExpenseClass.Text = "<span class='badge bg-blue'>Maintenance Other Operating Expenses</span>"
            ElseIf lblExpenseClass.Text = "CO" Then
                lblExpenseClass.Text = "<span class='badge bg-red'>Capital Outlay</span>"
            ElseIf lblExpenseClass.Text = "PS" Then
                lblExpenseClass.Text = "<span class='badge bg-green'>Personnel Services</span>"
            End If

            lblMainOffice.Text = gop.RCenter.ToString
            lblAddress.Text = gop.Address.ToString
            lblChargeYear.Text = gop.AllocationYear.ToString
            Me.lblObligationDate.Text = gop.ObligationDate.ToString.Replace("12:00:00 AM", "")
            Me.lblControlNumber.Text = gop.ObligationCN.ToString
            lblTotalAmount1.Text = gop.Amount
            lblSourceDocuments.Text = gop.DocumentType.ToString
            Me.lblPayee.Text = gop.Payee.ToString
            Me.lblParticulars.Text = gop.Particulars.ToString
            Me.btncreator.Text = gop.xCreatedBy.ToString
            lbldate.Text = " Date: " + gop.xCreatedDate.ToString
        End If

    End Sub


    Public Sub ViewExpenses()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewExtra(Request.QueryString("guid").ToString)
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()

    End Sub

    Public Sub ViewPRs()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewMultiplePR(Request.QueryString("guid").ToString)
        GVPurchaseRequest.DataSource = ds.Tables(0)
        GVPurchaseRequest.DataBind()

    End Sub




    Public Sub DisplayDisbursements()
        Dim vo As New Disbursement
        Dim ds As DataSet = vo.ViewDisbursement(Request.QueryString("guid").ToString)
        GVDisbursements.DataSource = ds.Tables(0)
        GVDisbursements.DataBind()
    End Sub


    Protected Sub GVDisbursements_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDisbursements.SelectedIndexChanged

         
        lbldisbursepayeeguid.Text = Disbursement.GetOfficeDisburseGuid(GVDisbursements.SelectedValue).ToString

        Release()
         mp2.Show()
    End Sub
     

    Public Sub Release()
        Dim RS As New Disbursement
        Dim ds As DataSet = RS.DisplayUserPayee(lbldisbursepayeeguid.Text)
        GVR.DataSource = ds.Tables(0)
        GVR.DataBind()
    End Sub





 




End Class
