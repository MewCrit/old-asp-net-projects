Imports System.Data


Partial Class Personnel_NewPositions
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            ViewRegionalOffice()
            ViewOffice()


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

    '<!------------- Bind Office---------------------> 
    Sub ViewOffice()

        Dim p As New Personnel
        Office.DataSource = p.BindOffice
        Office.DataTextField = "Description"
        Office.DataValueField = "OfficeCode"
        Office.DataBind()

    End Sub

    '<!------------- Bind Regional Office ---------------------> 
    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        Region.DataTextField = "Description"
        Region.DataValueField = "Regional"
        Region.DataSource = ds
        Region.DataBind()

        Region.SelectedValue = RegionalOffice

        If RegionalOffice = "CO" Then
            Region.Visible = True
        Else
            Region.Visible = False
        End If

    End Sub

    '<!------------- Redirect to New Positions --------------------->  
    Protected Sub btnPlantilla_Click(sender As Object, e As EventArgs) Handles btnPlantilla.Click
        MultiView1.ActiveViewIndex = 0
    End Sub
    '<!------------- Redirect to Other Jobs --------------------->  
    Protected Sub btnOtherJobs_Click(sender As Object, e As EventArgs) Handles btnOtherJobs.Click
        MultiView1.ActiveViewIndex = 1
    End Sub



    '<!------------- New Job Position --------------------->  
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            Dim c As New Career

            Dim pId As String = Guid.NewGuid.ToString

            c.Guid = pId
            c.ItemNumber = ItemNumber.Text
            c.Position = Position.Text
            c.SalaryGrade = SalaryGrade.SelectedItem.Text
            c.AuthorizedSalary = CDec(Me.AuthorizedSalary.Text)
            c.ActualSalary = CDec(Me.ActualSalary.Text)
            c.Steps = CInt(Me.StepIncrement.Text)
            c.Code = Me.Code.Text
            c.Type = Me.Type.Text
            c.Levels = Me.Level.Text
            c.PPA = Me.PPA.Text
            c.isCanceled = 0
            c.isOccupied = 0
            c.Region = Me.Region.SelectedValue
            c.Office = Me.Office.SelectedValue
            c.CreatedBy = HttpContext.Current.User.Identity.Name.ToString()
            c.CreatedDate = Now
            c.UpdatedDate = Now


            c.PlantillaGuid = pId
            c.Description = txtDescription.Text
            c.DatePosted = Now
            c.CreatedBy = HttpContext.Current.User.Identity.Name.ToString()
            c.CreatedDate = Now
            c.UpdatedBy = Now

            Dim cs As New Careers
            cs.InsertPositions(c)
            cs.InsertDescription(c)




            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Green
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved!"

            ItemNumber.Text = String.Empty
            Position.Text = String.Empty
            AuthorizedSalary.Text = String.Empty
            ActualSalary.Text = String.Empty
            StepIncrement.Text = String.Empty
            Code.Text = String.Empty
            Type.Text = String.Empty
            Level.Text = String.Empty
            PPA.Text = String.Empty
            Type.Text = String.Empty
            txtDescription.Text = String.Empty

        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""

        End Try
    End Sub


    '<!------------- Redirect to Step Increments --------------------->  
    Protected Sub btnStepIncrements_Click(sender As Object, e As EventArgs) Handles btnStepIncrements.Click
        ReadStepIncrements()
        MultiView1.ActiveViewIndex = 2
    End Sub

    '<!------------- Step Increments --------------------->  
    Sub ReadStepIncrements()

        GVStepIncrements.DataSource = Careers.StepIncrements
        GVStepIncrements.DataBind()

    End Sub


    '<!------------- Add the word SG from 1st Column --------------------->  
    Protected Sub GVStepIncrements_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Cells(1).Text = "SG - " + e.Row.Cells(1).Text

        End If

    End Sub


    '<!------------- Bulk Edit Step Increment --------------------->  
    Protected Sub btnSaveStep_Click(sender As Object, e As EventArgs) Handles btnSaveStep.Click

        For Each row As GridViewRow In GVStepIncrements.Rows

            Dim S1 As TextBox = CType(row.FindControl("S1"), TextBox)
            Dim S2 As TextBox = CType(row.FindControl("S2"), TextBox)
            Dim S3 As TextBox = CType(row.FindControl("S3"), TextBox)
            Dim S4 As TextBox = CType(row.FindControl("S4"), TextBox)
            Careers.StepIncementBulkUpdate(CInt(row.Cells(0).Text), CType(S1.Text, Decimal), CDec(S2.Text), CDec(S3.Text), CDec(S4.Text), HttpContext.Current.User.Identity.Name.ToString, Now)
            ReadStepIncrements()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Green
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved!"
        Next

        MultiView1.ActiveViewIndex = 2

    End Sub



End Class
