Imports System.Data.SqlClient
Imports System.Data
Imports System.Configuration
Imports System.Web.Configuration
Imports System.IO
Imports System.Drawing
Imports Microsoft.VisualBasic

Public Class Disbursement

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    Private _id As Integer
    Private _Guid As String
    Private _ObligationGuid As String
    Private _Payee As String
    Private _FundSource As String
    Private _DisburseDate As String
    Private _DisburseCN As String
    Private _DisAmount As Decimal
    Private _DisLessAmount As Decimal
    Private _DisAmountTotal As String
    Private _ModeofPayment As String
    Private _ORNumber As String
    Private _ReleasesCN As String
    Private _RelAmount As String
    Private _AdaNumber As String
    Private _RelesDate As String
    Private _Office As String
    Private _Office2 As String
    Private _CreatedDate As String
    Private _CreatedBy As String
    Private _UpdatedBy As String
    Private _RelCreated As String
    Private _RelUpdate As String
    Private _sGuIds As String
    Private _DisburseGuid As String
    Private _NCASchedule As String 
    Private _CheckNo As String
    Private _AccountName As String
    Private _Status As String
    Private _Remarks As String

    Public Property id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(value As String)
            _Guid = value
        End Set
    End Property
    Public Property ObligationGuid() As String
        Get
            Return _ObligationGuid
        End Get
        Set(value As String)
            _ObligationGuid = value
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
    Public Property FundSource() As String
        Get
            Return _FundSource
        End Get
        Set(value As String)
            _FundSource = value
        End Set
    End Property
    Public Property DisburseDate() As String
        Get
            Return _DisburseDate
        End Get
        Set(value As String)
            _DisburseDate = value
        End Set
    End Property
    Public Property DisburseCN() As String
        Get
            Return _DisburseCN
        End Get
        Set(value As String)
            _DisburseCN = value
        End Set
    End Property
    Public Property DisAmountTotal() As String
        Get
            Return _DisAmountTotal
        End Get
        Set(value As String)
            _DisAmountTotal = value
        End Set
    End Property
    Public Property ReleseDate() As String
        Get
            Return _RelesDate
        End Get
        Set(value As String)
            _RelesDate = value
        End Set
    End Property
    Public Property DisAmount() As Decimal
        Get
            Return _DisAmount
        End Get
        Set(value As Decimal)
            _DisAmount = value
        End Set
    End Property
    Public Property DisLessAmount() As Decimal
        Get
            Return _DisLessAmount
        End Get
        Set(value As Decimal)
            _DisLessAmount = value
        End Set
    End Property
    Public Property ModeofPayment() As String
        Get
            Return _ModeofPayment
        End Get
        Set(value As String)
            _ModeofPayment = value
        End Set
    End Property
    Public Property NCASchedule() As String
        Get
            Return _NCASchedule
        End Get
        Set(value As String)
            _NCASchedule = value
        End Set
    End Property
    Public Property ORNumber() As String
        Get
            Return _ORNumber
        End Get
        Set(value As String)
            _ORNumber = value
        End Set
    End Property
    Public Property sGuId() As String
        Get
            Return _sGuIds
        End Get
        Set(value As String)
            _sGuIds = value
        End Set
    End Property
    Public Property DisburseGuid As String
        Get
            Return _DisburseGuid
        End Get
        Set(value As String)
            _DisburseGuid = value
        End Set
    End Property
    Public Property ReleasesCN() As String
        Get
            Return _ReleasesCN
        End Get
        Set(value As String)
            _ReleasesCN = value
        End Set
    End Property
    Public Property RelAmount() As String
        Get
            Return _RelAmount
        End Get
        Set(value As String)
            _RelAmount = value
        End Set
    End Property
    Public Property AdaNumber() As String
        Get
            Return _AdaNumber
        End Get
        Set(value As String)
            _AdaNumber = value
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
    Public Property Office2() As String
        Get
            Return _Office2
        End Get
        Set(value As String)
            _Office2 = value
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
    Public Property CreatedBy() As String
        Get
            Return _CreatedBy
        End Get
        Set(value As String)
            _CreatedBy = value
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
    Public Property RelCreated() As String
        Get
            Return _RelCreated
        End Get
        Set(value As String)
            _RelCreated = value
        End Set
    End Property
    Public Property RelUpdate() As String
        Get
            Return _RelUpdate
        End Get
        Set(value As String)
            _RelUpdate = value
        End Set
    End Property
    Public Property CheckNo() As String
        Get
            Return _CheckNo
        End Get
        Set(value As String)
            _CheckNo = value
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
    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(value As String)
            _Status = value
        End Set
    End Property 
    Public Property Remarks() As String
        Get
            Return _Remarks
        End Get
        Set(value As String)
            _Remarks = value
        End Set
    End Property


    '<CONTROLS STARTS HERE>

    ''' <summary>
    ''' Disbursements
    ''' </summary>
    ''' <param name="db"></param>
    ''' <remarks></remarks>


    Public Sub InsertDisburse(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDisbursement(Guid, Payee, DisburseDate, DisburseCN,  Remarks, OfficesAcc,  CreatedDate, CreatedBy) VALUES(@Guid,  @Payee, @DisburseDate, @DisburseCN,  @Remarks, @OfficesAcc, getdate(), @CreatedBy)"

        cmd.Parameters.AddWithValue("@Guid", db.Guid.ToString)
        ' cmd.Parameters.AddWithValue("@ObligationGuid", db.ObligationGuid.ToString)
        cmd.Parameters.AddWithValue("@Payee", db.Payee.ToString)
        cmd.Parameters.AddWithValue("@DisburseDate", db.DisburseDate.ToString)
        cmd.Parameters.AddWithValue("@DisburseCN", db.DisburseCN.ToString)
        'cmd.Parameters.AddWithValue("@DisAmount", db.DisAmount)
        'cmd.Parameters.AddWithValue("@DisLessAmount", db.DisLessAmount)
        cmd.Parameters.AddWithValue("@Remarks", db.Remarks.ToString)
        cmd.Parameters.AddWithValue("@OfficesAcc", db.Office.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", db.CreatedBy.ToString)

        'ModeofPayment, ORnumber, ReleasesCN, RelAmount, AdaNumber,
         
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Public Sub InsertDisburseTotalAmounts(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET DisAmount=@DisAmount, DisLessAmount=@DisLessAmount WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", db.Guid.ToString) 
        cmd.Parameters.AddWithValue("@DisAmount", db.DisAmount)
        cmd.Parameters.AddWithValue("@DisLessAmount", db.DisLessAmount)
         
        'ModeofPayment, ORnumber, ReleasesCN, RelAmount, AdaNumber,

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Public Sub ReduceDisburseTotalAmounts(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET DisAmount= DisAmount + @DisAmount, DisLessAmount= DisLessAmount + @DisLessAmount WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", db.Guid.ToString)
        cmd.Parameters.AddWithValue("@DisAmount", db.DisAmount)
        cmd.Parameters.AddWithValue("@DisLessAmount", db.DisLessAmount)

        'ModeofPayment, ORnumber, ReleasesCN, RelAmount, AdaNumber,

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Function SumDisbursed(off As String, year As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(DisAmount) As da, SUM(DisLessAmount) As dla FROM OfficeDisbursement WHERE DATEPART(YEAR, DisburseDate)=@Year "
        cmd.Parameters.AddWithValue("@OfficesAcc", off.ToString)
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

    Public Function ViewDisburse(ObligationGuid As String, Off As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT id, Guid, Payee, DisburseDate, DisburseCN, DisAmount, DisLessAmount, DisAmountTotal, Remarks FROM OfficeDisbursement WHERE OfficesAcc=@OfficesAcc AND ObligationGuid=@ObligationGuid ORDER BY CreatedDate "
        cmd.Parameters.AddWithValue("@ObligationGuid", ObligationGuid.ToString)
        cmd.Parameters.AddWithValue("@OfficesAcc", Off.ToString)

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


    Shared Function DisbursementProfile(guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursement  WHERE Guid=@Guid    "
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dp As New Disbursement

            While reader.Read

                dp.DisburseCN = reader("DisburseCN").ToString
                dp.DisAmount = reader("DisAmount").ToString
                dp.DisLessAmount = reader("DisLessAmount").ToString
                dp.Remarks = reader("Remarks").ToString
            End While
            Return dp
            con.Close()
        End Using


    End Function


    Public Function ViewDisbursementPayess(disburseGuid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursementPayees WHERE DisburseGuid=@DisburseGuid ORDER By id DESC    "
        cmd.Parameters.AddWithValue("@DisburseGuid", disburseGuid.ToString)
    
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


    Public Function ViewSearchDisbursementPayess(search As String, year As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeDisbursementPayees.Guid, OfficeDisbursementPayees.DisburseGuid, OfficeDisbursement.DisburseCN, OfficeDisbursementPayees.Payee, OfficeDisbursementPayees.TotalAmount, OfficeDisbursementPayees.ReleasePayee, OfficeDisbursement.DisAmountTotal, OfficeDisbursement.DisburseDate FROM OfficeDisbursementPayees INNER JOIN OfficeDisbursement ON OfficeDisbursementPayees.DisburseGuid=OfficeDisbursement.Guid WHERE ReleasePayee='True' "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (OfficeDisbursementPayees.Payee LIKE '%' + @s + '%' OR  OfficeDisbursement.DisburseCN LIKE '%' + @s + '%' )"
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND DATEPART(YEAR, OfficeDisbursement.DisburseDate)=@Year "
        End If

        cmd.CommandText += " ORDER BY DisburseDate DESC"

        cmd.Parameters.AddWithValue("@s", search.ToString)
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




     




    Function DisplayDeductions() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDeductionList "
 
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


    Shared Sub InsertDeductions(deductions As String, Description As String, Code As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDeductionList(Deductions, Description, Code) VALUES(@Deductions, @Description, @Code) "
        cmd.Parameters.AddWithValue("@Deductions", deductions.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        cmd.Parameters.AddWithValue("@Code", Code.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteDuction(id As Integer)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM OfficeDeductionList WHERE id=@id "
        cmd.Parameters.AddWithValue("@id", id)
     
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using



    End Sub




    Function DisplayDeductionPercentage() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursementPercentages ORDER BY id ASC "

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

    Shared Sub ReplicatePayeesToNewVoucher()

    End Sub





    Shared Sub DeletePayee(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeDisbursementPayees WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Public Function ViewDisbursement(ObligationGuid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT id, Guid, Payee, DisburseDate, DisburseCN, DisAmount, DisLessAmount, DisAmountTotal, CreatedBy, CreatedDate FROM OfficeDisbursement WHERE ObligationGuid=@ObligationGuid ORDER BY CreatedDate "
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


    Function GetDisbursementDeductions(PayeeGuid As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursementDeductions WHERE PayeeGuid=@PayeeGuid"
        cmd.Parameters.AddWithValue("@PayeeGuid", PayeeGuid.ToString)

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



    Function DisplayDisbursementDeductions(PayeeGuid As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursementDeductions WHERE PayeeGuid=@PayeeGuid"
        cmd.Parameters.AddWithValue("@PayeeGuid", PayeeGuid.ToString)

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



    Public Function ViewDisbursementVouchers(search As String, office As String, year As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT GuId, CheckNo, FundSource, RelAmount, ModeofPayment, RelesDate  FROM OfficeRelease WHERE OfficeCas=@OfficeCas"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (CheckNo LIKE '%' + @s + '%'   )"
        End If
        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND DATEPART(YEAR, RelesDate)=@Year"
        End If


        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@OfficeCas", office.ToString)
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

    Public Function ViewDisbursementVouchersDateRange(search As String, office As String, year As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "   SELECT GuId, CheckNo, FundSource, RelAmount, ModeofPayment, RelesDate  FROM OfficeRelease WHERE OfficeCas=@OfficeCas"
        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (CheckNo LIKE '%' + @s + '%'  )"
        End If
        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND DATEPART(YEAR, RelesDate)=@Year"
        End If


        cmd.CommandText += " AND  RelesDate BETWEEN @d1 AND @d2"


        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@OfficeCas", office.ToString)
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


    Function GetPayessDisbursement(controlnumber As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Payee FROM OfficeDisbursement WHERE DisburseCN=@DisburseCN"
        cmd.Parameters.AddWithValue("@DisburseCN", controlnumber.ToString)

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


    Shared Sub UpdatePayeeReleaseStatus(guid As String, release As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementPayees SET ReleasePayee=@ReleasePayee WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@ReleasePayee", release)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using



    End Sub



    Sub deleterdis(ByVal id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeDisbursement WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()

            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub Updatedd(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET ObligationGuid=@ObligationGuid, DisburseDate=@DisburseDate, DisburseCN=@DisburseCN, UpdatedBy=@UpdatedBy, UpdatedDate=getdate() WHERE Guid=@Guid "

        cmd.Parameters.AddWithValue("@Guid", db.Guid.ToString)
        cmd.Parameters.AddWithValue("@ObligationGuid", db.ObligationGuid.ToString)
        cmd.Parameters.AddWithValue("@DisburseDate", db.DisburseDate.ToString)
        cmd.Parameters.AddWithValue("@DisburseCN", db.DisburseCN.ToString)
        cmd.Parameters.AddWithValue("@DisAmount", db.DisAmount.ToString)
        cmd.Parameters.AddWithValue("@UpdateBy", db.UpdatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub Updateds(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET ModeofPayment=@ModeofPayment,  ORnumber=@ORnumber, ReleasesCN=@ReleasesCN, RelAmount=@RelAmount, AdaNumber=@AdaNumber, RelUpdate=@RelUpdate, RelUpdateDate=getdate() WHERE Guid=@Guid "


        cmd.Parameters.AddWithValue("@ModeofPayment", db.ModeofPayment.ToString)
        cmd.Parameters.AddWithValue("@ORnumber", db.ORNumber.ToString)
        cmd.Parameters.AddWithValue("@ReleasesCN", db.ReleasesCN.ToString)
        cmd.Parameters.AddWithValue("@RelAmount", db.RelAmount.ToString)
        cmd.Parameters.AddWithValue("@AdaNumber", db.AdaNumber.ToString)
        cmd.Parameters.AddWithValue("@RelUpdate", db.RelUpdate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Private _counter As String
    Public Property counter() As String
        Get
            Return _counter
        End Get
        Set(value As String)
            _counter = value
        End Set
    End Property

    Shared Function CountDis(ObligationGuid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) As count FROM OfficeDisbursement WHERE ObligationGuid=@ObligationGuid"
        cmd.Parameters.AddWithValue("@ObligationGuid", ObligationGuid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim gg As New Disbursement
            While reader.Read
                gg.counter = reader("count").ToString
            End While
            Return gg
            con.Close()
        End Using
    End Function

    Public Function CountDis() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(ObiligationGuid) FROM OfficeDisbursement "

        Using con
            con.Open()
            Dim read As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(read)
            Dim ds As New DataSet
            ds.Tables.Add(dt)
            Return ds
            con.Close()
        End Using

    End Function

    Shared Function GetDisbursementProfile(guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursement WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim gg As New Disbursement
            While reader.Read
                gg.RelAmount = reader("DisAmount").ToString
                gg.DisburseCN = reader("DisburseCN").ToString
                gg.DisAmountTotal = reader("DisAmountTotal").ToString
            End While
            Return gg
            con.Close()
        End Using
    End Function



    ''' <summary>
    ''' Release
    ''' </summary>
    ''' <param name="sg"></param>
    ''' <param name="sf"></param>
    ''' <returns></returns>
    ''' <remarks></remarks>


    Function SearchRes(ByVal sg As Disbursement, sf As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursement WHERE OfficesAcc=@OfficesAcc AND  (DisburseCN LIKE '%' + @DisburseCN + '%' OR Payee LIKE '%' + @Payee + '%') "
        cmd.Parameters.AddWithValue("@DisburseCN", sg.DisburseCN.ToString)
        cmd.Parameters.AddWithValue("@Payee", sg.Payee.ToString)
        cmd.Parameters.AddWithValue("@OfficesAcc", sf.ToString)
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

    Public Sub InsertReleases(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficeRelease WHERE ReleasesCN=@ReleasesCN"

        cmd.Parameters.AddWithValue("@GuId", db.sGuId.ToString)
        'cmd.Parameters.AddWithValue("@Disburseguid", db.DisburseGuid.ToString)
        cmd.Parameters.AddWithValue("@Payee", db.Payee.ToString)
        cmd.Parameters.AddWithValue("@FundSource", db.FundSource.ToString)
        cmd.Parameters.AddWithValue("@AccountName", db.AccountName.ToString)
        cmd.Parameters.AddWithValue("@CheckNo", db.CheckNo.ToString)
        cmd.Parameters.AddWithValue("@ModeofPayment", db.ModeofPayment.ToString)
        cmd.Parameters.AddWithValue("@ReleasesCN", db.ReleasesCN.ToString)
        cmd.Parameters.AddWithValue("@RelAmount", db.RelAmount.ToString)
        cmd.Parameters.AddWithValue("@ORnumber", db.ORNumber.ToString)
        cmd.Parameters.AddWithValue("@Status", db.Status.ToString)
        cmd.Parameters.AddWithValue("@RelesDate", db.ReleseDate.ToString)
        cmd.Parameters.AddWithValue("@OfficeCas", db.Office2.ToString)
        cmd.Parameters.AddWithValue("@NCASchedule", db.NCASchedule.ToString)
        cmd.Parameters.AddWithValue("@RelCreated", db.RelCreated.ToString)
        cmd.Parameters.AddWithValue("@RelUpdate", db.RelCreated.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar = 0 Then
                cmd.CommandText = "INSERT INTO OfficeRelease(GuId, Payee, FundSource, AccountName, CheckNo, ModeofPayment, ReleasesCN, RelAmount, ORnumber, Status, OfficeCas, NCASchedule, RelesDate, RelCreated, RelDate) VALUES (@GuId,  @Payee, @FundSource, @AccountName, @CheckNo, @ModeofPayment, @ReleasesCN, @RelAmount, @ORnumber, @Status, @OfficeCas, @NCASchedule, @RelesDate, @RelCreated, getdate())"
                cmd.ExecuteNonQuery()
            Else
                Throw New Exception("Control Number Already in the System.")

            End If

            ' cmd.CommandText = "UPDATE OfficeRelease SET  RelAmount=(SELECT SUM(Amount) FROM OfficeReleasePayee WHERE ReleaseGuid=(SELECT Guid FROM OfficeRelease  WHERE ReleasesCN=@ReleasesCN  )) WHERE ReleasesCN=@ReleasesCN  "
            ' cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Public Sub UpdateReleases(ur As Disbursement)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeRelease SET Payee=@Payee, FundSource=@FundSource, AccountName=@AccountName, CheckNo=@CheckNo, ModeofPayment=@ModeofPayment, ReleasesCN=@ReleasesCN, RelAmount=@RelAmount, ORnumber=@ORnumber, RelUpdate=@RelUpdate WHERE GuId=@GuId"

        cmd.Parameters.AddWithValue("@GuId", ur.sGuId.ToString)
        cmd.Parameters.AddWithValue("@Payee", ur.Payee.ToString)
        cmd.Parameters.AddWithValue("@FundSource", ur.FundSource.ToString)
        cmd.Parameters.AddWithValue("@AccountName", ur.AccountName.ToString)
        cmd.Parameters.AddWithValue("@CheckNo", ur.CheckNo.ToString)
        cmd.Parameters.AddWithValue("@ModeofPayment", ur.ModeofPayment.ToString)
        cmd.Parameters.AddWithValue("@ReleasesCN", ur.ReleasesCN.ToString)
        cmd.Parameters.AddWithValue("@RelAmount", ur.RelAmount.ToString)
        cmd.Parameters.AddWithValue("@ORnumber", ur.ORNumber.ToString)
        cmd.Parameters.AddWithValue("@RelUpdate", ur.RelUpdate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function DisbursementAmountTotal(guid As String) As Integer
        Dim con As SqlConnection = New SqlConnection(conString)
        Dim cmd As SqlCommand = New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(DisAmountTotal) FROM OfficeDisbursement WHERE ObligationGuid=@ObligationGuid"
        cmd.Parameters.AddWithValue("@ObligationGuid", guid.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using

    End Function



    Public Sub UpdateRelease(ByVal db As Disbursement)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeRelease SET Status=@Status, RelUpdate=@RelUpdate, RelUpdateDate=getdate() WHERE GuId=@GuId"

        cmd.Parameters.AddWithValue("@GuId", db.Guid.ToString)
        cmd.Parameters.AddWithValue("@Status", db.Status.ToString)
        cmd.Parameters.AddWithValue("@RelUpdate", db.RelCreated.ToString)

        Using con
            con.Open()

            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Public Function ViewRes(ByVal sGuid As String, ByVal ss As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT iD, GuId, Payee, FundSource, CheckNo, ModeofPayment, ReleasesCN, RelAmount, AmountDebited, ORnumber, RelesDate, Status, AdaNumber FROM [dbo].[OfficeRelease] WHERE OfficeCas=@OfficeCas AND GuId=@GuId ORDER BY RelDate"
        cmd.Parameters.AddWithValue("@GuId", sGuid.ToString)
        cmd.Parameters.AddWithValue("@OfficeCas", ss.ToString)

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


    Shared Function GetReleaseProfile(guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeRelease WHERE GuId=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim gp As New Disbursement
            While reader.Read

                gp.Guid = reader("GuId").ToString
                gp.CheckNo = reader("CheckNo").ToString
                gp.ModeofPayment = reader("ModeofPayment").ToString
                gp.ReleasesCN = reader("ReleasesCN").ToString
                gp.RelAmount = reader("RelAmount").ToString
                gp.ReleseDate = reader("RelesDate").ToString
                gp.FundSource = reader("FundSource").ToString
                gp.NCASchedule = reader("NCASchedule").ToString
                gp.Status = reader("Status").ToString
                gp.AccountName = reader("AccountName").ToString
                gp.ORNumber = reader("ORnumber").ToString


            End While
            con.Close()
            Return gp
        End Using


    End Function

    Function GetReleasePayees(guid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeReleasePayee WHERE ReleaseGuid=@ReleaseGuid"
        cmd.Parameters.AddWithValue("@ReleaseGuid", guid.ToString)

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




    Sub deleteres(ByVal guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeRelease WHERE GuId=@GuId"
        cmd.Parameters.AddWithValue("@GuId", guid)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub deleteresguid(ByVal guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeRelease WHERE GuId=@GuId"
        cmd.Parameters.AddWithValue("@GuId", guid)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function GetRelease(gg As String) As DataTable
        Dim con As SqlConnection = New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT (OfficeDisbursement.DisburseDate) As Disbursement_Date, (OfficeDisbursement.DisburseCN) As Disbursement_Control_Number, (OfficeDisbursement.Payee) As Payee, (OfficeDisbursement.DisAmount) As Disbursemnt_Amount, OfficeRelease.ModeofPayment, (OfficeRelease.ReleasesCN) As Release_Control_Number, OfficeRelease.ORnumber, (OfficeRelease.RelesDate) As Release_Date  FROM OfficeDisbursement LEFT JOIN OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid WHERE OfficeRelease.OfficeCas=@OfficeCas"
        cmd.Parameters.AddWithValue("@OfficeCas", gg.ToString)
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

    Shared Function RelVal(Guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ModeofPayment, ReleasesCN, ORnumber WHERE Disburseguid=@Disburseguid"
        cmd.Parameters.AddWithValue("@Disburseguid", Guid.ToString)

        Using con
            con.Open()
            Dim read As SqlDataReader = cmd.ExecuteReader
            Dim rel As New Disbursement
            While read.Read
                rel.ModeofPayment = read("ModeofPayment").ToString
                rel.ReleasesCN = read("ReleasesCN").ToString
                rel.ORNumber = read("ORnumber").ToString
            End While
            Return rel
            con.Close()
        End Using

    End Function


    ', year As String, mode As String, d1 As String, d2 As String,

    Function GetAllRelease(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  OfficeDisbursement.Guid, CheckNo, OfficeRelease.Payee, RelAmount, ModeofPayment, RelesDate FROM OfficeRelease INNER JOIN OfficeDisbursement ON OfficeRelease.Disburseguid=OfficeDisbursement.Guid WHERE OfficeCas=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (CheckNo LIKE '%' + @s + '%' OR OfficeRelease.Payee LIKE '%' + @s + '%' )"
        End If
        'If Not String.IsNullOrEmpty(year.ToString) Then
        '    cmd.CommandText += " AND (DATEPART(YEAR, RelesDate)=@Year )"
        'End If
        'If Not String.IsNullOrEmpty(mode.ToString) Then
        '    cmd.CommandText += " AND (ModeofPayment=@ModeofPayment )"
        'End If

        ' cmd.CommandText += "  AND ( RelesDate BETWEEN @d1 AND @d2 ) ORDER BY RelesDate DESC"

        cmd.Parameters.AddWithValue("@s", search.ToString)
        'cmd.Parameters.AddWithValue("@Year", year.ToString)
        'cmd.Parameters.AddWithValue("@ModeofPayment", mode.ToString)
        'cmd.Parameters.AddWithValue("@d1", d1.ToString)
        'cmd.Parameters.AddWithValue("@d2", d2.ToString)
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




    Function AllRes(off As String, dates1 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT  Modeofpayment, SUM(RelAMount) As ReleaseAmount FROM OfficeRelease WHERE DATEPART(YEAR, RelesDate)=@DD  AND OfficeCas=@OfficeCas Group By Modeofpayment "
        cmd.Parameters.AddWithValue("@OfficeCas", off.ToString)
        cmd.Parameters.AddWithValue("@DD", dates1.ToString)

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


    Function ViewReleases(Disburseguid As String, Off As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ModeofPayment, ReleasesCN, RelAmount, ORNumber, RelesDate FROM OfficeRelease WHERE OfficeCas=@OfficeCas AND Disburseguid=@Disburseguid  "
        cmd.Parameters.AddWithValue("@Disburseguid", Disburseguid.ToString)
        cmd.Parameters.AddWithValue("@OfficeCas", Off.ToString)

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



    Shared Sub InsertReleasePayee(Guid As String, DisburseGuid As String, ReleaseGuid As String, payee As String, Amount As Decimal, Account As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeReleasePayee(Guid, DisbursementPayeeGuid, ReleaseGuid, Payee, Amount, AccountNumber, DateAdded) VALUES(@Guid, @DisbursementPayeeGuid, @ReleaseGuid, @Payee, @Amount, @AccountNumber, getdate())"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@DisbursementPayeeGuid", DisburseGuid.ToString)
        cmd.Parameters.AddWithValue("@ReleaseGuid", ReleaseGuid.ToString)
        cmd.Parameters.AddWithValue("@Payee", payee.ToString)
        cmd.Parameters.AddWithValue("@Amount", Amount)
        cmd.Parameters.AddWithValue("@AccountNumber", Account.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub UpdateReleasePayee(Guid As String, payee As String, Amount As Decimal, Account As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeReleasePayee SET    Payee=@Payee, Amount=@Amount, AccountNumber=@AccountNumber WHERE  Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Payee", payee.ToString)
        cmd.Parameters.AddWithValue("@Amount", Amount)
        cmd.Parameters.AddWithValue("@AccountNumber", Account)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub UpdatePayeeAvaialable(Guid As String, avail As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementPayees SET ReleasePayee=@ReleasePayee WHERE guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@ReleasePayee", avail)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub DeleteReleasePayee(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeReleasePayee WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Function GetReleasePayee(DisburseGuid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeReleasePayee WHERE DisburseGuid=@DisburseGuid"
        cmd.Parameters.AddWithValue("@DisburseGuid", DisburseGuid.ToString)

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





    '' Multiple Vouchers Same Payee Check
    '' ADA Different Payee



    Shared Sub ObligationPayeeBulk(Guid As String, ObligationGuid As String, DisburseGuid As String, ObligationCN As String, Payee As String, NetAmount As Decimal, Deductions As Decimal, DateAdded As String)
         
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDisbursementPayees(Guid, ObligationGuid, DisburseGuid, ObligationCN, Payee, NetAmount, Deductions, DateAdded, ReleasePayee)VALUES(@Guid, @ObligationGuid, @DisburseGuid, @ObligationCN, @Payee, @NetAmount, @Deductions, @DateAdded, 1)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@ObligationGuid", ObligationGuid.ToString)
        cmd.Parameters.AddWithValue("@DisburseGuid", DisburseGuid.ToString)
        cmd.Parameters.AddWithValue("@ObligationCN", ObligationCN.ToString)
        cmd.Parameters.AddWithValue("@Payee", Payee.ToString)
        cmd.Parameters.AddWithValue("@NetAmount", NetAmount)
        cmd.Parameters.AddWithValue("@Deductions", Deductions)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub



    Shared Function GetDisburseguid(Guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursement WHERE ObligationGuid=@ObligationGuid"
        cmd.Parameters.AddWithValue("@ObligationGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ds As New Disbursement
            While reader.Read
                ds.ObligationGuid = reader("ObligationGuid").ToString
                ds.Guid = reader("Guid").ToString

            End While
            Return ds
            con.Close()
        End Using

    End Function

    Shared Function GetObligationguid(Guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT OfficeObligation.guid, OfficeDisbursement.Guid FROM OfficeObligation INNER JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid  WHERE OfficeDisbursement.Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ds As New Disbursement
            While reader.Read
                ds.ObligationGuid = reader("guid").ToString
            End While
            Return ds
            con.Close()
        End Using

    End Function


    Shared Sub VoucherTax(guid As String, DisLessAmount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET DisLessAmount= DisLessAmount + @DisLessAmount WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@DisLessAmount", DisLessAmount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub PayeeTax(guid As String, Deductions As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementPayees SET Deductions= Deductions + @Deductions WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@Deductions", Deductions.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditGrossAmountAdd(Guid As String, GrossAmount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET DisAmount= DisAmount + @DisAmount WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@DisAmount", GrossAmount)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Function FilterDeductions(disburseguid As String, deduction As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeDisbursement.Guid, OfficeDisbursementPayees.Payee, OfficeDisbursementDeductions.TaxType, OfficeDisbursementDeductions.Amount  FROM OfficeDisbursementPayees INNER JOIN OfficeDisbursement ON OfficeDisbursement.Guid=OfficeDisbursementPayees.DisburseGuid INNER JOIN OfficeDisbursementDeductions ON OfficeDisbursementPayees.Guid=OfficeDisbursementDeductions.PayeeGuid  WHERE OfficeDisbursementDeductions.TaxType = @Taxes AND OfficeDisbursement.Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", disburseguid.ToString)
        cmd.Parameters.AddWithValue("@Taxes", deduction.ToString)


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


    Shared Function GetDisbursebyControlNumber(guid As String) As Disbursement

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeDisbursement WHERE DisburseCN=@DisburseCN"
        cmd.Parameters.AddWithValue("@DisburseCN", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim gc As New Disbursement


            While reader.Read

                gc.Guid = reader("Guid").ToString
                gc.Payee = reader("Payee").ToString
                gc.DisburseDate = reader("DisburseDate").ToString
                gc.DisAmount = reader("DisAmount").ToString
                gc.DisLessAmount = reader("DisLessAmount").ToString
                gc.DisAmountTotal = reader("DisAmountTotal").ToString
                gc.Remarks = reader("Remarks").ToString

            End While
            Return gc
            con.Close()
        End Using
    End Function



    Shared Function GetOfficeDisburseGuid(guid As Guid) As Guid

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Guid FROM OfficeDisbursementPayees WHERE DisburseGuid=@DisburseGuid"
        cmd.Parameters.AddWithValue("@DisburseGuid", guid)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using

    End Function

    Function DisplayUserPayee(guid As String) As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeReleasePayee.*, OfficeRelease.* FROM OfficeReleasePayee INNER JOIN OfficeRelease ON OfficeReleasePayee.ReleaseGuid=OfficeRelease.Guid  WHERE DisbursementPayeeGuid=@DisbursementPayeeGuid"
        cmd.Parameters.AddWithValue("@DisbursementPayeeGuid", guid.ToString)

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
