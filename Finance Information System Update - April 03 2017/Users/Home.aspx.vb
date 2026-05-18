Imports System.Data
Imports System.Text

Partial Class Users_Home
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        If Session("Name") Is Nothing Then
            Response.Redirect("~/Accounts/LoginPage.aspx")
        End If
 
        If Not Page.IsPostBack Then

            Dim up As New SeperateLogin
            up = SeperateLogin.UserEmployeeProfile(Session("Name").ToString)

            lblOffice.Value = up.Modules
            lbldepartment.Value = up.OfficeCode
            lblPrevilege.Value = up.Previlege

            If lblPrevilege.Value = "User" Then
                MultiView1.ActiveViewIndex = 0
                btnGoback.Visible = False
            Else
                MultiView1.ActiveViewIndex = 1
                btnGoback.Visible = True
            End If


        End If
        MultiView1.ActiveViewIndex = 0
        If Not Page.IsPostBack Then
            GenerateYear()
            LineChart()
            'MooePerformance()
            'coperformance()
            'PSperformance()
            'GetAllocationGrid()



            GetResponsibilityComparative()
            GetEMBAllocations()
            ' GetObligationDisburementRelease()
        End If

    End Sub

    Sub GenerateYear()

        DDLYear.Items.Add("")
        DDLYear1.Items.Add("")
        For i As Integer = 2015 To Year(Now)
            DDLYear.Items.Add(i)
            DDLYear1.Items.Add(i)
        Next
        DDLYear.SelectedValue = Year(Now)
        DDLYear1.SelectedValue = Year(Now)

    End Sub

    Protected Sub DDLYear_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLYear.SelectedIndexChanged
        LineChart()
        'MooePerformance()
        'coperformance()
        'PSperformance()
        'GetAllocationGrid()
    End Sub


    Sub LineChart()

        Dim dt As DataTable = PlanningToolAFD.MonthlyObligated(DDLYear.SelectedItem.Text, lbldepartment.Value)

        Dim sb As New StringBuilder
        sb.Append("<script type='text/javascript'>")
        sb.Append(" google.load('visualization', '1', {packages:['corechart']}); " & _
                    " google.setOnLoadCallback(drawChart); " & _
                    "  function drawChart() { " & _
                    "  var data = google.visualization.arrayToDataTable([['Monthly', 'Allocated Amount'],")

        Dim count As Integer = dt.Rows.Count - 1
        For i As Integer = 0 To count
            If count = i Then
                sb.Append("['" + dt.Rows(i)("Monthly").ToString() + "'," + dt.Rows(i)("sumount").ToString() + "]")
            Else
                sb.Append("['" + dt.Rows(i)("Monthly").ToString() + "'," + dt.Rows(i)("sumount").ToString() + "],")
            End If
        Next

        sb.Append("]);")
        sb.Append(" var options = { title: 'Monthly Allocated Budgets',  curveType: 'function', hAxis: {title: 'Months',  titleTextStyle: {color: '#333'}}, vAxis: {minValue: 0} };")
        sb.Append(" var chart = new google.visualization.LineChart (document.getElementById('linechart_material')); chart.draw(data, options); }")
        sb.Append("   </script> ")

        PlaceHolder1.Controls.Add(New Literal() With {.Text = sb.ToString()})

    End Sub



    Sub MooePerformance()

        Dim dt As DataTable = PlanningToolAFD.MOOPerformance(DDLYear.SelectedItem.Text, Me.lblOffice.Value)
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Remaining ', " + rows("Remaining").ToString() + "],")
                sb.Append(" [' Obligated ', " + rows("Obligated").ToString() + "],")
                sb.Append(" [' Disbursed ', " + rows("Disburse").ToString() + "],")
                sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'MOOE Obligated',  pieHole: 0.5, colors:['#3498db', '#2980b9', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('Mooe')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder2.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub


    Sub coperformance()

        Dim dt As DataTable = PlanningToolAFD.COPerformance(DDLYear.SelectedItem.Text, Me.lblOffice.Value)
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Remaining ', " + rows("Remaining").ToString() + "],")
                sb.Append(" [' Obligated ', " + rows("Obligated").ToString() + "],")
                sb.Append(" [' Disbursed ', " + rows("Disburse").ToString() + "],")
                sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'CO Obligated',  pieHole: 0.5, colors:['#e74c3c', '#c0392b', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('co')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder3.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub

    
    Sub PSperformance()

        Dim dt As DataTable = PlanningToolAFD.PSPerformance(DDLYear.SelectedItem.Text, Me.lblOffice.Value)
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Remaining ', " + rows("Remaining").ToString() + "],")
                sb.Append(" [' Obligated ', " + rows("Obligated").ToString() + "],")
                sb.Append(" [' Disbursed ', " + rows("Disburse").ToString() + "],")
                sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'CO Obligated',  pieHole: 0.5, colors:['#2ecc71', '#27ae60', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('ps')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder4.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub
    Sub GetEMBAllocations()

        Dim gea As New AllocationBudget
        Dim ds As DataSet = gea.GetInternalAllocationEMB(DDLYear.SelectedItem.Text)
        GvAllocation.DataSource = ds.Tables(0)
        GvAllocation.DataBind()

    End Sub

    Sub GetAllocationGrid()

        Dim ga As New PlanningToolAFD
        Dim ds As DataSet = ga.GetAllocatedGridOffice(DDLYear.SelectedValue, lbldepartment.Value)
        GvAllocationGrid.DataSource = ds.Tables(0)
        GvAllocationGrid.DataBind()

    End Sub

    
    Protected Sub GvAllocationGrid_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim c As Label = CType(e.Row.FindControl("Total"), Label)
            Dim a1 As Label = CType(e.Row.FindControl("obligated"), Label)
            Dim d As Label = CType(e.Row.FindControl("balance"), Label)

            Dim balance As Decimal = CType(c.Text, Decimal) - CType(a1.Text, Decimal)

            d.Text = balance.ToString("#,##0.00")


        End If

    End Sub



    Protected Sub DDLYear1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DDLYear1.SelectedIndexChanged
        GetResponsibilityComparative()
    End Sub

    Sub GetResponsibilityComparative()

        Dim dt As DataTable = PlanningToolAFD.ComparativeResponsibilityCenter(DDLYear1.SelectedValue, "Central Office")
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['RCenter', 'ObligatedAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' " + rows("RCenter").ToString() + " ', " + rows("ObligatedAmounts").ToString() + "],")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'Obligated Amounts Per Responsibility Center in Environment Management Bureau Central Office', colors:['#3498db' ],  bar: {groupWidth: '40%'}, height: 400  };   ")
            sb.Append(" var chart = new google.visualization.BarChart(document.getElementById('barchart_values')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder5.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub




    'Sub GetObligationDisburementRelease()

    '    Dim dt As DataTable = PlanningToolAFD.GetObligatedDisbursedReleased(DDLYear.SelectedItem.Text, Me.lblOffice.Value)
    '    Dim sb As New StringBuilder

    '    Try

    '        sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
    '                  "  <script type='text/javascript'>    " & _
    '                  "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
    '                  "  ['ob', 'dis', 'rel'],")
    '        For Each rows In dt.Rows
    '            sb.Append(" [' Obligated ', " + rows("ob").ToString() + "],")
    '            sb.Append(" [' Disbursement ', " + rows("dis").ToString() + "],")
    '            sb.Append(" [' Release ', " + rows("rel").ToString() + "]")
    '            '  sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

    '        Next
    '        sb.Append(" ]);")
    '        sb.Append(" var options = { title: 'Obligation Disbursement and Release',  pieHole: 0.5, colors:['#e74c3c', '#c0392b', '#f39c12', '#f39c12']  };   ")
    '        sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('divCompare')); " & _
    '                  "   chart.draw(data, options); }    " & _
    '                  "  google.setOnLoadCallback(drawChart); " & _
    '                  "   </script>")

    '        PlaceHolder6.Controls.Add(New Literal() With {.Text = sb.ToString()})

    '    Catch ex As Exception

    '    Finally
    '        sb.Clear()
    '    End Try

    'End Sub

    Protected Sub btnoffice_Click(sender As Object, e As EventArgs) Handles btnoffice.Click
        MultiView1.ActiveViewIndex = 0
    End Sub

    Protected Sub btnGoback_Click(sender As Object, e As EventArgs) Handles btnGoback.Click
        GetResponsibilityComparative()
        MultiView1.ActiveViewIndex = 1
    End Sub
End Class
