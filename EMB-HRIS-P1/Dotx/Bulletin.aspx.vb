
Imports System.Data

Partial Class Dotx_Bulletin
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
            SearchOffice()
            GetOffice()

        End If

    End Sub

    Sub LoadProfile()
        Try
            hfName.Value = HttpContext.Current.User.Identity.Name.ToString()
            hfGuid.Value = UserProfile.GetUserId(hfName.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub btnBulletin_Click(sender As Object, e As EventArgs) Handles btnBulletin.Click
        MultiView1.ActiveViewIndex = 1
    End Sub


    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        SearchOffice()
        MultiView1.ActiveViewIndex = 1
    End Sub

    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        SearchOffice()
        MultiView1.ActiveViewIndex = 1
    End Sub

    Sub SearchOffice()
        GVDocuments.DataSource = Dotx.SearchDocumentOffice(txtSearch.Text, hfOffice.Value)
        GVDocuments.DataBind()
    End Sub
    Sub GetOffice()
        Dim o As New Personnel
        Dim ds As DataSet = o.BindOffice
        lstOffice.DataTextField = "Description"
        lstOffice.DataValueField = "OfficeCode"
        lstOffice.DataSource = ds
        lstOffice.DataBind()
    End Sub

    Protected Sub GVDocuments_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Selectt" Then
            Response.Redirect("ViewDocument.aspx?id=" + e.CommandArgument.ToString)
        End If
    End Sub

    Protected Sub GVDocuments_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVDocuments.PageIndex = e.NewPageIndex
        SearchOffice()
    End Sub


    Protected Sub GVDocuments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDocuments.SelectedIndexChanged
        lblGuid.Text = GVDocuments.SelectedValue.ToString
        DotxNo.Text = GVDocuments.SelectedRow.Cells(1).Text
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        MultiView1.ActiveViewIndex = 1
    End Sub


End Class
