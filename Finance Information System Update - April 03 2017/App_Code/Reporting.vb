Imports System.IO
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Web.Configuration
Imports Microsoft.VisualBasic
Imports OfficeOpenXml
Imports NumericCurrencyWord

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


    Function CheckCopies(Guid As String, AccountNo As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT CheckNo, RelesDate,  OfficeRelease.Payee, OfficeRelease.RelAmount, AccountNo, CheckNo,   OfficeBankAccounts.FundCode,  RelesDate, AgencyCode, AreaCode, (SELECT ExpenseCode FROM OfficeObligationAdvance  INNER JOIN OfficeDisbursementPayees ON OfficeObligationAdvance.OfficeObligationguid=OfficeDisbursementPayees.ObligationGuid INNER JOIN OfficeBankAccounts ON OfficeBankAccounts.AccountName=OfficeRelease.AccountName   WHERE OfficeDisbursementPayees.Guid=OfficeReleasePayee.DisbursementPayeeGuid   ) As obj FROM OfficeRelease INNER JOIN OfficeBankAccounts ON OfficeBankAccounts.AccountName=OfficeRelease.AccountName  INNER JOIN OfficeReleasePayee ON OfficeRelease.GuId=OfficeReleasePayee.ReleaseGuid  WHERE     OfficeRelease.GuId=@GuId AND AccountNo=@AccountNo"

        cmd.Parameters.AddWithValue("@GuId", Guid.ToString)
        cmd.Parameters.AddWithValue("@AccountNo", AccountNo.ToString)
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

    Function GetChecks(Guids As String, accountNumber As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT CheckNo, RelesDate,  OfficeRelease.Payee, OfficeRelease.RelAmount, AccountNo, CheckNo,   OfficeBankAccounts.FundCode,  RelesDate, AgencyCode, AreaCode, (SELECT ExpenseCode FROM OfficeObligationAdvance  INNER JOIN OfficeDisbursementPayees ON OfficeObligationAdvance.OfficeObligationguid=OfficeDisbursementPayees.ObligationGuid INNER JOIN OfficeBankAccounts ON OfficeBankAccounts.AccountName=OfficeRelease.AccountName   WHERE OfficeDisbursementPayees.Guid=OfficeReleasePayee.DisbursementPayeeGuid   ) As obj FROM OfficeRelease INNER JOIN OfficeBankAccounts ON OfficeBankAccounts.AccountName=OfficeRelease.AccountName  INNER JOIN OfficeReleasePayee ON OfficeRelease.GuId=OfficeReleasePayee.ReleaseGuid   WHERE  OfficeRelease.GuId=@GuId AND AccountNo=@An"
        cmd.Parameters.AddWithValue("GuId", Guids.ToString)
        cmd.Parameters.AddWithValue("AN", accountNumber.ToString)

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



    Public Function GenerateDBMAllocation(d1 As String, d2 As String) As ExcelPackage
        Try
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Budget\Reportings\DBMAllocation_Report.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "Budget"
            p.Workbook.Properties.Title = "DBMAllocation"

            p = DBMForm(p, d1.ToString, d2.ToString)

            Return p

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function



    Private Function DBMForm(ByVal p As ExcelPackage, d1 As String, d2 As String) As ExcelPackage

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
        Dim i As Integer = 3

        ws.Cells(i, 2).Value = d1.ToString
        ws.Cells(i, 4).Value = d2.ToString

        Dim i1 As Integer = 8
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeObligationAdvance.Type, SUM(Amount) as Amount, Appropriation, ISNULL(ISNULL(ISNULL(Expend,  Program),    SubProgram), SpecificProgram) As Appropriations, ExpenseCode, ISNULL(ISNULL(ISNULL(Accounts,  + SubAccounts),  + SpecificAccounts), + SpecificSubAccounts) As Expense, OfficeObligation.ObligationDate FROM OfficeObligationAdvance INNER JOIN OfficeAccount ON OfficeObligationAdvance.ExpenseCode=OfficeAccount.UACSs INNER JOIN OfficeExpenditure ON OfficeObligationAdvance.Appropriation=OfficeExpenditure.UACS INNER JOIN OfficeObligation ON OfficeObligation.guid=OfficeObligationAdvance.OfficeObligationguid WHERE ObligationDate BETWEEN @d1 AND @d2 GROUP BY Appropriation, ExpenseCode, OfficeObligationAdvance.Type,  Accounts, SubAccounts, SpecificAccounts ,SpecificSubAccounts, Expend, Program, SubProgram, SpecificProgram, ObligationDate"
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read

                ws.Cells(i1, 1).Value = reader("Type").ToString
                ws.Cells(i1, 2).Value = reader("Amount").ToString
                ws.Cells(i1, 3).Value = reader("Appropriation").ToString
                ws.Cells(i1, 4).Value = reader("Appropriations").ToString
                ws.Cells(i1, 5).Value = reader("ExpenseCode").ToString
                ws.Cells(i1, 6).Value = reader("Expense").ToString
                ws.Cells(i1, 7).Value = reader("ObligationDate").ToString

                i1 += 1

            End While
            reader.Close()


            con.Close()

        End Using
        Return p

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



    Public Function GenerateObligationList(d1 As String, d2 As String) As ExcelPackage
        Try
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Budget\Reportings\ObligationReport.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "Budget"
            p.Workbook.Properties.Title = "Obligation"

            p = ObligationList(p, d1.ToString, d2.ToString)

            Return p

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function



    Private Function ObligationList(ByVal p As ExcelPackage, d1 As String, d2 As String) As ExcelPackage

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
        Dim i As Integer = 3

        ws.Cells(i, 2).Value = d1.ToString
        ws.Cells(i, 4).Value = d2.ToString

        Dim i1 As Integer = 7
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OfficeObligation WHERE ObligationDate BETWEEN @d1 AND @d2 "
        cmd.Parameters.AddWithValue("@d1", d1.ToString)
        cmd.Parameters.AddWithValue("@d2", d2.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read

                ws.Cells(i1, 1).Value = reader("ObligationCN").ToString
                ws.Cells(i1, 2).Value = reader("ResponsibilityCenter").ToString
                ws.Cells(i1, 3).Value = reader("AllocationYear").ToString
                ws.Cells(i1, 4).Value = reader("Type").ToString
                ws.Cells(i1, 5).Value = reader("Payee").ToString
                ws.Cells(i1, 6).Value = reader("ResponsibilityCenter").ToString
                ws.Cells(i1, 7).Value = reader("Particulars").ToString
                ws.Cells(i1, 8).Value = reader("ObligationDate").ToString

                i1 += 1

            End While
            reader.Close()


            con.Close()

        End Using
        Return p

    End Function




    '' PR Draft


    Public Function PRDraft(guid As String) As ExcelPackage
        Try ', units As String, unitz As String
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Users\Reports\PurchaseRequest_Draft.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "Property"
            p.Workbook.Properties.Title = "Purchase_Rquest"

            p = PR(p, guid)

            Return p

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function



    Private Function PR(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        ', units As String, unitz As String
        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(1)

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim img As Image = New Image()
        img.ImageUrl = ""

        Dim r As Integer = 32
        Dim c As Integer = 8

        Dim i As Integer = 5
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePurchaseRequest WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read


                ws.Cells(i, 5).Value = reader("PRNo").ToString
                ws.Cells(i, 2).Value = reader("ResponsibilityCenter").ToString
                i += 1
                ws.Cells(i, 2).Value = reader("ReferenceNo").ToString
                ws.Cells(i, 6).Value = reader("CreatedDate").ToString
                ws.Cells(i, 6).Style.Numberformat.Format = "dd-mmm-yy"

                i += 26
                ws.Cells(i, 1).Value = reader("Particulars").ToString


            End While
            reader.Close()



            cmd.CommandText = "SELECT * FROM OfficePurchaseRequestMultiple WHERE prguid=@prguid"
            cmd.Parameters.AddWithValue("@prguid", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(c, 1).Value = reader("Quantity").ToString
                ws.Cells(c, 2).Value = reader("unit").ToString
                ws.Cells(c, 3).Value = System.Web.HttpUtility.HtmlEncode(reader("Item").ToString)
                ws.Cells(c, 4).Value = reader("Stock").ToString
                ws.Cells(c, 5).Value = reader("UnitCost").ToString
                ws.Cells(c, 6).Value = reader("TotalCost").ToString
                c += 1

            End While
            ' reader.Close()

            'cmd.CommandText = "SELECT * FROM OfficePRSignatories WHERE unit=@unit WHERE Direction='Left'"
            'cmd.Parameters.AddWithValue("@unit", units.ToString)
            'reader = cmd.ExecuteReader

            'Dim pi As Integer = 37
            'While reader.Read
            '    ws.Cells(pi, 2).Value = reader("Name").ToString
            '    pi += 1
            '    ws.Cells(pi, 2).Value = reader("Designation").ToString

            'End While
            'reader.Close()

            'cmd.CommandText = "SELECT * FROM OfficePRSignatories WHERE unit=@unit AND Direction='Right'"
            'cmd.Parameters.AddWithValue("@unit", units.ToString)
            'reader = cmd.ExecuteReader

            'Dim pe As Integer = 37
            'While reader.Read
            '    ws.Cells(pe, 3).Value = reader("Name").ToString
            '    pi += 1
            '    ws.Cells(pe, 3).Value = reader("Designation").ToString

            'End While


            con.Close()

        End Using
        Return p

    End Function




    ' ADVICE

    Public Function ADVICEofChecks(accountname As String, d1 As String, d2 As String) As ExcelPackage
        Try ', units As String, unitz As String
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Cashier\Report\AdviceofChecks.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "Cashier"
            p.Workbook.Properties.Title = "ADVICE_CHECKS"

            p = ADVICE(p, accountname, d1, d2)

            Return p

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function

    Dim totals As Decimal = 0

    Private Function ADVICE(ByVal p As ExcelPackage, accountname As String, d1 As String, d2 As String) As ExcelPackage

        ', units As String, unitz As String
        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(1)

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim r As Integer = 32
        Dim c As Integer = 10
        Dim d As Integer = 3
        Dim i As Integer = 1
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeBankAccounts WHERE AccountName=@AC"
        cmd.Parameters.AddWithValue("@AC", accountname)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            'Dim ca As String = String.Empty

            While reader.Read


                ws.Cells(i, 1).Value = reader("BankName").ToString
                i += 1
                ws.Cells(i, 1).Value = "Date Prepared: " + Now
                i += 6
                ws.Cells(i, 2).Value = reader("AccountNo").ToString
                'ws.Cells(i, 6).Value = reader("CreatedDate").ToString
                'ws.Cells(i, 6).Style.Numberformat.Format = "dd-mmm-yy"

                '    'i += 26
                '    'ws.Cells(i, 1).Value = reader("Particulars").ToString

            End While
            reader.Close()



            cmd.CommandText = "SELECT CheckNo, RelesDate, OfficeReleasePayee.Payee, OfficeRelease.RelAmount, (SELECT ExpenseCode FROM OfficeObligationAdvance  INNER JOIN OfficeDisbursementPayees ON OfficeObligationAdvance.OfficeObligationguid=OfficeDisbursementPayees.ObligationGuid  WHERE OfficeDisbursementPayees.Guid=OfficeReleasePayee.DisbursementPayeeGuid   ) As obj FROM OfficeRelease INNER JOIN OfficeReleasePayee ON OfficeRelease.GuId=OfficeReleasePayee.ReleaseGuid WHERE OfficeRelease.AccountName=@AccountName AND RelesDate BETWEEN @d1 AND @d2  AND ModeofPayment LIKE '%Check%' "
            cmd.Parameters.AddWithValue("@AccountName", accountname.ToString)
            cmd.Parameters.AddWithValue("@d1", d1.ToString)
            cmd.Parameters.AddWithValue("@d2", d2.ToString)
            reader = cmd.ExecuteReader

            While reader.Read


                ws.Cells(d, 4).Value = d1.ToString
                ws.Cells(d, 6).Value = d2.ToString



                ws.Cells(c, 2).Value = reader("CheckNo").ToString
                ws.Cells(c, 3).Value = reader("RelesDate").ToString
                ws.Cells(c, 4).Value = reader("Payee").ToString
                ws.Cells(c, 5).Value = reader("Amount").ToString
                ws.Cells(c, 6).Value = reader("obj").ToString

                c += 1



                totals += ws.Cells(c, 5).Value = reader("Amount").ToString
                ws.Cells(c, 1).Value = "TOTAL ACIC AMOUNT: "
                ws.Cells(c, 2).Value = totals.ToString("#,##0.00")
                c += 1

                Dim pp As String = totals.ToString
                Dim ncm As New NumericCurrencyToWord
                ws.Cells(c, 1).Value = "AMOUNT IN WORDS "
                ws.Cells(c, 2).Value = ncm.Convert(pp.ToString.ToUpper, "Peso", "Centavo")



            End While

            con.Close()

        End Using
        Return p

    End Function





End Class
