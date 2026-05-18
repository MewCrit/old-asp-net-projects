Imports System.Data
Imports System.IO
Imports System.Web.Services

Partial Class Dotx_NewRoute
    Inherits System.Web.UI.Page


    <WebMethod(EnableSession:=True)>
    Public Shared Function GetCapturedImage() As String
        Dim url As String = HttpContext.Current.Session("CapturedImage").ToString()
        HttpContext.Current.Session("CapturedImage") = Nothing
        Return url
    End Function

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then

            CaptureImage()
            LoadProfile()
            GetCourier()
            GetDocument()
            GetOffice()
            ApplicationAccess()

            ' GV Files View State 

            Dim dt As New DataTable()
            dt.Columns.AddRange(New DataColumn(3) {New DataColumn("Guid"), New DataColumn("FileName"), New DataColumn("FileSize"), New DataColumn("FilePath")})
            ViewState("GVDocument") = dt
            Me.GVDocumentsView()


            ' Associated Viewstate

            Dim dt1 As New DataTable()
            dt1.Columns.AddRange(New DataColumn(1) {New DataColumn("TrackNumber"), New DataColumn("Subject")})
            ViewState("GVAssociated") = dt1
            GVAssociatedView()


        End If
        ' imgCapture.ImageUrl = "http://119.92.161.10/8896-Dotx-Management/e431d275-a925-409e-9716-4d36961b3232.png"
        CountDocument.Text = Dotx.CountinTray(HttpContext.Current.User.Identity.Name.ToString())
    End Sub


    Sub CaptureImage()



        If Request.InputStream.Length > 0 Then

            Using reader As New StreamReader(Request.InputStream)

                Dim hexString As String = Server.UrlEncode(reader.ReadToEnd())
                Dim Guidx As String = Guid.NewGuid.ToString
                Dim Path As String = String.Format("C:\Dotx_Document\{0}.png", Guidx)

                lblDirectory.Text = Path
                Dim rpPath As String = Path.Replace("C:\Dotx_Document\", "")
                imgCapture.ImageUrl = "http://119.92.161.10/8896-Dotx-Management/" + Guidx + ".png"

                File.WriteAllBytes(Path, Dotx.Hexes(hexString))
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

    Protected Sub GVAssociatedView()
        GVAssociated.DataSource = DirectCast(ViewState("GVAssociated"), DataTable)
        GVAssociated.DataBind()
    End Sub


    Sub GVDocumentsView()

        GVDocument.DataSource = DirectCast(ViewState("GVDocument"), DataTable)
        GVDocument.DataBind()

    End Sub

    Protected Sub btnSaveFile_Click(sender As Object, e As EventArgs) Handles btnSaveFile.Click

        Dim dt As DataTable = DirectCast(ViewState("GVDocument"), DataTable)


        dt.Rows.Add(Guid.NewGuid.ToString, lblFileName.Text, lblFileSize.Text, lblFilePath.Text)
        ViewState("GVDocument") = dt
        GVDocumentsView()

        lblFilePath.Text = String.Empty
        lblFileName.Text = String.Empty
        lblFileSize.Text = String.Empty

    End Sub





    Protected Sub btnSaves_Click(sender As Object, e As EventArgs) Handles btnSaves.Click


        Dim imgPath As String = lblDirectory.Text
        Dim dt As DataTable = DirectCast(ViewState("GVDocument"), DataTable)
        dt.Rows.Add(Guid.NewGuid.ToString, Now.ToString("MM-dd-yyyy HH:mm-ss tt"), "00", +imgPath.ToString.Replace("/hr", ""))
        ViewState("GVDocument") = dt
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


    Sub GetCourier()
        Me.Courier.DataSource = Dotx.BindCourier()
        Me.Courier.DataTextField = "Courier"
        Me.Courier.DataValueField = "Courier"
        Me.Courier.DataBind()
    End Sub


    Sub GetDocument()

        Me.DocumentType.DataSource = Dotx.BindDocumentType
        Me.DocumentType.DataTextField = "DocumentType"
        Me.DocumentType.DataValueField = "DocumentType"
        Me.DocumentType.DataBind()

    End Sub

    Sub GetOffice()
        Dim o As New Personnel
        Dim ds As DataSet = o.BindOffice1
        lstOffice.DataTextField = "Description"
        lstOffice.DataValueField = "OfficeCode"
        lstOffice.DataSource = ds
        lstOffice.DataBind()
    End Sub


    Protected Sub btnphoto_Click(sender As Object, e As EventArgs) Handles btnphoto.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)

    End Sub
    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal1();", True)

    End Sub

    Protected Sub GvRouting_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
        End If

    End Sub


    Protected Sub GVOffice_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(0).Text = "&nbsp" Then

                e.Row.Cells(0).Text = "All"
                e.Row.Cells(1).Text = "Select All"

            End If

        End If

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




    Protected Sub btnRouteNow_Click(sender As Object, e As EventArgs) Handles btnRouteNow.Click

        Try
            '      SEQUENCE OF TRACKING NUMBER   

            Dim ic As Integer = lstOffice.GetSelectedIndices.Count


            Dim gd As String = String.Empty
            Dim guids As String = String.Empty

            ' Bulk Insert in ListOffice

            For Each item As ListItem In lstOffice.Items
                If item.Selected Then

                    gd = Guid.NewGuid.ToString

                    ' Transact Document 

                    Dim d As New Dotx
                    d.Guid = gd.ToString
                    d.DocumentType = Me.DocumentType.SelectedItem.Text
                    d.Courier = Me.Courier.SelectedItem.Text
                    d.DocumentDate = Me.DocumentDate.Text
                    d.DateRecieved = Me.DateRecieved.Text
                    d.Sender = Me.Sender.Text
                    d.Others = ""
                    d.Address = Address.Text
                    d.Subject = Me.Subject.Text
                    d.ExpectedNeeded = Me.ActionNeeded.SelectedItem.Text
                    d.Remarks = Me.Remarks.Text


                    ' Loop through Sequence Number

                    For ix As Integer = 1 To ic

                        Dim DotxNo As String = String.Empty
                        Dim i As Integer = 0

                        Dim months As String = Now.Month.ToString
                        Dim years As String = Now.Year.ToString
                        Dim seqNo As String = String.Empty

                        seqNo = (Dotx.SelecTopSequence(hfOffice.Value, months.ToString) - ix + 1)
                        Dim inc As Integer = CInt(seqNo)

                        inc += ix

                        d.Month = months.ToString
                        d.Year = years.ToString
                        d.Sequence = inc.ToString
                        Dim tn As String = (hfOffice.Value + "-" + years.ToString + "-" + months.ToString + "-" + (inc.ToString)).ToString

                        d.TrackNumber = tn.ToString
                        d.BarCode = tn
                    Next

                    ' Continuation Insert Documents

                    d.RoutedBy = hfName.Value
                    d.RoutedDate = Now
                    d.UpdatedBy = hfName.Value
                    d.Office = hfOffice.Value
                    d.UpdatedDate = Now

                    d.NewRouting(d)


                    guids = Guid.NewGuid.ToString

                    Dim r As New Dotx
                    r.Guid = guids.ToString
                    r.TrackNumber = ""
                    r.RoutingGuid = gd.ToString
                    r.ForwardTo = item.Text
                    r.Office = item.Value
                    r.FromOffice = hfOffice.Value
                    r.Remarks = Me.Remarks.Text
                    r.RoutedBy = hfName.Value
                    r.RoutedDate = Now
                    r.Forwardings(r)


                    '' Attachments ''

                    For Each row As GridViewRow In GVDocument.Rows

                        Dim f As New Dotx
                        f.RouteGuid = guids.ToString
                        f.FileName = row.Cells(0).Text
                        f.FileType = "pdf"
                        f.FileSize = row.Cells(1).Text
                        f.FilePath = row.Cells(2).Text
                        f.RoutedDate = Now
                        f.RoutedBy = hfName.Value
                        f.InsertFiles(f)

                    Next

                    '' Associate Document ''

                    For Each row As GridViewRow In GVAssociated.Rows
                        Dim f As New Dotx
                        f.RouteGuid = guids.ToString
                        f.TrackNumber = row.Cells(0).Text
                        f.InsertAssociatedDox(f)
                    Next



                End If



            Next





            Dim lblDocCount As Label = Me.Master.FindControl("lblDocCount")
            Dim UserID As Label = Me.Master.FindControl("UserId")
            lblDocCount.Text = Dotx.CountForAction(UserProfile.GetOfficeCode(UserID.Text).ToString, hfName.Value)



            Dim cookie As New HttpCookie("Cookie")
            cookie.Value = Subject.Text
            Response.Cookies.Add(cookie)
            Response.Redirect("Success.aspx")



            'ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            'lblMessages.Text = "<i Class='fa fa-check'></i> Document Successfully Routed."
            'nothead.Attributes.Add("style", "background-color:#2ecc71")
            'lblMessages.ForeColor = System.Drawing.Color.Green
            '' lblTrackNumber.Text = Dotx.GetLastControlNumber.ToString


        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red

            '   Throw New Exception(ex.Message.ToString)
        End Try


    End Sub

    Protected Sub GVDocument_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GVDocument"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GVDocument") = dt
        GVDocumentsView()

    End Sub


    Protected Sub GVAssociated_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim index As Integer = Convert.ToInt32(e.RowIndex)
        Dim dt As DataTable = TryCast(ViewState("GVAssociated"), DataTable)
        dt.Rows(index).Delete()
        ViewState("GVAssociated") = dt
        GVAssociatedView()

    End Sub


    Protected Sub ActionNeeded_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ActionNeeded.SelectedIndexChanged

        'If String.IsNullOrEmpty(Remarks.Text) Then
        '    Remarks.Text += ActionNeeded.SelectedValue.ToString
        'Else
        '    'Remarks.Text += " / " + ActionNeeded.SelectedValue.ToString
        'End If


    End Sub





End Class
