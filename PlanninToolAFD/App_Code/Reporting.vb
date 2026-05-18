Imports System.IO
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Web.Configuration
Imports Microsoft.VisualBasic
Imports OfficeOpenXml 


Public Class Reporting


    '' REPORT FINANCE ADMIN SIDE
    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ToString

    ' Budget

    Function ExtractAllObligation(office As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT  *  FROM OfficeObligation WHERE OfficeObligation.Office=@Office AND ObligationDate BETWEEN  @d1 AND @d2  ORDER BY ObligationDate"

        cmd.Parameters.AddWithValue("@Office", office.ToString)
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

    Private _Advance As String = "SELECT OfficeObligationAdvance.*,  ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriation, ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType FROM OfficeObligationAdvance INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Appropriation INNER JOIN OfficeAccount ON UACSs=ExpenseCode WHERE OfficeObligationAdvance.OfficeObligationguid='{0}' "
    Public Property Advance() As String
        Get
            Return _Advance
        End Get
        Set(value As String)
            _Advance = value
        End Set
    End Property

    Shared Function FetchMebaby(qry As String) As DataTable
        Using con As New SqlConnection(conString.ToString)
            Using cmd As New SqlCommand()
                cmd.CommandText = qry
                Using sda As New SqlDataAdapter()
                    cmd.Connection = con
                    sda.SelectCommand = cmd
                    Using ds As New DataSet()
                        Dim dt As New DataTable()
                        sda.Fill(dt)
                        Return dt
                    End Using
                End Using
            End Using
        End Using
    End Function



    Function ExtractPerClassObligation(office As String, d1 As String, d2 As String, type As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OfficeObligation  WHERE OfficeObligation.Office=@Office AND ObligationDate BETWEEN @d1 AND @d2 AND OfficeObligation.Type=@Type ORDER BY ObligationDate"

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@Type", type.ToString)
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


    Function ExtractObligationRCenter(office As String, rcenter As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OfficeObligationAdvance  WHERE OfficeObligation.Office=@Office AND ObligationDate BETWEEN @d1 AND @d2 AND ResponsibilityCenter=@Rcenter ORDER BY ObligationDate"

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@Rcenter", rcenter.ToString)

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


    Function ExtractObligationSourceDocument(office As String, document As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OfficeObligation  WHERE OfficeObligation.Office=@Office AND ObligationDate BETWEEN @d1 AND @d2 AND DocumentType=@DocumentType ORDER BY ObligationDate"

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@DocumentType", document.ToString)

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

    Function ExtractObligationYearAllocation(office As String, year As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OfficeObligation  WHERE OfficeObligation.Office=@Office AND ObligationDate BETWEEN @d1 AND @d2 AND AllocationYear=@AllocationYear ORDER BY ObligationDate"

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@AllocationYear", year.ToString)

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





    Function ExtractDisbursement(d1 As String, d2 As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT OfficeObligation.ObligationCN, OfficeObligation.Type, OfficeDisbursement.* FROM OfficeObligation " & _
                          " INNER JOIN OfficeDisbursement ON OfficeObligation.guid=OfficeDisbursement.ObligationGuid " & _
                          " WHERE  DisburseDate BETWEEN @d1 AND @d2 AND OfficesAcc=@office "

        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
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


    Function ExtractRelease(d1 As String, d2 As String, accountname As String, mp As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT OfficeDisbursement.Payee, OfficeDisbursement.DisburseCN, OfficeRelease.* FROM OfficeRelease " & _
                          " INNER JOIN OfficeDisbursement ON OfficeDisbursement.Guid=OfficeRelease.Disburseguid" & _
                          " WHERE RelesDate BETWEEN @d1 AND @d2 AND ModeofPayment=@MP AND AccountName=@AccountName AND OfficeCas=@Office "

        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@AccountName", accountname.ToString)
        cmd.Parameters.AddWithValue("@MP", mp.ToString)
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



    Function GetCashierReportypes(Mode As String, day1 As String, day2 As String, AccountName As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT CheckNo, RelesDate, OfficeDisbursement.DisburseCN, OfficeObligation.Payee, OfficeObligation.Particulars, RelAmount " & _
                            " FROM OfficeRelease INNER JOIN OfficeDisbursement ON OfficeRelease.Disburseguid=OfficeDisbursement.Guid  INNER JOIN OfficeObligation ON OfficeDisbursement.ObligationGuid =OfficeObligation.guid " & _
                            " WHERE ModeofPayment=@ModeofPayment AND RelesDate BETWEEN @d1 AND @d2 AND AccountName=@AccountName"

        cmd.Parameters.AddWithValue("@ModeofPayment", Mode.ToString)
        cmd.Parameters.AddWithValue("@d1", day1.ToString)
        cmd.Parameters.AddWithValue("@d2", day2.ToString)
        cmd.Parameters.AddWithValue("@AccountName", AccountName.ToString)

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





    Function GetAccountNames() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DISTINCT AccountName FROM OfficeRelease"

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



    ' Check Reportings 

    Function GetAllChecks(d1 As String, d2 As String, accountname As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Payee, RelAmount, AccountNo, CheckNo, OfficeBankAccounts.FundSource, RelesDate, AgencyCode, AreaCode  FROM OfficeRelease INNER JOIN OfficeBankAccounts ON OfficeRelease.AccountName=OfficeRelease.AccountName WHERE RelesDate BETWEEN @d1 AND @d2 AND OfficeBankAccounts.AccountName=@AccountName AND OfficeCas=@Office"
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)
        cmd.Parameters.AddWithValue("@AccountName", accountname.ToString)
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



    Function GetAmountsInDBMAllocation(year As String, d1 As String, d2 As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  RCenter, Appropriation, ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram) As Appropriationz, ExpenseCode,  ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) AS ExpenseType, SUM(Amount) As TotalAmount   FROM OfficeObligationAdvance INNER JOIN OfficeExpenditure ON OfficeExpenditure.UACS = Appropriation INNER JOIN OfficeAccount ON UACSs=ExpenseCode  WHERE DateAdded BETWEEN @d1 AND @d2 AND DATEPART(YEAR, DateAdded)=@Date Group By RCenter, Appropriation, ExpenseCode , ISNULL(ISNULL(ISNULL(Expend, Program),SubProgram),SpecificProgram)   ,  ISNULL(ISNULL(ISNULL(Accounts,  SubAccounts ), SpecificAccounts), SpecificSubAccounts) "
        cmd.Parameters.AddWithValue("@year", year.ToString)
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







    ' OBLIGATION FORM

    Public Function GenerateCVSSM(ByVal Guid As String) As ExcelPackage
        Try
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Budget\Reportings\ObligationForm.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "Budget"
            p.Workbook.Properties.Title = "Obligation-Form"

            p = ObligationForm(p, Guid)

            Return p

        Catch ex As Exception 
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function

 

    Private Function ObligationForm(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(1)

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim img As Image = New Image()
        img.ImageUrl = ""

        Dim r As Integer = 6
        Dim c As Integer = 1
        Dim i1 As Integer = 37
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeObligation WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read
                 
                 
                ws.Cells(r, 12).Value = reader("ObligationCN").ToString
                r += 1
                ws.Cells(r, 12).Value = reader("ObligationDate").ToString
                ws.Cells(r, 12).Style.Numberformat.Format = "dd-mmm-yy"
                r += 2
                ws.Cells(r, 4).Value = reader("Payee").ToString
                r += 2
                ws.Cells(r, 4).Value = reader("ResponsibilityCenter").ToString
                r += 2


                Dim sc As Integer = 5
                Dim word As String = reader("Address").ToString.Count




                ws.Cells(r, 4).Value = reader("Address").ToString

                r += 5
                ws.Cells(r, 4).Value = reader("Particulars").ToString
                ws.Cells(i1, 12).Value = reader("TotalAmount").ToString

            End While
            reader.Close()
             
            Dim i As Integer = 17
            cmd.CommandText = "SELECT * FROM OfficeObligationAdvance WHERE OfficeObligationguid=@ObligationGuid"
            cmd.Parameters.AddWithValue("@ObligationGuid", guid.ToString)
            reader = cmd.ExecuteReader
             
            While reader.Read

                ws.Cells(i, 1).Value = reader("RCenter").ToString
                ws.Cells(i, 9).Value = reader("Appropriation").ToString
                ws.Cells(i, 11).Value = reader("ExpenseCode").ToString
                ws.Cells(i, 12).Value = reader("Amount").ToString
                ws.Cells(i, 12).Style.Numberformat.Format = "#,##0.00" 
                i += 1

            End While


            con.Close()

        End Using
        Return p

    End Function



    ' BankAccount Reporting

    ' SELECT *, Amount-AmountCheckDisbursed-AmountFundTransfer as Balance  FROM vwDisbursementScheduleBalance  
    'WHERE DATEPART(Year, EffectiveDate)='2017'
    'ORDER BY EffectiveDate




End Class
