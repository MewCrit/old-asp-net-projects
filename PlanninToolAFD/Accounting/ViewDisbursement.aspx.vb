Imports System.Data


Partial Class Accounting_ViewDisbursement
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
            DisburseProfile()
            DisplayPayees()
            ' GetPayee()
            GetDeductionList()
            FilterDeductions()
        End If

        Page.Header.Title = "Voucher: " + lblVoucher.Text

    End Sub


    Sub GetPayee()

        Dim gp As New Obligation
        Dim ds As DataSet = gp.SearchOligationPayee(txtSearchPayee.Text.Trim, Me.Office.Text)
        GVObligtionPayee.DataSource = ds.Tables(0)
        GVObligtionPayee.DataBind()

    End Sub

    Sub GetobligationProfile()

        Dim gop As New Obligation
        gop = Obligation.getObligationProfile(lblguid.Text)
        If Not gop.GUIDed Is Nothing Then


            lblExpenseClass.Text = gop.Type.ToString

            If lblExpenseClass.Text = "MOOE" Then
                lblExpenseClass.Text = "<span class='badge bg-blue'>Maintenance Other Operationg Expenses</span>"
            ElseIf lblExpenseClass.Text = "CO" Then
                lblExpenseClass.Text = "<span class='badge bg-red'>Capital Outlay</span>"
            ElseIf lblExpenseClass.Text = "PS" Then
                lblExpenseClass.Text = "<span class='badge bg-green'>Personnel Service</span>"
            ElseIf lblExpenseClass.Text = "DC" Then
                lblExpenseClass.Text = "s"
            ElseIf lblExpenseClass.Text = "FE" Then
                lblExpenseClass.Text = "d"
            ElseIf lblExpenseClass.Text = "NCE" Then
                lblExpenseClass.Text = "d"
            End If

            Me.lblObligationDate.Text = gop.ObligationDate.ToString.Replace("12:00:00 AM", "")
            ' lblDates.Text = "Date Obligated: <b>" + gop.ObligationDate.ToString.Replace("12:00:00 AM", "") + "</b>"
            Me.lblControlNumber.Text = gop.ObligationCN.ToString
            ' Me.lblObligationCNN.Text = gop.ObligationCN.ToString
            Me.lblTotalAmount.Text = String.Format("{0:N}", gop.Amount - 0)
            ' txtOpenObligationAmount.Text = String.Format("{0:N}", gop.DisbursedAmount - 0)
            Dim remaining As Decimal = gop.Amount

            ' Me.lblObligationAmount1.Text = gop.Amount
            '  Me.lblFundSource.Text = gop.FundSource.ToString
            Me.lblForYear.Text = gop.AllocationYear.ToString
            Me.lblResponsibilityCenter.Text = gop.RCenter.ToString
            lblAddress.Text = gop.Address.ToString
            Me.lblParticular.Text = gop.Particulars.ToString
            Me.lblPayee.Text = gop.Payee.ToString
            ' lblPayeeHeader.Text = gop.Payee.ToString
            Me.lblDocumentType.Text = gop.DocumentType.ToString
            Me.lbluser.Text = "Made by: " + gop.xCreatedBy.ToString
            Me.lbldatecreated.Text = "Date: " + gop.xCreatedDate.ToString
            '  Me.Balance.Text = gop.DisbursedAmount.ToString

            '  Balance.Text = (remaining - lblObligationsAmount1.Text).ToString("#,##0.00")

        End If

    End Sub




    Sub GetDeductionList()

        Dim vo As New Disbursement
        Dim ds As DataSet = vo.DisplayDeductions
     
        ddlFilterDeductions.Items.Add(" ")
        ddlFilterDeductions.DataTextField = "Deductions"
        ddlFilterDeductions.DataValueField = "Deductions"
        ddlFilterDeductions.DataSource = ds.Tables(0)
        ddlFilterDeductions.DataBind()

        ddlDeductions2.DataTextField = "Deductions"
        ddlDeductions2.DataValueField = "Deductions"
        ddlDeductions2.DataSource = ds.Tables(0)
        ddlDeductions2.DataBind()

        Dim vo1 As New Disbursement
        Dim ds1 As DataSet = vo1.DisplayDeductionPercentage
     
        ddlPercentage2.DataTextField = "Percantage"
        ddlPercentage2.DataValueField = "DecimalForm"
        ddlPercentage2.DataSource = ds1.Tables(0)
        ddlPercentage2.DataBind()


    End Sub


    Public Sub ViewExpenses()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewExtra(lblguid.Text)
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()

    End Sub


    Public Sub ViewPRs()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewMultiplePR(lblguid.Text)
        GVPR.DataSource = ds.Tables(0)
        GVPR.DataBind()

    End Sub


    Protected Sub GVObligtionPayee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVObligtionPayee.SelectedIndexChanged
        lblguid.Text = GVObligtionPayee.SelectedValue.ToString

 
        mpextPayees.Show()
        mpextObligation.Show()
        GetobligationProfile()
        ViewExpenses()
        ViewPRs()
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        GetPayee()
        mpextPayees.Show()
    End Sub

    Sub InsertPayeeObligations()
        
        For Each row As GridViewRow In GVObligtionPayee.Rows
            If TryCast(row.FindControl("chk"), CheckBox).Checked Then 
             
                Dim newGuid As String = Guid.NewGuid.ToString

                Dim totals As Decimal = 0
  
                Dim ControlNumber As String = row.Cells(6).Text
                Dim guids As String = row.Cells(5).Text
                Dim Payee As String = row.Cells(2).Text
                totals += CType(row.Cells(3).Text, Decimal)

                 
                Disbursement.ObligationPayeeBulk(newGuid, guids, Request.QueryString("guid").ToString, ControlNumber, Payee, totals, 0, Now)
            End If
        Next


    End Sub


    Sub DisburseProfile()

        Dim dp As New Disbursement
        dp = Disbursement.DisbursementProfile(Request.QueryString("guid").ToString)
        lblVoucher.Text = dp.DisburseCN.ToString
        lblRemarks.Text = dp.Remarks.ToString
        lblNetAmount.Text = dp.DisAmount.ToString("#,##.00")
        lblDeductions.Text = dp.DisLessAmount.ToString("#,##.00")

    End Sub


    Sub DisplayPayees()

        Dim dp As New Disbursement
        Dim ds As DataSet = dp.ViewDisbursementPayess(Request.QueryString("guid").ToString)
        GVPayee.DataSource = ds.Tables(0)
        GVPayee.DataBind()

    End Sub



    Protected Sub btnGetPayees_Click(sender As Object, e As EventArgs) Handles btnGetPayees.Click

        InsertPayeeObligations()
        DisplayPayees()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i>  Successfully Saved Payees.")
        sb.Append("</div>")
        Literal1.Text = sb.ToString
    End Sub


    Protected Sub GVPayee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVPayee.SelectedIndexChanged

        Literal1.Text = String.Empty
        Dim row As GridViewRow = GVPayee.SelectedRow
        txtNetAmount.Text = TryCast(row.FindControl("txtnetamount"), TextBox).Text
        lblpayeeguid.Text = GVPayee.SelectedValue.ToString
        ViewDeductions()
        mpextViewTaxes.Show()
    End Sub

    Protected Sub btnAddTax_Click(sender As Object, e As EventArgs) Handles btnAddTax.Click


        'If CType(txtAmount2.Text, Integer) > CType(txtNetAmount.Text, Integer) Then

        '    Dim sb As New StringBuilder
        '    sb.Append(" <div class='alert alert-danger alert-dismissable'>")
        '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        '    sb.Append(" <i class='icon fa fa-close'></i> Deduct amount is higher than the Gross Amount Field.")
        '    sb.Append("</div>")
        '    Literal1.Text = sb.ToString
        'Else

        If ddlPercentage2.SelectedItem.Text = "0%" Then
            Obligation.InsertMultipleDeductions(lblpayeeguid.Text, ddlDeductions2.SelectedItem.Text, CType(txtAmount2.Text, Decimal))
            ' txtDeductions2.Text += txtAmount2.Text

            '  Disbursement.VoucherTax(Request.QueryString("guid").ToString, +CType(txtAmount2.Text, Decimal))
            Disbursement.PayeeTax(lblpayeeguid.Text, +CType(txtAmount2.Text, Decimal))

        Else

            Dim GetDeduction As Decimal = CType(ddlPercentage2.SelectedValue, Decimal) * CType(txtNetAmount.Text, Decimal)

            Obligation.InsertMultipleDeductions(lblpayeeguid.Text, ddlDeductions2.SelectedItem.Text, GetDeduction)
            '   txtDeductions2.Text += GetDeduction

            '  Disbursement.VoucherTax(Request.QueryString("guid").ToString, +GetDeduction)
            Disbursement.PayeeTax(lblpayeeguid.Text, +GetDeduction)

        End If



        'End If 
        DisburseProfile()
        ViewDeductions()
        Me.FilterDeductions()
        DisplayPayees()
        txtAmount2.Text = String.Empty
        mpextViewTaxes.Show()

    End Sub

    Protected Sub GVPayee_RowCommand(sender As Object, e As GridViewCommandEventArgs)


        If e.CommandName = "Remove" Then

            Disbursement.DeletePayee(e.CommandArgument)

            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim Net As Decimal = TryCast(row.FindControl("txtnetamount"), TextBox).Text
          
            'Dim db As New Disbursement
            'db.Guid = Request.QueryString("guid").ToString
            'db.DisAmount = -Net
            'db.DisLessAmount = -CType(row.Cells(3).Text, Decimal)
            'db.ReduceDisburseTotalAmounts(db)

            'Obligation.ObligationDeductTax(Request.QueryString("guid").ToString, +CType(row.Cells(3).Text, Decimal))
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>  Successfully Deleted.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
            DisplayPayees()
            DisburseProfile()
        End If

    End Sub

    Dim disburseTotal As Decimal = 0
    Protected Sub GvTaxes_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            disburseTotal += Decimal.Parse(e.Row.Cells(1).Text)
            Me.lblDeduct.Text = Convert.ToDecimal(disburseTotal.ToString("#,##0.00"))
        Else
        End If
    End Sub
    Sub ViewDeductions()

        Dim vd As New Disbursement
        Dim ds As DataSet = vd.GetDisbursementDeductions(lblpayeeguid.Text)
        GvTaxes.DataSource = ds.Tables(0)
        GvTaxes.DataBind()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        For Each row As GridViewRow In GVPayee.Rows

            Dim txtPayee As TextBox = CType(row.Cells(1).FindControl("txtpayee"), TextBox)
            Dim txtNetAmount As TextBox = CType(row.Cells(2).FindControl("txtnetamount"), TextBox) 
            Obligation.UpdateMultiplePayee(row.Cells(6).Text, CType(txtNetAmount.Text, Decimal), txtPayee.Text)

        Next
        DisburseProfile()
        DisplayPayees()

        Obligation.UpdateMultipleVoucher(Request.QueryString("guid").ToString, CType(lblnet1.Text, Decimal), CType(lbldeduct1.Text, Decimal))


        DisburseProfile()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i>  Successfully Finalized <b>" + lblVoucher.Text + "</b> Voucher.")
        sb.Append("</div>")
        Literal1.Text = sb.ToString

    End Sub

    Dim Nets As Decimal = 0
    Dim Deducts As Decimal = 0

    Protected Sub GVPayee_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim txtNetamount As TextBox = CType(e.Row.FindControl("txtnetamount"), TextBox)
            Nets += txtNetamount.Text
            lblnet1.Text = Nets

            Deducts += CType(e.Row.Cells(3).Text, Decimal)
            lbldeduct1.Text = Deducts

        End If

    End Sub


    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            Obligation.DeleteDisbursement(Request.QueryString("guid").ToString)
            Response.Redirect("Disbursement.aspx")
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>  " + ex.Message.ToString + "")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
        End Try
      
    End Sub




    Sub FilterDeductions()

        Dim fd As New Disbursement
        Dim ds As DataSet = fd.FilterDeductions(Request.QueryString("guid").ToString, ddlFilterDeductions.SelectedItem.Text.Trim)
        GvFilterDeductions.DataSource = ds.Tables(0)
        GvFilterDeductions.DataBind()

    End Sub

    Protected Sub ddlFilterDeductions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFilterDeductions.SelectedIndexChanged
        FilterDeductions()
    End Sub


    Dim filter As Decimal = 0

    Protected Sub GvFilterDeductions_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            filter += CType(e.Row.Cells(3).Text, Decimal)
            lblTotalDeduction.Text = CType(filter, Decimal)
        End If

    End Sub



    Protected Sub GVObligtionPayee_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(7).Text = "MOOE" Then
                e.Row.Cells(7).Text = "<span class='badge bg-blue'>MOOE</span>"
            ElseIf e.Row.Cells(7).Text = "CO" Then
                e.Row.Cells(7).Text = "<span class='badge bg-red'>CO</span>"
            ElseIf e.Row.Cells(7).Text = "PS" Then
                e.Row.Cells(7).Text = "<span class='badge bg-green'>PS</span>"

            End If
             
        End If

    End Sub


    Protected Sub GvTaxes_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            Obligation.DeleteDeductions(e.CommandArgument)
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)

            '  txtDeductions2.Text = -CType(row.Cells(1).Text, Decimal)
            Disbursement.VoucherTax(Request.QueryString("guid").ToString, -CType(row.Cells(1).Text, Decimal))
            Disbursement.PayeeTax(lblpayeeguid.Text, -CType(row.Cells(1).Text, Decimal)) 
            ViewDeductions()
            Me.DisburseProfile()
            DisplayPayees()
            Me.FilterDeductions()
            mpextViewTaxes.Show()
        End If

    End Sub
End Class
