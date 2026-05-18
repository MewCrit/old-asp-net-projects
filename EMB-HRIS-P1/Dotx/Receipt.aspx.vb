
Partial Class Dotx_Receipt
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            LoadProfile()
            ApplicationAccess()
            DisplayPending()
        End If



    End Sub

    Sub DisplayPending()

        GVForReceipt.DataSource = Dotx.ForReceipt(HttpContext.Current.User.Identity.Name.ToString)
        GVForReceipt.DataBind()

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
                Response.Redirect("~/Portal/Home.aspx")
            ElseIf hfRole.Value = 1 Then

            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub GVForReceipt_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVForReceipt.SelectedIndexChanged

        MultiView1.ActiveViewIndex = 1
        lblOffice.Text = GVForReceipt.SelectedRow.Cells(1).Text
        GVDocuments.DataSource = Dotx.DocumentsForReceipt(hfName.Value, lblOffice.Text)
        GVDocuments.DataBind()

    End Sub


    Protected Sub btnPackahes_Click(sender As Object, e As EventArgs) Handles btnPackahes.Click
        MultiView1.ActiveViewIndex = 2

        GVPackage.DataSource = Dotx.ViewPackage(hfOffice.Value, hfName.Value)
        GVPackage.DataBind()

    End Sub



    Protected Sub btnConvertPackage_Click(sender As Object, e As EventArgs) Handles btnConvertPackage.Click
        Try
            ' Create Package

            Dim myotp As String = Dotx.OneTimePassword.ToString

            Dim gd As String = Guid.NewGuid.ToString
            Dim months As String = Now.Month.ToString
            Dim years As String = Now.Year.ToString
            Dim seqNo As String = String.Empty
            seqNo = (Dotx.SelecTopPackageSequence(hfOffice.Value, months.ToString) + 1)
            Dim PackageNumber As String = (hfOffice.Value + "-PCKG-" + years.ToString + "-" + months.ToString + "-" + seqNo.ToString)
            Dim count As Integer = GVDocuments.Rows.Cast(Of GridViewRow)().Count(Function(r) DirectCast(r.FindControl("chkRow"), CheckBox).Checked)

            Dotx.CreatPackage(gd, PackageNumber.ToString, count, hfOffice.Value, lblOffice.Text, myotp.ToString, years.ToString, months.ToString, seqNo.ToString, hfOffice.Value, hfName.Value, Now.ToString)

            ' Wrap Package

            For Each row As GridViewRow In GVDocuments.Rows

                If row.RowType = DataControlRowType.DataRow Then
                    Dim ck As CheckBox = CType(row.Cells(0).FindControl("chkRow"), CheckBox)
                    If ck.Checked Then
                        Dotx.WraptoPackage(gd.ToString, row.Cells(2).Text, row.Cells(5).Text, row.Cells(6).Text)
                    Else
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
                        lblMessages.Text = "<i Class='fa fa-close'></i> Please select a Document."
                        nothead.Attributes.Add("style", "background-color:#e74c3c")
                        lblMessages.ForeColor = System.Drawing.Color.Red
                        MultiView1.ActiveViewIndex = 1
                    End If
                End If

            Next
            Response.Redirect("ViewPackage.aspx?dotx=" + gd.ToString)

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblMessages.Text = "<i Class='fa fa-close'></i> " + ex.Message.ToString
            nothead.Attributes.Add("style", "background-color:#e74c3c")
            lblMessages.ForeColor = System.Drawing.Color.Red
            MultiView1.ActiveViewIndex = 1
        End Try

    End Sub



    Protected Sub ck_CheckedChanged(sender As Object, e As EventArgs)

        ' It works but it is useless because it relies too much on postbacks.

        For Each row As GridViewRow In GVDocuments.Rows

            Dim chk1 As CheckBox = CType(row.FindControl("chkRow"), CheckBox)

            If chk1.Checked = 0 Then
                chk1.Checked = 1
            Else
                chk1.Checked = 0
            End If

        Next

        MultiView1.ActiveViewIndex = 1
    End Sub
    Protected Sub btnGoBack_Click(sender As Object, e As EventArgs) Handles btnGoBack.Click
        MultiView1.ActiveViewIndex = 0
    End Sub
    Protected Sub GVPackage_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GVPackage.SelectedIndexChanged
        Response.Redirect("ViewPackage.aspx?dotx=" + GVPackage.SelectedValue.ToString)
    End Sub



    Protected Sub GVPackage_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(4).Text = "&nbsp;" Then
                e.Row.Cells(4).Text = "<span class='badge bg-red'><i class='fa fa-close'></i></span>"
            Else
                e.Row.Cells(4).Text = "<span class='badge bg-green'><i class='fa fa-check'></i></span>"
            End If


        End If

    End Sub
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        MultiView1.ActiveViewIndex = 0
    End Sub













End Class
