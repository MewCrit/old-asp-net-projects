Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class Reciept


    'OfficeReceiptBooks

    Private _ID As Integer
    Public Property ID As Integer
        Get
            Return _ID
        End Get
        Set(value As Integer)
            _ID = value
        End Set
    End Property 
    Private _GUID As String
    Private _RecieptBookName As String
    Public Property RecieptBookName As String
        Get
            Return _RecieptBookName
        End Get
        Set(value As String)
            _RecieptBookName = value
        End Set
    End Property
    Public Property GUID As String
        Get
            Return _GUID
        End Get
        Set(value As String)
            _GUID = value
        End Set
    End Property
    Private _SerialNoStart As String
    Public Property SerialNoStart As String
        Get
            Return _SerialNoStart
        End Get
        Set(value As String)
            _SerialNoStart = value
        End Set
    End Property
    Private _SerialNoEnd As String
    Public Property SerialNoEnd As String
        Get
            Return _SerialNoEnd
        End Get
        Set(value As String)
            _SerialNoEnd = value
        End Set
    End Property
    Private _DateReceived As String
    Public Property DateReceived As String
        Get
            Return _DateReceived
        End Get
        Set(value As String)
            _DateReceived = value
        End Set
    End Property
    Private _FaceValue As Decimal
    Public Property FaceValue As Decimal
        Get
            Return _FaceValue
        End Get
        Set(value As Decimal)
            _FaceValue = value
        End Set
    End Property
    Private _UpdatedBy As String
    Public Property UpdatedBy As String
        Get
            Return _UpdatedBy
        End Get
        Set(value As String)
            _UpdatedBy = value
        End Set
    End Property
    Private _UpdatedDate As String
    Public Property UpdatedDate As String
        Get
            Return _UpdatedDate
        End Get
        Set(value As String)
            _UpdatedDate = value
        End Set
    End Property
    Private _CreatedBy As String
    Public Property CreatedBy As String
        Get
            Return _CreatedBy
        End Get
        Set(value As String)
            _CreatedBy = value
        End Set
    End Property
    Private _CreatedDate As String
    Public Property CreatedDate As String
        Get
            Return _CreatedDate
        End Get
        Set(value As String)
            _CreatedDate = value
        End Set
    End Property
    Private _Office As String
    Public Property Office As String
        Get
            Return _Office
        End Get
        Set(value As String)
            _Office = value
        End Set
    End Property



    ' OfficeReceiptRegistry

    Private _ReceiptBookGUID As String
    Public Property ReceiptBookGUID As String
        Get
            Return _ReceiptBookGUID
        End Get
        Set(value As String)
            _ReceiptBookGUID = value
        End Set
    End Property
    Private _AccountName As String
    Public Property AccountName As String
        Get
            Return _AccountName
        End Get
        Set(value As String)
            _AccountName = value
        End Set
    End Property
    Private _SerialNo As String
    Public Property SerialNo As String
        Get
            Return _SerialNo
        End Get
        Set(value As String)
            _SerialNo = value
        End Set
    End Property
    Private _Status As String
    Public Property Status As String
        Get
            Return _Status
        End Get
        Set(value As String)
            _Status = value
        End Set
    End Property
    Private _Payor As String
    Public Property Payor As String
        Get
            Return _Payor
        End Get
        Set(value As String)
            _Payor = value
        End Set
    End Property
    Private _AmountInCash As Decimal
    Public Property AmountInCash As Decimal
        Get
            Return _AmountInCash
        End Get
        Set(value As Decimal)
            _AmountInCash = value
        End Set
    End Property
    Private _AmountInCheck As Decimal
    Public Property AmountInCheck As Decimal
        Get
            Return _AmountInCheck
        End Get
        Set(value As Decimal)
            _AmountInCheck = value
        End Set
    End Property
    Private _AmountInMoneyOrder As Decimal
    Public Property AmountInMoneyOrder As Decimal
        Get
            Return _AmountInMoneyOrder
        End Get
        Set(value As Decimal)
            _AmountInMoneyOrder = value
        End Set
    End Property
    Private _AmountCredited As Decimal
    Public Property AmountCredited As Decimal
        Get
            Return _AmountCredited
        End Get
        Set(value As Decimal)
            _AmountCredited = value
        End Set
    End Property
    Private _AmountDebited As Decimal
    Public Property AmountDebited As Decimal
        Get
            Return _AmountDebited
        End Get
        Set(value As Decimal)
            _AmountDebited = value
        End Set
    End Property
    Private _AmountNet As Decimal
    Public Property AmountNet As Decimal
        Get
            Return _AmountNet
        End Get
        Set(value As Decimal)
            _AmountNet = value
        End Set
    End Property
    Private _CheckInfo As String
    Public Property CheckInfo As String
        Get
            Return _CheckInfo
        End Get
        Set(value As String)
            _CheckInfo = value
        End Set
    End Property
    Private _MoneyOrderInfo As String
    Public Property MoneyOrderInfo As String
        Get
            Return _MoneyOrderInfo
        End Get
        Set(value As String)
            _MoneyOrderInfo = value
        End Set
    End Property
    Private _Tag As Boolean
    Public Property Tag As Boolean
        Get
            Return _Tag
        End Get
        Set(value As Boolean)
            _Tag = value
        End Set
    End Property
    Private _TransactionDate As String
    Public Property TransactionDate As String
        Get
            Return _TransactionDate
        End Get
        Set(value As String)
            _TransactionDate = value
        End Set
    End Property
    Private _ReferenceCheck As String
    Public Property ReferenceCheck As String
        Get
            Return _ReferenceCheck
        End Get
        Set(value As String)
            _ReferenceCheck = value
        End Set
    End Property
    Private _ReferenceCheckDate As String
    Public Property ReferenceCheckDate As String
        Get
            Return _ReferenceCheckDate
        End Get
        Set(value As String)
            _ReferenceCheckDate = value
        End Set
    End Property
    Private _CollectingOfficer As String
    Public Property CollectingOfficer As String
        Get
            Return _CollectingOfficer
        End Get
        Set(value As String)
            _CollectingOfficer = value
        End Set
    End Property



    '' OfficeRegistryBreakdown

    Private _ReceiptRegistryGUID As String
    Public Property ReceiptRegistryGUID As String
        Get
            Return _ReceiptRegistryGUID
        End Get
        Set(value As String)
            _ReceiptRegistryGUID = value
        End Set
    End Property 
    Private _AccountCode As String
    Public Property AccountCode As String
        Get
            Return _AccountCode
        End Get
        Set(value As String)
            _AccountCode = value
        End Set
    End Property
    Private _Particular As String
    Public Property Particular As String
        Get
            Return _Particular
        End Get
        Set(value As String)
            _Particular = value
        End Set
    End Property
    Private _Amount As Decimal
    Public Property Amount As Decimal
        Get
            Return _Amount
        End Get
        Set(value As Decimal)
            _Amount = value
        End Set
    End Property
    Private _fund As String
    Public Property Fund As String
        Get
            Return _fund
        End Get
        Set(value As String)
            _fund = value
        End Set
    End Property
    Private _ReceiptBookCode As String
    Public Property ReceiptBookCode() As String
        Get
            Return _ReceiptBookCode
        End Get
        Set(value As String)
            _ReceiptBookCode = value
        End Set
    End Property



    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString



    Sub InsertReceiptBooks(irb As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeReceiptBooks(GUID, RecieptBookName, SerialNoStart, SerialNoEnd, DateReceived, FaceValue, RecieptBookCode, CreatedBy, CreatedDate, Office) VALUES(@GUID, @RecieptBookName, @SerialNoStart, @SerialNoEnd, @DateReceived, @FaceValue, @RecieptBookCode, @CreatedBy, @CreatedDate, @Office)"
        cmd.Parameters.AddWithValue("@GUID", irb.GUID.ToString)
        cmd.Parameters.AddWithValue("@RecieptBookName", irb.RecieptBookName.ToString)
        cmd.Parameters.AddWithValue("@SerialNoStart", irb.SerialNoStart.ToString)
        cmd.Parameters.AddWithValue("@SerialNoEnd", irb.SerialNoEnd.ToString)
        cmd.Parameters.AddWithValue("@DateReceived", irb.DateReceived.ToString)
        cmd.Parameters.AddWithValue("@FaceValue", irb.FaceValue)
        cmd.Parameters.AddWithValue("@RecieptBookCode", irb.ReceiptBookCode.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", irb.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", irb.CreatedDate.ToString) 
        cmd.Parameters.AddWithValue("@Office", irb.Office.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
         
    End Sub


    Sub InsertReceiptRegistry(irb As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeReceiptRegistry(GUID, ReceiptBookGUID,  SerialNo, Status, TransactionDate,  CreatedBy, CreatedDate, Office) VALUES (@GUID, @ReceiptBookGUID,  @SerialNo, @Status, @TransactionDate,  @CreatedBy, @CreatedDate, @Office)"
        cmd.Parameters.AddWithValue("@GUID", irb.GUID.ToString)
        cmd.Parameters.AddWithValue("@ReceiptBookGUID", irb.ReceiptBookGUID.ToString)
        cmd.Parameters.AddWithValue("@SerialNo", irb.SerialNo.ToString)
        cmd.Parameters.AddWithValue("@Status", irb.Status.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", irb.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", irb.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", irb.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@Office", irb.Office.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub

     

    Function DisplayReceivedBooks(search As String, year As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeReceiptBooks.*, SerialNoStart + '-' + SerialNoEnd as SerialNo, ISNULL(AvailableReceipts,0) as QtyAvailable FROM OfficeReceiptBooks LEFT JOIN vwAvailableReceiptsPerReceiptBook ON ReceiptBookGUID=OfficeReceiptBooks.GUID WHERE Office=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then 
            cmd.CommandText += " AND  (OfficeReceiptBooks.RecieptBookName LIKE '%' + @s + '%')  " 
        End If

        If Not String.IsNullOrEmpty(search.ToString) Then 
            cmd.CommandText += " AND (DATEPART(YEAR, OfficeReceiptBooks.CreatedDate)=@Year)"
        End If

        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Year", year.ToString)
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


    Sub DeleteRecieptBook(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE OfficeReceiptBook WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
         
    End Sub


    Sub DeleteReceptTransactions(ReceiptBookGUID As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE OfficeTransactions WHERE GUID IN(SELECT GUID FROM OfficeReceiptREgistry WHERE ReceiptBookGUID=@ReceiptBookGUID) "
        cmd.Parameters.AddWithValue("@ReceiptBookGUID", ReceiptBookGUID.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
         
    End Sub


    Function GetRecieptBookNames() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT NULL, GUID, RecieptBookName FROM OfficeReceiptBooks"
        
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




    Shared Function ReceiptRegistryInUsed(ReceiptBookGUID As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficeReceiptRegistry WHERE ReceiptBookGUID=@ReceiptBookGUID AND Status='Used'"
        cmd.Parameters.AddWithValue("@ReceiptBookGUID", ReceiptBookGUID.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using
         
    End Function

    Function GetReciepts(guid As String, search As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeReceiptRegistry WHERE ReceiptBookGUID=@ReceiptBookGUID AND (SerialNo LIKE '%' + @s + '%' OR Status LIKE '%' + @s + '%'   ) ORDER BY SerialNo"
        cmd.Parameters.AddWithValue("@ReceiptBookGUID", guid.ToString)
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



    Sub UpdateReceipt(ur As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeReceiptRegistry SET Status=@Status, AmountDebited=AmountCredited,  UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"

        cmd.Parameters.AddWithValue("@GUID", ur.GUID.ToString)
        cmd.Parameters.AddWithValue("@Status", ur.Status.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ur.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", ur.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
         
    End Sub

    Sub UpdateReceiptER(ur As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeReceiptRegistry SET Status=@Status, AmountDebited=0,  UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"

        cmd.Parameters.AddWithValue("@GUID", ur.GUID.ToString)
        cmd.Parameters.AddWithValue("@Status", ur.Status.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ur.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", ur.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub RevertReceipt(rr As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeReceiptRegistry SET Status=@Status, AmountDebited=0,  UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"

        cmd.Parameters.AddWithValue("@GUID", rr.GUID.ToString)
        cmd.Parameters.AddWithValue("@Status", rr.Status.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", rr.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", rr.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub UpdateRecietTransaction(ut As Cashier)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET AmountDebited=0, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", ut.GUID.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ut.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", ut.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function GetAccountNameCollections(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccountName FROM OfficeBankAccounts WHERE Collection=1 AND Office=@Office ORDER BY AccountName DESC"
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


    Sub InsertRegistryBreakdown(irb As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeReceiptRegistryBreakDown(ReceiptRegistryGUID, AccountCode, Particular, Amount, Fund) VALUES (@ReceiptRegistryGUID, @AccountCode, @Particular, @Amount, @Fund)"
        cmd.Parameters.AddWithValue("@ReceiptRegistryGUID", irb.ReceiptBookGUID.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", irb.AccountCode.ToString)
        cmd.Parameters.AddWithValue("@Particular", irb.Particular.ToString)
        cmd.Parameters.AddWithValue("@Amount", irb.Amount)
        cmd.Parameters.AddWithValue("@Fund", irb.Fund.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub InsertReceiptTransaction(guid As String, TransactionModule As String, AccountName As String, TransactionDate As String, AmountCredited As Decimal, AmountDebited As Decimal, UpdatedBy As String, CreatedBy As String, CreatedDate As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeTransactions(GUID, TransactionModule, AccountName, TransactionDate, AmountCredited, AmountDebited, UpdatedBy, CreatedBy, CreatedDate, BankingFlow) VALUES(@GUID, @TransactionModule, @AccountName, @TransactionDate, @AmountCredited, @AmountDebited, @UpdatedBy, @CreatedBy, @CreatedDate, 0)"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)
        cmd.Parameters.AddWithValue("@TransactionModule", TransactionModule.ToString)
        cmd.Parameters.AddWithValue("@AccountName", AccountName.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", AmountCredited)
        cmd.Parameters.AddWithValue("@AmountDebited", AmountDebited)
        cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Sub AddReceiptPayor(ap As Reciept)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeReceiptRegistry SET GUID=@GUID, AccountName=@AccountName, Status=@Status,  Payor=@Payor,    AmountInCash=@AmountInCash, AmountInCheck=@AmountInCheck, CheckInfo=@CheckInfo, AmountInMoneyOrder=@AmountInMoneyOrder, AmountDebited=@AmountDebited, MoneyOrderInfo=@MoneyOrderInfo, CollectingOfficer=@CollectingOfficer, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, Tag=1, TransactionDate=@TransactionDate, ReferenceCheck=@ReferenceCheck, ReferenceCheckDate=@ReferenceCheckDate, Office=@Office  WHERE SerialNo=@SerialNo"
        cmd.Parameters.AddWithValue("@GUID", ap.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", ap.AccountName.ToString) 
        cmd.Parameters.AddWithValue("@SerialNo", ap.SerialNo.ToString)
        cmd.Parameters.AddWithValue("@Status", ap.Status.ToString)
        cmd.Parameters.AddWithValue("@Payor", ap.Payor.ToString)
        cmd.Parameters.AddWithValue("@AmountInCash", ap.AmountInCash.ToString)
        cmd.Parameters.AddWithValue("@AmountInCheck", ap.AmountInCheck.ToString)
        cmd.Parameters.AddWithValue("@CheckInfo", ap.CheckInfo.ToString)
        cmd.Parameters.AddWithValue("@AmountInMoneyOrder", ap.AmountInMoneyOrder.ToString)
        cmd.Parameters.AddWithValue("@AmountDebited", 0)
        cmd.Parameters.AddWithValue("@MoneyOrderInfo", ap.MoneyOrderInfo.ToString)
        cmd.Parameters.AddWithValue("@CollectingOfficer", ap.CollectingOfficer.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ap.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", ap.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@ReferenceCheck", ap.ReferenceCheck.ToString)
        cmd.Parameters.AddWithValue("@ReferenceCheckDate", ap.ReferenceCheckDate.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", ap.TransactionDate.ToString)
         cmd.Parameters.AddWithValue("@Office", ap.Office.ToString)
         
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Sub Revertpayors(GUID As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE OfficeTransactions WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", GUID.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DeleteAllRecieptBooks(GUID As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE OfficeReceiptBooks WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", GUID.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using



    End Sub





    Function GetAvailableReceipts(guid As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SerialNo FROM OfficeReceiptRegistry WHERE Status='Available' AND ReceiptBookGUID=@ReceiptBookGUID  ORDER BY id ASC"
        cmd.Parameters.AddWithValue("@ReceiptBookGUID", guid.ToString)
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



    Function GetRecieptIssuance() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeReceiptRegistry.* FROM OfficeReceiptRegistry INNER JOIN Transactions ON OfficeTransactions.GUID=OfficeReceiptRegistry.GUID WHERE SerialNo LIKE '%' + @Search + '%' OR Payor  LIKE '%' + @Search + '%' AND OfficeReceiptRegistry.Office=@Office "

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


    Function SelectRecieptBook() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeRecieptBooks "




    End Function




    Sub DeleteTransactions(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE OfficeTransactions WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Function DisplayRecieptIssuance(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeReceiptRegistry.* FROM OfficeReceiptRegistry INNER JOIN OfficeTransactions ON OfficeTransactions.GUID=OfficeReceiptRegistry.GUID WHERE OfficeReceiptRegistry.Office=@Office  AND SerialNo LIKE '%' + @Search + '%' OR Payor  LIKE '%' + @Search + '%' "
        cmd.Parameters.AddWithValue("@Search", search.ToString)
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


    Shared Function RecieptDetails(guid As String) As Reciept

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeReceiptRegistry WHERE GUID=@GUID "
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)
         
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim rds As New Reciept
            While reader.Read

                rds.GUID = reader("GUID").ToString
                rds.AccountName = reader("AccountName").ToString
                rds.SerialNo = reader("SerialNo").ToString
                rds.Status = reader("Status").ToString
                rds.Payor = reader("Payor").ToString
                rds.AmountInCash = reader("AmountInCash").ToString
                rds.AmountInCheck = reader("AmountInCheck").ToString
                rds.AmountInMoneyOrder = reader("AmountInMoneyOrder").ToString
                rds.AmountCredited = reader("AmountCredited").ToString
                rds.AmountDebited = reader("AmountDebited").ToString
                rds.AmountDebited = reader("AmountNet").ToString
                rds.CheckInfo = reader("CheckInfo").ToString
                rds.MoneyOrderInfo = reader("MoneyOrderInfo").ToString
                rds.Tag = reader("Tag").ToString
                rds.TransactionDate = reader("TransactionDate").ToString
                rds.ReferenceCheck = reader("ReferenceCheck").ToString
                rds.ReferenceCheckDate = reader("ReferenceCheckDate").ToString
                rds.UpdatedBy = reader("UpdatedBy").ToString
                rds.UpdatedDate = reader("UpdatedDate").ToString
                rds.CreatedBy = reader("CreatedBy").ToString
                rds.CreatedDate = reader("CreatedDate").ToString
                rds.CollectingOfficer = reader("CollectingOfficer").ToString

            End While
            Return rds
            con.Close()
        End Using

    End Function



    Sub EditIssuance(r As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeReceiptRegistry SET  AccountName=@AccountName, Status=@Status,  Payor=@Payor, AmountInCash=@AmountInCash, AmountInCheck=@AmountInCheck, CheckInfo=@CheckInfo, AmountInMoneyOrder=@AmountInMoneyOrder, MoneyOrderInfo=@MoneyOrderInfo, CollectingOfficer=@CollectingOfficer, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, Tag=1, TransactionDate=@TransactionDate, ReferenceCheck=@ReferenceCheck, ReferenceCheckDate=@ReferenceCheckDate  WHERE SerialNo=@SerialNo "
        '  cmd.Parameters.AddWithValue("@GUID", r.GUID.ToString)
        cmd.Parameters.AddWithValue("@AccountName", r.AccountName.ToString)
        cmd.Parameters.AddWithValue("@Status", r.Status.ToString)
        cmd.Parameters.AddWithValue("@Payor", r.Payor.ToString)
        cmd.Parameters.AddWithValue("@AmountInCash", r.AmountInCash)
        cmd.Parameters.AddWithValue("@AmountInCheck", r.AmountInCheck)
        cmd.Parameters.AddWithValue("@CheckInfo", r.CheckInfo.ToString)
        cmd.Parameters.AddWithValue("@AmountInMoneyOrder", r.AmountInMoneyOrder.ToString)
        cmd.Parameters.AddWithValue("@MoneyOrderInfo", r.MoneyOrderInfo.ToString)
        cmd.Parameters.AddWithValue("@CollectingOfficer", r.CollectingOfficer.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", r.UpdatedBy.ToString) 
        cmd.Parameters.AddWithValue("@UpdatedDate", r.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@TransactionDate", r.TransactionDate.ToString)
        cmd.Parameters.AddWithValue("@ReferenceCheck", r.ReferenceCheck.ToString)
        cmd.Parameters.AddWithValue("@ReferenceCheckDate", r.ReferenceCheckDate.ToString)
        cmd.Parameters.AddWithValue("@SerialNo", r.SerialNo.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Sub EditRecietTransaction(ut As Reciept)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeTransactions SET AmountCredited=@AmountCredited, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", ut.GUID.ToString)
        cmd.Parameters.AddWithValue("@AmountCredited", ut.AmountCredited.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ut.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", ut.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub InsertRegistryBreakDown(ReceiptRegistryGUID As String, AccountCode As String, Particular As String, Amount As Decimal, Fund As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeRegistryBreakdown(ReceiptRegistryGUID, AccountCode, Particular, Amount, Fund) VALUES(@ReceiptRegistryGUID, @AccountCode, @Particular, @Amount, @Fund)"
        cmd.Parameters.AddWithValue("@ReceiptRegistryGUID", ReceiptRegistryGUID.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", AccountCode.ToString)
        cmd.Parameters.AddWithValue("@Particular", Particular.ToString)
        cmd.Parameters.AddWithValue("@Amount", Amount)
        cmd.Parameters.AddWithValue("@Fund", Fund.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close() 
        End Using

    End Sub


    Function GetRegistryBreakdowns(ReceiptRegistryGUID As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM  OfficeRegistryBreakdown  WHERE ([ReceiptRegistryGUID] = @ReceiptRegistryGUID)"
        cmd.Parameters.AddWithValue("@ReceiptRegistryGUID", ReceiptRegistryGUID.ToString)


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


    Shared Sub DeleteRecieptBreakDown(id As Integer)
         
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeRegistryBreakdown WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub




    Shared Sub DeleteCollectionTransaction(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeTransactions WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", guid.ToString)

        Using con
            con.Open() 
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

     

    Function ViewCashonhands(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT *, Collected-Deposited as ForDeposit FROM [vwTotalCashCollectedAndDeposited] WHERE ([Collected] > Deposited) AND Office=@Office"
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



    'Shared Function ReadRecipetSerial() As List(Of Integer)

    '    Dim con As New SqlConnection(conString.ToString)
    '    Dim cmd As New SqlCommand

    '    cmd.Connection = con
    '    cmd.CommandText = "SELECT * FROM OfficeReceiptBooks"

    '    Using con
    '        con.Open()
    '        Dim reader As SqlDataReader = cmd.ExecuteReader
    '        Dim data As List(Of Integer)
    '        While reader.Read

    '            ' data.Add(CInt(reader("ID")), CInt  ))
    '        End While
    '        Return data 
    '        con.Close()

    '    End Using

    'End Function



















End Class
