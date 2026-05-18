Imports System.Data.SqlClient
Imports System.Data
Imports System.Configuration
Imports System.Web.Configuration
Imports System.IO
Imports System.Drawing
Imports Microsoft.VisualBasic


Public Class Cashier

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    Private _ID As Integer
    Private _GUID As String
    Private _AccountNo As String
    Private _AccountName As String
    Private _BankName As String
    Private _AccountType As String
    Private _AgencyCode As String
    Private _AreaCode As String
    Private _BankManager As String
    Private _BankManagerDesignation As String
    Private _BankAddress As String
    Private _BankAddressCity As String
    Private _BankManagerTitle As String
    Private _UpdatedBy As String
    Private _UpdatedDate As String
    Private _CreatedBy As String
    Private _CreatedDate As String
    Private _FundCode As String
    Private _Book As String
    Private _NonContinuing As Boolean
    Private _Deposit As Boolean
    Private _Disbursement As Boolean
    Private _Collection As Boolean
    Private _Office As String
    Private _FundSource As String
    Private _FilePath As String
    Private _FileName As String
    Private _FileSize As String

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property 
    Public Property GUID() As String
        Get
            Return _GUID
        End Get
        Set(value As String)
            _GUID = value
        End Set
    End Property
    Public Property AccountNo() As String
        Get
            Return _AccountNo
        End Get
        Set(value As String)
            _AccountNo = value
        End Set
    End Property
    Public Property AccountName() As String
        Get
            Return _AccountName
        End Get
        Set(value As String)
            _AccountName = value
        End Set
    End Property
    Public Property BankName() As String
        Get
            Return _BankName
        End Get
        Set(value As String)
            _BankName = value
        End Set
    End Property
    Public Property AccountType() As String
        Get
            Return _AccountType
        End Get
        Set(value As String)
            _AccountType = value
        End Set
    End Property
    Public Property AgencyCode() As String
        Get
            Return _AgencyCode
        End Get
        Set(value As String)
            _AgencyCode = value
        End Set
    End Property
    Public Property AreaCode() As String
        Get
            Return _AreaCode
        End Get
        Set(value As String)
            _AreaCode = value
        End Set
    End Property
    Public Property BankManager() As String
        Get
            Return _BankManager
        End Get
        Set(value As String)
            _BankManager = value
        End Set
    End Property
    Public Property BankManagerDesignation() As String
        Get
            Return _BankManagerDesignation
        End Get
        Set(value As String)
            _BankManagerDesignation = value
        End Set
    End Property
    Public Property BankAddress() As String
        Get
            Return _BankAddress
        End Get
        Set(value As String)
            _BankAddress = value
        End Set
    End Property
    Public Property BankAddressCity() As String
        Get
            Return _BankAddressCity
        End Get
        Set(value As String)
            _BankAddressCity = value
        End Set
    End Property
    Public Property BankManagerTitle() As String
        Get
            Return _BankManagerTitle
        End Get
        Set(value As String)
            _BankManagerTitle = value
        End Set
    End Property
    Public Property UpdatedBy() As String
        Get
            Return _UpdatedBy
        End Get
        Set(value As String)
            _UpdatedBy = value
        End Set
    End Property
    Public Property UpdatedDate() As String
        Get
            Return _UpdatedDate
        End Get
        Set(value As String)
            _UpdatedDate = value
        End Set
    End Property
    Public Property CreatedBy() As String
        Get
            Return _CreatedBy
        End Get
        Set(value As String)
            _CreatedBy = value
        End Set
    End Property
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(value As String)
            _CreatedDate = value
        End Set
    End Property
    Public Property FundCode() As String
        Get
            Return _FundCode
        End Get
        Set(value As String)
            _FundCode = value
        End Set
    End Property
    Public Property Book() As String
        Get
            Return _Book
        End Get
        Set(value As String)
            _Book = value
        End Set
    End Property
    Public Property NonContinuing() As Boolean
        Get
            Return _NonContinuing
        End Get
        Set(value As Boolean)
            _NonContinuing = value
        End Set
    End Property 
    Public Property Deposit() As Boolean
        Get
            Return _Deposit
        End Get
        Set(value As Boolean)
            _Deposit = value
        End Set
    End Property
    Public Property Disbursement() As Boolean
        Get
            Return _Disbursement
        End Get
        Set(value As Boolean)
            _Disbursement = value
        End Set
    End Property
    Public Property Collection() As Boolean
        Get
            Return _Collection
        End Get
        Set(value As Boolean)
            _Collection = value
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
    Public Property FundSource() As String
        Get
            Return _FundSource
        End Get
        Set(value As String)
            _FundSource = value
        End Set
    End Property


    ' CheckBooks Table

    Private _SerialNoStart As String
    Private _SerialNoEnd As String
    Private _FaceValue As Decimal
    Private _DateReceived As String
     
    Public Property SerialNoStart() As String
        Get
            Return _SerialNoStart
        End Get
        Set(value As String)
            _SerialNoStart = value
        End Set
    End Property 
    Public Property SerialNoEnd() As String
        Get
            Return _SerialNoEnd
        End Get
        Set(value As String)
            _SerialNoEnd = value
        End Set
    End Property 
    Public Property FaceValue() As Decimal
        Get
            Return _FaceValue
        End Get
        Set(value As Decimal)
            _FaceValue = value
        End Set
    End Property 
    Public Property DateReceived() As String
        Get
            Return _DateReceived
        End Get
        Set(value As String)
            _DateReceived = value
        End Set
    End Property


    ' CheckRegistry Table

    Private _GUID1 As String
    Private _AccountName1 As String 
    Private _CheckbookGUID As String
    Private _SerialNo As String
    Private _Status As String
    Private _TransactionDate As String
    Private _VoucherNo As String
    Private _Payee As String
    Private _Particulars As String
    Private _AccountCode As String
    Private _AmountCredited As Decimal
    Private _AmountDebited As Decimal
    Private _AmountNet As Decimal
    Private _AllotmentCode As String
    Private _Tag As Boolean
    Private _DisbursementScheduleGUID As String
    Private _ReleaseGUID As String
    Private _DisbursingOfficer As String
    Private _ObrNo As String

    Public Property GUID1() As String
        Get
            Return _GUID1
        End Get
        Set(value As String)
            _GUID1 = value
        End Set
    End Property
    Public Property AccountName1() As String
        Get
            Return _AccountName1
        End Get
        Set(value As String)
            _AccountName1 = value
        End Set
    End Property
    Public Property CheckbookGUID() As String
        Get
            Return _CheckbookGUID
        End Get
        Set(value As String)
            _CheckbookGUID = value
        End Set
    End Property
    Public Property SerialNo() As String
        Get
            Return _SerialNo
        End Get
        Set(value As String)
            _SerialNo = value
        End Set
    End Property
    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(value As String)
            _Status = value
        End Set
    End Property
    Public Property TransactionDate() As String
        Get
            Return _TransactionDate
        End Get
        Set(value As String)
            _TransactionDate = value
        End Set
    End Property
    Public Property VoucherNo() As String
        Get
            Return _VoucherNo
        End Get
        Set(value As String)
            _VoucherNo = value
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
    Public Property Particulars() As String
        Get
            Return _Particulars
        End Get
        Set(value As String)
            _Particulars = value
        End Set
    End Property
    Public Property AccountCode() As String
        Get
            Return _AccountCode
        End Get
        Set(value As String)
            _AccountCode = value
        End Set
    End Property
    Public Property AmountCredited() As Decimal
        Get
            Return _AmountCredited
        End Get
        Set(value As Decimal)
            _AmountCredited = value
        End Set
    End Property
    Public Property AmountDebited() As Decimal
        Get
            Return _AmountDebited
        End Get
        Set(value As Decimal)
            _AmountDebited = value
        End Set
    End Property
    Public Property AmountNet() As Decimal
        Get
            Return _AmountNet
        End Get
        Set(value As Decimal)
            _AmountNet = value
        End Set
    End Property
    Public Property AllotmentCode() As String
        Get
            Return _AllotmentCode
        End Get
        Set(value As String)
            _AllotmentCode = value
        End Set
    End Property
    Public Property Tag() As Boolean
        Get
            Return _Tag
        End Get
        Set(value As Boolean)
            _Tag = value
        End Set
    End Property
    Public Property DisbursementScheduleGUID() As String
        Get
            Return _DisbursementScheduleGUID
        End Get
        Set(value As String)
            _DisbursementScheduleGUID = value
        End Set
    End Property
    Public Property ReleaseGUID() As String
        Get
            Return _ReleaseGUID
        End Get
        Set(value As String)
            _ReleaseGUID = value
        End Set
    End Property
    Public Property DisbursingOfficer() As String
        Get
            Return _DisbursingOfficer
        End Get
        Set(value As String)
            _DisbursingOfficer = value
        End Set
    End Property
    Public Property ObrNo() As String
        Get
            Return _ObrNo
        End Get
        Set(value As String)
            _ObrNo = value
        End Set
    End Property
    Public Property FilePath() As String
        Get
            Return _FilePath
        End Get
        Set(value As String)
            _FilePath = value
        End Set
    End Property
    Public Property FileName() As String
        Get
            Return _FileName
        End Get
        Set(value As String)
            _FileName = value
        End Set
    End Property
    Public Property FileSize() As String
        Get
            Return _FileSize
        End Get
        Set(value As String)
            _FileSize = value
        End Set
    End Property
    ' NCA 

    Private _TransactionNo As String
    Private _Remarks As String

    Public Property TransactionNo As String
        Get
            Return _TransactionNo
        End Get
        Set(value As String)
            _TransactionNo = value
        End Set
    End Property
    Public Property Remarks As String
        Get
            Return _Remarks
        End Get
        Set(value As String)
            _Remarks = value
        End Set
    End Property

    ' Disbursement Schedule

    Private _NCARecievedGUID As String
    Private _EffectiveDate As String
    Private _ExpirationDate As String
    Private _TransactionGUID As String
    Private _Allocated As Decimal
    Private _CarriedOver As Decimal
    Private _Forwarded As Decimal
    Private _ReturnedtoDBM As Decimal
    Private _Amount As Decimal
    Private _Balancer As Decimal

    Public Property NCARecievedGUID() As String
        Get
            Return _NCARecievedGUID
        End Get
        Set(value As String)
            _NCARecievedGUID = value
        End Set
    End Property
    Public Property EffectiveDate() As String
        Get
            Return _EffectiveDate
        End Get
        Set(value As String)
            _EffectiveDate = value
        End Set
    End Property
    Public Property ExpirationDate() As String
        Get
            Return _ExpirationDate
        End Get
        Set(value As String)
            _ExpirationDate = value
        End Set
    End Property
    Public Property TransactionGUID() As String
        Get
            Return _TransactionGUID
        End Get
        Set(value As String)
            _TransactionGUID = value
        End Set
    End Property
    Public Property Allocated() As Decimal
        Get
            Return _Allocated
        End Get
        Set(value As Decimal)
            _Allocated = value
        End Set
    End Property
    Public Property CarriedOver() As Decimal
        Get
            Return _CarriedOver
        End Get
        Set(value As Decimal)
            _CarriedOver = value
        End Set
    End Property
    Public Property Forwarded() As Decimal
        Get
            Return _Forwarded
        End Get
        Set(value As Decimal)
            _Forwarded = value
        End Set
    End Property
    Public Property ReturnedtoDBM() As Decimal
        Get
            Return _ReturnedtoDBM
        End Get
        Set(value As Decimal)
            _ReturnedtoDBM = value
        End Set
    End Property
    Public Property Amount() As Decimal
        Get
            Return _Amount
        End Get
        Set(value As Decimal)
            _Amount = value
        End Set
    End Property
    Public Property Balancer() As Decimal
        Get
            Return _Balancer
        End Get
        Set(value As Decimal)
            _Balancer = value
        End Set
    End Property

    ' Fund Transfer

    Private _TransactionModule As String
    Private _BankFlow As Integer
    Private _Credited As Decimal
    Private _Debited As Decimal

    Public Property TransactionModule As String
        Get
            Return _TransactionModule
        End Get
        Set(value As String)
            _TransactionModule = value
        End Set
    End Property
    Public Property BankFlow As Integer
        Get
            Return _BankFlow
        End Get
        Set(value As Integer)
            _BankFlow = value
        End Set
    End Property
    Public Property Credited As Decimal
        Get
            Return _Credited
        End Get
        Set(value As Decimal)
            _Credited = value
        End Set
    End Property
    Public Property Debited As Decimal
        Get
            Return _Debited
        End Get
        Set(value As Decimal)
            _Debited = value
        End Set
    End Property
     

    'Other Deposits

    Private _AmountInCash As Decimal
    Private _AmountInCheck As Decimal
    Private _Source As String

    Public Property AmountInCash() As Decimal
        Get
            Return _AmountInCash
        End Get
        Set(value As Decimal)
            _AmountInCash = value
        End Set
    End Property 
    Public Property AmountInCheck() As Decimal
        Get
            Return _AmountInCheck
        End Get
        Set(value As Decimal)
            _AmountInCheck = value
        End Set
    End Property
    Public Property Source() As String
        Get
            Return _Source
        End Get
        Set(value As String)
            _Source = value
        End Set
    End Property

    ' Cash Balance
    Private _Balance As Decimal
    Public Property Balance() As Decimal
        Get
            Return _Balance
        End Get
        Set(value As Decimal)
            _Balance = value
        End Set
    End Property

 




    ' CRUD Controls

    Public Sub InsertBankAccount(iba As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeBankAccounts(GUID, AccountNo, AccountName, BankName, AccountType,  AgencyCode, UpdatedBy, UpdatedDate, CreatedBy, NonContinuing, FundSource, Office ) VALUES(@GUID, @AccountNo, @AccountName, @BankName, @AccountType, @AgencyCode, @UpdatedBy, @UpdatedDate, @CreatedBy, @NonContinuing, @Office)"
        cmd.Parameters.AddWithValue("@GUID", iba.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountNo", iba.AccountNo.ToString)
        cmd.Parameters.AddWithValue("@AccountName", iba.AccountName.ToString)
        cmd.Parameters.AddWithValue("@BankName", iba.BankName.ToString)
        cmd.Parameters.AddWithValue("@AccountType", iba.AccountType.ToString)
        cmd.Parameters.AddWithValue("@AgencyCode", iba.AgencyCode.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", iba.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", iba.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", iba.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@NonContinuing", iba.NonContinuing)
        cmd.Parameters.AddWithValue("@FundSource", iba.FundSource.ToString)
        cmd.Parameters.AddWithValue("@Office", iba.Office.ToString)

        Using con
            con.Open() 
            cmd.ExecuteNonQuery()
            con.Close() 
        End Using
         
    End Sub
     
    Public Sub UpdateBankAccount(iba As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeBankAccounts SET AccountNo=@AccountNo, AccountName=@AccountName, BankName=@BankName, AccountType=@AccountType, AgencyCode=@AgencyCode, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, CreatedBy=@CreatedBy, NonContinuing=@NonContinuing WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", iba.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountNo", iba.AccountNo.ToString)
        cmd.Parameters.AddWithValue("@AccountName", iba.AccountName.ToString)
        cmd.Parameters.AddWithValue("@BankName", iba.BankName.ToString)
        cmd.Parameters.AddWithValue("@AccountType", iba.AccountType.ToString)
        cmd.Parameters.AddWithValue("@AgencyCode", iba.AgencyCode.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", iba.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", iba.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", iba.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@NonContinuing", iba.NonContinuing)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

     

    ' New Bank Accounts

    Public Sub InsertPostBankAccount(ipba As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        Using con
            con.Open()

            cmd.CommandText = "INSERT INTO OfficeBankAccounts(GUID, AccountNo, AccountName, BankName, AccountType, AgencyCode, AreaCode, BankManager, BankManagerDesignation, BankAddress, BankManagerTitle, UpdatedBy, UpdatedDate, CreatedBy, CreatedDate, NonContinuing, FundCode, Book, Deposit, Disbursement, Collection, FundSource, Office) VALUES(@GUID, @AccountNo, @AccountName, @BankName, @AccountType, @AgencyCode, @AreaCode, @BankManager, @BankManagerDesignation, @BankAddress, @BankManagerTitle, @UpdatedBy, @UpdatedDate, @CreatedBy, @CreatedDate, @NonContinuing, @FundCode, @Book, @Deposit, @Disbursement, @Collection, @FundSource, @Office)"

            cmd.Parameters.AddWithValue("@GUID", ipba.GUID.ToString)
            cmd.Parameters.AddWithValue("@AccountName", ipba.AccountName.ToString)
            cmd.Parameters.AddWithValue("@AccountNo", ipba.AccountNo.ToString) 
            cmd.Parameters.AddWithValue("@BankName", ipba.BankName.ToString)
            cmd.Parameters.AddWithValue("@AccountType", ipba.AccountType.ToString) 
            cmd.Parameters.AddWithValue("@AgencyCode", ipba.AgencyCode.ToString) 
            cmd.Parameters.AddWithValue("@NonContinuing", ipba.NonContinuing) 
            cmd.Parameters.AddWithValue("@AreaCode", ipba.AreaCode.ToString) 
            cmd.Parameters.AddWithValue("@BankManager", ipba.BankManager) 
            cmd.Parameters.AddWithValue("@BankManagerDesignation", ipba.BankManagerDesignation.ToString) 
            cmd.Parameters.AddWithValue("@BankAddress", ipba.BankAddress.ToString) 
            cmd.Parameters.AddWithValue("@BankManagerTitle", ipba.BankManagerTitle.ToString) 
            cmd.Parameters.AddWithValue("@UpdatedBy", ipba.UpdatedBy.ToString) 
            cmd.Parameters.AddWithValue("@UpdatedDate", ipba.UpdatedDate.ToString) 
            cmd.Parameters.AddWithValue("@CreatedBy", ipba.CreatedBy.ToString) 
            cmd.Parameters.AddWithValue("@CreatedDate", ipba.CreatedDate.ToString) 
            cmd.Parameters.AddWithValue("@FundCode", ipba.FundCode.ToString) 
            cmd.Parameters.AddWithValue("@Book", ipba.Book.ToString) 
            cmd.Parameters.AddWithValue("@Deposit", ipba.Deposit) 
            cmd.Parameters.AddWithValue("@Disbursement", ipba.Disbursement) 
            cmd.Parameters.AddWithValue("@Collection", ipba.Collection)
            cmd.Parameters.AddWithValue("@FundSource", ipba.FundSource.ToString)
            cmd.Parameters.AddWithValue("@Office", ipba.Office.ToString)

            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Public Sub UpdatePostBankAccount(ipba As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        Using con
            con.Open()

            cmd.CommandText = "UPDATE OfficeBankAccounts SET AccountName=@AccountName, AccountNo=@AccountNo, BankName=@BankName, AccountType=@AccountType, AgencyCode=@AgencyCode, NonContinuing=@NonContinuing, AreaCode=@AreaCode, BankManager=@BankManager, BankManagerDesignation=@BankManagerDesignation, BankAddress=@BankAddress, BankManagerTitle=@BankManagerTitle, UpdatedBy=@UpdatedBy,  UpdatedDate=@UpdatedDate, CreatedBy=@CreatedBy, CreatedDate=@CreatedDate, FundCode=@FundCode, Book=@Book, Deposit=@Deposit, Disbursement=@Disbursement, Collection=@Collection, FundSource=@FundSource WHERE GUID=@GUID "

            cmd.Parameters.AddWithValue("@GUID", ipba.GUID.ToString)
            cmd.Parameters.AddWithValue("@AccountName", ipba.AccountName.ToString)
            cmd.Parameters.AddWithValue("@AccountNo", ipba.AccountNo.ToString)
            cmd.Parameters.AddWithValue("@BankName", ipba.BankName.ToString)
            cmd.Parameters.AddWithValue("@AccountType", ipba.AccountType.ToString)
            cmd.Parameters.AddWithValue("@AgencyCode", ipba.AgencyCode.ToString)
            cmd.Parameters.AddWithValue("@NonContinuing", ipba.NonContinuing)
            cmd.Parameters.AddWithValue("@AreaCode", ipba.AreaCode.ToString)
            cmd.Parameters.AddWithValue("@BankManager", ipba.BankManager)
            cmd.Parameters.AddWithValue("@BankManagerDesignation", ipba.BankManagerDesignation.ToString)
            cmd.Parameters.AddWithValue("@BankAddress", ipba.BankAddress.ToString)
            cmd.Parameters.AddWithValue("@BankManagerTitle", ipba.BankManagerTitle.ToString)
            cmd.Parameters.AddWithValue("@UpdatedBy", ipba.UpdatedBy.ToString)
            cmd.Parameters.AddWithValue("@UpdatedDate", ipba.UpdatedDate.ToString)
            cmd.Parameters.AddWithValue("@CreatedBy", ipba.CreatedBy.ToString)
            cmd.Parameters.AddWithValue("@CreatedDate", ipba.CreatedDate.ToString)
            cmd.Parameters.AddWithValue("@FundCode", ipba.FundCode.ToString)
            cmd.Parameters.AddWithValue("@Book", ipba.Book.ToString)
            cmd.Parameters.AddWithValue("@Deposit", ipba.Deposit)
            cmd.Parameters.AddWithValue("@Disbursement", ipba.Disbursement)
             cmd.Parameters.AddWithValue("@Collection", ipba.Collection)
            cmd.Parameters.AddWithValue("@FundSource", ipba.FundSource.ToString)

            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub



    Function ViewBankAccounts(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeBankAccounts.*, CashBalance  FROM OfficeBankAccounts LEFT JOIN vwBankAccountBalance ON vwBankAccountBalance.AccountName=OfficeBankAccounts.AccountName WHERE Office=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then

            cmd.CommandText += " AND (OfficeBankAccounts.BankName LIKE '%' + @s + '%' OR OfficeBankAccounts.AgencyCode LIKE '%' + @s + '%' OR OfficeBankAccounts.AccountNo LIKE '%' + @s + '%' OR  OfficeBankAccounts.AccountName LIKE '%' + @s + '%' )"

        End If

        cmd.CommandText += " ORDER BY CreatedDate DESC"

        cmd.Parameters.AddWithValue("@s", search.ToString)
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

    Shared Function GetCashBalanceFromSchedule(guid As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Remaining FROM OfficeDisbursementSchedule WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read 
                c.AmountInCash = reader("Remaining").ToString
            End While
            Return c
            con.Close()
        End Using

    End Function


    Shared Function ViewBankAccountProfile(guid As String, fd As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeBankAccounts WHERE GUID=@GUID OR FundSource=@FundSource"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)
        cmd.Parameters.AddWithValue("@FundSource", fd.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read

                c.GUID = reader("GUID").ToString
                c.AccountNo = reader("AccountNo").ToString
                c.AccountName = reader("AccountName").ToString
                c.BankName = reader("BankName").ToString
                c.AgencyCode = reader("AgencyCode").ToString
                c.AccountType = reader("AccountType").ToString
                c.NonContinuing = reader("NonContinuing")
                c.AreaCode = reader("AreaCode").ToString
                c.BankManager = reader("BankManager").ToString
                c.BankManagerDesignation = reader("BankManagerDesignation").ToString
                c.BankManagerTitle = reader("BankManagerTitle").ToString
                c.FundCode = reader("FundCode").ToString
                c.Deposit = reader("Deposit")
                c.Book = reader("Book").ToString
                c.Disbursement = reader("Disbursement")
                c.Collection = reader("Collection")
                c.FundSource = reader("FundSource").ToString

            End While
            Return c
            con.Close()
        End Using

    End Function



    Shared Function ViewBankAccountProfile1(an As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeBankAccounts WHERE AccountName=@AccountName"
        cmd.Parameters.AddWithValue("@AccountName", an.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read

                c.GUID = reader("GUID").ToString
                c.AccountNo = reader("AccountNo").ToString
                c.AccountName = reader("AccountName").ToString
                c.BankName = reader("BankName").ToString
                c.AgencyCode = reader("AgencyCode").ToString
                c.AccountType = reader("AccountType").ToString
                c.NonContinuing = reader("NonContinuing")
                c.AreaCode = reader("AreaCode").ToString
                c.BankManager = reader("BankManager").ToString
                c.BankManagerDesignation = reader("BankManagerDesignation").ToString
                c.BankManagerTitle = reader("BankManagerTitle").ToString
                c.FundCode = reader("FundCode").ToString
                c.Deposit = reader("Deposit")
                c.Book = reader("Book").ToString
                c.Disbursement = reader("Disbursement")
                c.Collection = reader("Collection")
                c.FundSource = reader("FundSource").ToString

            End While
            Return c
            con.Close()
        End Using

    End Function


    Function GetAccountNames(fd As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccountName FROM OfficeBankAccounts WHERE  FundSource=@FundSource AND Office=@office"
        cmd.Parameters.AddWithValue("@FundSource", fd.ToString)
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


    Sub DeletePostBankAccount(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeBankAccounts WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Function ViewBankAccountTransactions(account As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeTransactions WHERE ([AccountName] = @AccountName) ORDER BY TransactionDate"
        cmd.Parameters.AddWithValue("@AccountName", account.ToString)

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




    ' From Check books

    Function AccountBooks(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccountName  FROM OfficeBankAccounts WHERE Office=@Office ORDER BY AccountName"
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

    Shared Function AccountFundSource(Account As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT FundSource FROM OfficeBankAccounts WHERE AccountName=@AccountName   "
        cmd.Parameters.AddWithValue("@AccountName", Account.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using

    End Function


    Sub InsertCheckBooks(icb As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeCheckBooks(GUID, AccountName, SerialNoStart, SerialNoEnd, FaceValue, DateReceived, UpdatedBy, UpdatedDate, CreatedBy, CreatedDate, Office) VALUES(@GUID, @AccountName, @SerialNoStart, @SerialNoEnd, @FaceValue, @DateReceived, @UpdatedBy, @UpdatedDate, @CreatedBy, @CreatedDate, @Office)"
        cmd.Parameters.AddWithValue("@GUID", icb.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", icb.AccountName.ToString)
        cmd.Parameters.AddWithValue("@SerialNoStart", icb.SerialNoStart.ToString)
        cmd.Parameters.AddWithValue("@SerialNoEnd", icb.SerialNoEnd.ToString)
        cmd.Parameters.AddWithValue("@FaceValue", icb.FaceValue)
        cmd.Parameters.AddWithValue("@DateReceived", icb.DateReceived.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", icb.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", icb.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", icb.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", icb.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@Office", icb.Office.ToString)
         
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Sub UpdateCheckBooks(icb As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeCheckBooks SET AccountName=@AccountName, SerialNoStart=@SerialNoStart, SerialNoEnd=@SerialNoEnd, FaceValue=@FaceValue,  DateReceived=@DateReceived, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", icb.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", icb.AccountName.ToString)
        cmd.Parameters.AddWithValue("@SerialNoStart", icb.SerialNoStart.ToString)
        cmd.Parameters.AddWithValue("@SerialNoEnd", icb.SerialNoEnd.ToString)
        cmd.Parameters.AddWithValue("@FaceValue", icb.FaceValue)
        cmd.Parameters.AddWithValue("@DateReceived", icb.DateReceived.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", icb.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", icb.UpdatedDate.ToString)
         
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub


    Sub DeleteCheckBooks(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeCheckBooks WHERE GUID=@ID"
        cmd.Parameters.AddWithValue("@id", guid)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Shared Sub UpdateReleaseAmount(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeRelease SET RelAmount=0, AmountDebited = RelAmount WHERE GuId=@GuId"
        cmd.Parameters.AddWithValue("@GuId", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close() 
        End Using
          
    End Sub



    Shared Sub ReturnReleaseAmount(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeRelease SET AmountDebited=0, RelAmount=AmountDebited   WHERE GuId=@GuId"
        cmd.Parameters.AddWithValue("@GuId", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub ChangeCheckStatus(ccs As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeCheckBooks WHERE GUID=@ID"
        cmd.Parameters.AddWithValue("@id", GUID)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Function SeaechFromCheckBooks(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeCheckBooks.*, ISNULL(AvailableChecks,0) as QtyAvailable, SerialNoStart + '-' + SerialNoEnd as SerialNo  FROM [OfficeCheckBooks] LEFT JOIN vwAvailableChecksPerCheckBook ON CheckBookGUID=OfficeCheckBooks.GUID WHERE Office=@Office  ORDER BY UpdatedDate DESC "
        cmd.Parameters.AddWithValue("@Office", office)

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

    Shared Function ViewCheckBookProfile(guid As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeCheckBooks WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read

                c.GUID = reader("GUID").ToString
                c.AccountName = reader("AccountName").ToString
                c.SerialNoStart = reader("SerialNoStart").ToString
                c.SerialNoEnd = reader("SerialNoEnd").ToString
                c.FaceValue = reader("FaceValue")
                c.DateReceived = reader("DateReceived").ToString
                c.UpdatedBy = reader("UpdatedBy").ToString
                c.UpdatedDate = reader("UpdatedDate").ToString
                c.CreatedBy = reader("CreatedBy").ToString
                c.CreatedDate = reader("CreatedDate").ToString

            End While
            Return c

            con.Close()

        End Using

    End Function



    Function GetTopCheck(acc As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SerialNo FROM OfficeCheckRegistry WHERE AccountName=@AccountName AND Status='Available' ORDER BY SerialNo ASC"
        cmd.Parameters.AddWithValue("@AccountName", acc.ToString)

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







    ' FROM CashRegistry


    Sub InsertCashRegistry(icc As Cashier)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd1 As New SqlCommand

        cmd1.Connection = con
        cmd1.CommandText = "INSERT INTO OfficeCheckRegistry(GUID, AccountName, CheckBookGUID, SerialNo, Status, FundSource, UpdatedBy, UpdatedDate, CreatedBy, CreatedDate, TransactionDate) VALUES(@GUID, @AccountName, @CheckBookGUID, @SerialNo, @Status, @FundSource, @UpdatedBy, @UpdatedDate, @CreatedBy, @CreatedDate, @TransactionDate)"
        cmd1.Parameters.AddWithValue("@GUID", icc.GUID.ToString)
        cmd1.Parameters.AddWithValue("@AccountName", icc.AccountName.ToString)
        cmd1.Parameters.AddWithValue("@CheckBookGUID", icc.CheckbookGUID.ToString)
        cmd1.Parameters.AddWithValue("@SerialNo", icc.SerialNo.ToString)
        cmd1.Parameters.AddWithValue("@Status", icc.Status.ToString)
        cmd1.Parameters.AddWithValue("@FundSource", icc.FundSource.ToString)
        cmd1.Parameters.AddWithValue("@UpdatedBy", icc.UpdatedBy.ToString)
        cmd1.Parameters.AddWithValue("@UpdatedDate", icc.UpdatedDate.ToString)
        cmd1.Parameters.AddWithValue("@CreatedBy", icc.CreatedBy.ToString)
        cmd1.Parameters.AddWithValue("@CreatedDate", icc.CreatedDate.ToString)
        cmd1.Parameters.AddWithValue("@TransactionDate", icc.TransactionDate.ToString)

        Dim tran As SqlTransaction = Nothing


        Using con
            con.Open()
            tran = con.BeginTransaction()
            cmd1.Transaction = tran
            cmd1.ExecuteNonQuery()
            tran.Commit()
            con.Close()
        End Using

    End Sub


    Sub UpdateCashRegistry(icc As Cashier)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd1 As New SqlCommand

        cmd1.Connection = con
        cmd1.CommandText = "UPDATE OfficeCheckRegistry SET TransactionDate=@TransactionDate WHERE CheckBookGUID=@CheckBookGUID AND Status='Available'"
        cmd1.Parameters.AddWithValue("@CheckBookGUID", icc.CheckbookGUID.ToString)
        cmd1.Parameters.AddWithValue("@TransactionDate", icc.TransactionDate.ToString)

        Dim tran As SqlTransaction = Nothing


        Using con
            con.Open()
            tran = con.BeginTransaction()
            cmd1.Transaction = tran
            cmd1.ExecuteNonQuery()
            tran.Commit()
            con.Close()
        End Using

    End Sub


    Sub CancelCheck(cc As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeCheckRegistry SET Status=@Status, AmountDebited=AmountCredited, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE ReleaseGUID=@ReleaseGUID"
        cmd.Parameters.AddWithValue("@ReleaseGUID", cc.ReleaseGUID.ToString)
        cmd.Parameters.AddWithValue("@Status", cc.Status.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", cc.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", cc.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub DebitedFromCancelCheck(dc As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET AmountDebited=AmountCredited, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", dc.GUID.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", dc.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", dc.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub RevertCheck(rc As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeCheckRegistry SET Status=@Status, AmountDebited=0, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE ReleaseGUID=@ReleaseGUID"
        cmd.Parameters.AddWithValue("@ReleaseGUID", rc.ReleaseGUID.ToString)
        cmd.Parameters.AddWithValue("@Status", rc.Status.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", rc.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", rc.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Sub ReverttoCreditCheck(rcc As Cashier)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET AmountDebited=0, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", rcc.GUID.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", rcc.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", rcc.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub





    Function GetCheckList(guid As String, search As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeCheckRegistry  LEFT JOIN vwDisbursementSchedules ON vwDisbursementSchedules.GUID=DisbursementScheduleGUID  WHERE CheckBookGUID=@CheckBookGUID AND (Payee LIKE '%' + @s + '%'  OR SerialNo LIKE '%' + @s + '%' OR Status LIKE '%' + @s + '%'   ) ORDER BY SerialNo"
        cmd.Parameters.AddWithValue("@CheckBookGUID", guid.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)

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



    Sub UpdateSetCheckRegistry(usr As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeCheckRegistry SET  Status=@Status, AccountCode=@AccountCode, VoucherNo=@VoucherNo, AllotmentCode=@AllotmentCode, Payee=@Payee, Particulars=@Particulars,  AmountCredited=@AmountCredited, AmountDebited=@AmountDebited, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, Tag=@Tag, DisbursementScheduleGUID=@DisbursementScheduleGUID, ReleaseGUID=@ReleaseGUID, ObrNo=@ObrNo  WHERE SerialNo=@SerialNo"

        cmd.Parameters.AddWithValue("@SerialNo", usr.SerialNo.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", usr.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@Status", usr.Status.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", usr.AccountCode.ToString)
        cmd.Parameters.AddWithValue("@AllotmentCode", usr.AllotmentCode.ToString)
        cmd.Parameters.AddWithValue("@Payee", usr.Payee.ToString)
        cmd.Parameters.AddWithValue("@Particulars", usr.Particulars.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", usr.AmountCredited)
        cmd.Parameters.AddWithValue("@AmountDebited", usr.AmountDebited)
        cmd.Parameters.AddWithValue("@UpdatedBy", usr.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", usr.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@ReleaseGUID", usr.ReleaseGUID.ToString)
        cmd.Parameters.AddWithValue("@DisbursementScheduleGUID", usr.DisbursementScheduleGUID.ToString)
        cmd.Parameters.AddWithValue("@ObrNo", usr.ObrNo.ToString)
        cmd.Parameters.AddWithValue("@VoucherNo", usr.VoucherNo.ToString)
        cmd.Parameters.AddWithValue("@Tag", usr.Tag)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub



    Sub UpdateSetCheckRegistry2(usr As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeCheckRegistry SET  Status=@Status, AccountCode=@AccountCode, VoucherNo=@VoucherNo, AllotmentCode=@AllotmentCode, Payee=@Payee, Particulars=@Particulars,  AmountCredited=@AmountCredited, AmountDebited=@AmountDebited, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, Tag=@Tag, DisbursementScheduleGUID=NULL, ReleaseGUID=NULL, ObrNo=@ObrNo  WHERE SerialNo=@SerialNo"

        cmd.Parameters.AddWithValue("@SerialNo", usr.SerialNo.ToString)
        '    cmd.Parameters.AddWithValue("@TransactionDate", usr.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@Status", usr.Status.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", usr.AccountCode.ToString)
        cmd.Parameters.AddWithValue("@AllotmentCode", usr.AllotmentCode.ToString)
        cmd.Parameters.AddWithValue("@Payee", usr.Payee.ToString)
        cmd.Parameters.AddWithValue("@Particulars", usr.Particulars.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", usr.AmountCredited)
        cmd.Parameters.AddWithValue("@AmountDebited", usr.AmountDebited)
        cmd.Parameters.AddWithValue("@UpdatedBy", usr.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", usr.UpdatedDate.ToString)
        'cmd.Parameters.AddWithValue("@ReleaseGUID", usr.ReleaseGUID.ToString)
        'cmd.Parameters.AddWithValue("@DisbursementScheduleGUID", usr.DisbursementScheduleGUID.ToString)
        cmd.Parameters.AddWithValue("@ObrNo", usr.ObrNo.ToString)
        cmd.Parameters.AddWithValue("@VoucherNo", usr.VoucherNo.ToString)
        cmd.Parameters.AddWithValue("@Tag", usr.Tag)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub



    Sub UpdateSetCheckRegistryADA(usr As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeCheckRegistry SET  TransactionDate=@TransactionDate, Status=@Status, AccountCode=@AccountCode, VoucherNo=@VoucherNo, AllotmentCode=@AllotmentCode, Payee=@Payee,  AmountCredited=@AmountCredited, AmountDebited=@AmountDebited, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, Tag=1, DisbursementScheduleGUID=@DisbursementScheduleGUID, ObrNo=@ObrNo  WHERE AccountName=@AccountName"

        cmd.Parameters.AddWithValue("@TransactionDate", usr.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@Status", usr.Status.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", usr.AccountCode.ToString)
        cmd.Parameters.AddWithValue("@AllotmentCode", usr.AllotmentCode.ToString)
        cmd.Parameters.AddWithValue("@Payee", usr.Payee.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", usr.AmountCredited)
        cmd.Parameters.AddWithValue("@AmountDebited", usr.AmountDebited)
        cmd.Parameters.AddWithValue("@UpdatedBy", usr.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", usr.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@DisbursementScheduleGUID", usr.DisbursementScheduleGUID.ToString)
        cmd.Parameters.AddWithValue("@ObrNo", usr.ObrNo.ToString)
        cmd.Parameters.AddWithValue("@VoucherNo", usr.VoucherNo.ToString)
        cmd.Parameters.AddWithValue("@AccountName", usr.AccountName.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub



    ' NCA Deposits


    Function ViewBankDeposits(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeNCAReceived.*, Amount, EffectiveDate, ExpirationDate, Remaining  as Balance  FROM OfficeNCAReceived LEFT JOIN vwDisbursementScheduleBalance ON vwDisbursementScheduleBalance.NCAREceivedGUID=OfficeNCAReceived.GUID WHERE  (OfficeNCAReceived.AccountName LIKE '%' + @s + '%' OR TransactionNo LIKE '%' + @s + '%' OR Remarks LIKE '%' + @s + '%') AND Office=@Office ORDER BY TransactionDate DESC, TransactionNo, EffectiveDate DESC"
        cmd.Parameters.AddWithValue("@s", search.ToString)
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




    Function BankDeposits(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  AccountName  FROM  OfficeBankAccounts  WHERE Deposit=1 AND Office=@Office"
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


    Sub InsertNCA(nca As Cashier)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeNCAReceived(GUID, AccountName, TransactionNo, TransactionDate, Remarks, UpdatedBy, CreatedBy, Office) VALUES(@GUID, @AccountName, @TransactionNo, @TransactionDate, @Remarks, @UpdatedBy, @CreatedBy, @Office) "
        cmd.Parameters.AddWithValue("@GUID", nca.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", nca.AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionNo", nca.TransactionNo.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", nca.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@Remarks", nca.Remarks.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", nca.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", nca.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@Office", nca.Office.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub UpdateNCA(nca As Cashier)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeNCAReceived SET  AccountName=@AccountName, TransactionNo=@TransactionNo, TransactionDate=@TransactionDate, Remarks=@Remarks, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate   WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", nca.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", nca.AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionNo", nca.TransactionNo.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", nca.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@Remarks", nca.Remarks.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", nca.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", nca.UpdatedBy.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function NCAProfile(guid As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeNCAReceived WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read

                c.GUID = reader("GUID").ToString
                c.AccountName = reader("AccountName").ToString
                c.TransactionNo = reader("TransactionNo").ToString
                c.TransactionDate = reader("TransactionDate")
                c.Remarks = reader("Remarks")

            End While
            Return c
            con.Close()
        End Using

    End Function


    Sub DeleteNCADeposit(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeNCAReceived WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function NCACountCheck(ck As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficeCheckRegistry WHERE AccountName=@AccountName"
        cmd.Parameters.AddWithValue("@AccountName", ck.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using

    End Function


    Shared Function ValidDateRange() As Integer


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM WorkPlanCertification WHERE OTP=@OTP AND OTPvalidate>=GETDATE()"

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using


    End Function








    ' Disbursement Schedule = Transactions

    Shared Function Scheduleblocks(ncaguid As String, Effective As String, Expiration As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con

        Dim c As New Cashier


        cmd.CommandText = "SELECT COUNT(*) FROM OfficeDisbursementSchedule WHERE NCAReceivedGUID=@NCAReceivedGUID AND ((@EffectiveDate BETWEEN EffectiveDate AND ExpirationDate) OR (@ExpirationDate BETWEEN EffectiveDate AND ExpirationDate))"
        cmd.Parameters.AddWithValue("@NCAReceivedGUID", ncaguid.ToString)
        cmd.Parameters.AddWithValue("@EffectiveDate", Effective.ToString)
        cmd.Parameters.AddWithValue("@ExpirationDate", Expiration.ToString)


        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using

    End Function

    Private Function disbursementScheduleIsInUsed(guid As String) As Integer
        Try

            Dim conString As SqlConnection = New SqlConnection(WebConfigurationManager.ConnectionStrings("CMDBConnectionString").ConnectionString)
            Dim cmd As SqlCommand = New SqlCommand

            cmd.Connection = conString
            cmd.CommandText = "SELECT COUNT(*) FROM OfficeCheckRegistry WHERE  DisbursementScheduleGUID=(SELECT GUID FROM OfficeDisbursementSchedule WHERE TransactionGUID=@TransactionGUID)"
            cmd.Parameters.AddWithValue("@TransactionGUID", guid.ToString)

            Using conString
                conString.Open()
                Dim i As Integer = cmd.ExecuteScalar
                cmd.CommandText = "SELECT COUNT(*) FROM OfficeFundTransfers WHERE  DisbursementScheduleGUID=(SELECT GUID FROM OfficeDisbursementSchedule WHERE TransactionGUID=@TransactionGUID)"
                i += cmd.ExecuteScalar
                Return i

                conString.Close()
            End Using

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try
    End Function


    Sub InsertTransaction(it As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeTransactions(GUID, TransactionModule, AccountName, TransactionDate, AmountCredited, AmountDebited, UpdatedBy, CreatedBy, BankingFlow) VALUES(@GUID, @TransactionModule, @AccountName, @TransactionDate, @AmountCredited, @AmountDebited, @UpdatedBy, @CreatedBy, @BankingFlow)"
        cmd.Parameters.AddWithValue("@GUID", it.GUID.ToString)
        cmd.Parameters.AddWithValue("@TransactionModule", it.TransactionModule.ToString)
        cmd.Parameters.AddWithValue("@AccountName", it.AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", it.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", it.Credited)
        cmd.Parameters.AddWithValue("@AmountDebited", it.Debited)
        cmd.Parameters.AddWithValue("@UpdatedBy", it.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", it.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@BankingFlow", it.BankFlow)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub EditTransaction(it As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET TransactionModule=@TransactionModule, AccountName=@AccountName, TransactionDate=@TransactionDate, AmountCredited=@AmountCredited, AmountDebited=@AmountDebited, UpdatedBy=@UpdatedBy    WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", it.GUID.ToString)
        cmd.Parameters.AddWithValue("@TransactionModule", it.TransactionModule.ToString)
        cmd.Parameters.AddWithValue("@AccountName", it.AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", it.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", it.Credited)
        cmd.Parameters.AddWithValue("@AmountDebited", it.Debited)
        cmd.Parameters.AddWithValue("@UpdatedBy", it.UpdatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub








    Shared Function CheckforAccountName(GUID As String) As Integer

        Dim con As SqlConnection = New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT COUNT(*) FROM OfficeDisbursementSchedule WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@AccountName", GUID.ToString)
        cmd.Connection = con

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using
    End Function




    Shared Sub InsertDisbursementSchedule(NCARecievedGUID As String, AccountName As String, Allocated As Decimal, CarriedOver As Decimal, Forwarded As Decimal, ReturnedtoDBM As Decimal, Remaining As Decimal, EffectiveDate As String, ExpirationDate As String, TransactionGUID As String, Remarks As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDisbursementSchedule(NCAReceivedGUID, AccountName, AmountAllocated, AmountCarriedOver,  AmountForwarded, AmountReturnedToDBM, Remaining, EffectiveDate, ExpirationDate, TransactionGUID, Remarks) VALUES(@NCAReceivedGUID, @AccountName,  @AmountAllocated, @AmountCarriedOver, @AmountForwarded, @AmountReturnedToDBM, @Remaining, @EffectiveDate, @ExpirationDate, @TransactionGUID, @Remarks)"
        cmd.Parameters.AddWithValue("@NCAReceivedGUID", NCARecievedGUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", AccountName.ToString)
        cmd.Parameters.AddWithValue("@AmountAllocated", Allocated)
        cmd.Parameters.AddWithValue("@AmountCarriedOver", CarriedOver)
        cmd.Parameters.AddWithValue("@AmountForwarded", Forwarded)
        cmd.Parameters.AddWithValue("@AmountReturnedToDBM", ReturnedtoDBM)
        cmd.Parameters.AddWithValue("@Remaining", Remaining)
        cmd.Parameters.AddWithValue("@EffectiveDate", EffectiveDate.ToString)
        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate.ToString)
        cmd.Parameters.AddWithValue("@TransactionGUID", TransactionGUID.ToString)
        cmd.Parameters.AddWithValue("@Remarks", Remarks.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub AddAmountforBalanceSchedule(GUID As String, AmountCredited As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET AmountCredited= + @AmountCredited WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", GUID.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Shared Sub UpdateDisbursementSchedule(GUID As String, Allocated As Decimal, CarriedOver As Decimal, Forwarded As Decimal, ReturnedtoDBM As Decimal, Remaining As Decimal, EffectiveDate As String, ExpirationDate As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementSchedule SET AmountAllocated=@AmountAllocated, AmountCarriedOver=@AmountCarriedOver,  AmountForwarded=@AmountForwarded, AmountReturnedToDBM=@AmountReturnedToDBM, Remaining=@Remaining, EffectiveDate=@EffectiveDate, ExpirationDate=@ExpirationDate WHERE GUID=@GUID "
        cmd.Parameters.AddWithValue("@GUID", GUID.ToString)
        cmd.Parameters.AddWithValue("@AmountAllocated", Allocated)
        cmd.Parameters.AddWithValue("@AmountCarriedOver", CarriedOver)
        cmd.Parameters.AddWithValue("@AmountForwarded", Forwarded)
        cmd.Parameters.AddWithValue("@AmountReturnedToDBM", ReturnedtoDBM)
        cmd.Parameters.AddWithValue("@Remaining", Remaining)
        cmd.Parameters.AddWithValue("@EffectiveDate", EffectiveDate.ToString)
        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Sub UpdateTransaction(ut As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET AmountCredited=@AmountCredited WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", ut.GUID.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", ut.Credited)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub UpdateDisbursementSchedule(it As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementSchedule SET , AmountCarriedOver=@AmountCarriedOver, AmountAllocated=@AmountAllocated, AmountForwarded=@AmountForwarded, AmountReturnedToDBM=@AmountReturnedToDBM, EffectiveDate=@EffectiveDate, Remaining=@Remaining, ExpirationDate=@ExpirationDate WHERE transactionGUID=@TransactionGUID"
        cmd.Parameters.AddWithValue("@TransactionGUID", it.GUID.ToString)
        cmd.Parameters.AddWithValue("@AmountAllocated", Trim(it.Allocated))
        cmd.Parameters.AddWithValue("@AmountCarriedOver", Trim(it.CarriedOver))
        cmd.Parameters.AddWithValue("@AmountForwarded", Trim(it.Forwarded))
        cmd.Parameters.AddWithValue("@AmountReturnedToDBM", Trim(it.ReturnedtoDBM))
        cmd.Parameters.AddWithValue("@Remaining", Trim(it.Balancer))
        cmd.Parameters.AddWithValue("@EffectiveDate", Trim(it.EffectiveDate))
        cmd.Parameters.AddWithValue("@ExpirationDate", Trim(it.ExpirationDate))

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function ViewSchedueList(guid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT *, Amount-AmountCheckDisbursed-AmountFundTransfer as Balance  FROM vwDisbursementScheduleBalance   WHERE NCAReceivedGUID=@NCAReceivedGUID ORDER BY EffectiveDate"
        cmd.Parameters.AddWithValue("@NCAReceivedGUID", guid.ToString)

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

    Sub DeleteSchedule(id As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeDisbursementSchedule WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub


    Shared Function NCACash(Account As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeTransactions WHERE AccountName=@AccountName AND TransactionModule='NCA Recieved'"
        cmd.Parameters.AddWithValue("@AccountName", Account.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier

            While reader.Read

                c.AccountName = reader("AccountName").ToString
                c.TransactionNo = reader("TransactionNo").ToString
                c.AmountCredited = reader("AmountCredited").ToString

            End While
            Return c
            con.Close()
        End Using


    End Function


    Sub DeleteTransaction(GUID As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeTransactions WHERE GUID=@GUID "
        cmd.Parameters.AddWithValue("@GUID", GUID.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Sub DeleteAdaTransaction(guid As String)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeTransactions WHERE GUID=@GUID "
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub





    ' Other Deposits

    Sub InsertDeposit(id As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDeposits (GUID, AccountName, TransactionNo, TransactionDate, AmountInCash, AmountInCheck, Remarks, TransactionGUID, UpdatedBy, CreatedBy, Source, Office) VALUES(@GUID, @AccountName, @TransactionNo, @TransactionDate, @AmountInCash, @AmountInCheck, @Remarks, @TransactionGUID, @UpdatedBy, @CreatedBy, @Source, @Office)"
        cmd.Parameters.AddWithValue("@GUID", id.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", id.AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionNo", id.TransactionNo.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", id.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@AmountInCash", id.AmountInCash)
        cmd.Parameters.AddWithValue("@AmountInCheck", id.AmountInCheck)
        cmd.Parameters.AddWithValue("@Remarks", id.Remarks.ToString)
        cmd.Parameters.AddWithValue("@TransactionGUID", id.TransactionGUID.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", id.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", id.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@Source", id.Source.ToString)
        cmd.Parameters.AddWithValue("@Office", id.Office.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub UpdateDeposits(ud As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDeposits SET  AccountName=@AccountName, TransactionNo=@TransactionNo, TransactionDate=@TransactionDate, AmountInCash=@AmountInCash, AmountInCheck=@AmountInCheck, Remarks=@Remarks, UpdatedBy=@UpdatedBy,   Source=@Source   WHERE GUID=@TransactionGUID"
        cmd.Parameters.AddWithValue("@GUID", ud.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", ud.AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionNo", ud.TransactionNo.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", ud.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@AmountInCash", ud.AmountInCash)
        cmd.Parameters.AddWithValue("@AmountInCheck", ud.AmountInCheck)
        cmd.Parameters.AddWithValue("@Remarks", ud.Remarks.ToString)
        cmd.Parameters.AddWithValue("@TransactionGUID", ud.TransactionGUID.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ud.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", ud.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@Source", ud.Source.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Function getDeposits(search As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT *  FROM OfficeDeposits WHERE  (AccountName LIKE '%' + @s + '%' OR TransactionNo LIKE '%' + @s + '%' OR Remarks LIKE '%' + @s + '%')  "
        cmd.Parameters.AddWithValue("@s", search.ToString)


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


    Shared Function DepositProfile(guid As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDeposits WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier

            While reader.Read

                c.GUID = reader("GUID").ToString
                c.AccountName = reader("AccountName").ToString
                c.TransactionNo = reader("TransactionNo").ToString
                c.TransactionDate = reader("TransactionDate").ToString
                c.AmountInCash = reader("AmountInCash")
                c.AmountInCheck = reader("AmountInCheck")
                c.AmountNet = reader("AmountNet")
                c.Source = reader("Source").ToString
                c.Remarks = reader("Remarks").ToString
                c.TransactionGUID = reader("TransactionGUID").ToString
                c.UpdatedBy = reader("UpdatedBy").ToString
                c.UpdatedDate = reader("UpdatedDate").ToString
                c.CreatedBy = reader("CreatedBy").ToString
                c.CreatedDate = reader("CreatedDate").ToString

            End While
            Return c
            con.Close()
        End Using


    End Function



    Shared Sub DeleteDeposit(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeDeposits WHERE guid=@id"
        cmd.Parameters.AddWithValue("@id", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub DeleteDepositTransaction(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeTransactions WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    ' Get Amount Balance




    Shared Function GetRemainingAmount(account As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM vwBankAccountBalance WHERE AccountName=@AccountName"
        cmd.Parameters.AddWithValue("@AccountName", account.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read

                c.AccountName = reader("AccountName").ToString
                c.Balance = reader("CashBalance")

            End While
            Return c
            con.Close()
        End Using

    End Function



    ' vwDisbursementSchedules

    Function CashAllocationNo(an As String, cd As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT GUID, TransactionNo, TransactionNo + ' (Php ' + CONVERT(NVARCHAR(50), Remaining) + ') ' +  CONVERT(NVARCHAR(12), EffectiveDate) + '-' + CONVERT(NVARCHAR(12), ExpirationDate) as fDate FROM [vwDisbursementSchedules] WHERE AccountName=@AccountName AND (@CheckDate BETWEEN EffectiveDate AND ExpirationDate OR DATEADD(Month, -0, @CheckDate) BETWEEN EffectiveDate AND ExpirationDate) ORDER BY EffectiveDate DESC"
        cmd.Parameters.AddWithValue("@AccountName", an.ToString)
        cmd.Parameters.AddWithValue("@CheckDate", cd.ToString)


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


    'Shared Function GetRemainingofNCA(guid As String) As Cashier

    '    Dim con As New SqlConnection(conString.ToString)
    '    Dim cmd As New SqlCommand

    '    cmd.Connection = con
    '    cmd.CommandText = "SELECT Remaining FROM vwDisbursementSchedules WHERE GUID=@GUID"
    '    cmd.Parameters.AddWithValue("@GUID", guid.ToString)

    '    Using con
    '        con.Open()
    '        Dim reader As SqlDataReader = cmd.ExecuteReader
    '        Dim nca As New Cashier
    '        While reader.Read

    '            nca.GUID = reader("GUID").ToString
    '            nca.Amount = reader("Remaining").ToString

    '        End While
    '        Return nca
    '        con.Close()
    '    End Using 
    'End Function



    Shared Sub UpdateAmountofSchedule(GUID As String, Amount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementSchedule SET Remaining= Remaining + @Remaining WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", GUID.ToString)
        cmd.Parameters.AddWithValue("@Remaining", Amount)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    ' Administrators Section

    Function GetAllBankAccounts() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeBankAccounts.*, CashBalance  FROM OfficeBankAccounts LEFT JOIN vwBankAccountBalance ON vwBankAccountBalance.AccountName=OfficeBankAccounts.AccountName "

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


    Shared Function IsValid(otp As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM WorkPlanCertification WHERE OTP=@OTP AND OTPvalidate>=GETDATE()"
        cmd.Parameters.AddWithValue("@OTP", otp.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using

    End Function





    Shared Function GetDisbursementPayeeAmount(Guid As String) As Decimal

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  TotalAmount  FROM OfficeDisbursementPayees WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
         
        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using

    End Function



    Shared Function GetReleasePayeeAmount(DisbursementPayeeGuid As String) As Decimal

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ISNULL(SUM(Amount),0) FROM OfficeReleasePayee WHERE DisbursementPayeeGuid=@DisbursementPayeeGuid"
        cmd.Parameters.AddWithValue("@DisbursementPayeeGuid", DisbursementPayeeGuid.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using

    End Function




    Shared Function GetReleasePayeeAmounts(DisbursementPayeeGuid As String, Guid As String) As Decimal

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ISNULL(SUM(Amount),0) FROM OfficeReleasePayee WHERE DisbursementPayeeGuid=@DisbursementPayeeGuid AND Guid<>@Guid"
        cmd.Parameters.AddWithValue("@DisbursementPayeeGuid", DisbursementPayeeGuid.ToString)
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using

    End Function



    '' PAYEE


    Public Shared Function CheckFileType(ByVal fileName As String) As Boolean
        Dim ext As String = Path.GetExtension(fileName)
        Select Case ext.ToLower()
            Case ".png"
                Return True
            Case ".jpg"
                Return True
            Case ".jpeg"
                Return True
            Case Else
                Return False
        End Select
    End Function


    Shared Sub PayeeRegister(Guid As String, Payee As String, AccountNumber As String, AccountType As String, BankBranch As String, IDNumber As String, Office As String, CreatedDate As String, CreatedBy As String, UpdatedBy As String, UpdatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficePayeeRegistry WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE OfficePayeeRegistry SET Payee=@Payee, AccountNumber=@AccountNumber, AccountType=@AccountType, BankBranch=@BankBranch, IDNumber=@IDNumber, Office=@Office, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE Guid=@Guid"
            Else
                cmd.CommandText = "INSERT INTO OfficePayeeRegistry(Guid, Payee, AccountNumber, AccountType, BankBranch, IDNumber, Office,  CreatedBy, CreatedDate) VALUES(@Guid, @Payee, @AccountNumber, @AccountType, @BankBranch, @IDNumber, @Office, @CreatedBy, @CreatedDate)"
            End If
            cmd.Parameters.AddWithValue("@Payee", Payee.ToString)
            cmd.Parameters.AddWithValue("@AccountNumber", AccountNumber.ToString)
            cmd.Parameters.AddWithValue("@AccountType", AccountType.ToString)
            cmd.Parameters.AddWithValue("@BankBranch", BankBranch.ToString)
            cmd.Parameters.AddWithValue("@IDNumber", IDNumber.ToString)
            cmd.Parameters.AddWithValue("@Office", Office.ToString)
            cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
            cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
            cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)
            cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate.ToString)

            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub UploadID(PayeeGuid As String, FileName As String, FilePath As String, FileSize As String, DateUploaded As String)
         
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficePayeeID WHERE PayeeGuid=@PayeeGuid"
        cmd.Parameters.AddWithValue("@PayeeGuid", PayeeGuid.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE OfficePayeeID SET FileName=@FileName, FilePath=@FilePath, FileSize=@FileSize WHERE PayeeGuid=@PayeeGuid"
            Else
                cmd.CommandText = "INSERT INTO OfficePayeeID(PayeeGuid, FileName, FilePath, FileSize, DateUploaded ) VALUES( @PayeeGuid, @FileName, @FilePath, @FileSize, @DateUploaded )"
            End If

            cmd.Parameters.AddWithValue("@FileName", FileName.ToString)
            cmd.Parameters.AddWithValue("@FilePath", FilePath.ToString)
            cmd.Parameters.AddWithValue("@FileSize", FileSize.ToString)
            cmd.Parameters.AddWithValue("@DateUploaded", DateUploaded.ToString) 
             
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
         
    End Sub



    Function ReadPayee(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePayeeRegistry WHERE Office=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND Payee LIKE '%' + @s + '%' OR AccountNumber LIKE '%' + @s + '%' "
        End If

        cmd.Parameters.AddWithValue("@s", search.ToString)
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


    Shared Function GetPayeeProfile(guid As String) As Cashier

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficePayeeRegistry.*, OfficePayeeID.* FROM OfficePayeeRegistry INNER JOIN OfficePayeeID ON  OfficePayeeRegistry.Guid=OfficePayeeID.PayeeGuid WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)


        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Cashier
            While reader.Read

                c.GUID = reader("Guid").ToString
                c.AccountNo = reader("AccountNumber").ToString
                c.AccountType = reader("AccountType").ToString
                c.BankName = reader("BankBranch").ToString
                c.SerialNo = reader("IDNumber").ToString
                c.Payee = reader("Payee").ToString
                c.FilePath = reader("FilePath").ToString
                c.FileSize = reader("FileSize").ToString
                c.FileName = reader("FileName").ToString
            End While
            Return c
            con.Close()

        End Using 

    End Function

    Function ReadPayeeTransaction(accountnumber As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeRelease.Guid, OfficeReleasePayee.Amount, OfficeRelease.RelesDate, OfficeRelease.ReleasesCN, OfficeRelease.ModeofPayment, OfficeRelease.Status,  OfficeReleasePayee.Payee, OfficeReleasePayee.AccountNumber  FROM OfficeRelease INNER JOIN OfficeReleasePayee ON OfficeRelease.GuId=OfficeReleasePayee.ReleaseGuid WHERE AccountNumber=@AccountNumber"
        cmd.Parameters.AddWithValue("@AccountNumber", accountnumber.ToString)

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

    Shared Function GetAccountNumber(payee As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccountNumber FROM OfficePayeeRegistry WHERE Payee=@Payee"
        cmd.Parameters.AddWithValue("@Payee", payee.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar()
            con.Close()
        End Using

    End Function



    Shared Sub DeletePayee(guid As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficePayeeRegistry WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub




End Class
