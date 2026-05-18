Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.Services
Imports System.IO
Imports System.Web.Script.Services

Public Class Personnel

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString


    Function Search(px As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UserPhoto.PhotoPath, FullName FROM UsersLedger INNER JOIN UserPhoto ON UsersLedger.UserId=UserPhoto.UserId  WHERE FullName LIKE '% + @s + %' "
        cmd.Parameters.AddWithValue("@s", px.ToString)

        Using con
            con.Open()
            Dim fn As String = String.Empty
            Dim photo As String = String.Empty
            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read

                fn = reader.GetValue(0).ToString
                photo = reader.GetValue(1).ToString

            End While

            con.Close()
            Return fn And photo
        End Using

    End Function





    ' View Employees

    Function DisplayEmployee(search As String, Regional As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT UsersLedger.UserId, FullName, Contact, Email, Office, Position, SalaryGrade, Appointment, DateHired, PhotoPath, Office.Description, Present  FROM UsersLedger INNER JOIN UserPhoto ON UsersLedger.UserId=UserPhoto.UserID INNER JOIN Office ON UsersLedger.Office=Office.OfficeCode WHERE RegionalOffice=@RegionalOffice AND  FullName LIKE '%' + @s + '%'  ORDER BY FullName"

        'If Not String.IsNullOrEmpty(search.ToString) Then
        '    cmd.CommandText += "  "
        'End If

        'If Not String.IsNullOrEmpty(office.ToString) Then
        '    cmd.CommandText += "  AND  Office=@Office  "
        'End If

        'If Not String.IsNullOrEmpty(sg.ToString) Then
        '    cmd.CommandText += "  AND  SalaryGrade=@SalaryGrade  "
        'End If

        'If Not String.IsNullOrEmpty(ap.ToString) Then
        '    cmd.CommandText += "  AND  Appointment=@Appointment  "
        'End If

        'cmd.CommandText += " AND DateHired BETWEEN @d1 AND @d2 ORDER BY FullName ASC"



        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", Regional.ToString)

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



    Shared Function CountEmployee(region As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger WHERE Present=1 AND RegionalOffice=@RegionalOffice"
        cmd.Parameters.AddWithValue("@RegionalOffice", region.ToString)

        Using con
            con.Open()
            Dim i As Integer = CType(cmd.ExecuteScalar, Integer)
            Return i
            con.Close()

        End Using

    End Function


    Shared Function CountAllEmployee(region As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger  WHERE Present=1 AND RegionalOffice=@RegionalOffice"
        cmd.Parameters.AddWithValue("@RegionalOffice", region.ToString)

        Using con
            con.Open()
            Dim i As Integer = CType(cmd.ExecuteScalar, Integer)
            Return i
            con.Close()

        End Using

    End Function




    ' DropDown Bind

    Function BindOffice() As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Office UNION SELECT NULL, NULL, NULL FROM Office ORDER BY OfficeCode  "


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

    Function BindOffice1() As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Office  ORDER BY OfficeCode  "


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


    Function BindRegionalOffice() As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RegionalOffices UNION SELECT NULL, NULL, NULL, NULL, NULL FROM RegionalOffices ORDER BY Regional  "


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


    Function BindAppointment() As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM AppointmentStatus UNION SELECT NULL, NULL FROM AppointmentStatus ORDER BY Appointment "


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

    Function BindPlantilla() As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT  Plantilla, SalaryGrade FROM Plantillas UNION SELECT NULL, NULL  FROM Plantillas ORDER BY SalaryGrade "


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



    ' Employee Contact Infos 
    Shared Function GetEmployeeContact(search As String, ap As String, office As String, regional As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UsersLedger.FullName, PersonalDataSheet.Guid, MobileNo.MobileNo As Contact, Email.Email, UsersLedger.Office, UsersLedger.Appointment FROM UsersLedger INNER JOIN   PersonalDataSheet ON PersonalDataSheet.UserId=UsersLedger.UserId INNER JOIN MobileNo ON PersonalDataSheet.Guid=MobileNo.PDSguid INNER JOIN Email ON PersonalDataSheet.Guid = Email.PDSguid WHERE UsersLedger.Present=1 AND MobileNo IS NOT NULL AND Email.Email IS NOT NULL AND RegionalOffice=@RegionalOffice"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND FullName LIKE '%' + @s + '%'"
        End If

        If Not String.IsNullOrEmpty(ap.ToString) Then
            cmd.CommandText += " AND Appointment=@Appointment"
        End If

        If Not String.IsNullOrEmpty(office.ToString) Then
            cmd.CommandText += " AND Office=@Office"
        End If

        cmd.CommandText += " ORDER BY FullName"

        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Appointment", ap.ToString)
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", regional.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function


    Shared Function BulkMessageEmail() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UsersLedger.FullName,   Email.Email   FROM UsersLedger INNER JOIN   PersonalDataSheet ON PersonalDataSheet.UserId=UsersLedger.UserId INNER JOIN MobileNo ON PersonalDataSheet.Guid=MobileNo.PDSguid INNER JOIN Email ON PersonalDataSheet.Guid = Email.PDSguid WHERE Present=1 AND Email.Email IS NOT NULL "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using


    End Function




    ' Submission

    Shared Function OfficeSubmission(office As String, RegionalOffice As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger WHERE Present=1 AND Office=@Office AND RegionalOffice=@RegionalOffice"

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", RegionalOffice.ToString)
        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()

        End Using

    End Function

    Shared Function OfficeSubmitted(office As String, pds As String, Regional As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger INNER JOIN Accomplish_PDS ON UsersLedger.UserId=Accomplish_PDS.UserID WHERE Present=1 AND Office=@Office AND PDSVersion=@pds AND RegionalOffice=@RegionalOffice "

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", Regional.ToString)
        cmd.Parameters.AddWithValue("@pds", pds.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()
        End Using

    End Function


    Shared Function PDSVersions() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = " SELECT PDSVersion FROM PDSVersions ORDER BY DateAdded DESC  "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using
    End Function


    Shared Function GetSubmissions(off As String, pds As String, office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand


        cmd.Connection = con
        cmd.CommandText = "SELECT  UsersLedger.UserID, FullName, Office, ExcelPath, FileName, PDSVersion, SubmissionDate FROM UsersLedger RIGHT JOIN Accomplish_PDS ON UsersLedger.UserId=Accomplish_PDS.UserID WHERE Present=1 AND Office=@Office AND PDSVersion=@pds AND RegionalOffice=@RegionalOffice"
        cmd.Parameters.AddWithValue("@Office", off.ToString)
        cmd.Parameters.AddWithValue("@pds", pds.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", office.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function TodaysSubmissions(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  UsersLedger.UserID, FullName, Office, ExcelPath, FileName, PDSVersion, SubmissionDate FROM UsersLedger RIGHT JOIN Accomplish_PDS ON UsersLedger.UserId=Accomplish_PDS.UserID WHERE Present=1    AND SubmissionDate>=CAST(GetDate() AS DATE) AND RegionalOffice=@RegionalOffice"
        cmd.Parameters.AddWithValue("@RegionalOffice", office.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    '' Accomplishment''

    Shared Sub InsertAccomplish(PDSGuid As String, PDSVersion As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM EncodedPDS WHERE PDSVersion=@PDSVersion AND PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSVersion", PDSVersion.ToString)
        cmd.Parameters.AddWithValue("@PDSGuid", PDSGuid.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                ' Do Nothing
            Else
                cmd.CommandText = "INSERT INTO EncodedPDS(PDSGuid, PDSVersion, DateAccomplished) VALUES (@PDSGuid, @PDSVersion, getdate())"
            End If

            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function DisplayAccomplishedPDS(PDSVersion As String, name As String, office As String) As DataTable

        Dim con As New SqlConnection(conString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.UserId, (Firstname + ' ' + Surname ) as Name, EncodedPDS.PDSVersion, EncodedPDS.DateAccomplished  FROM PersonalDataSheet INNER JOIN EncodedPDS ON PersonalDataSheet.Guid=EncodedPDS.PDSGuid INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId  WHERE EncodedPDS.PDSVersion=@PDSVersion "

        If Not String.IsNullOrEmpty(name.ToString) Then
            cmd.CommandText += " AND (Firstname LIKE '%' + @s + '%' )"
        End If

        If Not String.IsNullOrEmpty(office.ToString) Then
            cmd.CommandText += "  AND (RegionalOffice=@Office)"
        End If

        cmd.CommandText += " ORDER BY EncodedPDS.DateAccomplished DESC"

        cmd.Parameters.AddWithValue("@PDSVersion", PDSVersion.ToString)
        cmd.Parameters.AddWithValue("@s", name.ToString)
        cmd.Parameters.AddWithValue("@Office", office.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt

            con.Close()

        End Using
    End Function


    Shared Function CountAllEmployees(Office As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger WHERE Present=1 AND RegionalOffice=@Office"
        cmd.Parameters.AddWithValue("@Office", Office.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()
        End Using

    End Function




    Shared Function CountAccomplished(pds As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM EncodedPDS WHERE PDSVersion=@PDSVersion"
        cmd.Parameters.AddWithValue("@PDSVersion", pds.ToString)
        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()
        End Using

    End Function





    '' Geo Locations ''

    Shared Function ResidentialGeoLocations(office As String) As DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT (Firstname + ' ' + Surname) As Name,  Latitude, Longitude, ('<b>' + Firstname + ' ' + Surname + '</b> : ' + LotNo + ' ' + Street + ' ' + Subdivision + ' ' + Barangay + ' ' + City) As Address  FROM PersonalDataSheet INNER JOIN ResidentialAddress ON PersonalDataSheet.Guid=ResidentialAddress.PDSguid INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId  WHERE Present = 1 AND RegionalOffice=@RegionalOffice "
        cmd.Parameters.AddWithValue("@RegionalOffice", office.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function

    Shared Function PermanentGeoLocations(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT (Firstname + ' ' + Surname) As Name,  Latitude, Longitude, ('<b>' + Firstname + ' ' + Surname + '</b> : ' + LotNo + ' ' + Street + ' ' + Subdivision + ' ' + Barangay + ' ' + City) As Address  FROM PersonalDataSheet INNER JOIN PermanentAddress ON PersonalDataSheet.Guid=PermanentAddress.PDSguid INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId  WHERE Present = 1 AND RegionalOffice=@RegionalOffice "
        cmd.Parameters.AddWithValue("@RegionalOffice", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    ' December 6, 2017
    ' Insert Actions if any chhanges to PDS
    Shared Sub InsertPDSMonitoring(ByVal PdsGuid As String, ByVal Action As String, ByVal Page As String, ByVal Record As String, ByVal DateAdded As DateTime)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO PDSMonitoring( PdsGuid,  Action,  Page,  Record,  DateAdded) VALUES(@PdsGuid, @Action, @Page, @Record, @DateAdded)"
        cmd.Parameters.AddWithValue("@PdsGuid", PdsGuid.ToString)
        cmd.Parameters.AddWithValue("@Action", Action.ToString)
        cmd.Parameters.AddWithValue("@Page", Page.ToString)
        cmd.Parameters.AddWithValue("@Record", Record.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

        End Using

    End Sub


    ' December 06, 2017
    ' To Read Monitoring of PDS Action
    Shared Function ReadPDSAction(UserId As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.UserId, PDSMonitoring.* FROM PersonalDataSheet LEFT JOIN PDSMonitoring ON PersonalDataSheet.Guid=PDSMonitoring.PdsGuid WHERE UserId=@UserId ORDER BY DateAdded DESC"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function



    ' Dec 11, 2017 - Filter User per Office
    Shared Function GetUserOffice(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UserName FROM aspnet_Users INNER JOIN UsersLedger ON aspnet_Users.UserId=UsersLedger.UserId WHERE Office=@Office"
        cmd.Parameters.AddWithValue("@Office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function








End Class



Public Class UploadFinalPDS

    Private Shared ConString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString


    Private _UserID As String
    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property
    Private _PDSVersion As String
    Public Property PDSVersion() As String
        Get
            Return _PDSVersion
        End Get
        Set(ByVal value As String)
            _PDSVersion = value
        End Set
    End Property
    Private _ExcelPath As String
    Public Property ExcelPath() As String
        Get
            Return _ExcelPath
        End Get
        Set(ByVal value As String)
            _ExcelPath = value
        End Set
    End Property

    Private _FileName As String
    Public Property FileName() As String
        Get
            Return _FileName
        End Get
        Set(ByVal value As String)
            _FileName = value
        End Set
    End Property
    Private _FileSize As String
    Public Property FileSize() As String
        Get
            Return _FileSize
        End Get
        Set(ByVal value As String)
            _FileSize = value
        End Set
    End Property

    Private _SubmissionDate As String
    Public Property SubmissionDate() As String
        Get
            Return _SubmissionDate
        End Get
        Set(ByVal value As String)
            _SubmissionDate = value
        End Set
    End Property


    Public Sub UploadSubmission(u As UploadFinalPDS)

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Accomplish_PDS(UserID, PDSVersion, ExcelPath, FileName, FileSize, SubmissionDate) VALUES (@UserID, @PDSVersion, @ExcelPath, @FileName, @FileSize, @SubmissionDate)"
        cmd.Parameters.AddWithValue("@UserID", u.UserID.ToString)
        cmd.Parameters.AddWithValue("@PDSVersion", u.PDSVersion.ToString)
        cmd.Parameters.AddWithValue("@ExcelPath", u.ExcelPath.ToString)
        cmd.Parameters.AddWithValue("@FileName", u.FileName.ToString)
        cmd.Parameters.AddWithValue("@FileSize", u.FileSize.ToString)
        cmd.Parameters.AddWithValue("@SubmissionDate", u.SubmissionDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DeleteSubmissions(UserID As String)


        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Accomplish_PDS WHERE UserID=@UserID"
        cmd.Parameters.AddWithValue("@UserID", UserID)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function FileType(fl As String) As Boolean

        Dim ext As String = Path.GetExtension(fl)

        Select Case ext.ToLower()
            Case ".pdf"
                Return True
            Case Else
                Return False
        End Select



    End Function



    ' Employee Geo Location


    Shared Function GeoMarker() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT (FirstName + ' ' + MiddleName + ' ' + Surname) As Name, " &
                          " ResidentialAddress.Latitude, ResidentialAddress.Longitude FROM PersonalDataSheet " &
                          " INNER JOIN ResidentialAddress ON PersonalDataSheet.Guid=ResidentialAddress.PDSguid"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function










End Class



Public Class UserTags


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    Private _UserId As String
    Public Property UserId() As String
        Get
            Return _UserId
        End Get
        Set(ByVal value As String)
            _UserId = value
        End Set
    End Property

    Private _KeyPersonnel As Boolean
    Public Property KeyPersonnel() As Boolean
        Get
            Return _KeyPersonnel
        End Get
        Set(ByVal value As Boolean)
            _KeyPersonnel = value
        End Set
    End Property
    Private _SubKeyPersonnel As Boolean
    Public Property SubKeyPersonnel() As Boolean
        Get
            Return _SubKeyPersonnel
        End Get
        Set(ByVal value As Boolean)
            _SubKeyPersonnel = value
        End Set
    End Property
    Private _Detailed As Boolean
    Public Property Detailed() As Boolean
        Get
            Return _Detailed
        End Get
        Set(ByVal value As Boolean)
            _Detailed = value
        End Set
    End Property

    Private _DetailedOffice As String
    Public Property DetailedOffice() As String
        Get
            Return _DetailedOffice
        End Get
        Set(ByVal value As String)
            _DetailedOffice = value
        End Set
    End Property

    Private _Retired As Boolean
    Public Property Retired() As Boolean
        Get
            Return _Retired
        End Get
        Set(ByVal value As Boolean)
            _Retired = value
        End Set
    End Property

    Private _DateRetired As String
    Public Property DateRetired() As String
        Get
            Return _DateRetired
        End Get
        Set(ByVal value As String)
            _DateRetired = value
        End Set
    End Property

    Private _Resigned As Boolean
    Public Property Resigned() As Boolean
        Get
            Return _Resigned
        End Get
        Set(ByVal value As Boolean)
            _Resigned = value
        End Set
    End Property

    Private _DateResigned As String
    Public Property DateResigned() As String
        Get
            Return _DateResigned
        End Get
        Set(ByVal value As String)
            _DateResigned = value
        End Set
    End Property
    ' Dec 12, 2017
    Private _KeyPersonnel1 As Boolean
    Public Property KeyPersonnel1() As Boolean
        Get
            Return _KeyPersonnel1
        End Get
        Set(ByVal value As Boolean)
            _KeyPersonnel1 = value
        End Set
    End Property
    Private _SubKeyPersonnel1 As Boolean
    Public Property SubKeyPersonnel1() As Boolean
        Get
            Return _SubKeyPersonnel1
        End Get
        Set(ByVal value As Boolean)
            _SubKeyPersonnel1 = value
        End Set
    End Property

    Public Sub TagUser(u As UserTags)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersTagging WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", u.UserId.ToString)

        cmd.Parameters.AddWithValue("@KeyPersonnel", u.KeyPersonnel)
        cmd.Parameters.AddWithValue("@SubKeyPersonnel", u.SubKeyPersonnel)
        cmd.Parameters.AddWithValue("@Detailed", u.Detailed)
        cmd.Parameters.AddWithValue("@DetailedOffice", u.DetailedOffice.ToString)
        cmd.Parameters.AddWithValue("@Retired", u.Retired)
        cmd.Parameters.AddWithValue("@DateRetired", u.DateRetired.ToString)
        cmd.Parameters.AddWithValue("@Resigned", u.Resigned)
        cmd.Parameters.AddWithValue("@DateResigned", u.DateResigned.ToString)
        cmd.Parameters.AddWithValue("@PreviousKeyPersonnel", u.KeyPersonnel1)
        cmd.Parameters.AddWithValue("@PreviousSubKeyPersonnel", u.SubKeyPersonnel1)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "Update UsersTagging set KeyPersonnel=@KeyPersonnel, SubKeyPersonnel=@SubKeyPersonnel, Detailed=@Detailed, DetailedOffice=@DetailedOffice, Retired=@Retired, DateRetired=@DateRetired, Resigned=@Resigned, DateResigned=@DateResigned, PreviousKeyPersonnel=@PreviousKeyPersonnel, PreviousSubKeyPersonnel=@PreviousSubKeyPersonnel where UserId=@UserId"
            Else
                cmd.CommandText = "Insert into UsersTagging(UserId, KeyPersonnel, SubKeyPersonnel, Detailed, DetailedOffice, Retired, DateRetired, Resigned, DateResigned, PreviousKeyPersonnel, PreviousSubKeyPersonnel) values(@UserId, @KeyPersonnel, @SubKeyPersonnel, @Detailed, @DetailedOffice, @Retired, @DateRetired, @Resigned, @DateResigned,  @PreviousKeyPersonnel, @PreviousSubKeyPersonnel)"
            End If

            cmd.ExecuteNonQuery()

        End Using


    End Sub



    Shared Function ReadUserTag(UserId As String) As UserTags

        Dim u As New UserTags

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM UsersTagging WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read

                u.KeyPersonnel = reader("KeyPersonnel")
                u.SubKeyPersonnel = reader("SubKeyPersonnel")
                u.Detailed = reader("Detailed")
                u.DetailedOffice = reader("DetailedOffice").ToString
                u.Retired = reader("Retired")
                u.DateRetired = reader("DateRetired").ToString
                u.Resigned = reader("Resigned")
                u.DateResigned = reader("DateResigned").ToString

                ' Dec 12, 2017
                u.KeyPersonnel1 = reader("PreviousKeyPersonnel")
                u.SubKeyPersonnel1 = reader("PreviousSubKeyPersonnel")

            End While

        End Using

        Return u

    End Function






End Class



Public Class ChangeLogs

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    Public Shared Sub InsertChanges(Version As String, Application As String, Change As String, DateOfChange As DateTime, AddedBy As String, AddedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO aspnet_ChangeLogs(Version, Application, Change, DateOfChange, AddedBy, AddedDate) VALUES(@Version, @Application, @Change, @DateOfChange, @AddedBy, @AddedDate)"
        cmd.Parameters.AddWithValue("@Version", Version.ToString)
        cmd.Parameters.AddWithValue("@Application", Application.ToString)
        cmd.Parameters.AddWithValue("@Change", Change.ToString)
        cmd.Parameters.AddWithValue("@DateOfChange", DateOfChange)
        cmd.Parameters.AddWithValue("@AddedBy", AddedBy.ToString)
        cmd.Parameters.AddWithValue("@AddedDate", AddedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Shared Function ReadChanges() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM aspnet_ChangeLogs ORDER BY AddedDate"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Public Shared Sub DeleteChanges(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM aspnet_ChangeLogs WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()

        End Using

    End Sub


    Shared Function ReadApplication() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DISTINCT Application FROM aspnet_Modules"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function







End Class

