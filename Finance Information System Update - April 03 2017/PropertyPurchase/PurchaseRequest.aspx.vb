Imports System.Data
Imports System.Drawing

Partial Class PropertyPurchase_PurchaseRequest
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
                Me.Office.Text = sl.Agency.ToString
                Me.Date.Text = sl.DateRegistered.ToString
                Me.Office1.Text = sl.office.ToString
             End If
             
        End If

        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then
            GenerateYear()
            ' LoadPR()
            GetOffice()
        End If

    End Sub

    Sub GenerateYear() 
        ddlyear.Items.Add("")
        For i As Integer = 2015 To Year(Now.AddYears(2))
            ddlyear.Items.Add(i.ToString)
        Next
        ddlyear.SelectedValue = Year(Now).ToString
    End Sub



    Sub LoadPR()
        Dim pr As New PurchaseRequest
        Dim ds As DataSet = pr.GetListofPR(txtSearch.Text, Office1.Text.Trim, ddlyear.SelectedItem.Text.Trim, ddlRCenter.SelectedItem.Text, ddlStatus.SelectedItem.Text)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()
         
    End Sub

    Sub GetOffice()
        Dim ddl As New Obligation
        Dim Ds As DataSet = ddl.ViewDDlOffice() 
        Me.ddlRCenter.DataSource = Ds.Tables(0)
        Me.ddlRCenter.DataTextField = "Description"
        Me.ddlRCenter.DataValueField = "Description"
        Me.ddlRCenter.DataBind()
    End Sub

     

    Protected Sub ddlyear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlyear.SelectedIndexChanged
        LoadPR()
    End Sub
     
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPR()
    End Sub




    Protected Sub OnRowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            e.Row.Attributes("onclick") = Page.ClientScript.GetPostBackClientHyperlink(Me.GridView1, "Select$" & e.Row.RowIndex)
            e.Row.ToolTip = "Click to select this row"
        End If

        If e.Row.RowType = DataControlRowType.DataRow Then

            If e.Row.Cells(0).Text = "None" Then
                e.Row.Cells(0).ForeColor = Color.Red

            End If


            If e.Row.Cells(4).Text = "APPROVED" Then
                e.Row.Cells(4).Text = "<span class='badge bg-green'>Approved</span>"
            ElseIf e.Row.Cells(4).Text = "PENDING" Then
                e.Row.Cells(4).Text = "<span class='badge bg-yellow'>Pending</span>"
            ElseIf e.Row.Cells(4).Text = "RETURN" Then
                e.Row.Cells(4).Text = "<span class='badge bg-blue'>Returned</span>"
            ElseIf e.Row.Cells(4).Text = "Bidding" Then
                e.Row.Cells(4).Text = "<span class='badge bg-violet'>Bidding</span>"
            End If

        End If


    End Sub

    Protected Sub GridView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles GridView1.SelectedIndexChanged
        For Each row As GridViewRow In GridView1.Rows
            If row.RowIndex = GridView1.SelectedIndex Then
                row.BackColor = ColorTranslator.FromHtml("#A1DCF2")
                row.ToolTip = String.Empty
            Else
                row.BackColor = ColorTranslator.FromHtml("#FFFFFF")
                row.ToolTip = "Click to select this row."
            End If
        Next

        Response.Redirect("ViewPR.aspx?guid=" + GridView1.SelectedValue.ToString)

    End Sub

    Protected Sub ddlStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlStatus.SelectedIndexChanged
        LoadPR()
    End Sub

    'Protected Sub timer1_Tick(sender As Object, e As EventArgs) Handles timer1.Tick
    '  
    'End Sub

     
    Protected Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        LoadPR()
    End Sub

    Protected Sub ddlRCenter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRCenter.SelectedIndexChanged
        LoadPR()
    End Sub
End Class
