Imports System.Data
Imports System.IO

Partial Class Inventory_Records
    Inherits System.Web.UI.Page



    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            ReadAttachments()
        End If



    End Sub

    '<!------------- Attachment View ---------------------> 
    Protected Sub btnAttachments_Click(sender As Object, e As EventArgs) Handles btnAttachments.Click
        MultiView1.ActiveViewIndex = 0
    End Sub
    '<!------------- Accounts View ---------------------> 
    Protected Sub btnAccountCodes_Click(sender As Object, e As EventArgs) Handles btnAccountCodes.Click
        MultiView1.ActiveViewIndex = 1
        ReadAccountCode()
    End Sub
    '<!------------- Status View ---------------------> 
    Protected Sub btnStatuses_Click(sender As Object, e As EventArgs) Handles btnStatuses.Click
        MultiView1.ActiveViewIndex = 2
        ReadStatus()
        ReadOtherStatus()
    End Sub
    '<!------------- File Validate ---------------------> 
    Private Function UploadFile(ByVal fu As FileUpload) As String

        If String.IsNullOrEmpty(fu.FileName) Or PDS.CheckFileType(Path.GetExtension(fu.FileName).ToString) = False Then

        Else
            Dim sGUIDPath As String = "~/Inventory/Attachments/" + Guid.NewGuid.ToString + "-" + fu.FileName
            fu.SaveAs(MapPath(sGUIDPath.ToString))
            Return sGUIDPath.ToString
        End If

    End Function

    '<!------------- Upload File ---------------------> 
    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click

        Try
            Dim fp As String = UploadFile(FileUpload1).ToString
            Dim fn As String = FileUpload1.FileName.ToString
            Dim fs As String = FileUpload1.FileContent.Length / 100
            Records.InsertNewFile(fp.ToString, fn.ToString, fs.ToString, txtDescription.Text, Now, HttpContext.Current.User.Identity.Name.ToString.ToLower())

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Upload. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 0
            ReadAttachments()

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.ToString
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 0


        End Try

    End Sub

    '<!------------- Read Attachemts ---------------------> 
    Sub ReadAttachments()

        GVAttachments.DataSource = Records.GetAttachments
        GVAttachments.DataBind()

    End Sub


    '<!------------- Remove Attachment ---------------------> 
    Protected Sub GVAttachments_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName = "Remove" Then
            Records.DeleteFile(CType(e.CommandArgument, Integer))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Deleted. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            ReadAttachments()
            MultiView1.ActiveViewIndex = 0
        End If

    End Sub



    '<!------------- Read Account Codes ---------------------> 
    Sub ReadAccountCode()

        GVAccountCode.DataSource = Records.GetAccountCodes
        GVAccountCode.DataBind()

    End Sub

    '<!------------- Remove AccountCode ---------------------> 
    Protected Sub GVAccountCode_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then

            Records.DeleteAccountCodes(CType(e.CommandArgument, Integer))

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Deleted. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            ReadAccountCode()
            MultiView1.ActiveViewIndex = 1
        End If

    End Sub
    '<!------------- Save Account Code ---------------------> 
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try


            Records.InsertAccountCodes(txtAccountCode.Text, txtAccountDescription.Text)


            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Saved. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 1
            ReadAccountCode()

        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.ToString
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1


        End Try
    End Sub


    '<!------------- Read Status ---------------------> 
    Sub ReadStatus()

        GVStatus.DataSource = Records.GetStatus
        GVStatus.DataBind()

    End Sub

    '<!------------- Remove Status ---------------------> 
    Protected Sub GVStatus_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            Records.DeleteStatus(CType(e.CommandArgument, Integer))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Deleted. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            ReadStatus()
            MultiView1.ActiveViewIndex = 2
        End If
    End Sub

    '<!------------- Add Status ---------------------> 
    Protected Sub btnAddStatus_Click(sender As Object, e As EventArgs) Handles btnAddStatus.Click
        Try
            Records.InsertStatus(txtStatus.Text)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Saved. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 2
            ReadStatus()
        Catch ex As Exception

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.ToString
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2

        End Try
    End Sub


    '<!------------- Read Other Status ---------------------> 
    Sub ReadOtherStatus()

        GVOtherStatus.DataSource = Records.GetOtherStatus
        GVOtherStatus.DataBind()

    End Sub

    '<!------------- Remove Other Status --------------------->  
    Protected Sub GVOtherStatus_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            Records.DeleteOtherStatus(CType(e.CommandArgument, Integer))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Deleted. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            ReadOtherStatus()
            MultiView1.ActiveViewIndex = 2
        End If
    End Sub

    '<!------------- Add Other Status --------------------->  
    Protected Sub btnOtherStatus_Click(sender As Object, e As EventArgs) Handles btnOtherStatus.Click
        Try
            Records.InsertOtherStatus(txtOtherStatus.Text)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-check'></i> Successful Saved. "
            lblModalMessage.ForeColor = System.Drawing.Color.Green
            MultiView1.ActiveViewIndex = 2
            ReadOtherStatus()
        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "msModal();", True)
            lblModalMessage.Text = "Error: <i class='fa fa-close'></i> " + ex.ToString
            lblModalMessage.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 2
        End Try
    End Sub




End Class
