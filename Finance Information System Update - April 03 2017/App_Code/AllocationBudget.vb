Imports Microsoft.VisualBasic
Imports System.Web.Configuration
Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Data.OleDb


Public Class AllocationBudget

    Private Shared constring As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    ''YearInternal

    Private _guid As String
    Private _OfficeInternalYear As String
    Private _Office As String
    Private _createdby As String
    Private _createdate As String

    Public Property guid() As String
        Get
            Return _guid
        End Get
        Set(value As String)
            _guid = value
        End Set
    End Property
    Public Property OfficeInternalYear() As String
        Get
            Return _OfficeInternalYear
        End Get
        Set(value As String)
            _OfficeInternalYear = value
        End Set
    End Property
    Public Property Office() As String
        Get
            Return _Office
        End Get
        Set(value As String)
            _Office = value
        End Set
    End Property
    Public Property createdby() As String
        Get
            Return _createdby
        End Get
        Set(value As String)
            _createdby = value
        End Set
    End Property
    Public Property createdate() As String
        Get
            Return _createdate
        End Get
        Set(value As String)
            _createdate = value
        End Set
    End Property


    Private _UACS As String
    Private _Accounts As String
    Private _SubAccounts As String
    Private _SpecificAccounts As String
    Private _SpecificSubAccounts As String
    Private _type As String

    Public Property UACS() As String
        Get
            Return _UACS
        End Get
        Set(value As String)
            _UACS = value
        End Set
    End Property
    Public Property Accounts() As String
        Get
            Return _Accounts
        End Get
        Set(value As String)
            _Accounts = value
        End Set
    End Property
    Public Property SubAccounts() As String
        Get
            Return _SubAccounts
        End Get
        Set(value As String)
            _SubAccounts = value
        End Set
    End Property
    Public Property SpecificAccounts() As String
        Get
            Return _SpecificAccounts
        End Get
        Set(value As String)
            _SpecificAccounts = value
        End Set
    End Property
    Public Property SpecificSubAccounts() As String
        Get
            Return _SpecificSubAccounts
        End Get
        Set(value As String)
            _SpecificSubAccounts = value
        End Set
    End Property
    Public Property type() As String
        Get
            Return _type
        End Get
        Set(value As String)
            _type = value
        End Set
    End Property

    Function ViewAllocationYear(office As String) As DataSet

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeInternalYear.*, OfficeFundSource.FundSource FROM OfficeInternalYear INNER JOIN OfficeFundSource ON OfficeInternalYear.FundCode=OfficeFundSource.Code WHERE OfficeInternalYear.Office=@Office ORDER BY InternalYear DESC"
        cmd.Parameters.AddWithValue("@Office", office.ToString)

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


    Private _iYear As String
    Public Property iYear() As String
        Get
            Return _iYear
        End Get
        Set(ByVal value As String)
            _iYear = value
        End Set
    End Property

    Private _iFund As String
    Public Property iFund() As String
        Get
            Return _iFund
        End Get
        Set(ByVal value As String)
            _iFund = value
        End Set
    End Property


    Shared Function GetAllocationYearData(guid As String) As AllocationBudget
        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeInternalYear WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim a As New AllocationBudget
            While reader.Read

                a.iYear = reader("InternalYear").ToString
                a.iFund = reader("FundCode").ToString

            End While
            Return a
            con.Close()
        End Using


    End Function



    Function ViewObjectsCodes(search As String, type As String, classification As String) As DataSet
        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Classification, UACSs, ISNULL(ISNULL(ISNULL(Accounts,  + SubAccounts),  + SpecificAccounts), + SpecificSubAccounts)  AS At FROM OfficeAccount   WHERE Type=@Type"
        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND UACSs LIKE '%' + @s + '%'   "
        End If 
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND type=@type "
        End If
        If Not String.IsNullOrEmpty(classification.ToString) Then
            cmd.CommandText += " AND Classification=@Classification   "
        End If

        cmd.CommandText += " ORDER BY ID"

        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@type", type.ToString)
        cmd.Parameters.AddWithValue("@Classification", classification.ToString)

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


    Function DeductionObjectsCodes(types As String) As DataSet
        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs,  ISNULL(ISNULL(ISNULL(Accounts,  + SubAccounts),  + SpecificAccounts), + SpecificSubAccounts) AS At FROM OfficeAccount   WHERE Type=@Type"

        cmd.CommandText += " ORDER BY ID"
        cmd.Parameters.AddWithValue("@Type", types.ToString)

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




    Function ViewExpenditureCodes() As DataSet
        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACS, ISNULL(ISNULL(ISNULL(Expend,  Program),    SubProgram), SpecificProgram) AS Description FROM [dbo].[OfficeExpenditure]"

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


    Sub InsertNewCode(inc As AllocationBudget)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeAccount(UACSs, Accounts, SubAccounts, SpecificAccounts, SpecificSubAccounts, type) VALUES (@UACSs, @Accounts, @SubAccounts, @SpecificAccounts, @SpecificSubAccounts, @type)"
        cmd.Parameters.AddWithValue("@UACSs", inc.UACS.ToString)
        cmd.Parameters.AddWithValue("@Accounts", inc.Accounts.ToString)
        cmd.Parameters.AddWithValue("@SpecificAccounts", inc.SpecificAccounts.ToString)
        cmd.Parameters.AddWithValue("@SpecificSubAccounts", inc.SpecificSubAccounts.ToString)
        cmd.Parameters.AddWithValue("@type", inc.type.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Function FilterObjectsCodes(filter As String) As DataSet
        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, Accounts, SubAccounts, SpecificAccounts, SpecificSubAccounts, type FROM OfficeAccount"
        If Not String.IsNullOrEmpty(filter.ToString) Then
            cmd.CommandText += " WHERE type LIKE '%' + @s + '%' "
        End If
        cmd.CommandText += " ORDER BY ID"
        cmd.Parameters.AddWithValue("@s", filter.ToString)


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


    ' INSERT NEW YEAR

    Shared Sub InsertUACSAllocation(guid As String, guidyear As String, Accounts As String, UACScode As String, FundingType As String, AmountAllocated As Decimal, createdby As String, createddate As String)
        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeInternalAllocation(guid, guidyear, Accounts, UACScode, FundingType, AmountAllocated, createdby, createdate) VALUES (@guid, @guidyear, @Accounts, @UACScode, @FundingType, @AmountAllocated, @createdby, @createdate)"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@guidyear", guidyear.ToString)
        cmd.Parameters.AddWithValue("@Accounts", Accounts.ToString)
        cmd.Parameters.AddWithValue("@UACScode", UACScode.ToString)
        cmd.Parameters.AddWithValue("@FundingType", FundingType.ToString)
        cmd.Parameters.AddWithValue("@AmountAllocated", AmountAllocated)
        cmd.Parameters.AddWithValue("@createdby", createdby.ToString)
        cmd.Parameters.AddWithValue("@createdate", createddate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub InsertNewYear(guid As String, InternalYear As String, Office As String, Fund As String, createdby As String, createdate As String)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeInternalYear(guid, InternalYear, FundCode, Office, createdby, createdate)VALUES(@guid, @InternalYear,  @FundCode, @Office, @createdby, @createdate)"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@InternalYear", InternalYear.ToString)
        cmd.Parameters.AddWithValue("@FundCode", Fund.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@createdby", createdby.ToString)
        cmd.Parameters.AddWithValue("@createdate", createdate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteAllocationYear(id As Integer)


        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeInternalYear WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
    End Sub


    Function GetInternalAllocation(guid As String, search As String) As DataSet

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT OfficeInternalAllocation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeInternalAllocation  INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Appropriation_Code  INNER JOIN OfficeAccount ON UACSs=UACScode WHERE guidyear=@guid"
        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND Appropriation LIKE '%' + @s + '%' OR ExpenseType LIKE '%' + @s + '%'"
        End If
        cmd.CommandText += " ORDER by id"

        cmd.Parameters.AddWithValue("@guid", guid)
        cmd.Parameters.AddWithValue("@s", search)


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

    Function GetInternalAllocationEMB(year As String) As DataSet

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT GUID, OfficeCode, CO, COObligated, MOOE, MOOEObligated, PS, PSObligated, Total FROM WorkPlan WHERE WPYear=@Year ORDER BY OfficeCode"
        cmd.Parameters.AddWithValue("@Year", year)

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

    Shared Sub EditAllocation(office As String, year As String, mooe As Decimal, ps As Decimal, co As Decimal)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE WorkPlan SET MOOE=@mooe, PS=@ps, CO=@co WHERE WPYear=@Year AND OfficeCode=@office"
        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)
        cmd.Parameters.AddWithValue("@MOOE", mooe)
        cmd.Parameters.AddWithValue("@PS", ps)
        cmd.Parameters.AddWithValue("@CO", co.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DeleteWorkPlanOffice(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM WorkPlan WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function GetWPYear(year As String) As AllocationBudget

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OfficeInternalYear WHERE guid=@InternalYear "
        cmd.Parameters.AddWithValue("@InternalYear", year)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ab As New AllocationBudget
            While reader.Read

                ab.type = reader("InternalYear").ToString

            End While
            Return ab
            con.Close()
        End Using

    End Function



    Sub DeleteAllocation(id As Integer)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeInternalAllocation WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditAllocation(guid As String, Account As String, UacsCode As String, FT As String, AA As Decimal)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeInternalAllocation SET Accounts=@Accounts, UACScode=@UACScode, FundingType=@FundingType, AmountAllocated=@AmountAllocated WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@Accounts", Account.ToString)
        cmd.Parameters.AddWithValue("@UACScode", UacsCode.ToString)
        cmd.Parameters.AddWithValue("@FundingType", FT.ToString)
        cmd.Parameters.AddWithValue("@AmountAllocated", AA)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Private _dt As New DataTable
    Public Property dt() As DataTable
        Get
            Return _dt
        End Get
        Set(value As DataTable)
            value = dt
        End Set
    End Property

     
    ' Upload File

    Sub ImportGridView(FilePath As String, Extension As String, Header As String)


        Dim xcel7con As String = ConfigurationManager.ConnectionStrings("Xcel7").ConnectionString 
        xcel7con = String.Format(xcel7con, FilePath, Header)

        Dim con As New OleDbConnection(xcel7con.ToString)
        Dim cmd As New OleDbCommand
        Dim oda As New OleDbDataAdapter()
       
        cmd.Connection = con
         
        Using con
            con.Open()
            Dim dtrow As DataTable
            dtrow = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
            Dim sn As String = dtrow.Rows(0)("TABLE_NAME").ToString()

            con.Close()

            con.Open()

            cmd.CommandText = "SELECT * FROM [" + sn.ToString + "]"
            oda.SelectCommand = cmd
            oda.Fill(dt)

            con.Close()

        End Using


    End Sub



    Shared Sub InsertDBMAllocation(guid As String, Office As String, FundType As String, Appropriation As String, UACS As String, Amount As Decimal)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        '   cmd.CommandText = "SELECT COUNT(*) FROM OfficeInternalAllocation WHERE guidyear=@guidyear"
         
        cmd.Parameters.AddWithValue("@guidyear", guid.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@FundType", FundType.ToString)
        cmd.Parameters.AddWithValue("@Appropriation_Code", Appropriation.ToString)
        cmd.Parameters.AddWithValue("@UACScode", UACS.ToString)
        cmd.Parameters.AddWithValue("@AmountAllocated", Amount)

        Using con
            con.Open()

            ' If cmd.ExecuteScalar > 0 Then
            ' cmd.CommandText = "UPDATE OfficeInternalAllocation SET Appropriation_Code=@Appropriation_Code, UACScode=@UACScode, AmountAllocated=@AmountAllocated WHERE guidyear=@guidyear "
            ' Else
            cmd.CommandText = "INSERT INTO OfficeInternalAllocation(guidyear, Office, FundType, Appropriation_Code, UACScode, AmountAllocated) VALUES(@guidyear, @Office, @FundType, @Appropriation_Code, @UACScode, @AmountAllocated)"
            ' End If

            cmd.ExecuteNonQuery()
            con.Close()

        End Using
         

    End Sub


    Sub DeleteAllocation(guid As String)

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeInternalAllocation WHERE guidyear=@guidyear"
        cmd.Parameters.AddWithValue("@guidyear", guid)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close() 
        End Using 

    End Sub





End Class
