
Partial Class Personnel_EmbPersonnels
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            'SearchEmployee()
        End If

    End Sub

    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        SearchEmployee()
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        SearchEmployee()
    End Sub




    Sub SearchEmployee()

        GridView1.DataSource = PDS.EmployeeView(txtSearch.Text)
        GridView1.DataBind()


    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged

        UserImage.ImageUrl = GridView1.SelectedRow.Cells(2).Text
        lblName.Text = GridView1.SelectedRow.Cells(3).Text
        lblPosition.Text = GridView1.SelectedRow.Cells(6).Text
        lblOffice.Text = GridView1.SelectedRow.Cells(4).Text
        lblAbout.Text = GridView1.SelectedRow.Cells(5).Text
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    End Sub



    Protected Sub GridView1_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        GridView1.PageIndex = e.NewPageIndex
        SearchEmployee()
    End Sub
End Class
