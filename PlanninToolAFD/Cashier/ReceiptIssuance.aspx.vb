Imports System.Data

Partial Class Cashier_ReceiptIssuance
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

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

        End If

        lblGUID.Text = Guid.NewGuid.ToString

        If Not Page.IsPostBack Then
            GetReceiptBookName() 
            LoadBankAccounts()
            LoadRecieptIssuances()
            GetFundSource()
        End If

    End Sub



    Protected Sub btnNewReceipt_Click(sender As Object, e As EventArgs) Handles btnNewReceipt.Click

        MultiView1.ActiveViewIndex = 1
    End Sub

     
    Sub GetReceiptBookName()
         
        Try

            Dim grn As New Reciept
            Dim ds As DataSet = grn.GetRecieptBookNames
            ddlRecieptBooks.DataTextField = "RecieptBookName"
            ddlRecieptBooks.DataValueField = "GUID"
            ddlRecieptBooks.DataSource = ds.Tables(0)
            ddlRecieptBooks.DataBind()

            Dim ga As New Reciept
            Dim ds1 As DataSet = ga.GetAvailableReceipts(ddlRecieptBooks.SelectedValue.ToString)
            ddlReceiptNo.DataTextField = "SerialNo"
            ddlReceiptNo.DataSource = ds1.Tables(0)
            ddlReceiptNo.DataBind()

            'ddlReceiptNo1.DataTextField = "SerialNo"
            'ddlReceiptNo1.DataSource = ds1.Tables(0)
            'ddlReceiptNo1.DataBind()

        Catch ex As Exception

        End Try
       

    End Sub


    Sub LoadBankAccounts()

        Dim lba As New Reciept
        Dim ds As DataSet = lba.GetAccountNameCollections(Office.Text.Trim)
        ddlAccountName.DataTextField = "AccountName"
        ddlAccountName.DataSource = ds.Tables(0)
        ddlAccountName.DataBind()

        ddlAccountName1.DataTextField = "AccountName"
        ddlAccountName1.DataSource = ds.Tables(0)
        ddlAccountName1.DataBind()

    End Sub



    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try

            Dim recieptAmount As Decimal = CType(txtPaymentinCash.Text, Decimal)
            If String.IsNullOrEmpty(recieptAmount.ToString) Then
                recieptAmount = "0.00"
            End If
             
            Dim ap As New Reciept

            Dim aic As Decimal = CType(txtPaymentinCash.Text, Decimal)
            If String.IsNullOrEmpty(aic.ToString) Then
                aic = "0.00"
            End If

            ap.AmountInCash = aic.ToString

            Dim bic As Decimal = CType(Me.txtPaymentinCheck.Text, Decimal)
            If String.IsNullOrEmpty(bic.ToString) Then
                bic = "0.00"
            End If

            ap.GUID = lblGUID.Text
            ap.AccountName = ddlAccountName.SelectedItem.Text
            ap.Status = "Used"
            ap.Payor = Me.txtIssue.Text
            ap.AmountInCash = recieptAmount.ToString
            ap.AmountInCheck = bic.ToString
            ap.CheckInfo = Me.txtCheckInfo.Text
            ap.AmountInMoneyOrder = Me.txtMoneyOrder.Text
            ap.MoneyOrderInfo = txtMoneyOrderInfo.Text
            ap.CollectingOfficer = txtOfficer.Text
            ap.UpdatedBy = Name.Text
            ap.UpdatedDate = Now
            ap.TransactionDate = txtDate.Text
            ap.ReferenceCheck = Me.txtReferenceCheck.Text
            ap.SerialNo = ddlReceiptNo.SelectedItem.Text.Trim
            ap.ReferenceCheckDate = txtCheckDate.Text
            ap.Office = Office.Text

            Dim CreditedAmount As Decimal = CType(txtPaymentinCash.Text, Decimal) + CType(txtPaymentinCheck.Text, Decimal) + CType(txtMoneyOrder.Text, Decimal)

            ap.AddReceiptPayor(ap)
            Reciept.InsertReceiptTransaction(lblGUID.Text, "Collection", ddlAccountName.SelectedItem.Text, txtDate.Text, CreditedAmount, 0, Name.Text, Name.Text, Now)
            LoadRecieptIssuances()

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved a new Reciept Book.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString

        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i>" + ex.Message.ToString + ".")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
             
        End Try
         
    End Sub


    Sub LoadRecieptIssuances()

        Dim lri As New Reciept
        Dim ds As DataSet = lri.DisplayRecieptIssuance(txtSearch.Text, Office.Text)
        gvReceiptIssuance.DataSource = ds.Tables(0)
        gvReceiptIssuance.DataBind()
         
    End Sub

     
    Protected Sub gvReceiptIssuance_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvReceiptIssuance.SelectedIndexChanged

        MultiView1.ActiveViewIndex = 2
        lblguidhidden.Text = gvReceiptIssuance.SelectedValue.ToString

        LoadIssuanceDetails()
        LoadregistryBreakDown()
    End Sub


    Sub LoadIssuanceDetails()

        Dim lid As New Reciept
        lid = Reciept.RecieptDetails(lblguidhidden.Text)
        If Not lid.GUID Is Nothing Then

            txtPayor1.Text = lid.Payor.ToString
            ddlReceiptNo1.Text = lid.SerialNo.ToString
            txtCheckDate1.Text = lid.ReferenceCheckDate.ToString
            txtCheckInfo1.Text = lid.CheckInfo.ToString
            txtPaymentInCash1.Text = lid.AmountInCash.ToString
            txtDate1.Text = lid.TransactionDate.ToString.Replace("12:00:00 AM", "")
            txtPaymentInCheck1.Text = lid.AmountInCheck.ToString
            txtReferenceCheck1.Text = lid.ReferenceCheck.ToString
            txtPaymentInMoneyOrder1.Text = lid.AmountInMoneyOrder.ToString
            txtMoneyOrderInfo1.Text = lid.MoneyOrderInfo.ToString
            txtCollectingOfficer1.Text = lid.CollectingOfficer.ToString
             
        End If


    End Sub


    Sub GetFundSource()
        Dim fs As New Obligation
        Dim ds As DataSet = fs.GetFundSource(Office.Text)
        ddlFundSource.DataTextField = "FundSource"
        ddlFundSource.DataValueField = "FundSource"
        ddlFundSource.DataSource = ds.Tables(0)
        ddlFundSource.DataBind()
    End Sub

    Protected Sub btnAdds_Click(sender As Object, e As EventArgs) Handles btnAdds.Click
    
        MultiView1.ActiveViewIndex = 2 
        Reciept.InsertRegistryBreakdown(lblguidhidden.Text, txtAccountCode.Text, txtParticle.Text, txtBreakDownAmount.Text, ddlFundSource.SelectedItem.Text)
        LoadregistryBreakDown()

    End Sub


    Sub LoadregistryBreakDown()

        Dim lrb As New Reciept
        Dim ds As DataSet = lrb.GetRegistryBreakdowns(lblguidhidden.Text)
        gvbreakDown.DataSource = ds.Tables(0)
        gvbreakDown.DataBind()


    End Sub


     
    Protected Sub btnEditissuance_Click(sender As Object, e As EventArgs) Handles btnEditissuance.Click

        Try

            Dim ed As New Reciept
            ed.SerialNo = ddlReceiptNo1.Text
            ed.AccountName = ddlAccountName.SelectedItem.Text
            ed.Status = "Used"
            ed.Payor = txtPayor1.Text
            ed.AmountInCash = CType(txtPaymentInCash1.Text, Decimal)
            ed.AmountInCheck = CType(txtPaymentInCheck1.Text, Decimal)
            ed.CheckInfo = txtCheckInfo1.Text
            ed.AmountInMoneyOrder = CType(txtPaymentInMoneyOrder1.Text, Decimal)
            ed.MoneyOrderInfo = txtMoneyOrderInfo1.Text
            ed.CollectingOfficer = txtCollectingOfficer1.Text
            ed.TransactionDate = txtDate1.Text
            ed.ReferenceCheck = txtReferenceCheck1.Text
            ed.ReferenceCheckDate = txtCheckDate1.Text
            ed.UpdatedBy = Name.Text
            ed.UpdatedDate = Now
            ed.EditIssuance(ed)

            Dim EditCreditAmount As Decimal = CType(txtPaymentInCash1.Text, Decimal) + CType(txtPaymentInCheck1.Text, Decimal) + CType(txtPaymentInMoneyOrder1.Text, Decimal)

            Dim e1 As New Reciept
            e1.GUID = lblguidhidden.Text
            e1.AmountCredited = EditCreditAmount
            e1.UpdatedBy = Office.Text
            e1.UpdatedDate = Now

            LoadIssuanceDetails()
            LoadRecieptIssuances()
            e1.EditRecietTransaction(e1)
            MultiView1.ActiveViewIndex = 2

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Edited Reciept Issuance.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString


        Catch ex As Exception

        End Try


    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
 
        Dim ed As New Reciept
        ed.SerialNo = ddlReceiptNo1.Text

        ed.AccountName = DBNull.Value.ToString
        ed.Status = "Available"
        ed.Payor = DBNull.Value.ToString
        ed.AmountInCash = 0
        ed.AmountInCheck = 0
        ed.CheckInfo = DBNull.Value.ToString
        ed.AmountInMoneyOrder = 0
        ed.MoneyOrderInfo = DBNull.Value.ToString
        ed.CollectingOfficer = DBNull.Value.ToString
        ed.TransactionDate = DBNull.Value.ToString
        ed.ReferenceCheck = DBNull.Value.ToString
        ed.ReferenceCheckDate = DBNull.Value.ToString
        ed.UpdatedBy = Name.Text
        ed.UpdatedDate = Now
        ed.EditIssuance(ed)
         
        Reciept.DeleteCollectionTransaction(lblguidhidden.Text)
        LoadRecieptIssuances()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Reciept Issuance.")
        sb.Append("</div>")
         

        Literal1.Text = sb.ToString
             

    End Sub
     
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadRecieptIssuances()
    End Sub



    Protected Sub gvReceiptIssuance_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        gvReceiptIssuance.PageIndex = e.NewPageIndex
        LoadRecieptIssuances()
    End Sub

    Protected Sub gvbreakDown_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Literal1.Text = String.Empty

            Reciept.DeleteRecieptBreakDown(e.CommandArgument)

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Reciept Issuance BreakDown.")
            sb.Append("</div>")
            LoadregistryBreakDown()
            MultiView1.ActiveViewIndex = 2


        End If

    End Sub



    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

    End Sub
End Class
