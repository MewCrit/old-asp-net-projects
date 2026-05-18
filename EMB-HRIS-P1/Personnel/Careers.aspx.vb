Imports System.Data

Partial Class Personnel_Careers
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            ApplicationAccess()
            ViewRegionalOffice()
            ReadOffice()
        End If

    End Sub

    '<!------------- User Variables ---------------------> 
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    '<!------------- Application Access ---------------------> 
    Sub ApplicationAccess()

        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())

        If AccessLevel.Value = 1 Then
        ElseIf AccessLevel.Value = 0 Then
            Response.Redirect("NotFound.aspx")

        End If

    End Sub

    '<!------------- Bind Regional Office ---------------------> 
    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        ddlRegionalOffice.SelectedValue = RegionalOffice

        If RegionalOffice = "CO" Then
            ddlRegionalOffice.Visible = True
        Else
            ddlRegionalOffice.Visible = False
        End If

    End Sub


    '<!------------- View from Office ---------------------> 
    Sub ReadOffice()

        Dim c As New Careers
        RptOffice.DataSource = c.ReadOffice(txtSearch.Text)
        RptOffice.DataBind()

    End Sub
    '<!------------- Search from Office ---------------------> 
    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        ReadOffice()
    End Sub

    '<!------------- Repeater Access Gridview --------------------->  
    Protected Sub RptOffice_ItemDataBound(sender As Object, e As RepeaterItemEventArgs)

        If e.Item.ItemType = ListItemType.Item Then

            Dim lblOffice As Label = CType(e.Item.FindControl("lblOffice"), Label)
            Dim GVPositions As GridView = CType(e.Item.FindControl("GVPositions"), GridView)
            Dim GVOtherJobs As GridView = CType(e.Item.FindControl("GVOtherJobs"), GridView)

            Dim c As New Careers
            GVPositions.DataSource = c.ReadPositions(lblOffice.Text)
            GVPositions.DataBind()

            GVOtherJobs.DataSource = c.ReadOtherJobs(lblOffice.Text)
            GVOtherJobs.DataBind()

        ElseIf e.Item.ItemType = ListItemType.AlternatingItem Then


            Dim lblOffice As Label = CType(e.Item.FindControl("lblOffice"), Label)
            Dim GVPositions As GridView = CType(e.Item.FindControl("GVPositions"), GridView)
            Dim GVOtherJobs As GridView = CType(e.Item.FindControl("GVOtherJobs"), GridView)

            Dim c As New Careers
            GVPositions.DataSource = c.ReadPositions(lblOffice.Text)
            GVPositions.DataBind()

            GVOtherJobs.DataSource = c.ReadOtherJobs(lblOffice.Text)
            GVOtherJobs.DataBind()

        End If

    End Sub


    '<!------------- Occupied Badge --------------------->  
    Protected Sub GVPositions_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim occ As String = e.Row.Cells(4).Text
            If occ = "True" Then
                e.Row.Cells(4).Text = "<span class='badge bg-green'>YES</span>"
            Else
                e.Row.Cells(4).Text = "<span class='badge bg-red'>NO</span>"
            End If
        End If
    End Sub


    '<!------------- Select Plantilla --------------------->  
    Protected Sub GVPositions_SelectedIndexChanging(sender As Object, e As GridViewSelectEventArgs)


    End Sub


    '<!------------- Job type Badge --------------------->  
    Protected Sub GVOtherJobs_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim types As String = e.Row.Cells(1).Text
            If types = "Contract" Then
                e.Row.Cells(1).Text = "<span class='badge bg-green'>Contractual</span>"
            Else
                e.Row.Cells(1).Text = "<span class='badge bg-red'>Consultant</span>"
            End If
        End If

    End Sub


    '<!------------- Job type Badge --------------------->  
    Protected Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        Response.Redirect("NewPositions.aspx")
    End Sub



End Class
