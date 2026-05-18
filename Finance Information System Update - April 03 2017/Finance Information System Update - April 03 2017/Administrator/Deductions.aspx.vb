Imports System.Data
Imports System.Text
Partial Class Administrator_Deductions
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
            
              
        End If


        If Not Page.IsPostBack Then
            GetDeductionList()
            loadDeductionCodes()
        End If


    End Sub


    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        InsertDeduction()
    End Sub


    Sub InsertDeduction()

        Disbursement.InsertDeductions(txtDecuduct.Text, ddlCode.SelectedItem.Text, ddlCode.SelectedValue)
        GetDeductionList()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Save deductions in the database")
        sb.Append("</div>")
        Literal1.Text = sb.ToString

    End Sub



    Protected Sub GVDeduction_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Disbursement.DeleteDuction(e.CommandArgument)
            GetDeductionList()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Remove Deduction.")
            sb.Append("</div>")
            Literal1.Text = sb.ToString
        End If


    End Sub


    Sub loadDeductionCodes()

        Dim ldc As New AllocationBudget
        Dim ds As DataSet = ldc.DeductionObjectsCodes(ddlTypings.SelectedValue)
        ddlCode.DataTextField = "At"
        ddlCode.DataValueField = "UACSs"
        ddlCode.DataSource = ds.Tables(0)
        ddlCode.DataBind()

    End Sub


    Sub GetDeductionList()

        Dim vo As New Disbursement
        Dim ds As DataSet = vo.DisplayDeductions
        GVDeduction.DataSource = ds.Tables(0)
        GVDeduction.DataBind() 

    End Sub






    Protected Sub ddlTypings_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlTypings.SelectedIndexChanged
        loadDeductionCodes()
    End Sub
End Class
