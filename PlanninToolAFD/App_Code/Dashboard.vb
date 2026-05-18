Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class PlanningToolAFD

    Private Shared Connection As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString





    ' Get Set
    Private _Setme As String
    Public Property Setme() As String
        Get
            Return _Setme
        End Get
        Set(value As String)
            _Setme = value
        End Set
    End Property

    ' Get Set
    Private _Setme1 As Decimal
    Public Property Setme1() As Decimal
        Get
            Return _Setme1
        End Get
        Set(value As Decimal)
            _Setme1 = value
        End Set
    End Property

    ' Fund Types
    Private _MOOE As String
    Private _CO As String
    Private _PS As String

    ' Fund Types 
    Public Property MOOE() As String
        Get
            Return _MOOE
        End Get
        Set(value As String)
            _MOOE = value
        End Set
    End Property
    Public Property CO() As String
        Get
            Return _CO
        End Get
        Set(value As String)
            _CO = value
        End Set
    End Property
    Public Property PS() As String
        Get
            Return _PS
        End Get
        Set(value As String)
            _PS = value
        End Set
    End Property

    Public Sub New()

    End Sub

    Public Sub New(ByVal Setme As Decimal, ByVal Setme1 As Decimal)
        Me.New()
    End Sub

    ' Main Dash board


    Shared Function ComparativeFund(Year As String, co As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT Type, SUM(TotalAmount) As TotalAmounts FROM OfficeObligation WHERE DATEPART(YEAR, ObligationDate)=@Year AND Office=@Office GROUP BY Type"


        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@Office", co.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function ComparativeResponsibilityCenter(Year As String, co As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT RCenter, SUM(TotalAmount) As ObligatedAmounts FROM OfficeObligationAdvance INNER JOIN OfficeObligation ON OfficeObligation.guid=OfficeObligationAdvance.OfficeObligationguid  WHERE DATEPART(YEAR, ObligationDate)=@Year AND Office=@CO GROUP BY RCenter"
         
        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@CO", co.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function ChargedAllocatedAmounts(Year As String, co As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = " SELECT (SELECT SUM(Total) FROM WorkPlan WHERE WPYear=@Year) As Total, SUM(TotalAmount) AS obl, SUM(DisAmount) AS dis, SUM(RelAmount) As rel FROM " & _
                          " OfficeObligationAdvance INNER JOIN OfficeObligation ON OfficeObligation.guid=OfficeObligationAdvance.OfficeObligationguid LEFT JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid " & _
                          " LEFT JOIN OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid WHERE OfficeObligation.Office=@CO AND DATEPART(YEAR, ObligationDate)=@Year "

        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@CO", co.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function








    ' Count Obligation


    Shared Function CountExpenses(Type As String, office As String, year As String) As PlanningToolAFD

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*)As counter FROM OfficeObligation WHERE Type=@type AND RCenter=@Rcenter AND DATEPART(YEAR, ObligationDate)=@Year"
        cmd.Parameters.AddWithValue("@Type", Type.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", office.ToString)
        cmd.Parameters.AddWithValue("@Year", year.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ce As New PlanningToolAFD
            While reader.Read

                ce.Setme = reader("counter").ToString

            End While
            Return ce
            con.Close()

        End Using

    End Function



    ' Performance of All 

    Shared Function GetPerformanceFundAllOffice1(year As String, locator As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "	 SELECT	 (SELECT SUM(TotalAmount) FROM OfficeObligation WHERE Type='MOOE' AND DATEPART(YEAR, ObligationDate)=@Year) AS Remaining, " & _
                            "	 (SUM(MOOE) - (SELECT SUM(TotalAmount) FROM OfficeObligation WHERE Type='MOOE' AND DATEPART(YEAR, ObligationDate)=@Year)) As Obligated," & _
                            "	 (SELECT SUM (DisAmountTotal) FROM OfficeDisbursement WHERE ObligationGuid IN " & _
                            "	 (SELECT guid FROM OfficeObligation WHERE Type='MOOE')) AS Disbursed," & _
                            "	 (SELECT SUM (RelAmount) FROM OfficeRelease LEFT JOIN OfficeDisbursement ON OfficeRelease.Disburseguid=OfficeDisbursement.Guid WHERE OfficeDisbursement.ObligationGuid IN " & _
                            "	 (SELECT guid From OfficeObligation WHERE Type='MOOE' )) AS Release" & _
                            "	 FROM WorkPlan WHERE WPYear=@Year AND officelocator=@locator "


        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@locator", locator.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function GetPerformanceFundAllOffice2(year As String, locator As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "	 SELECT	 (SELECT SUM(TotalAmount) FROM OfficeObligation WHERE Type='PS' AND DATEPART(YEAR, ObligationDate)=@Year) AS Remaining, " & _
                            "	 (SUM(MOOE) - (SELECT SUM(TotalAmount) FROM OfficeObligation WHERE Type='PS' AND DATEPART(YEAR, ObligationDate)=@Year)) As Obligated," & _
                            "	 (SELECT SUM (DisAmountTotal) FROM OfficeDisbursement WHERE ObligationGuid IN " & _
                            "	 (SELECT guid FROM OfficeObligation WHERE Type='PS')) AS Disbursed," & _
                            "	 (SELECT SUM (RelAmount) FROM OfficeRelease RIGHT JOIN OfficeDisbursement ON OfficeRelease.Disburseguid=OfficeDisbursement.Guid WHERE OfficeDisbursement.ObligationGuid IN " & _
                            "	 (SELECT guid From OfficeObligation WHERE Type='PS' )) AS Release" & _
                            "	 FROM WorkPlan WHERE WPYear=@Year AND officelocator=@locator "



        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@locator", locator.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function GetPerformanceFundAllOffice3(year As String, locator As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "	 SELECT	 (SELECT SUM(TotalAmount) FROM OfficeObligation WHERE Type='CO' AND DATEPART(YEAR, ObligationDate)=@Year) AS Remaining, " & _
                            "	 (SUM(MOOE) - (SELECT SUM(TotalAmount) FROM OfficeObligation WHERE Type='CO' AND DATEPART(YEAR, ObligationDate)=@Year)) As Obligated," & _
                            "	 (SELECT SUM (DisAmountTotal) FROM OfficeDisbursement WHERE ObligationGuid IN " & _
                            "	 (SELECT guid FROM OfficeObligation WHERE Type='CO')) AS Disbursed," & _
                            "	 (SELECT SUM (RelAmount) FROM OfficeRelease LEFT JOIN OfficeDisbursement ON OfficeRelease.Disburseguid=OfficeDisbursement.Guid WHERE OfficeDisbursement.ObligationGuid IN " & _
                            "	 (SELECT guid From OfficeObligation WHERE Type='CO' )) AS Release" & _
                            "	 FROM WorkPlan WHERE WPYear=@Year AND officelocator=@locator "


        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@locator", locator.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    ' PERFORMANCE of  

    Shared Function MOOPerformance(Year As String, Rcenter As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "  SELECT  (MOOE - SUM(Amount)) As Remaining, SUM(Amount) As Obligated,  SUM(DisAmountTotal) As Disburse, SUM(RelAmount) As Release   "
        cmd.CommandText += "  FROM OfficeObligationAdvance INNER JOIN WorkPlan ON Workplan.OfficeCode=OfficeObligationAdvance.RCenter "
        cmd.CommandText += " LEFT JOIN OfficeDisbursement ON OfficeObligationAdvance.OfficeObligationguid=OfficeDisbursement.ObligationGuid    "
        cmd.CommandText += " LEFT JOIN  OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid   "
        cmd.CommandText += " WHERE Rcenter=@Rcenter AND Type='MOOE'AND DATEPART(YEAR, DateAdded)=@Year AND WPYear=@Year GROUP BY MOOE "
         
        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", Rcenter.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function PSPerformance(Year As String, Rcenter As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT ((SELECT SUM(PS) FROM WorkPlan WHERE WPYear='2017') - SUM(TotalAmount)) As Remaining, SUM(TotalAmount) As Obligated, SUM(DisAmountTotal) As Disburse, SUM(RelAmount) As Release FROM OfficeObligation LEFT JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid LEFT JOIN  OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid  WHERE ResponsibilityCenter=@Rcenter AND Type='PS' AND DATEPART(YEAR, ObligationDate)=@Year"


        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", Rcenter.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function COPerformance(Year As String, Rcenter As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = " SELECT (CO - SUM(TotalAmount)) As Remaining, SUM(TotalAmount) As Obligated, SUM(DisAmountTotal) As Disburse, SUM(RelAmount) As Release  "
        cmd.CommandText += " FROM OfficeObligation"
        cmd.CommandText += " INNER JOIN WorkPlan ON Workplan.OfficeCode=OfficeObligation.ResponsibilityCenter  "
        cmd.CommandText += " LEFT JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid "
        cmd.CommandText += " LEFT JOIN  OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid "
        cmd.CommandText += " WHERE ResponsibilityCenter=@Rcenter AND Type='CO'AND DATEPART(YEAR, ObligationDate)=@Year AND WPYear=@Year GROUP BY CO "

        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", Rcenter.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function MonthlyObligated(Year As String, Rcenter As String) As DataTable

        Dim con As SqlConnection = New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT  DATENAME(MONTH, '1900-' + CAST(DATEPART(MONTH, DateAdded) as varchar(2)) + '-1') Monthly, SUM(Amount) As sumount FROM OfficeObligationAdvance WHERE DATEPART(YEAR, DateAdded)=@Year AND RCenter=@RCenter GROUP BY DATEPART(MONTH, DateAdded)"

        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", Rcenter.ToString)

        cmd.Connection = con

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    ' Get Initial Budgets

    Shared Function ALLAMOUNT(year As String) As PlanningToolAFD

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT SUM(Total) As counter FROM WorkPlan WHERE WPYear=@Year"
        cmd.Parameters.AddWithValue("@Year", year.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ce As New PlanningToolAFD
            While reader.Read

                ce.Setme = reader("counter").ToString

            End While
            Return ce
            con.Close()

        End Using

    End Function

    Shared Function ObligatedAmount(year As String) As PlanningToolAFD

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  SELECT SUM(TotalAmount) As counter FROM OfficeObligationAdvance INNER JOIN OfficeObligation ON OfficeObligation.guid=OfficeObligationAdvance.OfficeObligationguid  WHERE DATEPART(YEAR, ObligationDate)=@Year"
        cmd.Parameters.AddWithValue("@Year", year.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ce As New PlanningToolAFD
            While reader.Read

                ce.Setme = reader("counter").ToString

            End While
            Return ce
            con.Close()

        End Using

    End Function

    Shared Function DisbursedAmount(year As String) As PlanningToolAFD

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  SELECT SUM(DisAmount) As counter FROM OfficeDisbursement WHERE DATEPART(YEAR, DisburseDate )=@Year"
        cmd.Parameters.AddWithValue("@Year", year.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ce As New PlanningToolAFD
            While reader.Read

                ce.Setme = reader("counter").ToString

            End While
            Return ce
            con.Close()

        End Using

    End Function

    Shared Function ReleaseAmount(year As String) As PlanningToolAFD

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "   SELECT SUM(RelAmount) As counter FROM OfficeRelease WHERE DATEPART(YEAR, RelDate)=@Year"
        cmd.Parameters.AddWithValue("@Year", year.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ce As New PlanningToolAFD
            While reader.Read

                ce.Setme = reader("counter").ToString

            End While
            Return ce
            con.Close()

        End Using

    End Function


    '' Table View of Allocated Expenses per Responsibility Center

    Function PerResponsibilityCenter(yr As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RCenter, COUNT(*) as Obligation, SUM(Amount) as Amount FROM OfficeObligation WHERE  DATEPART(yyyy, ObligationDate)=@year AND Office='Central Office' GROUP BY RCenter"
        cmd.Parameters.AddWithValue("@year", yr.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Dim ds As New DataSet
            ds.Tables.Add(dt)
            Return ds
            con.Close()
        End Using

    End Function

    Function PerResponsibilityCenterRO(yr As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RCenter, COUNT(*) as Obligation, SUM(Amount) as Amount FROM OfficeObligation WHERE  DATEPART(yyyy, ObligationDate)=@year AND Office='Regional Office' GROUP BY RCenter"
        cmd.Parameters.AddWithValue("@year", yr.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Dim ds As New DataSet
            ds.Tables.Add(dt)
            Return ds
            con.Close()
        End Using


    End Function

    Function GetAllocatedGrid(year As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeCode, Total, SUM(Amount),	(Total-SUM(Amount)) FROM WorkPlan INNER JOIN OfficeObligationAdvance ON WorkPlan.OfficeCode=RCenter" & _
                            " INNER JOIN OfficeObligation ON OfficeObligation.guid=OfficeObligationAdvance.OfficeObligationguid WHERE DATEPART(YEAR, ObligationDate)=@Year AND WPYear=@Year" & _
                            " GROUP BY OfficeCode, Total, RCenter, WPYear, DATEPART(YEAR, ObligationDate)"
         

         cmd.Parameters.AddWithValue("@Year", year.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Dim ds As New DataSet
            ds.Tables.Add(dt)
            Return ds
            con.Close()
        End Using


    End Function


    Function GetAllocatedGridOffice(year As String, office As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT MOOE, CO, (MOOE + CO) As totalallocation, SUM(TotalAmount) As obligated, SUM(DisAmountTotal) As disburse, SUM(RelAmount) As release FROM WorkPlan " & _
                            " INNER JOIN OfficeObligation ON Workplan.OfficeCode=OfficeObligation.ResponsibilityCenter" & _
                            " LEFT JOIN OfficeDisbursement ON OfficeDisbursement.ObligationGuid=OfficeObligation.guid" & _
                            " LEFT JOIN OfficeRelease ON OfficeRelease.Disburseguid=OfficeDisbursement.guid" & _
                            " WHERE OfficeCode=@office AND DATEPART(YEAR, ObligationDate)=@year AND WPYear=@year Group by mooe, co"
         
        cmd.Parameters.AddWithValue("@year", year.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Dim ds As New DataSet
            ds.Tables.Add(dt)
            Return ds
            con.Close()
        End Using


    End Function



    Shared Function GetObligatedDisbursedReleased(year As String, office As String) As DataTable

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  SELECT SUM(TotalAmount) As ob, SUM(DisAmountTotal) As dis, (SELECT SUM(RelAmount) FROM OfficeRelease WHERE DATEPART(YEAR, RelesDate )=@Year) As rel FROM OfficeObligation INNER JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid WHERE DATEPART(YEAR, ObligationDate)=@Year AND Office=@office"

        cmd.Parameters.AddWithValue("@year", year.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using


    End Function

 

End Class
