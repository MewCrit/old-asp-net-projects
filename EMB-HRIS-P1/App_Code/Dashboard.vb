Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class Dashboard


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ToString
    Private Shared fbString As String = WebConfigurationManager.ConnectionStrings("FbString").ToString



    Shared Function CountAppointy(Appointment As String, office As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) As app FROM UsersLedger WHERE Appointment=@Appointment AND Present=1 AND RegionalOffice=@Office"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Appointment", Appointment.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()

        End Using

    End Function


    ' Main Table Dashboard

    Function MainTable(Office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT Description As Office, Office As Code, COUNT(*) As Personnel,  SUM(case when Appointment = 'Regular' then 1 else 0 end) RegCount, " &
                        " SUM(case when Appointment = 'Contractual' then 1 else 0 end) ConCount," &
                        " SUM(case when Appointment = 'Consultant' then 1 else 0 end) ConsCount," &
                        " SUM(case when Appointment = 'Casual' then 1 else 0 end) CasCount," &
                        " SUM(case when Appointment = 'Temporary' then 1 else 0 end) TempCount," &
                        " SUM(case when Appointment = 'Detailed' then 1 else 0 end) DetCount," &
                        " (SELECT  COUNT(*)  FROM Plantillas WHERE UsersLedger.Office=Office) Plantillas FROM UsersLedger INNER JOIN Office ON Office.OfficeCode=Office WHERE Present=1 AND UsersLedger.RegionalOffice=@RegionalOffice GROUP BY Description, Office  "
        cmd.Parameters.AddWithValue("@RegionalOffice", Office.ToString)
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






    ' Advance Searching

    Private _FullName As String
    Public Property FullName() As String
        Get
            Return _FullName
        End Get
        Set(ByVal value As String)
            _FullName = value
        End Set
    End Property

    Private _Photo As String
    Public Property Photo() As String
        Get
            Return _Photo
        End Get
        Set(ByVal value As String)
            _Photo = value
        End Set
    End Property

    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property


    Shared Function EmployeeProfile(guid As String) As Dashboard

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.UserId, (PersonalDataSheet.Firstname + ' ' + PersonalDataSheet.Surname) As name, UserPhoto.PhotoPath FROM PersonalDataSheet INNER JOIN UserPhoto ON  PersonalDataSheet.UserId=UserPhoto.UserId  WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim d As New Dashboard
            While reader.Read

                d.Guid = reader("UserId").ToString
                d.FullName = reader("name").ToString
                d.Photo = reader("PhotoPath").ToString

            End While
            Return d
            con.Close()

        End Using


    End Function



    Shared Function SearchEducation(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.Guid,  (PersonalDataSheet.Firstname + ' ' +  PersonalDataSheet.Surname) As Name, SchoolLevel, School, EducationDegree FROm PersonalDataSheet INNER JOIN EducationalBackground ON PersonalDataSheet.Guid=EducationalBackground.PDSguid WHERE School LIKE '%' + @s + '%' OR EducationDegree LIKE '%' + @s + '%'"
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function SearchTrainings(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.Guid,  (PersonalDataSheet.Firstname + ' ' +  PersonalDataSheet.Surname) As Name, Trainings.Title FROm PersonalDataSheet INNER JOIN Trainings ON PersonalDataSheet.Guid=Trainings.PDSguid WHERE Trainings.Title LIKE '%' + @s + '%'"
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function SearchSkills(search As String, type As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.Guid,  (PersonalDataSheet.Firstname + ' ' +  PersonalDataSheet.Surname) As Name, Others FROm PersonalDataSheet INNER JOIN OtherSkills ON PersonalDataSheet.Guid=OtherSkills.PDSguid WHERE Others LIKE '%' + @s + '%'  AND Type=@Type"
        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@Type", type.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function SearchWorkExperience(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.Guid,  (PersonalDataSheet.Firstname + ' ' +  PersonalDataSheet.Surname) As Name, Position FROm PersonalDataSheet INNER JOIN WorkExperience ON PersonalDataSheet.Guid=WorkExperience.PDSguid WHERE Position LIKE '%' + @s + '%'"
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function SearchEligibility(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.Guid,  (PersonalDataSheet.Firstname + ' ' +  PersonalDataSheet.Surname) As Name, Eligibility FROm PersonalDataSheet INNER JOIN Eligibility ON PersonalDataSheet.Guid=Eligibility.PDSguid WHERE Eligibility LIKE '%' + @s + '%'"
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function SearchVoluntary(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PersonalDataSheet.Guid,  (PersonalDataSheet.Firstname + ' ' +  PersonalDataSheet.Surname) As Name, Organization FROm PersonalDataSheet INNER JOIN Voluntaries ON PersonalDataSheet.Guid=Voluntaries.PDSguid WHERE Organization LIKE '%' + @s + '%'"
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function





    Shared Function UserTrainingsList(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM Trainings WHERE PDSguid=@PDSguid ORDER BY From1 DESC"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function UserEducationList(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  EducationalBackground.*, EducationLevel.EducationLevel  FROM EducationalBackground INNER JOIN EducationLevel ON EducationalBackground.SchoolLevel=EducationLevel.EducationLevel WHERE PDSguid=@PDSguid ORDER BY EducationLevel.id"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function UserSkillList(guid As String, type As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  *  FROM OtherSkills WHERE PDSguid=@PDSguid AND Type=@Type  "
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)
        cmd.Parameters.AddWithValue("@Type", type.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function UserWorkList(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  *  FROM WorkExperience WHERE PDSguid=@PDSguid ORDER BY From1 DESC"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function UserEligibilityList(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  *  FROM Eligibility WHERE PDSguid=@PDSguid  "
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function UserVoluntariesList(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  *  FROM Voluntaries WHERE PDSguid=@PDSguid ORDER BY From1 DESC"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Shared Function CompareGender(Office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  SUM(case when Male = 1 then 1 else 0 end) As Male, Sum(case when Female = 1 then 1 else 0 end) As Female FROM Gender " &
                        "INNER JOIN PersonalDataSheet ON Gender.PDSguid=PersonalDataSheet.Guid INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId WHERE UsersLedger.Present = 1 AND UsersLedger.RegionalOffice=@Office"
        cmd.Parameters.AddWithValue("@Office", Office)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function CompareAppointment(Office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT	SUM(CASE WHEN Appointment ='Regular' then 1 else 0 end ) As RegCount, 	SUM(CASE WHEN Appointment ='Contractual' then 1 else 0 end ) As ConCount, SUM(CASE WHEN Appointment ='Consultant' then 1 else 0 end ) As CosCount FROM UsersLedger WHERE Present=1 AND RegionalOffice=@Office"
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt

            con.Close()

        End Using

    End Function


    Shared Function YearlyRecruitment(region As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DATENAME(Year,  DateRegular ) as Yearly, Count(DateRegular) as Regular FROM UsersLedger WHERE Appointment='Regular' AND Present=1 AND RegionalOffice=@RegionalOffice Group by  DATENAME(Year,  DateRegular )"
        cmd.Parameters.AddWithValue("@RegionalOffice", region.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function


    Shared Function YearlyRecruitmentContract(region As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT   DATENAME(Year,  DateHired ) as Yearly, Count(DateHired) as Contractual FROM UsersLedger WHERE Appointment ='Contractual' AND Present=1 AND RegionalOffice=@RegionalOffice Group by  DATENAME(Year,  DateHired )"
        cmd.Parameters.AddWithValue("@RegionalOffice", region.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function






    Shared Function BloodTypesCount(Office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(CASE WHEN BloodType ='O' then 1 else 0 end ) As O, " &
                           " SUM(CASE WHEN BloodType ='O-' then 1 else 0 end ) As Oz ," &
                           " SUM(CASE WHEN BloodType ='A+' then 1 else 0 end ) As A, " &
                           " SUM(CASE WHEN BloodType ='A-' then 1 else 0 end ) As Az," &
                           " SUM(CASE WHEN BloodType ='B+' then 1 else 0 end ) As A, " &
                           " SUM(CASE WHEN BloodType ='B-' then 1 else 0 end ) As Bz, " &
                           " SUM(CASE WHEN BloodType ='AB+' then 1 else 0 end ) As AB, " &
                           " SUM(CASE WHEN BloodType ='AB-' then 1 else 0 end ) As ABz " &
                           " From PersonalDataSheet LEFT Join UsersLedger On PersonalDataSheet.UserId=UsersLedger.UserId " &
                           " WHERE Present=1 AND RegionalOffice=@Office"
        cmd.Parameters.AddWithValue("@Office", Office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using



    End Function





    Shared Function BloodTypesCounter(Office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT BloodType, COUNT(BloodType) As BloodCount FROM PersonalDataSheet INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId WHERE RegionalOffice = @Office And Present=1 And BloodType IS NOT NULL GROUP BY  BloodType"
        cmd.Parameters.AddWithValue("@Office", Office)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using



    End Function




    Shared Function ReligionCounter(Office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Religion, COUNT(Religion) As RelgionCount FROM PersonalDataSheet INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId WHERE RegionalOffice = @Office And Present=1 And Religion IS NOT NULL GROUP BY  Religion"
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using



    End Function







    Shared Function CivilStatusCount() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT SUM(Case When Single = 1 then 1 else 0 end) As Single, SUM(Case When Married = 1 then 1 else 0 end) As Married, SUM(Case When Widowed = 1 then 1 else 0 end) As Widowed, SUM(Case When Widowed = 1 then 1 else 0 end) As Separated, SUM(Case When Others = 1 then 1 else 0 end) As Others FROM CivilStatus  "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using


    End Function


    ' Monitor Degree

    Shared Function EducationalDegree() As DataTable


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand("SELECT TOP 5  EducationDegree,  COUNT( EducationDegree) As CountDgree FROM EducationalBackground  WHERE EducationDegree IS NOT NULL GROUP By EducationDegree ", con)

        Dim dt As New DataTable
        Using con
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)

        End Using

        Return dt
    End Function


    ' User Filtering per Appointment

    Shared Function FilterUsers(appointment As String, regional As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PhotoPath, FullName, Position FROM UsersLedger INNER JOIN UserPhoto ON UsersLedger.UserId=UserPhoto.UserID WHERE Appointment=@Appointment AND RegionalOffice=@RegionalOffice AND Present=1 ORDER BY FullName"
        cmd.Parameters.AddWithValue("@Appointment", appointment.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", regional.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function



    ' User Filtering per Office

    Shared Function FilterUsersOffice(office As String, Regional As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PhotoPath, FullName, Position, Appointment FROM UsersLedger INNER JOIN UserPhoto ON UsersLedger.UserId=UserPhoto.UserID WHERE Office=@Office AND RegionalOffice=@RegionalOffice  AND Present=1 ORDER BY FullName"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", Regional.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function

    ' User Tagging

    Shared Function GetUserTags(Tag As String, Regional As String) As DataTable

        Dim dt As New DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT FullName, Position, UsersTagging.* FROM UsersLedger INNER JOIN UsersTagging ON UsersLedger.UserId=UsersTagging.UserId WHERE " + Tag + "=1 AND RegionalOffice=@RegionalOffice ORDER BY FullName"
        cmd.Parameters.AddWithValue("@RegionalOffice", Regional.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function


    ' Dec 12, 2017 Most loyal  
    Shared Function MostLoyal(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT Top 10 UserPhoto.PhotoPath, UsersLedger.FullName, UsersLedger.Appointment,  UsersLedger.DateRegular FROM UsersLedger INNER JOIN UserPhoto On UsersLedger.UserId=UserPhoto.UserID WHERE Present=1 AND RegionalOffice=@Office AND Appointment='Regular  '  ORDER BY DateRegular ASC "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using
    End Function


    ' Dec 23, 2017
    Shared Function MostLoyalContract(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT Top 10 UserPhoto.PhotoPath, UsersLedger.FullName, UsersLedger.Appointment,  UsersLedger.DateHired FROM UsersLedger INNER JOIN UserPhoto On UsersLedger.UserId=UserPhoto.UserID WHERE Present=1 AND RegionalOffice=@Office AND Appointment='Contractual  '  ORDER BY DateHired ASC "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using
    End Function


    ' Dec 12, 2017 Most loyal  
    Shared Function CountEthnicity(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = " SELECT TOP 10 Ethnicity, COUNT(Ethnicity) As EthnicityCount FROM PersonalDataSheet INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId WHERE RegionalOffice = @Office And Ethnicity IS NOT NULL And Present=1 GROUP BY  Ethnicity"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function


    ' Dec 12, 2017
    Shared Function CountCountry(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = " SELECT TOP 15 Country, COUNT(*) as CountCountry FROM Trainings  INNER JOIN PersonalDataSheet ON Trainings.PDSguid=PersonalDataSheet.Guid INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId WHERE UsersLedger.Present=1 AND Country IS NOT NULL AND UsersLedger.RegionalOffice=@Office GROUP BY Country "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using
    End Function




    ' Dec 28, 2017
    Shared Function ReadFeedBacks() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Category, COUNT(*) as CategoryCount FROM QuickFeedback GROUP BY Category "

        Dim dt As New DataTable

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function

    Shared Function ReadFeedBacks(filterCategory As String, filterModule As String) As DataTable

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM QuickFeedback WHERE Category=@Category AND Modules=@Modules"
        cmd.Parameters.AddWithValue("@Category", filterCategory.ToString)
        cmd.Parameters.AddWithValue("@Modules", filterModule.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function




End Class
