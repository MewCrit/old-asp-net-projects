
Imports System.Data

Partial Class Personnel_Reports
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Accesibility()
            viewOffice()
        End If

        MultiView1.ActiveViewIndex = 0

    End Sub

    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString




    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())
        If AccessLevel.Value = 1 Then
        Else
            Response.Redirect("NotFound.aspx")
        End If
    End Sub

    Protected Sub btnReportSize_Click(sender As Object, e As EventArgs) Handles btnReportSize.Click
        MultiView1.ActiveViewIndex = 1
        lblReportType.Text = "Employee Outfit Sizes"


    End Sub


    Sub viewOffice()

        Dim o As New Personnel
        Dim ds As DataSet = o.BindOffice
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataSource = ds
        ddlOffice.DataBind()

    End Sub

    Sub GridPreview(ByVal dt As DataTable)
        GVPreview.DataSource = dt
        GVPreview.DataBind()
    End Sub


    Protected Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        MultiView1.ActiveViewIndex = 1
        If lblReportType.Text = "Employee Outfit Sizes" Then
            GridPreview(Reporting.RetrieveEmployeeSize(txtSearch.Text, ddlOffice.SelectedValue, RegionalOffice))
        End If
    End Sub







End Class
