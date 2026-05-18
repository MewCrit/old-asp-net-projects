
Partial Class Dotx_Outgoing
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        ' On Page load
        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            Read()
        End If

    End Sub

    ' Loading Profile
    Sub LoadProfile()
        Try
            hfName.Value = HttpContext.Current.User.Identity.Name.ToString()
            hfGuid.Value = UserProfile.GetUserId(hfName.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)
        Catch ex As Exception
        End Try
    End Sub

    ' Application Access
    Sub ApplicationAccess()
        Try

            Dim a As New AppAccess
            hfRole.Value = a.Dotx '(0,1,2)
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, hfRole.Value)

            If hfRole.Value = 0 Then
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 1 Then

            End If
        Catch ex As Exception

        End Try

    End Sub


    ' Add New Outgoing Documents
    Protected Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    ' Return to Outgoing Documents List
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    ' Return to Outgoing Documents List
    Protected Sub btnBack1_Click(sender As Object, e As EventArgs) Handles btnBack1.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    ' Insert Outgoing Documents
    Sub Insert()

        Dim d As New Dotx
        d.Guid = Guid.NewGuid.ToString()
        d.TrackNumber = txtTrackNumber.Text
        d.Outgoing = txtOutgoing.Text
        d.DateRecieved = txtDateRecieved.Text
        d.Address = txtAddress.Text
        d.Subject = txtSubject.Text
        d.Office = txtOffice.Text
        d.Remarks = txtRemarks.Text
        d.FromOffice = hfOffice.Value
        d.CreatedBy = hfName.Value
        d.CreatedDate = Now

        Dim o As New Outgoing
        o.InsertOutgoing(d)

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)

    End Sub



    ' Insert New Outgoing Documents
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Insert()
        Read()
        MultiView1.ActiveViewIndex = 1
    End Sub


    ' Reading Outgoing Document
    Sub Read()

        Me.GVOutgoing.DataSource = Outgoing.ReadOutgoing(txtSearch.Text, hfOffice.Value)
        Me.GVOutgoing.DataBind()


    End Sub


    ' Select a Document
    Protected Sub GVOutgoing_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVOutgoing.SelectedIndexChanged
        MultiView1.ActiveViewIndex = 2
        OutgoingGuid.Value = GVOutgoing.SelectedValue.ToString
        txtTrackNumber1.Text = GVOutgoing.SelectedRow.Cells(1).Text
        txtOutgoing1.Text = GVOutgoing.SelectedRow.Cells(2).Text
        txtDateRecieved1.Text = GVOutgoing.SelectedRow.Cells(6).Text
        txtAddress1.Text = GVOutgoing.SelectedRow.Cells(3).Text
        txtSubject1.Text = GVOutgoing.SelectedRow.Cells(4).Text
        txtOffice1.Text = GVOutgoing.SelectedRow.Cells(5).Text
        txtRemarks1.Text = GVOutgoing.SelectedRow.Cells(7).Text

    End Sub


    ' Update
    Sub Update()

        Dim d As New Dotx
        d.Guid = OutgoingGuid.Value.ToString
        d.TrackNumber = txtTrackNumber1.Text
        d.Outgoing = txtOutgoing1.Text
        d.DateRecieved = txtDateRecieved1.Text
        d.Address = txtAddress1.Text
        d.Subject = txtSubject1.Text
        d.Office = txtOffice1.Text
        d.Remarks = txtRemarks1.Text
        d.UpdatedBy = hfName.Value
        d.UpdatedDate = Now

        Dim o As New Outgoing
        o.UpdateOutgoing(d)

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)

    End Sub


    ' Update Documents
    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Update()
        Read()
        MultiView1.ActiveViewIndex = 2
    End Sub

    ' Search Outgoing Documents
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Read()
    End Sub
    Protected Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        Read()
    End Sub



    ' Outgoing Paging
    Protected Sub GVOutgoing_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        GVOutgoing.PageIndex = e.NewPageIndex
        Read()

    End Sub


    ' Remove Outgoing Documents
    Protected Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click

        Outgoing.DeleteOutGoing(OutgoingGuid.Value)
        Read()
        MultiView1.ActiveViewIndex = 0
    End Sub




End Class
