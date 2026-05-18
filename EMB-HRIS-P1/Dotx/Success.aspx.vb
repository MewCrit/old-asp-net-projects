Imports System.Data


Partial Class Dotx_Success
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        If String.IsNullOrEmpty(Request.QueryString("id")) Then
            Response.Redirect("NotFound.aspx")
        End If

        If Not Page.IsPostBack Then

            GVDocs.DataSource = Dotx.DisplayDocumentsSuccess(Trim(Request.QueryString("id").ToString))
            GVDocs.DataBind()
        End If


    End Sub



    Protected Sub GVDocs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDocs.SelectedIndexChanged
        Response.Redirect("SelectPrint.aspx?dotx=" + GVDocs.SelectedValue.ToString)
    End Sub



    Protected Sub GVDocs_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Document" Then

            Response.Redirect("Document.aspx?dotx=" + e.CommandArgument.ToString)

        End If

    End Sub
End Class
