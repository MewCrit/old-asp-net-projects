Imports System.Data 
Imports System.Text.RegularExpressions
Imports System.Drawing
Imports NumericCurrencyWord



Partial Class Cashier_NewRelease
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
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString

            End If
          
            MultiView1.ActiveViewIndex = 0

        End If

        '   lblDateNow.Text = Today
        lblCheckDate.Text = Today


        If Me.GvReleasePayee.Rows.Count = 0 Then
            btnAccountNumber.Visible = False

        Else
            btnAccountNumber.Visible = True

        End If


        If Not Page.IsPostBack Then
            'res()
            'GetobligationProfile()
            'GetSignatory()
            GetFundSources()
            AccountNamefromSource()
            CashAllocationNos()
            GetAvailableChecks()
            'LoadBankProfile()
            CashBalance()
            'ViewExpenses()
            'ViewSourceDocuments()
            'GVReleaseSelectPayees()
            ' DisplayPayees()
            GenerateYear()
            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(5) {New DataColumn("Payee"), New DataColumn("Amount"), New DataColumn("AccountNumber"), New DataColumn("Guid"), New DataColumn("VoucherNo"), New DataColumn("Date")})
            ViewState("SelectedRecords") = dt
            GVReleaseSelectPayees()

            Try
                lblNCA.Text = ddlCashNo.SelectedItem.ToString
                guidhidden.Text = ddlCashNo.SelectedValue.ToString

            Catch ex As Exception

            End Try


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



        'NCA DropDownList 
        'Try
        '    If Not IsPostBack Then
        '        If Not Session("Selected") Is Nothing Then
        '            ddlCashNo.SelectedItem.Text = Session("Selected").ToString
        '        End If
        '    End If
        'Catch ex As Exception

        'End Try

    End Sub


    Sub GenerateYear()

        ddlDisburseYear.Items.Add("")

        For i As Integer = 2015 To Year(Now.AddYears(1))

            ddlDisburseYear.Items.Add(i)

        Next
        ddlDisburseYear.SelectedValue = Year(Now)


    End Sub


    Protected Sub ddlCashNo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCashNo.SelectedIndexChanged
        CashBalance()
        '  lblNCA.Text = ddlCashNo.SelectedItem.ToString
        guidhidden.Text = ddlCashNo.SelectedValue.ToString

    End Sub


    Sub GetAvailableChecks()

        Try 
            Dim gac As New Cashier
            Dim ds As DataSet = gac.GetTopCheck(ddlAccountNames.SelectedItem.Text.Trim)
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


    Sub GetFundSources()

        Dim gfs As New Obligation
        Dim ds As DataSet = gfs.GetFundSource(Office.Text)
        ddlFundSource.DataSource = ds.Tables(0)
        ddlFundSource.DataTextField = "FundSource"
        ddlFundSource.DataValueField = "FundSource"
        ddlFundSource.DataBind()

    End Sub



    Sub AccountNamefromSource()
        Try
            Dim ans As New Cashier
            Dim ds As DataSet = ans.GetAccountNames(ddlFundSource.SelectedItem.Text, Office.Text)
            ddlAccountNames.DataTextField = "AccountName"
            ddlAccountNames.DataValueField = "AccountName"
            ddlAccountNames.DataSource = ds.Tables(0)
            ddlAccountNames.DataBind()
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-warning alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-info'></i>  No Bank Account for this Fund Source.")
            sb.Append(" </div>")

            Literal1.Text = sb.ToString
        End Try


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
            cb = Cashier.GetCashBalanceFromSchedule(ddlCashNo.SelectedValue.ToString)

            lblBalance.Text = cb.AmountInCash.ToString 
            lblNCA.Text = ddlCashNo.SelectedItem.ToString
            guidhidden.Text = ddlCashNo.SelectedValue.ToString


        Catch ex As Exception

        End Try

    End Sub

  

    Sub DisplayPayees()
        Dim dp As New Disbursement
        Dim ds As DataSet = dp.ViewSearchDisbursementPayess(txtSearchPayee.Text.Trim, ddlDisburseYear.SelectedValue)
        GVdisbursePayee.DataSource = ds.Tables(0)
        GVdisbursePayee.DataBind()
    End Sub
  
    Protected Sub ddlFundSource_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlFundSource.SelectedIndexChanged
        AccountNamefromSource()
        GetAvailableChecks()
        CashAllocationNos()
        CashBalance()
    End Sub
     
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DisplayPayees()
        mpextPayees.Show()
    End Sub


    Private Function CreateDataTable() As DataTable
        Dim dt As New DataTable()
        dt.Columns.Add("Payee")
        dt.Columns.Add("Amount")
        dt.Columns.Add("AccountNumber")
        dt.Columns.Add("Guid")
        dt.Columns.Add("VoucherNo")
        dt.Columns.Add("Date")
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
        btnAccountNumber.Visible = True

    End Sub


    Private Function AddRow(ByVal gvRow As GridViewRow, ByVal dt As DataTable) As DataTable
        Dim dr As DataRow() = dt.Select("Guid = '" & gvRow.Cells(5).Text & "'")
        If dr.Length <= 0 Then
            dt.Rows.Add()
            dt.Rows(dt.Rows.Count - 1)("Payee") = gvRow.Cells(2).Text
            dt.Rows(dt.Rows.Count - 1)("Amount") = gvRow.Cells(3).Text 
            Dim txtAccount As TextBox = CType(gvRow.FindControl("txtAccount"), TextBox) 
            dt.Rows(dt.Rows.Count - 1)("AccountNumber") = gvRow.Cells(6).Text
            dt.Rows(dt.Rows.Count - 1)("Guid") = gvRow.Cells(5).Text
            dt.Rows(dt.Rows.Count - 1)("VoucherNo") = gvRow.Cells(6).Text
            dt.Rows(dt.Rows.Count - 1)("Date") = gvRow.Cells(4).Text
            dt.AcceptChanges()
        End If
        lblTotalReleasePayeeAmount.Text = String.Empty

        Return dt
    End Function

    Private Function RemoveRow(ByVal gvRow As GridViewRow, ByVal dt As DataTable) As DataTable
        Dim dr As DataRow() = dt.Select("Guid = '" & gvRow.Cells(5).Text & "'")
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
         
        'SetData() 
        GetData()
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

            Dim txtAmount As TextBox = CType(e.Row.FindControl("txtAmount"), TextBox)

            di += Decimal.Parse(txtAmount.Text)
            lblTotalReleasePayeeAmount.Text = di.ToString("#,##0.00")
        End If

    End Sub


    Protected Sub GVdisbursePayee_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim txtAccount As TextBox = CType(e.Row.FindControl("txtAccount"), TextBox)
            txtAccount.Text = ""

        End If

    End Sub


    Dim aCredtied As Decimal = 0
    Dim CreditValidate As Decimal = 0
    Protected Sub SaveMe_Click(sender As Object, e As EventArgs) Handles SaveMe.Click

        ' 
        Try


            If txtSerial.Visible = True Then
                If String.IsNullOrEmpty(txtSerial.Text) Then
                    Throw New Exception("Please Put an ADA Number.")
                End If
            End If


            If String.IsNullOrEmpty(ddlCashNo.DataTextField) Then
                Throw New Exception("Their is no cash available please add <a href='NCA.aspx'>from DBM</a>.")
            End If


            For Each row As GridViewRow In GvReleasePayee.Rows

                Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                CreditValidate += CType(txtAmount.Text, Decimal)

                If CreditValidate > CType(lblBalance.Text, Decimal) Then
                    Throw New Exception("Amount Exceeded for the Bank Deposit.")
                End If


            Next

            If CType(Me.lblBalance.Text, Decimal) < 0 Then
                Throw New Exception("No more Budget for this Account.")
            End If

            If txtSerial.Visible = True Then


                'ADA Transaction


                Dim guidnew As String = Guid.NewGuid.ToString
                Dim r As New Disbursement
                Dim an As New Cashier

                r.sGuId = guidnew.ToString
                'r.DisburseGuid = Request.QueryString("guid").ToString
                r.Payee = ""
                r.FundSource = ddlFundSource.SelectedItem.Text
                r.AccountName = ddlAccountNames.SelectedItem.Text
                r.CheckNo = txtSerial.Text
                r.ModeofPayment = MP.SelectedItem.Text
                r.ReleasesCN = txtSerial.Text


                For Each row As GridViewRow In GvReleasePayee.Rows
                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                    aCredtied += CType(txtAmount.Text, Decimal)
                    lblTotalReleasePayeeAmount.Text = aCredtied
                Next

                r.RelAmount = aCredtied
                r.ORNumber = Me.OR.Text
                r.Status = "Release"
                r.ReleseDate = Me.RD.Text
                r.Office2 = Office.Text
                r.RelCreated = Name.Text
                r.NCASchedule = ddlCashNo.SelectedValue.ToString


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

                For Each row As GridViewRow In GvReleasePayee.Rows
                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)

                    Dim bal As Decimal = Cashier.GetDisbursementPayeeAmount(row.Cells(3).Text) - Cashier.GetReleasePayeeAmount(row.Cells(3).Text)
                    If CType(txtAmount.Text, Decimal) > bal Then
                        Throw New Exception("The Amount Entered for " + row.Cells(0).Text + " Exceeded the balance of " + bal.ToString + "")
                    End If
                Next

                r.InsertReleases(r)


                For Each row As GridViewRow In GvReleasePayee.Rows
                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                    Dim txtAccount As TextBox = CType(row.FindControl("txtAccount"), TextBox)
                    Disbursement.InsertReleasePayee(Guid.NewGuid.ToString, row.Cells(3).Text, guidnew.ToString, row.Cells(0).Text, CType(txtAmount.Text, Decimal), txtAccount.Text)
                    ' Disbursement.UpdatePayeeAvaialable(row.Cells(2).Text, 0)
                Next

                Cashier.UpdateAmountofSchedule(guidhidden.Text, -CType(aCredtied, Decimal))
                an.InsertTransaction(an)


                Response.Redirect("Release.aspx?guid=" + guidnew.ToString)




            ElseIf CL.Visible = True Then


                '   Check Transaction

                Dim gd As String = Guid.NewGuid.ToString

                Dim r As New Disbursement
                Dim cc As New Cashier
                Dim an As New Cashier

                r.sGuId = gd.ToString
                'r.DisburseGuid = Request.QueryString("guid").ToString
                r.Payee = GvReleasePayee.Rows(0).Cells(0).Text
                r.FundSource = ddlFundSource.SelectedItem.Text
                r.AccountName = ddlAccountNames.SelectedItem.Text
                r.CheckNo = CL.SelectedItem.Text
                r.ModeofPayment = MP.SelectedItem.Text
                r.ReleasesCN = CL.SelectedItem.Text

                For Each row As GridViewRow In GvReleasePayee.Rows
                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                    aCredtied += CType(txtAmount.Text, Decimal)
                    lblTotalReleasePayeeAmount.Text = aCredtied
                Next


                r.RelAmount = aCredtied
                r.ORNumber = Me.OR.Text
                r.Status = "Release"
                r.ReleseDate = Me.RD.Text
                r.Office2 = Office.Text
                r.RelCreated = Name.Text
                r.NCASchedule = ddlCashNo.SelectedValue.ToString

                cc.SerialNo = CL.SelectedItem.Text.Trim
                cc.TransactionDate = RD.Text
                cc.Status = "Used"
                cc.AccountCode = ddlAccountNames.SelectedValue


                cc.AllotmentCode = "000"
                cc.Payee = GvReleasePayee.Rows(0).Cells(0).Text
                cc.Particulars = ""
                cc.AmountCredited = aCredtied
                cc.AmountDebited = 0
                cc.UpdatedBy = Name.Text
                cc.UpdatedDate = Now
                cc.ObrNo = Me.OR.Text
                cc.VoucherNo = ""
                cc.ReleaseGUID = gd.ToString
                cc.DisbursementScheduleGUID = ddlCashNo.SelectedValue.ToString
                cc.AccountName = ddlFundSource.SelectedItem.Text.Trim.Trim
                cc.Tag = 1


                an.GUID = gd.ToString
                an.TransactionModule = "Check Issuance"
                an.AccountName = ddlAccountNames.SelectedItem.Text
                an.TransactionDate = lblCheckDate.Text
                an.Credited = aCredtied
                an.Debited = 0
                an.UpdatedBy = Name.Text
                an.CreatedBy = Name.Text
                an.BankFlow = -1

                For Each row As GridViewRow In GvReleasePayee.Rows

                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                    Dim bal As Decimal = Cashier.GetDisbursementPayeeAmount(row.Cells(3).Text) - Cashier.GetReleasePayeeAmount(row.Cells(3).Text)
                    If CType(txtAmount.Text, Decimal) > bal Then
                        Throw New Exception("The Amount Entered for " + row.Cells(0).Text + " Exceeded the balance of " + bal.ToString + "")
                    End If

                Next


                an.InsertTransaction(an)
                cc.UpdateSetCheckRegistry(cc)
                r.InsertReleases(r)

                Cashier.UpdateAmountofSchedule(guidhidden.Text, -CType(aCredtied, Decimal))

                For Each row As GridViewRow In GvReleasePayee.Rows

                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                    Dim txtAccount As TextBox = CType(row.FindControl("txtAccount"), TextBox)
                    Disbursement.InsertReleasePayee(Guid.NewGuid.ToString, row.Cells(3).Text, gd.ToString, row.Cells(0).Text, CType(txtAmount.Text, Decimal), txtAccount.Text)
                    '    Disbursement.UpdatePayeeAvaialable(row.Cells(2).Text, 0)

                Next
                Response.Redirect("Release.aspx?guid=" + gd.ToString)

            End If
            ddlCashNo.SelectedItem.Text = lblNCA.Text
            ddlCashNo.SelectedValue = guidhidden.Text

            CashAllocationNos()
            CashBalance()
            DisplayPayees()
            GetAvailableChecks()

            GvReleasePayee.DataSource = Nothing
            GvReleasePayee.DataBind()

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

        Catch ex As Exception


            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append("<i class='icon fa fa-close'></i> " + ex.Message.ToString + " ")
            sb1.Append("</div>")
            Literal1.Text = sb1.ToString

        End Try
    End Sub

     

    Protected Sub GVdisbursePayee_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVdisbursePayee.PageIndex = e.NewPageIndex
        Me.DisplayPayees()

    End Sub



    Protected Sub ddlDisburseYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDisburseYear.SelectedIndexChanged
        DisplayPayees()
        mpextPayees.Show()
    End Sub



    Protected Sub GVdisbursePayee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVdisbursePayee.SelectedIndexChanged

        mpextPayees.Show()
 
        lblDisbursementVoucherNo.Text = GVdisbursePayee.SelectedRow.Cells(6).Text

        Dim gc As New Disbursement
        gc = Disbursement.GetDisbursebyControlNumber(lblDisbursementVoucherNo.Text)

        lblDisbursementGuid.Text = gc.Guid.ToString
        lblPayee.Text = gc.Payee.ToString
        lblDisburseDate.Text = gc.DisburseDate.ToString.Replace("12:00:00 AM", "")
        lblGrossAmount.Text = gc.DisAmount.ToString("#,##0.00")
        lblDeductions.Text = gc.DisLessAmount.ToString("#,##0.00")
        lblNetAmount.Text = gc.DisAmountTotal

        DisplayDisbursePayees()
        mpextDisbursement.Show()
    End Sub

    Sub DisplayDisbursePayees()

        Dim dp As New Disbursement
        Dim ds As DataSet = dp.ViewDisbursementPayess(lblDisbursementGuid.Text)
        GvPayees.DataSource = ds.Tables(0)
        GvPayees.DataBind()

    End Sub





    Protected Sub ddlAccountNames_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccountNames.SelectedIndexChanged

        CashAllocationNos()
        GetAvailableChecks()
        CashBalance()
        'lblNCA.Text = ddlCashNo.SelectedItem.ToString
        guidhidden.Text = ddlCashNo.SelectedValue.ToString

    End Sub

    Protected Sub GvReleasePayee_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        'If e.CommandName = "GetAccount" Then

        '    Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow) 
        '    Dim accountnumber As String = Cashier.GetAccountNumber(row.Cells(0).Text)
        '    Dim txtAccount As TextBox = CType(row.FindControl("txtAccount"), TextBox) 
        '    txtAccount.Text = accountnumber.ToString

        'End If

    End Sub



    Protected Sub btnAccountNumber_Click(sender As Object, e As EventArgs) Handles btnAccountNumber.Click



        Try

            If MP.SelectedItem.Text.Contains("Check") Then
                Throw New Exception("This Action is only for ADA Transaction..")

            End If

            For Each row As GridViewRow In GvReleasePayee.Rows

                Dim accountnumber As String = Cashier.GetAccountNumber(row.Cells(0).Text)
                Dim txtAccount As TextBox = CType(row.FindControl("txtAccount"), TextBox)
                txtAccount.Text = accountnumber.ToString
            Next
        Catch ex As Exception

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append("<i class='icon fa fa-close'></i> Make sure the selected Payees had been registered. if not  <a href='Payees.aspx' target='_blank'>Payee Registry Page</a> ")
            sb1.Append("</div>")
            Literal1.Text = sb1.ToString
        End Try


    End Sub



End Class
