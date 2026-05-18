
Partial Class Admin_LogChange
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            ReadApplication()
            ReadChanges()
        End If

    End Sub




    Sub ReadApplication()

        ddlApplications.DataSource = ChangeLogs.ReadApplication
        ddlApplications.DataTextField = "Application"
        ddlApplications.DataBind()

    End Sub


    Sub ReadChanges()

        Repeater1.DataSource = ChangeLogs.ReadChanges
        Repeater1.DataBind()

    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click


        Dim UserName As String = HttpContext.Current.User.Identity.Name.ToString
        ChangeLogs.InsertChanges(txtVersion.Text, ddlApplications.SelectedItem.Text, txtChanges.Text, Convert.ToDateTime(txtDateChange.Text), UserName, Now)
        ReadChanges()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        lblModalMessage.Text = "Successfully Saved!"

    End Sub

    Protected Sub btnRemove_Command(sender As Object, e As CommandEventArgs)

        If e.CommandName = "Remove" Then

            ChangeLogs.DeleteChanges(Convert.ToInt16(e.CommandArgument))
            ReadChanges()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.Text = "Successfully Removed from the database!"

        End If
    End Sub



    Protected Sub Repeater1_ItemDataBound(sender As Object, e As RepeaterItemEventArgs)

        If e.Item.ItemType = ListItemType.Item Then

            Dim lblDateChanged As Label = CType(e.Item.FindControl("lblDateChanged"), Label)
            Dim dateChange As String = lblDateChanged.Text.Replace(" 12:00:00 AM", "")
            lblDateChanged.Text = "Date: " + dateChange.ToString
        ElseIf e.Item.ItemType = ListItemType.AlternatingItem Then

            Dim lblDateChanged As Label = CType(e.Item.FindControl("lblDateChanged"), Label)
            Dim dateChange As String = lblDateChanged.Text.Replace(" 12:00:00 AM", "")
            lblDateChanged.Text = "Date: " + dateChange.ToString

        End If

    End Sub



End Class
