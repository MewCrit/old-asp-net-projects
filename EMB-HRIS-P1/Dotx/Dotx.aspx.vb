Imports System.Data
Imports System.IO
Imports System.Web.Services


Partial Class Dotx_Route
    Inherits System.Web.UI.Page

    <WebMethod(EnableSession:=True)>
    Public Shared Function GetCapturedImage() As String
        Dim url As String = HttpContext.Current.Session("CapturedImage").ToString()
        HttpContext.Current.Session("CapturedImage") = Nothing
        Return url
    End Function

    Sub CaptureImage()

        If Request.InputStream.Length > 0 Then
            Using reader As New StreamReader(Request.InputStream)
                Dim hexString As String = Server.UrlEncode(reader.ReadToEnd())
                Dim Guidx As String = Guid.NewGuid.ToString
                Dim Path As String = String.Format("~/Dotx/Documents/{0}.png", Guidx)
                File.WriteAllBytes(Server.MapPath(Path), Dotx.Hexes(hexString))
                Session("CapturedImage") = ResolveUrl(Path)
            End Using
        End If

    End Sub

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            CaptureImage()
            LoadProfile()
            ApplicationAccess()
            GetOffice()

            GVDocumentViewState()
            GVFile()

            panel.Attributes.Add("class", "hidden")
            ' Dec 12, 2017
            ' hiddenUsers.Attributes.Add("class", "hidden")


            ' Associated Viewstate
            OfficePersonnel()


            Dim dt1 As New DataTable()
            dt1.Columns.AddRange(New DataColumn(1) {New DataColumn("TrackNumber"), New DataColumn("Subject")})
            ViewState("GVAssociated") = dt1
            GVAssociatedView()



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

    Protected Sub GVAssociatedView()
        GVAssociated.DataSource = DirectCast(ViewState("GVAssociated"), DataTable)
        GVAssociated.DataBind()
    End Sub

    Sub GVFile()
        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(3) {New DataColumn("Guid"), New DataColumn("FileName"), New DataColumn("FileSize"), New DataColumn("FilePath")})
        ViewState("GridView1") = dt
        Me.GVDocumentsView()
    End Sub

    Sub GVDocumentsView()
        GridView1.DataSource = DirectCast(ViewState("GridView1"), DataTable)
        GridView1.DataBind()
    End Sub

    Sub GVDocumentViewState()
        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(2) {New DataColumn("Guid"), New DataColumn("TrackNumber"), New DataColumn("Subject")})
        ViewState("GVDocument") = dt
        GVDocumentSource()
    End Sub

    Sub GVDocumentSource()
        GVDocument.DataSource = DirectCast(ViewState("GVDocument"), DataTable)
        GVDocument.DataBind()
    End Sub

    Protected Sub Search_TextChanged(sender As Object, e As EventArgs) Handles Search.TextChanged
        SearchFunction()
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        SearchFunction()
    End Sub

    Sub SearchFunction()

        Try
            If Search.Text.Length < 5 Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
                nothead.Attributes.Add("style", "background-color:#e74c3c")
                lblMessages.Text = "<i class='fa fa-close'></i> Please type atleast 5 characters.."
                lblMessages.ForeColor = Drawing.Color.Red

            ElseIf String.IsNullOrWhiteSpace(Search.Text) Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
                nothead.Attributes.Add("style", "background-color:#e74c3c")
                lblMessages.Text = "<i class='fa fa-close'></i> Please search for a Document Tracking Number."
                lblMessages.ForeColor = Drawing.Color.Red

            Else

                ' Dec 25, 2017
                If Dotx.RetrieveAcknowldge(Trim(Search.Text)) = "Pending" Then

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
                    nothead.Attributes.Add("style", "background-color:#e74c3c")
                    lblMessages.Text = "<i class='fa fa-close'></i> Before routing this document <label style='font-weight:bold; color:green'>" + Search.Text + "</label> please acknowledge it first <a href='Acknowledgement.aspx'>Click here to Acknowledge</a>."
                    lblMessages.ForeColor = Drawing.Color.Red

                Else

                    Dim sbj As String = Dotx.GetDotxSubject(Trim(Search.Text))
                    Dim guids As String = Dotx.GetDotxGuid(Trim(Search.Text))
                    '  Dim office As String = Dotx.RetrieveOffice(Trim(Search.Text))
                    Dim dt As DataTable = DirectCast(ViewState("GVDocument"), DataTable)
                    dt.Rows.Add(guids.ToString, Search.Text, sbj.ToString)
                    ViewState("GVDocument") = dt
                    GVDocumentSource()
                    panel.Attributes.Add("class", " ")

                End If

            End If
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.Text = "<i class='fa fa-close'></i> Before routing this document <label style='font-weight:bold; color:green'>" + Search.Text + "</label> please acknowledge it first <a href='Acknowledgement.aspx'>Click here to Acknowledge</a>."
            lblMessages.ForeColor = Drawing.Color.Red
        End Try

    End Sub

    Protected Sub GVDocument_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GVDocument"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GVDocument") = dt
        GVDocumentSource()
    End Sub

    Protected Sub btnphoto_Click(sender As Object, e As EventArgs) Handles btnphoto.Click
        lblDirectory.Text = String.Empty
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
    End Sub

    Protected Sub Action_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Action.SelectedIndexChanged

        'If String.IsNullOrEmpty(RRemarks.Text) Then
        '    RRemarks.Text = Action.SelectedItem.Text
        'Else
        '    RRemarks.Text += " / " + Action.SelectedItem.Text
        'End If

    End Sub

    Sub GetOffice()
        Office.DataSource = Dotx.GetOffice
        Office.DataTextField = "Description"
        Office.DataValueField = "OfficeCode"
        Office.DataBind()
    End Sub

    Private Function UploadFile(ByVal fu As FileUpload) As String
        Try
            If String.IsNullOrEmpty(fu.FileName) Or Dotx.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

            Else
                System.Threading.Thread.Sleep(1000)
                Dim r As System.IO.BinaryReader = New System.IO.BinaryReader(fu.PostedFile.InputStream)
                Dim fileclass As String = String.Empty
                Dim Buffer As New Byte
                Buffer = r.ReadByte()
                fileclass = Buffer.ToString

                Buffer = r.ReadByte()
                fileclass += Buffer.ToString

                If fileclass <> "3780" Then
                    Throw New Exception("The attachment should be in pdf with file size not larger than 5MB.")
                End If

                Dim sGUID As String = Guid.NewGuid.ToString
                Dim sGUIDPath As String = "~/Dotx/Documents/" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs(MapPath(sGUIDPath.ToString))

                Return sGUIDPath.ToString
            End If

        Catch ex As Exception

        End Try

    End Function


    Protected Sub btnSaves_Click(sender As Object, e As EventArgs) Handles btnSaves.Click

        Dim imgPath As String = lblDirectory.Text

        Dim dt As DataTable = DirectCast(ViewState("GridView1"), DataTable)
        dt.Rows.Add(Guid.NewGuid.ToString, Now.ToString("MM-dd-yyyy HH:mm-ss tt"), "00", "~" + imgPath.ToString)
        ViewState("GridView1") = dt
        GVDocumentsView()

    End Sub

    Protected Sub btnSaveFile_Click(sender As Object, e As EventArgs) Handles btnSaveFile.Click

        If String.IsNullOrEmpty(lblFileName.Text) Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> No File has been uploaded!"
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
        Else
            Dim dt As DataTable = DirectCast(ViewState("GridView1"), DataTable)
            dt.Rows.Add(Guid.NewGuid.ToString, lblFileName.Text, lblFileSize.Text, lblFilePath.Text)
            ViewState("GridView1") = dt
            GVDocumentsView()
            lblFilePath.Text = String.Empty
            lblFileName.Text = String.Empty
            lblFileSize.Text = String.Empty

        End If


    End Sub


    Protected Sub GridView1_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GridView1"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GridView1") = dt
        GVDocumentsView()
    End Sub



    Protected Sub btnFileUpload_Click(sender As Object, e As EventArgs) Handles btnFileUpload.Click
        Try
            Dim fp As String = UploadFile(FileUpload1).ToString
            lblFilePath.Text = fp.ToString
            lblFileName.Text = FileUpload1.FileName.ToString
            lblFileSize.Text = FileUpload1.FileContent.Length / 100
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.Text = "File type isn't PDF. Please upload a PDF file with a size under 5MB."
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

    End Sub

    ' Dec 25, 2017
    Sub OfficePersonnel()

        Me.AccountablePerson.DataSource = Personnel.GetUserOffice(hfOffice.Value)
        Me.AccountablePerson.DataTextField = "UserName"
        Me.AccountablePerson.DataValueField = "UserName"
        Me.AccountablePerson.DataBind()

    End Sub


    Protected Sub btnReRoute_Click(sender As Object, e As EventArgs) Handles btnReRoute.Click

        Try
            For Each row As GridViewRow In GVDocument.Rows
                Dim guids As String = Guid.NewGuid.ToString


                Dim r As New Dotx
                r.Guid = guids.ToString
                r.TrackNumber = ""
                r.RoutingGuid = row.Cells(0).Text
                r.ForwardTo = Office.SelectedItem.Text
                r.Office = Office.SelectedValue.ToString
                r.FromOffice = hfOffice.Value
                r.Remarks = Me.RRemarks.Text
                r.RoutedBy = hfName.Value
                r.RoutedDate = Now


                ' Dec 25, 2017 - Added Auto Acknowledged By
                If Me.SelfAcknowledge.Text = "AutoAcknowledge" Then
                    r.AcknowledgeBy = AccountablePerson.SelectedValue.ToString
                    r.AcknowledgeDate = Now
                Else
                    r.AcknowledgeBy = "Pending"
                    r.AcknowledgeDate = DBNull.Value.ToString
                End If

                r.Forwardings(r)

                For Each rows As GridViewRow In GridView1.Rows

                    Dim f As New Dotx
                    f.RouteGuid = guids.ToString
                    f.FileName = rows.Cells(0).Text
                    f.FileType = "pdf"
                    f.FileSize = rows.Cells(1).Text
                    f.FilePath = rows.Cells(2).Text
                    f.RoutedDate = Now
                    f.RoutedBy = hfName.Value
                    f.InsertFiles(f)

                Next

                For Each row1 As GridViewRow In GVAssociated.Rows
                    Dim f As New Dotx
                    f.RouteGuid = guids.ToString
                    f.TrackNumber = row1.Cells(0).Text
                    f.InsertAssociatedDox(f)
                Next

                hiddenGuids.Value = guids.ToString
                MultiView1.ActiveViewIndex = 1

                GVDocs.DataSource = Dotx.DisplayControlSuccess(hiddenGuids.Value.ToString)
                GVDocs.DataBind()
            Next



            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            'nothead.Attributes.Add("style", "background-color:#2ecc71")
            'lblMessages.Text = "Successfully Route the Document."
            'lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try

    End Sub



    Protected Sub GVDocs_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVDocs.SelectedIndexChanged
        Response.Redirect("SelectPrint.aspx?dotx=" + GVDocs.SelectedValue.ToString)
    End Sub



    Protected Sub btnAddTrackNo_Click(sender As Object, e As EventArgs) Handles btnAddTrackNo.Click

        Try
            Dim sbj As String = Dotx.GetDotxSubject(txtTrackNo.Text.Trim)
            Dim dt As DataTable = TryCast(ViewState("GVAssociated"), DataTable)
            dt.Rows.Add(txtTrackNo.Text, sbj.ToString)
            ViewState("GVAssociated") = dt
            GVAssociatedView()

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.Text = "Dotx Tracking No. doesn't exist."
            lblMessages.ForeColor = System.Drawing.Color.Red

        End Try
    End Sub

    Protected Sub GVAssociated_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GVAssociated"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GVAssociated") = dt
        GVAssociatedView()

    End Sub


    Protected Sub GVDocs_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Document" Then
            Response.Redirect("Document.aspx?dotx=" + e.CommandArgument.ToString)
        End If
    End Sub




End Class
