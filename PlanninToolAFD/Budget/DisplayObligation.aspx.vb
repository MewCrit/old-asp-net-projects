Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls
Imports System.Drawing
Imports System.IO


Partial Class Budget_DisplayObligation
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


            AddObligationPanel.Visible = False
            GenerateYear()
            GetFundSource()
            LoadObligation()
            ViewExpenses()
            ViewResponsibiltyCenter()
            ViewExpenditures()
            ViewPRs()
            GetXpenseTypeObjectCode()
            GetPrNumbers()
        End If


        '      Page.Header.Title = lb

        If ddlDocumentType.SelectedItem.Text = "Purchase Request".Trim Then
            'PanelPR.Visible = True
        Else
            ' PanelPR.Visible = False
        End If


    End Sub

    Sub GenerateYear()

        ddlAllocationYear.Items.Add("")

        For i As Integer = 2015 To Year(Now)

            ddlAllocationYear.Items.Add(i) 

        Next
        ddlAllocationYear.SelectedValue = Year(Now)

    End Sub



    Public Sub ViewResponsibiltyCenter()

        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.ViewDDlOffice()

        Me.ddlOfficeInCharge.DataSource = Ds.Tables(0)
        Me.ddlOfficeInCharge.DataTextField = "Description"
        Me.ddlOfficeInCharge.DataValueField = "Code"
        Me.ddlOfficeInCharge.DataBind()
         
        'Me.ddlResponsibilityCenter.DataSource = Ds.Tables(0)
        'Me.ddlResponsibilityCenter.DataTextField = "Description"
        'Me.ddlResponsibilityCenter.DataValueField = "Code"
        'Me.ddlResponsibilityCenter.DataBind()


    End Sub


    Sub LoadObligation()
        Dim gop As New Obligation
        gop = Obligation.getObligationProfile(Request.QueryString("guid").ToString)
        If Not gop.GUIDed Is Nothing Then


            lblExpenseClass.Text = gop.Type.ToString

            If lblExpenseClass.Text = "MOOE" Then
                lblExpenseClass.ForeColor = Color.Blue
            ElseIf lblExpenseClass.Text = "CO" Then
                lblExpenseClass.ForeColor = Color.Red
            ElseIf lblExpenseClass.Text = "PS" Then
                lblExpenseClass.ForeColor = Color.Green
            ElseIf lblExpenseClass.Text = "DC" Then
                lblExpenseClass.ForeColor = Color.DarkViolet
            ElseIf lblExpenseClass.Text = "FE" Then
                lblExpenseClass.ForeColor = Color.LightGreen
            ElseIf lblExpenseClass.Text = "NCE" Then
                lblExpenseClass.ForeColor = Color.Orange
            End If

            Me.ddlAllocationYear.SelectedItem.Text = gop.AllocationYear.ToString
            Me.txtObligationDate.Text = gop.ObligationDate.ToString.Replace("12:00:00 AM", "")
            Me.txtControlNumber.Text = gop.ObligationCN.ToString
            Me.txtOffice.Text = gop.RCenter.ToString
            Me.txtAddress.Text = gop.Address.ToString
            ' Me.lblTotalAmount.Text = String.Format("{0:N}", gop.Amount - 0)
            ' Me.ddlFundSource.SelectedItem.Text = gop.FundSource.ToString
            ' Me.ddlOfficeInCharge.SelectedValue = gop.RCenter.ToString
            Me.txtParticular.Text = gop.Particulars.ToString 
            Me.txtPayee.Text = gop.Payee.ToString
            Page.Header.Title = gop.Payee.ToString + " - Obligation"
            '  Me.ddlDocumentType.SelectedItem.Text = gop.DocumentType.ToString
            Me.ddlExpenseType.SelectedValue = gop.Type.ToString
        End If

    End Sub

    Public Sub ViewPRs()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewMultiplePR(Request.QueryString("guid").ToString)
        GVDocuments.DataSource = ds.Tables(0)
        GVDocuments.DataBind()

    End Sub


    Protected Sub ddlOfficeInCharge_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlOfficeInCharge.SelectedIndexChanged
        GetPrNumbers()
    End Sub

    Sub GetFundSource()

        Dim fs As New Obligation
        Dim ds As DataSet = fs.GetFundSourceDropdown(Office.Text)
        ddlFundSource.DataSource = ds.Tables(0)
        ddlFundSource.DataTextField = "FundSource"
        ddlFundSource.DataValueField = "FundSource"
        ddlFundSource.DataBind()

    End Sub

    Protected Sub btnOpenObligationPanel_Click(sender As Object, e As EventArgs) Handles btnOpenObligationPanel.Click
        AddObligationPanel.Visible = True
        btnOpenObligationPanel.Visible = False

    End Sub
    Protected Sub btnCancelAddObligation_Click(sender As Object, e As EventArgs) Handles btnCancelAddObligation.Click
        AddObligationPanel.Visible = False
        btnOpenObligationPanel.Visible = True
    End Sub

    Public Sub ViewExpenses()

        Dim ve As New Obligation
        Dim ds As DataSet = ve.ViewExtra(Request.QueryString("guid").ToString)
        GVObligations.DataSource = ds.Tables(0)
        GVObligations.DataBind()

    End Sub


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
        GetXpenseTypeObjectCode()
    End Sub

    Sub GetXpenseTypeObjectCode()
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

    Protected Sub btnAddObligation_Click(sender As Object, e As EventArgs) Handles btnAddObligation.Click

        Try 
            If ddlFundSource.SelectedItem.Text.Contains("101") And (ddlExpenseType.SelectedValue = "MOOE" Or ddlExpenseType.SelectedValue = "CO") Then

                If Obligation.WorkPlanAmount(ddlOfficeInCharge.SelectedValue, ddlAllocationYear.SelectedItem.Text, ddlExpenseType.SelectedValue) < Obligation.ResponsibilityCenterAmount(ddlOfficeInCharge.SelectedValue, ddlAllocationYear.SelectedItem.Text) + CType(txtAmount.Text, Decimal) Then
                    Throw New Exception("Obligation Amount of " + ddlOfficeInCharge.SelectedItem.Text + " Exceeds the Internal Allocation Amount.")
                Else

                    ' Dim getOffice As String = ddlResponsibilityCenter.SelectedValue
                    Dim getOffice As String = ddlOfficeInCharge.SelectedValue.ToString
                    If String.IsNullOrEmpty(getOffice) Then
                        getOffice = "None"
                    End If
                    Obligation.InsertMultipleExpense(Request.QueryString("guid").ToString, ddlExpenseType.SelectedValue, txtPayee.Text, ddlFundSource.SelectedItem.Text, getOffice, ddlExpenditure.SelectedValue.ToString, ddlAmountType.SelectedValue.ToString, txtAmount.Text)
                    Obligation.EditedObligatedAmount(ddlOfficeInCharge.SelectedValue, ddlExpenseType.Text, +CType(txtAmount.Text, Decimal), ddlAllocationYear.SelectedValue)
                    ViewExpenses()
                    txtAmount.Text = String.Empty
                End If

            ElseIf ddlFundSource.SelectedItem.Text.Contains("101") And (ddlExpenseType.SelectedValue = "PS") Then

                If Obligation.WorkPlanAmount("AFD", ddlAllocationYear.SelectedItem.Text, ddlExpenseType.SelectedValue) < Obligation.ResponsibilityCenterAmount("AFD", ddlAllocationYear.SelectedItem.Text) + CType(txtAmount.Text, Decimal) Then
                    Throw New Exception("Obligation Amount of " + ddlOfficeInCharge.SelectedItem.Text + " Exceeds the Internal Allocation Amount.")
                Else

                    ' Dim getOffice As String = ddlResponsibilityCenter.SelectedValue
                    Dim getOffice As String = ddlOfficeInCharge.SelectedValue.ToString
                    If String.IsNullOrEmpty(getOffice) Then
                        getOffice = "None"
                    End If
                    Obligation.InsertMultipleExpense(Request.QueryString("guid").ToString, ddlExpenseType.SelectedValue, txtPayee.Text, ddlFundSource.SelectedItem.Text, getOffice, ddlExpenditure.SelectedValue.ToString, ddlAmountType.SelectedValue.ToString, txtAmount.Text)
                    Obligation.EditedObligatedAmount(ddlOfficeInCharge.SelectedValue, ddlExpenseType.Text, +CType(txtAmount.Text, Decimal), ddlAllocationYear.SelectedValue)

                    ViewExpenses()
                    txtAmount.Text = String.Empty
                End If


            End If
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append("<i class='icon fa fa-close'></i> " + ex.Message.ToString + "")
            sb.Append("</div>")
            lt1.Text = sb.ToString
        End Try

    End Sub



    Dim AmountTotal As Decimal = 0

    Protected Sub GVObligation_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            AmountTotal += Decimal.Parse(e.Row.Cells(5).Text)
            String.Format("0:C", Me.lblTotalAmount.Text)
            Me.lblTotalAmount.Text = AmountTotal.ToString - 0
            Me.lblTotalAmount1.Text = AmountTotal.ToString("#,##0.00")

        End If

    End Sub


    Protected Sub GVObligations_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            Dim row As GridViewRow = CType(CType(e.CommandSource, Control).NamingContainer, GridViewRow)
            Dim del As New Obligation
            del.DeleteExpense(e.CommandArgument)
            Obligation.EditedObligatedAmount(row.Cells(0).Text, ddlExpenseType.SelectedValue, -CType(row.Cells(5).Text, Decimal), ddlAllocationYear.SelectedValue)

            If GVObligations.Rows.Count = 0 Then
                lblTotalAmount1.Text = "0.00"
                lblTotalAmount.Text = "0.00"
            End If

            ViewExpenses()

        End If

    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(control As Control)

    End Sub

    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            Obligation.EditedObligatedAmount(ddlOfficeInCharge.SelectedValue, ddlExpenseType.SelectedValue, -CType(lblTotalAmount.Text, Decimal), ddlAllocationYear.SelectedValue)

            Dim delete As New Obligation
            delete.DeleteObligation(Request.QueryString("guid").ToString)

            Response.Redirect("Obligation.aspx")
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append("<i class='icon fa fa-close'></i> " + ex.Message.ToString + "")
            sb.Append("</div>")

            lt1.Text = sb.ToString
        End Try


    End Sub



    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Try

            If Me.GVObligations.Rows.Count = 0 Then
                Throw New Exception("You can't Save this obligation if Expense is 0 ")
            End If


            Dim upd As New Obligation
            upd.GUIDed = Request.QueryString("guid").ToString
            upd.Type = ddlExpenseType.SelectedValue
            upd.ObligationDate = txtObligationDate.Text
            upd.ObligationCN = txtControlNumber.Text
            upd.RCenter = txtOffice.Text
            upd.Address = txtAddress.Text
            upd.AllocationYear = ddlAllocationYear.SelectedItem.Text
            upd.Amount = lblTotalAmount.Text
            upd.DisbursedAmount = lblTotalAmount.Text
            upd.FundSource = "x"
            upd.Particulars = txtParticular.Text
            upd.Payee = txtPayee.Text
            upd.DocumentType = ddlDocumentType.SelectedItem.Text
            upd.xUpdatedBy = Name.Text
            upd.UpdateObligation(upd)

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append("<i class='icon fa fa-check'></i> Successfully Edited this Obligation.  <a href='NewObligation.aspx'>Click here to add more Obligation</a>")
            sb.Append("</div>")

            lt1.Text = sb.ToString
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append("<i class='icon fa fa-close'></i> " + ex.Message.ToString + "")
            sb.Append("</div>")

            lt1.Text = sb.ToString
        End Try


    End Sub



    Protected Sub GVPurchaseRequest_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then

            Dim del As New Obligation
            del.DeleteMultiplePR(e.CommandArgument) 
            ViewPRs()

        End If

    End Sub

    Sub GetPrNumbers()

        Dim pr As New PurchaseRequest
        Dim ds As DataSet = pr.GetPRNumbers(ddlOfficeInCharge.SelectedItem.Text)
        GVgetPRs.DataSource = ds.Tables(0)
        GVgetPRs.DataBind()

    End Sub

     
    Protected Sub btnSavePR_Click(sender As Object, e As EventArgs) Handles btnSavePR.Click
        Obligation.InsertDocuments(Request.QueryString("guid").ToString, ddlDocumentType.SelectedItem.Text, Me.txtDocumentDate.Text, txtPRControlNumber.Text, txtabcAmount.Text)
        ViewPRs()
    End Sub

    Protected Sub GVgetPRs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVgetPRs.SelectedIndexChanged
        '  prguid.Value = GVgetPRs.SelectedValue.ToString
        txtDocumentDate.Text = GVgetPRs.SelectedRow.Cells(3).Text
        txtPRControlNumber.Text = GVgetPRs.SelectedRow.Cells(1).Text
        txtabcAmount.Text = GVgetPRs.SelectedRow.Cells(2).Text

    End Sub

    Protected Sub ddlDocumentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDocumentType.SelectedIndexChanged
        If ddlDocumentType.SelectedItem.Text = "Purchase Request" Then
            ' PanelPR.Visible = True
        Else
            ' PanelPR.Visible = False
        End If
    End Sub




   
End Class
