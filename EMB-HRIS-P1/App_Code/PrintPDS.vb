Imports System.IO
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Web.Configuration
Imports Microsoft.VisualBasic
Imports OfficeOpenXml
Imports OfficeOpenXml.Drawing



Public Class PrintPDS

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ToString


    ' 032117 CS Form No. 212 revised  Personal Data Sheet_new

    Public Function PersonalDatasheet(userId As String) As ExcelPackage
        Try
            ', units As String, unitz As String

            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Personnel\Reports\032117 CS Form No. 212 revised  Personal Data Sheet_new.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "Personel"
            p.Workbook.Properties.Title = "Personal Data Sheet"

            p = PDSData(p, userId)
            p = PDSData1(p, userId)
            p = PDSData2(p, userId)
            p = PDSData3(p, userId)

            Return p

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function




    Private Function PDSData(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets(1)

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"



        Dim ws2 As ExcelWorksheet = p.Workbook.Worksheets("C2")

        ws2.PrinterSettings.PaperSize = ePaperSize.Folio
        ws2.PrinterSettings.Orientation = eOrientation.Portrait
        ws2.Protection.IsProtected = False
        ws2.Protection.AllowFormatColumns = True
        ws2.Protection.AllowFormatRows = True

        ws2.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"


        Dim i As Integer = 10


        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM PersonalDataSheet WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con

            '' PDS Basic Profile '' 

            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read


                ws.Cells(i, 4).Value = reader("Surname").ToString
                i += 1
                ws.Cells(i, 4).Value = reader("Firstname").ToString
                ws.Cells(i, 12).Value = reader("Extension").ToString
                i += 1
                ws.Cells(i, 4).Value = reader("Middlename").ToString
                i += 1
                ws.Cells(i, 4).Value = reader("Birthdate").ToString.Replace("12:00:00 AM", "")
                i += 2
                ws.Cells(i, 4).Value = reader("PlaceofBirth").ToString
                i += 7
                ws.Cells(i, 4).Value = reader("Height").ToString + " m"
                i += 2
                ws.Cells(i, 4).Value = reader("Weight").ToString + " kg"
                i += 1
                ws.Cells(i, 4).Value = reader("BloodType").ToString
                i += 2
                ws.Cells(i, 4).Value = reader("GSISNo").ToString
                i += 2
                ws.Cells(i, 4).Value = reader("PagIBIGNo").ToString
                i += 2
                ws.Cells(i, 4).Value = reader("PhilHealthNo").ToString
                i += 1
                ws.Cells(i, 4).Value = reader("SSSNo").ToString
                i += 1
                ws.Cells(i, 4).Value = reader("TinNo").ToString
                i += 1
                ws.Cells(i, 4).Value = reader("AgencyEmployeeNo").ToString


            End While
            reader.Close()



            ' Gender

            Dim g As Integer = 3
            cmd.CommandText = "SELECT * FROM Gender WHERE PDSGuid=@Gender"
            cmd.Parameters.AddWithValue("@Gender", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(g, 15).Value = reader("Male")
                g += 1
                ws.Cells(g, 15).Value = reader("Female")

            End While
            reader.Close()

            ' Civil Status

            Dim cs As Integer = 5
            cmd.CommandText = "SELECT * FROM CivilStatus WHERE PDSguid=@CivilStatus"
            cmd.Parameters.AddWithValue("@CivilStatus", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(cs, 15).Value = reader("Single")
                cs += 2
                ws.Cells(cs, 15).Value = reader("Married")
                cs += 2
                ws.Cells(cs, 15).Value = reader("Widowed")
                cs += 1
                ws.Cells(cs, 15).Value = reader("Separated")
                cs += 1
                ws.Cells(cs, 15).Value = reader("Others")

            End While

            reader.Close()


            ' Citizenship

            Dim cz As Integer = 12
            Dim ct As Integer = 16

            cmd.CommandText = "SELECT * FROM Citizenship WHERE PDSguid=@Citizenship"
            cmd.Parameters.AddWithValue("@Citizenship", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(cz, 15).Value = reader("Filipino")
                cz += 1
                ws.Cells(cz, 15).Value = reader("DualCitizenShip")
                cz += 1
                ws.Cells(cz, 15).Value = reader("byBirth")
                cz += 1
                ws.Cells(cz, 15).Value = reader("byNaturalization")

                ws.Cells(ct, 10).Value = reader("IndicateCountry")

            End While

            reader.Close()

            ' Residential Address

            Dim ra As Integer = 17
            cmd.CommandText = "SELECT * FROM ResidentialAddress WHERE PDSGuid=@ResidentialAddress"
            cmd.Parameters.AddWithValue("@ResidentialAddress", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(ra, 9).Value = reader("LotNo")
                ws.Cells(ra, 12).Value = reader("Street")
                ra += 2
                ws.Cells(ra, 9).Value = reader("Subdivision")
                ws.Cells(ra, 12).Value = reader("Barangay")
                ra += 3
                ws.Cells(ra, 9).Value = reader("City")
                ws.Cells(ra, 12).Value = reader("Province")
                ra += 2
                ws.Cells(ra, 9).Value = reader("ZipCode")
            End While
            reader.Close()

            ' Permanent Address

            Dim pr As Integer = 25
            cmd.CommandText = "SELECT * FROM PermanentAddress WHERE PDSGuid=@PermanentAddress"
            cmd.Parameters.AddWithValue("@PermanentAddress", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(pr, 9).Value = reader("LotNo")
                ws.Cells(pr, 12).Value = reader("Street")
                pr += 2
                ws.Cells(pr, 9).Value = reader("Subdivision")
                ws.Cells(pr, 12).Value = reader("Barangay")
                pr += 2
                ws.Cells(pr, 9).Value = reader("City")
                ws.Cells(pr, 12).Value = reader("Province")
                pr += 2
                ws.Cells(pr, 9).Value = reader("ZipCode")

            End While
            reader.Close()

            ' Telephone

            Dim tn As Integer = 32
            cmd.CommandText = "SELECT TOP 1 Telephone FROM PhoneNo WHERE PDSGuid=@PhoneNo"
            cmd.Parameters.AddWithValue("@PhoneNo", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(tn, 9).Value = reader("Telephone")

            End While
            reader.Close()

            ' Telephone

            Dim mn As Integer = 33
            cmd.CommandText = "SELECT TOP 1 MobileNo FROM MobileNo WHERE PDSGuid=@MobileNo"
            cmd.Parameters.AddWithValue("@MobileNo", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(mn, 9).Value = reader("MobileNo")

            End While

            reader.Close()

            ' Email

            Dim em As Integer = 34
            cmd.CommandText = "SELECT TOP 1 Email FROM Email WHERE PDSGuid=@Email"
            cmd.Parameters.AddWithValue("@Email", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(em, 9).Value = reader("Email")

            End While
            reader.Close()


            ' FAMILY BACKGROUND


            ' Spouse



            Dim sp As Integer = 36
            cmd.CommandText = "SELECT * FROM Spouse WHERE PDSGuid=@Spouse"
            cmd.Parameters.AddWithValue("@Spouse", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(sp, 4).Value = reader("Surname")
                sp += 1
                ws.Cells(sp, 4).Value = reader("Firstname")
                ws.Cells(sp, 7).Value = reader("Extension")
                sp += 1
                ws.Cells(sp, 4).Value = reader("Middlename")
                sp += 1
                ws.Cells(sp, 4).Value = reader("Occupation")
                sp += 1
                ws.Cells(sp, 4).Value = reader("Employer")
                sp += 1
                ws.Cells(sp, 4).Value = reader("BuisinessAddress")
                sp += 1
                ws.Cells(sp, 4).Value = reader("TelephoneNo")

            End While
            reader.Close()


            ' Father

            Dim ft As Integer = 43
            cmd.CommandText = "SELECT * FROM Father WHERE PDSGuid=@Father"
            cmd.Parameters.AddWithValue("@Father", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(ft, 4).Value = reader("Surname")
                ft += 1
                ws.Cells(ft, 4).Value = reader("Firstname")
                ws.Cells(ft, 7).Value = reader("Extension")
                ft += 1
                ws.Cells(ft, 4).Value = reader("Middlename")
                ft += 1


            End While
            reader.Close()


            ' Mother

            Dim mt As Integer = 46
            cmd.CommandText = "SELECT * FROM Mother WHERE PDSGuid=@Mother"
            cmd.Parameters.AddWithValue("@Mother", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(mt, 4).Value = reader("MaidenName")
                mt += 1
                ws.Cells(mt, 4).Value = reader("Surname")
                mt += 1
                ws.Cells(mt, 4).Value = reader("FirstName")
                mt += 1
                ws.Cells(mt, 4).Value = reader("MiddleName")

            End While

            reader.Close()


            ' Children


            Dim ch As Integer = 37
            cmd.CommandText = "SELECT Top 12 * FROM Childrens WHERE PDSGuid=@Childrens"
            cmd.Parameters.AddWithValue("@Childrens", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(ch, 9).Value = reader("Name")
                ws.Cells(ch, 13).Value = reader("DateofBirth")
                ch += 1
            End While

            reader.Close()

            ' Elementary

            Dim ed As Integer = 54
            cmd.CommandText = "SELECT TOP 1  *  FROM EducationalBackground WHERE   PDSguid=@Elementary  AND SchoolLevel='ELEMENTARY' "
            cmd.Parameters.AddWithValue("@Elementary", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(ed, 4).Value = reader("School")
                ws.Cells(ed, 7).Value = reader("EducationDegree")
                ws.Cells(ed, 10).Value = reader("From1")

                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(ed, 11).Value = "PRESENT"
                Else
                    ws.Cells(ed, 11).Value = reader("To1")

                End If

                ws.Cells(ed, 12).Value = reader("HighestLevel")
                ws.Cells(ed, 13).Value = reader("YearGraduated")
                ws.Cells(ed, 14).Value = reader("Scholarship")

            End While
            reader.Close()




            ' Secondary

            Dim hs As Integer = 55
            cmd.CommandText = "SELECT TOP 1  *  FROM EducationalBackground WHERE PDSguid=@Secondary  AND SchoolLevel='SECONDARY' "
            cmd.Parameters.AddWithValue("@Secondary", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(hs, 4).Value = reader("School")
                ws.Cells(hs, 7).Value = reader("EducationDegree")
                ws.Cells(hs, 10).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(hs, 11).Value = "PRESENT"
                Else
                    ws.Cells(hs, 11).Value = reader("To1")

                End If
                ws.Cells(hs, 12).Value = reader("HighestLevel")
                ws.Cells(hs, 13).Value = reader("YearGraduated")
                ws.Cells(hs, 14).Value = reader("Scholarship")

            End While

            reader.Close()


            ' Vocational / Trade Course

            Dim vc As Integer = 56
            cmd.CommandText = "SELECT TOP 1  *  FROM EducationalBackground WHERE PDSguid=@VOCATIONAL  AND SchoolLevel='VOCATIONAL / TRADE COURSE' "
            cmd.Parameters.AddWithValue("@VOCATIONAL", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(vc, 4).Value = reader("School")
                ws.Cells(vc, 7).Value = reader("EducationDegree")
                ws.Cells(vc, 10).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(vc, 11).Value = "PRESENT"
                Else
                    ws.Cells(vc, 11).Value = reader("To1")

                End If
                ws.Cells(vc, 12).Value = reader("HighestLevel")
                ws.Cells(vc, 13).Value = reader("YearGraduated")
                ws.Cells(vc, 14).Value = reader("Scholarship")

            End While


            reader.Close()

            'College

            Dim cl As Integer = 57
            cmd.CommandText = "SELECT TOP 1  *  FROM EducationalBackground WHERE PDSguid=@College  AND SchoolLevel='COLLEGE' "
            cmd.Parameters.AddWithValue("@College", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(cl, 4).Value = reader("School")
                ws.Cells(cl, 7).Value = reader("EducationDegree")
                ws.Cells(cl, 10).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(cl, 11).Value = "PRESENT"
                Else
                    ws.Cells(cl, 11).Value = reader("To1")

                End If
                ws.Cells(cl, 12).Value = reader("HighestLevel")
                ws.Cells(cl, 13).Value = reader("YearGraduated")
                ws.Cells(cl, 14).Value = reader("Scholarship")

            End While

            reader.Close()

            'GraduateStudies

            Dim gr As Integer = 58
            cmd.CommandText = "SELECT TOP 1  *  FROM EducationalBackground WHERE PDSguid=@GraduateStudies  AND SchoolLevel='GRADUATE STUDIES' "
            cmd.Parameters.AddWithValue("@GraduateStudies", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(gr, 4).Value = reader("School")
                ws.Cells(gr, 7).Value = reader("EducationDegree")
                ws.Cells(gr, 10).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(gr, 11).Value = "PRESENT"
                Else
                    ws.Cells(gr, 11).Value = reader("To1")

                End If
                ws.Cells(gr, 12).Value = reader("HighestLevel")
                ws.Cells(gr, 13).Value = reader("YearGraduated")
                ws.Cells(gr, 14).Value = reader("Scholarship")

            End While
            reader.Close()


            'Eligibility

            Dim eg As Integer = 5
            cmd.CommandText = "SELECT TOP 7 *  FROM Eligibility WHERE Eligibility=@Eligibility ORDER BY DateAdded DESC"
            cmd.Parameters.AddWithValue("@Eligibility", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                'ws2.Cells(eg, 1).Value = reader("Eligibility")
                'ws2.Cells(eg, 6).Value = reader("Rating")
                'eg += 1

            End While

            con.Close()

        End Using
        Return p

    End Function

    Private Function PDSData1(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("C2")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim i As Integer = 5

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT TOP 7 *  FROM Eligibility WHERE PDSGuid=@Eligibility ORDER BY DateAdded DESC"
        cmd.Parameters.AddWithValue("@Eligibility", guid.ToString)

        Using con

            '' PDS Basic Profile '' 

            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read
                ws.Cells(i, 1).Value = reader("Eligibility")
                ws.Cells(i, 6).Value = reader("Rating")
                ws.Cells(i, 7).Value = reader("DateOfExamination")
                ws.Cells(i, 9).Value = reader("Place")
                ws.Cells(i, 12).Value = reader("LiscenceNo")
                ws.Cells(i, 13).Value = reader("ValiedDate")


                i += 1
            End While
            reader.Close()


            Dim g As Integer = 18
            cmd.CommandText = "SELECT Top 28 * FROM WorkExperience WHERE PDSGuid=@WorkExperience ORDER BY From1 DESC"
            cmd.Parameters.AddWithValue("@WorkExperience", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(g, 1).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(g, 3).Value = "PRESENT"
                Else
                    ws.Cells(g, 3).Value = reader("To1")

                End If
                ws.Cells(g, 4).Value = reader("Position")
                ws.Cells(g, 7).Value = reader("Agency")
                ws.Cells(g, 10).Value = reader("MonthlySalary")
                ws.Cells(g, 11).Value = reader("PayGrade")
                ws.Cells(g, 12).Value = reader("AppointmentStatus")

                If reader("GovtService") = "False" Then
                    ws.Cells(g, 13).Value = "N"
                Else
                    ws.Cells(g, 13).Value = "Y"
                End If

                g += 1


            End While
            reader.Close()


        End Using

        Return p

    End Function

    Private Function PDSData2(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("C3")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim i As Integer = 6

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT TOP 7 *  FROM Voluntaries WHERE PDSGuid=@Voluntaries ORDER BY From1 DESC"
        cmd.Parameters.AddWithValue("@Voluntaries", guid.ToString)

        Using con

            '' PDS Basic Profile '' 

            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read
                ws.Cells(i, 1).Value = reader("Organization")
                ws.Cells(i, 5).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(i, 6).Value = "PRESENT"
                Else
                    ws.Cells(i, 6).Value = reader("To1")

                End If
                ws.Cells(i, 7).Value = reader("Hours")
                ws.Cells(i, 8).Value = reader("Nature")
                i += 1

            End While
            reader.Close()


            Dim s As Integer = 19
            cmd.CommandText = "SELECT Top 21 * FROM Trainings WHERE PDSGuid=@Trainings ORDER BY From1 DESC"
            cmd.Parameters.AddWithValue("@Trainings", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(s, 1).Value = reader("Title")
                ws.Cells(s, 5).Value = reader("From1")
                If String.IsNullOrEmpty(reader("To1").ToString) Then
                    ws.Cells(s, 6).Value = "PRESENT"
                Else
                    ws.Cells(s, 6).Value = reader("To1")

                End If
                ws.Cells(s, 7).Value = reader("Hours")
                ws.Cells(s, 8).Value = reader("Supervisory")
                ws.Cells(s, 9).Value = reader("Conducted")
                s += 1


            End While
            reader.Close()

            reader.Close()


            Dim os As Integer = 43
            cmd.CommandText = "SELECT Top 7 * FROM OtherSkills WHERE PDSGuid=@OtherSkills AND Type='Skills'"
            cmd.Parameters.AddWithValue("@OtherSkills", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(os, 1).Value = reader("Others")
                'ws.Cells(os, 3).Value = reader("Distinctions")
                'ws.Cells(os, 9).Value = reader("Membership")

                os += 1


            End While

            reader.Close()


            Dim isx As Integer = 43
            cmd.CommandText = "SELECT Top 7 * FROM OtherSkills WHERE PDSGuid=@Recognition AND Type='Recognition'"
            cmd.Parameters.AddWithValue("@Recognition", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(isx, 3).Value = reader("Others")


                isx += 1


            End While
            reader.Close()

            Dim yu As Integer = 43
            cmd.CommandText = "SELECT Top 7 * FROM OtherSkills WHERE PDSGuid=@Membership AND Type='Membership'"
            cmd.Parameters.AddWithValue("@Membership", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(yu, 9).Value = reader("Others")
                yu += 1


            End While
            reader.Close()

        End Using

        Return p

    End Function

    Private Function PDSData3(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("C4")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left


        Dim i As Integer = 2

        Dim drm As Integer = 11
        Dim orm As Integer = 15
        Dim df As Integer = 20
        Dim crm As Integer = 21
        Dim trm As Integer = 25
        Dim psm As Integer = 29
        Dim brm As Integer = 32
        Dim lcm As Integer = 35
        Dim acm As Integer = 39
        Dim icm As Integer = 44
        Dim dcm As Integer = 46
        Dim scm As Integer = 48

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Surveys WHERE PDSGuid=@Surveys"
        cmd.Parameters.AddWithValue("@Surveys", guid.ToString)

        Using con

            '' PDS Basic Profile '' 

            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ca As String = String.Empty

            While reader.Read

                ' Third Degree

                ' cell N2
                ws.Cells(i, 14).Value = reader("ThirdDegree")
                i += 1
                ' cell N3
                If reader("ThirdDegree") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If

                i += 1

                ' Fourth Degree

                ' cell N4
                ws.Cells(i, 14).Value = reader("FourthDegree")
                i += 1
                ' cell N5
                If reader("FourthDegree") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(drm, 8).Value = reader("DegreeRemark")
                i += 1
                ' Offense

                ' cell N6
                ws.Cells(i, 14).Value = reader("Offense")
                i += 1
                ' cell N7
                If reader("Offense") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(orm, 8).Value = reader("OffenseRemarks")

                i += 1
                ' Court
                ' cell N8
                ws.Cells(i, 14).Value = reader("Court")
                i += 1
                ' cell N9
                If reader("Court") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(df, 11).Value = reader("CourtDate")
                ws.Cells(crm, 11).Value = reader("CourtRemarks")

                i += 1
                ' Tribunal

                ' cell N10
                ws.Cells(i, 14).Value = reader("Tribunal")
                i += 1
                ' cell N11
                If reader("Tribunal") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(trm, 8).Value = reader("TribunalRemarks")
                i += 1
                ' PrivateSector
                ' cell N12
                ws.Cells(i, 14).Value = reader("PrivateSector")
                i += 1
                ' cell N13
                If reader("PrivateSector") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(psm, 8).Value = reader("PrivateSectorRemarks")
                i += 1
                ' BarangayElection
                ' cell N14
                ws.Cells(i, 14).Value = reader("BarangayElection")
                i += 1
                ' cell N15
                If reader("BarangayElection") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(brm, 11).Value = reader("BarangayElectionRemarks")

                i += 1
                ' LocalCandidate
                ' cell N16
                ws.Cells(i, 14).Value = reader("LocalCandidate")
                i += 1
                ' cell N17
                If reader("LocalCandidate") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(lcm, 11).Value = reader("LocalCandidateRemarks")
                i += 1

                ' AnotherCountry
                ' cell N18
                ws.Cells(i, 14).Value = reader("AnotherCountry")
                i += 1
                ' cell N19
                If reader("AnotherCountry") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(acm, 8).Value = reader("AnotherCountryRemarks")

                i += 1

                ' Indigenous
                ' cell N20
                ws.Cells(i, 14).Value = reader("Indigenous")
                i += 1
                ' cell N21
                If reader("Indigenous") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(icm, 12).Value = reader("IndigenousRemarks")
                i += 1
                ' Disability
                ' cell N22
                ws.Cells(i, 14).Value = reader("Disability")
                i += 1
                ' cell N23
                If reader("Disability") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(dcm, 12).Value = reader("DisabilityRemarks")
                i += 1

                ' SoloParent
                ' cell N24
                ws.Cells(i, 14).Value = reader("SoloParent")
                i += 1
                ' cell N25
                If reader("SoloParent") = "FALSE" Then
                    ws.Cells(i, 14).Value = 1
                End If
                ws.Cells(scm, 12).Value = reader("SoloParentRemarks")


            End While
            reader.Close()

            ' Referencez z

            Dim rf As Integer = 52
            cmd.CommandText = "SELECT Top 3 * FROM Referencez WHERE PDSGuid=@Referencez"
            cmd.Parameters.AddWithValue("@Referencez", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(rf, 1).Value = reader("Name")
                ws.Cells(rf, 6).Value = reader("Address")
                ws.Cells(rf, 7).Value = reader("TelNo")
                rf += 1

            End While
            reader.Close()

            Dim g As Integer = 61
            cmd.CommandText = "SELECT Top 1 * FROM GovID WHERE PDSGuid=@GovID AND SetActive=1"
            cmd.Parameters.AddWithValue("@GovID", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(g, 4).Value = reader("IDno")
                g += 1
                ws.Cells(g, 4).Value = reader("GovID")
                g += 2
                ws.Cells(g, 4).Value = reader("IssuanceDate")


            End While
            reader.Close()

        End Using

        Return p

    End Function




    ' Education Extrasheet



    Public Function ExtraSheet(userId As String) As ExcelPackage
        Try
            ', units As String, unitz As String 
            Dim newFile As FileInfo = New FileInfo(HttpContext.Current.Server.MapPath("~\Personnel\Reports\pds_XtraSheet.xlsx"))
            Dim p As ExcelPackage = New ExcelPackage(newFile)
            p.Workbook.Properties.Author = "PDS"
            p.Workbook.Properties.Title = "PDS Extra Sheet"

            p = EducationXtra(p, userId)
            p = EligibilityXtra(p, userId)
            p = WorkExperienceXtra(p, userId)
            p = VoluntaryXtra(p, userId)
            p = TriainingXtra(p, userId)
            p = OthersXtra(p, userId)

            Return p

        Catch ex As Exception
            Throw New Exception(ex.Message.ToString)
        End Try

    End Function
    Private Function EducationXtra(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("Education")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim i As Integer = 6

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM EducationalBackground WHERE PDSGuid=@EducationalBackground"
        cmd.Parameters.AddWithValue("@EducationalBackground", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 1).Value = reader("SchoolLevel")
                ws.Cells(i, 4).Value = reader("School")
                ws.Cells(i, 7).Value = reader("EducationDegree")
                ws.Cells(i, 10).Value = reader("From1")
                ws.Cells(i, 11).Value = reader("To1")
                ws.Cells(i, 12).Value = reader("HighestLevel").ToString.Replace("&nbsp;", "")
                ws.Cells(i, 13).Value = reader("YearGraduated")
                ws.Cells(i, 14).Value = reader("Scholarship")
                i += 1


            End While
            reader.Close()
            con.Close()
        End Using

        Return p

    End Function

    Private Function EligibilityXtra(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("Eligibility")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim i As Integer = 4

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Eligibility WHERE PDSGuid=@Eligibility"
        cmd.Parameters.AddWithValue("@Eligibility", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 1).Value = reader("Eligibility")
                ws.Cells(i, 6).Value = reader("Rating")
                ws.Cells(i, 7).Value = reader("DateOfExamination")
                ws.Cells(i, 9).Value = reader("Place")
                ws.Cells(i, 12).Value = reader("LiscenceNo")
                ws.Cells(i, 13).Value = reader("ValiedDate")
                i += 1


            End While
            reader.Close()
            con.Close()
        End Using

        Return p

    End Function

    Private Function WorkExperienceXtra(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("WorkExperience")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim i As Integer = 6

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM WorkExperience WHERE PDSGuid=@WorkExperience"
        cmd.Parameters.AddWithValue("@WorkExperience", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 1).Value = reader("From1")
                ws.Cells(i, 3).Value = reader("To1")
                ws.Cells(i, 4).Value = reader("Position")
                ws.Cells(i, 7).Value = reader("Agency")
                ws.Cells(i, 10).Value = reader("MonthlySalary")
                ws.Cells(i, 11).Value = reader("PayGrade")
                ws.Cells(i, 12).Value = reader("AppointmentStatus")
                ws.Cells(i, 13).Value = reader("GovtService")

                i += 1


            End While
            reader.Close()
            con.Close()
        End Using

        Return p

    End Function

    Private Function VoluntaryXtra(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("VoluntaryWorks")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim i As Integer = 5

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Voluntaries WHERE PDSGuid=@Voluntaries"
        cmd.Parameters.AddWithValue("@Voluntaries", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 1).Value = reader("Organization")
                ws.Cells(i, 5).Value = reader("From1")
                ws.Cells(i, 6).Value = reader("To1")
                ws.Cells(i, 7).Value = reader("Hours")
                ws.Cells(i, 8).Value = reader("Nature")

                i += 1


            End While
            reader.Close()
            con.Close()
        End Using

        Return p

    End Function

    Private Function TriainingXtra(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("Trainings")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim i As Integer = 6

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Trainings WHERE PDSGuid=@Trainings"
        cmd.Parameters.AddWithValue("@Trainings", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 1).Value = reader("Title")
                ws.Cells(i, 5).Value = reader("From1")
                ws.Cells(i, 6).Value = reader("To1")
                ws.Cells(i, 7).Value = reader("Hours")
                ws.Cells(i, 8).Value = reader("Supervisory")
                ws.Cells(i, 9).Value = reader("Conducted")

                i += 1


            End While
            reader.Close()
            con.Close()
        End Using

        Return p

    End Function

    Private Function OthersXtra(ByVal p As ExcelPackage, guid As String) As ExcelPackage

        Dim ws As ExcelWorksheet = p.Workbook.Worksheets("Others")

        ws.PrinterSettings.PaperSize = ePaperSize.Folio
        ws.PrinterSettings.Orientation = eOrientation.Portrait
        ws.Protection.IsProtected = False
        ws.Protection.AllowFormatColumns = True
        ws.Protection.AllowFormatRows = True

        ws.Cells(1, 10, 7, 10).Style.Font.Name = "Times New Roman"

        Dim b As Style.ExcelBorderStyle = Style.ExcelBorderStyle.Thin
        Dim cent As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Center
        Dim lef As Style.ExcelHorizontalAlignment = Style.ExcelHorizontalAlignment.Left

        Dim i As Integer = 3

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OtherSkills WHERE PDSGuid=@Skills AND Type='Skills' "
        cmd.Parameters.AddWithValue("@Skills", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader


            ' Skills

            While reader.Read

                ws.Cells(i, 1).Value = reader("Others")


            End While
            reader.Close()

            ' Skills

            cmd.CommandText = "SELECT  * FROM OtherSkills WHERE PDSGuid=@Recognition AND Type='Recognition'"
            cmd.Parameters.AddWithValue("@Recognition", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 3).Value = reader("Others")

            End While
            reader.Close()


            ' Membership

            cmd.CommandText = "SELECT  * FROM OtherSkills WHERE PDSGuid=@Membership AND Type='Membership'"
            cmd.Parameters.AddWithValue("@Membership", guid.ToString)
            reader = cmd.ExecuteReader

            While reader.Read

                ws.Cells(i, 9).Value = reader("Others")

            End While
            reader.Close()

            con.Close()
        End Using

        Return p

    End Function


End Class
