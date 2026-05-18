Imports System.Drawing
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.IO
Imports System.Data
Partial Class Administrator_Home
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
            ElseIf lb = "RO1" Then
                Me.Office.Text = "Region1"
            ElseIf lb = "RO2" Then
                Me.Office.Text = "Region2"
            ElseIf lb = "RO3" Then
                Me.Office.Text = "Region3"
            ElseIf lb = "RO4" Then
                Me.Office.Text = "Region4"
            ElseIf lb = "RO5" Then
                Me.Office.Text = "Region5"
            ElseIf lb = "RO6" Then
                Me.Office.Text = "Region6"
            ElseIf lb = "RO7" Then
                Me.Office.Text = "Region7"
            ElseIf lb = "RO8" Then
                Me.Office.Text = "Region8"
            ElseIf lb = "RO9" Then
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
            End If
        End If
        GetAllocatedGrid()
        GetComparativeFunds()
        GetDisbursementRelease()
        GetResponsibilityComparative()
        GetAmounts()
        MooePerformance()
        PSPerformance()
        CoPerformance()

    End Sub

    Sub GetComparativeFunds()

        Dim dt As DataTable = PlanningToolAFD.ComparativeFund(ddlYear.SelectedItem.Text, "Central Office")
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows As DataRow In dt.Rows
                sb.Append(" [' " + rows("Type").ToString() + " ', " + rows("TotalAmounts").ToString() + "],")
            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'Comparative Amount per FundTypes', colors:['#e74c3c', '#3498db', '#2ecc71']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('my_chart')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder1.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub

    Sub GetDisbursementRelease()

        Dim dt As DataTable = PlanningToolAFD.ChargedAllocatedAmounts(ddlYear.SelectedItem.Text, "Central Office")
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Total Amount ', " + rows("Total").ToString() + "],")
                sb.Append(" [' Obligation ', " + rows("obl").ToString() + "],")
                sb.Append(" [' Disbursement ', " + rows("dis").ToString() + "],")
                sb.Append(" [' Release ', " + rows("rel").ToString() + "]")
            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'Allocated Amounts',  pieHole: 0.4, colors:['#d35400', '#f1c40f', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('Div1')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder2.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub


    ' WHOLE PERFORMANCE PER FUND TYPE

    Sub MooePerformance()

        Dim dt As DataTable = PlanningToolAFD.GetPerformanceFundAllOffice1(ddlYear.SelectedItem.Text, "co")
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Remaining ', " + rows("Obligated").ToString() + "],")
                sb.Append(" [' Obligated ', " + rows("Remaining").ToString() + "],")
                sb.Append(" [' Disbursed ', " + rows("Disbursed").ToString() + "],")
                sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'MOOE Obligated',  pieHole: 0.5, colors:['#3498db', '#2980b9', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('Mooe')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder4.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub

    Sub PSPerformance()

        Dim dt As DataTable = PlanningToolAFD.GetPerformanceFundAllOffice2(ddlYear.SelectedItem.Text, "co")
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Remaining ', " + rows("Obligated").ToString() + "],")
                sb.Append(" [' Obligated ', " + rows("Remaining").ToString() + "],")
                sb.Append(" [' Disbursed ', " + rows("Disbursed").ToString() + "],")
                sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'PS Obligated',  pieHole: 0.5, colors:['#2ecc71', '#27ae60', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('pss')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder5.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub

    Sub CoPerformance()

        Dim dt As DataTable = PlanningToolAFD.GetPerformanceFundAllOffice3(ddlYear.SelectedItem.Text, "co")
        Dim sb As New StringBuilder


        Try

            sb.Append("<script type='text/javascript'>  google.load('visualization', '1', {packages: ['corechart']});</script>  " & _
                      "  <script type='text/javascript'>    " & _
                      "  function drawChart() {   var data = google.visualization.arrayToDataTable([    " & _
                      "  ['Type', 'TotalAmounts'],")
            For Each rows In dt.Rows
                sb.Append(" [' Remaining ', " + rows("Obligated").ToString() + "],")
                sb.Append(" [' Obligated ', " + rows("Remaining").ToString() + "],")
                sb.Append(" [' Disbursed ', " + rows("Disbursed").ToString() + "],")
                sb.Append(" [' Release ', " + rows("Release").ToString() + "] ")

            Next
            sb.Append(" ]);")
            sb.Append(" var options = { title: 'Allocated Amounts',  pieHole: 0.4, colors:['#d35400', '#f1c40f', '#f39c12', '#f39c12']  };   ")
            sb.Append(" var chart = new google.visualization.PieChart(document.getElementById('co')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder6.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub



    ' Responsibility Center

    Sub GetResponsibilityComparative()

        Dim dt As DataTable = PlanningToolAFD.ComparativeResponsibilityCenter(ddlYear.SelectedItem.Text, "Central Office")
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
            sb.Append(" var options = { title: 'Obligated Amounts Per Responsibility Center in Environment Management Bureau Central Office', colors:['#9b59b6' ],  bar: {groupWidth: '80%'}, height: 1200  };   ")
            sb.Append(" var chart = new google.visualization.BarChart(document.getElementById('barchart_values')); " & _
                      "   chart.draw(data, options); }    " & _
                      "  google.setOnLoadCallback(drawChart); " & _
                      "   </script>")

            PlaceHolder3.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub












    Sub GetAmounts()

        Dim ga As New PlanningToolAFD
        ga = PlanningToolAFD.ALLAMOUNT(ddlYear.SelectedItem.Text)
        TotalAmount.Text = "Budget for this Year: <b>" + ga.Setme.ToString + "<b/>"

        Dim o As New PlanningToolAFD
        o = PlanningToolAFD.ObligatedAmount(ddlYear.SelectedItem.Text)
        Obligated.Text = "Obligation:&nbsp; <b>" + o.Setme.ToString + "<b/>"

        Dim d As New PlanningToolAFD
        d = PlanningToolAFD.DisbursedAmount(ddlYear.SelectedItem.Text)
        Disbursed.Text = "Disburment:&nbsp; <b>" + d.Setme.ToString + "<b/>"

        Dim r As New PlanningToolAFD
        r = PlanningToolAFD.ReleaseAmount(ddlYear.SelectedItem.Text)
        Releases.Text = "Release:&nbsp; <b>" + r.Setme.ToString + "<b/>"


        If String.IsNullOrEmpty(TotalAmount.Text) Then
            TotalAmount.Text = "0.00"
            Obligated.Text = "0.00"
            Disbursed.Text = "0.00"
            Releases.Text = "0.00"
        End If



    End Sub


    Sub GetAllocatedGrid()

        Dim gag As New PlanningToolAFD
        Dim ds As DataSet = gag.GetAllocatedGrid(ddlYear.SelectedItem.Text)
        GridView1.DataSource = ds.Tables(0)
        GridView1.DataBind()

    End Sub

End Class
