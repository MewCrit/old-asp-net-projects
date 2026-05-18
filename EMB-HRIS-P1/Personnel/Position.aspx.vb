Imports System.Data

Partial Class Personnel_Position
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            ApplicationAccess()
            ViewOffice()
            ViewRegionalOffice()
            ReadPlantilla()
        End If
        Page.Header.Title = Me.Position.Text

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


    '<!------------- Redirect to Details ---------------------> 
    Protected Sub btnPlantilla_Click(sender As Object, e As EventArgs) Handles btnPlantilla.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    '<!------------- Redirect to Edit ---------------------> 
    Protected Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        MultiView1.ActiveViewIndex = 1
    End Sub

    '<!------------- Read Plantilla Information ---------------------> 
    Sub ReadPlantilla()


        Dim c As New Career
        c = Careers.ReadPlantilla(Request.QueryString("id").ToString)

        Me.Position.Text = c.Position.ToString
        Me.ItemNumber.Text = c.ItemNumber.ToString
        Me.SalaryGrade.SelectedValue = c.SalaryGrade.ToString
        Me.ItemNumber.Text = c.ItemNumber.ToString
        Me.AuthorizedSalary.Text = c.AuthorizedSalary.ToString
        Me.ActualSalary.Text = c.ActualSalary.ToString
        Me.StepIncrement.SelectedValue = c.Steps.ToString
        Me.Code.Text = c.Code.ToString
        Me.Type.Text = c.Type.ToString
        Me.Level.Text = c.Levels.ToString
        Me.PPA.Text = c.PPA.ToString
        Me.Office.SelectedValue = c.Office.ToString
        Me.Region.SelectedItem.Text = c.Region.ToString

        txtDescription.Text = c.Description.ToString

    End Sub

    '<!------------- Save Plantillas ---------------------> 
    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            Dim c As New Career

            Dim pId As String = Request.QueryString("id").ToString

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
            c.Region = Me.Region.SelectedItem.Text
            c.Office = Me.Office.SelectedItem.Text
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
            ReadPlantilla()

            MultiView1.ActiveViewIndex = 1

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Green
            lblModalMessage.Text = "<i class='fa fa-check'></i> Successfully Saved!"


        Catch ex As Exception
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Pop", "openModal();", True)
            lblModalMessage.ForeColor = Drawing.Color.Red
            lblModalMessage.Text = "<i class='fa fa-close'></i> " + ex.Message.ToString + ""

        End Try
    End Sub


    Protected Sub btnChange_Click(sender As Object, e As EventArgs) Handles btnChange.Click
        MultiView1.ActiveViewIndex = 2
        ReadApplicants()
    End Sub


    Sub ReadApplicants()

        GVApplicants.DataSource = Careers.GetApplicants(Request.QueryString("id").ToString)
        GVApplicants.DataBind()

    End Sub



End Class
