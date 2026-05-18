Imports System.Data
Imports System.IO


Partial Class Cashier_ViewPayee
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
            PayeeProfile()
            ReadPayeeTransaction()
        End If
    End Sub



    Sub PayeeProfile()
         
        Dim pp As New Cashier
        pp = Cashier.GetPayeeProfile(Request.QueryString("guid").ToString)
        txtPayee.Text = pp.Payee.ToString
        txtAccountNumber.Text = pp.AccountNo.ToString
        txtAccountType.Text = pp.AccountType
        txtBankBranch.Text = pp.BankName.ToString
        txtID.Text = pp.SerialNo.ToString
        Image1.ImageUrl = pp.FilePath.ToString
        lblPayee.Text = pp.Payee.ToString
        HyperLink1.NavigateUrl = pp.FilePath.ToString
        HyperLink1.Text = pp.FileName.ToString
        HyperLink2.Text = pp.FileSize
        Page.Header.Title = "Payee: " + pp.Payee.ToString

    End Sub



    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or Cashier.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-close'></i> Not a valid format.")
                sb.Append(" </div>")
                Literal1.Text = sb.ToString

            Else

                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Cashier/Images/" + sGUID + Path.GetExtension(fu.FileName).ToString
                fu.SaveAs(MapPath(sGUIDPath.ToString))

                Return sGUIDPath.ToString
            End If

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>" + ex.Message.ToString + "")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
        End Try

    End Function


    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Try
            Literal1.Text = String.Empty
            Dim photo As String = UploadFile(fu1).ToString
            HyperLink1.NavigateUrl = photo.ToString
            HyperLink1.Text = fu1.FileName
            HyperLink2.Text = fu1.FileContent.Length.ToString

            Me.Image1.ImageUrl = HyperLink1.NavigateUrl

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> Not a valid format.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString

        End Try
    End Sub


    Sub EditPayee()
        Try
            Dim payeeGuid As String = Request.QueryString("guid").ToString
            Cashier.PayeeRegister(payeeGuid, txtPayee.Text, txtAccountNumber.Text, txtAccountType.Text, txtBankBranch.Text, txtID.Text, Office.Text, Now, Name.Text, Name.Text, Now)
            Cashier.UploadID(payeeGuid.ToString, HyperLink1.Text, HyperLink1.NavigateUrl, HyperLink2.Text, Now)
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved Payee <b>" + txtPayee.Text + "<b/>.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString

        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i>  " + ex.Message.ToString + "")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
        End Try

    End Sub


    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        Try
            Cashier.DeletePayee(Request.QueryString("guid").ToString)
            Response.Redirect("Payees.aspx")
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> Not a valid format.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
        End Try
    End Sub

    Protected Sub bnEdit_Click(sender As Object, e As EventArgs) Handles bnEdit.Click
        EditPayee()
    End Sub


    Sub ReadPayeeTransaction()

        Dim rpt As New Cashier
        Dim ds As DataSet = rpt.ReadPayeeTransaction(txtAccountNumber.Text.Trim)
        GVTransaction.DataSource = ds.Tables(0)
        GVTransaction.DataBind()



    End Sub


    Protected Sub GVTransaction_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVTransaction.PageIndex = e.NewPageIndex
        ReadPayeeTransaction()
    End Sub

    Protected Sub GVTransaction_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
           

            If e.Row.Cells(2).Text = "MDS Check" Then
                e.Row.Cells(2).Text = "<span class='badge bg-green'>Mds Check</span>"
            ElseIf e.Row.Cells(2).Text = "ADA" Then
                e.Row.Cells(2).Text = "<span class='badge bg-red'>ADA</span>"
            Else
                e.Row.Cells(2).Text = "<span class='badge bg-blue'>Commercial Check</span>"

            End If

            If e.Row.Cells(3).Text = "Release" Then
                e.Row.Cells(3).Text = "<span class='badge bg-green'>Release</span>"

            Else
                e.Row.Cells(3).Text = "<span class='badge bg-red'>Cancel</span>"

            End If
        End If
    End Sub

    Protected Sub GVTransaction_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVTransaction.SelectedIndexChanged
        Response.Redirect("Release.aspx?guid=" + GVTransaction.SelectedValue.ToString)
    End Sub
End Class
