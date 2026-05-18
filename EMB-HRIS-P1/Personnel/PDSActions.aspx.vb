Imports System.Data


Partial Class Personnel_PDSActions
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            Accesibility()
            UserProfiles()
            ReadRevisions()
        End If


    End Sub



    ' User Accessibility
    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        If AccessLevel.Value = 1 Then

        Else
            Response.Redirect("NotFound.aspx")
        End If

    End Sub

    ' Users Ledger
    Sub UserProfiles()
        Dim r As New UserProfile
        r = UserProfile.ReadUserLedger(Request.QueryString("userID").ToString)
        lblUserName.Text = r.FullName.ToString
        lblUserName1.Text = r.FullName.ToString


    End Sub

    ' Read Revision Data
    Sub ReadRevisions()

        GVRevision.DataSource = Personnel.ReadPDSAction(Request.QueryString("userID").ToString)
        GVRevision.DataBind()
    End Sub


    ' Action Badge from Insert, Update and Delete
    Protected Sub GVRevision_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim row As String = e.Row.Cells(0).Text

            If row = "Delete" Then
                e.Row.Cells(0).Text = "<span class='badge bg-red'><i class='fa fa-close'></i> Delete</span>"
            ElseIf row = "Update" Then
                e.Row.Cells(0).Text = "<span class='badge bg-green'><i class='fa fa-edit'></i> Update</span>"
            Else
                e.Row.Cells(0).Text = "<span class='badge bg-blue'><i class='fa fa-plus'></i> Insert</span>"

            End If

        End If

    End Sub

    Protected Sub GVRevision_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)

        GVRevision.PageIndex = e.NewPageIndex
        ReadRevisions()

    End Sub



    Protected Sub GVRevision_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVRevision.SelectedIndexChanged
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)

        Dim row As String = GVRevision.SelectedRow.Cells(1).Text
        Dim sb As New StringBuilder
        Dim record As String = GVRevision.SelectedRow.Cells(3).Text
        Dim action As String = GVRevision.SelectedRow.Cells(0).Text

        Select Case row.ToLower
            Case "education"

                lblTitle.Text = "<i class='fa fa-graduation-cap'></i> Education " + action
                Dim arr As String() = record.Split(New Char(), "*"c)

                sb.Append(arr(0) + "<br/>")
                sb.Append(arr(1) + "<br/>")
                sb.Append(arr(2) + "<br/>")
                sb.Append(arr(3) + "<br/>")
                sb.Append(arr(4) + "<br/>")
                sb.Append(arr(5) + "<br/>")
                sb.Append(arr(6) + "<br/>")
                sb.Append(arr(7) + "<br/>")

                lblRecord.Text = sb.ToString


            Case "work experience"

                lblTitle.Text = "<i class='fa fa-file-text-o'></i> Work Experience " + action
                Dim arr As String() = record.Split(New Char(), "*"c)
                sb.Append(arr(0) + "<br/>")
                sb.Append(arr(1) + "<br/>")
                sb.Append(arr(2) + "<br/>")
                sb.Append(arr(3) + "<br/>")
                sb.Append(arr(4) + "<br/>")
                sb.Append(arr(5) + "<br/>")
                sb.Append(arr(6) + "<br/>")
                sb.Append(arr(7) + "<br/>")

                lblRecord.Text = sb.ToString

            Case "trainings"

                lblTitle.Text = "<i class='fa fa-file-text-o'></i> Trainings " + action
                Dim arr As String() = record.Split(New Char(), "*"c)
                sb.Append(arr(0) + "<br/>")
                sb.Append(arr(1) + "<br/>")
                sb.Append(arr(2) + "<br/>")
                sb.Append(arr(3) + "<br/>")
                sb.Append(arr(4) + "<br/>")
                sb.Append(arr(5) + "<br/>")
                lblRecord.Text = sb.ToString

            Case "voluntary"

                lblTitle.Text = "<i class='fa fa-file-text-o'></i> Voluntary " + action
                Dim arr As String() = record.Split(New Char(), "*"c)
                sb.Append(arr(0) + "<br/>")
                sb.Append(arr(1) + "<br/>")
                sb.Append(arr(2) + "<br/>")
                sb.Append(arr(3) + "<br/>")
                sb.Append(arr(4) + "<br/>")

                lblRecord.Text = sb.ToString

            Case "reference"

                lblTitle.Text = "<i class='fa fa-user'></i> Reference " + action
                Dim arr As String() = record.Split(New Char(), "*"c)
                sb.Append(arr(0) + "<br/>")
                sb.Append(arr(1) + "<br/>")
                sb.Append(arr(2) + "<br/>")

                lblRecord.Text = sb.ToString

            Case "id"

                lblTitle.Text = "<i class='fa fa-picture-o'></i> ID " + action
                Dim arr As String() = record.Split(New Char(), "*"c)
                sb.Append(arr(0) + "<br/>")
                sb.Append(arr(1) + "<br/>")
                sb.Append(arr(2) + "<br/>")

                lblRecord.Text = sb.ToString

            Case "basic information"

                lblTitle.Text = "<i class='fa fa-pencil'></i> Basic Information " + action
                lblRecord.Text = String.Empty

            Case "family"

                lblTitle.Text = "<i class='fa fa-child'></i> Family " + action
                lblRecord.Text = String.Empty

            Case Else

        End Select

    End Sub












End Class
