Imports System.IO
Imports System.Text
Imports System.Data
Imports System.Net
Imports System.Web.Services
Imports System.Net.Mail
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Web.Configuration
Imports Microsoft.VisualBasic

Public Class SeperateLogin

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    Private _id As Integer
    Private _guid As String
    Private _Email As String
    Private _Password As String
    Private _Name As String
    Private _office As String
    Private _Idno As String
    Private _department As String
    Private _Avatar As String
    Private _Previlege As String
    Private _Modules As String
    Private _Mobile As String
    Private _DateRegistered As String
    Private _OfficeCode As String
    Private _Locked As Boolean
    Private _Agency As String


    Public Property id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property guid() As String
        Get
            Return _guid
        End Get
        Set(value As String)
            _guid = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(value As String)
            _Email = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(value As String)
            _Name = value
        End Set
    End Property

    Public Property office() As String
        Get
            Return _office
        End Get
        Set(value As String)
            _office = value
        End Set
    End Property

    Public Property Idno() As String
        Get
            Return _Idno
        End Get
        Set(value As String)
            _Idno = value
        End Set
    End Property
    Public Property OfficeCode() As String
        Get
            Return _OfficeCode
        End Get
        Set(value As String)
            _OfficeCode = value
        End Set
    End Property
    Public Property department() As String
        Get
            Return _department
        End Get
        Set(value As String)
            _department = value
        End Set
    End Property

    Public Property Avatar() As String
        Get
            Return _Avatar
        End Get
        Set(value As String)
            _Avatar = value
        End Set
    End Property

    Public Property DateRegistered() As String
        Get
            Return _DateRegistered
        End Get
        Set(value As String)
            _DateRegistered = value
        End Set
    End Property


    Public Property Previlege() As String
        Get
            Return _Previlege
        End Get
        Set(value As String)
            _Previlege = value
        End Set
    End Property


    Public Property Modules() As String
        Get
            Return _Modules
        End Get
        Set(value As String)
            _Modules = value
        End Set
    End Property

    Public Property Locked() As Boolean
        Get
            Return _Locked
        End Get
        Set(value As Boolean)
            _Locked = value
        End Set
    End Property
    Public Property Agency() As String
        Get
            Return _Agency
        End Get
        Set(value As String)
            _Agency = value
        End Set
    End Property



    Public Sub Upd(sv As SeperateLogin)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeLogins SET  guid=@guid, Email=@Email, Name=@Name WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", sv.guid.ToString)
        cmd.Parameters.AddWithValue("@Email", sv.Email.ToString)
        cmd.Parameters.AddWithValue("@Name", sv.Name.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Public Sub Cpass(sv As SeperateLogin)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeLogins SET  guid=@guid, Password=@Password WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", sv.guid.ToString)
        cmd.Parameters.AddWithValue("@Password", sv.Password.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub





    Private _result As Integer
    Public Property result() As Integer
        Get
            Return _result
        End Get
        Set(value As Integer)
            _result = value
        End Set
    End Property

    Private _dt As New DataTable
    Public Property dt() As DataTable
        Get
            Return _dt
        End Get
        Set(value As DataTable)
            _dt = value
        End Set
    End Property

    Public Function Veri(ByVal vf As SeperateLogin) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficeLogins WHERE Name=@Name AND Password=@Password"
        cmd.Parameters.AddWithValue("@Name", vf.Name.ToString)
        cmd.Parameters.AddWithValue("@Password", vf.Password.ToString)

        Using con
            con.Open()
            result = DirectCast(cmd.ExecuteScalar(), Int32)
            con.Close()
        End Using

    End Function


    Shared Sub InsertProfile(guid As String, Email As String, Password As String, Name As String, office As String, Idno As String, Modules As String, Avatar As String, Mobile As String, Previlege As String, Department As String, DateRegistered As String, Locked As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeLogins(guid, Email, Password, Name, office, Idno, Modules, Avatar, Mobile, Previlege, Department, DateRegistered, Locked) VALUES (@guid, @Email, @Password, @Name, @office, @Idno, @Modules, @Avatar,  @Mobile, @Previlege, @Department, @DateRegistered, @Locked)"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Password", Password.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)
        cmd.Parameters.AddWithValue("@Idno", Idno.ToString)
        cmd.Parameters.AddWithValue("@Avatar", Avatar.ToString)
        cmd.Parameters.AddWithValue("@Modules", Modules.ToString)
        cmd.Parameters.AddWithValue("@Mobile", Mobile.ToString)
        cmd.Parameters.AddWithValue("@Previlege", Previlege.ToString)
        cmd.Parameters.AddWithValue("@Department", Department.ToString)
        cmd.Parameters.AddWithValue("@DateRegistered", DateRegistered.ToString)
        cmd.Parameters.AddWithValue("@Locked", Locked)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditProfile(GUID As String, Email As String, Name As String, Idno As String, Modules As String, Previlege As String, Department As String, dateedited As String, office As String, Mobile As String, Locked As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeLogins SET guid=@guid, Email=@Email, Name=@Name, office=@office, Idno=@Idno, Modules=@Modules, Mobile=@Mobile, Previlege=@Previlege, Department=@Department, dateedited=@dateedited, Locked=@Locked WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", GUID.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Idno", Idno.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)
        cmd.Parameters.AddWithValue("@Modules", Modules.ToString)
        cmd.Parameters.AddWithValue("@Previlege", Previlege.ToString)
        cmd.Parameters.AddWithValue("@Mobile", Mobile.ToString)
        cmd.Parameters.AddWithValue("@Department", Department.ToString)
        cmd.Parameters.AddWithValue("@dateedited", dateedited.ToString)
        cmd.Parameters.AddWithValue("@Locked", Locked)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditAvatar(guid As String, Avatar As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeLogins SET Avatar=@Avatar WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@Avatar", Avatar.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Function ViewBudg() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeLogins  "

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



    Shared Function UserProf(ByVal dd As String) As SeperateLogin

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeLogins.*, OfficeAgency.Description FROM OfficeLogins INNER JOIN OfficeAgency ON OfficeLogins.office=OfficeAgency.Agency  WHERE Name=@Name"
        cmd.Parameters.AddWithValue("@Name", dd.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim jeje As New SeperateLogin
            While reader.Read
                jeje.guid = reader("guid").ToString
                jeje.Name = reader("Name").ToString
                jeje.Idno = reader("Idno").ToString
                jeje.Email = reader("Email").ToString
                jeje.DateRegistered = reader("DateRegistered").ToString
                jeje.office = reader("office").ToString
                jeje.Avatar = reader("Avatar").ToString
                jeje.Modules = reader("Modules").ToString
                jeje.Mobile = reader("Mobile").ToString
                jeje.Previlege = reader("Previlege").ToString
                jeje.department = reader("Department").ToString
                jeje.Locked = reader("Locked").ToString
                jeje.Agency = reader("Description").ToString
            End While
            Return jeje
            con.Close()
        End Using

    End Function

    Shared Function UserProfile(ByVal dd As String) As SeperateLogin

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeLogins.*, OfficeAgency.Description FROM OfficeLogins INNER JOIN OfficeAgency ON OfficeLogins.office=OfficeAgency.Agency WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", dd.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim jeje As New SeperateLogin
            While reader.Read
                jeje.guid = reader("guid").ToString
                jeje.Name = reader("Name").ToString
                jeje.Idno = reader("Idno").ToString
                jeje.Email = reader("Email").ToString
                jeje.DateRegistered = reader("DateRegistered").ToString
                jeje.office = reader("office").ToString
                jeje.Avatar = reader("Avatar").ToString
                jeje.Modules = reader("Modules").ToString
                jeje.department = reader("department").ToString
                jeje.Previlege = reader("Previlege").ToString
                jeje.Mobile = reader("Mobile").ToString
                jeje.Locked = reader("Locked").ToString
                jeje.Agency = reader("Description").ToString
            End While
            Return jeje
            con.Close()
        End Using

    End Function


    Shared Function CountUserActivities(user As String) As SeperateLogin

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) As activity FROM OfficeObligation WHERE CreatedBy=@user"
        cmd.Parameters.AddWithValue("@user", user.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim jeje As New SeperateLogin
            While reader.Read 
                jeje.Name = reader("activity").ToString
                
            End While
            Return jeje
            con.Close()
        End Using



    End Function



    Shared Sub ResetPassword(email As String, password As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeLogins SET Password=@password WHERE Email=@email"
        cmd.Parameters.AddWithValue("@email", email.ToString)
        cmd.Parameters.AddWithValue("@password", password.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Private _setME As String
    Public Property SetMe() As String
        Get
            Return _setME
        End Get
        Set(value As String)
            value = _setME
        End Set
    End Property


    Shared Function IfNotAvailability(email As String) As SeperateLogin
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con

        Using con
            con.Open()
            cmd.CommandText = "SELECT COUNT(*) FROM OfficeLogins WHERE Email=@email"
            cmd.Parameters.AddWithValue("@email", email.ToString)
            Dim sm As New SeperateLogin

            Dim Cemail As String = cmd.ExecuteScalar.ToString

            If Cemail = 0 Then
                sm.SetMe = "Email Does not exist"
            Else
                sm.SetMe = "Password Successfully Reset."
            End If
            con.Close()
            Return sm
        End Using

    End Function




    Function DisplayMember(search As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT Avatar, Name, office, department, Idno, Email, Dateregistered FROM OfficeLogins   "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " WHERE Name LIKE '%' + @s + '%' OR department LIKE '%' + @s + '%' OR Idno LIKE '%' + @s + '%' "
        End If

        cmd.CommandText += " ORDER BY Dateregistered"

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

    Function LoadOffices() As DataSet
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT DISTINCT office FROM OfficeLogins UNION SELECT NULL FROM OfficeLogins ORDER BY office"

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

    Function GetOffice() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  Description, Code FROM Office UNION   SELECT NULL, NULL FROM Office ORDER BY Code"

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





    Shared Function Encryption(ByVal dis As String) As String

        Dim EK As String = "MAKV2SPBNI99212"
        Dim CB As Byte() = Encoding.Unicode.GetBytes(dis)
        Using ENC As Aes = Aes.Create()
            Dim hide As New Rfc2898DeriveBytes(EK, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, &H65, &H64, &H76, &H65, &H64, &H65, &H76})
            ENC.Key = hide.GetBytes(32)
            ENC.IV = hide.GetBytes(16)
            Using MS As New MemoryStream()
                Using CS As New CryptoStream(MS, ENC.CreateEncryptor(), CryptoStreamMode.Write)
                    CS.Write(CB, 0, CB.Length)
                    CS.Close()
                End Using
                dis = Convert.ToBase64String(MS.ToArray())
            End Using
        End Using
        Return dis

    End Function




    Shared Function SendMail(rpt As String, sbj As String, body As String) As Boolean

        Dim se As New MailMessage("planningtool.sender@gmail.com", rpt)
        se.Subject = sbj
        se.Body = body
        se.IsBodyHtml = True
        Dim smtp As New SmtpClient()
        smtp.Host = "smtp.gmail.com"
        smtp.EnableSsl = True
        Dim Credentials As New NetworkCredential()
        Credentials.UserName = "planningtool.sender@gmail.com"
        Credentials.Password = "planningtoolsender"
        smtp.UseDefaultCredentials = True
        smtp.Credentials = Credentials
        smtp.Port = 587
        smtp.Send(se)
        Return True

    End Function



    ' Ordinary User

    Shared Sub InsertOrdinaryUser(Id As String, Password As String, Email As String, Mobile As String, Name As String, Office As String, Previlege As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeEmployeeID (Guid, Employeeid, Password, Email, Mobile, Name, Office, Previlege) VALUES (NewID(), @Employeeid, @Password, @Email, @Mobile, @Name, @Office, @Previlege)"
        cmd.Parameters.AddWithValue("@Employeeid", Id.ToString)
        cmd.Parameters.AddWithValue("@Password", Password.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Mobile", Mobile.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Previlege", Previlege.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Shared Sub EditOrdinaryUser(ids As String, Id As String, Name As String, Office As String, Previlege As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeEmployeeID SET Employeeid=@Employeeid,  Name=@Name, Office=@Office, Previlege=@Previlege WHERE Guid=@id"
        cmd.Parameters.AddWithValue("@id", ids.ToString)
        cmd.Parameters.AddWithValue("@Employeeid", Id.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Previlege", Previlege.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Sub DeleteOrdinaryUser(id As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM OfficeEmployeeID WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", id.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub


    Function DisplayAllOrdinaryUser(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeEmployeeID "

        If Not String.IsNullOrEmpty(search.ToString) Then 
            cmd.CommandText += " WHERE (Employeeid LIKE '%' + @s + '%' OR Name LIKE '%' + @s + '%' OR Email LIKE '%' + @s + '%') "

        ElseIf Not String.IsNullOrEmpty(office.ToString) Then
            cmd.CommandText += " AND (Office=@Office)"
        End If
          
        cmd.CommandText += " ORDER By Employeeid ASC" 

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



     

    ' Planning Tool

    Private _employeeid As String 
  
    Public Property EmployeeID As String
        Get
            Return _employeeid
        End Get
        Set(value As String)
            _employeeid = value
        End Set
    End Property
    Public Property Password As String
        Get
            Return _Password
        End Get
        Set(value As String)
            _Password = value
        End Set
    End Property 
    Public Property Mobile As String
        Get
            Return _Mobile
        End Get
        Set(value As String)
            _Mobile = value
        End Set
    End Property
     
    Function LoginVerification(lv As SeperateLogin) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM OfficeLogins WHERE Idno=@Idno AND Password=@Password"
        cmd.Parameters.AddWithValue("@Idno", lv.EmployeeID.ToString)
        cmd.Parameters.AddWithValue("@Password", lv.Password.ToString)

        Using con
            con.Open()
            result = DirectCast(cmd.ExecuteScalar(), Int32)
            con.Close()
        End Using

    End Function

    Shared Function UserEmployeeProfile(id As String) As SeperateLogin

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OfficeLogins.*, Office.Description  FROM OfficeLogins INNER JOIN Office ON OfficeLogins.Department=Office.Code WHERE Idno=@IdNo"
        cmd.Parameters.AddWithValue("@IdNo", id.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim up As New SeperateLogin

            While reader.Read 
                up.Name = reader("Name").ToString
                up.EmployeeID = reader("Idno").ToString
                up.office = reader("Office").ToString
                up.Email = reader("Email").ToString
                up.Mobile = reader("Mobile").ToString
                up.Previlege = reader("Previlege").ToString 
                up.department = reader("Description").ToString
                up.Modules = reader("Modules").ToString
                up.OfficeCode = reader("Department").ToString
            End While
            Return up
            con.Close()
        End Using
    End Function

    Shared Sub ManageContact(id As String, Email As String, Mobile As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeEmployeeID SET Email=@Email, Mobile=@Mobile WHERE Employeeid=@ID"
        cmd.Parameters.AddWithValue("@ID", id.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Mobile", Mobile.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



   


End Class
