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
            Me.DisplayDisbursements()

            'If lblResponsibilityCenter.Text = "SISMS" Then
            '    lblResponsibilityCenter.Text = "Statistics & Information Systems Management Section"
            'ElseIf lblResponsibilityCenter.Text = "PPPDD" Then
            '    lblResponsibilityCenter.Text = "Planning, Policy & Program Development Division"
            'ElseIf lblResponsibilityCenter.Text = "CCD" Then
            '    lblResponsibilityCenter.Text = "Climate Change Division"
            'ElseIf lblResponsibilityCenter.Text = "PAB" Then
            '    lblResponsibilityCenter.Text = "Pollution Adjudication Board"
            'ElseIf lblResponsibilityCenter.Text = "EIAMD" Then
            '    lblResponsibilityCenter.Text = "Environmental Impact Assessment & Management Division"
            'ElseIf lblResponsibilityCenter.Text = "SWMD" Then
            '    lblResponsibilityCenter.Text = "Solid Waste Mgt. Division"
            'ElseIf lblResponsibilityCenter.Text = "EEID" Then
            '    lblResponsibilityCenter.Text = "Environmental Education & Information Division"
            'ElseIf lblResponsibilityCenter.Text = "AFD" Then
            '    lblResponsibilityCenter.Text = "Administrative & Finance Division"
            'ElseIf lblResponsibilityCenter.Text = "OD" Then
            '    lblResponsibilityCenter.Text = "Office of the Director"
            'ElseIf lblResponsibilityCenter.Text = "OAD" Then
            '    lblResponsibilityCenter.Text = "Office of the Assistant Director"
            'ElseIf lblResponsibilityCenter.Text = "EQD" Then
            '    lblResponsibilityCenter.Text = "Environment Quality Division"
            'ElseIf lblResponsibilityCenter.Text = "WQMS" Then
            '    lblResponsibilityCenter.Text = "Water Quality Management Section"
            'ElseIf lblResponsibilityCenter.Text = "AQMS" Then
            '    lblResponsibilityCenter.Text = "Air Quality Management Section"
            'ElseIf lblResponsibilityCenter.Text = "CMS" Then
            '    lblResponsibilityCenter.Text = "Chemical Management Section"
            'ElseIf lblResponsibilityCenter.Text = "HWMS" Then
            '    lblResponsibilityCenter.Text = "HazWaste Management Section"
            'ElseIf lblResponsibilityCenter.Text = "ECAC" Then
            '    lblResponsibilityCenter.Text = "Environmental Compliance Assistance Center"
            'ElseIf lblResponsibilityCenter.Text = "RDD" Then
            '    lblResponsibilityCenter.Text = "Environmental Research & Laboratory Services Division"
            'ElseIf lblResponsibilityCenter.Text = "PEPP" Then
            '    lblResponsibilityCenter.Text = "Philippine Environment Partnership Program Ecowatch"
            'ElseIf lblResponsibilityCenter.Text = "MBO" Then
            '    lblResponsibilityCenter.Text = "Manila Bay Office"
            'ElseIf lblResponsibilityCenter.Text = "LD" Then
            '    lblResponsibilityCenter.Text = "Legal Division"
            'ElseIf lblResponsibilityCenter.Text = "MBO" Then
            '    lblResponsibilityCenter.Text = "Manila Bay Office"
            'ElseIf lblResponsibilityCenter.Text = "AFD-Cashier" Then
            '    lblResponsibilityCenter.Text = "Cashier"
            'ElseIf lblResponsibilityCenter.Text = "AFD-Budget" Then
            '    lblResponsibilityCenter.Text = "Budget"
            'ElseIf lblResponsibilityCenter.Text = "AFD-Accounting" Then
            '    lblResponsibilityCenter.Text = "Accounting"
            'ElseIf lblResponsibilityCenter.Text = "AFD-Records" Then
            '    lblResponsibilityCenter.Text = "Records"
            'ElseIf lblResponsibilityCenter.Text = "AFD-Personnel" Then
            '    lblResponsibilityCenter.Text = "Personnel"
            'ElseIf lblResponsibilityCenter.Text = "AFD-Property" Then
            '    lblResponsibilityCenter.Text = "Property"
            'ElseIf lblResponsibilityCenter.Text = "R01" Then
            '    lblResponsibilityCenter.Text = "Region1"
            'ElseIf lblResponsibilityCenter.Text = "R02" Then
            '    lblResponsibilityCenter.Text = "Region2"
            'ElseIf lblResponsibilityCenter.Text = "R03" Then
            '    lblResponsibilityCenter.Text = "Region3"
            'ElseIf lblResponsibilityCenter.Text = "R4A" Then
            '    lblResponsibilityCenter.Text = "Region4A"
            'ElseIf lblResponsibilityCenter.Text = "R4B" Then
            '    lblResponsibilityCenter.Text = "Region4B"
            'ElseIf lblResponsibilityCenter.Text = "R05" Then
            '    lblResponsibilityCenter.Text = "Region5"
            'ElseIf lblResponsibilityCenter.Text = "R06" Then
            '    lblResponsibilityCenter.Text = "Region6"
            'ElseIf lblResponsibilityCenter.Text = "R07" Then
            '    lblResponsibilityCenter.Text = "Region7"
            'ElseIf lblResponsibilityCenter.Text = "R08" Then
            '    lblResponsibilityCenter.Text = "Region8"
            'ElseIf lblResponsibilityCenter.Text = "R09" Then
            '    lblResponsibilityCenter.Text = "Region9"
            'ElseIf lblResponsibilityCenter.Text = "R10" Then
            '    lblResponsibilityCenter.Text = "Region10"
            'ElseIf lblResponsibilityCenter.Text = "R11" Then
            '    lblResponsibilityCenter.Text = "Region11"
            'ElseIf lblResponsibilityCenter.Text = "R12" Then
            '    lblResponsibilityCenter.Text = "Region12"
            'ElseIf lblResponsibilityCenter.Text = "R13" Then
            '    lblResponsibilityCenter.Text = "Region13"
            'ElseIf lblResponsibilityCenter.Text = "NCR" Then
            '    lblResponsibilityCenter.Text = "National Capital Region"
            'ElseIf lblResponsibilityCenter.Text = "CAR" Then
            '    lblResponsibilityCenter.Text = "Cordillera Administrative Region"
            'ElseIf lblResponsibilityCenter.Text = "NIR" Then
            '    lblResponsibilityCenter.Text = "Negros Island Region"

            'End If


            Checker()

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
