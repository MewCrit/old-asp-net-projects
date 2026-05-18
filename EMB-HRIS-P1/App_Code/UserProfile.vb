Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web
Imports System.Web.Profile
Imports System.Security.Cryptography
Imports System.IO

Public Class UserProfile
    Inherits System.Web.Profile.ProfileBase



    Private _AppID As String = "be72266b-842f-40c7-bb16-e941af573ee1"
    Public Property AppID() As String
        Get
            Return _AppID
        End Get
        Set(value As String)
            _AppID = value
        End Set
    End Property



    Public Overridable Property AccessLevel() As Integer
        Get
            Return DirectCast(Me.GetPropertyValue("AccessLevel"), Integer)
        End Get
        Set
            Me.SetPropertyValue("AccessLevel", Value)
        End Set
    End Property


    Public Overridable Function GetProfile(username As String) As UserProfile
        Return DirectCast(ProfileBase.Create(username), UserProfile)
    End Function


    Shared Function Encrypt(clearText As String) As String
        Dim EncryptionKey As String = "SHA-1"
        Dim clearBytes As Byte() = Encoding.Unicode.GetBytes(clearText)
        Using encryptor As Aes = Aes.Create()
            Dim pdb As New Rfc2898DeriveBytes(EncryptionKey, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, &H65, &H64, &H76, &H65, &H64, &H65, &H76})
            encryptor.Key = pdb.GetBytes(32)
            encryptor.IV = pdb.GetBytes(16)
            Using ms As New MemoryStream()
                Using cs As New CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write)
                    cs.Write(clearBytes, 0, clearBytes.Length)
                    cs.Close()
                End Using
                clearText = Convert.ToBase64String(ms.ToArray())
            End Using
        End Using
        Return clearText
    End Function


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString


    ' Create User

    Shared Sub InsertMembership(ApplictionId As String, UserId As String, Password As String, PasswordFormat As String, PasswordSalt As String, Email As String, LoweredEmail As String, CreatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO aspnet_Membership(ApplicationId, UserId, Password, PasswordFormat, PasswordSalt, Email, LoweredEmail, isApproved, IsLockedOut, LastLoginDate, LastPasswordChangedDate, LastLockoutDate, FailedPasswordAttemptCount, FailedPasswordAnswerAttemptCount, FailedPasswordAttemptWindowStart, FailedPasswordAnswerAttemptWindowStart, CreateDate) VALUES " &
                                                       "(@ApplicationId, @UserId, @Password, @PasswordFormat, @PasswordSalt, @Email, @LoweredEmail, 1, 0, getdate(), getdate(), getdate(), 0, 0, '1754-01-01 00:00:00.000', '1754-01-01 00:00:00.000', @CreateDate)"

        cmd.Parameters.AddWithValue("@ApplicationId", ApplictionId.ToString)
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@Password", Password.ToString)
        cmd.Parameters.AddWithValue("@PasswordFormat", PasswordFormat)
        cmd.Parameters.AddWithValue("@PasswordSalt", PasswordSalt.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@LoweredEmail", LoweredEmail.ToString)
        cmd.Parameters.AddWithValue("@CreateDate", CreatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Shared Sub InsertUsers(ApplictionId As String, UserId As String, UserName As String, LoweredUserName As String, AccessLevel As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO aspnet_Users(ApplicationId, UserId, UserName, LoweredUserName, AccessLevel, Present, LastActivityDate  ) VALUES ( @ApplicationId, @UserId, @UserName, @LoweredUserName, @AccessLevel, 1, getdate()  )"

        cmd.Parameters.AddWithValue("@ApplicationId", ApplictionId.ToString)
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@UserName", UserName.ToString)
        cmd.Parameters.AddWithValue("@LoweredUserName", LoweredUserName.ToString)
        cmd.Parameters.AddWithValue("@AccessLevel", AccessLevel)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub



    Shared Sub InsertUsersLedger(UserId As String, FullName As String, Email As String, Office As String, Appointment As String, Idno As String, DateHired As String, DateRegular As String, Position As String, ItemCode As String, SalaryGrade As Integer, ActualSalary As Decimal, RegionalOffice As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO UsersLedger(UserId, EmployeeNumber, FullName,  Email, Office, Appointment, Idno,  Position, ItemNo, SalaryGrade, ActualSalary, Present, DateHired, DateRegular, RegionalOffice ) VALUES ( @UserId, @EmployeeNumber, @FullName,  @Email, @Office, @Appointment, @Idno,  @Position, @ItemNo, @SalaryGrade, @ActualSalary, 1, @DateHired, @DateRegular, @RegionalOffice )"

        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@EmployeeNumber", Idno.ToString)
        cmd.Parameters.AddWithValue("@FullName", FullName.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Position", Position.ToString)
        cmd.Parameters.AddWithValue("@ItemNo", ItemCode.ToString)
        cmd.Parameters.AddWithValue("@SalaryGrade", SalaryGrade)
        cmd.Parameters.AddWithValue("@ActualSalary", ActualSalary)
        cmd.Parameters.AddWithValue("@Appointment", Appointment.ToString)
        cmd.Parameters.AddWithValue("@Idno", Idno.ToString)
        cmd.Parameters.AddWithValue("@DateHired", DateHired.ToString)
        cmd.Parameters.AddWithValue("@DateRegular", DateRegular.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", RegionalOffice.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub



    Shared Sub InsertUsersPhotoDefault(UserId As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO UserPhoto( UserID, PhotoName, PhotoPath, PhotoSize, DateUploaded, SetActive ) VALUES ( @UserID, @PhotoName, @PhotoPath, @PhotoSize, @DateUploaded, 1  )"

        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@PhotoName", "default1.png")
        cmd.Parameters.AddWithValue("@PhotoPath", "~/Personnel/userPhoto/default1.png")
        cmd.Parameters.AddWithValue("@PhotoSize", "46.2")
        cmd.Parameters.AddWithValue("@DateUploaded", Now)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    ' Edit 

    Shared Sub EditUsersLedger(UserId As String, Idno As String, Office As String, AccessLevel As Integer, RegionalOffice As String, Appointment As String, DateHired As String, DateRegular As String, Position As String, ItemNo As String, SalaryGrade As Integer, ActualSalary As Decimal, Present As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con

        Using con

            con.Open()

            cmd.CommandText = "UPDATE UsersLedger SET EmployeeNumber=@EmployeeNumber, Office=@Office, RegionalOffice=@RegionalOffice, Appointment=@Appointment, DateHired=@DateHired, DateRegular=@DateRegular, Position=@Position, ItemNo=@ItemNo, SalaryGrade=@SalaryGrade, ActualSalary=@ActualSalary, Present=@Present, UpdatedDate=getdate() WHERE  UserId=@UserId"

            cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
            cmd.Parameters.AddWithValue("@EmployeeNumber", Idno.ToString)
            cmd.Parameters.AddWithValue("@Office", Office.ToString)
            cmd.Parameters.AddWithValue("@RegionalOffice", RegionalOffice.ToString)
            cmd.Parameters.AddWithValue("@Appointment", Appointment.ToString)
            cmd.Parameters.AddWithValue("@DateHired", DateHired.ToString)
            cmd.Parameters.AddWithValue("@DateRegular", DateRegular.ToString)
            cmd.Parameters.AddWithValue("@Position", Position.ToString)
            cmd.Parameters.AddWithValue("@ItemNo", ItemNo.ToString)
            cmd.Parameters.AddWithValue("@SalaryGrade", SalaryGrade)
            cmd.Parameters.AddWithValue("@ActualSalary", ActualSalary)
            cmd.Parameters.AddWithValue("@Present", Present)

            cmd.ExecuteNonQuery()

            cmd.CommandText = "UPDATE aspnet_Users SET AccessLevel=@AccessLevel WHERE UserId=@ID "
            cmd.Parameters.AddWithValue("@ID", UserId.ToString)
            cmd.Parameters.AddWithValue("@AccessLevel", AccessLevel)

            cmd.ExecuteNonQuery()

            con.Close()

        End Using


    End Sub









    ' GET DETAILS FROM aspnet_Users

    Shared Function GetUserId(name As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UserId FROM aspnet_Users WHERE UserName=@Name"
        cmd.Parameters.AddWithValue("@Name", name.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function

    Shared Function GetPhoto(guid As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT PhotoPath FROM UserPhoto WHERE UserID=@UserID AND SetActive=1"
        cmd.Parameters.AddWithValue("@UserID", guid.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function



    Shared Function GetAccessLevel(Name As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccessLevel FROM aspnet_Users WHERE LoweredUserName=@LoweredUserName"
        cmd.Parameters.AddWithValue("@LoweredUserName", Name.ToString)
        Using con
            con.Open()
            Dim i As Integer = CType(cmd.ExecuteScalar, Integer)
            Return i
            con.Close()
        End Using

    End Function


    Shared Function GetAccessLevel1(UserId As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccessLevel FROM aspnet_Users WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        Using con
            con.Open()
            Dim i As Integer = CType(cmd.ExecuteScalar, Integer)
            Return i
            con.Close()
        End Using

    End Function

    Shared Function GetLock(name As String) As Boolean

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Lock FROM aspnet_Users WHERE UserName=@Name"
        cmd.Parameters.AddWithValue("@Name", name.ToString)

        Using con
            con.Open()
            Dim f As Boolean = CType(cmd.ExecuteScalar, Boolean)
            Return f
            con.Close()
        End Using

    End Function

    Shared Function ForViewing(name As String) As Boolean

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT forView FROM aspnet_Users WHERE UserName=@Name"
        cmd.Parameters.AddWithValue("@Name", name.ToString)

        Using con
            con.Open()
            Dim f As Boolean = CType(cmd.ExecuteScalar, Boolean)
            Return f
            con.Close()
        End Using

    End Function



    Shared Function GetFullName(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT FullName FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function



    Shared Function GetPosition(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Position FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function


    Shared Function GetCivilStatus(UserId As String) As DataTable


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM CivilStatus WHERE PDSguid=@PDSguid "
        cmd.Parameters.AddWithValue("@PDSguid", UserId.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function GetDateHired(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DateHired FROM UsersLedger WHERE UserId=@UserId   "
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function


    Shared Function GetIdNumber(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT EmployeeNumber FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function

    Shared Function GetContact(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Contact FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function


    Shared Function GetOffice(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  Office.Description FROM UsersLedger INNER JOIN Office ON UsersLedger.Office=Office.OfficeCode WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function


    Shared Function GetOfficeCode(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  Office.OfficeCode FROM UsersLedger INNER JOIN Office ON UsersLedger.Office=Office.OfficeCode WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function

    Shared Function GetResidentialAddress(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ResidentialAddress FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function

    Shared Function GetRegionalOffice(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RegionalOffice FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function


    Shared Function GetUserName(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UserName FROM aspnet_Users WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()
        End Using

    End Function


    ' USER LEDGER


    Private _userid As String
    Public Property UserId() As String
        Get
            Return _userid
        End Get
        Set(ByVal value As String)
            _userid = value
        End Set
    End Property
    Private _employeenumber As String
    Public Property EmployeeNumber() As String
        Get
            Return _employeenumber
        End Get
        Set(ByVal value As String)
            _employeenumber = value
        End Set
    End Property
    Private _fullname As String
    Public Property FullName() As String
        Get
            Return _fullname
        End Get
        Set(ByVal value As String)
            _fullname = value
        End Set
    End Property
    Private _contact As String
    Public Property Contact() As String
        Get
            Return _contact
        End Get
        Set(ByVal value As String)
            _contact = value
        End Set
    End Property
    Private _email As String
    Public Property Email() As String
        Get
            Return _email
        End Get
        Set(ByVal value As String)
            _email = value
        End Set
    End Property
    Private _residentialaddress As String
    Public Property ResidentialAddress() As String
        Get
            Return _residentialaddress
        End Get
        Set(ByVal value As String)
            _residentialaddress = value
        End Set
    End Property
    Private _permanentaddress As String
    Public Property PermanentAddress() As String
        Get
            Return _permanentaddress
        End Get
        Set(ByVal value As String)
            _permanentaddress = value
        End Set
    End Property
    Private _office As String
    Public Property Office() As String
        Get
            Return _office
        End Get
        Set(ByVal value As String)
            _office = value
        End Set
    End Property
    Private _appointment As String
    Public Property Appointment() As String
        Get
            Return _appointment
        End Get
        Set(ByVal value As String)
            _appointment = value
        End Set
    End Property
    Private _regionalOffice As String
    Public Property RegionalOffice() As String
        Get
            Return _regionalOffice
        End Get
        Set(ByVal value As String)
            _regionalOffice = value
        End Set
    End Property
    Private _position As String
    Public Property Position() As String
        Get
            Return _position
        End Get
        Set(ByVal value As String)
            _position = value
        End Set
    End Property
    Private _itemCode As String
    Public Property ItemCode() As String
        Get
            Return _itemCode
        End Get
        Set(ByVal value As String)
            _itemCode = value
        End Set
    End Property

    Private _salarygrade As Integer
    Public Property SalaryGrade() As Integer
        Get
            Return _salarygrade
        End Get
        Set(ByVal value As Integer)
            _salarygrade = value
        End Set
    End Property
    Private _about As String
    Public Property About() As String
        Get
            Return _about
        End Get
        Set(value As String)
            _about = value
        End Set
    End Property
    Private _officeCode As String
    Public Property OfficeCode() As String
        Get
            Return _officeCode
        End Get
        Set(value As String)
            _officeCode = value
        End Set
    End Property
    Private _datehired As String
    Public Property DateHired() As String
        Get
            Return _datehired
        End Get
        Set(value As String)
            _datehired = value
        End Set
    End Property
    Private _dateRegular As String
    Public Property DateRegular() As String
        Get
            Return _dateRegular
        End Get
        Set(ByVal value As String)
            _dateRegular = value
        End Set
    End Property
    Private _Present As Boolean
    Public Property Present() As Boolean
        Get
            Return _Present
        End Get
        Set(value As Boolean)
            _Present = value
        End Set
    End Property
    Private _CreatedDate As String
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(value As String)
            _CreatedDate = value
        End Set
    End Property
    Private _UpdatedDate As String
    Public Property UpdatedDate() As String
        Get
            Return _UpdatedDate
        End Get
        Set(value As String)
            _UpdatedDate = value
        End Set
    End Property

    Private _photopath As String
    Public Property PhotoPath As String
        Get
            Return _photopath
        End Get
        Set(value As String)
            _photopath = value
        End Set
    End Property
    Private _FilePath As String
    Public Property FilePath As String
        Get
            Return _FilePath
        End Get
        Set(value As String)
            _FilePath = value
        End Set
    End Property
    Private _FileName As String
    Public Property FileName As String
        Get
            Return _FileName
        End Get
        Set(value As String)
            _FileName = value
        End Set
    End Property
    Private _FileSize As String
    Public Property FileSize As String
        Get
            Return _FileSize
        End Get
        Set(value As String)
            _FileSize = value
        End Set
    End Property
    Private _Type As String
    Public Property Types As String
        Get
            Return _Type
        End Get
        Set(value As String)
            _Type = value
        End Set
    End Property

    Private _islockedOut As Boolean
    Public Property IsLockedOut As Boolean
        Get
            Return _islockedOut
        End Get
        Set(value As Boolean)
            _islockedOut = value
        End Set
    End Property
    Private _actualSalary As Decimal
    Public Property actualSalary() As Decimal
        Get
            Return _actualSalary
        End Get
        Set(ByVal value As Decimal)
            _actualSalary = value
        End Set
    End Property

    Private _DateofAppointment As String
    Public Property DateofAppointment() As String
        Get
            Return _DateofAppointment
        End Get
        Set(ByVal value As String)
            _DateofAppointment = value
        End Set
    End Property

    Private _DateofLastAppointment As String
    Public Property DateofLastAppointment() As String
        Get
            Return _DateofLastAppointment
        End Get
        Set(ByVal value As String)
            _DateofLastAppointment = value
        End Set
    End Property


    Shared Sub InsertUserLedger(UserId As String, EmployeeNumber As String, FullName As String, Contact As String, Email As String, ResidentialAddress As String, PermanentAddress As String, BirthDate As String, Age As Integer, CreatedDate As String, UpdatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@EmployeeNumber", EmployeeNumber.ToString)
        cmd.Parameters.AddWithValue("@FullName", FullName.ToString)
        cmd.Parameters.AddWithValue("@Contact", Contact.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@ResidentialAddress", ResidentialAddress.ToString)
        cmd.Parameters.AddWithValue("@PermanentAddress", PermanentAddress.ToString)
        cmd.Parameters.AddWithValue("@BirthDate", BirthDate.ToString)
        cmd.Parameters.AddWithValue("@Age", Age)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE UsersLedger SET EmployeeNumber=@EmployeeNumber, FullName=@FullName, Contact=@Contact, Email=@Email, ResidentialAddress=@ResidentialAddress, PermanentAddress=@PermanentAddress, BirthDate=@BirthDate, Age=@Age, UpdatedDate=@UpdatedDate WHERE UserId=@UserId"
            Else
                cmd.CommandText = "INSERT INTO UsersLedger(UserId, EmployeeNumber, FullName, Contact, Email, ResidentialAddress, PermanentAddress, BirthDate, Age,  CreatedDate)VALUES(@UserId, @EmployeeNumber, @FullName, @Contact, @Email, @ResidentialAddress, @PermanentAddress, @BirthDate, @Age, @CreatedDate)"

            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub




    Shared Sub InsertUserLedgerinProfile(UserId As String, EmployeeNumber As String, FullName As String, Contact As String, Email As String, Office As String, Appointment As String, Position As String, ItemNo As String, SalaryGrade As Integer, ActualSalary As Decimal, About As String, DateHired As String, DateofAppointment As String, DateofLastAppointment As String, Present As Boolean, CreatedDate As String, UpdatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@EmployeeNumber", EmployeeNumber.ToString)
        cmd.Parameters.AddWithValue("@FullName", FullName.ToString)
        cmd.Parameters.AddWithValue("@Contact", Contact.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Appointment", Appointment.ToString)
        cmd.Parameters.AddWithValue("@Position", Position.ToString)
        cmd.Parameters.AddWithValue("@SalaryGrade", SalaryGrade)
        cmd.Parameters.AddWithValue("@ActualSalary", ActualSalary)
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo.ToString)
        cmd.Parameters.AddWithValue("@About", About.ToString)
        cmd.Parameters.AddWithValue("@Present", Present)
        cmd.Parameters.AddWithValue("@DateHired", DateHired.ToString)
        cmd.Parameters.AddWithValue("@DateofAppointment", DateofAppointment.ToString)
        cmd.Parameters.AddWithValue("@DateofLastAppointment", DateofLastAppointment.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE UsersLedger SET EmployeeNumber=@EmployeeNumber, FullName=@FullName, Contact=@Contact, Email=@Email, Office=@Office, Appointment=@Appointment, Position=@Position, ItemNo=@ItemNo, SalaryGrade=@SalaryGrade, ActualSalary=@ActualSalary, About=@About, Present=@Present, DateHired=@DateHired, DateofAppointment=@DateofAppointment, DateofLastAppointment=@DateofLastAppointment  WHERE UserId=@UserId"
            Else
                cmd.CommandText = "INSERT INTO UsersLedger(UserId, EmployeeNumber, FullName, Contact, Email, Office, Appointment, Position, ItemNo, SalaryGrade, ActualSalary, About, Present, DateHired, DateofAppointment, DateofLastAppointment, CreatedDate)VALUES(@UserId, @EmployeeNumber, @FullName, @Contact, @Email, @Office, @Appointment, @Position, @ItemNo, @SalaryGrade, @ActualSalary, @About, @Present, @DateHired, @DateofAppointment, @DateofLastAppointment, @CreatedDate)"

            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    '' Retrieve UserLedger '' 

    Shared Function ReadUserLedger(userID As String) As UserProfile

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT *, Office.Description, UserPhoto.PhotoPath, aspnet_Membership.IsLockedOut FROM UsersLedger INNER JOIN Office ON Office.OfficeCode=UsersLedger.Office LEFT JOIN UserPhoto ON UsersLedger.UserID=UserPhoto.UserID LEFT JOIN aspnet_Membership ON UsersLedger.UserId=aspnet_Membership.UserId WHERE UsersLedger.UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserID", userID.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim d As New UserProfile
            While reader.Read

                d.UserId = reader("UserId").ToString
                d.EmployeeNumber = reader("EmployeeNumber").ToString
                d.FullName = reader("FullName").ToString
                d.Contact = reader("Contact").ToString
                d.Email = reader("Email").ToString
                d.ResidentialAddress = reader("ResidentialAddress").ToString
                d.PermanentAddress = reader("PermanentAddress").ToString
                d.Office = reader("Description").ToString
                d.Appointment = reader("Appointment").ToString
                d.Position = reader("Position").ToString
                d.ItemCode = reader("ItemNo").ToString
                d.RegionalOffice = reader("RegionalOffice").ToString
                d.SalaryGrade = CType(reader("SalaryGrade"), Integer)
                d.actualSalary = reader("ActualSalary")
                d.About = reader("About").ToString
                d.OfficeCode = reader("Office").ToString
                d.DateHired = reader("DateHired").ToString
                d.DateRegular = reader("DateRegular").ToString
                d.DateofAppointment = reader("DateofAppointment").ToString
                d.DateofLastAppointment = reader("DateofLastAppointment").ToString
                d.Present = reader("Present")
                d.CreatedDate = reader("CreatedDate").ToString
                d.UpdatedDate = reader("UpdatedDate").ToString
                d.PhotoPath = reader("PhotoPath").ToString

                d.IsLockedOut = reader("IsLockedOut").ToString

            End While
            Return d
            con.Close()

        End Using



    End Function


    ' Admin Access

    Shared Function ReadUsers(search As String, office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT aspnet_Users.UserName, aspnet_Users.AccessLevel, aspnet_Users.Lock, UsersLedger.*,  UserPhoto.PhotoPath  FROM aspnet_Users INNER JOIN UsersLedger ON aspnet_Users.UserId=UsersLedger.UserId LEFT JOIN UserPhoto ON aspnet_Users.UserId=UserPhoto.UserID  WHERE UserName LIKE '%' + @s + '%' AND RegionalOffice=@Office   ORDER BY UserName"
        cmd.Parameters.AddWithValue("@s", search.ToString)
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


    ' Module Access

    Shared Function ViewModuleAccess(guid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT *  FROM aspnet_ModuleAccess  WHERE UserId=@UserId ORDER BY aspnet_ModuleAccess.Application"
        cmd.Parameters.AddWithValue("@UserId", guid.ToString)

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



    Shared Function OneModuleViolation(userId As String, Apps As String) As Boolean

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM aspnet_ModuleAccess WHERE UserId=@UserId AND Application=@Apps"
        cmd.Parameters.AddWithValue("@UserId", userId.ToString)
        cmd.Parameters.AddWithValue("@Apps", Apps.ToString)

        Using con
            con.Open()
            cmd.ExecuteScalar()
            Return True
            con.Close()
        End Using

    End Function


    Shared Sub InsertNewAccess(UserId As String, Apps As String, Modules As Integer, AccessLevel As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO aspnet_ModuleAccess(UserId, Application, Modules, AccessLevel) VALUES (@UserId, @Application, @Modules, @AccessLevel)"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@Apps", Apps.ToString)
        cmd.Parameters.AddWithValue("@Modules", Modules)
        cmd.Parameters.AddWithValue("@AccessLevel", AccessLevel)

        Using con
            con.Open()
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub

    Shared Sub DeleteModuleAccess(id As Integer)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM aspnet_ModuleAccess WHERE id=@id"
        cmd.Parameters.AddWithValue("@UserId", id)
        Using con
            con.Open()
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub

    Shared Function ReadAllModulesDropdown() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DISTINCT Application  FROM aspnet_Modules"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using
    End Function

    Shared Function ReadAllAccessDropdown(roles As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Role, AccessLevel FROM aspnet_Modules WHERE Application=@Roles ORDER BY AccessLevel ASC"
        cmd.Parameters.AddWithValue("@Roles", roles.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using
    End Function

    Shared Function GetRoleDescription(role As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT Description FROM aspnet_Modules WHERE Role=@Role"
        cmd.Parameters.AddWithValue("@Role", role.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()

        End Using

    End Function

    Shared Sub AddUserAccess(UserId As String, Application As String, AccessLevel As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM aspnet_ModuleAccess WHERE Application=@Application AND UserID=@UserId"
        cmd.Parameters.AddWithValue("@Application", Application.ToString)
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@AccessLevel", AccessLevel.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE aspnet_ModuleAccess SET AccessLevel=@AccessLevel WHERE Application=@Application  AND UserID=@UserId"
            Else
                cmd.CommandText = "INSERT INTO aspnet_ModuleAccess(UserId, Application, Modules, AccessLevel) VALUES (@UserId, @Application, 1, @AccessLevel)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub



    Sub SaveMiscPhoto(p As UserProfile)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM UserMiscPhoto WHERE UserID=@UserID AND Type=@Type"
        cmd.Parameters.AddWithValue("@UserID", p.UserId.ToString)
        cmd.Parameters.AddWithValue("@FilePath", p.FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", p.FileSize.ToString)
        cmd.Parameters.AddWithValue("@FileName", p.FileName.ToString)
        cmd.Parameters.AddWithValue("@Type", p.Types.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", p.CreatedDate.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE UserMiscPhoto SET FilePath=@FilePath, FileSize=@FileSize, FileName=@FileName, Type=@Type, DateUploaded=@DateUploaded WHERE UserID=@UserID"
            Else
                cmd.CommandText = "INSERT INTO UserMiscPhoto(UserID, FilePath, FileSize, FileName, Type, DateUploaded) VALUES (@UserID, @FilePath, @FileSize, @FileName, @Type, @DateUploaded) "
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function ReadPhoto(userId As String, types As String) As UserProfile

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select * FROM UserMiscPhoto WHERE UserID=@UserID And Type=@Type"

        cmd.Parameters.AddWithValue("@UserID", userId.ToString)
        cmd.Parameters.AddWithValue("@Type", types.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New UserProfile
            While reader.Read

                p.FileName = reader("FileName").ToString
                p.FilePath = reader("FilePath").ToString
                p.FileSize = reader("FileSize").ToString
                p.Types = reader("Type").ToString

            End While
            Return p
            con.Close()
        End Using

    End Function


    Shared Function GetEmail(guid As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Email FROM UsersLedger WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", guid.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()

        End Using

    End Function


    Shared Sub UserSwitchLock(UserId As String, Locks As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE aspnet_Membership SET IsLockedOut=@IsLockedOut WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@IsLockedOut", Locks)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub AutoResetPassword(UserId As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE aspnet_Membership SET Password='1234567' WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub





End Class



Public Class ProfilePicture

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString


    Private _UserID As String
    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property
    Private _PhotoName As String
    Public Property PhotoName() As String
        Get
            Return _PhotoName
        End Get
        Set(ByVal value As String)
            _PhotoName = value
        End Set
    End Property
    Private _PhotoPath As String
    Public Property PhotoPath() As String
        Get
            Return _PhotoPath
        End Get
        Set(ByVal value As String)
            _PhotoPath = value
        End Set
    End Property
    Private _PhotoSize As String
    Public Property PhotoSize() As String
        Get
            Return _PhotoSize
        End Get
        Set(ByVal value As String)
            _PhotoSize = value
        End Set
    End Property
    Private _DateUploaded As String
    Public Property DateUploaded() As String
        Get
            Return _DateUploaded
        End Get
        Set(ByVal value As String)
            _DateUploaded = value
        End Set
    End Property
    Private _SetActive As Boolean
    Public Property SetActive() As Boolean
        Get
            Return _SetActive

        End Get
        Set(ByVal value As Boolean)
            _SetActive = value
        End Set
    End Property




    Sub Upload(up As ProfilePicture)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM User"
        cmd.Parameters.AddWithValue("@UserId", up.UserID.ToString)
        cmd.Parameters.AddWithValue("@PhotoName", up.PhotoName.ToString)
        cmd.Parameters.AddWithValue("@PhotoPath", up.PhotoPath.ToString)
        cmd.Parameters.AddWithValue("@PhotoSize", up.PhotoSize.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", Now)
        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "INSERT INTO UserPhoto( UserID, PhotoName, PhotoPath, PhotoSize, DateUploaded ) VALUES ( @UserID, @PhotoName, @PhotoPath, @PhotoSize, @DateUploaded  )"

            Else
                cmd.CommandText = "INSERT INTO UserPhoto( UserID, PhotoName, PhotoPath, PhotoSize, DateUploaded ) VALUES ( @UserID, @PhotoName, @PhotoPath, @PhotoSize, @DateUploaded  )"

            End If


            con.Close()
        End Using
    End Sub


End Class


Public Class PointSystem


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString


    ' Education - 2pts
    ' Eligibility - 15pts
    ' WorkExperience - 5pts
    ' Trainings - 5ps
    ' Voluntary - 2pts
    ' Skills - 1pt


    Shared Function PointEducation(Guid As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Count(*) As education FROm EducationalBackground INNER JOIN PersonalDataSheet ON EducationalBackground.PDSguid=PersonalDataSheet.Guid WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", Guid.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function

    Shared Function PointEligibility(Guid As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Count(*) As eligibility FROm Eligibility INNER JOIN PersonalDataSheet ON Eligibility.PDSguid=PersonalDataSheet.Guid WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", Guid.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function

    Shared Function PointWorkExperience(Guid As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUnt(*) As work FROM WorkExperience INNER JOIN PersonalDataSheet ON WorkExperience.PDSguid=PersonalDataSheet.Guid WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", Guid.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function

    Shared Function PointVoluntaries(Guid As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Count(*) As voluntary From Voluntaries INNER JOIN PersonalDataSheet ON Voluntaries.PDSguid=PersonalDataSheet.Guid WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", Guid.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function

    Shared Function PointTrainings(Guid As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  Count(*) As training FROm Trainings INNER JOIN PersonalDataSheet ON Trainings.PDSguid=PersonalDataSheet.Guid WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", Guid.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function

    Shared Function PointOthers(Guid As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Count(*) As skills From OtherSkills INNER JOIN PersonalDataSheet ON OtherSkills.PDSguid=PersonalDataSheet.Guid WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", Guid.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function


    Shared Function GetPoints(UseId As String) As Integer

        Dim pe As Integer = PointEducation(UseId.ToString) * 2
        Dim peg As Integer = PointEligibility(UseId.ToString) * 15
        Dim pw As Integer = PointWorkExperience(UseId.ToString) * 5
        Dim pv As Integer = PointVoluntaries(UseId.ToString) * 5
        Dim pt As Integer = PointTrainings(UseId.ToString) * 2
        Dim po As Integer = PointOthers(UseId.ToString) * 1

        Dim getAll As Integer = pe + peg + pw + pv + pt + po

        Return getAll

    End Function













End Class



Public Class ResetPassword

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ConString").ConnectionString

    Private _UserId As String
    Public Property UserId() As String
        Get
            Return _UserId
        End Get
        Set(ByVal value As String)
            _UserId = value
        End Set
    End Property

    Private _DateGenerated As String
    Public Property DateGenerated() As String
        Get
            Return _DateGenerated
        End Get
        Set(ByVal value As String)
            _DateGenerated = value
        End Set
    End Property



    '' RESET Passwords '' 

    Shared Function RetrieveResetID(otp As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UserId FROM aspnet_OTPResetPassword WHERE Otp=@Otp AND active=1"
        cmd.Parameters.AddWithValue("@Otp", otp.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()

        End Using

    End Function

    Shared Sub ResetPassword(UserId As String, password As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        Using con
            con.Open()
            cmd.CommandText = "UPDATE aspnet_Membership SET Password=@Password  WHERE UserId=@UserId"


            cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
            cmd.Parameters.AddWithValue("@Password", password.ToString)
            cmd.ExecuteNonQuery()



            cmd.CommandText = "UPDATE aspnet_OTPResetPassword SET active=0 WHERE UserId=@x"
            cmd.Parameters.AddWithValue("@x", UserId.ToString)

            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub











End Class



