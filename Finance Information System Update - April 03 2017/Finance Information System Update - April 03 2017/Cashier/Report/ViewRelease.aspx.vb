Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Drawing
Imports NumericCurrencyWord

Partial Class Cashier_ViewRelease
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


            Dim offt As String = Me.Office.Text.ToString.Trim()
            MultiView1.ActiveViewIndex = 0

        End If



        lblDateNow.Text = Today
        lblCheckDate.Text = Today


 
        If Not Page.IsPostBack Then
            res()
            GetobligationProfile()
            GetSignatory()
            getFundSource()
            AccountNamefromSource()
            CashAllocationNos()
            GetAvailableChecks()
            LoadBankProfile()
            CashBalance()
            ViewExpenses()
            ViewSourceDocuments() 
            GVReleaseSelectPayees()
            DisplayPayees()

            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(2) {New DataColumn("Payee"), New DataColumn("Amount"), New DataColumn("Guid")})
            ViewState("SelectedRecords") = dt
            GVReleaseSelectPayees()

        End If

        RD.Text = Date.Now.ToString("MMM dd, yyyy")

        If MP.SelectedItem.Text = "ADA".Trim Then

            CL.Visible = False
            txtSerial.Visible = True
            Serial1.Visible = False
            Serial2.Visible = True
            Literal1.Text = String.Empty

        ElseIf MP.SelectedItem.Text = "MDS Check" Then
            Literal1.Text = String.Empty

            CL.Visible = True
            txtSerial.Visible = False
            Serial1.Visible = True
            Serial2.Visible = False

            If CL.Text = String.Empty Then

                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-warning alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-info'></i>  The Fund Source of <b>" + ddlFundSource.SelectedItem.Text.Trim + "</b> has No Checks Please click here to <a href='CheckBooks.aspx'>New CheckBooks <a/> ")
                sb.Append("</div>")

                Literal1.Text = sb.ToString
            End If


        ElseIf MP.SelectedItem.Text = "Commercial Check" Then
            Literal1.Text = String.Empty

            CL.Visible = True
            txtSerial.Visible = False
            Serial1.Visible = True
            Serial2.Visible = False

            If CL.Text = String.Empty Then

                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-warning alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-info'></i>  The Fund Source of <b>" + ddlFundSource.SelectedItem.Text.Trim + "</b> has No Checks Please click here to <a href='CheckBooks.aspx'>New CheckBooks <a/> ")
                sb.Append("</div>")

                Literal1.Text = sb.ToString
            End If


        ElseIf MP.SelectedItem.Text = "Others" Then
            Literal1.Text = String.Empty

            CL.Visible = False
            txtSerial.Visible = True
            Serial1.Visible = False
            Serial2.Visible = True

        Else
            Literal1.Text = String.Empty


        End If

        Page.Header.Title = lblPayee.Text + " - Obligation"


        ' NCA Dropdownlist 
        Try
            If Not IsPostBack Then
                If Not Session("Selected") Is Nothing Then
                    ddlCashNo.SelectedItem.Text = Session("Selected").ToString
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub


    Sub GetAvailableChecks()

        Try

            Dim gac As New Cashier
            Dim ds As DataSet = gac.GetTopCheck(ddlAccountNames.SelectedItem.Text)
            CL.DataTextField = "SerialNo"
            CL.DataValueField = "SerialNo"
            CL.DataSource = ds.Tables(0)
            CL.DataBind()

        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-warning alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-info'></i>  No Checks")
            sb1.Append("</div>")

        End Try


    End Sub

    Sub GetobligationProfile()

        Dim gob As New Disbursement
        gob = Disbursement.GetObligationguid(Request.QueryString("guid").ToString)
        HiddenField1.Value = gob.ObligationGuid.ToString


        Dim og As New Disbursement
        og = Disbursement.GetDisbursementProfile(Request.QueryString("guid").ToString)
        'Me.AM.Text = og.DisAmountTotal.ToString
        Me.lblDisburseNo.Text = og.DisburseCN.ToString

        Dim gop As New Obligation
        gop = Obligation.getObligationProfile(HiddenField1.Value)

        lblExpenseClass.Text = gop.Type.ToString
        Me.lblForYear.Text = gop.AllocationYear.ToString
        '  Me.lblResponsibilityCenter.Text = gop.RCenter.ToString
        ' ddlPayee.SelectedItem.Text = gop.Payee.ToString
        lblPayeeTitle.Text = gop.Payee.ToString
        lblPayee.Text = gop.Payee.ToString
        lblObligationNumber.Text = gop.ObligationCN.ToString
        lblObligationDate.Text = gop.ObligationDate.ToString.Replace("12:00:00 AM", "")
        lblControlNumber.Text = gop.ObligationCN.ToString
        lblTotalAmount.Text = String.Format("{0:N}", gop.Amount - 0)
        ' ddlFundSource.SelectedItem.Text.Trim = gop.FundSource.ToString
        ' lblfundsource1.Text = gop.FundSource.ToString
        lblParticular.Text = gop.Particulars.ToString

      

        lbluser.Text = "Made by:&nbsp;  " + gop.xCreatedBy.ToString
        lbldatecreated.Text = gop.xCreatedDate.ToString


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

    End Sub

    Sub getPayees()

        Dim gp As New Disbursement
        Dim ds As DataSet = gp.GetPayessDisbursement(lblDisburseNo.Text)
        'ddlPayee.DataSource = ds.Tables(0)
        'ddlPayee.DataTextField = "Payee"
        'ddlPayee.DataBind()

    End Sub
    Sub getFundSource()

        Dim gp As New Obligation
        Dim ds As DataSet = gp.GetFundSourceObligation(HiddenField1.Value)
        ddlFundSource.DataSource = ds.Tables(0)
        ddlFundSource.DataTextField = "FundSource"
        ddlFundSource.DataBind()

    End Sub

    Public Sub ViewExpenses()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewExtra(HiddenField1.Value)
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()

    End Sub


    Public Sub ViewSourceDocuments()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewMultiplePR(HiddenField1.Value)
        GVPR.DataSource = ds.Tables(0)
        GVPR.DataBind()

    End Sub


    Protected Sub OnRowDataBound(sender As Object, e As GridViewRowEventArgs)

        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    e.Row.Attributes("onclick") = Page.ClientScript.GetPostBackClientHyperlink(Me.GVMultiples, "Select$" & e.Row.RowIndex)
        '    e.Row.ToolTip = "Click to select this row"
        'End If
        'If e.Row.RowType = DataControlRowType.DataRow Then

        '    If e.Row.Cells(0).Text.Trim = "CO" Then
        '        e.Row.Cells(0).Text = "<span class='badge bg-red'>" + e.Row.Cells(0).Text.Trim + "</span>"
        '    ElseIf e.Row.Cells(0).Text.Trim = "PS" Then
        '        e.Row.Cells(0).Text = "<span class='badge bg-green'>" + e.Row.Cells(0).Text.Trim + "</span>"
        '    ElseIf e.Row.Cells(0).Text.Trim = "MOOE" Then
        '        e.Row.Cells(0).Text = "<span class='badge bg-blue'>" + e.Row.Cells(0).Text.Trim + "</span>"
        '    End If
        'End If
    End Sub

    Public Sub res()
        Dim RS As New Disbursement
        Dim ds As DataSet = RS.ViewRes(Request.QueryString("guid").ToString, Office.Text.ToString)
        GVR.DataSource = ds.Tables(0)
        GVR.DataBind()

        lblcountRelease.Text = GVR.Rows.Count.ToString
    End Sub


    Protected Sub SaveMe_Click(sender As Object, e As EventArgs) Handles SaveMe.Click


        Try

            If String.IsNullOrEmpty(ddlCashNo.DataTextField) Then
                ' MsgBox("ulol")
                Dim sb1 As New StringBuilder
                sb1.Append(" <div class='alert alert-warning alert-dismissable'>")
                sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb1.Append(" <i class='icon fa fa-info'></i>  Their is no cash available please add <a href='NCA.aspx'>from DBM</a>. ")
                sb1.Append("</div>")

                Literal1.Text = sb1.ToString
            End If


            If CType(Me.lblBalance.Text, Decimal) < 0 Then

                Dim sb1 As New StringBuilder
                sb1.Append(" <div class='alert alert-warning alert-dismissable'>")
                sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb1.Append(" <h4> <i class='icon fa fa-info'></i> Alert!</h4>")
                sb1.Append(" No more Budget for this Account. ")
                sb1.Append("</div>")


            End If

            If txtSerial.Visible = True Then

                Dim guidnew As String = Guid.NewGuid.ToString
                Dim r As New Disbursement

                r.sGuId = guidnew.ToString
                r.DisburseGuid = Request.QueryString("guid").ToString
                r.Payee = lblPayeeTitle.Text
                r.FundSource = ddlFundSource.SelectedItem.Text
                r.AccountName = ddlAccountNames.SelectedItem.Text
                r.CheckNo = MP.SelectedItem.Text + "-" + txtSerial.Text
                r.ModeofPayment = MP.SelectedItem.Text
                r.ReleasesCN = txtSerial.Text
                r.RelAmount = CType(lblTotalReleasePayeeAmount.Text, Decimal)
                r.ORNumber = Me.OR.Text
                r.Status = "Release"
                r.ReleseDate = Me.RD.Text
                r.Office2 = Office.Text
                r.RelCreated = Name.Text


                Dim an As New Cashier

                an.GUID = guidnew.ToString

                If MP.SelectedItem.Text = "ADA" Then
                    an.TransactionModule = "ADA"
                ElseIf MP.SelectedItem.Text = "NTA Received" Then
                    an.TransactionModule = "NTA Received"
                End If

                an.AccountName = ddlAccountNames.SelectedItem.Text
                an.TransactionDate = lblCheckDate.Text
                an.Credited = CType(lblTotalReleasePayeeAmount.Text, Decimal)
                an.Debited = 0
                an.UpdatedBy = Name.Text
                an.CreatedBy = Name.Text
                an.BankFlow = -1




                r.InsertReleases(r)
                For Each row As GridViewRow In GvReleasePayee.Rows
                    Disbursement.InsertReleasePayee(Guid.NewGuid.ToString, row.Cells(2).Text, guidnew.ToString, row.Cells(0).Text, CType(row.Cells(1).Text, Decimal))
                Next
                Cashier.UpdateAmountofSchedule(ddlCashNo.SelectedValue, -CType(lblTotalReleasePayeeAmount.Text, Decimal))

                an.InsertTransaction(an)

            ElseIf CL.Visible = True Then

                Dim gd As String = Guid.NewGuid.ToString

                Dim r As New Disbursement
                Dim cc As New Cashier
                Dim an As New Cashier

                r.sGuId = gd.ToString
                r.DisburseGuid = Request.QueryString("guid").ToString
                r.Payee = GvReleasePayee.Rows(0).Cells(0).Text
                r.FundSource = ddlFundSource.SelectedItem.Text
                r.AccountName = ddlAccountNames.SelectedItem.Text
                r.CheckNo = CL.SelectedItem.Text
                r.ModeofPayment = MP.SelectedItem.Text
                r.ReleasesCN = CL.SelectedItem.Text
                r.RelAmount = CType(lblTotalReleasePayeeAmount.Text, Decimal)
                r.ORNumber = Me.OR.Text
                r.Status = "Publish"
                r.ReleseDate = Me.RD.Text
                r.Office2 = Office.Text
                r.RelCreated = Name.Text

                cc.SerialNo = CL.SelectedItem.Text.Trim
                cc.TransactionDate = RD.Text
                cc.Status = "Used"
                cc.AccountCode = ddlAccountNames.SelectedValue

                cc.AllotmentCode = "000"
                cc.Payee = GvReleasePayee.Rows(0).Cells(0).Text
                cc.Particulars = lblParticular.Text
                cc.AmountCredited = CType(lblTotalReleasePayeeAmount.Text, Decimal)
                cc.AmountDebited = 0
                cc.UpdatedBy = Name.Text
                cc.UpdatedDate = Now
                cc.ObrNo = Me.OR.Text
                cc.VoucherNo = lblDisburseNo.Text
                cc.ReleaseGUID = gd.ToString
                cc.DisbursementScheduleGUID = ddlCashNo.SelectedValue.ToString
                cc.AccountName = ddlFundSource.SelectedItem.Text.Trim.Trim
                cc.Tag = 1

                Dim aCredited As Decimal = CType(lblTotalReleasePayeeAmount.Text, Decimal)
                If IsNumeric(Trim("")) Then
                    aCredited += Replace(Replace(Trim(""), ",", ""), " ", "")
                End If
                an.GUID = gd.ToString
                an.TransactionModule = "Check Issuance"
                an.AccountName = ddlAccountNames.SelectedItem.Text
                an.TransactionDate = lblCheckDate.Text
                an.Credited = aCredited
                an.Debited = 0
                an.UpdatedBy = Name.Text
                an.CreatedBy = Name.Text
                an.BankFlow = -1



                an.InsertTransaction(an)
                cc.UpdateSetCheckRegistry(cc)
                r.InsertReleases(r)

                Cashier.UpdateAmountofSchedule(ddlCashNo.SelectedValue, -CType(lblTotalReleasePayeeAmount.Text, Decimal))

                For Each row As GridViewRow In GvReleasePayee.Rows
                    Disbursement.InsertReleasePayee(Guid.NewGuid.ToString, row.Cells(2).Text, gd.ToString, row.Cells(0).Text, CType(row.Cells(1).Text, Decimal))
                Next

            End If

            CashAllocationNos()
           
            Dim Selection As String = Nothing

            If Not ddlCashNo.SelectedItem.Text Is Nothing Then
                Selection = ddlCashNo.SelectedItem.Text
                Session("Selected") = Selection
            End If


            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>  Successfully Saved a Release for this Obligation")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
            res()
        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-warning alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <h4> <i class='icon fa fa-info'></i> Alert!</h4>")
            sb1.Append(" No Duplicate Control Numbers are allowed. ")
            sb1.Append("</div>")
            Literal1.Text = sb1.ToString

        End Try



    End Sub




    Sub InsertRelease()

        Dim vb As New Disbursement
        vb.sGuId = Guid.NewGuid.ToString
        vb.DisburseGuid = Request.QueryString("guid").ToString

        If CL.Visible = True Then
            vb.CheckNo = CL.SelectedItem.Text
        ElseIf CL.Visible = False Then
            vb.CheckNo = txtSerial.Text
        End If

        '    vb.Payee = Me.lblpay.Text
        vb.Payee = ""
        vb.FundSource = ddlFundSource.SelectedItem.Text
        vb.ModeofPayment = MP.SelectedItem.Text
        vb.ReleasesCN = txtSerial.Text
        vb.RelAmount = ""
        vb.ORNumber = Me.OR.Text
        vb.Office2 = Me.Office.Text
        vb.ReleseDate = Me.RD.Text
        vb.RelCreated = Me.Name.Text
        vb.InsertReleases(vb)
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i>  Successfully Saved a Release for this Obligation")
        sb.Append("</div>")

        Literal1.Text = sb.ToString
        res()

    End Sub



    Protected Sub GVR_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)


            If CType(row.Cells(2), DataControlFieldCell).Text = "ADA" Then
                Dim lg As New Disbursement
                Dim c As New Cashier

                lg.deleteres(e.CommandArgument)
                c.DeleteAdaTransaction(CType(row.Cells(0), DataControlFieldCell).Text)
                Cashier.UpdateAmountofSchedule(ddlCashNo.SelectedValue, +CType(row.Cells(7), DataControlFieldCell).Text)


                res()
                CashAllocationNos()
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i>  Successfully Deleted the Release for this Obligation")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString

                'ElseIf CType(row.Cells(2), DataControlFieldCell).Text = "NTA Received" Then
                '    Dim lg As New Disbursement
                '    Dim c As New Cashier

                '    lg.deleteres(e.CommandArgument)
                '    c.DeleteAdaTransaction(CType(row.Cells(0), DataControlFieldCell).Text)

                '    res()

                '    Dim sb As New StringBuilder
                '    sb.Append(" <div class='alert alert-success alert-dismissable'>")
                '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                '    sb.Append(" <h4> <i class='icon fa fa-check'></i> Alert!</h4>")
                '    sb.Append(" Successfully Deleted the Release for this Obligation")
                '    sb.Append(" </div>")

                '    Literal1.Text = sb.ToString


            ElseIf CType(row.Cells(7), DataControlFieldCell).Text = "Publish" Then

                Dim sb1 As New StringBuilder
                sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb1.Append(" <i class='icon fa fa-exclamation-circle'></i>  Status of this Check is Published please cancel the check. Click here to proceed <a href='CheckBooks.aspx' target='_blank'>CheckBooks</a>.")
                sb1.Append("</div>")
                Literal1.Text = sb1.ToString

            Else

                Dim lg As New Disbursement
                Dim c As New Cashier
                Dim cc As New Cashier

                cc.SerialNo = CType(row.Cells(5), DataControlFieldCell).Text
                cc.Status = "Available"
                cc.VoucherNo = DBNull.Value.ToString
                cc.AccountCode = DBNull.Value.ToString
                cc.AllotmentCode = String.Empty
                cc.Payee = DBNull.Value.ToString
                cc.Particulars = DBNull.Value.ToString
                cc.AmountCredited = 0
                cc.AmountDebited = 0
                cc.UpdatedBy = DBNull.Value.ToString
                cc.UpdatedDate = Now
                cc.ObrNo = DBNull.Value.ToString
                cc.AccountName = DBNull.Value.ToString
                cc.Tag = 0


                cc.UpdateSetCheckRegistry2(cc)
                c.DeleteAdaTransaction(CType(row.Cells(0), DataControlFieldCell).Text)
                lg.deleteres(e.CommandArgument)
                Cashier.UpdateAmountofSchedule(ddlCashNo.SelectedValue, +CType(row.Cells(7), DataControlFieldCell).Text)

                res()
                CashAllocationNos()
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i>  Successfully Deleted the Release for this Obligation")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString

            End If

        End If


    End Sub
    Protected Sub ddlFundSource_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFundSource.SelectedIndexChanged
        AccountNamefromSource()
    End Sub


    Sub AccountNamefromSource()
        Dim ans As New Cashier
        Dim ds As DataSet = ans.GetAccountNames(ddlFundSource.SelectedItem.Text.Trim, Office.Text)
        ddlAccountNames.DataTextField = "AccountName"
        ddlAccountNames.DataValueField = "AccountName"
        ddlAccountNames.DataSource = ds.Tables(0)
        ddlAccountNames.DataBind()

    End Sub
    Sub CashAllocationNos()

        Try
            Dim can As New Cashier
            Dim ds As DataSet = can.CashAllocationNo(ddlAccountNames.SelectedItem.Text, Now)
            ddlCashNo.DataTextField = "fDate"
            ddlCashNo.DataValueField = "GUID"
            ddlCashNo.DataSource = ds.Tables(0)
            ddlCashNo.DataBind()
             
           

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-warning alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-info'></i>  No Bank Account for this Fund Source.")
            sb.Append(" </div>")

            Literal1.Text = sb.ToString
        End Try
    End Sub


    Sub CashBalance()
        Try
            Dim cb As New Cashier
            cb = Cashier.GetCashBalanceFromSchedule(Office.Text, ddlAccountNames.SelectedItem.Text)
            If Not cb.AccountName Is Nothing Then
                lblBalance.Text = cb.AmountInCash.ToString

            End If
        Catch ex As Exception

        End Try



    End Sub

    Sub LoadBankProfile()

        Try
            Dim lbp As New Cashier
            lbp = Cashier.ViewBankAccountProfile1(ddlAccountNames.SelectedItem.Text)
            If Not lbp.GUID Is Nothing Then

                lblhiddenGUID.Text = lbp.GUID.ToString
                lblAccountFund.Text = lbp.AccountName.ToString
                lblAgencyCode.Text = lbp.AgencyCode.ToString
                lblAccountNo.Text = lbp.AccountNo.ToString
                lblAccountType.Text = lbp.AccountType.ToString
                lblBankName.Text = lbp.BankName.ToString
                lblAreaCode.Text = lbp.AreaCode.ToString
            End If

        Catch ex As Exception

        End Try


    End Sub



    Sub GetSignatory()
        Try
             
            Dim r As New Signatories
            r = Signatories.GetSignatoryRight(Unit.Text.Trim, Office.Text.Trim)
            If Not r.Modules And r.Office Is Nothing Then
                lblRight.Text = r.Name.ToString
                lblDesignation.Text = r.Designation.ToString

            End If

            Dim l As New Signatories
            l = Signatories.GetSignatoryLeft(Unit.Text.Trim, Office.Text.Trim)
            If Not l.Modules And l.Office Is Nothing Then
                lbleft.Text = l.Name.ToString
                lblDesignation0.Text = l.Designation.ToString

            End If

        Catch ex As Exception

        End Try
    End Sub


    Protected Sub GVR_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVR.SelectedIndexChanged

        lblCash.Text = GVR.SelectedRow.Cells(7).Text
        lblPayeex.Text = GVR.SelectedRow.Cells(2).Text

        Dim ncm As New NumericCurrencyToWord
        lblCurrency.Text = ncm.Convert(GVR.SelectedRow.Cells(7).Text, "Peso", "Centavo")
         
        lblfund1.Text = GVR.SelectedRow.Cells(3).Text
        lblagency1.Text = lblAgencyCode.Text
        lblarea1.Text = lblAreaCode.Text
        lblAccountNumber.Text = "Account No. " + lblAccountNo.Text
        Me.mpextPrinting.Show()

    End Sub


    Protected Sub ddlAccountNames_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccountNames.SelectedIndexChanged
        CashAllocationNos()
        GetAvailableChecks()
        CashBalance()
        LoadBankProfile()
        Me.mpextFunding.Show()
    End Sub

    Protected Sub GVR_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(9).Text = "Release" Then
                e.Row.Cells(9).Text = "<span class='badge bg-green'>Release</span>"
            ElseIf e.Row.Cells(9).Text = "Publish" Then
                e.Row.Cells(9).Text = "<span class='badge bg-blue'>Publish</span>"

            End If

        End If
    End Sub

    Protected Sub btnFullBankAccount_Click(sender As Object, e As EventArgs) Handles btnFullBankAccount.Click
        Response.Redirect("ViewAccount.aspx?guid=" + lblhiddenGUID.Text)
    End Sub



    Sub DisplayPayees()

        Dim dp As New Disbursement
        Dim ds As DataSet = dp.ViewSearchDisbursementPayess(Request.QueryString("guid").ToString, txtSearchPayee.Text.Trim)
        GVdisbursePayee.DataSource = ds.Tables(0)
        GVdisbursePayee.DataBind()

    End Sub

    Private Function CreateDataTable() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Payee")
        dt.Columns.Add("Amount")
        dt.Columns.Add("Guid")
        dt.AcceptChanges()
        Return dt
    End Function



    Private Sub GetData()

        Dim dt As DataTable
        If ViewState("SelectedRecords") IsNot Nothing Then
            dt = DirectCast(ViewState("SelectedRecords"), DataTable)
        Else
            dt = CreateDataTable()
        End If

        Dim chkAll As CheckBox = DirectCast(GVdisbursePayee.HeaderRow.Cells(0).FindControl("chkAll"), CheckBox)


        For i As Integer = 0 To GVdisbursePayee.Rows.Count - 1
            If chkAll.Checked Then
                dt = AddRow(GVdisbursePayee.Rows(i), dt)
            Else
                Dim chk As CheckBox = DirectCast(GVdisbursePayee.Rows(i).Cells(0).FindControl("chk"), CheckBox)
                If chk.Checked Then
                    dt = AddRow(GVdisbursePayee.Rows(i), dt)

                Else
                    dt = RemoveRow(GVdisbursePayee.Rows(i), dt)

                End If
            End If
        Next
         
        ViewState("SelectedRecords") = dt

        lblTotalReleasePayeeAmount.Text = String.Empty
     
    End Sub


    Private Function AddRow(ByVal gvRow As GridViewRow, ByVal dt As DataTable) As DataTable
        Dim dr As DataRow() = dt.Select("Payee = '" & gvRow.Cells(1).Text & "'")
        If dr.Length <= 0 Then
            dt.Rows.Add()
            dt.Rows(dt.Rows.Count - 1)("Payee") = gvRow.Cells(1).Text
            dt.Rows(dt.Rows.Count - 1)("Amount") = gvRow.Cells(4).Text
            dt.Rows(dt.Rows.Count - 1)("Guid") = gvRow.Cells(6).Text
            dt.AcceptChanges()
        End If
        lblTotalReleasePayeeAmount.Text = String.Empty

        Return dt
    End Function

    Private Function RemoveRow(ByVal gvRow As GridViewRow, ByVal dt As DataTable) As DataTable
        Dim dr As DataRow() = dt.Select("Payee = '" & gvRow.Cells(1).Text & "'")
        If dr.Length > 0 Then
            dt.Rows.Remove(dr(0))
            dt.AcceptChanges()
        End If

        lblTotalReleasePayeeAmount.Text = String.Empty

        Return dt
    End Function


    Private Sub GVReleaseSelectPayees()
        Dim dt As DataTable = DirectCast(ViewState("SelectedRecords"), DataTable)
        GvReleasePayee.DataSource = dt
        GvReleasePayee.DataBind()
    End Sub
     
    Protected Sub chkAll_CheckedChanged(sender As Object, e As EventArgs)

        GetData()
        'SetData()
        GVReleaseSelectPayees()


    End Sub





    Protected Sub btnGetPayees_Click(sender As Object, e As EventArgs) Handles btnGetPayees.Click

        GetData()
        'SetData()
        GVReleaseSelectPayees()
    End Sub



    Protected Sub GvReleasePayee_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("SelectedRecords"), DataTable)
        dt.Rows(index).Delete()
        ViewState("SelectedRecords") = dt
        GVReleaseSelectPayees()

        If Me.GvReleasePayee.Rows.Count = 0 Then
            lblTotalReleasePayeeAmount.Text = "0.00"

        End If

        ' lt1.Text = String.Empty
    End Sub



    Dim di As Decimal = 0
    Protected Sub GvReleasePayee_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.Header Then
            di = 0 
        End If
        If e.Row.RowType = DataControlRowType.DataRow Then
            di += Decimal.Parse(e.Row.Cells(1).Text)
            lblTotalReleasePayeeAmount.Text = di.ToString("#,##0.00")
        End If

    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DisplayPayees()
        mpextPayees.Show()
    End Sub



    Protected Sub btnAddReleasePayee_Click(sender As Object, e As EventArgs) Handles btnAddReleasePayee.Click
        Dim dt As DataTable = DirectCast(ViewState("SelectedRecords"), DataTable)
        ' Dim getRcenter As String = ddlResponsibilityCenter.SelectedValue 
        dt.Rows.Add(txtReleasePayee.Text, CType(txtReleasePayeeAmount.Text, Decimal))

        ViewState("SelectedRecords") = dt
        GVReleaseSelectPayees()

        txtReleasePayee.Text = String.Empty
        txtReleasePayeeAmount.Text = String.Empty
    End Sub


    Protected Sub btnReleaseGrid_Click(sender As Object, e As EventArgs) Handles btnReleaseGrid.Click
        MultiView1.ActiveViewIndex = 1
    End Sub


    Protected Sub btnGoback_Click(sender As Object, e As EventArgs) Handles btnGoback.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

 
End Class
