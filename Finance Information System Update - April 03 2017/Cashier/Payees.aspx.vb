Imports System.Data
Imports System.IO

Partial Class Cashier_Payees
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
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString 
            End If


            GetPayees()

        End If
         


    End Sub

     

    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        MultiView1.ActiveViewIndex = 1

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        AddPayee()
    End Sub


    Sub AddPayee()
        Try
            Dim payeeGuid As String = Guid.NewGuid.ToString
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


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        GetPayees()
    End Sub
     
 
    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Try
            Literal1.Text = String.Empty
            Dim photo As String = UploadFile(fu1).ToString
            HyperLink1.NavigateUrl = photo.ToString
            HyperLink1.Text = fu1.FileName
            HyperLink2.Text = fu1.FileContent.Length.ToString 
            Me.Image1.ImageUrl = HyperLink1.NavigateUrl
            MultiView1.ActiveViewIndex = 1
        Catch ex As Exception
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> Not a valid format.")
            sb.Append(" </div>")
            Literal1.Text = sb.ToString
            MultiView1.ActiveViewIndex = 1
        End Try

    End Sub

    Sub GetPayees()

        Dim gp As New Cashier
        Dim ds As DataSet = gp.ReadPayee(txtSearch.Text, Office.Text)
        GvPayees.DataSource = ds.Tables(0)
        GvPayees.DataBind()


    End Sub 

    Protected Sub GvPayees_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GvPayees.PageIndex = e.NewPageIndex
        GetPayees()

    End Sub


    Protected Sub GvPayees_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GvPayees.SelectedIndexChanged
        Response.Redirect("ViewPayee.aspx?guid=" + GvPayees.SelectedValue.ToString)
    End Sub
End Class
