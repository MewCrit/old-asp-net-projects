Imports System.Data
Imports System.Text.RegularExpressions
Imports System.Drawing
Imports NumericCurrencyWord


Partial Class Cashier_Release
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
                Modulz.Text = sl.Modules.ToString
            End If
        
        Dim offt As String = Me.Office.Text.ToString.Trim()

        End If

        If Not Page.IsPostBack Then
            GetReleaseProfile()
            GetReleasePayees()
            GetSignatory()
            LoadBankProfile()
            '   DisplayPayees()

        End If

        Page.Header.Title = "Release No. - " + lblReleaseNo.Text

         If Not Page.IsPostBack Then

            If lblStatus.Text = "Release" Then 
                lblStatus.CssClass = "badge bg-green"
            Else
                lblStatus.CssClass = "badge bg-red" 
            End If


        End If

        If lblModeOfPayment.Text = "ADA" Then

            btnPrinting.Visible = False
            btnCopies.Visible = False
        Else
            btnPrinting.Visible = True
            btnCopies.Visible = True
        End If


    End Sub



        Sub GetReleaseProfile()

            Dim grp As New Disbursement
            grp = Disbursement.GetReleaseProfile(Request.QueryString("guid").ToString)
            If Not grp.Guid Is Nothing Then

                lblNCAScheduleGUID.Text = grp.NCASchedule.ToString
                lblReleaseNo.Text = grp.CheckNo.ToString
                lblCheckNo.Text = grp.CheckNo.ToString
                lblFundSource.Text = grp.FundSource.ToString
                lblModeOfPayment.Text = grp.ModeofPayment.ToString
                lblStatus.Text = grp.Status.ToString
                '   lblRelAmount.Text = grp.RelAmount.ToString
                lblRelDate.Text = grp.ReleseDate.ToString.Replace("12:00:00 AM", "")
                lblAccounName.Text = grp.AccountName.ToString
                lblORNumber.Text = grp.ORNumber.ToString

            End If

        End Sub

        Sub DisplayPayees()
            Dim dp As New Disbursement
            Dim ds As DataSet = dp.ViewSearchDisbursementPayess(txtSearchPayee.Text.Trim, "")
            GVdisbursePayee.DataSource = ds.Tables(0)
            GVdisbursePayee.DataBind()
        End Sub

        Sub GetReleasePayees()

            Dim grp As New Disbursement
            Dim ds As DataSet = grp.GetReleasePayees(Request.QueryString("guid").ToString)
            GvReleasePayees.DataSource = ds.Tables(0)
            GvReleasePayees.DataBind()

        End Sub



        Dim ReleasePayeeAmount As Decimal = 0

        Protected Sub GVR_RowDataBound(sender As Object, e As GridViewRowEventArgs)


            'If e.Row.RowType = DataControlRowType.DataRow Then

            '    If e.Row.Cells(9).Text = "Release" Then
            '        e.Row.Cells(9).Text = "<span class='badge bg-green'>Release</span>"
            '    ElseIf e.Row.Cells(9).Text = "Publish" Then
            '        e.Row.Cells(9).Text = "<span class='badge bg-blue'>Publish</span>"

            '    End If

            'End If


            If e.Row.RowType = DataControlRowType.DataRow Then

                Dim txtAmount As TextBox = CType(e.Row.FindControl("txtAmount"), TextBox)
                ReleasePayeeAmount += CType(txtAmount.Text, Decimal)

                lblRelAmount.Text = ReleasePayeeAmount

            End If


        End Sub

        Sub GetSignatory()
            Try

                Dim r As New Signatories
            r = Signatories.GetSignatoryRight(Modulz.Text.Trim, Office.Text.Trim)
                If Not r.Modules And r.Office Is Nothing Then
                    lblRight.Text = r.Name.ToString
                    lblDesignation.Text = r.Designation.ToString

                End If

                Dim l As New Signatories
            l = Signatories.GetSignatoryLeft(Modulz.Text.Trim, Office.Text.Trim)
                If Not l.Modules And l.Office Is Nothing Then
                    lbleft.Text = l.Name.ToString
                    lblDesignation0.Text = l.Designation.ToString

                End If

            Catch ex As Exception

            End Try
        End Sub


        Sub LoadBankProfile()


            Dim lbp As New Cashier
            lbp = Cashier.ViewBankAccountProfile1(lblAccounName.Text)
            If Not lbp.GUID Is Nothing Then

                lblhiddenGUID.Text = lbp.GUID.ToString
                lblAccountFund.Text = lbp.AccountName.ToString
                lblAgencyCode.Text = lbp.AgencyCode.ToString
                lblAccountNo.Text = lbp.AccountNo.ToString
                lblAccountType.Text = lbp.AccountType.ToString
                lblBankName.Text = lbp.BankName.ToString
                lblAreaCode.Text = lbp.AreaCode.ToString

            End If


        End Sub


        Protected Sub GvReleasePayees_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
            GvReleasePayees.PageIndex = e.NewPageIndex
            GetReleasePayees()
        End Sub



        Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

            If lblStatus.Text = "Release" Then


                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i>  Please cancel the after removing.")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString
            End If



            If Me.lblModeOfPayment.Text = "ADA" Then

                Dim lg As New Disbursement
                Dim c As New Cashier

                lg.deleteres(Request.QueryString("guid").ToString)
                c.DeleteAdaTransaction(Request.QueryString("guid").ToString)

                For Each row As GridViewRow In GvReleasePayees.Rows
                    Disbursement.UpdatePayeeAvaialable(row.Cells(0).Text, 1)

                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                Cashier.UpdateAmountofSchedule(lblNCAScheduleGUID.Text, +CType(txtAmount.Text, Decimal))

                Next


                '   CashAllocationNos()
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




            ElseIf Me.lblModeOfPayment.Text = "Release" Then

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

                cc.SerialNo = lblCheckNo.Text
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
                c.DeleteAdaTransaction(Request.QueryString("guid").ToString)
                lg.deleteres(Request.QueryString("guid").ToString)

                For Each row As GridViewRow In GvReleasePayees.Rows
                    Disbursement.UpdatePayeeAvaialable(row.Cells(0).Text, 1)
                    Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                    Cashier.UpdateAmountofSchedule(lblNCAScheduleGUID.Text, +CType(txtAmount.Text, Decimal))
                Next


                'If CType(lblRelAmount.Text, Decimal) = 0 Then
                '    Cashier.UpdateAmountofSchedule(lblNCAScheduleGUID.Text, +0)
                'Else
                '    Cashier.UpdateAmountofSchedule(lblNCAScheduleGUID.Text, +CType(lblRelAmount.Text, Decimal))

                'End If

                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i>  Successfully Deleted the Release for this Obligation")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString

            End If


            Response.Redirect("Releases.aspx")

            'ddlCashNo.SelectedItem.Text = lblNCA.Text
            'ddlCashNo.SelectedValue = guidhidden.Text


            'res()
            'CashAllocationNos()
            'GetAvailableChecks()
            'CashBalance()



        End Sub

        Protected Sub btnPrinting_Click(sender As Object, e As EventArgs) Handles btnPrinting.Click

            If lblModeOfPayment.Text = "ADA" Then

                Panel3.Width = 1300%
                PanelCheck.Visible = False
                PanelADA.Visible = True


            ElseIf lblModeOfPayment.Text = "MDS Check" Or lblModeOfPayment.Text = "Commercial Check" Then

                PanelADA.Visible = False
                PanelCheck.Visible = True
                'PanelPrint.Width = 575
                'PanelPrint.Height = 215

                lblCash.Text = CType(lblRelAmount.Text, Decimal).ToString("#,##0.00")
                lblPayeex.Text = GvReleasePayees.Rows(0).Cells(1).Text
                lblCheckNso.Text = lblCheckNo.Text
                Dim ncm As New NumericCurrencyToWord
                lblCurrency.Text = ncm.Convert(lblRelAmount.Text.ToUpper, "Peso", "Centavo")



                If lblFundSource.Text.Contains("101") Then
                    lblfund1.Text = "101"
                ElseIf lblFundSource.Text.Contains("102") Then
                    lblfund1.Text = "102"
                ElseIf lblFundSource.Text.Contains("103") Then
                    lblfund1.Text = "103"
                ElseIf lblFundSource.Text.Contains("104") Then
                    lblfund1.Text = "104"
                ElseIf lblFundSource.Text.Contains("105") Then
                    lblfund1.Text = "105"
                ElseIf lblFundSource.Text.Contains("106") Then
                    lblfund1.Text = "106"
                ElseIf lblFundSource.Text.Contains("107") Then
                    lblfund1.Text = "107"
                ElseIf lblFundSource.Text.Contains("108") Then
                    lblfund1.Text = "108"
                End If


                ' lblfund1.Text = lblFundSource.Text
                lblagency1.Text = lblAgencyCode.Text
                lblarea1.Text = lblAreaCode.Text
                lblAccountNumber.Text = "Account Number: " + lblAccountNo.Text
                lblDateNow.Text = lblRelDate.Text

            End If

            mpextPrinting.Show()
        End Sub


        Protected Sub GVdisbursePayee_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVdisbursePayee.SelectedIndexChanged

            Try

            Dim bal As Decimal = Cashier.GetDisbursementPayeeAmount(GVdisbursePayee.SelectedValue.ToString) - Cashier.GetReleasePayeeAmount(GVdisbursePayee.SelectedValue.ToString)

            If CType(GVdisbursePayee.SelectedRow.Cells(3).Text, Decimal) > bal Then
                Throw New Exception("The Amount Entered for " + GVdisbursePayee.SelectedRow.Cells(3).Text + " Exceeded the balance of " + bal.ToString + "")
            End If

            Disbursement.InsertReleasePayee(Guid.NewGuid.ToString, GVdisbursePayee.SelectedValue.ToString, Request.QueryString("guid").ToString, GVdisbursePayee.SelectedRow.Cells(2).Text, CType(GVdisbursePayee.SelectedRow.Cells(3).Text, Decimal), String.Empty)
                Cashier.UpdateAmountofSchedule(lblNCAScheduleGUID.Text, -CType(GVdisbursePayee.SelectedRow.Cells(3).Text, Decimal))


                Dim AddNewAmount As Decimal = CType(lblRelAmount.Text, Decimal) + CType(GVdisbursePayee.SelectedRow.Cells(3).Text, Decimal)


                If lblModeOfPayment.Text = "ADA" Then

                    Dim upc As New Disbursement
                    upc.sGuId = Request.QueryString("guid").ToString
                    upc.Payee = ""
                    upc.FundSource = lblFundSource.Text
                    upc.AccountName = lblAccounName.Text
                    upc.CheckNo = lblCheckNo.Text
                    upc.ModeofPayment = lblModeOfPayment.Text
                    upc.ReleasesCN = lblCheckNo.Text
                    upc.RelAmount = AddNewAmount
                    upc.ORNumber = lblORNumber.Text
                    upc.RelUpdate = Name.Text
                    upc.UpdateReleases(upc)

                ElseIf lblModeOfPayment.Text.Contains("Check") Then

                    Dim upc As New Disbursement
                    upc.sGuId = Request.QueryString("guid").ToString
                    upc.Payee = GVdisbursePayee.SelectedRow.Cells(2).Text
                    upc.FundSource = lblFundSource.Text
                    upc.AccountName = lblAccounName.Text
                    upc.CheckNo = lblCheckNo.Text
                    upc.ModeofPayment = lblModeOfPayment.Text
                    upc.ReleasesCN = lblCheckNo.Text
                    upc.RelAmount = AddNewAmount
                    upc.ORNumber = lblORNumber.Text
                    upc.RelUpdate = Name.Text

                    upc.UpdateReleases(upc)

                End If

                GetReleasePayees()

                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i>  Successfully Add a New Payee for this Obligation")
                sb.Append("</div>")
                Literal1.Text = sb.ToString


            Catch ex As Exception
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-close'></i>  " + ex.Message.ToString + "")
                sb.Append("</div>")
                Literal1.Text = sb.ToString


            End Try




        End Sub


        Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
            DisplayPayees()
            mpextPayees.Show()
        End Sub


        Protected Sub GvReleasePayees_RowCommand(sender As Object, e As GridViewCommandEventArgs)

            Literal1.Text = String.Empty

            If e.CommandName = "Remove" Then

                Dim delete As New Disbursement
                delete.DeleteReleasePayee(CType(e.CommandArgument, Integer))
                Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
                Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                Cashier.UpdateAmountofSchedule(lblNCAScheduleGUID.Text, +CType(txtAmount.Text, Decimal))

                Dim SubtractNewAmount As Decimal = CType(lblRelAmount.Text, Decimal) - CType(txtAmount.Text, Decimal)


                If lblModeOfPayment.Text = "ADA" Then

                    Dim upc As New Disbursement
                    upc.sGuId = Request.QueryString("guid").ToString
                    upc.Payee = ""
                    upc.FundSource = lblFundSource.Text
                    upc.AccountName = lblAccounName.Text
                    upc.CheckNo = lblCheckNo.Text
                    upc.ModeofPayment = lblModeOfPayment.Text
                    upc.ReleasesCN = lblCheckNo.Text
                    upc.RelAmount = SubtractNewAmount
                    upc.ORNumber = lblORNumber.Text
                    upc.RelUpdate = Name.Text
                    upc.UpdateReleases(upc)

                ElseIf lblModeOfPayment.Text.Contains("Check") Then

                    Try
                        Dim upc As New Disbursement
                        upc.sGuId = Request.QueryString("guid").ToString
                        upc.Payee = GvReleasePayees.Rows(0).Cells(1).Text
                        upc.FundSource = lblFundSource.Text
                        upc.AccountName = lblAccounName.Text
                        upc.CheckNo = lblCheckNo.Text
                        upc.ModeofPayment = lblModeOfPayment.Text
                        upc.ReleasesCN = lblCheckNo.Text
                        upc.RelAmount = SubtractNewAmount
                        upc.ORNumber = lblORNumber.Text
                        upc.RelUpdate = Name.Text

                        upc.UpdateReleases(upc)
                    Catch ex As Exception

                    End Try



                End If
        ElseIf e.CommandName = "GetAccount" Then


            Dim row1 As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim accountnumber As String = Cashier.GetAccountNumber(row1.Cells(1).Text)


            Dim txtAccount As TextBox = CType(row1.FindControl("txtAccount"), TextBox)
            txtAccount.Text = accountnumber.ToString


        End If


        If GvReleasePayees.Rows.Count = 0 Then
            lblRelAmount.Text = "0"
        End If

        GetReleasePayees()

         

        End Sub




        Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Try

            Literal1.Text = String.Empty
            For Each row As GridViewRow In GvReleasePayees.Rows

                Dim txtAmount As TextBox = CType(row.FindControl("txtAmount"), TextBox)
                Dim txtAccount As TextBox = CType(row.FindControl("txtAccount"), TextBox)

                Dim bal As Decimal = Cashier.GetDisbursementPayeeAmount(row.Cells(0).Text) - Cashier.GetReleasePayeeAmounts(row.Cells(0).Text, row.Cells(5).Text)

                If CType(txtAmount.Text, Decimal) > bal Then
                    Throw New Exception("The Amount Entered for " + txtAmount.Text + " Exceeded the balance of " + bal.ToString + "")
                Else
                    Disbursement.UpdateReleasePayee(row.Cells(5).Text, row.Cells(1).Text, CType(txtAmount.Text, Decimal), txtAccount.Text)

                End If

            Next

            If lblModeOfPayment.Text = "ADA" Then

                Dim upc As New Disbursement
                upc.sGuId = Request.QueryString("guid").ToString
                upc.Payee = ""
                upc.FundSource = lblFundSource.Text
                upc.AccountName = lblAccounName.Text
                upc.CheckNo = lblCheckNo.Text
                upc.ModeofPayment = lblModeOfPayment.Text
                upc.ReleasesCN = lblCheckNo.Text
                upc.RelAmount = CType(lblRelAmount.Text, Decimal)
                upc.ORNumber = lblORNumber.Text
                upc.RelUpdate = Name.Text
                upc.UpdateReleases(upc)

            ElseIf lblModeOfPayment.Text.Contains("Check") Then

                Dim upc As New Disbursement
                upc.sGuId = Request.QueryString("guid").ToString
                upc.Payee = GvReleasePayees.Rows(0).Cells(1).Text
                upc.FundSource = lblFundSource.Text
                upc.AccountName = lblAccounName.Text
                upc.CheckNo = lblCheckNo.Text
                upc.ModeofPayment = lblModeOfPayment.Text
                upc.ReleasesCN = lblCheckNo.Text
                upc.RelAmount = CType(lblRelAmount.Text, Decimal)
                upc.ORNumber = lblORNumber.Text
                upc.RelUpdate = Name.Text
                upc.UpdateReleases(upc)

            End If

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>  Successfully Edited.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString

        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i>  " + ex.Message.ToString + "")
            sb.Append("</div>")
            Literal1.Text = sb.ToString

        End Try




    End Sub



    Protected Sub btnNewRelease_Click(sender As Object, e As EventArgs) Handles btnNewRelease.Click

            Response.Redirect("NewRelease.aspx")

        End Sub



    Protected Sub btnCopies_Click(sender As Object, e As EventArgs) Handles btnCopies.Click
        Response.Redirect("Report/CheckCopies.aspx?guid=" + Request.QueryString("guid").ToString + "&acc=" + lblAccountNo.Text)
    End Sub


    Protected Sub btnRetrieve_Click(sender As Object, e As EventArgs) Handles btnRetrieve.Click

        If lblModeOfPayment.Text.Contains("Check") Then
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i>  Your Mode of Payment is Check you can't add Account Number.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
        Else

            For Each row1 As GridViewRow In GvReleasePayees.Rows
                Dim accountnumber As String = Cashier.GetAccountNumber(row1.Cells(1).Text)

                Dim txtAccount As TextBox = CType(row1.FindControl("txtAccount"), TextBox)
                txtAccount.Text = accountnumber.ToString
            Next

        End If


    End Sub

    Protected Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Response.Redirect("Report/Checks.aspx?guid=" + Request.QueryString("guid").ToString + "&acc=" + lblAccountNo.Text)
    End Sub




End Class
