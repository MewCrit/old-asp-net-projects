Imports System.Data
 
Partial Class Cashier_CheckBooks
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
            LoadCheckBooks()
            BankAccount()

        End If

        MultiView1.ActiveViewIndex = 0

      


    End Sub


    Sub LoadCheckBooks()

        Dim lcb As New Cashier
        Dim ds As DataSet = lcb.SeaechFromCheckBooks(Office.Text.Trim)
        gvCheckBooks.DataSource = ds.Tables(0)
        gvCheckBooks.DataBind()

    End Sub


    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        MultiView1.ActiveViewIndex = 1
        Literal1.Text = String.Empty
    End Sub

    Protected Sub btnGoback_Click(sender As Object, e As EventArgs) Handles btnGoback.Click
        MultiView1.ActiveViewIndex = 0
        Literal1.Text = String.Empty
    End Sub


    Sub BankAccount()
         
            Dim ba As New Cashier
            Dim ds As DataSet = ba.AccountBooks(Office.Text.Trim)
            ddlAccount.DataTextField = "AccountName"
        ddlAccount.DataValueField = "AccountName"
            ddlAccount.DataSource = ds.Tables(0)
            ddlAccount.DataBind()

    End Sub
     

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
         Try


            If CType(Trim(txtSerialStart.Text), Integer) > CType(Trim(txtSerialEnd.Text), Integer) Then

                Throw New Exception("Starting Serial No should be less than or equal to ending no.")

            End If
             
            Dim getID As String = Guid.NewGuid.ToString

            ' Check Book

            Dim sv As New Cashier
            sv.GUID = getID.ToString 
            sv.AccountName = ddlAccount.SelectedItem.Text
            sv.SerialNoStart = txtSerialStart.Text
            sv.SerialNoEnd = txtSerialEnd.Text
            sv.FaceValue = txtFund.Text
            sv.DateReceived = txtDateReceived.Text
            sv.UpdatedBy = Name.Text
            sv.UpdatedDate = Now
            sv.CreatedBy = Name.Text
            sv.CreatedDate = Now
            sv.Office = Office.Text

            sv.InsertCheckBooks(sv)


            ' Check registry 
            Dim sr As New Cashier

            For i As Integer = CType(txtSerialStart.Text, Integer) To CType(txtSerialEnd.Text, Integer)

                sr.GUID = Guid.NewGuid.ToString
                sr.AccountName = ddlAccount.SelectedItem.Text
                sr.CheckbookGUID = getID.ToString

                sr.SerialNo = i.ToString.PadLeft(Len(Me.txtSerialEnd.Text.ToString), "0")

                sr.Status = "Available"
                sr.FundSource = lblAccountCode.Text
                sr.UpdatedBy = Name.Text
                sr.UpdatedDate = Now
                sr.CreatedBy = Name.Text
                sr.CreatedDate = Now
                sr.TransactionDate = txtDateReceived.Text
                sr.InsertCashRegistry(sr)

            Next

            LoadCheckBooks()
            MultiView1.ActiveViewIndex = 1
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved a new CkeckBook.")
            sb.Append("</div>")

            Literal1.Text = sb.ToString

        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-exclamation-circle'></i> " + ex.Message.ToString + "")
            sb.Append("</div>")

            Literal1.Text = sb.ToString
        End Try

    End Sub

     
    Protected Sub gvCheckBooks_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvCheckBooks.SelectedIndexChanged
        Response.Redirect("ViewCheckBooks.aspx?guid=" + gvCheckBooks.SelectedValue.ToString)
    End Sub

    Protected Sub ddlAccount_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAccount.SelectedIndexChanged

        lblAccountCode.Text = Cashier.AccountFundSource(ddlAccount.SelectedItem.Text)

        MultiView1.ActiveViewIndex = 1
    End Sub


End Class
