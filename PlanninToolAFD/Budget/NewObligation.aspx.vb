Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls
Imports System.Drawing
Imports System.IO

Partial Class Budget_NewObligation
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
 
        End If
          
        If Not Page.IsPostBack Then
             
            lblTotalAmount.Text = "0.00"
            lblTotalAmount1.Text = "0.00"

            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(7) {New DataColumn("Payee1"), New DataColumn("FundSource1"), New DataColumn("Expenditure1"), New DataColumn("AmountType1"), New DataColumn("Expenditure"), New DataColumn("AmountType"), New DataColumn("ResponsiblityCenter"), New DataColumn("Amount")})
            ViewState("GVObligations") = dt
            GVobligation()

            Dim dts As New DataTable()
            dts.Columns.AddRange(New DataColumn(3) {New DataColumn("SourceDocument"), New DataColumn("DocumentDate"), New DataColumn("DocumentControlNumber"), New DataColumn("abcAmount")})
            ViewState("GVSourceDocuments") = dts
            GVPR()


            ViewExpenditures()
            ViewResponsibiltyCenter()
            GetFundSource()
            GenerateYear()
            GetPrNumbers()
        End If
         

    End Sub

    Sub GenerateYear()
         ddlAllocationYear.Items.Add("")
        For i As Integer = 2015 To Year(Now.AddYears(1))
            ddlAllocationYear.Items.Add(i.ToString)
        Next
         ddlAllocationYear.SelectedValue = Year(Now).ToString


    End Sub


    ' Expenditures

    Public Sub ViewExpenditures()

        Dim obl As New Obligation
        Dim ds As DataSet = obl.ViewEXP()

        Me.ddlExpenditure.DataSource = ds.Tables(0)
        Me.ddlExpenditure.DataTextField = "Description"
        Me.ddlExpenditure.DataValueField = "UACS"
        Me.ddlExpenditure.DataBind()

        For Each item As ListItem In Me.ddlExpenditure.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
            item.Attributes.Add("disabled", "disabled")
        Next

    End Sub

    ' / ' Expenditures


    ' Responsiblity Center

    Public Sub ViewResponsibiltyCenter()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.ViewDDlOffice()

        Me.ddlOfficeInCharge.DataSource = Ds.Tables(0)
        Me.ddlOfficeInCharge.DataTextField = "Description"
        Me.ddlOfficeInCharge.DataValueField = "Code"
        Me.ddlOfficeInCharge.DataBind()

        Me.ddlResponsibilityCenter.DataSource = Ds.Tables(0)
        Me.ddlResponsibilityCenter.DataTextField = "Description"
        Me.ddlResponsibilityCenter.DataValueField = "Code"
        Me.ddlResponsibilityCenter.DataBind()

   
    End Sub


    Protected Sub ddlOfficeInCharge_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlOfficeInCharge.SelectedIndexChanged
        GetPrNumbers()
    End Sub

    ' / Responsiblity Center


    Sub GetFundSource()

        Dim fs As New Obligation
        Dim ds As DataSet = fs.GetFundSourceDropdown(Office.Text)
        ddlFundSource.DataSource = ds.Tables(0)
        ddlFundSource.DataTextField = "FundSource"
        ddlFundSource.DataValueField = "FundSource"
        ddlFundSource.DataBind()

    End Sub

    ' Page Render

    Protected Sub Page_PreRender(sender As Object, e As EventArgs) Handles Me.PreRender

        ' One Obligation

        Dim obl As New Obligation

        For Each item As ListItem In Me.ddlExpenditure.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
            If obl.EXPDisabled(item.Value).ToString = False Then
                item.Attributes.Add("Style", "color:blue")
                item.Attributes.Add("disabled", "disabled")
            End If
        Next

        Dim dsb As New Obligation

        For Each itemx As ListItem In Me.ddlAmountType.Items
            itemx.Text = HttpUtility.HtmlDecode(itemx.Text)
            If obl.ATDisabled(itemx.Value).ToString = False Then
                itemx.Attributes.Add("Style", "color:blue")
                itemx.Attributes.Add("disabled", "disabled")
            End If
        Next


    End Sub

    ' /Page Render



    ' Dropdown Expense Class

    Public Sub ViewMOOE()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.viewmooe()
        ddlAmountType.DataSource = Ds.Tables(0)
        ddlAmountType.DataTextField = "At"
        ddlAmountType.DataValueField = "UACSs"
        ddlAmountType.DataBind()

        For Each item In ddlAmountType.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
        Next

    End Sub

    Public Sub ViewCO()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.viewco()
        ddlAmountType.DataSource = Ds.Tables(0)
        ddlAmountType.DataTextField = "At"
        ddlAmountType.DataValueField = "UACSs"
        ddlAmountType.DataBind()

        For Each item In ddlAmountType.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
        Next

    End Sub

    Public Sub ViewPS()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.viewps()
        ddlAmountType.DataSource = Ds.Tables(0)
        ddlAmountType.DataTextField = "At"
        ddlAmountType.DataValueField = "UACSs"
        ddlAmountType.DataBind()

        For Each item In ddlAmountType.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
        Next

    End Sub

    Public Sub ViewDC()
        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.viewdc()
        ddlAmountType.DataSource = Ds.Tables(0)
        ddlAmountType.DataTextField = "At"
        ddlAmountType.DataValueField = "UACSs"
        ddlAmountType.DataBind()

        For Each item In ddlAmountType.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
        Next

    End Sub

    Public Sub ViewNCE()
        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.viewnce()
        ddlAmountType.DataSource = Ds.Tables(0)
        ddlAmountType.DataTextField = "At"
        ddlAmountType.DataValueField = "UACSs"
        ddlAmountType.DataBind()

        For Each item In ddlAmountType.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
        Next
    End Sub

    Public Sub ViewFE()
        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.viewfe()
        ddlAmountType.DataSource = Ds.Tables(0)
        ddlAmountType.DataTextField = "At"
        ddlAmountType.DataValueField = "UACSs"
        ddlAmountType.DataBind()

        For Each item In ddlAmountType.Items
            item.Text = HttpUtility.HtmlDecode(item.Text)
        Next
    End Sub


    Protected Sub ddlExpenseType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlExpenseType.SelectedIndexChanged

        If ddlExpenseType.SelectedValue = "MOOE" Then

            lblet.Text = "MOOE"
            lblet.ForeColor = Color.Blue
            Me.ViewMOOE()


        ElseIf ddlExpenseType.SelectedValue = "CO" Then

            lblet.Text = "CO"
            lblet.ForeColor = Color.Red
            Me.ViewCO()


        ElseIf ddlExpenseType.SelectedValue = "PS" Then

            lblet.Text = "PS"
            lblet.ForeColor = Color.Green
            Me.ViewPS()


        ElseIf ddlExpenseType.SelectedValue = "NCE" Then

            lblet.Text = "NCE"
            lblet.ForeColor = Color.DarkOrange
            Me.ViewNCE()


        ElseIf ddlExpenseType.SelectedValue = "DC" Then

            lblet.Text = "DC"
            lblet.ForeColor = Color.BlueViolet
            Me.ViewDC()


        ElseIf ddlExpenseType.SelectedValue = "FE" Then

            lblet.Text = "FE"
            lblet.ForeColor = Color.Chartreuse
            Me.ViewFE()


        End If
    End Sub

    ' / Dropdown Expense Class


    ' Add obligations 

    Protected Sub GVobligation()
        GVObligations.DataSource = DirectCast(ViewState("GVObligations"), DataTable)
        GVObligations.DataBind()
    End Sub


    Protected Sub GVPR()
        GVSourceDocuments.DataSource = DirectCast(ViewState("GVSourceDocuments"), DataTable)
        GVSourceDocuments.DataBind()
    End Sub



    Dim obl As Decimal = 0
    Protected Sub btnAddObligation_Click(sender As Object, e As EventArgs) Handles btnAddObligation.Click

        Try
            lt1.Text = String.Empty

            For Each row As GridViewRow In GVObligations.Rows

                Dim mm As Decimal = CType(row.Cells(7).Text, Decimal)
                obl += mm.ToString

                If ddlFundSource.SelectedItem.Text.Contains("101") And (ddlExpenseType.SelectedValue = "MOOE" Or ddlExpenseType.SelectedValue = "CO") Then
                    If Obligation.WorkPlanAmount(ddlOfficeInCharge.SelectedValue, ddlAllocationYear.SelectedItem.Text, Trim(ddlExpenseType.SelectedValue)) < CType(obl + Obligation.ResponsibilityCenterAmount(ddlOfficeInCharge.SelectedValue, ddlAllocationYear.SelectedItem.Text) + CType(txtAmount.Text, Decimal), Decimal) Then
                        Throw New Exception("Obligation Amount of " + ddlOfficeInCharge.SelectedItem.Text + " for " + ddlExpenseType.SelectedValue + " Exceeds the Internal Allocation Amount.")
                    End If
                ElseIf ddlFundSource.SelectedItem.Text.Contains("101") And Trim(ddlExpenseType.SelectedValue = "PS") Then
                    If Obligation.WorkPlanAmount("AFD", ddlAllocationYear.SelectedItem.Text, Trim(ddlExpenseType.SelectedValue)) < CType(obl + Obligation.ResponsibilityCenterAmount("AFD", ddlAllocationYear.SelectedItem.Text) + CType(txtAmount.Text, Decimal), Decimal) Then
                        Throw New Exception("Obligation Amount of  " + ddlExpenseType.SelectedValue + " Exceeds the Internal Allocation Amount.")

                    End If
                End If


            Next

            If ddlFundSource.SelectedItem.Text.Contains("101") And (ddlExpenseType.SelectedValue = "MOOE" Or ddlExpenseType.SelectedValue = "CO") Then

                If Obligation.WorkPlanAmount(ddlOfficeInCharge.SelectedValue, ddlAllocationYear.SelectedItem.Text, Trim(ddlExpenseType.SelectedValue)) < Obligation.ResponsibilityCenterAmount(ddlOfficeInCharge.SelectedValue, ddlAllocationYear.SelectedItem.Text) + CType(txtAmount.Text, Decimal) Then
                    Throw New Exception("Obligation Amount of " + ddlOfficeInCharge.SelectedItem.Text + " for " + ddlExpenseType.SelectedValue + " Exceeds the Internal Allocation Amount.")

                Else
                    Dim dt As DataTable = DirectCast(ViewState("GVObligations"), DataTable)
                    '   Dim getRcenters As String = ddlResponsibilityCenter.SelectedValue
                    Dim getRcenter As String = ddlOfficeInCharge.SelectedValue
                    If String.IsNullOrEmpty(getRcenter) Then
                        getRcenter = "None"
                    End If
                    dt.Rows.Add(DBNull.Value.ToString, ddlFundSource.SelectedItem.Text, ddlExpenditure.SelectedItem.Text, ddlAmountType.SelectedItem.Text, ddlExpenditure.SelectedValue, ddlAmountType.SelectedValue, getRcenter, txtAmount.Text.Trim())
                    ViewState("GVObligations") = dt
                    GVobligation()
                    txtAmount.Text = String.Empty
                End If

            ElseIf (ddlFundSource.SelectedItem.Text.Contains("101") And ddlExpenseType.SelectedValue = "PS") Then

                If Obligation.WorkPlanAmount("AFD", ddlAllocationYear.SelectedItem.Text, Trim(ddlExpenseType.SelectedValue)) < Obligation.ResponsibilityCenterAmount("AFD", ddlAllocationYear.SelectedItem.Text) + CType(txtAmount.Text, Decimal) Then
                    Throw New Exception("Obligation Amount for " + ddlExpenseType.SelectedValue + " Exceeds the Internal Allocation Amount.")


                Else
                    Dim dt As DataTable = DirectCast(ViewState("GVObligations"), DataTable)
                    '   Dim getRcenters As String = ddlResponsibilityCenter.SelectedValue
                    Dim getRcenter As String = ddlOfficeInCharge.SelectedValue
                    If String.IsNullOrEmpty(getRcenter) Then
                        getRcenter = "None"
                    End If
                    dt.Rows.Add(DBNull.Value.ToString, ddlFundSource.SelectedItem.Text, ddlExpenditure.SelectedItem.Text, ddlAmountType.SelectedItem.Text, ddlExpenditure.SelectedValue, ddlAmountType.SelectedValue, getRcenter, txtAmount.Text.Trim())
                    ViewState("GVObligations") = dt
                    GVobligation()
                    txtAmount.Text = String.Empty
                End If

            Else
                Dim dt As DataTable = DirectCast(ViewState("GVObligations"), DataTable)
                Dim getRcenter As String = ddlResponsibilityCenter.SelectedValue
                '  Dim getRcenter As String = ddlOfficeInCharge.SelectedValue
                If String.IsNullOrEmpty(getRcenter) Then
                    getRcenter = "None"
                End If

                dt.Rows.Add(DBNull.Value.ToString, ddlFundSource.SelectedItem.Text, ddlExpenditure.SelectedItem.Text, ddlAmountType.SelectedItem.Text, ddlExpenditure.SelectedValue, ddlAmountType.SelectedValue, getRcenter, txtAmount.Text.Trim())

                ViewState("GVObligations") = dt
                GVobligation()

                txtAmount.Text = String.Empty

            End If

        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i > " + ex.Message.ToString + "")
            sb.Append(" </div>")

            lt1.Text = sb.ToString
        End Try


    End Sub

    ' / Add obligations


    Protected Sub GVObligations_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GVObligations"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GVObligations") = dt
        GVobligation()

        lt1.Text = String.Empty

        If Me.GVObligations.Rows.Count = 0 Then
            lblTotalAmount.Text = "0.00"
            lblTotalAmount1.Text = "0.00"
        End If

    End Sub

    Dim AmountTotal As Decimal = 0

    Protected Sub GVObligation_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            AmountTotal += Decimal.Parse(e.Row.Cells(7).Text)
            String.Format("0:C", Me.lblTotalAmount.Text)
            Me.lblTotalAmount.Text = AmountTotal.ToString()
            Me.lblTotalAmount1.Text = AmountTotal.ToString("#,##0.00")

        End If

    End Sub


    Sub InsertObligation()

        Try

            Dim guids As String = Guid.NewGuid.ToString

            Dim io As New Obligation
            io.GUIDed = guids.ToString
            io.Type = ddlExpenseType.SelectedValue
            io.ObligationDate = txtObligationDate.Text
            io.ObligationCN = txtControlNumber.Text
            io.Address = txtAddress.Text
            io.RCenter = txtOffice.Text
            io.AllocationYear = ddlAllocationYear.SelectedItem.Text
            io.Amount = lblTotalAmount.Text
            io.DisbursedAmount = lblTotalAmount.Text
            io.FundSource = "NULL"
            io.Payee = txtPayee.Text
            io.Region = Office.Text
            io.Particulars = txtParticular.Text
            io.DocumentType = "NULL"
            io.xCreatedBy = Name.Text


            io.InsertOB(io)



            For Each row As GridViewRow In GVObligations.Rows
                Obligation.InsertMultipleExpense(guids.ToString, ddlExpenseType.SelectedValue, DBNull.Value.ToString, row.Cells(1).Text, row.Cells(6).Text, row.Cells(4).Text, row.Cells(5).Text, row.Cells(7).Text)
            Next
            For Each row1 As GridViewRow In GVSourceDocuments.Rows
                Obligation.InsertDocuments(guids.ToString, row1.Cells(0).Text, row1.Cells(1).Text, row1.Cells(2).Text, row1.Cells(3).Text)
            Next

            Obligation.AddObligatedAmount(ddlOfficeInCharge.SelectedValue, ddlExpenseType.SelectedValue, +CType(lblTotalAmount.Text, Decimal), ddlAllocationYear.SelectedItem.Text)


            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Added new Obligation in the database")
            sb.Append(" </div>")

            lt1.Text = sb.ToString

        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> You cannot INSERT duplicate records.")
            sb.Append(" </div>")

            lt1.Text = sb.ToString

        End Try


    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        InsertObligation() 
    End Sub



    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        Response.Redirect("NewObligation.aspx")
        ' ClearText()
    End Sub


    Sub ClearText()

        lt1.Text = String.Empty
        txtObligationDate.Text = String.Empty
        txtAmount.Text = String.Empty
        txtControlNumber.Text = String.Empty
        txtPayee.Text = String.Empty
        txtParticular.Text = String.Empty
        txtabcAmount.Text = String.Empty
        txtDocumentControlNumber.Text = String.Empty
        Me.txtDocumentDate.Text = String.Empty
        lblTotalAmount.Text = "0.00"

        GVObligations.DataSource = Nothing
        GVObligations.DataBind()

        GVSourceDocuments.DataSource = Nothing
        GVSourceDocuments.DataBind()


    End Sub
   


    Protected Sub ddlDocumentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDocumentType.SelectedIndexChanged

        If ddlDocumentType.SelectedItem.Text = "Purchase Request" Then
            '   PanelPR.Visible = True  
        Else
            '   PanelPR.Visible = False
        End If

    End Sub

    ' 

    Sub GetPrNumbers()
        Dim pr As New PurchaseRequest
        Dim ds As DataSet = pr.GetPRNumbers(ddlResponsibilityCenter.SelectedValue.ToString)
        GVgetPRs.DataSource = ds.Tables(0)
        GVgetPRs.DataBind()
    End Sub


    Protected Sub GVgetPRs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVgetPRs.SelectedIndexChanged
        prguid.Value = GVgetPRs.SelectedValue.ToString
        txtDocumentDate.Text = GVgetPRs.SelectedRow.Cells(3).Text
        txtDocumentControlNumber.Text = GVgetPRs.SelectedRow.Cells(1).Text
        txtabcAmount.Text = GVgetPRs.SelectedRow.Cells(2).Text
    End Sub


    Protected Sub btnSavePR_Click(sender As Object, e As EventArgs) Handles btnSavePR.Click

        '   PurchaseRequest.UpdatePRStatus(prguid.Value, "Obligated") 
        Dim dt As DataTable = DirectCast(ViewState("GVSourceDocuments"), DataTable)
        dt.Rows.Add(ddlDocumentType.SelectedItem.Text, txtDocumentDate.Text, txtDocumentControlNumber.Text, txtabcAmount.Text)
        ViewState("GVSourceDocuments") = dt
        GVPR()

    End Sub

    Protected Sub GVPurchaseRequest_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GVSourceDocuments"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GVSourceDocuments") = dt
        GVPR()

        lt1.Text = String.Empty

    End Sub






End Class
