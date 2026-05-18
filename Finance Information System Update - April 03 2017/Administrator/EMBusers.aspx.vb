Imports System.Data

Partial Class Administrator_EMBusers
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadOffices()
        End If

        LoadEmployee()
    End Sub


    Sub LoadOffices()

        Dim lo As New Obligation
        Dim ds As DataSet = lo.ViewDDlOffice()

        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "Code"
        ddlOffice.DataSource = ds.Tables(0)
        ddlOffice.DataBind()

        ddlOffice1.DataTextField = "Description"
        ddlOffice1.DataValueField = "Code"
        ddlOffice1.DataSource = ds.Tables(0)
        ddlOffice1.DataBind()

        ddlOfficez.DataTextField = "Code"
        ddlOfficez.DataSource = ds.Tables(0)
        ddlOfficez.DataBind()

    End Sub


    Sub LoadEmployee()

        Dim lo As New SeperateLogin
        Dim ds As DataSet = lo.DisplayAllOrdinaryUser(txtSearch.Text.Trim, "")
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim id As String = "EMB-" + txtID.Text
        Dim password As String = "12345"
        Dim nullValue As String = "None" 
        SeperateLogin.InsertOrdinaryUser(Trim(id.ToString), password, nullValue, nullValue, txtName.Text, ddlOffice.SelectedValue, ddlprevilege.SelectedItem.Text)

        txtName.Text = String.Empty
        txtID.Text = String.Empty
        LoadEmployee()

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Saved a new CkeckBook.")
        sb.Append("</div>")

        Literal1.Text = sb.ToString
    End Sub


    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GridView1.PageIndex = e.NewPageIndex
        LoadEmployee()
    End Sub

    

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

        lblid.Text = GridView1.SelectedValue.ToString
        txtID1.Text = GridView1.SelectedRow.Cells(1).Text.Replace("EMB-", "")
        txtName1.Text = GridView1.SelectedRow.Cells(2).Text
        ddlOffice1.SelectedValue = GridView1.SelectedRow.Cells(5).Text.Trim
        ddlPrevilege1.SelectedItem.Text = GridView1.SelectedRow.Cells(6).Text.Trim

        mp2.Show()
    End Sub



    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click


        Dim del As New SeperateLogin
        del.DeleteOrdinaryUser(lblid.Text)
        LoadEmployee()
        mp2.Hide()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Removed.")
        sb.Append("</div>")

        Literal1.Text = sb.ToString

    End Sub

    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        Dim id As String = "EMB-" + txtID1.Text
        Dim password As String = "12345"
        Dim nullValue As String = "None"
        SeperateLogin.EditOrdinaryUser(CType(lblid.Text, Integer), Trim(id.ToString), txtName1.Text, ddlOffice1.SelectedValue, ddlPrevilege1.SelectedItem.Text)
        LoadEmployee()

        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Editted.")
        sb.Append("</div>")

        Literal1.Text = sb.ToString
    End Sub
End Class
