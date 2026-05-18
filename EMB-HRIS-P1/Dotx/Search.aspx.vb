
Imports System.Data

Partial Class Dotx_Search
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load



        lblCount.Visible = False
        If Not Page.IsPostBack Then
            LoadProfile()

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
    Sub SearchRouted()
        GVRouteDocument.DataSource = Dotx.SearchRoutedDocuments(txtSearch.Text.Trim, hfOffice.Value)
        GVRouteDocument.DataBind()

        lblCount.Visible = True
        lblCount.Text = "Search Result - <label style='color:red; font-weight:bold'>" + GVRouteDocument.Rows.Count.ToString + "</label>"
    End Sub
    Protected Sub GVRouteDocument_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim lblSubject As Label = CType(e.Row.FindControl("lblSubject"), Label)
            lblSubject.Text = Regex.Replace(lblSubject.Text, txtSearch.Text.Trim(), Function(m As Match) String.Format("<span style = 'background-color:#f1c40f; color:white; padding:2px'>{0}</span>", m.Value), RegexOptions.IgnoreCase)
        End If
    End Sub
    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

        If String.IsNullOrWhiteSpace(txtSearch.Text) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#e74c3c; ")
            lblMessages.Text = "<i Class='fa fa-close'></i> Please Type in the search box."
            lblMessages.ForeColor = System.Drawing.Color.Red
        ElseIf txtSearch.Text.Length < 5 Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            nothead.Attributes.Add("style", " background-color:#e74c3c; ")
            lblMessages.Text = "<i Class='fa fa-close'></i> Type atleast 5 Characters. Example Letters, Numbers or Special Characters *~/ "
            lblMessages.ForeColor = System.Drawing.Color.Red
        Else
            SearchRouted()
        End If

    End Sub

    Protected Sub GVRouteDocument_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVRouteDocument.SelectedIndexChanged
        Response.Redirect("Document.aspx?dotx=" + GVRouteDocument.SelectedValue.ToString)
    End Sub




End Class
