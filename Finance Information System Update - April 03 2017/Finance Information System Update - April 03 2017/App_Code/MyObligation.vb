Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Configuration
Imports Microsoft.VisualBasic

Public Class MyObligation

    '' MyObligation Database

    Private _Id As Integer
    Private _GUIDed As String
    Private _Type As String
    Private _ObligationDate As String
    Private _ObligationCN As String
    Private _Amount As String
    Private _FundSource As String
    Private _Expenditure As String
    Private _AmountType As String
    Private _Appropriate As String
    Private _Payee As String
    Private _PRCN As String
    Private _Particulars As String
    Private _Completion As String
    Private _PRDate As String
    Private _abcAmount As String
    Private _RCenter As String
    Private _Appropriation As String
    Private _ExpenseType As String
    Private _DocumentType As String

    ' Multiple Accounts
    Private _id2 As Integer
    Private _OOA As String
    Private _Type1 As String
    Private _RCenter1 As String
    Private _Account1 As String
    Private _Code1 As String
    Private _Amount1 As String

    Private _Region As String
    Private _xCreatedBy As String
    Private _xUpdatedBy As String
    Private _xCreatedDate As String


    Public Property Id() As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property
    Public Property GUIDed() As String
        Get
            Return _GUIDed
        End Get
        Set(value As String)
            _GUIDed = value
        End Set
    End Property
    Public Property Type() As String
        Get
            Return _Type
        End Get
        Set(value As String)
            _Type = value
        End Set
    End Property
    Public Property ObligationDate() As String
        Get
            Return _ObligationDate
        End Get
        Set(value As String)
            _ObligationDate = value
        End Set
    End Property
    Public Property ObligationCN() As String
        Get
            Return _ObligationCN
        End Get
        Set(value As String)
            _ObligationCN = value
        End Set
    End Property
    Public Property Amount() As String
        Get
            Return _Amount
        End Get
        Set(value As String)
            _Amount = value
        End Set
    End Property
    Public Property FundSource() As String
        Get
            Return _FundSource
        End Get
        Set(value As String)
            _FundSource = value
        End Set
    End Property
    Public Property Expenditure() As String
        Get
            Return _Expenditure
        End Get
        Set(value As String)
            _Expenditure = value
        End Set
    End Property
    Public Property Appropriation() As String
        Get
            Return _Appropriation
        End Get
        Set(value As String)
            _Appropriation = value
        End Set
    End Property
    Public Property ExpenseType() As String
        Get
            Return _ExpenseType
        End Get
        Set(value As String)
            _ExpenseType = value
        End Set
    End Property
    Public Property AmountType() As String
        Get
            Return _AmountType
        End Get
        Set(value As String)
            _AmountType = value
        End Set
    End Property
    Public Property Appropriate() As String
        Get
            Return _Appropriate
        End Get
        Set(value As String)
            _Appropriate = value
        End Set
    End Property
    Public Property Payee() As String
        Get
            Return _Payee
        End Get
        Set(value As String)
            _Payee = value
        End Set
    End Property
    Public Property PRCN() As String
        Get
            Return _PRCN
        End Get
        Set(value As String)
            _PRCN = value
        End Set
    End Property
    Public Property Particulars() As String
        Get
            Return _Particulars
        End Get
        Set(value As String)
            _Particulars = value
        End Set
    End Property
    Public Property Completion() As String
        Get
            Return _Completion
        End Get
        Set(value As String)
            _Completion = value
        End Set
    End Property
    Public Property PRDate() As String
        Get
            Return _PRDate
        End Get
        Set(value As String)
            _PRDate = value
        End Set
    End Property
    Public Property abcAmount() As String
        Get
            Return _abcAmount
        End Get
        Set(value As String)
            _abcAmount = value
        End Set
    End Property
    Public Property RCenter() As String
        Get
            Return _RCenter
        End Get
        Set(value As String)
            _RCenter = value
        End Set
    End Property
    Public Property DocumentType() As String
        Get
            Return _DocumentType
        End Get
        Set(value As String)
            _DocumentType = value
        End Set
    End Property

    ' Multiple Expenses 

    Public Property id2() As Integer
        Get
            Return _id2
        End Get
        Set(value As Integer)
            _id2 = value
        End Set
    End Property
    Public Property OOA() As String
        Get
            Return _OOA
        End Get
        Set(value As String)
            _OOA = value
        End Set
    End Property
    Public Property RCenter1() As String
        Get
            Return _RCenter
        End Get
        Set(value As String)
            _RCenter = value
        End Set
    End Property
    Public Property Type1() As String
        Get
            Return _Type1
        End Get
        Set(value As String)
            _Type1 = value
        End Set
    End Property
    Public Property Account1() As String
        Get
            Return _Account1
        End Get
        Set(value As String)
            _Account1 = value
        End Set
    End Property
    Public Property Code1() As String
        Get
            Return _Code1
        End Get
        Set(value As String)
            _Code1 = value
        End Set
    End Property
    Public Property Amount1() As String
        Get
            Return _Amount1
        End Get
        Set(value As String)
            _Amount1 = value
        End Set
    End Property
    Public Property Region() As String
        Get
            Return _Region
        End Get
        Set(value As String)
            _Region = value
        End Set
    End Property
    Public Property xCreatedBy() As String
        Get
            Return _xCreatedBy
        End Get
        Set(value As String)
            _xCreatedBy = value
        End Set
    End Property
    Public Property xUpdatedBy() As String
        Get
            Return _xUpdatedBy
        End Get
        Set(value As String)
            _xUpdatedBy = value
        End Set
    End Property
    Public Property xCreatedDate() As String
        Get
            Return _xCreatedDate
        End Get
        Set(value As String)
            _xCreatedDate = value
        End Set
    End Property

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ToString

    'Insert MyObligation


    Public Sub InsertOB(ByVal ob As MyObligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeObligation(guid, Type, ObligationDate, ObligationCN, TotalAmount, FundSource, Payee, Office, Particulars, DocumentType, CreatedBy, CreatedDate) VALUES(@guid, @Type, @ObligationDate, @ObligationCN, @TotalAmount, @FundSource, @Payee, @Office, @Particulars, @DocumentType, @CreatedBy, getdate()) "
        cmd.Parameters.AddWithValue("@guid", ob.GUIDed.ToString)
        cmd.Parameters.AddWithValue("@Type", ob.Type.ToString)
        cmd.Parameters.AddWithValue("@ObligationDate", ob.ObligationDate.ToString)
        cmd.Parameters.AddWithValue("@ObligationCN", ob.ObligationCN.ToString)
        cmd.Parameters.AddWithValue("@TotalAmount", ob.Amount.ToString.ToString)
        cmd.Parameters.AddWithValue("@FundSource", ob.FundSource.ToString)
        cmd.Parameters.AddWithValue("@Payee", ob.Payee.ToString)
        cmd.Parameters.AddWithValue("@Office", ob.Region.ToString)
        cmd.Parameters.AddWithValue("@Particulars", ob.Particulars.ToString)
        cmd.Parameters.AddWithValue("@DocumentType", ob.DocumentType.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", ob.xCreatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub

    Sub UpdtExtraAcc2(ByVal oo As MyObligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeObligation SET Amount=@Amount WHERE GUIDs=@GUIDs "
        cmd.Parameters.AddWithValue("@GUIDs", oo.GUIDed.ToString)
        cmd.Parameters.AddWithValue("@Amount", oo.Amount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    ' MULTIPLE EXPENSES

    Shared Sub InsertMultipleExpense(obligationguid As String, Type As String, RCenter As String, Appropriation As String, ExpenseType As String, Amount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeObligationAdvance(OfficeObligationguid, Type, RCenter, Appropriation, ExpenseCode, Amount) VALUES (@OfficeObligationguid, @Type, @RCenter, @Appropriation, @ExpenseCode, @Amount) "
        cmd.Parameters.AddWithValue("@OfficeObligationguid", obligationguid.ToString)
        cmd.Parameters.AddWithValue("@Type", Type.ToString)
        cmd.Parameters.AddWithValue("@RCenter", RCenter.ToString)
        cmd.Parameters.AddWithValue("@Appropriation", Appropriation.ToString)
        cmd.Parameters.AddWithValue("@ExpenseCode", ExpenseType.ToString)
        cmd.Parameters.AddWithValue("@Amount", Amount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function ViewExtra(OfficeObligationguid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligationAdvance.*,  ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriationz, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligationAdvance INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Appropriation INNER JOIN OfficeAccount ON UACSs=ExpenseCode WHERE OfficeObligationAdvance.OfficeObligationguid=@OfficeObligationguid "
        cmd.Parameters.AddWithValue("@OfficeObligationguid", OfficeObligationguid.ToString)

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





    ' "SELECT * FROM OfficeObligation INNER JOIN OfficeAccount ON UACSs=AmountType ORDER By CreatedDate DESC"

    Public Function ViewOB() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts) AS ExpenseType FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType ORDER By CreatedDate DESC"
        '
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



    Shared Function getObligationProfile(ByVal GUIDed As String) As MyObligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM OfficeObligation WHERE guid=@guid "
        cmd.Parameters.AddWithValue("@guid", GUIDed.ToString)

        Using con
            con.Open()
            Dim rds As SqlDataReader = cmd.ExecuteReader
            Dim Go As New MyObligation
            While rds.Read

                Go.GUIDed = rds("guid").ToString
                Go.Payee = rds("Payee").ToString
                Go.Type = rds("Type").ToString
                Go.ObligationDate = rds("ObligationDate").ToString
                Go.ObligationCN = rds("ObligationCN").ToString
                Go.Amount = rds("TotalAmount").ToString
                Go.FundSource = rds("FundSource").ToString
                Go.Particulars = rds("Particulars").ToString
                Go.DocumentType = rds("DocumentType").ToString
                Go.xCreatedBy = rds("CreatedBy").ToString
                Go.xCreatedDate = rds("CreatedDate").ToString
                Go.xUpdatedBy = rds("UpdatedDate").ToString

            End While
            Return Go

            con.Close()
        End Using

    End Function


    Public Function ViewDisburse(ObligationGuid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT id, DisburseDate, DisburseCN, DisAmount, DisLessAmount FROM OfficeDisbursement WHERE  ObligationGuid=@ObligationGuid ORDER BY CreatedDate "
        cmd.Parameters.AddWithValue("@ObligationGuid", ObligationGuid.ToString)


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


    'SELECT * FROM OfficeObligation WHERE ObligationDate LIKE '%' + @ObligationDate + '%' OR Appropriate LIKE '%' + @Appropriation + '%' OR ObligationCN LIKE '%' + @ObligationCN + '%' OR Payee LIKE '%' + @Payee + '%' OR PRCN LIKE '%' + @PRCN + '%' OR Expenditure LIKE '%' + @Expenditure + '%'  

    Function Search(ByVal sg As String, ByVal sv As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation,  ISNULL(ISNULL(ISNULL(Accounts, SubAccounts),SpecificAccounts),SpecificSubAccounts) AS ExpenseType FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType   WHERE OfficeObligation.Office=@Office"
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += "  AND (ObligationDate LIKE '%' + @Search + '%' OR Appropriate LIKE '%' + @Search + '%' OR ObligationCN LIKE '%' + @Search + '%' OR Payee LIKE '%' + @Search + '%' OR Expenditure LIKE '%' + @Search + '%' OR RCenter LIKE '%' + @Search + '%')"

        End If
        cmd.CommandText += " ORDER BY ObligationDate DESC"
        cmd.Parameters.AddWithValue("@Search", sg.ToString)
        cmd.Parameters.AddWithValue("@Office", sv.ToString)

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








    ' For Disbursements



    '"SELECT OfficeObligation.GUIDs, OfficeObligation.ObligationDate, OfficeObligation.ObligationCN, OfficeObligation.Amount, OfficeObligation.Payee, OfficeDisbursement.DisAmount FROM OfficeDisbursement INNER JOIN OfficeObligation ON OfficeDisbursement.ObligationGuid = OfficeObligation.GUIDs"




    Function SearchDisburement(ByVal sg As String, ByVal sm As String, type As String, year As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.guid, ObligationDate, Type, TotalAmount, ObligationCN, FundSource,  OfficeObligation.Payee AS PayeeName,  DisburseDate, DisburseCN, DisAmountTotal FROM OfficeObligation  LEFT JOIN VWDisbursementlatest ON OfficeObligation.guid = ObligationGuid WHERE OfficeObligation.Office=@Office "
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += " AND (ObligationCN LIKE '%' + @Search + '%' OR ObligationDate LIKE '%' + @Search + '%' OR TotalAmount LIKE '%' + @Search + '%' OR  FundSource LIKE '%' + @Search + '%' OR OfficeObligation.Payee LIKE '%' + @Search + '%' )"
        End If
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type=@Type)"
        End If
        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND (DATEPART(YEAR, ObligationDate)=@Year)"
        End If

        cmd.CommandText += " ORDER BY DisburseDate DESC"

        cmd.Parameters.AddWithValue("@Search", sg.ToString)
        cmd.Parameters.AddWithValue("@Office", sm.ToString)
        cmd.Parameters.AddWithValue("@Type", type.ToString)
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





    '' TOTAL


    Private _mooecount As Decimal
    Public Property mooecount() As Decimal
        Get
            Return _mooecount
        End Get
        Set(value As Decimal)
            _mooecount = value
        End Set
    End Property
    Private _pscount As Decimal
    Public Property pscount() As Decimal
        Get
            Return _pscount
        End Get
        Set(value As Decimal)
            _pscount = value
        End Set
    End Property
    Private _cocount As Decimal
    Public Property cocount() As Decimal
        Get
            Return _cocount
        End Get
        Set(value As Decimal)
            _cocount = value
        End Set
    End Property





    ' Multiple PR Codes

    Private _pid As Integer
    Private _pOfficeObligationguid As String
    Private _pPRguid As String
    Private _pPRDate As String
    Private _pPRControlNumber As String
    Private _pABCAmount As String

    Public Property pid() As Integer
        Get
            Return _pid
        End Get
        Set(value As Integer)
            _pid = value
        End Set
    End Property

    Public Property pOfficeObligationguid() As String
        Get
            Return _pOfficeObligationguid
        End Get
        Set(value As String)
            _pOfficeObligationguid = value
        End Set
    End Property

    Public Property pPRguid() As String
        Get
            Return _pPRguid
        End Get
        Set(value As String)
            _pPRguid = value
        End Set
    End Property


    Public Property pPRDate() As String
        Get
            Return _pPRDate
        End Get
        Set(value As String)
            _pPRDate = value
        End Set
    End Property

    Public Property pPRControlNumber() As String
        Get
            Return _pPRControlNumber
        End Get
        Set(value As String)
            _pPRControlNumber = value
        End Set
    End Property

    Public Property pABCAmount() As String
        Get
            Return _pABCAmount
        End Get
        Set(value As String)
            _pABCAmount = value
        End Set
    End Property



    Function ViewMultiplePR(OfficeObligationguid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeObligationPRAdvance WHERE OfficeObligationguid=@OfficeObligationguid"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", OfficeObligationguid.ToString)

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







    Shared Function GetObligationguid(Guid As String) As MyObligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT OfficeObligation.guid, OfficeDisbursement.Guid FROM OfficeObligation INNER JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid  WHERE OfficeDisbursement.Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ds As New MyObligation
            While reader.Read
                ds.GUIDed = reader("guid").ToString
            End While
            Return ds
            con.Close()
        End Using

    End Function





    ' Advance Search

    Function AdvanceSearching(search As String, type As String, year As String, RCenter As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  SELECT OfficeObligation.guid, OfficeObligation.ObligationCN, OfficeObligation.Type, OfficeObligation.Payee, OfficeObligationAdvance.Amount,   RCenter, OfficeObligation.ObligationDate FROM OfficeObligation INNER JOIN OfficeObligationAdvance ON OfficeObligation.Guid=OfficeObligationAdvance.OfficeObligationguid WHERE RCenter=@Rcenter "

        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += "  AND (OfficeObligation.Type=@Type) "
        End If

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += "  AND (OfficeObligation.Payee LIKE '%' + @s + '%' OR ObligationCN LIKE '%' + @s + '%') "
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += "  AND (DATEPART(yyyy, ObligationDate)=@Year) "
        End If

        cmd.CommandText += " ORDER BY ObligationDate DESC "

        cmd.Parameters.AddWithValue("@RCenter", RCenter.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Type", type.ToString)
        cmd.Parameters.AddWithValue("@year", year.ToString)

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




    ' Display Expenses

    Function GetExpenses(OfficeObligationguid As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RCenter, Appropriation, ExpenseCode, Amount, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriationz, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligationAdvance INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Appropriation INNER JOIN OfficeAccount ON UACSs=ExpenseCode WHERE OfficeObligationguid=@OfficeObligationguid"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", OfficeObligationguid.ToString)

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

     





End Class
