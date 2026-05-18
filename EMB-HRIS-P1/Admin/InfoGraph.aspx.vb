
Imports System.Data

Partial Class Admin_InfoGraph
    Inherits System.Web.UI.Page


    '<!------------- OnLoad Page ---------------------> 
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        If Not Page.IsPostBack Then

            ApplicationAccess()
            ViewRegionalOffice()
            RegionalBinds()



            lblAppointment.Text = Me.ddlApointments.SelectedItem.Text + " Number of recruited employees for each year."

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

    '<!------------- Bind Regional Office ---------------------> 
    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        ddlRegionalOffice.SelectedValue = RegionalOffice

        If RegionalOffice = "CO" Then
            ddlRegionalOffice.Visible = True
        Else
            ddlRegionalOffice.Visible = False
        End If

    End Sub

    '<!------------- Regional Office Filtering ---------------------> 
    Protected Sub ddlRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRegionalOffice.SelectedIndexChanged
        RegionalBinds()
    End Sub


    '<!------------- Bind Data ---------------------> 
    Sub RegionalBinds()
        ChartsGender()
        DonutAppointment()
        YearlyRecruitment()
        ChartBloodTypes()
        CompareReligion()
        CompareCivilStatus()
        ReadLoyal()
        CompareEthnicity()
        CompareCountry()
    End Sub






    '<!------------- Pie Chart for Gender ---------------------> 
    Sub ChartsGender()

        Dim dt As DataTable = Dashboard.CompareGender(ddlRegionalOffice.SelectedValue)
        Dim sb As New StringBuilder

        Try

            For Each rows As DataRow In dt.Rows

                sb.Append(" {label: 'Female', value: " + rows("Female").ToString() + " },  ")
                sb.Append(" {label: 'Male', value: " + rows("Male").ToString() + " },  ")

            Next

            PlaceHolder1.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try



    End Sub

    '<!------------- Donut Chart for Appointment ---------------------> 
    Sub DonutAppointment()


        Dim dt As DataTable = Dashboard.CompareAppointment(ddlRegionalOffice.SelectedValue)
        Dim sb As New StringBuilder

        Try

            For Each rows As DataRow In dt.Rows

                sb.Append(" {label: 'Regular', value: " + rows("RegCount").ToString() + " },  ")
                sb.Append(" {label: 'Contractual', value: " + rows("ConCount").ToString() + " },  ")
                sb.Append(" {label: 'Consultant', value: " + rows("CosCount").ToString() + " },  ")

            Next

            PlaceHolder2.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            sb.Clear()
        End Try

    End Sub

    '<!------------- Pie Chart Bloodtypes ---------------------> 
    Sub ChartBloodTypes()

        Dim dt As DataTable = Dashboard.BloodTypesCounter(ddlRegionalOffice.SelectedValue)
        Dim sb As New StringBuilder

        Try

            For Each rows As DataRow In dt.Rows
                sb.Append(" {label: '" + rows("BloodType").ToString + "', value: " + rows("BloodCount").ToString + " },  ")
            Next

            PlaceHolder4.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            dt.Dispose()
            sb.Clear()
        End Try

    End Sub


    '<!------------- Donut Chart Religions ---------------------> 
    Sub CompareReligion()


        Dim dt As DataTable = Dashboard.ReligionCounter(ddlRegionalOffice.SelectedValue)
        Dim sb As New StringBuilder

        Try

            For Each rows As DataRow In dt.Rows
                sb.Append(" {label: '" + rows("Religion").ToString + "', value: " + rows("RelgionCount").ToString + " },  ")
            Next


            PlaceHolder5.Controls.Add(New Literal() With {.Text = sb.ToString()})

        Catch ex As Exception

        Finally
            dt.Dispose()
            sb.Clear()
        End Try

    End Sub


    '<!------------- Line Chart for Yearly Recruitment ---------------------> 
    Sub YearlyRecruitment()


        Dim sb As New StringBuilder

        If ddlApointments.SelectedItem.Text = "Regular" Then
            Dim dt As DataTable = Dashboard.YearlyRecruitment(ddlRegionalOffice.SelectedValue.ToString)

            For Each rows As DataRow In dt.Rows

                sb.Append(" {y: '" + rows("Yearly").ToString + "', item1: " + rows("Regular").ToString + " },")

            Next
        ElseIf ddlApointments.SelectedItem.Text = "Contractual" Then

            Dim dt As DataTable = Dashboard.YearlyRecruitmentContract(ddlRegionalOffice.SelectedValue.ToString)
            For Each rows As DataRow In dt.Rows

                sb.Append(" {y: '" + rows("Yearly").ToString + "', item1: " + rows("Contractual").ToString + " },")

            Next
        End If



        PlaceHolder3.Controls.Add(New Literal() With {.Text = sb.ToString()})


    End Sub


    '<!------------- Column Chart for CivilStatus ---------------------> 
    Sub CompareCivilStatus()

        Dim dt As DataTable = Dashboard.CivilStatusCount()

        Dim sb As New StringBuilder
        sb.Append("<script type='text/javascript'>")
        sb.Append(" google.load('visualization', '1', {packages:['corechart']}); " &
                    " google.setOnLoadCallback(drawChart); " &
                    "  function drawChart() { " &
                    "  var data = google.visualization.arrayToDataTable([['Civil Status', 'Single', 'Married', 'Widowed', 'Separated', 'Others'],")

        Dim count As Integer = dt.Rows.Count - 1
        For i As Integer = 0 To count
            If count = i Then
                sb.Append("['Civil Status', " + dt.Rows(i)("Single").ToString() + ", " + dt.Rows(i)("Married").ToString() + "," + dt.Rows(i)("Widowed").ToString() + "," + dt.Rows(i)("Separated").ToString() + "," + dt.Rows(i)("Others").ToString() + "]")
            Else
                sb.Append("['Civil Status', " + dt.Rows(i)("Single").ToString() + "," + dt.Rows(i)("Married").ToString() + "," + dt.Rows(i)("Widowed").ToString() + "," + dt.Rows(i)("Separated").ToString() + "," + dt.Rows(i)("Others").ToString() + "],")
            End If
        Next
        sb.Append("]);")
        sb.Append(" var options = { title: ' ', hAxis: {title: ' ',  titleTextStyle: {color: '#333'}}, vAxis: {minValue: 0} };")

        sb.Append(" var chart = new google.visualization.ColumnChart(document.getElementById('barchart_material')); chart.draw(data, options); }")
        sb.Append(" </script> ")

        PlaceHolder6.Controls.Add(New Literal() With {.Text = sb.ToString()})

    End Sub


    '<!------------- Dec 12, 2017 table View for ---------------------> 
    Sub ReadLoyal()
        ' Dec 13, 2017  Updated

        If Me.Appointment.SelectedItem.Text = "Regular" Then
            GVTopusers.Visible = True
            GVTopusersContract.Visible = False
            GVTopusers.DataSource = Dashboard.MostLoyal(ddlRegionalOffice.SelectedValue)
            GVTopusers.DataBind()
        Else
            GVTopusersContract.Visible = True
            GVTopusers.Visible = False
            GVTopusersContract.DataSource = Dashboard.MostLoyalContract(ddlRegionalOffice.SelectedValue)
            GVTopusersContract.DataBind()
        End If


    End Sub


    ' Dec 12, 2017 
    Protected Sub GVTopusers_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then

            Dim yr As Integer = DateDiff(DateInterval.Year, Convert.ToDateTime(e.Row.Cells(3).Text), Now) - 1
            Dim month As Integer = DateDiff(DateInterval.Month, Convert.ToDateTime(e.Row.Cells(3).Text), Now) Mod 12
            Dim day As Integer = DateDiff(DateInterval.Day, Convert.ToDateTime(e.Row.Cells(3).Text), Now) Mod 30 - 10
            If yr.ToString.Contains("-1") Then
                yr = 0
            End If
            e.Row.Cells(3).Text = (yr + 1) & " Years, " & month & " Months "

            If e.Row.Cells(2).Text = "Regular" Then
                e.Row.Cells(2).Text = "<span class='badge bg-blue'>Regular</span>"
            Else
                e.Row.Cells(2).Text = "<span class='badge bg-green'>Contractual</span>"
            End If

        End If


    End Sub


    '<!------------- Column Chart for CivilStatus ---------------------> 
    Sub CompareEthnicity()

        Dim dt As DataTable = Dashboard.CountEthnicity(ddlRegionalOffice.SelectedValue)
        Dim sb As New StringBuilder
        For Each rows As DataRow In dt.Rows

            sb.Append(" {y: '" + rows("Ethnicity").ToString + "', a: " + rows("EthnicityCount").ToString + "}, ")

        Next
        PlaceHolder7.Controls.Add(New Literal() With {.Text = sb.ToString()})


    End Sub

    '<!------------- Column Chart for CivilStatus ---------------------> 
    Sub CompareCountry()

        Dim dt As DataTable = Dashboard.CountCountry(ddlRegionalOffice.SelectedValue)
        Dim sb As New StringBuilder
        For Each rows As DataRow In dt.Rows

            sb.Append(" {y: '" + rows("Country").ToString + "', a: " + rows("CountCountry").ToString + "}, ")

        Next
        PlaceHolder8.Controls.Add(New Literal() With {.Text = sb.ToString()})


    End Sub


    '<!------------- Filter Years in Service  ---------------------> 
    Protected Sub Appointment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Appointment.SelectedIndexChanged
        RegionalBinds()
    End Sub


    '<!------------- Filter Recruitment  ---------------------> 
    Protected Sub ddlApointments_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlApointments.SelectedIndexChanged
        RegionalBinds()
        lblAppointment.Text = Me.ddlApointments.SelectedItem.Text + " Number of recruited employees for each year."


    End Sub




End Class
