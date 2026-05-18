Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.IO

Public Class PDS




    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    ' Main Table Personal Data Sheet

    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property

    Private _UserId As String
    Public Property UserId() As String
        Get
            Return _UserId
        End Get
        Set(ByVal value As String)
            _UserId = value
        End Set
    End Property

    Private _Surname As String
    Public Property Surname() As String
        Get
            Return _Surname
        End Get
        Set(ByVal value As String)
            _Surname = value
        End Set
    End Property

    Private _Firstname As String
    Public Property Firstname() As String
        Get
            Return _Firstname
        End Get
        Set(ByVal value As String)
            _Firstname = value
        End Set
    End Property

    Private _Middlename As String
    Public Property Middlename() As String
        Get
            Return _Middlename
        End Get
        Set(ByVal value As String)
            _Middlename = value
        End Set
    End Property


    Private _Title As String
    Public Property Title() As String
        Get
            Return _Title
        End Get
        Set(ByVal value As String)
            _Title = value
        End Set
    End Property

    Private _Extension As String
    Public Property Extension() As String
        Get
            Return _Extension
        End Get
        Set(ByVal value As String)
            _Extension = value
        End Set
    End Property

    Private _Birthdate As String
    Public Property Birthdate() As String
        Get
            Return _Birthdate
        End Get
        Set(ByVal value As String)
            _Birthdate = value
        End Set
    End Property

    Private _PlaceofBirth As String
    Public Property PlaceofBirth() As String
        Get
            Return _PlaceofBirth
        End Get
        Set(ByVal value As String)
            _PlaceofBirth = value
        End Set
    End Property

    Private _Religion As String
    Public Property Religion() As String
        Get
            Return _Religion
        End Get
        Set(ByVal value As String)
            _Religion = value
        End Set
    End Property

    Private _Political As String
    Public Property Political() As String
        Get
            Return _Political
        End Get
        Set(ByVal value As String)
            _Political = value
        End Set
    End Property

    Private _Height As Decimal
    Public Property Height() As Decimal
        Get
            Return _Height
        End Get
        Set(ByVal value As Decimal)
            _Height = value
        End Set
    End Property

    Private _Weight As Decimal
    Public Property Weight() As Decimal
        Get
            Return _Weight
        End Get
        Set(ByVal value As Decimal)
            _Weight = value
        End Set
    End Property

    Private _BloodType As String
    Public Property BloodType() As String
        Get
            Return _BloodType
        End Get
        Set(ByVal value As String)
            _BloodType = value
        End Set
    End Property

    Private _GSISNo As String
    Public Property GSISNo() As String
        Get
            Return _GSISNo
        End Get
        Set(ByVal value As String)
            _GSISNo = value
        End Set
    End Property

    Private _PagIBIGNo As String
    Public Property PagIBIGNo() As String
        Get
            Return _PagIBIGNo
        End Get
        Set(ByVal value As String)
            _PagIBIGNo = value
        End Set
    End Property

    Private _PhilHealthNo As String
    Public Property PhilHealthNo() As String
        Get
            Return _PhilHealthNo
        End Get
        Set(ByVal value As String)
            _PhilHealthNo = value
        End Set
    End Property

    Private _SSSNo As String
    Public Property SSSNo() As String
        Get
            Return _SSSNo
        End Get
        Set(ByVal value As String)
            _SSSNo = value
        End Set
    End Property

    Private _TinNo As String
    Public Property TinNo() As String
        Get
            Return _TinNo
        End Get
        Set(ByVal value As String)
            _TinNo = value
        End Set
    End Property

    Private _AgencyEmployeeNo As String
    Public Property AgencyEmployeeNo() As String
        Get
            Return _AgencyEmployeeNo
        End Get
        Set(ByVal value As String)
            _AgencyEmployeeNo = value
        End Set
    End Property

    Private _ShirtSize As String
    Public Property ShirtSize() As String
        Get
            Return _ShirtSize
        End Get
        Set(ByVal value As String)
            _ShirtSize = value
        End Set
    End Property

    Private _ShoeSize As String
    Public Property ShoeSize() As String
        Get
            Return _ShoeSize
        End Get
        Set(ByVal value As String)
            _ShoeSize = value
        End Set
    End Property


    Private _Colors As String
    Public Property Colors() As String
        Get
            Return _Colors
        End Get
        Set(ByVal value As String)
            _Colors = value
        End Set
    End Property


    Private _VisibleID As Boolean
    Public Property VisibleID() As Boolean
        Get
            Return _VisibleID
        End Get
        Set(ByVal value As Boolean)
            _VisibleID = value
        End Set
    End Property

    Private _VisibleCharacter As Boolean
    Public Property VisibleCharacter() As Boolean
        Get
            Return _VisibleCharacter
        End Get
        Set(ByVal value As Boolean)
            _VisibleCharacter = value
        End Set
    End Property

    Private _CreatedDate As String
    Public Property CreatedDate As String
        Get
            Return _CreatedDate
        End Get
        Set(value As String)
            _CreatedDate = value
        End Set
    End Property


    ' Citizanship

    Private _Filipino As Boolean
    Public Property Filipino As Boolean
        Get
            Return _Filipino
        End Get
        Set(value As Boolean)
            _Filipino = value
        End Set
    End Property

    Private _DualCitizenShip As Boolean
    Public Property DualCitizenShip As Boolean
        Get
            Return _DualCitizenShip
        End Get
        Set(value As Boolean)
            _DualCitizenShip = value
        End Set
    End Property

    Private _byBirth As Boolean
    Public Property byBirth As Boolean
        Get
            Return _byBirth
        End Get
        Set(value As Boolean)
            _byBirth = value
        End Set
    End Property

    Private _byNaturalization As Boolean
    Public Property byNaturalization As Boolean
        Get
            Return _byNaturalization
        End Get
        Set(value As Boolean)
            _byNaturalization = value
        End Set
    End Property

    Private _IndicateCountry As String
    Public Property IndicateCountry As String
        Get
            Return _IndicateCountry
        End Get
        Set(value As String)
            _IndicateCountry = value
        End Set
    End Property


    ' Gender

    Private _Male As Boolean
    Public Property Male As Boolean
        Get
            Return _Male
        End Get
        Set(value As Boolean)
            _Male = value
        End Set
    End Property

    Private _Female As Boolean
    Public Property Female As Boolean
        Get
            Return _Female
        End Get
        Set(value As Boolean)
            _Female = value
        End Set
    End Property


    ' Civil Status 

    Private _Single As Boolean
    Public Property Singles As Boolean
        Get
            Return _Single
        End Get
        Set(value As Boolean)
            _Single = value
        End Set
    End Property

    Private _Married As Boolean
    Public Property Married As Boolean
        Get
            Return _Married
        End Get
        Set(value As Boolean)
            _Married = value
        End Set
    End Property

    Private _Widowed As Boolean
    Public Property Widowed As Boolean
        Get
            Return _Widowed
        End Get
        Set(value As Boolean)
            _Widowed = value
        End Set
    End Property

    Private _Separated As Boolean
    Public Property Separated As Boolean
        Get
            Return _Separated
        End Get
        Set(value As Boolean)
            _Separated = value
        End Set
    End Property

    Private _Others As Boolean
    Public Property Others As Boolean
        Get
            Return _Others
        End Get
        Set(value As Boolean)
            _Others = value
        End Set
    End Property


    Private _OthersRemark As String
    Public Property OthersRemark As String
        Get
            Return _OthersRemark
        End Get
        Set(value As String)
            _OthersRemark = value
        End Set
    End Property

    ' Adresses

    Private _LotNo As String
    Public Property LotNo As String
        Get
            Return _LotNo
        End Get
        Set(value As String)
            _LotNo = value
        End Set
    End Property

    Private _Street As String
    Public Property Street As String
        Get
            Return _Street
        End Get
        Set(value As String)
            _Street = value
        End Set
    End Property

    Private _Subdivision As String
    Public Property Subdivision As String
        Get
            Return _Subdivision
        End Get
        Set(value As String)
            _Subdivision = value
        End Set
    End Property

    Private _Barangay As String
    Public Property Barangay As String
        Get
            Return _Barangay
        End Get
        Set(value As String)
            _Barangay = value
        End Set
    End Property

    Private _City As String
    Public Property City As String
        Get
            Return _City
        End Get
        Set(value As String)
            _City = value
        End Set
    End Property

    Private _Province As String
    Public Property Province As String
        Get
            Return _Province
        End Get
        Set(value As String)
            _Province = value
        End Set
    End Property

    Private _ZipCode As String
    Public Property ZipCode As String
        Get
            Return _ZipCode
        End Get
        Set(value As String)
            _ZipCode = value
        End Set
    End Property


    Private _Latitude As Decimal
    Public Property Latitude() As Decimal
        Get
            Return _Latitude
        End Get
        Set(ByVal value As Decimal)
            _Latitude = value
        End Set
    End Property

    Private _Longitude As Decimal
    Public Property Longitude() As Decimal
        Get
            Return _Longitude
        End Get
        Set(ByVal value As Decimal)
            _Longitude = value
        End Set
    End Property

    Private _Ethnicity As String
    Public Property Ethnicity() As String
        Get
            Return _Ethnicity
        End Get
        Set(ByVal value As String)
            _Ethnicity = value
        End Set
    End Property



    ' Contacts

    Private _MobileNo As String
    Public Property MobileNo As String
        Get
            Return _MobileNo
        End Get
        Set(value As String)
            _MobileNo = value
        End Set
    End Property

    Private _Telephone As String
    Public Property Telephone As String
        Get
            Return _Telephone
        End Get
        Set(value As String)
            _Telephone = value
        End Set
    End Property

    Private _Email As String
    Public Property Email As String
        Get
            Return _Email
        End Get
        Set(value As String)
            _Email = value
        End Set
    End Property

    Private _IDno As String
    Public Property IDno As String
        Get
            Return _IDno
        End Get
        Set(value As String)
            _IDno = value
        End Set
    End Property

    Private _GovID As String
    Public Property GovID As String
        Get
            Return _GovID
        End Get
        Set(value As String)
            _GovID = value
        End Set
    End Property

    ''' Insert Basic Info '''



    Shared Sub InsertPDSGuid(ReadGuid As String, NewGuid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM PersonalDataSheet WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", ReadGuid.ToString)
        cmd.Parameters.AddWithValue("@NewGuid", NewGuid.ToString)
        cmd.Parameters.AddWithValue("@UserIds", ReadGuid.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                ' No Command 
            Else
                cmd.CommandText = "INSERT INTO PersonalDataSheet(Guid, UserId) VALUES(@NewGuid, @UserIds)"

            End If
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub


    Shared Function ReadPDSGuid(UserId As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Guid FROM PersonalDataSheet WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()
        End Using


    End Function



    Sub InsertBasicInfo(p As PDS)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE PersonalDataSheet SET Surname=@Surname, Firstname=@Firstname, Middlename=@Middlename, Title=@Title, Extension=@Extension, Birthdate=@Birthdate, PlaceofBirth=@PlaceofBirth, Religion=@Religion, Political=@Political, Height=@Height, Weight=@Weight, BloodType=@BloodType, GSISNo=@GSISNo, PagIBIGNo=@PagIBIGNo, PhilHealthNo=@PhilHealthNo, SSSNo=@SSSNo, TinNo=@TinNo, AgencyEmployeeNo=@AgencyEmployeeNo, ShirtSize=@ShirtSize, ShoeSize=@ShoeSize, Color=@Color, Ethnicity=@Ethnicity, VisibleID=0, VisibleCharacter=0, CreatedDate=@CreatedDate WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", p.Guid.ToString)
        cmd.Parameters.AddWithValue("@Surname", p.Surname.ToString)
        cmd.Parameters.AddWithValue("@Firstname", p.Firstname.ToString)
        cmd.Parameters.AddWithValue("@Middlename", p.Middlename.ToString)
        cmd.Parameters.AddWithValue("@Title", p.Title.ToString)
        cmd.Parameters.AddWithValue("@Extension", p.Extension.ToString)

        If String.IsNullOrEmpty(Trim(p.Birthdate)) Then
            cmd.Parameters.AddWithValue("@Birthdate", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@Birthdate", p.Birthdate.ToString)
        End If

        cmd.Parameters.AddWithValue("@PlaceofBirth", p.PlaceofBirth.ToString)
        cmd.Parameters.AddWithValue("@Religion", p.Religion.ToString)
        cmd.Parameters.AddWithValue("@Political", p.Political.ToString)
        cmd.Parameters.AddWithValue("@Height", p.Height)
        cmd.Parameters.AddWithValue("@Weight", p.Weight)
        cmd.Parameters.AddWithValue("@BloodType", p.BloodType.ToString)
        cmd.Parameters.AddWithValue("@GSISNo", p.GSISNo.ToString)
        cmd.Parameters.AddWithValue("@PagIBIGNo", p.PagIBIGNo.ToString)
        cmd.Parameters.AddWithValue("@PhilHealthNo", p.PhilHealthNo.ToString)
        cmd.Parameters.AddWithValue("@SSSNo", p.SSSNo.ToString)
        cmd.Parameters.AddWithValue("@TinNo", p.TinNo.ToString)
        cmd.Parameters.AddWithValue("@AgencyEmployeeNo", p.AgencyEmployeeNo.ToString)
        cmd.Parameters.AddWithValue("@ShirtSize", p.ShirtSize.ToString)
        cmd.Parameters.AddWithValue("@ShoeSize", p.ShoeSize.ToString)
        cmd.Parameters.AddWithValue("@Color", p.Colors.ToString)

        ' Dec 8, 2017
        cmd.Parameters.AddWithValue("@Ethnicity", p.Ethnicity.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", p.CreatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub






    ' Insert Residential Address

    Shared Sub InsertResidentialAddress(PDSguid As String, LotNo As String, Street As String, Subdivision As String, Barangay As String, City As String, Province As String, ZipCode As String, Latitude As Decimal, Longitude As Decimal, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM ResidentialAddress WHERE PDSguid=@PDSguid"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@LotNo", LotNo.ToString)
        cmd.Parameters.AddWithValue("@Street", Street.ToString)
        cmd.Parameters.AddWithValue("@Subdivision", Subdivision.ToString)
        cmd.Parameters.AddWithValue("@Barangay", Barangay.ToString)
        cmd.Parameters.AddWithValue("@City", City.ToString)
        cmd.Parameters.AddWithValue("@Province", Province.ToString)
        cmd.Parameters.AddWithValue("@ZipCode", ZipCode.ToString)
        cmd.Parameters.AddWithValue("@Latitude", Latitude.ToString)
        cmd.Parameters.AddWithValue("@Longitude", Longitude.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE ResidentialAddress SET LotNo=@LotNo, Street=@Street, Subdivision=@Subdivision, Barangay=@Barangay, City=@City, Province=@Province, ZipCode=@ZipCode, Latitude=@Latitude, Longitude=@Longitude, Visible=0, DateAdded=@DateAdded WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO ResidentialAddress(PDSguid, LotNo, Street, Subdivision, Barangay, City, Province, ZipCode, Latitude, Longitude,  Visible, DateAdded) VALUES(@PDSguid, @LotNo, @Street, @Subdivision, @Barangay, @City, @Province, @ZipCode, @Latitude, @Longitude, 0, @DateAdded)"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub

    ' Insert Permanent Address

    Shared Sub InsertPermanentAddress(PDSguid As String, LotNo As String, Street As String, Subdivision As String, Barangay As String, City As String, Province As String, ZipCode As String, Latitude As Decimal, Longitude As Decimal, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM PermanentAddress WHERE PDSguid=@PDSguid"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@LotNo", LotNo.ToString)
        cmd.Parameters.AddWithValue("@Street", Street.ToString)
        cmd.Parameters.AddWithValue("@Subdivision", Subdivision.ToString)
        cmd.Parameters.AddWithValue("@Barangay", Barangay.ToString)
        cmd.Parameters.AddWithValue("@City", City.ToString)
        cmd.Parameters.AddWithValue("@Province", Province.ToString)
        cmd.Parameters.AddWithValue("@ZipCode", ZipCode.ToString)
        cmd.Parameters.AddWithValue("@Latitude", Latitude.ToString)
        cmd.Parameters.AddWithValue("@Longitude", Longitude.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE PermanentAddress SET LotNo=@LotNo, Street=@Street, Subdivision=@Subdivision, Barangay=@Barangay, City=@City, Province=@Province, ZipCode=@ZipCode, Latitude=@Latitude, Longitude=@Longitude, Visible=0, DateAdded=@DateAdded WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO PermanentAddress(PDSguid, LotNo, Street, Subdivision, Barangay, City, Province, ZipCode, Latitude, Longitude, Visible, DateAdded) VALUES(@PDSguid, @LotNo, @Street, @Subdivision, @Barangay, @City, @Province, @ZipCode, @Latitude, @Longitude, 0, @DateAdded)"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub

    ' Insert Mobile

    Shared Sub InsertMobileNo(PDSguid As String, MobileNo As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM MobileNo WHERE PDSguid=@PDSguid"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)

        If String.IsNullOrEmpty(MobileNo) Then
            cmd.Parameters.AddWithValue("@MobileNo", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@MobileNo", MobileNo.ToString)

        End If
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE MobileNo SET MobileNo=@MobileNo, isActive=1, Visible=0, DateAdded=@DateAdded WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO MobileNo(PDSguid, MobileNo, isActive, Visible, DateAdded  ) VALUES( @PDSguid, @MobileNo, 1, 0, @DateAdded )"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using

    End Sub

    ' Insert Email 

    Shared Sub InsertEmail(PDSguid As String, Email As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Email WHERE PDSguid=@PDSguid"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)

        If String.IsNullOrEmpty(Email) Then
            cmd.Parameters.AddWithValue("@Email", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@Email", Email.ToString)
        End If


        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Email SET Email=@Email, isActive=1, Visible=0, DateAdded=@DateAdded WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO Email(PDSguid, Email, isActive, Visible, DateAdded  ) VALUES( @PDSguid, @Email, 1, 0, @DateAdded )"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using

    End Sub

    ' Insert Phone 

    Shared Sub InsertPhoneNo(PDSguid As String, Telephone As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM PhoneNo WHERE PDSguid=@PDSguid"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Telephone", Telephone.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE PhoneNo SET Telephone=@Telephone, isActive=1, Visible=0, DateAdded=@DateAdded WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO PhoneNo(PDSguid, Telephone, isActive, Visible, DateAdded  ) VALUES( @PDSguid, @Telephone, 1, 0, @DateAdded )"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using

    End Sub

    ' Insert Citizenship

    Shared Sub CheckCitizenship(PDSguid As String, Filipino As Boolean, DualCitizenShip As Boolean, byBirth As Boolean, byNaturalization As Boolean, IndicateCountry As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Citizenship WHERE PDSguid=@PDSguid"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Filipino", Filipino)
        cmd.Parameters.AddWithValue("@DualCitizenShip", DualCitizenShip)
        cmd.Parameters.AddWithValue("@byBirth", byBirth)
        cmd.Parameters.AddWithValue("@byNaturalization", byNaturalization)
        cmd.Parameters.AddWithValue("@IndicateCountry", IndicateCountry.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Citizenship SET Filipino=@Filipino, DualCitizenShip=@DualCitizenShip, byBirth=@byBirth, byNaturalization=@byNaturalization, IndicateCountry=@IndicateCountry WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO Citizenship(PDSguid, Filipino, DualCitizenShip, byBirth, byNaturalization, IndicateCountry  ) VALUES(@PDSguid, @Filipino, @DualCitizenShip, @byBirth, @byNaturalization, @IndicateCountry )"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub

    ' Insert Civil Status

    Shared Sub CheckCivilStatus(PDSguid As String, Singles As Boolean, Married As Boolean, Widowed As Boolean, Separated As Boolean, Others As Boolean, OthersRemark As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM CivilStatus WHERE PDSguid=@PDSguid"


        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Single", Singles)
        cmd.Parameters.AddWithValue("@Married", Married)
        cmd.Parameters.AddWithValue("@Widowed", Widowed)
        cmd.Parameters.AddWithValue("@Separated", Separated)
        cmd.Parameters.AddWithValue("@Others", Others)
        cmd.Parameters.AddWithValue("@OthersRemark", OthersRemark.ToString)
        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE CivilStatus SET Single=@Single, Married=@Married, Widowed=@Widowed, Separated=@Separated, Others=@Others, OthersRemark=@OthersRemark WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO CivilStatus(PDSguid, Single, Married, Widowed, Separated, Others, OthersRemark  ) VALUES(@PDSguid, @Single, @Married, @Widowed, @Separated, @Others, @OthersRemark )"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub

    ' Insert Gender

    Shared Sub CheckGender(PDSguid As String, Male As Boolean, Female As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Gender WHERE PDSguid=@PDSguid"


        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Male", Male)
        cmd.Parameters.AddWithValue("@Female", Female)


        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Gender SET  Male=@Male, Female=@Female WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO Gender(PDSguid, Male, Female ) VALUES(@PDSguid, @Male, @Female )"
            End If
            cmd.ExecuteScalar()
            con.Close()
        End Using


    End Sub




    ''' Retrieve Basic Information '''

    Shared Function GetPersonalDataSheet(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM PersonalDataSheet WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.Guid = reader("Guid").ToString
                p.UserId = reader("UserId").ToString
                p.Surname = reader("Surname").ToString
                p.Firstname = reader("Firstname").ToString
                p.Middlename = reader("Middlename").ToString
                p.Title = reader("Title").ToString
                p.Extension = reader("Extension").ToString
                p.Birthdate = reader("Birthdate").ToString
                p.PlaceofBirth = reader("PlaceofBirth").ToString
                p.Religion = reader("Religion").ToString
                p.Political = reader("Political").ToString
                p.Height = reader("Height").ToString
                p.Weight = reader("Weight").ToString
                p.BloodType = reader("BloodType").ToString
                p.GSISNo = reader("GSISNo").ToString
                p.PagIBIGNo = reader("PagIBIGNo").ToString
                p.PhilHealthNo = reader("PhilHealthNo").ToString
                p.SSSNo = reader("SSSNo").ToString
                p.TinNo = reader("TinNo").ToString
                p.AgencyEmployeeNo = reader("AgencyEmployeeNo").ToString
                p.ShirtSize = reader("ShirtSize").ToString
                p.ShoeSize = reader("ShoeSize").ToString
                p.Colors = reader("Color").ToString
                ' Dec 8, 2017
                p.Ethnicity = reader("Ethnicity").ToString
                p.VisibleID = reader("VisibleID").ToString
                p.VisibleCharacter = reader("VisibleCharacter").ToString
                p.CreatedDate = reader("CreatedDate").ToString

            End While
            Return p
            con.Close()

        End Using

    End Function

    Shared Function GetCitizenship(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Citizenship WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                ' p.PDSguid = reader("PDSguid").ToString
                p.Filipino = reader("Filipino").ToString
                p.DualCitizenShip = reader("DualCitizenShip").ToString
                p.byBirth = reader("byBirth").ToString
                p.byNaturalization = reader("byNaturalization").ToString
                p.IndicateCountry = reader("IndicateCountry").ToString

            End While
            Return p
            con.Close()

        End Using

    End Function

    Shared Function GetGender(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Gender WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.Male = reader("Male").ToString
                p.Female = reader("Female").ToString


            End While
            Return p
            con.Close()

        End Using

    End Function

    Shared Function GetCivilStatus(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM CivilStatus WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.Singles = reader("Single").ToString
                p.Married = reader("Married").ToString
                p.Widowed = reader("Widowed").ToString
                p.Separated = reader("Separated").ToString
                p.Others = reader("Others").ToString

            End While
            Return p
            con.Close()

        End Using

    End Function

    Shared Function GetResidentialAddress(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM ResidentialAddress WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.LotNo = reader("LotNo").ToString
                p.Street = reader("Street").ToString
                p.Subdivision = reader("Subdivision").ToString
                p.Barangay = reader("Barangay").ToString
                p.City = reader("City").ToString
                p.Province = reader("Province").ToString
                p.ZipCode = reader("ZipCode").ToString
                p.Latitude = reader("Latitude").ToString
                p.Longitude = reader("Longitude").ToString

            End While
            Return p
            con.Close()

        End Using

    End Function

    Shared Function GetPermanentAddress(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM PermanentAddress WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.LotNo = reader("LotNo").ToString
                p.Street = reader("Street").ToString
                p.Subdivision = reader("Subdivision").ToString
                p.Barangay = reader("Barangay").ToString
                p.City = reader("City").ToString
                p.Province = reader("Province").ToString
                p.ZipCode = reader("ZipCode").ToString
                p.Latitude = reader("Latitude").ToString
                p.Longitude = reader("Longitude").ToString

            End While
            Return p
            con.Close()

        End Using

    End Function


    Shared Function GetContact(Guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Top 1 Email, MobileNo, Telephone FROM Email INNER JOIN PhoneNo ON Email.PDSGuid=PhoneNo.PDSGuid INNER JOIN MobileNo ON Email.PDSGuid=MobileNo.PDSGuid  WHERE Email.PDSguid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim E As New PDS
            While reader.Read
                E.Email = reader("Email").ToString
                E.Telephone = reader("Telephone").ToString
                E.MobileNo = reader("MobileNo").ToString
            End While
            con.Close()

            Return E
        End Using


    End Function




    '' FAMILY BACK GROUNDS ''


    Private _Occupation As String
    Public Property Occupation() As String
        Get
            Return _Occupation
        End Get
        Set(ByVal value As String)
            _Occupation = value
        End Set
    End Property

    Private _Employer As String
    Public Property Employer() As String
        Get
            Return _Employer
        End Get
        Set(ByVal value As String)
            _Employer = value
        End Set
    End Property

    Private _BuisinessAddress As String
    Public Property BuisinessAddress() As String
        Get
            Return _BuisinessAddress
        End Get
        Set(ByVal value As String)
            _BuisinessAddress = value
        End Set
    End Property

    Private _TelephoneNo As String
    Public Property TelephoneNo() As String
        Get
            Return _TelephoneNo
        End Get
        Set(ByVal value As String)
            _TelephoneNo = value
        End Set
    End Property

    Private _MaidenName As String
    Public Property MaidenName() As String
        Get
            Return _MaidenName
        End Get
        Set(ByVal value As String)
            _MaidenName = value
        End Set
    End Property



    Shared Sub InsertSpouse(Guid As String, Surname As String, Firstname As String, Extension As String, Middlename As String, Occupation As String, Employer As String, BuisinessAddress As String, TelephoneNo As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Spouse WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Surname", Surname.ToString)
        cmd.Parameters.AddWithValue("@Firstname", Firstname.ToString)
        cmd.Parameters.AddWithValue("@Extension", Extension.ToString)
        cmd.Parameters.AddWithValue("@Middlename", Middlename.ToString)
        cmd.Parameters.AddWithValue("@Occupation", Occupation.ToString)
        cmd.Parameters.AddWithValue("@Employer", Employer.ToString)
        cmd.Parameters.AddWithValue("@BuisinessAddress", BuisinessAddress.ToString)
        cmd.Parameters.AddWithValue("@TelephoneNo", TelephoneNo.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Spouse SET Surname=@Surname, Firstname=@Firstname, Extension=@Extension, Occupation=@Occupation, Middlename=@Middlename, Employer=@Employer, BuisinessAddress=@BuisinessAddress, TelephoneNo=@TelephoneNo WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO Spouse(PDSguid, Surname, Firstname, Extension, Occupation, Middlename, Employer, BuisinessAddress, TelephoneNo) VALUES(@PDSguid, @Surname, @Firstname, @Extension, @Occupation, @Middlename, @Employer, @BuisinessAddress, @TelephoneNo)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub

    Shared Sub InsertFather(Guid As String, Surname As String, Firstname As String, Extension As String, Middlename As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Father WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Surname", Surname.ToString)
        cmd.Parameters.AddWithValue("@Firstname", Firstname.ToString)
        cmd.Parameters.AddWithValue("@Extension", Extension.ToString)
        cmd.Parameters.AddWithValue("@Middlename", Middlename.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Father SET Surname=@Surname, Firstname=@Firstname,  Middlename=@Middlename, Extension=@Extension  WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO Father(PDSguid, Surname, Firstname, Middlename, Extension ) VALUES(@PDSguid, @Surname, @Firstname, @Middlename, @Extension)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub InsertMother(Guid As String, MaidenName As String, Surname As String, Firstname As String, Extension As String, Middlename As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Mother WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)
        cmd.Parameters.AddWithValue("@MaidenName", MaidenName.ToString)
        cmd.Parameters.AddWithValue("@Surname", Surname.ToString)
        cmd.Parameters.AddWithValue("@Firstname", Firstname.ToString)
        cmd.Parameters.AddWithValue("@Extension", Extension.ToString)
        cmd.Parameters.AddWithValue("@Middlename", Middlename.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Mother SET MaidenName=@MaidenName, Surname=@Surname, Firstname=@Firstname,  Middlename=@Middlename, Extension=@Extension  WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = "INSERT INTO Mother(PDSguid, MaidenName, Surname, Firstname, Middlename, Extension ) VALUES(@PDSguid, @MaidenName, @Surname, @Firstname, @Middlename, @Extension)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub InsertChildren(PDSguid As String, Name As String, DateofBirth As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Childrens(PDSguid, Name, DateofBirth, DateAdded) VALUES(@PDSguid, @Name, @DateofBirth, @DateAdded)"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@DateofBirth", DateofBirth.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub

    Shared Sub DeleteChild(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Childrens WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub






    '' Retrieve Family ''

    Shared Function GetSpouse(guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Spouse WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.Surname = reader("Surname").ToString
                p.Firstname = reader("Firstname").ToString
                p.Extension = reader("Extension").ToString
                p.Middlename = reader("Middlename").ToString
                p.Occupation = reader("Occupation").ToString
                p.Employer = reader("Employer").ToString
                p.BuisinessAddress = reader("BuisinessAddress").ToString
                p.TelephoneNo = reader("TelephoneNo").ToString

            End While
            Return p
            con.Close()

        End Using


    End Function

    Shared Function GetFather(guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Father WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.Surname = reader("Surname").ToString
                p.Firstname = reader("Firstname").ToString
                p.Extension = reader("Extension").ToString
                p.Middlename = reader("Middlename").ToString

            End While
            Return p
            con.Close()

        End Using


    End Function

    Shared Function GetMother(guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Mother WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.MaidenName = reader("MaidenName").ToString
                p.Surname = reader("Surname").ToString
                p.Firstname = reader("Firstname").ToString
                p.Extension = reader("Extension").ToString
                p.Middlename = reader("Middlename").ToString

            End While
            Return p
            con.Close()

        End Using


    End Function

    Function GetChildrens(Guid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Childrens WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", Guid.ToString)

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




    '' Insert Education ''

    Shared Sub InsertEducation(PDSguid As String, SchoolLevel As String, School As String, EducationDegree As String, From1 As String, To1 As String, HighestLevel As String, YearGraduated As String, Scholarship As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO EducationalBackground(Guid, PDSguid, SchoolLevel, School, EducationDegree, From1, To1, HighestLevel, YearGraduated, Scholarship, Visible, DateAdded) VALUES(NewID(), @PDSguid, @SchoolLevel, @School, @EducationDegree, @From1, @To1, @HighestLevel, @YearGraduated, @Scholarship, 0, @DateAdded)"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@SchoolLevel", SchoolLevel.ToString)
        cmd.Parameters.AddWithValue("@School", School.ToString)
        cmd.Parameters.AddWithValue("@EducationDegree", EducationDegree.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)

        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If

        cmd.Parameters.AddWithValue("@HighestLevel", HighestLevel.ToString)
        cmd.Parameters.AddWithValue("@YearGraduated", YearGraduated.ToString)
        cmd.Parameters.AddWithValue("@Scholarship", Scholarship.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditEducation(Guid As String, SchoolLevel As String, School As String, EducationDegree As String, From1 As String, To1 As String, HighestLevel As String, YearGraduated As String, Scholarship As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE EducationalBackground SET SchoolLevel=@SchoolLevel, School=@School,  EducationDegree=@EducationDegree, From1=@From1, To1=@To1, HighestLevel=@HighestLevel, YearGraduated=@YearGraduated, Scholarship=@Scholarship WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@SchoolLevel", SchoolLevel.ToString)
        cmd.Parameters.AddWithValue("@School", School.ToString)
        cmd.Parameters.AddWithValue("@EducationDegree", EducationDegree.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)

        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If

        cmd.Parameters.AddWithValue("@HighestLevel", HighestLevel.ToString)
        cmd.Parameters.AddWithValue("@YearGraduated", YearGraduated.ToString)
        cmd.Parameters.AddWithValue("@Scholarship", Scholarship.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    '' Retrieve School ''

    Function GetEducationalBackground(guid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT EducationLevel.*, EducationalBackground.*, (SELECT COUNT(*) FROM Attachments  WHERE EducationalBackground.Guid=Attachments.CategoryGuid) as CountFiles FROM  EducationalBackground INNER JOIN EducationLevel ON EducationalBackground.SchoolLevel=EducationLevel.EducationLevel WHERE EducationalBackground.PDSguid=@PDSguid ORDER BY EducationLevel.id "
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)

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


    Shared Sub DeleteEducation(id As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM EducationalBackground WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    '' Insert Eligibility ''

    Shared Sub InsertEligibility(Guid As String, PDSguid As String, Eligibility As String, Rating As Decimal, DateOfExamination As String, Place As String, LiscenceNo As String, ValiedDate As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Eligibility(Guid, PDSguid, Eligibility, Rating, DateOfExamination, Place, LiscenceNo, ValiedDate, DateAdded) VALUES(@Guid, @PDSguid, @Eligibility,  @Rating, @DateOfExamination, @Place, @LiscenceNo, @ValiedDate, @DateAdded)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Eligibility", Eligibility.ToString)
        cmd.Parameters.AddWithValue("@Rating", Rating)
        cmd.Parameters.AddWithValue("@DateOfExamination", DateOfExamination.ToString)
        cmd.Parameters.AddWithValue("@Place", Place.ToString)
        cmd.Parameters.AddWithValue("@LiscenceNo", LiscenceNo.ToString)
        cmd.Parameters.AddWithValue("@ValiedDate", ValiedDate.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditEligibility(Guid As String, Eligibility As String, Rating As Decimal, DateOfExamination As String, Place As String, LiscenceNo As String, ValiedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " UPDATE Eligibility SET Eligibility=@Eligibility, Rating=@Rating, DateOfExamination=@DateOfExamination, Place=@Place, LiscenceNo=@LiscenceNo, ValiedDate=@ValiedDate WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Eligibility", Eligibility.ToString)
        cmd.Parameters.AddWithValue("@Rating", Rating)
        cmd.Parameters.AddWithValue("@DateOfExamination", DateOfExamination.ToString)
        cmd.Parameters.AddWithValue("@Place", Place.ToString)
        cmd.Parameters.AddWithValue("@LiscenceNo", LiscenceNo.ToString)
        cmd.Parameters.AddWithValue("@ValiedDate", ValiedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    '' Retrieve Eligibility ''


    Function GetEligibility(guid As String) As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT Eligibility.*, (SELECT COUNT(*) FROM Attachments  WHERE Eligibility.Guid=Attachments.CategoryGuid) as CountFiles  FROM Eligibility WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)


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


    Shared Sub RemoveEligibility(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Eligibility WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    ''' Work Experiences '''


    Shared Sub InsertWorkExperiences(PDSGuid As String, From1 As String, To1 As String, Position As String, Agency As String, MonthlySalary As Decimal, PayGrade As String, AppointmentStatus As String, GovtService As Boolean, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO WorkExperience(Guid, PDSGuid, From1, To1, Position, Agency, MonthlySalary, PayGrade, AppointmentStatus, GovtService, DateAdded) VALUES(NewID(), @PDSGuid, @From1, @To1, @Position, @Agency, @MonthlySalary, @PayGrade, @AppointmentStatus, @GovtService, @DateAdded)"
        cmd.Parameters.AddWithValue("@PDSGuid", PDSGuid.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)

        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If

        cmd.Parameters.AddWithValue("@Position", Position.ToString)
        cmd.Parameters.AddWithValue("@Agency", Agency.ToString)
        cmd.Parameters.AddWithValue("@MonthlySalary", MonthlySalary)
        cmd.Parameters.AddWithValue("@PayGrade", PayGrade.ToString)
        cmd.Parameters.AddWithValue("@AppointmentStatus", AppointmentStatus.ToString)
        cmd.Parameters.AddWithValue("@GovtService", GovtService)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditWorkExperiences(Guid As String, From1 As String, To1 As String, Position As String, Agency As String, MonthlySalary As Decimal, PayGrade As String, AppointmentStatus As String, GovtService As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " UPDATE WorkExperience SET From1=@From1, To1=@To1, Position=@Position, Agency=@Agency, MonthlySalary=@MonthlySalary, PayGrade=@PayGrade, AppointmentStatus=@AppointmentStatus, GovtService=@GovtService WHERE Guid=@Guid  "

        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        cmd.Parameters.AddWithValue("@From1", From1.ToString)

        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If

        cmd.Parameters.AddWithValue("@Position", Position.ToString)
        cmd.Parameters.AddWithValue("@Agency", Agency.ToString)
        cmd.Parameters.AddWithValue("@MonthlySalary", MonthlySalary)
        cmd.Parameters.AddWithValue("@PayGrade", PayGrade.ToString)
        cmd.Parameters.AddWithValue("@AppointmentStatus", AppointmentStatus.ToString)
        cmd.Parameters.AddWithValue("@GovtService", GovtService)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function ReadWorkExperience(guid As String) As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT WorkExperience.*, (SELECT COUNT(*) FROM Attachments  WHERE WorkExperience.Guid=Attachments.CategoryGuid) as CountFiles FROM WorkExperience WHERE PDSguid=@PDSguid ORDER BY From1 DESC"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)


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


    Shared Sub DeleteWorkExperience(id As Integer)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM WorkExperience WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    '' INSERT VOLUNTARY WORK ''

    Shared Sub InsertVoluntary(Guid As String, PDSguid As String, Organization As String, From1 As String, To1 As String, Hours As Integer, Nature As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Voluntaries(Guid, PDSguid, Organization, From1, To1, Hours, Nature, DateAdded) VALUES(@Guid, @PDSguid, @Organization, @From1, @To1, @Hours, @Nature, @DateAdded)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Organization", Organization.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)

        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If


        cmd.Parameters.AddWithValue("@Hours", Hours.ToString)
        cmd.Parameters.AddWithValue("@Nature", Nature.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub EditVoluntary(Guid As String, Organization As String, From1 As String, To1 As String, Hours As Integer, Nature As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " UPDATE Voluntaries SET Organization=@Organization, From1=@From1, To1=@To1, Hours=@Hours, Nature=@Nature WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Organization", Organization.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)

        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If


        cmd.Parameters.AddWithValue("@Hours", Hours.ToString)
        cmd.Parameters.AddWithValue("@Nature", Nature.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function ReadVoluntary(guid As String) As DataSet


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT Voluntaries.*, (SELECT COUNT(*) FROM Attachments  WHERE Voluntaries.Guid=Attachments.CategoryGuid) as CountFiles FROM Voluntaries WHERE PDSguid=@PDSguid"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)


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


    Shared Sub DeleteVoluntary(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM Voluntaries WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    '' Insert Training ''

    Shared Sub InsertTraining(Guid As String, PDSguid As String, Title As String, From1 As String, To1 As String, Hours As Integer, Supervisory As String, Country As String, Conducted As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " INSERT INTO Trainings(Guid, PDSguid, Title, From1, To1,  Hours, Supervisory, Country, Conducted, DateAdded) VALUES(@Guid, @PDSguid, @Title, @From1, @To1,  @Hours, @Supervisory, @Country, @Conducted, @DateAdded)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Title", Title.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)
        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If
        cmd.Parameters.AddWithValue("@Hours", Hours)
        cmd.Parameters.AddWithValue("@Supervisory", Supervisory.ToString)
        cmd.Parameters.AddWithValue("@Country", Country.ToString)
        cmd.Parameters.AddWithValue("@Conducted", Conducted.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    ' Dec 9, 2017
    Shared Sub EditTraining(Guid As String, Title As String, From1 As String, To1 As String, Hours As Integer, Supervisory As String, Country As String, Conducted As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " UPDATE Trainings SET Title=@Title, From1=@From1, To1=@To1, Hours=@Hours, Supervisory=@Supervisory, Country=@Country, Conducted=@Conducted WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Title", Title.ToString)
        cmd.Parameters.AddWithValue("@From1", From1.ToString)
        If String.IsNullOrEmpty(To1) Then
            cmd.Parameters.AddWithValue("@To1", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@To1", To1.ToString)
        End If
        cmd.Parameters.AddWithValue("@Hours", Hours)
        cmd.Parameters.AddWithValue("@Supervisory", Supervisory.ToString)
        ' Dec 9, 2017
        cmd.Parameters.AddWithValue("@Country", Country.ToString)
        cmd.Parameters.AddWithValue("@Conducted", Conducted.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Function ReadTrainings(guid As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT Trainings.*,  (SELECT COUNT(*) FROM Attachments  WHERE Trainings.Guid=Attachments.CategoryGuid) as CountFiles FROM Trainings WHERE PDSguid=@PDSguid ORDER BY From1 DESC"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)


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


    Shared Sub DeleteTraining(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM Trainings WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    '' Skills '' 

    Shared Sub InsertSkills(Guid As String, PDSguid As String, Others As String, Type As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " INSERT INTO OtherSkills(Guid, PDSguid, Others, Type,  DateAdded) VALUES(@Guid, @PDSguid, @Others, @Type, @DateAdded)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@Others", Others.ToString)
        cmd.Parameters.AddWithValue("@Type", Type.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function ReadSkills(guid As String, Type As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT * FROM OtherSkills WHERE PDSguid=@PDSguid AND Type=@Type"
        cmd.Parameters.AddWithValue("@PDSguid", guid.ToString)
        cmd.Parameters.AddWithValue("@Type", Type.ToString)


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

    Shared Sub DeleteSkills(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM OtherSkills WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub











    ' DropDown Bindings

    Function ViewCountries() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Countries FROM Country UNION SELECT NULL FROM Country"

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

    Function ViewCities() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT City FROM Cities UNION SELECT NULL FROM Cities"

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

    Function ViewReligion() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Religion FROM Religions UNION SELECT NULL FROM Cities"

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

    ' Dec 8, 2017
    Function ViewEthnicity() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Ethnicity FROM Ethnicity UNION SELECT NULL FROM Ethnicity ORDER BY Ethnicity"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function

    Function ViewPolitical() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Political FROM Politicals UNION SELECT NULL FROM Cities"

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

    Function ViewEducationLevel() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT EducationLevel FROM EducationLevel  UNION SELECT NULL FROM EducationLevel  "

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




    '' SURVEYS ''


    ' BIT

    Private _ThirdDegree As Boolean
    Public Property ThirdDegree() As Boolean
        Get
            Return _ThirdDegree
        End Get
        Set(ByVal value As Boolean)
            _ThirdDegree = value
        End Set
    End Property
    Private _FourthDegree As Boolean
    Public Property FourthDegree() As Boolean
        Get
            Return _FourthDegree
        End Get
        Set(ByVal value As Boolean)
            _FourthDegree = value
        End Set
    End Property
    Private _Offense As Boolean
    Public Property Offense() As Boolean
        Get
            Return _Offense
        End Get
        Set(ByVal value As Boolean)
            _Offense = value
        End Set
    End Property
    Private _Court As Boolean
    Public Property Court() As Boolean
        Get
            Return _Court
        End Get
        Set(ByVal value As Boolean)
            _Court = value
        End Set
    End Property
    Private _Tribunal As Boolean
    Public Property Tribunal() As Boolean
        Get
            Return _Tribunal
        End Get
        Set(ByVal value As Boolean)
            _Tribunal = value
        End Set
    End Property
    Private _PrivateSector As Boolean
    Public Property PrivateSector() As Boolean
        Get
            Return _PrivateSector
        End Get
        Set(ByVal value As Boolean)
            _PrivateSector = value
        End Set
    End Property
    Private _BarangayElection As Boolean
    Public Property BarangayElection() As Boolean
        Get
            Return _BarangayElection
        End Get
        Set(ByVal value As Boolean)
            _BarangayElection = value
        End Set
    End Property
    Private _LocalCandidate As Boolean
    Public Property LocalCandidate() As Boolean
        Get
            Return _LocalCandidate
        End Get
        Set(ByVal value As Boolean)
            _LocalCandidate = value
        End Set
    End Property
    Private _AnotherCountry As Boolean
    Public Property AnotherCountry() As Boolean
        Get
            Return _AnotherCountry
        End Get
        Set(ByVal value As Boolean)
            _AnotherCountry = value
        End Set
    End Property
    Private _Indigenous As Boolean
    Public Property Indigenous() As Boolean
        Get
            Return _Indigenous
        End Get
        Set(ByVal value As Boolean)
            _Indigenous = value
        End Set
    End Property
    Private _Disability As Boolean
    Public Property Disability() As Boolean
        Get
            Return _Disability
        End Get
        Set(ByVal value As Boolean)
            _Disability = value
        End Set
    End Property
    Private _SoloParent As Boolean
    Public Property SoloParent() As Boolean
        Get
            Return _SoloParent
        End Get
        Set(ByVal value As Boolean)
            _SoloParent = value
        End Set
    End Property

    ' REMARKS

    Private _DegreeRemark As String
    Public Property DegreeRemark() As String
        Get
            Return _DegreeRemark
        End Get
        Set(ByVal value As String)
            _DegreeRemark = value
        End Set
    End Property
    Private _OffenseRemarks As String
    Public Property OffenseRemarks() As String
        Get
            Return _OffenseRemarks
        End Get
        Set(ByVal value As String)
            _OffenseRemarks = value
        End Set
    End Property
    Private _CourtDate As String
    Public Property CourtDate() As String
        Get
            Return _CourtDate
        End Get
        Set(ByVal value As String)
            _CourtDate = value
        End Set
    End Property
    Private _CourtRemarks As String
    Public Property CourtRemarks() As String
        Get
            Return _CourtRemarks
        End Get
        Set(ByVal value As String)
            _CourtRemarks = value
        End Set
    End Property
    Private _TribunalRemarks As String
    Public Property TribunalRemarks() As String
        Get
            Return _TribunalRemarks
        End Get
        Set(ByVal value As String)
            _TribunalRemarks = value
        End Set
    End Property
    Private _PrivateSectorRemarks As String
    Public Property PrivateSectorRemarks() As String
        Get
            Return _PrivateSectorRemarks
        End Get
        Set(ByVal value As String)
            _PrivateSectorRemarks = value
        End Set
    End Property
    Private _BarangayElectionRemarks As String
    Public Property BarangayElectionRemarks() As String
        Get
            Return _BarangayElectionRemarks
        End Get
        Set(ByVal value As String)
            _BarangayElectionRemarks = value
        End Set
    End Property
    Private _LocalCandidateRemarks As String
    Public Property LocalCandidateRemarks() As String
        Get
            Return _LocalCandidateRemarks
        End Get
        Set(ByVal value As String)
            _LocalCandidateRemarks = value
        End Set
    End Property
    Private _AnotherCountryRemarks As String
    Public Property AnotherCountryRemarks() As String
        Get
            Return _AnotherCountryRemarks
        End Get
        Set(ByVal value As String)
            _AnotherCountryRemarks = value
        End Set
    End Property
    Private _IndigenousRemarks As String
    Public Property IndigenousRemarks() As String
        Get
            Return _IndigenousRemarks
        End Get
        Set(ByVal value As String)
            _IndigenousRemarks = value
        End Set
    End Property
    Private _DisabilityRemarks As String
    Public Property DisabilityRemarks() As String
        Get
            Return _DisabilityRemarks
        End Get
        Set(ByVal value As String)
            _DisabilityRemarks = value
        End Set
    End Property
    Private _SoloParentRemarks As String
    Public Property SoloParentRemarks() As String
        Get
            Return _SoloParentRemarks
        End Get
        Set(ByVal value As String)
            _SoloParentRemarks = value
        End Set
    End Property



    Sub InsertSurvey(p As PDS)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Surveys WHERE PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", p.Guid.ToString)

        cmd.Parameters.AddWithValue("@ThirdDegree", p.ThirdDegree)
        cmd.Parameters.AddWithValue("@FourthDegree", p.FourthDegree)
        cmd.Parameters.AddWithValue("@DegreeRemark", p.DegreeRemark.ToString)
        cmd.Parameters.AddWithValue("@Offense", p.Offense)
        cmd.Parameters.AddWithValue("@OffenseRemarks", p.OffenseRemarks.ToString)
        cmd.Parameters.AddWithValue("@Court", p.Court)
        cmd.Parameters.AddWithValue("@CourtRemarks", p.CourtRemarks.ToString)

        If String.IsNullOrEmpty(CourtDate) Then
            cmd.Parameters.AddWithValue("@CourtDate", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@CourtDate", p.CourtDate.ToString)
        End If

        cmd.Parameters.AddWithValue("@Tribunal", p.Tribunal)
        cmd.Parameters.AddWithValue("@TribunalRemarks", p.TribunalRemarks.ToString)
        cmd.Parameters.AddWithValue("@PrivateSector", p.PrivateSector)
        cmd.Parameters.AddWithValue("@PrivateSectorRemarks", p.PrivateSectorRemarks.ToString)
        cmd.Parameters.AddWithValue("@BarangayElection", p.BarangayElection)
        cmd.Parameters.AddWithValue("@BarangayElectionRemarks", p.BarangayElectionRemarks.ToString)
        cmd.Parameters.AddWithValue("@LocalCandidate", p.LocalCandidate)
        cmd.Parameters.AddWithValue("@LocalCandidateRemarks", p.LocalCandidateRemarks.ToString)
        cmd.Parameters.AddWithValue("@AnotherCountry", p.AnotherCountry)
        cmd.Parameters.AddWithValue("@AnotherCountryRemarks", p.AnotherCountryRemarks.ToString)
        cmd.Parameters.AddWithValue("@Indigenous", p.Indigenous)
        cmd.Parameters.AddWithValue("@IndigenousRemarks", p.IndigenousRemarks.ToString)
        cmd.Parameters.AddWithValue("@Disability", p.Disability)
        cmd.Parameters.AddWithValue("@DisabilityRemarks", p.DisabilityRemarks.ToString)
        cmd.Parameters.AddWithValue("@SoloParent", p.SoloParent)
        cmd.Parameters.AddWithValue("@SoloParentRemarks", p.SoloParentRemarks.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Surveys SET ThirdDegree=@ThirdDegree, FourthDegree=@FourthDegree, DegreeRemark=@DegreeRemark, Offense=@Offense, OffenseRemarks=@OffenseRemarks, Court=@Court, CourtDate=@CourtDate, CourtRemarks=@CourtRemarks, Tribunal=@Tribunal, TribunalRemarks=@TribunalRemarks," &
                                " PrivateSector=@PrivateSector, PrivateSectorRemarks=@PrivateSectorRemarks, BarangayElection=@BarangayElection, BarangayElectionRemarks=@BarangayElectionRemarks, LocalCandidate=@LocalCandidate, LocalCandidateRemarks=@LocalCandidateRemarks, AnotherCountry=@AnotherCountry," &
                                " AnotherCountryRemarks=@AnotherCountryRemarks, Indigenous=@Indigenous, IndigenousRemarks=@IndigenousRemarks, Disability=@Disability, DisabilityRemarks=@DisabilityRemarks, SoloParent=@SoloParent, SoloParentRemarks=@SoloParentRemarks" &
                                " WHERE PDSguid=@PDSguid"
            Else
                cmd.CommandText = " INSERT INTO Surveys(PDSguid, ThirdDegree, FourthDegree, DegreeRemark, Offense, OffenseRemarks, Court, CourtDate, CourtRemarks, Tribunal, TribunalRemarks, PrivateSector, PrivateSectorRemarks, BarangayElection, BarangayElectionRemarks, LocalCandidate, LocalCandidateRemarks, AnotherCountry, AnotherCountryRemarks, Indigenous, IndigenousRemarks, Disability, DisabilityRemarks, SoloParent, SoloParentRemarks)" &
                                  " VALUES(@PDSguid, @ThirdDegree, @FourthDegree, @DegreeRemark, @Offense, @OffenseRemarks, @Court, @CourtDate, @CourtRemarks, @Tribunal, @TribunalRemarks, @PrivateSector, @PrivateSectorRemarks, @BarangayElection, @BarangayElectionRemarks, @LocalCandidate, @LocalCandidateRemarks, @AnotherCountry, @AnotherCountryRemarks, @Indigenous, @IndigenousRemarks, @Disability, @DisabilityRemarks, @SoloParent, @SoloParentRemarks)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Shared Function ReadSurveys(guid As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Surveys WHERE PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.ThirdDegree = reader("ThirdDegree")
                p.FourthDegree = reader("FourthDegree")
                p.DegreeRemark = reader("DegreeRemark").ToString
                p.Offense = reader("Offense")
                p.OffenseRemarks = reader("OffenseRemarks").ToString
                p.Court = reader("Court")
                p.CourtRemarks = reader("CourtRemarks").ToString
                p.CourtDate = reader("CourtDate").ToString
                p.Tribunal = reader("Tribunal")
                p.TribunalRemarks = reader("TribunalRemarks").ToString
                p.PrivateSector = reader("PrivateSector")
                p.PrivateSectorRemarks = reader("PrivateSectorRemarks").ToString
                p.BarangayElection = reader("BarangayElection")
                p.BarangayElectionRemarks = reader("BarangayElectionRemarks").ToString
                p.LocalCandidate = reader("LocalCandidate")
                p.LocalCandidateRemarks = reader("LocalCandidateRemarks").ToString
                p.AnotherCountry = reader("AnotherCountry")
                p.AnotherCountryRemarks = reader("AnotherCountryRemarks").ToString
                p.Indigenous = reader("Indigenous")
                p.IndigenousRemarks = reader("IndigenousRemarks").ToString
                p.Disability = reader("Disability")
                p.DisabilityRemarks = reader("DisabilityRemarks").ToString
                p.SoloParent = reader("SoloParent")
                p.SoloParentRemarks = reader("SoloParentRemarks").ToString

            End While
            Return p
            con.Close()

        End Using

    End Function


    ' Reference

    Shared Sub AddReference(PDSGuid As String, Name As String, Address As String, TelNo As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Referencez(PDSGuid, Name, Address, TelNo, DateAdded) VALUES (@PDSGuid, @Name, @Address, @TelNo, @DateAdded)"

        cmd.Parameters.AddWithValue("@PDSGuid", PDSGuid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Address", Address.ToString)
        cmd.Parameters.AddWithValue("@TelNo", TelNo.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function ReadReference(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Referencez WHERE PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Sub DeleteReference(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Referencez WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub



    ' Ordinary User Partial View


    Shared Function EmployeeView(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select UsersLedger.FullName, Office.Description, UsersLedger.About, UsersLedger.Position, UserPhoto.PhotoPath FROM UsersLedger INNER JOIN UserPhoto ON UsersLedger.UserID=UserPhoto.UserID INNER JOIN Office ON UsersLedger.Office=Office.OfficeCode WHERE FullName Like '%' + @s + '%' ORDER BY FullName"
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


    ' Insert Gov ID

    Sub InsertGovId(p As PDS)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO GovID(Guid, PDSGuid, IDno, GovID, SetActive, IssuanceDate) VALUES(NewID(), @PDSGuid, @IDno, @GovID, 0, @IssuanceDate) "
        cmd.Parameters.AddWithValue("@PDSGuid", p.Guid.ToString)
        cmd.Parameters.AddWithValue("@IDno", p.IDno.ToString)
        cmd.Parameters.AddWithValue("@GovID", p.GovID.ToString)
        cmd.Parameters.AddWithValue("@IssuanceDate", p.CreatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Shared Function ReadGovIds(ByVal Guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM GovID WHERE PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function


    Shared Function ReadGovID(g As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM GovID WHERE PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", g.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS

            While reader.Read

                p.IDno = reader("IDno").ToString
                p.GovID = reader("GovID").ToString
                p.CreatedDate = reader("IssuanceDate").ToString

            End While

            Return p
            con.Close()
        End Using

    End Function


    Shared Sub DeleteGovID(ByVal id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM GovId WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub

    Shared Sub SetActiveGovId(ByVal Guid As String, ByVal sets As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con

        cmd.CommandText = "UPDATE GovID SET SetActive=@sets WHERE Guid=@Guid "
        cmd.Parameters.AddWithValue("@sets", sets)
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub ReRollGovID(ByVal PDSGuid As String, ByVal bools As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE GovID SET SetActive=@setsz WHERE PDSGuid=@PDSGuid "
        cmd.Parameters.AddWithValue("@PDSGuid", PDSGuid)
        cmd.Parameters.AddWithValue("@setsz", bools)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

            con.Close()

        End Using




    End Sub






    ' Insert Attachment

    Shared Sub InsertFiles(PDSguid As String, CategoryGuid As String, Original As String, FileName As String, FileSize As String, FilePath As String, FileType As String, Type As String, DateUploaded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Attachments(PDSguid, CategoryGuid, Original, FileName, FileSize, FilePath, FileType, Type, DateUploaded) VALUES (@PDSguid, @CategoryGuid, @Original, @FileName, @FileSize, @FilePath, @FileType, @Type, @DateUploaded)"

        cmd.Parameters.AddWithValue("@PDSguid", PDSguid.ToString)
        cmd.Parameters.AddWithValue("@CategoryGuid", CategoryGuid.ToString)
        cmd.Parameters.AddWithValue("@Original", Original.ToString)
        cmd.Parameters.AddWithValue("@FileName", FileName.ToString)
        cmd.Parameters.AddWithValue("@FileSize", FileSize.ToString)
        cmd.Parameters.AddWithValue("@FilePath", FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileType", FileType.ToString)
        cmd.Parameters.AddWithValue("@Type", Type.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", DateUploaded.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function ReadAttachments(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Attachments WHERE CategoryGuid=@CategoryGuid ORDER BY DateUploaded DESC"
        cmd.Parameters.AddWithValue("@CategoryGuid", guid.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function ReadAllAttachments(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select * FROM Attachments WHERE PDSguid=@PDSguid ORDER BY Type"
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


    Shared Sub DeleteAttachment(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Attachments WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Public Shared Function CheckFileType(ByVal fn As String) As Boolean
        Dim ext As String = Path.GetExtension(fn)
        Select Case ext.ToLower()
            Case ".pdf"
                Return True
            Case ".png"
                Return True
            Case ".jpg"
                Return True
            Case ".bmp"
                Return True
            Case Else
                Return False
        End Select
    End Function



    ' Submit PDS

    Shared Sub SubmitPDS(UserID As String, PDSVersion As String, ExcelPath As String, FileName As String, FileSize As String, SubmissionDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select COUNT(*) FROM Accomplish_PDS WHERE UserID=@UserID And PDSVersion=@PDSVersion"
        cmd.Parameters.AddWithValue("@UserID", UserID.ToString)
        cmd.Parameters.AddWithValue("@PDSVersion", PDSVersion.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Accomplish_PDS Set ExcelPath=@ExcelPath, FileName=@FileName, FileSize=@FileSize  SubmissionDate=@SubmissionDate WHERE UserID=@UserID And PDSVersion=@PDSVersion"
            Else
                cmd.CommandText = "INSERT INTO Accomplish_PDS(UserID, PDSVersion, ExcelPath, FileName, FileSize, SubmissionDate) VALUES(@UserID, @PDSVersion, @ExcelPath, @FileName, @FileSize, @SubmissionDate)"
            End If

            con.Close()

        End Using


    End Sub



    ' Current Position


    Shared Sub InsertCurrentWork(Guid As String, Plantilla As String, Acronym As String, PlantillaCode As String, SG As Integer, Office As String, PositionType As String, itemGuid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select COUNT(*) FROM Plantillas INNER JOIN PlantillaOccupiers On Plantillas.Guid=PlantillaOccupiers.PlantillaGuid WHERE PlantillaOccupiers.PDSGuid=@PDSGuid  "
        cmd.Parameters.AddWithValue("@PDSGuid", Guid.ToString)

        cmd.Parameters.AddWithValue("@Plantilla", Plantilla.ToString)
        cmd.Parameters.AddWithValue("@Acronym", Acronym.ToString)
        cmd.Parameters.AddWithValue("@PlantillaCode", PlantillaCode.ToString)
        cmd.Parameters.AddWithValue("@SalaryGrade", SG)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@PositionType", PositionType.ToString)

        cmd.Parameters.AddWithValue("@Guid", itemGuid.ToString)
        cmd.Parameters.AddWithValue("@PlantillaGuid", itemGuid.ToString)



        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then

                cmd.CommandText = "UPDATE Plantillas Set Plantilla=@Plantilla, Acronym=@Acronym, PlantillaCode=@PlantillaCode, SalaryGrade=@SalaryGrade, PositionType=@PositionType, Office=@Office WHERE Plantillas.Guid=(Select PlantillaGuid FROM PlantillaOccupiers WHERE PDSGuid=@PDSGuid)   "
                cmd.ExecuteNonQuery()
            Else

                cmd.CommandText = "INSERT INTO Plantillas(Guid, Plantilla, Acronym, PlantillaCode, SalaryGrade, isVacant, PositionType, Office  ) VALUES(@Guid, @Plantilla, @Acronym, @PlantillaCode, @SalaryGrade, 0, @PositionType, @Office) "
                cmd.ExecuteNonQuery()


                cmd.CommandText = "INSERT INTO PlantillaOccupiers( PlantillaGuid, PDSGuid, Active ) VALUES( @PlantillaGuid, @PDSGuid, 0) "
                cmd.ExecuteNonQuery()
            End If


            con.Close()

        End Using

    End Sub


    Private _Position As String
    Public Property Position() As String
        Get
            Return _Position
        End Get
        Set(ByVal value As String)
            _Position = value
        End Set
    End Property
    Private _ItemNo As String
    Public Property ItemNo() As String
        Get
            Return _ItemNo
        End Get
        Set(ByVal value As String)
            _ItemNo = value
        End Set
    End Property
    Private _SalaryGrade As Integer
    Public Property SalaryGrade() As Integer
        Get
            Return _SalaryGrade
        End Get
        Set(ByVal value As Integer)
            _SalaryGrade = value
        End Set
    End Property
    Private _Unit As String
    Public Property Unit() As String
        Get
            Return _Unit
        End Get
        Set(ByVal value As String)
            _Unit = value
        End Set
    End Property
    Private _Appointment As String
    Public Property Appointment() As String
        Get
            Return _Appointment
        End Get
        Set(ByVal value As String)
            _Appointment = value
        End Set
    End Property


    Shared Function ShowCurrentWork(PDSGuid As String) As PDS


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select Plantillas.* FROM Plantillas INNER JOIN PlantillaOccupiers On Plantillas.Guid=PlantillaOccupiers.PlantillaGuid WHERE PlantillaOccupiers.PDSGuid=@PDSGuid"
        cmd.Parameters.AddWithValue("@PDSGuid", PDSGuid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim p As New PDS
            While reader.Read

                p.Position = reader("Plantilla").ToString
                p.ItemNo = reader("PlantillaCode").ToString
                p.SalaryGrade = reader("SalaryGrade").ToString
                p.Unit = reader("Office").ToString
                p.Appointment = reader("PositionType").ToString

            End While
            Return p
            con.Close()

        End Using



    End Function


    Shared Sub AddWork(UserId As String, Position As String, SalaryGrade As Integer, ItemNo As String, Appointment As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE UsersLedger Set Position=@Position, SalaryGrade=@SalaryGrade, ItemNo=@ItemNo, Appointment=@Appointment WHERE UserId=@UserId"
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@Position", Position.ToString)
        cmd.Parameters.AddWithValue("@SalaryGrade", SalaryGrade)
        cmd.Parameters.AddWithValue("@Appointment", Appointment.ToString)
        cmd.Parameters.AddWithValue("@ItemNo", ItemNo.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub





    Shared Function Colorways(ByVal color As String) As String
        Select Case Trim(color)
            Case "Red"
                color = "<span Class='badge' style='background-color:#e74c3c; color:white; font-size:17px;'>&nbsp;Red&nbsp;   </span>"
                Return color
            Case "Pink"
                color = "<span class='badge' style='background-color:#F62459; color:white; font-size:17px;'>&nbsp;Pink&nbsp;   </span>"
                Return color
            Case "Blue"
                color = "<span class='badge' style='background-color:#3498db; color:white; font-size:17px;'>&nbsp;Blue&nbsp;   </span>"
                Return color
            Case "Green"
                color = "<span class='badge' style='background-color:#2ecc71; color:white; font-size:17px;'>&nbsp;Green&nbsp;   </span>"
                Return color
            Case "Orange"
                color = "<span class='badge' style='background-color:#2ecc71; color:white; font-size:17px;'>&nbsp;Orange&nbsp;   </span>"
                Return color
            Case "Violet"
                color = "<span class='badge' style='background-color:#9b59b6; color:white; font-size:17px;'>&nbsp;Violet&nbsp;   </span>"
                Return color
            Case "Yelow"
                color = "<span class='badge' style='background-color:#f1c40f; color:white; font-size:17px;'>&nbsp;Yellow&nbsp;   </span>"
                Return color
            Case "Gray"
                color = "<span class='badge' style='background-color:#95a5a6; color:white; font-size:17px;'>&nbsp;Gray&nbsp;   </span>"
                Return color
            Case "Brown"
                color = "<span class='badge' style='background-color:#EB9532; color:white; font-size:17px;'>&nbsp;Brown&nbsp;   </span>"
                Return color
            Case "White"
                color = "<span class='badge' style='background-color:#fff; color:black; font-size:17px;'>&nbsp;White&nbsp;   </span>"
                Return color
            Case "Black"
                color = "<span class='badge' style='background-color:#22313F; color:white; font-size:17px;'>&nbsp;Black&nbsp;   </span>"
                Return color
            Case Else
                Return color
        End Select

    End Function




End Class



Public Class Plantilla

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property

    Private _Plantilla As String
    Public Property Plantilla() As String
        Get
            Return _Plantilla
        End Get
        Set(ByVal value As String)
            _Plantilla = value
        End Set
    End Property


    Private _Acronym As String
    Public Property Acronym() As String
        Get
            Return _Acronym
        End Get
        Set(ByVal value As String)
            _Acronym = value
        End Set
    End Property

    Private _ObjectCode As String
    Public Property ObjectCode() As String
        Get
            Return _ObjectCode
        End Get
        Set(ByVal value As String)
            _ObjectCode = value
        End Set
    End Property

    Private _PlantillaCode As String
    Public Property PlantillaCode() As String
        Get
            Return _PlantillaCode
        End Get
        Set(ByVal value As String)
            _PlantillaCode = value
        End Set
    End Property

    Private _SalaryGrade As Integer
    Public Property SalaryGrade() As Integer
        Get
            Return _SalaryGrade
        End Get
        Set(ByVal value As Integer)
            _SalaryGrade = value
        End Set
    End Property


    Private _Salary As Decimal
    Public Property Salary() As Decimal
        Get
            Return _Salary
        End Get
        Set(ByVal value As Decimal)
            _Salary = value
        End Set
    End Property


    Private _StepIncrement As Integer
    Public Property StepIncrement() As Integer
        Get
            Return _StepIncrement
        End Get
        Set(ByVal value As Integer)
            _StepIncrement = value
        End Set
    End Property


    Private _Office As String
    Public Property Office() As String
        Get
            Return _Office
        End Get
        Set(ByVal value As String)
            _Office = value
        End Set
    End Property

    Private _RegionalOffice As String
    Public Property RegionalOffice() As String
        Get
            Return _RegionalOffice
        End Get
        Set(ByVal value As String)
            _RegionalOffice = value
        End Set
    End Property

    Private _isRemoved As Boolean
    Public Property isRemoved() As Boolean
        Get
            Return _isRemoved
        End Get
        Set(ByVal value As Boolean)
            _isRemoved = value
        End Set
    End Property
    Private _isVacant As Boolean
    Public Property isVacant() As Boolean
        Get
            Return _isVacant
        End Get
        Set(ByVal value As Boolean)
            _isVacant = value
        End Set
    End Property

    Private _PositionType As String
    Public Property PositionType() As String
        Get
            Return _PositionType
        End Get
        Set(ByVal value As String)
            _PositionType = value
        End Set
    End Property

    Private _DateApproved As String
    Public Property DateApproved() As String
        Get
            Return _DateApproved
        End Get
        Set(ByVal value As String)
            _DateApproved = value
        End Set
    End Property

    Private _CreatedBy As String
    Public Property CreatedBy() As String
        Get
            Return _CreatedBy
        End Get
        Set(ByVal value As String)
            _CreatedBy = value
        End Set
    End Property
    Private _CreatedDate As String
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As String)
            _CreatedDate = value
        End Set
    End Property
    Private _UpdatedBy As String
    Public Property UpdatedBy() As String
        Get
            Return _UpdatedBy
        End Get
        Set(ByVal value As String)
            _UpdatedBy = value
        End Set
    End Property
    Private _UpdatedDate As String
    Public Property UpdatedDate() As String
        Get
            Return _UpdatedDate
        End Get
        Set(ByVal value As String)
            _UpdatedDate = value
        End Set
    End Property

    Private _PlantillaGuid As String
    Public Property PlantillaGuid() As String
        Get
            Return _PlantillaGuid
        End Get
        Set(ByVal value As String)
            _PlantillaGuid = value
        End Set
    End Property

    Private _Responsibilities As String
    Public Property Responsibilities() As String
        Get
            Return _Responsibilities
        End Get
        Set(ByVal value As String)
            _Responsibilities = value
        End Set
    End Property

    Private _Qualifications As String
    Public Property Qualifications() As String
        Get
            Return _Qualifications
        End Get
        Set(ByVal value As String)
            _Qualifications = value
        End Set
    End Property

    Private _Requirements As String
    Public Property Requirements() As String
        Get
            Return _Requirements
        End Get
        Set(ByVal value As String)
            _Requirements = value
        End Set
    End Property

    Private _Alert As Boolean
    Public Property Alert() As Boolean
        Get
            Return _Alert
        End Get
        Set(ByVal value As Boolean)
            _Alert = value
        End Set
    End Property




End Class


