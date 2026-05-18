Imports System.Data
Imports System.IO
Imports System.Linq
Partial Class Budget_Allocations
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") IsNot Nothing Then
            Name.Text = Session("Name").ToString()
        Else
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If


        If Not Page.IsPostBack Then
            Dim sl As New SeperateLogin
            sl = SeperateLogin.UserProf(Session("Name").ToString)
            If Not sl.Name Is Nothing Then
                Me.Email.Text = sl.Email.ToString
                Me.Unit.Text = sl.Modules.ToString
                Me.Office.Text = sl.office.ToString
                Me.Date.Text = sl.DateRegistered.ToString

            End If
            Dim lb As String = Office.Text.ToString.Trim()

            If lb = "CO" Then
                Me.Office.Text = "Central Office"
            ElseIf lb = "R01" Then
                Me.Office.Text = "Region1"
            ElseIf lb = "R02" Then
                Me.Office.Text = "Region2"
            ElseIf lb = "R03" Then
                Me.Office.Text = "Region3"
            ElseIf lb = "R4A" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "R4B" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "R05" Then
                Me.Office.Text = "Region5"
            ElseIf lb = "R06" Then
                Me.Office.Text = "Region6"
            ElseIf lb = "R07" Then
                Me.Office.Text = "Region7"
            ElseIf lb = "R08" Then
                Me.Office.Text = "Region8"
            ElseIf lb = "R09" Then
                Me.Office.Text = "Region9"
            ElseIf lb = "R10" Then
                Me.Office.Text = "Region10"
            ElseIf lb = "R11" Then
                Me.Office.Text = "Region11"
            ElseIf lb = "R12" Then
                Me.Office.Text = "Region12"
            ElseIf lb = "R13" Then
                Me.Office.Text = "Region13"
            ElseIf lb = "R4A" Then
                Me.Office.Text = "Region4A"
            ElseIf lb = "R4B" Then
                Me.Office.Text = "Region4B"
            ElseIf lb = "NCR" Then
                Me.Office.Text = "National Capital Region"
            ElseIf lb = "CAR" Then
                Me.Office.Text = "Cordillera Administrative Region"
            ElseIf lb = "NIR" Then
                Me.Office.Text = "Negros Island Region"
            End If

            Dim offt As String = Me.Office.Text.ToString.Trim()

        End If



        If Not Page.IsPostBack Then
            LoadInternalYear()
            GenerateYear()
            GetAllocations()
            GetYear()
            GetEMBAllocations()
            GetOffices()

            PanelPS.Visible = False

            txtMOOE.Text = 0
            txtCO.Text = 0
            txtPS.Text = 0
        End If

    End Sub

    Private Function UploadFile(FileUPload As FileUpload) As String

        If String.IsNullOrEmpty(FileUPload.FileName) Or MyControls.CheckFileType(Path.GetExtension(FileUPload.FileName).ToString) = False Then
            MessageBox("The attachment should be in PDF with file size not larger than 1 Megabyte.")
        Else

        End If

    End Function

    Sub GenerateYear()

        ddlYear.Items.Add("")

        For i As Integer = 2015 To Year(Now)
            ddlYear.Items.Add(i)
        Next

        ddlYear.SelectedValue = Year(Now)
    End Sub


    Sub GetOffices()

        Dim go As New Obligation
        Dim ds As DataSet = go.ViewDDlOffice()
        ddloffice.DataTextField = "Description"
        ddloffice.DataValueField = "Code"
        ddloffice.DataSource = ds.Tables(0)
        ddloffice.DataBind()

    End Sub

    Private Sub MessageBox(ByVal msg As String)

        Dim sb As New StringBuilder()
        sb.Append("alert('")
        sb.Append(msg.Replace(vbLf, "\n").Replace(vbCr, "").Replace("'", "\'"))
        sb.Append("');")
        ScriptManager.RegisterStartupScript(Me.Page, Me.[GetType](), "showalert", sb.ToString(), True)

    End Sub

    Sub GetAllocations()

        Dim ga As New AllocationBudget
        Dim ds As DataSet = ga.GetInternalAllocation(Request.QueryString("guid").ToString, Search.Text.Trim)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()

        If GridView1.Rows.Count = 0 Then
            btnExtract.Visible = False
            btnDelete.Visible = False
        Else
            'btnExtract.Visible = True
            btnDelete.Visible = True
        End If
    End Sub

    Sub GetEMBAllocations()

        Dim gea As New AllocationBudget
        Dim ds As DataSet = gea.GetInternalAllocationEMB(lblYears.Text)
        GVEMBAllocation.DataSource = ds.Tables(0)
        GVEMBAllocation.DataBind()

    End Sub

    Sub GetYear()

        Dim gy As New AllocationBudget
        gy = AllocationBudget.GetWPYear(Request.QueryString("guid").ToString)
        lblYears.Text = gy.type.ToString
    End Sub


    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim delete As New AllocationBudget
        delete.DeleteAllocation(Request.QueryString("guid").ToString)
        GetAllocations()
        Dim sb As New StringBuilder
        sb.Append(" <div class='alert alert-success alert-dismissable'>")
        sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        sb.Append(" <i class='icon fa fa-check'></i> Successfully Deleted Allocation.")
        sb.Append(" </div>")

        Literal1.Text = sb.ToString

    End Sub


    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click


        If fu1Uploadings.HasFile Then
            Dim FileName As String = Path.GetFileName(fu1Uploadings.PostedFile.FileName)
            Dim FolderPath As String = ConfigurationManager.AppSettings("FolderPath")

            Dim FilePath As String = Server.MapPath(FolderPath + FileName)
            fu1Uploadings.SaveAs(FilePath)

            Dim al As New AllocationBudget
            al.ImportGridView(FilePath, ".xlsx", "Yes")

            GridView2.Caption = Path.GetFileName(FilePath)
            GridView2.DataSource = al.dt
            GridView2.DataBind()

        End If

        mpDBMAllocation.Show()
    End Sub



    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If GridView1.Rows.Count = 1 Then
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-close'></i>  Please delete the old DBM Allocation before you upload another template.")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString
        Else

            For Each row As GridViewRow In GridView2.Rows

                AllocationBudget.InsertDBMAllocation(Request.QueryString("guid").ToString, Office.Text, row.Cells(0).Text, row.Cells(1).Text, row.Cells(2).Text, row.Cells(3).Text)


                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i>  Successfully Saved DBM Allocation to the database.")
                sb.Append(" </div>")

                Literal1.Text = sb.ToString
            Next
            GetAllocations()
        End If


    End Sub



    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        GetAllocations()
    End Sub



    Sub LoadInternalYear()

        Dim l As New AllocationBudget
        l = AllocationBudget.GetAllocationYearData(Request.QueryString("guid").ToString)
        lblFund.Text = l.iFund.ToString
        lblYear.Text = l.iYear.ToString

    End Sub




    Dim cc As Decimal = 0
    Protected Sub GridView1_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim label As Label = CType(e.Row.FindControl("lblAmount"), Label)
            cc += CType(label.Text, Decimal)

        End If
        If e.Row.RowType = DataControlRowType.Footer Then
            Dim labelFooter As Label = CType(e.Row.FindControl("lblTotalAmount"), Label)
            labelFooter.Text += cc.ToString("#,##0.00")
        End If



    End Sub



    Protected Sub btnSaveInternal_Click(sender As Object, e As EventArgs) Handles btnSaveInternal.Click
        Try
            Dim addPS As Decimal = 0
            Dim addMOOE As Decimal = 0
            Dim addCO As Decimal = 0

            addMOOE += CType(txtMOOE.Text, Decimal)
            addCO += CType(txtCO.Text, Decimal)


            If ddloffice.SelectedValue = "AFD" Then
                addPS += CType(txtPS.Text, Decimal)
            End If

            Obligation.AddNewWorkPlanAllocation(Guid.NewGuid.ToString, lblYear.Text, ddloffice.SelectedValue, "co", "Original", addCO, addMOOE, addPS, lblFund.Text, Name.Text, Now, Name.Text)

            txtMOOE.Text = 0
            txtCO.Text = 0
            txtPS.Text = 0
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i>  Successfully Saved EMB Internal Allocation to the database.")
            sb.Append(" </div>")

            Literal1.Text = sb.ToString
            GetEMBAllocations()
        Catch ex As Exception
            Dim sb1 As New StringBuilder
            sb1.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb1.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb1.Append(" <i class='icon fa fa-close'></i> " + ex.Message.ToString + ".")
            sb1.Append(" </div>")

            Literal1.Text = sb1.ToString
        End Try
    End Sub

    Protected Sub ddloffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddloffice.SelectedIndexChanged
        If ddloffice.SelectedValue = "AFD" Then
            PanelPS.Visible = True
        Else
            PanelPS.Visible = False
        End If
        mpAllocation.Show()
    End Sub

    Protected Sub GridView1_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        'If e.CommandName = "Remove" Then

        '    AllocationBudget.DeleteWorkPlanOffice(e.CommandArgument)
        '    GetEMBAllocations()
        '    Dim sb As New StringBuilder
        '    sb.Append(" <div class='alert alert-success alert-dismissable'>")
        '    sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
        '    sb.Append(" <i class='icon fa fa-check'></i>  Successfully Deleted.")
        '    sb.Append(" </div>")

        '    Literal1.Text = sb.ToString
        'End If

    End Sub



End Class
