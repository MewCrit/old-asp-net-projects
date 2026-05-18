Imports System.Data


Partial Class Cashier_ReceiptBooks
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

        If Not Page.IsPostBack Then
            GenerateYear()
            LoadReceiptBook()
        End If


    End Sub



    Sub GenerateYear() 
        ddlRecieptYear.Items.Add("") 
        For i As Integer = 2015 To Year(Now)
            ddlRecieptYear.Items.Add(i.ToString)
        Next 
        ddlRecieptYear.SelectedValue = Year(Now) 

    End Sub



    Protected Sub btnAddNewReceipt_Click(sender As Object, e As EventArgs) Handles btnAddNewReceipt.Click
        Literal1.Text = String.Empty
        MultiView1.ActiveViewIndex = 1

    End Sub



    Sub InsertNewReceiptRegistry()

        Dim newGuid As String = Guid.NewGuid.ToString

        Dim irp1 As New Reciept
        irp1.GUID = newGuid.ToString
        irp1.RecieptBookName = txtRecieptBookName.Text
        irp1.SerialNoStart = txtStart.Text
        irp1.SerialNoEnd = txtEnd.Text
        irp1.DateReceived = txtDate.Text
        irp1.CreatedBy = Name.Text
        irp1.CreatedDate = Now
        irp1.Office = Office.Text
        irp1.ReceiptBookCode = txtReceiptCode.Text
        irp1.InsertReceiptBooks(irp1)


        For i As Integer = CType(txtStart.Text, Integer) To CType(txtEnd.Text, Integer)

            Dim irp As New Reciept
            irp.GUID = Guid.NewGuid.ToString
            irp.ReceiptBookGUID = newGuid.ToString
            irp.SerialNo = i.ToString.PadLeft(Len(Me.txtEnd.Text.ToString), "0")
            irp.Status = "Available"
            irp.FaceValue = "0"
            irp.TransactionDate = txtDate.Text
            irp.CreatedBy = Name.Text
            irp.CreatedDate = Now
            irp.Office = Office.Text
            irp.InsertReceiptRegistry(irp)

        Next

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved a new Reciept Book.")
        sb.Append("</div>")

        Literal1.Text = sb.ToString

    End Sub


    Protected Sub btnPost_Click(sender As Object, e As EventArgs) Handles btnPost.Click


        Try
             
            If CType(Trim(txtStart.Text), Integer) > CType(Trim(txtEnd.Text), Integer) Then
                Throw New Exception("The Serial End is more bigger than the Serial Start")

            End If

            InsertNewReceiptRegistry()
            LoadReceiptBook()

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i>" + ex.Message.ToString + ".")
            sb.Append("</div>")

            Literal1.Text = sb.ToString
        End Try

    End Sub


    Protected Sub btnSearchReciept_Click(sender As Object, e As EventArgs) Handles btnSearchReciept.Click
        LoadReceiptBook()
    End Sub


    Sub LoadReceiptBook()

        Dim lrr As New Reciept
        Dim ds As DataSet = lrr.DisplayReceivedBooks(txtSearchReceipt.Text.Trim, ddlRecieptYear.SelectedValue.ToString, Office.Text)
        GVLoadRecieptBooks.DataSource = ds.Tables(0)
        GVLoadRecieptBooks.DataBind()

    End Sub


    Protected Sub GVLoadRecieptBooks_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVLoadRecieptBooks.SelectedIndexChanged

        MultiView1.ActiveViewIndex = 2
        lblhiddenguid.Text = GVLoadRecieptBooks.SelectedValue.ToString
        LoadReceiptregistry()

    End Sub



    Sub LoadReceiptregistry()

        Dim lrr As New Reciept
        Dim ds As DataSet = lrr.GetReciepts(lblhiddenguid.Text, txtSearch.Text.Trim)
        Me.gvReceiptStatus.DataSource = ds.Tables(0)
        Me.gvReceiptStatus.DataBind()

    End Sub



    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadReceiptregistry()
        Literal1.Text = String.Empty
        MultiView1.ActiveViewIndex = 2
    End Sub


    Protected Sub gvReceiptStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvReceiptStatus.SelectedIndexChanged

        Literal1.Text = String.Empty

        Dim actionbutton As Button = CType(gvReceiptStatus.SelectedRow.Cells(4).FindControl("btnCancelReceipt"), Button)
        Dim sStatus As String = String.Empty

        If actionbutton.Text = "Cancel" Then
            sStatus = "Cancelled"

            If Me.gvReceiptStatus.SelectedRow.Cells(2).Text = "&nbsp;" Then

                Dim u1 As New Reciept
                u1.GUID = gvReceiptStatus.SelectedValue.ToString
                u1.Status = sStatus
                u1.UpdatedBy = Name.Text
                u1.UpdatedDate = Now
                u1.UpdateReceipt(u1)

            Else

                Dim u1 As New Reciept
                u1.GUID = gvReceiptStatus.SelectedValue.ToString
                u1.Status = sStatus
                u1.UpdatedBy = Name.Text
                u1.UpdatedDate = Now
                u1.UpdateReceipt(u1)

            End If

        ElseIf actionbutton.Text = "Revert" Then

            If Me.gvReceiptStatus.SelectedRow.Cells(2).Text = "&nbsp;" Then
                sStatus = "Available"
            Else
                sStatus = "Used"
            End If

            Dim gs As New Reciept
            gs.GUID = gvReceiptStatus.SelectedValue.ToString
            gs.Status = sStatus.ToString
            gs.UpdatedBy = Name.Text
            gs.UpdatedDate = Now
            gs.UpdateReceiptER(gs)

        End If

        LoadReceiptregistry()
        MultiView1.ActiveViewIndex = 2
    End Sub


    Protected Sub gvReceiptStatus_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim b As Button = CType(e.Row.Cells(Me.gvReceiptStatus.Columns.Count - 1).FindControl("btnCancelReceipt"), Button)
            Dim sNo As String = e.Row.Cells(0).Text
            If e.Row.Cells(1).Text = "Cancelled" Then
                b.Text = "Revert"
                b.ToolTip = "Click to Revert back."
                b.OnClientClick = "return confirm('This action will remove the Receipt with Serial No: " + sNo.ToString + " from cancelled Receipts. Do you want to Continue?');"
            Else
                b.Text = "Cancel"
                b.ToolTip = "Click to cancel this Receipt."
                b.OnClientClick = "return confirm('This action will cancel the Receipt with Serial No: " + sNo.ToString + " . Do you want to Continue?');"
            End If

        End If

    End Sub


    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

        MultiView1.ActiveViewIndex = 0
        Reciept.DeleteAllRecieptBooks(lblhiddenguid.Text)
        LoadReceiptregistry()
        LoadReceiptBook()

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Reciept Books.")
        sb.Append("</div>")

        Literal1.Text = sb.ToString
    End Sub




    Protected Sub GVLoadRecieptBooks_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVLoadRecieptBooks.PageIndex = e.NewPageIndex
        Literal1.Text = String.Empty
        LoadReceiptBook()
    End Sub

    Protected Sub ddlRecieptYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRecieptYear.SelectedIndexChanged
        LoadReceiptBook()
        Literal1.Text = String.Empty
    End Sub
End Class
