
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
            DocumentInfo()
            routingHistory()
        End If

        If DocumentNo.Text = "Label" Then
            Response.Redirect("NotFound.aspx")
        End If


        lblFileFolder.Text = FileServers.FolderPath.ToString()

    End Sub


    Sub CaptureImage()

        If Request.InputStream.Length > 0 Then

            Using reader As New StreamReader(Request.InputStream)

                Dim hexString As String = Server.UrlEncode(reader.ReadToEnd())
                Dim Guidx As String = Guid.NewGuid.ToString
                Dim Path As String = String.Format("~/Dotx/Documents/{0}.png", Guidx)

                lblDirectory.Text = Path
                Dim rpPath As String = Path.Replace("C:\Dotx_Document\", "")
                imgCapture.ImageUrl = "http://119.92.161.10/8896-Dotx-Management/" + Guidx + ".png"

                File.WriteAllBytes((Path), Dotx.Hexes(hexString))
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
                Dim sGUIDPath As String = "C:\Dotx_Document\" + Guid.NewGuid.ToString + "-" + fu.FileName
                fu.SaveAs((sGUIDPath.ToString))

                Return sGUIDPath.ToString
            End If

        Catch ex As Exception

        End Try

    End Function

    Sub DocumentInfo()

        Try
            Dim d As New Dotx
            d = Dotx.ReadDocumentInformation(Request.QueryString("dotx").ToString)
            Me.Guids.Text = d.Guid.ToString
            Me.DocumentNo.Text = d.TrackNumber.ToString
            Me.Subject.Text = d.Subject.ToString + "<label style='color:#3498db; font-weight:bold;'> - from " + d.Sender.ToString + " - " + d.Office.ToString + "</label> -- <label style='color:#2ecc71; font-weight:bold;'> Recieved on: &nbsp;" + d.DateRecieved.ToString("MMM dd, yyyy") + "</label> <br/>   Latest Action: " + Dotx.LatestRemark(Request.QueryString("dotx").ToString) + " "
            Me.DocumentDate.Text = "<i class='fa fa-calendar'></i> Document Date:&nbsp; <b><label style='color:#3498db'>" + d.DocumentDate.ToString("MMM dd, yyyy") + "</label></b>"
            Me.lblGenerated.Text = "Generate: Routed by " + d.RoutedBy + " in the office of " + d.Office + " on " + d.RoutedDate.ToString("MMMM dd, yyyy - hh:mm tt") + "."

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
        End If
    End Sub


    Protected Sub GVRoute_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Print" Then
            Response.Redirect("SelectPrint.aspx?dotx=" + e.CommandArgument.ToString)
        ElseIf e.CommandName = "Associate" Then
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal2();", True)
            Me.GVAssociate.DataSource = Dotx.ReadAssociated(e.CommandArgument.ToString)
            Me.GVAssociate.DataBind()
        End If


    End Sub



    Protected Sub GVAttachments_RowDataBound(sender As Object, e As GridViewRowEventArgs)




    End Sub


End Class
