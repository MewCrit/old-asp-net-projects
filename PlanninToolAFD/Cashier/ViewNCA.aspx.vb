Imports System.Data
Imports System.Data.SqlClient
 
Partial Class Cashier_ViewNCA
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

        End If


        lblGUID.Text = Guid.NewGuid.ToString

        If Not Page.IsPostBack Then
            BankAccount()
            NCAProfile()
            ViewSchedules()
        End If




    End Sub


    Sub BankAccount()

        Dim ba As New Cashier
        Dim ds As DataSet = ba.BankDeposits(Office.Text.Trim)
        ddlAccount.DataTextField = "AccountName"
        ddlAccount.DataValueField = "AccountName"
        ddlAccount.DataSource = ds.Tables(0)
        ddlAccount.DataBind()

    End Sub


    Sub NCAProfile()

        Dim nca As New Cashier
        nca = Cashier.NCAProfile(Request.QueryString("guid").ToString)
        If Not nca.GUID Is Nothing Then

            ddlAccount.SelectedItem.Text = nca.AccountName.ToString
            txtNCAControlNumber.Text = nca.TransactionNo.ToString
            txtTransactionDate.Text = nca.TransactionDate.ToString
            txtRemarks.Text = nca.Remarks.ToString

        End If

    End Sub
     
    Protected Sub btnSave01_Click(sender As Object, e As EventArgs) Handles btnSave01.Click

        Try

            Me.InsertTransation()
            Dim remaining As Decimal = CType(txtAmountAllocated.Text, Decimal) + CType(txtCarriedAmount.Text, Decimal) - CType(txtAmountForwarded.Text, Decimal) - CType(txtDBM.Text, Decimal)
            Cashier.InsertDisbursementSchedule(Request.QueryString("guid").ToString, ddlAccount.SelectedItem.Text, CType(txtAmountAllocated.Text, Decimal), CType(txtCarriedAmount.Text, Decimal), CType(txtAmountForwarded.Text, Decimal), CType(txtDBM.Text, Decimal), remaining, txtDateIssued.Text, txtExpirationDate.Text, lblGUID.Text, "None")
            Me.UpdateNCA()
            ViewSchedules()

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-check '></i> Successfully added new records")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString

        Catch ex As Exception

            Dim sbx As New StringBuilder
            sbx.Append(" <div class='alert alert-danger alert-dismissable'>")
            sbx.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sbx.Append(" <i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + "")
            sbx.Append(" </div>")
            Literal1.Text = sbx.ToString


        End Try
        'If Cashier.Scheduleblocks(Request.QueryString("guid").ToString, txtDateIssued.Text, txtExpirationDate.Text) > 0 Then

        '    Dim sb As New StringBuilder
        '    sb.Append(" <div class='alert alert-danger alert-dismissable'>")
        '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        '    sb.Append(" <h4> <i class='icon fa fa-exclamation-circle'></i> Alert!</h4>")
        '    sb.Append(" Failed to execute this command. Disbursement Schedule is in conflict with other entry of same NCA.")
        '    sb.Append(" </div>")
        '    Literal1.Text = sb.ToString

        'End If

    End Sub

    Sub InsertTransation()

        Dim it As Decimal = CType(Trim(txtCarriedAmount.Text), Decimal) + CType(Trim(txtAmountAllocated.Text), Decimal) - CType(Trim(txtAmountForwarded.Text), Decimal) - CType(Trim(txtDBM.Text), Decimal)

        Dim c1 As New Cashier
        c1.GUID = lblGUID.Text
        c1.TransactionModule = "NCA Recieved"
        c1.AccountName = ddlAccount.SelectedItem.Text
        c1.TransactionDate = txtDateIssued.Text
        c1.Credited = it
        c1.Debited = 0
        c1.UpdatedBy = Name.Text
        c1.CreatedBy = Name.Text
        c1.BankFlow = 1
        c1.InsertTransaction(c1)
    End Sub

    'Sub InsertDisbursementSchedule()

    '    Dim c2 As New Cashier
    '    c2.NCARecievedGUID = Request.QueryString("guid").ToString
    '    c2.AccountName = ddlAccount.SelectedItem.Text
    '    c2.Allocated = txtAmountAllocated.Text
    '    c2.CarriedOver = txtCarriedAmount.Text
    '    c2.Forwarded = txtAmountForwarded.Text
    '    c2.ReturnedtoDBM = txtDBM.Text
    '    c2.EffectiveDate = txtDateIssued.Text
    '    c2.ExpirationDate = txtExpirationDate.Text
    '    c2.GUID = lblGUID.Text
    '    c2.InsertDisbursementSchedule(c2)

    'End Sub

   


    Sub ViewSchedules()

        Dim vs As New Cashier
        Dim ds As DataSet = vs.ViewSchedueList(Request.QueryString("guid").ToString)
        gvSchedule.DataSource = ds.Tables(0)
        gvSchedule.DataBind()
         
    End Sub



    Protected Sub gvSchedule_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            If Cashier.NCACountCheck(ddlAccount.SelectedItem.Text) = 0 Then

                Dim sbx As New StringBuilder
                sbx.Append(" <div class='alert alert-success alert-dismissable'>")
                sbx.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                 sbx.Append(" <i class='icon fa fa-check'></i> Transaction Deleted.")
                sbx.Append(" </div>")
                Literal1.Text = sbx.ToString
 
            End If

            Dim c As New Cashier 
            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            c.DeleteTransaction(CType(row.Cells(1), DataControlFieldCell).Text)
            c.DeleteSchedule(e.CommandArgument)
            ViewSchedules()

        ElseIf e.CommandName = "Forward" Then

            Literal1.Text = String.Empty

            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            lblForwardAmount.Text = CType(row.Cells(10), DataControlFieldCell).Text

            'Hidden Values 

            lblhiddenNewAllocation.Text = CType(row.Cells(5), DataControlFieldCell).Text
            lblhiddenDisbursed.Text = CType(row.Cells(7), DataControlFieldCell).Text
            lblhiddenTransferred.Text = CType(row.Cells(8), DataControlFieldCell).Text
            lblhiddenReturnToDBM.Text = CType(row.Cells(9), DataControlFieldCell).Text
            lblhiddenBalance.Text = CType(row.Cells(4), DataControlFieldCell).Text
            lblhiddenTransactioGuid.Text = CType(row.Cells(1), DataControlFieldCell).Text
            lblhiddendisburseScheduleGuid.Text = CType(row.Cells(0), DataControlFieldCell).Text
            lblhiddenStart.Text = CType(row.Cells(2), DataControlFieldCell).Text
            lblhiddenEnd.Text = CType(row.Cells(3), DataControlFieldCell).Text

            mp4.Show()
             
        End If

    End Sub

    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

        Try
            Dim del As New Cashier
            del.DeleteNCADeposit(Request.QueryString("guid").ToString)

            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-success alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-check '></i>  Successfully Deleted the Deposit")
            sb1.Append(" </div>")
            Literal1.Text = sb1.ToString

            Response.Redirect("NCA.aspx")
        Catch ex As Exception
            Dim sbx As New StringBuilder
            sbx.Append(" <div class='alert alert-danger alert-dismissable'>")
            sbx.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sbx.Append(" <i class='icon fa fa-exclamation-circle'></i> Thier are NCA Schedules for this NCA. Please Remove them before you Delete this schedule.")
            sbx.Append(" </div>")
            Literal1.Text = sbx.ToString
        End Try


    End Sub


    Sub UpdateNCA()

        Dim c3 As New Cashier
        c3.GUID = Request.QueryString("guid").ToString
        c3.AccountName = ddlAccount.SelectedItem.Text.Trim
        c3.TransactionNo = txtNCAControlNumber.Text
        c3.TransactionDate = txtTransactionDate.Text
        c3.Remarks = txtRemarks.Text
        c3.UpdatedBy = Name.Text
        c3.UpdatedDate = Now
        c3.UpdateNCA(c3)
         
    End Sub


    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

    End Sub

    Protected Sub gvSchedule_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvSchedule.SelectedIndexChanged
 
        Literal1.Text = String.Empty
        lblguids.Text = gvSchedule.SelectedValue.ToString
        lblDisbursementScheduleGuid.Text = gvSchedule.SelectedRow.Cells(0).Text
        txtStart.Text = gvSchedule.SelectedRow.Cells(2).Text
        txtEnd.Text = gvSchedule.SelectedRow.Cells(3).Text
        txtCarriedAmount01.Text = gvSchedule.SelectedRow.Cells(4).Text
        txtAmountAllocated01.Text = gvSchedule.SelectedRow.Cells(5).Text
        txtAmountForwarded01.Text = gvSchedule.SelectedRow.Cells(6).Text
        txtReturnDBM01.Text = gvSchedule.SelectedRow.Cells(9).Text
          
        mp3.Show()


    End Sub


    Protected Sub btnForward_Click(sender As Object, e As EventArgs) Handles btnForward.Click

        Dim forwardDate As System.DateTime
        Dim getNewExpiration As System.DateTime

        forwardDate = txtDateForward.Text
        getNewExpiration = forwardDate.AddDays(30)


        ' MsgBox("New Date" + forwardDate + "     <br/> New Expiration" + getNewExpiration)


        ' Add new Schedule
        ' Dim it As Decimal = CType(Trim(lblForwardAmount.Text), Decimal) + CType(Trim(lblhiddenNewAllocation.Text), Decimal) - CType(Trim(lblForwardAmount.Text), Decimal) - CType(Trim(lblhiddenReturnToDBM.Text), Decimal)

        Dim c1 As New Cashier
        c1.GUID = lblGUID.Text
        c1.TransactionModule = "NCA Recieved"
        c1.AccountName = ddlAccount.SelectedItem.Text
        c1.TransactionDate = txtDateForward.Text
        c1.Credited = CType(lblForwardAmount.Text, Decimal)
        c1.Debited = 0
        c1.UpdatedBy = Name.Text
        c1.CreatedBy = Name.Text
        c1.BankFlow = 1
        c1.InsertTransaction(c1)

        Dim remaining As Decimal = CType(lblhiddenNewAllocation.Text, Decimal) + CType(lblForwardAmount.Text, Decimal) - CType(lblForwardAmount.Text, Decimal) - CType(lblhiddenReturnToDBM.Text, Decimal)
        Cashier.UpdateDisbursementSchedule(lblhiddendisburseScheduleGuid.Text, CType(lblhiddenNewAllocation.Text, Decimal), CType(lblhiddenBalance.Text, Decimal), CType(lblForwardAmount.Text, Decimal), CType(lblhiddenReturnToDBM.Text, Decimal), remaining, lblhiddenStart.Text, lblhiddenEnd.Text)
        Cashier.InsertDisbursementSchedule(Request.QueryString("guid").ToString, ddlAccount.SelectedItem.Text, 0, CType(lblForwardAmount.Text, Decimal), 0, 0, CType(lblForwardAmount.Text, Decimal), forwardDate, getNewExpiration, lblGUID.Text, "None")

        Dim c As New Cashier
        c.GUID = lblhiddendisburseScheduleGuid.Text
        c.Credited = remaining
        c.UpdateTransaction(c)




        UpdateNCA()
        ViewSchedules()



    End Sub


    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Try

            Dim remaining As Decimal = CType(txtAmountAllocated01.Text, Decimal) + CType(txtCarriedAmount01.Text, Decimal) - CType(txtAmountForwarded01.Text, Decimal) - CType(txtReturnDBM01.Text, Decimal)
            Cashier.UpdateDisbursementSchedule(lblDisbursementScheduleGuid.Text, txtAmountAllocated01.Text, txtCarriedAmount01.Text, txtAmountForwarded01.Text, txtReturnDBM01.Text, remaining, txtStart.Text, txtEnd.Text)

            Dim c As New Cashier
            c.GUID = lblguids.Text
            c.Credited = remaining
            c.UpdateTransaction(c)

            Dim sbx As New StringBuilder
            sbx.Append(" <div class='alert alert-success alert-dismissable'>")
            sbx.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sbx.Append(" <i class='icon fa fa-check'></i> Successfully edited. ")
            sbx.Append(" </div>")
            Literal1.Text = sbx.ToString

            ViewSchedules()
        Catch ex As Exception
            Dim sbx As New StringBuilder
            sbx.Append(" <div class='alert alert-danger alert-dismissable'>")
            sbx.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sbx.Append(" <i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + "")
            sbx.Append(" </div>")
            Literal1.Text = sbx.ToString
        End Try

    End Sub


    



End Class
