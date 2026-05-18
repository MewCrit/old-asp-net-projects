Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Data
Imports OfficeOpenXml
Imports System.IO
Imports System.Web.Configuration


Public Class Vitae
    ''''Printing of CV SSM Format Starts here'''''''''


    Public Function GenerateCVSSM(ByVal ApplicationGUID As String, Position As String, AlternatePosition As String) As ExcelPackage
        Try
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Secured\Templates\CVSSM.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "SSM"
            p.Workbook.Properties.Title = "CV - SSM Format"


            p = GenerateCVSSM1stPage(p, ApplicationGUID.ToString, Position.ToString, AlternatePosition.ToString)

            p = GenerateCVSSM2ndPage(p, ApplicationGUID.ToString)
            p = GenerateCVSSM3rdPage(p, ApplicationGUID.ToString)
            p = GenerateCVSSM4thPage(p, ApplicationGUID.ToString)


            Return p

        Catch ex As Exception
            'msgbox(ex.Message.ToString)
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function
    Dim catPosition As String = String.Empty

    Private Function GenerateCVSSM1stPage(ByVal p As ExcelPackage, ApplicantGUID As String, Position As String, AlternatePosition As String) As ExcelPackage
        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(1)


        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim img As Image = New Image()
        img.ImageUrl = ""


        Dim r As Integer = 9
        Dim c As Integer = 1
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim con As SqlConnection = New SqlConnection(WebConfigurationManager.ConnectionStrings("dbConstring").ConnectionString)
        Dim cmd As SqlCommand = New SqlCommand
        cmd.Connection = con

        cmd.CommandText = "SELECT * FROM Applicant WHERE Applicant.GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", ApplicantGUID.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty
            Dim parka As String = String.Empty
            Dim shoes As String = String.Empty
            Dim sss As String = String.Empty
            Dim tin As String = String.Empty
            Dim pagibig As String = String.Empty
            Dim philHealth As String = String.Empty
            Dim photo As String = String.Empty
            While reader.Read


                'photo
                photo = reader("LatestPhoto").ToString
                If File.Exists(HttpContext.Current.Server.MapPath(photo.ToString)) Then
                    'Dim imgphoto As FileInfo = New FileInfo(photo.ToString)
                    Dim imgPhoto As System.Drawing.Image = System.Drawing.Image.FromFile(HttpContext.Current.Server.MapPath(photo.ToString))

                    Dim pic As Drawing.ExcelDrawing = ws.Drawings.AddPicture("pto", imgPhoto)
                    pic.SetSize(128, 141)
                End If


                ws.Cells(r, 2).Value = Now()
                ws.Cells(r, 2).Style.Numberformat.Format = "dd-mmm-yy"
                ws.Cells(r, 4).Value = Position.ToString 
                ws.Cells(r, 9).Value = AlternatePosition.ToString
                r += 2
                ws.Cells(r, 1).Value = reader("LastName").ToString
                ws.Cells(r, 1).Style.Font.Bold = True
                ws.Cells(r, 4).Value = reader("FirstName").ToString
                ws.Cells(r, 4).Style.Font.Bold = True
                ws.Cells(r, 7).Value = reader("MiddleName").ToString
                ws.Cells(r, 7).Style.Font.Bold = True

                If IsDate(reader("DateOfBirth")) Then
                    ws.Cells(r - 1, 10).Value = (DateDiff(DateInterval.Year, reader("DateOfBirth"), Now()) - 1).ToString
                End If


                r += 1

                If IsDate(reader("DateOfBirth")) Then
                    ws.Cells(r, 3).Value = reader("DateOfBirth")
                Else
                    ws.Cells(r, 3).Value = reader("DateOfBirth").ToString
                End If
                ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"

                ws.Cells(r, 9).Value = reader("PlaceOfBirth").ToString

                r += 1
                ws.Cells(r, 3).Value = reader("PresentAddress").ToString
                ws.Cells(r, 9).Value = reader("PresentAddressTelNo").ToString

                If String.IsNullOrEmpty(reader("PresentAddressTelNo").ToString) Then
                    ws.Cells(r, 9).Value = reader("ContactNoCellPhone").ToString

                End If

                r += 1
                ws.Cells(r, 3).Value = reader("ProvincialAddress").ToString
                ws.Cells(r, 9).Value = reader("ProvincialAddressTelNo").ToString


                r += 1
                ws.Cells(r, 2).Value = reader("CivilStatus").ToString
                ws.Cells(r, 4).Value = reader("HeightInCm").ToString
                ws.Cells(r, 6).Value = reader("WeightInKg").ToString
                ws.Cells(r, 9).Value = reader("Religion").ToString

                Me.RetrieveNExtOfKin(ApplicantGUID.ToString)
                sss = reader("SSSNo").ToString
                tin = reader("TINNo").ToString
                philHealth = reader("PhilHealthNo").ToString
                pagibig = reader("PagIbigNo").ToString

                r += 1
                ws.Cells(r, 3).Value = nextOfKin.ToString

                If IsDate(NextOfKinBirth) Then
                    ws.Cells(r, 9).Value = NextOfKinBirth
                    ws.Cells(r, 9).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 9).Value = NextOfKinBirth.ToString

                End If


                r += 1
                ws.Cells(r, 3).Value = nextOfKinOccupation.ToString
                ws.Cells(r, 7).Value = nextOfKinOfficeAddress.ToString

                r += 1
                ws.Cells(r, 3).Value = String.Empty
                ws.Cells(r, 7).Value = nextOfKinTelNo.ToString

                ca = reader("GearSizeCA").ToString
                parka = reader("GearSizeParka").ToString
                shoes = reader("GearSizeShoes").ToString





            End While
            reader.Close()

            r = 21

            ws.Cells(r + 1, 7).Value = ca.ToString
            ws.Cells(r + 1, 8).Value = parka.ToString
            ws.Cells(r + 1, 10).Value = shoes.ToString

            ''''' PARENTS
            cmd.CommandText = "SELECT * FROM ApplicantFamily WHERE ApplicantGUID=@ApplicantGUID AND Relationship IN('Father', 'Mother') ORDER BY Relationship"
            cmd.Parameters.AddWithValue("@ApplicantGUID", ApplicantGUID.ToString)

            reader = cmd.ExecuteReader
            While reader.Read
                If reader("Relationship").ToString = "Mother" Then
                    r = 21

                Else
                    r = 22
                End If

                ws.Cells(r, 1).Value = reader("Fullname").ToString
                If IsDate(reader("DateOfBirth")) Then
                    ws.Cells(r, 5).Value = reader("DateOfBirth")
                    ws.Cells(r, 5).Style.Numberformat.Format = "dd-mmm-yy"

                Else
                    ws.Cells(r, 5).Value = reader("DateOfBirth").ToString

                End If
                r += 1
            End While
            reader.Close()

            '''''''CHILDREN AND OTHER DEPENDENTS
            r = 25
            cmd.CommandText = "SELECT COUNT(*) FROM ApplicantFamily WHERE Dependent=1 AND ApplicantGUID=@ApplicantGUID AND Relationship NOT IN('Father','Mother')"
            Dim i As Integer = cmd.ExecuteScalar.ToString
            cmd.CommandText = "SELECT TOP 3 * FROM ApplicantFamily WHERE Dependent=1 AND ApplicantGUID=@ApplicantGUID AND Relationship NOT IN('Father','Mother') ORDER BY DateOfBirth DESC"
            ' If i > 3 Then
            '    ws.InsertRow(r, i - 3)
            'End If

            reader = cmd.ExecuteReader
            While reader.Read

                ws.Row(r).Style.Font.Size = 8

                ws.Cells(r, 1, r, 4).Style.Border.Bottom.Style = b
                ws.Cells(r, 1, r, 4).Style.Border.Top.Style = b
                ws.Cells(r, 1, r, 4).Style.Border.Left.Style = b
                ws.Cells(r, 1, r, 4).Style.Border.Right.Style = b

                ws.Cells(r, 1, r, 6).Style.Border.Bottom.Style = b
                ws.Cells(r, 1, r, 6).Style.Border.Top.Style = b
                ws.Cells(r, 1, r, 6).Style.Border.Left.Style = b
                ws.Cells(r, 1, r, 6).Style.Border.Right.Style = b

                ws.Cells(r, 1, r, 10).Style.Border.Bottom.Style = b
                ws.Cells(r, 1, r, 10).Style.Border.Top.Style = b
                ws.Cells(r, 1, r, 10).Style.Border.Left.Style = b
                ws.Cells(r, 1, r, 10).Style.Border.Right.Style = b

                ws.Cells(r, 1).Value = reader("Fullname").ToString
                If IsDate(reader("DateOfBirth")) Then
                    ws.Cells(r, 5).Value = reader("DateOfBirth")
                    ws.Cells(r, 5).Style.Numberformat.Format = "dd-mmm-yy"
                    ws.Cells(r, 5).Style.HorizontalAlignment = Style.ExcelHorizontalAlignment.Center

                Else
                    ws.Cells(r, 5).Value = reader("DateOfBirth").ToString
                    ws.Cells(r, 5).Style.HorizontalAlignment = Style.ExcelHorizontalAlignment.Center

                End If
                ws.Cells(r, 7).Value = reader("Relationship").ToString
                ws.Cells(r, 7).Style.HorizontalAlignment = Style.ExcelHorizontalAlignment.Center


                ws.Cells(r, 1, r, 4).Merge = True
                ws.Cells(r, 5, r, 6).Merge = True
                ws.Cells(r, 7, r, 10).Merge = True
                r += 1
            End While
            reader.Close()



            ''''''EDUCATIONAL BACKGROUND
            r = 30
            cmd.CommandText = "SELECT TOP 3 * FROM ApplicantEducation WHERE ApplicantGUID=@ApplicantGUID ORDER By EndingDate DESC"
            'cmd.CommandText = "SELECT * FROM ApplicantEducation WHERE ApplicantGUID=@ApplicantGUID ORDER By EndingDate DESC"
            i = reader.RecordsAffected.ToString
            'If i > 3 Then
            '    ws.InsertRow(r, i - 3)
            'End If

            reader = cmd.ExecuteReader
            While reader.Read
                ws.Cells(r, 1).Value = reader("NameOfSchool").ToString
                If IsDate(reader("StartedDate")) Then
                    ws.Cells(r, 5).Value = Year(reader("StartedDate")).ToString
                Else
                    ws.Cells(r, 5).Value = reader("StartedDate").ToString
                End If
                ws.Cells(r, 7).Value = reader("DegreeObtained").ToString
                r += 1
            End While

            reader.Close()


            ''''''SHIPBOARD EMPLOYMENT DOCUMENTS
            r = 34
            cmd.CommandText = "SELECT * FROM vwApplicantTravelDocumentLatest WHERE ApplicantGUID=@ApplicantGUID AND DocumentTitle IN('SIRB','SRC','PHILPAS')"
            reader = cmd.ExecuteReader
            Dim z As Integer = 0

            While reader.Read
                If reader("DocumentTitle").ToString = "SIRB" Then
                    z = 0
                ElseIf reader("DocumentTitle").ToString = "SRC" Then
                    z = 1
                ElseIf reader("DocumentTitle").ToString = "PHILPAS" Then
                    z = 2
                End If
                ws.Cells(r + z, 3).Value = reader("DocumentNo").ToString
                ws.Cells(r + z, 6).Value = reader("DateIssued")
                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r + z, 6).Style.Numberformat.Format = "dd-mmm-yy"

                End If

                If IsDate(reader("DateExpiry")) Then
                    ws.Cells(r + z, 10).Value = reader("DateExpiry")
                    ws.Cells(r + z, 10).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r + z, 10).Value = reader("DateExpiry").ToString

                End If

            End While
            reader.Close()



            ''''''Issued at PHILS.
            r += 4
            ws.Cells(r, 3).Value = sss.ToString

            'ws.Cells(r, 6).Value = tin.ToString
            'If String.IsNullOrEmpty(tin.ToString) Then
            ws.Cells(r, 6).Value = pagibig.ToString
            'End If
            ws.Cells(r, 10).Value = philHealth.ToString


            ''''''Philippine licenses
            r += 3

            'cmd.CommandText = "SELECT * FROM vwApplicantTravelDocumentLatest WHERE ApplicantGUID=@ApplicantGUID AND DocumentTitle IN('CERTOC','ENDOCERT') AND IssuingCountry='Philippines'"
            cmd.CommandText = "SELECT * FROM ApplicantVitaeLicense LEFT JOIN vwApplicantTravelDocumentLatest ON DocumentAbr=DocumentTitle AND  ApplicantVitaeLicense.ApplicantGUID=vwApplicantTravelDocumentLatest.ApplicantGUID WHERE ApplicantVitaeLicense.ApplicantGUID=@ApplicantGUID AND Category=@Category"
            cmd.Parameters.AddWithValue("@Category", "Philippine License")

            reader = cmd.ExecuteReader
            z = 0
            While reader.Read

                If reader("Descriptive").ToString = "Certificate of Competency" Then
                    z = 0
                ElseIf reader("Descriptive").ToString = "Certificate of Endorsement" Then
                    z = 1
                End If

                ws.Cells(r + z, 5).Value = reader("DocumentNo").ToString

                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r + z, 8).Value = reader("DateIssued")
                    ws.Cells(r + z, 8).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r + z, 8).Value = reader("DateIssued").ToString

                End If

                If IsDate(reader("DateExpiry")) Then
                    ws.Cells(r + z, 10).Value = reader("DateExpiry")
                    ws.Cells(r + z, 10).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r + z, 10).Value = reader("DateExpiry").ToString

                End If

            End While
            reader.Close()
            r += 3

            'foreign license and seaman's book
            'cmd.CommandText = "SELECT * FROM vwApplicantTravelDocumentLatest WHERE ApplicantGUID=@ApplicantGUID AND DocumentTitle IN('SMB','LICENSE', 'VISA') AND IssuingCountry IN('Liberia','Panama','United States of America')"
            cmd.Parameters.RemoveAt("@Category")
            cmd.Parameters.AddWithValue("@Category", "Foreign License")
            reader = cmd.ExecuteReader
            z = 0
            While reader.Read

                If reader("Descriptive").ToString = "Liberian Seaman Book" Then
                    z = 0
                ElseIf reader("Descriptive").ToString = "Liberian License" Then
                    z = 1
                ElseIf reader("Descriptive").ToString = "Panamanian Seaman Book" Then

                    z = 2
                ElseIf reader("Descriptive").ToString = "Panamanial License" Then
                    z = 3
                ElseIf reader("Descriptive").ToString = "U.S. Visa" Then

                    z = 4
                End If

                ws.Cells(r + z, 5).Value = reader("DocumentNo").ToString
                ws.Cells(r + z, 6).Value = reader("Capacity").ToString
                If IsDate(reader("DateIssued")) Then

                    ws.Cells(r + z, 8).Value = reader("DateIssued")
                    ws.Cells(r + z, 8).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r + z, 8).Value = reader("DateIssued").ToString

                End If

                If IsDate(reader("DateExpiry")) Then
                    ws.Cells(r + z, 10).Value = reader("DateExpiry")
                    ws.Cells(r + z, 10).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r + z, 10).Value = reader("DateExpiry").ToString

                End If

            End While




            con.Close()
        End Using


        Return p
    End Function
    Private Function GenerateCVSSM2ndPage(ByVal p As ExcelPackage, ApplicantGUID As String) As ExcelPackage
        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(2)

        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Row(1).Style.Font.Size = 14
        ws.Row(1).Style.Font.Name = "Times New Roman"
        Dim r As Integer = 4
        Dim c As Integer = 1
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center




        Dim con As SqlConnection = New SqlConnection(WebConfigurationManager.ConnectionStrings("dbConstring").ConnectionString)
        Dim cmd As SqlCommand = New SqlCommand
        cmd.Connection = con

        cmd.CommandText = "SELECT * FROM ApplicantVitaeCourses LEFT JOIN vwApplicantTrainingLatest ON ApplicantVitaeCourses.TrainingID=vwApplicantTrainingLatest.TrainingID AND  ApplicantVitaeCourses.ApplicantGUID=vwApplicantTrainingLatest.ApplicantGUID WHERE ApplicantVitaeCourses.ApplicantGUID=@ApplicantGUID AND Category=@Category"
        cmd.Parameters.AddWithValue("@ApplicantGUID", ApplicantGUID.ToString)
        cmd.Parameters.AddWithValue("@Category", "A. Deck Officers")



        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            r = 5

            While reader.Read
                ws.Cells(r, 2).Value = reader("CertificateNo").ToString

                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r, 3).Value = reader("DateIssued")
                    ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 3).Value = reader("DateIssued").ToString
                End If
                r += 1
            End While

            reader.Close()

            r += 1
            cmd.Parameters.RemoveAt("@Category")
            cmd.Parameters.AddWithValue("@Category", "B. Engineering Officers")
            reader = cmd.ExecuteReader

            While reader.Read
                ws.Cells(r, 2).Value = reader("CertificateNo").ToString
                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r, 3).Value = reader("DateIssued")

                    ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 3).Value = reader("DateIssued").ToString

                End If
                r += 1

            End While


            reader.Close()

            r += 1
            cmd.Parameters.RemoveAt("@Category")
            cmd.Parameters.AddWithValue("@Category", "C. Courses for Tankers")
            reader = cmd.ExecuteReader

            While reader.Read
                ws.Cells(r, 2).Value = reader("CertificateNo").ToString
                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r, 3).Value = reader("DateIssued")

                    ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 3).Value = reader("DateIssued").ToString

                End If
                r += 1

            End While


            reader.Close()

            r += 1

            cmd.Parameters.RemoveAt("@Category")
            cmd.Parameters.AddWithValue("@Category", "D. Courses for Passenger Vessels")
            reader = cmd.ExecuteReader

            While reader.Read
                ws.Cells(r, 2).Value = reader("CertificateNo").ToString
                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r, 3).Value = reader("DateIssued")
                    ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 3).Value = reader("DateIssued").ToString
                End If
                r += 1

            End While


            reader.Close()
            r += 1

            cmd.Parameters.RemoveAt("@Category")
            cmd.Parameters.AddWithValue("@Category", "E. Other Specialized Training Course")
            reader = cmd.ExecuteReader

            While reader.Read
                ws.Cells(r, 2).Value = reader("CertificateNo").ToString
                If IsDate(reader("DateIssued")) Then
                    ws.Cells(r, 3).Value = reader("DateIssued")
                    ws.Cells(r, 3).Style.Numberformat.Format = "yyyy-mm-dd"
                Else
                    ws.Cells(r, 3).Value = reader("DateIssued").ToString
                End If
                r += 1


            End While


            con.Close()
        End Using


        Return p
    End Function
    Private Function GenerateCVSSM3rdPage(ByVal p As ExcelPackage, ApplicantGUID As String) As ExcelPackage
        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(3)

        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Row(1).Style.Font.Size = 14
        ws.Row(1).Style.Font.Name = "Times New Roman"
        Dim r As Integer = 5
        Dim c As Integer = 1
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center



        Dim con As SqlConnection = New SqlConnection(WebConfigurationManager.ConnectionStrings("dbConstring").ConnectionString)
        Dim cmd As SqlCommand = New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT TOP 16 * FROM ApplicantExperienceVessel WHERE ApplicantGUID=@ApplicantGUID ORDER BY StartingDate DESC"
        cmd.Parameters.AddWithValue("@ApplicantGUID", ApplicantGUID.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read
                ws.Row(r).Style.Font.Size = 8
                ws.Row(r).Style.Font.Name = "Arial"
                ws.Cells(r, 1).Value = reader("NameOfVessel").ToString
                ws.Cells(r, 2).Value = reader("Rank").ToString

                If IsDate(reader("StartingDate")) Then
                    ws.Cells(r, 3).Value = reader("StartingDate")
                    ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"

                Else
                    ws.Cells(r, 3).Value = reader("StartingDate").ToString
                End If

                If IsDate(reader("EndingDate")) Then
                    ws.Cells(r, 4).Value = reader("EndingDate")
                    ws.Cells(r, 4).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 4).Value = reader("EndingDate").ToString

                End If
                ws.Cells(r, 5).Value = reader("GRT").ToString
                ws.Cells(r, 6).Value = reader("EngineType").ToString + "/" + reader("HP").ToString
                ws.Cells(r, 7).Value = reader("TypeOfVessel").ToString + "/" + reader("Flag").ToString
                ws.Cells(r, 8).Value = reader("ReasonForLeaving").ToString
                ws.Cells(r, 9).Value = reader("NameOfPrincipal").ToString
                ws.Cells(r, 10).Value = reader("NameOfLocalAgent").ToString
                ws.Cells(r, 11).Value = reader("MasterNationality").ToString
                r += 1

            End While
            reader.Close()

            r = 22
            cmd.CommandText = "SELECT TOP 1 * FROM ApplicantFamily WHERE ApplicantGUID=@ApplicantGUID AND Beneficiary=1 ORDER BY ID DESC"
            reader = cmd.ExecuteReader
            While reader.Read
                ws.Cells(r, 2).Value = reader("FullName").ToString
                ws.Cells(r, 7).Value = reader("Relationship").ToString
                ws.Cells(r, 10).Value = reader("ContactNo").ToString
            End While
            reader.Close()

            r = 23
            cmd.CommandText = "SELECT TOP 1 *, Bank.Address as BankAddress FROM ApplicantAllotment INNER JOIN Bank ON Bank.GUID=BankGUID WHERE ApplicantGUID=@ApplicantGUID ORDER BY ApplicantAllotment.ID DESC"
            reader = cmd.ExecuteReader
            While reader.Read
                ws.Cells(r, 2).Value = reader("FullName").ToString
                ws.Cells(r, 7).Value = reader("Relationship").ToString
                ws.Cells(r, 10).Value = reader("TelephoneNo").ToString + ", " + reader("CellphoneNo").ToString
                r += 1
                ws.Cells(r, 2).Value = reader("Address").ToString
                r += 1
                ws.Cells(r, 2).Value = reader("BankName").ToString
                ws.Cells(r, 7).Value = reader("BankAddress").ToString
                ws.Cells(r, 10).Value = reader("BankAccountNo").ToString

            End While

            con.Close()
        End Using

        Return p
    End Function
    Private Function GenerateCVSSM4thPage(ByVal p As ExcelPackage, ApplicantGUID As String) As ExcelPackage
        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(4)

        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Row(1).Style.Font.Size = 14
        ws.Row(1).Style.Font.Name = "Times New Roman"
        Dim r As Integer = 5
        Dim c As Integer = 1
        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center


        Dim con As SqlConnection = New SqlConnection(WebConfigurationManager.ConnectionStrings("dbConstring").ConnectionString)
        Dim cmd As SqlCommand = New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT TOP 26 * FROM ApplicantExperienceAnchor WHERE ApplicantGUID=@ApplicantGUID ORDER BY StartingDate DESC"
        cmd.Parameters.AddWithValue("@ApplicantGUID", ApplicantGUID.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read
                ws.Row(r).Style.Font.Size = 8
                ws.Row(r).Style.Font.Name = "Arial"
                ws.Cells(r, 1).Value = reader("NameOfVessel").ToString
                If IsDate(reader("StartingDate")) Then
                    ws.Cells(r, 2).Value = reader("StartingDate")
                    ws.Cells(r, 2).Style.Numberformat.Format = "dd-mmm-yy"

                Else
                    ws.Cells(r, 2).Value = reader("StartingDate").ToString
                End If

                If IsDate(reader("EndingDate")) Then
                    ws.Cells(r, 3).Value = reader("EndingDate")
                    ws.Cells(r, 3).Style.Numberformat.Format = "dd-mmm-yy"
                Else
                    ws.Cells(r, 3).Value = reader("EndingDate").ToString

                End If
                ws.Cells(r, 4).Value = reader("Rank").ToString
                ws.Cells(r, 5).Value = reader("AreaOfOperation").ToString
                ws.Cells(r, 6).Value = reader("RigName").ToString + "&" + reader("RigType").ToString
                ws.Cells(r, 7).Value = reader("ScopeOfWork").ToString
                r += 1
            End While
            con.Close()
        End Using

        Return p
    End Function
    Dim nextOfKin As String = String.Empty
    Dim nextOfKinOccupation As String = String.Empty
    Dim nextOfKinOfficeAddress As String = String.Empty
    Dim nextOfKinTelNo As String = String.Empty
    Dim NextOfKinBirth As Date
    Private Sub RetrieveNExtOfKin(ByVal ApplicantGUID As String)
        Dim con As SqlConnection = New SqlConnection(WebConfigurationManager.ConnectionStrings("dbConstring").ConnectionString)
        Dim cmd As SqlCommand = New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT TOP 1 * FROM ApplicantFamily WHERE ApplicantGUID=@ApplicantGUID AND NextToKin=1"
        cmd.Parameters.AddWithValue("@ApplicantGUID", ApplicantGUID.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read
                nextOfKin = reader("FullName").ToString

                If IsDate(reader("DateOfBirth")) Then
                    NextOfKinBirth = reader("DateOfBirth")

                End If
                nextOfKinOccupation = reader("Occupation").ToString
                nextOfKinOfficeAddress = reader("OccupationOfficeAddress").ToString
                nextOfKinTelNo = reader("OccupationOfficeTelNo").ToString
            End While
            con.Close()
        End Using

    End Sub



End Class
