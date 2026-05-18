Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Configuration
Imports Microsoft.VisualBasic

Public Class Obligation

    '' Obligation Database

    Private _Id As Integer
    Private _GUIDed As String
    Private _Type As String
    Private _ObligationDate As String
    Private _AllocationYear As String
    Private _ObligationCN As String
    Private _Amount As String
    Private _DisbursedAmount As Decimal
    Private _FundSource As String
    Private _Expenditure As String
    Private _Address As String
    Private _AmountType As String
    Private _Appropriate As String
    Private _Payee As String
    Private _PRCN As String
    Private _Particulars As String
    Private _Completion As String
    Private _DocumentDate As String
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
    Public Property AllocationYear() As String
        Get
            Return _AllocationYear
        End Get
        Set(value As String)
            _AllocationYear = value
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
    Public Property DisbursedAmount() As String
        Get
            Return _DisbursedAmount
        End Get
        Set(value As String)
            _DisbursedAmount = value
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
    Public Property Address() As String
        Get
            Return _Address
        End Get
        Set(value As String)
            _Address = value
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
    Public Property DocumentDate() As String
        Get
            Return _DocumentDate
        End Get
        Set(value As String)
            _DocumentDate = value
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

    'Insert Obligation


    Public Sub InsertOB(ByVal ob As Obligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeObligation(guid, Type, ObligationDate, ObligationCN, ResponsibilityCenter, Address, AllocationYear, TotalAmount, DisbursedAmount, FundSource, Payee, Office, Particulars, DocumentType, CreatedBy, CreatedDate) VALUES(@guid, @Type, @ObligationDate, @ObligationCN, @ResponsibilityCenter, @Address, @AllocationYear, @TotalAmount, @DisbursedAmount, @FundSource, @Payee, @Office, @Particulars, @DocumentType, @CreatedBy, getdate()) "
        cmd.Parameters.AddWithValue("@guid", ob.GUIDed.ToString)
        cmd.Parameters.AddWithValue("@Type", ob.Type.ToString)
        cmd.Parameters.AddWithValue("@ObligationDate", ob.ObligationDate.ToString)
        cmd.Parameters.AddWithValue("@ObligationCN", ob.ObligationCN.ToString)
        cmd.Parameters.AddWithValue("@ResponsibilityCenter", ob.RCenter.ToString)
        cmd.Parameters.AddWithValue("@Address", ob.Address.ToString)
        cmd.Parameters.AddWithValue("@AllocationYear", ob.AllocationYear.ToString)
        cmd.Parameters.AddWithValue("@TotalAmount", ob.Amount.ToString)
        cmd.Parameters.AddWithValue("@DisbursedAmount", ob.DisbursedAmount.ToString)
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


    Shared Sub AddObligatedAmount(Rcenter As String, type1 As String, Amount As Decimal, Year As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE WorkPlan SET " + type1.ToString + "Obligated= " + type1.ToString + "Obligated + @Oligated WHERE OfficeCode=@Rcenter AND WPYear=@Year"
        cmd.Parameters.AddWithValue("@Oligated", Amount.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", Rcenter.ToString)
        cmd.Parameters.AddWithValue("@Year", Year.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub


    Shared Sub EditedObligatedAmount(Rcenter As String, type1 As String, Amount As Decimal, Year As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE WorkPlan SET " + type1.ToString + "Obligated= " + type1.ToString + "Obligated + @Oligated WHERE OfficeCode=@Rcenter AND WPYear=@Year"
        cmd.Parameters.AddWithValue("@Oligated", Amount.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", Rcenter.ToString)
        cmd.Parameters.AddWithValue("@Year", Year.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub

    Sub UpdtExtraAcc2(ByVal oo As Obligation)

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

    Shared Sub InsertMultipleExpense(obligationguid As String, Type As String, Payee As String, FundSource As String, RCenter As String, Appropriation As String, ExpenseType As String, Amount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeObligationAdvance(OfficeObligationguid, Type, Payee, FundSource, RCenter, Appropriation, ExpenseCode, Amount, DateAdded) VALUES (@OfficeObligationguid, @Type, @Payee, @FundSource, @RCenter, @Appropriation, @ExpenseCode, @Amount, getdate()) "
        cmd.Parameters.AddWithValue("@OfficeObligationguid", obligationguid.ToString)
        cmd.Parameters.AddWithValue("@Type", Type.ToString)
        cmd.Parameters.AddWithValue("@RCenter", RCenter.ToString)
        cmd.Parameters.AddWithValue("@Payee", Payee.ToString)
        cmd.Parameters.AddWithValue("@FundSource", FundSource.ToString)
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



    Sub DeleteExpense(ByVal id As Integer)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeObligationAdvance WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub DeleteObligation(ByVal guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeObligation WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub ObligationDeductTax(guid As String, DisbursedAmount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeObligation SET DisbursedAmount= DisbursedAmount + @DisbursedAmount WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@DisbursedAmount", DisbursedAmount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub InsertMultiplePayees(Guid As String, DisburseGuid As String, Payee As String, NetAmount As Decimal, Deductions As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDisbursementPayees(Guid, DisburseGuid, Payee, NetAmount, Deductions, DateAdded, ReleasePayee) VALUES(@Guid, @DisburseGuid, @Payee, @NetAmount, @Deductions, @DateAdded, 1)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@DisburseGuid", DisburseGuid.ToString)
        cmd.Parameters.AddWithValue("@Payee", Payee.ToString)
        cmd.Parameters.AddWithValue("@NetAmount", NetAmount)
        cmd.Parameters.AddWithValue("@Deductions", Deductions)
        cmd.Parameters.AddWithValue("@DateAdded", Now)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub EditPayees(payeeguid As String, payee As String, NetAmount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementPayees SET Payee=@Payee, NetAmount=@NetAmount WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", payeeguid.ToString)
        cmd.Parameters.AddWithValue("@Payee", payee.ToString)
        cmd.Parameters.AddWithValue("@NetAmount", NetAmount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
          
    End Sub

  


    Shared Sub InsertMultipleDeductions(payeeGuid As String, TaxType As String, Amount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeDisbursementDeductions(PayeeGuid, TaxType, Amount) VALUES(@PayeeGuid, @TaxType, @Amount)"
        cmd.Parameters.AddWithValue("@PayeeGuid", payeeGuid.ToString)
        cmd.Parameters.AddWithValue("@TaxType", TaxType.ToString)
        cmd.Parameters.AddWithValue("@Amount", Amount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub UpdateMultipleVoucher(guid As String, DisAmount As Decimal, DisLessAmount As Decimal)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursement SET DisAmount=@DisAmount, DisLessAmount=@DisLessAmount  WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@DisAmount", DisAmount.ToString)
        cmd.Parameters.AddWithValue("@DisLessAmount", DisLessAmount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub UpdateMultiplePayee(guid As String, NetAmount As Decimal, Payee As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeDisbursementPayees SET Payee=@Payee, NetAmount=@NetAmount  WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)
        cmd.Parameters.AddWithValue("@NetAmount", NetAmount.ToString)
        cmd.Parameters.AddWithValue("@Payee", Payee.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DeleteDisbursement(guid As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeDisbursement WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Shared Sub DeleteDeductions(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeDisbursementDeductions WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close() 
        End Using
          
    End Sub




    Sub UpdateObligation(ByVal ob As Obligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeObligation SET Type=@Type, ObligationDate=@ObligationDate, ObligationCN=@ObligationCN, ResponsibilityCenter=@ResponsibilityCenter, @Address=@Address, AllocationYear=@AllocationYear, TotalAmount=@TotalAmount, DisbursedAmount=@DisbursedAmount, FundSource=@FundSource,  Payee=@Payee, Particulars=@Particulars, DocumentType=@DocumentType, UpdatedBy=@UpdatedBy, UpdatedDate=getdate() WHERE guid=@guid "
        cmd.Parameters.AddWithValue("@guid", ob.GUIDed.ToString)
        cmd.Parameters.AddWithValue("@Type", ob.Type.ToString)
        cmd.Parameters.AddWithValue("@ObligationDate", ob.ObligationDate.ToString)
        cmd.Parameters.AddWithValue("@ObligationCN", ob.ObligationCN.ToString)
        cmd.Parameters.AddWithValue("@ResponsibilityCenter", ob.RCenter.ToString)
        cmd.Parameters.AddWithValue("@Address", ob.Address.ToString)
        cmd.Parameters.AddWithValue("@AllocationYear", ob.AllocationYear.ToString)
        cmd.Parameters.AddWithValue("@TotalAmount", ob.Amount.ToString.ToString)
        cmd.Parameters.AddWithValue("@DisbursedAmount", ob.DisbursedAmount.ToString)
        cmd.Parameters.AddWithValue("@FundSource", ob.FundSource.ToString)
        cmd.Parameters.AddWithValue("@Particulars", ob.Particulars.ToString)
        cmd.Parameters.AddWithValue("@Payee", ob.Payee.ToString)
        cmd.Parameters.AddWithValue("@DocumentType", ob.DocumentType.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", ob.xUpdatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Shared Sub UpdateCompletionDisbursement(guid As String)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeObligation  SET Completion='70%' WHERE GUIDs=@GUIDs"
        cmd.Parameters.AddWithValue("@GUIDs", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub ResetCompletionDisbursement(guid As String)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeObligation  SET Completion='40%' WHERE GUIDs=@GUIDs"
        cmd.Parameters.AddWithValue("@GUIDs", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub upsexp(ByVal ob As Obligation)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        ',
        Using con
            con.Open()
            cmd.CommandText = "UPDATE OfficeObligation  SET Expenditure=@Expenditure WHERE GUIDs=@GUIDs   "
            cmd.Parameters.AddWithValue("@GUIDs", ob.GUIDed.ToString)
            cmd.Parameters.AddWithValue("@Expenditure", ob.Expenditure.ToString)

            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Sub upsat(ByVal ob As Obligation)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con

        Using con
            con.Open()
            cmd.CommandText = "UPDATE OfficeObligation  SET  Type=@Type, AmountType=@AmountType WHERE GUIDs=@GUIDs   "
            cmd.Parameters.AddWithValue("@GUIDs", ob.GUIDed.ToString)
            cmd.Parameters.AddWithValue("@Type", ob.Type.ToString)
            cmd.Parameters.AddWithValue("@AmountType", ob.AmountType.ToString)

            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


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



    Shared Function getObligationProfile(ByVal GUIDed As String) As Obligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM OfficeObligation WHERE guid=@guid "
        cmd.Parameters.AddWithValue("@guid", GUIDed.ToString)

        Using con
            con.Open()
            Dim rds As SqlDataReader = cmd.ExecuteReader
            Dim Go As New Obligation
            While rds.Read

                Go.GUIDed = rds("guid").ToString
                Go.Payee = rds("Payee").ToString
                Go.Type = rds("Type").ToString
                Go.AllocationYear = rds("AllocationYear").ToString
                Go.ObligationDate = rds("ObligationDate").ToString
                Go.ObligationCN = rds("ObligationCN").ToString
                Go.RCenter = rds("ResponsibilityCenter").ToString
                Go.Address = rds("Address").ToString
                Go.Amount = rds("TotalAmount").ToString
                Go.DisbursedAmount = rds("DisbursedAmount").ToString
                '   Go.FundSource = rds("FundSource").ToString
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


    Function GetPayess(obligationguid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Payee FROM OfficeObligationAdvance WHERE OfficeObligationguid=@OfficeObligationguid"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", obligationguid.ToString)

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

    Function GetFundSourceObligation(obligationguid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DISTINCT FundSource FROM OfficeObligationAdvance WHERE OfficeObligationguid=@OfficeObligationguid"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", obligationguid.ToString)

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



     
    Function GetFundSource(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeFundSource WHERE Office=@Office"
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


    Function GetFundSourceDropdown(office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT FundSource FROM OfficeFundSource WHERE Office=@Office UNION SELECT NULL FROM OfficeFundSource WHERE Office=@Office ORDER By FundSource   "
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

    Shared Sub InsertFund(FundSource As String, code As String, Description As String, Office As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeFundSource(FundSource, Description, Code, Office)VALUES(@FundSource, @Description, @Code, @Office)"
        cmd.Parameters.AddWithValue("@FundSource", FundSource.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        cmd.Parameters.AddWithValue("@Code", code.ToString) 
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditFund(id As Integer, FundSource As String, code As String, Description As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeFundSource SET FundSource=@FundSource, Code=@Code, Description=@Description WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)
        cmd.Parameters.AddWithValue("@FundSource", FundSource.ToString)
        cmd.Parameters.AddWithValue("@Code", code.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub DeleteFund(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeFundSource WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    ' Admin View
    Function GetFundSourceAdminView() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Distinct(Office) As Office, COUNT(FundSource) As FundSource FROM OfficeFundSource GROUP BY Office"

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



    Public Function ViewDDL() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Category FROM ExpenseType"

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

    Public Function SelTypes() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  UACSs, ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts) AS At FROM OfficeAccount ORDER by ID"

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

    Public Function ViewDDlOffice() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT   Code, Description FROM Office UNION SELECT NULL, NULL FROM Office ORDER BY Code"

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


    Public Function GridOffice() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT   ID, Code, Description FROM Office ORDER BY Code"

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



    Shared Sub AddOffice(Code As String, Description As String, Location As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Office(Code, Description, Location) VALUES(@Code, @Description, @Location)"
        cmd.Parameters.AddWithValue("@Code", Code.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        cmd.Parameters.AddWithValue("@Location", Location.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub




    Shared Sub DeleteOffice(id As Integer)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Office WHERE ID=@ID"
        cmd.Parameters.AddWithValue("@ID", id)
        

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Public Function ViewDDLUnit() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT codes FROM OfficeUnit"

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

    Public Function ViewEXP() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACS, ISNULL(ISNULL(ISNULL(Expend,' &#160;&#160;' + Program),  '&#160;&#160;&#160;&#160;' + SubProgram),'   &#160;&#160;&#160;&#160;&#160;&#160; '+SpecificProgram) AS Description, Selectable FROM [dbo].[OfficeExpenditure] ORDER BY id".Trim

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

    Public Function EXPDisabled(uacs As String) As Boolean

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Selectable FROM OfficeExpenditure WHERE UACS=@UACS "
        cmd.Parameters.AddWithValue("@UACS", uacs.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar

            con.Close()

        End Using

    End Function

    Public Function ViewAT() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount ORDER by ID"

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

    Public Function viewmooe() As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount WHERE type='MOOE' ORDER by ID"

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

    Public Function viewco() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount WHERE type='CO' ORDER by ID"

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

    Public Function viewps() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount WHERE type='PS' ORDER by ID"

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

    Public Function viewfe() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount WHERE type='FE' ORDER by ID"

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

    Public Function viewdc() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount WHERE type='DC' ORDER by ID"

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

    Public Function viewnce() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UACSs, ISNULL(ISNULL(ISNULL(Accounts,'   &#160;&#160;  ' + SubAccounts), '   &#160;&#160; &#160;&#160;   ' + SpecificAccounts),'   &#160;&#160; &#160;&#160;   ' + SpecificSubAccounts)  AS At FROM OfficeAccount WHERE type='NCE' ORDER by ID"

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

    Public Function ATDisabled(uacss As String) As Boolean

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Selectable FROM OfficeAccount WHERE UACSs=@UACSs"
        cmd.Parameters.AddWithValue("@UACSs", uacss.ToString)
        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using

    End Function



    Public Sub updAT(ByVal upd As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE FROM OfficeAccount SET Status=@Status"
        cmd.Parameters.AddWithValue("@Status", upd.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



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





    Function SODR(ByVal sg As String, ByVal sv As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "  SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType WHERE OfficeObligation.Office=@Office"
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += "  AND (OfficeObligation.ObligationDate LIKE '%' + @Search + '%' OR OfficeObligation.Type LIKE '%' + @Search + '%' OR Appropriate LIKE '%' + @Search + '%' OR OfficeObligation.ObligationCN LIKE '%' + @Search + '%' OR OfficeObligation.Payee LIKE '%' + @Search + '%' OR Expenditure LIKE '%' + @Search + '%' OR RCenter LIKE '%' + @Search + '%')"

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

    Public Function Obli() As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, OfficeObligation.Payee AS PayeeName, DisburseDate, DisburseCN, DisAmountTotal FROM OfficeObligation LEFT JOIN VWDisbursementlatest ON OfficeObligation.GUIDs = ObligationGuid"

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

    '"SELECT OfficeObligation.GUIDs, OfficeObligation.ObligationDate, OfficeObligation.ObligationCN, OfficeObligation.Amount, OfficeObligation.Payee, OfficeDisbursement.DisAmount FROM OfficeDisbursement INNER JOIN OfficeObligation ON OfficeDisbursement.ObligationGuid = OfficeObligation.GUIDs"




    Function SearchDisburement(ByVal sg As String, ByVal sm As String, type As String, year As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.guid, ObligationDate, OfficeObligation.Type, TotalAmount, ObligationCN, VWObligationTopPayee.FundSource,  OfficeObligation.Payee AS PayeeName,  DisburseDate, DisburseCN, DisAmountTotal FROM OfficeObligation INNER JOIN VWObligationTopPayee ON OfficeObligation.guid=VWObligationTopPayee.OfficeObligationguid  LEFT JOIN VWDisbursementlatest ON OfficeObligation.guid = ObligationGuid WHERE OfficeObligation.Office=@Office "
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += " AND (ObligationCN LIKE '%' + @Search + '%' OR ObligationDate LIKE '%' + @Search + '%' OR TotalAmount LIKE '%' + @Search + '%' OR  VWObligationTopPayee.FundSource LIKE '%' + @Search + '%' OR OfficeObligation.Payee LIKE '%' + @Search + '%' )"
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




    Function SearchVoucher(ByVal search As String, ByVal office As String, year As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM OfficeDisbursement WHERE OfficesAcc=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (ObligationCN LIKE '%' + @s + '%' OR ObligationDate LIKE '%' + @s + '%' OR TotalAmount LIKE '%' + @Search + '%' OR  VWObligationTopPayee.FundSource LIKE '%' + @Search + '%' OR OfficeObligation.Payee LIKE '%' + @Search + '%' )"
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND (DATEPART(YEAR, DisburseDate)=@Year)"
        End If
         
        cmd.CommandText += " ORDER BY DisburseDate DESC"

        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Office", office.ToString)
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



    Function SearchVoucherDate(ByVal search As String, ByVal office As String, year As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM OfficeDisbursement WHERE OfficesAcc=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (ObligationCN LIKE '%' + @s + '%' OR ObligationDate LIKE '%' + @s + '%' OR TotalAmount LIKE '%' + @Search + '%' OR  VWObligationTopPayee.FundSource LIKE '%' + @Search + '%' OR OfficeObligation.Payee LIKE '%' + @Search + '%' )"
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND (DATEPART(YEAR, DisburseDate)=@Year)"
        End If

        cmd.CommandText += "  AND DisburseDate BETWEEN @d1 AND @d2 ORDER BY DisburseDate DESC"

        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)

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





    Function DisbursementDateRange(ByVal sg As String, ByVal sm As String, type As String, year As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.guid, ObligationDate, OfficeObligation.Type, TotalAmount, ObligationCN, VWObligationTopPayee.FundSource,  OfficeObligation.Payee AS PayeeName,  DisburseDate, DisburseCN, DisAmountTotal FROM OfficeObligation INNER JOIN VWObligationTopPayee ON OfficeObligation.guid=VWObligationTopPayee.OfficeObligationguid  LEFT JOIN VWDisbursementlatest ON OfficeObligation.guid = ObligationGuid WHERE OfficeObligation.Office=@Office "
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += " AND (ObligationCN LIKE '%' + @Search + '%' OR ObligationDate LIKE '%' + @Search + '%' OR TotalAmount LIKE '%' + @Search + '%' OR  FundSource LIKE '%' + @Search + '%' OR OfficeObligation.Payee LIKE '%' + @Search + '%' )"
        End If
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type=@Type)"
        End If
        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += " AND (DATEPART(YEAR, ObligationDate)=@Year)"
        End If

        cmd.CommandText += " AND ObligationDate BETWEEN @d1 AND @d2 ORDER BY DisburseDate DESC"

        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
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




    Function FilterDis1(ByVal sd As String, ByVal kk As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType, OfficeObligation.Payee AS PayeeName, DisburseDate, DisburseCN, DisAmountTotal FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType LEFT JOIN VWDisbursementlatest ON OfficeObligation.GUIDs = ObligationGuid WHERE OfficeObligation.Office=@Office "
        If Not String.IsNullOrEmpty(sd.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type LIKE '%' + @Search + '%'  )"

        End If
        cmd.CommandText += " ORDER BY ObligationDate DESC"
        cmd.Parameters.AddWithValue("@Search", sd.ToString)
        cmd.Parameters.AddWithValue("@Office", kk.ToString)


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

    Function FilterDis2(ByVal sd As String, ByVal kk As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType, OfficeObligation.Payee AS PayeeName, DisburseDate, DisburseCN, DisAmountTotal FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType LEFT JOIN VWDisbursementlatest ON OfficeObligation.GUIDs = ObligationGuid WHERE OfficeObligation.Office=@Office "
        If Not String.IsNullOrEmpty(sd.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.ObligationDate LIKE '%' + @Search + '%'  )"

        End If
        cmd.CommandText += " ORDER BY ObligationDate DESC"
        cmd.Parameters.AddWithValue("@Search", sd.ToString)
        cmd.Parameters.AddWithValue("@Office", kk.ToString)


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


    Function FilterRES(ByVal sd As String, ByVal kk As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeDisbursement.Guid, OfficeDisbursement.DisburseDate, OfficeDisbursement.DisburseCN, OfficeDisbursement.Payee, OfficeDisbursement.DisAmount, OfficeRelease.Disburseguid, OfficeRelease.ModeofPayment, OfficeRelease.ReleasesCN, OfficeRelease.ORnumber, OfficeRelease.RelesDate  FROM OfficeDisbursement LEFT JOIN OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid WHERE OfficesAcc=@OfficesAcc"
        If Not String.IsNullOrEmpty(sd.ToString) Then
            cmd.CommandText += " AND (OfficeDisbursement.DisburseDate LIKE '%' + @Search + '%')"
        End If
        cmd.Parameters.AddWithValue("@Search", sd.ToString)
        cmd.Parameters.AddWithValue("@OfficesAcc", kk.ToString)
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


    Function FilterExp(ByVal sg As String, ByVal ff As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType WHERE OfficeObligation.Office=@Office"
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type LIKE '%' + @Search + '%' OR OfficeObligation.ObligationDate LIKE '%' + @Search + '%')"
        End If
        cmd.CommandText += " ORDER BY ObligationDate DESC"
        cmd.Parameters.AddWithValue("@Search", sg.ToString)
        cmd.Parameters.AddWithValue("@Office", ff.ToString)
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
    Function FilterYear(ByVal sg As String, ByVal ff As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligation.*, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType WHERE OfficeObligation.Office=@Office"
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.ObligationDate LIKE '%' + @Search + '%')"
        End If
        cmd.CommandText += " ORDER BY ObligationDate DESC"
        cmd.Parameters.AddWithValue("@Search", sg.ToString)
        cmd.Parameters.AddWithValue("@Office", ff.ToString)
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


    Function FilterSODR(ByVal sg As String, ByVal ff As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "  SELECT OfficeObligation.*, OfficeDisbursement.ObligationGuid, OfficeRelease.Disburseguid, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType LEFT JOIN OfficeDisbursement ON OfficeObligation.GUIDS=OfficeDisbursement.ObligationGuid LEFT JOIN OfficeRelease ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid   WHERE OfficeObligation.Office=@Office"
        If Not String.IsNullOrEmpty(sg.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type LIKE '%' + @Search + '%' OR OfficeObligation.ObligationDate LIKE '%' + @Search + '%')"
        End If
        cmd.CommandText += " ORDER BY ObligationDate DESC"
        cmd.Parameters.AddWithValue("@Search", sg.ToString)
        cmd.Parameters.AddWithValue("@Office", ff.ToString)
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




    Shared Function GetExcel(gg As String) As DataTable
        Dim con As SqlConnection = New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "SELECT (OfficeObligation.Type) As Expense_Class, (OfficeObligation.ObligationDate) As Obligation_Date, (OfficeObligation.ObligationCN) As Obligation_Control_Number, OfficeObligation.Amount, OfficeObligation.FundSource, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation,  (OfficeObligation.Expenditure) As UACS_Appropriation , ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType, (OfficeObligation.AmountType) As UACS_Expense, OfficeObligation.Payee, (OfficeObligation.RCenter) As Responsibility_Center  FROM OfficeObligation INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Expenditure INNER JOIN OfficeAccount ON UACSs=AmountType  WHERE OfficeObligation.Office=@Office"
        cmd.Parameters.AddWithValue("@Office", gg.ToString)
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

    Shared Function GetChildExcel(OfficeObligationguid As String) As Table

        Dim con As SqlConnection = New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligationAdvance.Account1, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType_UACS, OfficeObligationAdvance.Code1, OfficeObligationAdvance.Amount1 FROM OfficeObligationAdvance INNER JOIN OfficeAccount ON UACSs=Code1 WHERE OfficeObligationAdvance.OfficeObligationguid=@OfficeObligationguid"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", OfficeObligationguid.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable

            dt.Load(reader)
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
    Shared Function SumMOOE(ByVal ff As String) As Obligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(Amount) As mooe FROM OfficeObligation  WHERE Office=@Office AND Type='MOOE'"
        cmd.Parameters.AddWithValue("@Office", ff.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim s As New Obligation
            While reader.Read
                s.mooecount = reader("mooe").ToString
            End While
            Return s
            con.Close()
        End Using
    End Function


    Shared Function SumCO(ByVal ff As String) As Obligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(Amount) As co FROM OfficeObligation  WHERE Office=@Office AND Type='CO'"
        cmd.Parameters.AddWithValue("@Office", ff.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim sa As New Obligation
            While reader.Read
                sa.cocount = reader("co").ToString
            End While
            Return sa
            con.Close()
        End Using

    End Function

    Shared Function SumPS(ByVal ff As String) As Obligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(Amount) As ps FROM OfficeObligation  WHERE Office=@Office AND Type='PS' "
        cmd.Parameters.AddWithValue("@Office", ff.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim sa As New Obligation
            While reader.Read
                sa.pscount = reader("ps").ToString
            End While
            Return sa
            con.Close()
        End Using

    End Function


    Function SumEXP(office As String, ob As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT Type, SUM(TotalAmount) AS sumer FROM OfficeObligation WHERE Office=@Office AND DATEPART(YEAR, ObligationDate)=@ObligationDate GROUP BY Type   UNION ALL SELECT 'SUM' name, SUM(TotalAmount) FROM OfficeObligation WHERE Office=@Office AND DATEPART(YEAR, ObligationDate)=@ObligationDate "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@ObligationDate", ob.ToString)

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


    Public Property pDocumentDate() As String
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

    Public Sub InsertMultiplePR(pr As Obligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeObligationDocuments(PRguid, OfficeObligationguid, DocumentDate, DocumentControlNo, ABCamount)VALUES(@PRguid, @OfficeObligationguid, @DocumentDate, @DocumentControlNo, @ABCamount)"
        cmd.Parameters.AddWithValue("@PRguid", pr.pPRguid.ToString)
        cmd.Parameters.AddWithValue("@OfficeObligationguid", pr.pOfficeObligationguid.ToString)
        cmd.Parameters.AddWithValue("@DocumentDate", pr.pDocumentDate.ToString)
        cmd.Parameters.AddWithValue("@DocumentControlNo", pr.pPRControlNumber.ToString)
        cmd.Parameters.AddWithValue("@ABCamount", pr.pABCAmount.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Function ViewMultiplePR(OfficeObligationguid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeObligationDocuments WHERE OfficeObligationguid=@OfficeObligationguid"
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



    Sub DeleteMultiplePR(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeObligationDocuments WHERE id=@id "
        cmd.Parameters.AddWithValue("@id", id)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    ' -- Add Multiple Accounts Covers ---

    Private _cRCenter As String
    Private _cType As String
    Private _cExpense As String
    Private _cAccount As String
    Private _cCode As String
    Private _cAmount As String
    Private _cSamecode As String

    Public Property cRCenter As String
        Get
            Return _cRCenter
        End Get
        Set(value As String)
            _cRCenter = value
        End Set
    End Property
    Public Property cTypes As String
        Get
            Return _cType
        End Get
        Set(value As String)
            _cType = value
        End Set
    End Property
    Public Property cExpense As String
        Get
            Return _cExpense
        End Get
        Set(value As String)
            _cExpense = value
        End Set
    End Property
    Public Property cAccount As String
        Get
            Return _cAccount
        End Get
        Set(value As String)
            _cAccount = value
        End Set
    End Property
    Public Property cCode As String
        Get
            Return _cCode
        End Get
        Set(value As String)
            _cCode = value
        End Set
    End Property
    Public Property cAmount As String
        Get
            Return _cAmount
        End Get
        Set(value As String)
            _cAmount = value
        End Set
    End Property
    Public Property cSamecode As String
        Get
            Return _cSamecode
        End Get
        Set(value As String)
            _cSamecode = value
        End Set
    End Property

    Sub InsertAdvanceCover(iac As Obligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeCoverAdvance(RCenter, Type, Account, Code, Amount, Samecode) VALUES(@RCenter, @Type, @Account, @Code, @Amount, @Samecode)"
        cmd.Parameters.AddWithValue("@RCenter", iac.cRCenter.ToString)
        cmd.Parameters.AddWithValue("@Type", iac.cTypes.ToString)
        cmd.Parameters.AddWithValue("@Account", iac.cAccount.ToString)
        cmd.Parameters.AddWithValue("@Code", iac.cCode.ToString)
        cmd.Parameters.AddWithValue("@Amount", iac.cAmount.ToString)
        cmd.Parameters.AddWithValue("@Samecode", iac.cSamecode.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub
    Private _setotal As String
    Public Property setotal As String
        Get
            Return _setotal
        End Get
        Set(value As String)
            _setotal = value
        End Set
    End Property
    Shared Function GetTotalAmountCover(guid As String) As Obligation

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(Amount) As sums FROM OfficeCoverAdvance WHERE samecode=@samecode"
        cmd.Parameters.AddWithValue("@samecode", guid.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim gtac As New Obligation
            While reader.Read
                gtac.setotal = reader("sums").ToString
            End While
            con.Close()
            Return gtac
        End Using

    End Function
    Sub DeleteMultipleCover(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeCoverAdvance WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub
    Function GetAdvanceCover(Samecode As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeCoverAdvance.*,  ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeCoverAdvance INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Account INNER JOIN OfficeAccount ON UACSs=Code WHERE OfficeCoverAdvance.Samecode=@Sammecode "
        cmd.Parameters.AddWithValue("@Sammecode", Samecode.ToString)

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

    Shared Sub InsertMultiples(guid As String, RCenter1 As String, Type1 As String, Account1 As String, Code1 As String, Amount1 As Decimal)
        Dim con As SqlConnection = New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "INSERT INTO OfficeObligationAdvance(OfficeObligationguid, RCenter1, Type1, Account1, Code1, Amount1)VALUES(@OfficeObligationguid, @RCenter1, @Type1, @Account1, @Code1, @Amount1)"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", guid)
        cmd.Parameters.AddWithValue("@RCenter1", RCenter1)
        cmd.Parameters.AddWithValue("@Type1", Type1)
        cmd.Parameters.AddWithValue("@Account1", Account1)
        cmd.Parameters.AddWithValue("@Code1", Code1)
        cmd.Parameters.AddWithValue("@Amount1", Amount1)
        cmd.Connection = con

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub

    Shared Sub InsertDocuments(OfficeObligationguid As String, SourceDocuments As String, DocumentDate As String, DocumentControlNo As String, abcAmount As Decimal)
        Dim con As SqlConnection = New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.CommandText = "INSERT INTO OfficeObligationDocuments(OfficeObligationguid, SourceDocuments, DocumentDate, DocumentControlNo, abcAmount)VALUES(@OfficeObligationguid, @SourceDocuments, @DocumentDate, @DocumentControlNo, @abcAmount)"
        cmd.Parameters.AddWithValue("@OfficeObligationguid", OfficeObligationguid.ToString)
        cmd.Parameters.AddWithValue("@SourceDocuments", SourceDocuments.ToString)
        cmd.Parameters.AddWithValue("@DocumentDate", DocumentDate.ToString)
        cmd.Parameters.AddWithValue("@DocumentControlNo", DocumentControlNo.ToString)
        cmd.Parameters.AddWithValue("@abcAmount", abcAmount)
        cmd.Connection = con

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub




    ' Advance Search

    Function AdvanceSearching(search As String, type As String, year As String, Office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT guid, OfficeObligation.Type, ObligationCN, OfficeObligation.Payee, TotalAmount, VWObligationTopPayee.RCenter, ObligationDate  FROM OfficeObligation INNER JOIN VWObligationTopPayee ON OfficeObligation.guid=VWObligationTopPayee.OfficeObligationguid  WHERE Office=@Office"
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type=@Type) "
        End If

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += "  AND (OfficeObligation.Payee LIKE '%' + @s + '%' OR ObligationCN LIKE '%' + @s + '%' ) "
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += "  AND (DATEPART(yyyy, ObligationDate)=@Year ) "
        End If

        cmd.CommandText += "    ORDER BY ObligationDate DESC "

        cmd.Parameters.AddWithValue("@Office", Office.ToString)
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


    Function AdvanceSearchingNow(search As String, type As String, year As String, Office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT guid, OfficeObligation.Type, ObligationCN, OfficeObligation.Payee, TotalAmount, VWObligationTopPayee.RCenter, ObligationDate  FROM OfficeObligation INNER JOIN VWObligationTopPayee ON OfficeObligation.guid=VWObligationTopPayee.OfficeObligationguid  WHERE Office=@Office"
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type=@Type) "
        End If

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += "  AND (OfficeObligation.Payee LIKE '%' + @s + '%' OR ObligationCN LIKE '%' + @s + '%' ) "
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += "  AND (DATEPART(yyyy, ObligationDate)=@Year ) "
        End If

        cmd.CommandText += " AND  ObligationDate=CONVERT(DATETIME, CONVERT(VARCHAR(10), GETDATE(), 111))  ORDER BY ObligationDate DESC "

        cmd.Parameters.AddWithValue("@Office", Office.ToString)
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

    Function GetObligationDateRange(search As String, type As String, year As String, Office As String, date1 As String, date2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT guid, OfficeObligation.Type, ObligationCN, OfficeObligation.Payee, TotalAmount, VWObligationTopPayee.RCenter, ObligationDate  FROM OfficeObligation INNER JOIN VWObligationTopPayee ON OfficeObligation.guid=VWObligationTopPayee.OfficeObligationguid  WHERE Office=@Office"
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type=@Type ) "
        End If
        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += "  AND (Payee LIKE '%' + @s + '%' OR ObligationCN LIKE '%' + @s + '%' ) "
        End If
        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += "  AND ( DATEPART(yyyy, ObligationDate)=@Year ) "
        End If

        cmd.CommandText += " AND ObligationDate BETWEEN  @d1 AND @d2 ORDER BY ObligationDate DESC"


        cmd.Parameters.AddWithValue("@d1", date1.ToString)
        cmd.Parameters.AddWithValue("@d2", date2.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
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

    Function DateRangeObligationSearching(search As String, type As String, year As String, Office As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeObligation  WHERE Office=@Office AND CreatedDate BETWEEN @d1 AND @d2"
        If Not String.IsNullOrEmpty(type.ToString) Then
            cmd.CommandText += " AND (OfficeObligation.Type=@Type ) "
        End If

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += "  AND (Payee LIKE '%' + @s + '%' OR ObligationCN LIKE '%' + @s + '%' ) "
        End If

        If Not String.IsNullOrEmpty(year.ToString) Then
            cmd.CommandText += "  AND ( DATEPART(yyyy, ObligationDate)=@Year ) "
        End If

        cmd.CommandText += " ORDER BY ObligationDate DESC "

        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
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
        cmd.CommandText = "SELECT Payee, FundSource, RCenter, Appropriation, ExpenseCode, Amount, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriationz, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligationAdvance INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Appropriation INNER JOIN OfficeAccount ON UACSs=ExpenseCode WHERE OfficeObligationguid=@OfficeObligationguid"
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

    ' Display Expenses

    Function GetDocuments(OfficeObligationguid As String) As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SourceDocuments, DocumentDate, DocumentControlNo, abcAmount FROM OfficeObligationDocuments WHERE OfficeObligationguid=@OfficeObligationguid"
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


    Shared Sub AddNewWorkPlanAllocation(Guid As String, WPYear As String, OfficeCode As String, officelocator As String, Version As String, CO As String, MOOE As String, PS As String, Fund As String, CreatedBy As String, CreatedDate As String, UpdatedBy As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO WorkPlan (GUID, WPYear, OfficeCode, officelocator, Version, CO, MOOE, PS, Fund, LockoutDate, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate, Lock) VALUES (@GUID, @WPYear, @OfficeCode, @officelocator, @Version, @CO, @MOOE, @PS, @Fund, getdate(), @CreatedBy, @CreatedDate, @UpdatedBy, getdate(),  1)"
        cmd.Parameters.AddWithValue("@GUID", Guid.ToString)
        cmd.Parameters.AddWithValue("@WPYear", WPYear.ToString)
        cmd.Parameters.AddWithValue("@OfficeCode", OfficeCode.ToString)
        cmd.Parameters.AddWithValue("@officelocator", officelocator.ToString)
        cmd.Parameters.AddWithValue("@Version", Version.ToString)
        cmd.Parameters.AddWithValue("@CO", CO.ToString)
        cmd.Parameters.AddWithValue("@MOOE", MOOE.ToString)
        cmd.Parameters.AddWithValue("@PS", PS.ToString)
        cmd.Parameters.AddWithValue("@Fund", Fund.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    


    'Private _ObAmount As System.Nullable(Of Decimal) = 0
    'Public Property ObAmount() As System.Nullable(Of Decimal)
    '    Get
    '        Return _ObAmount
    '    End Get
    '    Set(value As System.Nullable(Of Decimal))
    '        value = _ObAmount
    '    End Set
    'End Property




    Shared Function ResponsibilityCenterAmount(office As String, Year As String) As Decimal

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ISNULL(SUM(Amount),0) As RcenterAmount FROM OfficeObligationAdvance WHERE Rcenter=@Rcenter  AND DATEPART(YEAR, DateAdded)=@Year "
        cmd.Parameters.AddWithValue("@Rcenter", office.ToString)
        cmd.Parameters.AddWithValue("@Year", Year.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()
        End Using

    End Function



    Shared Function WorkPlanAmount(office As String, Year As String, ExpClass As String) As Decimal

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT  " + ExpClass.ToString + "  FROM WorkPlan WHERE OfficeCode=@Office AND WPYear=@Year"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Year", Year.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar
            con.Close()

        End Using


    End Function



    Function SearchOligationPayee(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeObligation WHERE Office=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND ObligationCN LIKE '%' + @s + '%' OR Payee LIKE '%' + @s + '%' "
        End If

        cmd.Parameters.AddWithValue("@Office", office.ToString)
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

















    ' Office Logs

    Private _ids As Integer
    Private _iLog As String
    Private _iCN As String
    Private _iName As String
    Private _iAction As String
    Private _iCreated As String
    Private _iCreatedDate As String

    Public Property ids() As Integer
        Get
            Return _ids
        End Get
        Set(value As Integer)
            _ids = value
        End Set
    End Property

    Public Property iLog() As String
        Get
            Return _iLog
        End Get
        Set(value As String)
            _iLog = value
        End Set
    End Property

    Public Property iCN As String
        Get
            Return _iCN
        End Get
        Set(value As String)
            _iCN = value
        End Set
    End Property

    Public Property iName As String
        Get
            Return _iName
        End Get
        Set(value As String)
            _iName = value
        End Set
    End Property

    Public Property iAction As String
        Get
            Return _iAction
        End Get
        Set(value As String)
            _iAction = value
        End Set
    End Property

    Public Property iCreated As String
        Get
            Return _iCreated
        End Get
        Set(value As String)
            _iCreated = value
        End Set
    End Property

    Public Property iCreatedDate As String
        Get
            Return _iCreatedDate
        End Get
        Set(value As String)
            _iCreatedDate = value
        End Set
    End Property

    Public Function Logerrs() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeLogs ORDER BY iCreatedDate DESC"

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

    Public Sub SaveLog(sl As Obligation)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeLogs(iLog, iCN, iName, iAction, iCreated, iCreatedDate)VALUES(@iLog, @iCN, @iName, @iAction, @iCreated, getdate())"
        cmd.Parameters.AddWithValue("@iLog", sl.iLog.ToString)
        cmd.Parameters.AddWithValue("@iCN", sl.iCN.ToString)
        cmd.Parameters.AddWithValue("@iName", sl.iName.ToString)
        cmd.Parameters.AddWithValue("@iAction", sl.iAction.ToString)
        cmd.Parameters.AddWithValue("@iCreated", sl.iCreated.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub



    ' Administrator Section


    Function AdminViewObligationByYear() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT DATEPART(YEAR, ObligationDate), (SELECT COUNT(*) FROM OfficeObligation WHERE OfficeObligation.ObligationDate=OfficeObligation.ObligationDate  ) FROM OfficeObligation GROUP BY DATEPART(YEAR, ObligationDate)"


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
