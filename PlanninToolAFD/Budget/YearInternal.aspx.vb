Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Text.RegularExpressions
Imports System.Web.UI.WebControls
Imports System.Drawing
Imports System.IO
Partial Class Budget_YearInternal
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
        End If
        If Not Page.IsPostBack Then
            GenerateYear()
            Me.ReadYear()
            LoadFundCode()
        End If


    End Sub

    Sub ReadYear()
        Dim y As New AllocationBudget
        Dim ds As DataSet = y.ViewAllocationYear(Me.Office.Text.Trim())
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
    End Sub


    Private Sub MessageBox(ByVal msg As String)

        Dim sb As New StringBuilder()
        sb.Append("alert('")
        sb.Append(msg.Replace(vbLf, "\n").Replace(vbCr, "").Replace("'", "\'"))
        sb.Append("');")
        ScriptManager.RegisterStartupScript(Me.Page, Me.[GetType](), "showalert", sb.ToString(), True)

    End Sub



    Sub LoadFundCode()

        Dim lc As New Obligation
        Dim ds As DataSet = lc.GetFundSource(Office.Text)
        ddlFundCode.DataTextField = "FundSource"
        ddlFundCode.DataValueField = "Code"
        ddlFundCode.DataSource = ds.Tables(0)
        ddlFundCode.DataBind()

    End Sub



    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        Response.Redirect("Allocations.aspx?guid=" + GridView1.SelectedValue.ToString)
    End Sub

    Sub GenerateYear()
        For i As Integer = 2015 To Year(Now.AddYears(1))
            ddlYearnow.Items.Add(i.ToString)
        Next
        ddlYearnow.SelectedValue = Year(Now).ToString

    End Sub

    Protected Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Try
            AllocationBudget.InsertNewYear(Guid.NewGuid.ToString, ddlYearnow.SelectedItem.Text, Me.Office.Text, ddlFundCode.SelectedValue, Me.Name.Text, System.DateTime.Now)
            ReadYear()
            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-success alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-check'></i> Successfully added new year.")
            sb.Append(" </div>")

            lt1.Text = sb.ToString
        Catch ex As Exception

            Dim sb As New StringBuilder
            sb.Append(" <div class='alert alert-danger alert-dismissable'>")
            sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
            sb.Append(" <i class='icon fa fa-close'></i> Cannot Insert duplicate records.")
            sb.Append(" </div>")

            lt1.Text = sb.ToString
        End Try

    End Sub



    Protected Sub GridView1_RowCommand(sender As Object, e As GridViewCommandEventArgs)
        If e.CommandName = "Remove" Then
            Try
                AllocationBudget.DeleteAllocationYear(e.CommandArgument)
                ReadYear()
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-success alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-check'></i> Successfully deleted.")
                sb.Append(" </div>")
                lt1.Text = sb.ToString
            Catch ex As Exception
                Dim sb As New StringBuilder
                sb.Append(" <div class='alert alert-danger alert-dismissable'>")
                sb.Append(" <button type='button' class='close' data-dismiss='alert' aria-hidden='true'>&times;</button>")
                sb.Append(" <i class='icon fa fa-close'></i> There is an Allocation already been set. This record can not be deleted.")
                sb.Append(" </div>")
                lt1.Text = sb.ToString
            End Try

        End If
    End Sub


End Class
