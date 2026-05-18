
Imports System.IO
Imports System.Web.Services

Partial Class Dotx_Document
    Inherits System.Web.UI.Page



    <WebMethod(EnableSession:=True)>
    Public Shared Function GetCapturedImage() As String
        Dim url As String = HttpContext.Current.Session("CapturedImage").ToString()
        HttpContext.Current.Session("CapturedImage") = Nothing
        Return url
    End Function

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then

            CaptureImage()
            LoadProfile()
            GetCourier()
            GetDocument()
            DocumentInfo()
            routingHistory()
        End If

        Page.Header.Title = DocumentNo.Text

        If DocumentNo.Text = "Label" Then
            Response.Redirect("NotFound.aspx")
        End If

        hlPrinting.NavigateUrl = "~/Dotx/AcknowledgementPrint.aspx?dotx=" + Request.QueryString("dotx").ToString

    End Sub


    Sub CaptureImage()

        If Request.InputStream.Length > 0 Then

            Using reader As New StreamReader(Request.InputStream)

                Dim hexString As String = Server.UrlEncode(reader.ReadToEnd())
                Dim Guidx As String = Guid.NewGuid.ToString
                Dim Path As String = String.Format("~/Dotx/Documents/{0}.png", Guidx)

                lblDirectory.Text = Path
                imgCapture.ImageUrl = Path

                File.WriteAllBytes(Server.MapPath(Path), Dotx.Hexes(hexString))
                Session("CapturedImage") = ResolveUrl(Path)

            End Using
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



    Protected Sub btnSaves_Click(sender As Object, e As EventArgs) Handles btnSaves.Click

        Try
            Dim f As New Dotx
            f.RouteGuid = lblRouteGuid.Text
            f.FileName = Now.ToString("MM-dd-yyyy HH:mm-ss tt").ToString
            f.FileType = "png"
            f.FileSize = "00"
            f.FilePath = lblDirectory.Text
            f.RoutedDate = Now
            f.RoutedBy = hfName.Value
            f.InsertFiles(f)
            routingHistory()


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "myModals2();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Snap Shot Successfully Saved."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "myModals2();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try



    End Sub


    Protected Sub btnSaveFile_Click(sender As Object, e As EventArgs) Handles btnSaveFile.Click
        Try
            Dim f As New Dotx
            f.RouteGuid = lblRouteGuid.Text
            f.FileName = lblFileName.Text
            f.FileType = "pdf"
            f.FileSize = lblFileSize.Text
            f.FilePath = lblFilePath.Text
            f.RoutedDate = Now
            f.RoutedBy = hfName.Value
            f.InsertFiles(f)
            routingHistory()

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "myModals2();", True)
            lblMessages.Text = "<i Class='fa fa-check'></i> Uploaded Document Successfully Saved."
            nothead.Attributes.Add("style", "background-color:#2ecc71")
            lblMessages.ForeColor = System.Drawing.Color.Green

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "myModals2();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try


    End Sub


    Protected Sub btnFileUpload_Click(sender As Object, e As EventArgs) Handles btnFileUpload.Click
        Try
            Dim fp As String = UploadFile(FileUpload1).ToString

            lblFilePath.Text = fp.ToString
            lblFileName.Text = FileUpload1.FileName.ToString
            lblFileSize.Text = FileUpload1.FileContent.Length / 100
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            MultiView1.ActiveViewIndex = 2
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.Text = "File type isn't PDF. Please upload a PDF file with a size under 5MB."
            lblMessages.ForeColor = System.Drawing.Color.Red
        End Try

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

    Sub DocumentInfo()

        Try

            Dim name As String = hfName.Value


            Dim d As New Dotx
            d = Dotx.ReadDocumentInformation(Request.QueryString("dotx").ToString)

            If String.Compare(d.RoutedBy, name) = False Then
                btnEdit.Visible = True
                hlPrinting.Visible = True
            Else
                btnEdit.Visible = False
                hlPrinting.Visible = False
            End If

            Me.Guids.Text = d.Guid.ToString
            Me.DocumentNo.Text = d.TrackNumber.ToString
            Me.Subject.Text = d.Subject.ToString + "<label style='color:#3498db; font-weight:bold;'> - from " + d.Sender.ToString + " - " + d.Office.ToString + "</label> -- <label style='color:#2ecc71; font-weight:bold;'> Recieved on: &nbsp;" + d.DateRecieved.ToString("MMM dd, yyyy") + "</label> <br/>   Latest Action: " + Dotx.LatestRemark(Request.QueryString("dotx").ToString) + " "
            Me.DocumentDate.Text = "<i class='fa fa-calendar'></i> Document Date:&nbsp; <b><label style='color:#3498db'>" + d.DocumentDate.ToString("MMM dd, yyyy") + "</label></b>"
            Me.lblGenerated.Text = "Generate: Routed by " + d.RoutedBy + " in the office of " + d.Office + " on " + d.RoutedDate.ToString("MMMM dd, yyyy - hh:mm tt") + "."
            Me.lblType.Text = "Document: " + d.DocumentType + "/ " + d.Courier

            Me.txtDocumentDates.Text = d.DocumentDate
            Me.txtSubjects.Text = d.Subject.ToString
            Me.txtRemarks.Text = d.Remarks.ToString
            txtDateRecieved.Text = d.DateRecieved.ToString.Replace(" 12:00:00 AM", "")
            txtAddress.Text = d.Address.ToString

            ddlCourier.SelectedValue = d.Courier
            ddlDocumentType.SelectedValue = d.DocumentType


            If String.IsNullOrEmpty(d.SpecialNumber) Then
                Application.Text = String.Empty
            Else
                Application.Text = "App No.: " + d.SpecialNumber.ToString

            End If

        Catch ex As Exception

        End Try

    End Sub


    Sub routingHistory()

        Try
            GVRoute.DataSource = Dotx.RoutingHistory(Guids.Text)
            GVRoute.DataBind()
        Catch ex As Exception

        End Try

    End Sub


    Protected Sub GVRoute_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVRoute.SelectedIndexChanged

        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        MultiView1.ActiveViewIndex = 0
        GVAttachments.DataSource = Dotx.RetireveFiles(GVRoute.SelectedValue.ToString)
        GVAttachments.DataBind()

        lblName.Text = GVRoute.SelectedRow.Cells(3).Text


        If CBool(String.Compare(lblName.Text, hfName.Value)) = True Then

            btnPhoto.Visible = False
            btnUpload.Visible = False

        Else

            btnPhoto.Visible = True
            btnUpload.Visible = True

        End If

        lblRouteGuid.Text = GVRoute.SelectedValue.ToString
    End Sub



    Protected Sub btnPhoto_Click(sender As Object, e As EventArgs) Handles btnPhoto.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        MultiView1.ActiveViewIndex = 1
    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
        MultiView1.ActiveViewIndex = 2
    End Sub

    Protected Sub GVRoute_RowDataBound(sender As Object, e As GridViewRowEventArgs)
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim btnAttachments As LinkButton = CType(e.Row.FindControl("btnAttachments"), LinkButton)
            btnAttachments.ToolTip = "No. Attachments (" + e.Row.Cells(5).Text + ")"

            Dim btnOffice As LinkButton = CType(e.Row.FindControl("btnOffice"), LinkButton)

            If String.Compare(e.Row.Cells(3).Text, hfName.Value) = False Then
                btnOffice.ForeColor = Drawing.Color.Blue
                btnOffice.Enabled = True
                btnOffice.ToolTip = "Click to Edit"
            Else
                btnOffice.ForeColor = Drawing.Color.Black
                btnOffice.Enabled = False
            End If
        End If
    End Sub


    Protected Sub GVRoute_RowCommand(sender As Object, e As GridViewCommandEventArgs)


        If e.CommandName = "Print" Then
            Response.Redirect("SelectPrint.aspx?dotx=" + e.CommandArgument.ToString)

        ElseIf e.CommandName = "Associate" Then

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2() Then;", True)
            Me.GVAssociate.DataSource = Dotx.ReadAssociated(e.CommandArgument.ToString)
            Me.GVAssociate.DataBind()

        ElseIf e.CommandName = "Office" Then
            GetOffice()
            Dim d As New Dotx
            d = Dotx.SelectRoute(e.CommandArgument.ToString)
            lblID.Text = e.CommandArgument.ToString
            If String.Compare(d.RoutedBy, hfName.Value) = False Then

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal3();", True)
                ddlOffice.SelectedValue = d.Office.ToString
                txtActionNeeded.Text = d.Remarks.ToString

            Else
                ' Do Nothing
            End If
        End If


    End Sub

    Sub GetOffice()

        ddlOffice.DataSource = Dotx.GetOffice()
        ddlOffice.DataTextField = "Description"
        ddlOffice.DataValueField = "OfficeCode"
        ddlOffice.DataBind()

    End Sub

    Protected Sub btnSavesDocument_Click(sender As Object, e As EventArgs) Handles btnSavesDocument.Click

        Dim d As New Dotx
        d.Guid = Request.QueryString("dotx").ToString
        d.DocumentType = ddlDocumentType.SelectedValue.ToString
        d.Courier = ddlCourier.SelectedValue.ToString
        d.DocumentDate = txtDocumentDates.Text
        d.DateRecieved = txtDateRecieved.Text
        d.Address = txtAddress.Text
        d.Subject = txtSubjects.Text
        d.Remarks = txtRemarks.Text
        d.UpdatedBy = hfName.Value
        d.UpdatedDate = Now
        d.EditRouting(d)
        DocumentInfo()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
        lblMessages.Text = "Successfully Saved!"
        lblMessages.ForeColor = Drawing.Color.Green
        nothead.Attributes.Add("class", "modal-header bg-green")

    End Sub


    Protected Sub btnEditRoute_Click(sender As Object, e As EventArgs) Handles btnEditRoute.Click

        Dotx.EditRoute(lblID.Text, ddlOffice.SelectedValue.ToString, txtActionNeeded.Text)
        routingHistory()
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)
        lblMessages.Text = "Successfully Saved!"
        lblMessages.ForeColor = Drawing.Color.Green
        nothead.Attributes.Add("class", "modal-header bg-green")

    End Sub


    Sub GetCourier()
        Me.ddlCourier.DataSource = Dotx.BindCourier()
        Me.ddlCourier.DataTextField = "Courier"
        Me.ddlCourier.DataValueField = "Courier"
        Me.ddlCourier.DataBind()
    End Sub


    Sub GetDocument()

        Me.ddlDocumentType.DataSource = Dotx.BindDocumentType
        Me.ddlDocumentType.DataTextField = "DocumentType"
        Me.ddlDocumentType.DataValueField = "DocumentType"
        Me.ddlDocumentType.DataBind()

    End Sub

End Class
