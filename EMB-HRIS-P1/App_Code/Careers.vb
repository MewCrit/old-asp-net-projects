Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.IO

Public Class Career

    Private _id As Integer
    Public Property id() As Integer
        Get
            Return _id
        End Get
        Set(ByVal value As Integer)
            _id = value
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
    Private _ItemNumber As String
    Public Property ItemNumber() As String
        Get
            Return _ItemNumber
        End Get
        Set(ByVal value As String)
            _ItemNumber = value
        End Set
    End Property
    Private _Position As String
    Public Property Position() As String
        Get
            Return _Position
        End Get
        Set(ByVal value As String)
            _Position = value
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
    Private _AuthorizedSalary As Decimal
    Public Property AuthorizedSalary() As Decimal
        Get
            Return _AuthorizedSalary
        End Get
        Set(ByVal value As Decimal)
            _AuthorizedSalary = value
        End Set
    End Property
    Private _ActualSalary As Decimal
    Public Property ActualSalary() As Decimal
        Get
            Return _ActualSalary
        End Get
        Set(ByVal value As Decimal)
            _ActualSalary = value
        End Set
    End Property
    Private _Step As Integer
    Public Property Steps() As Integer
        Get
            Return _Step
        End Get
        Set(ByVal value As Integer)
            _Step = value
        End Set
    End Property
    Private _Code As String
    Public Property Code() As String
        Get
            Return _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property
    Private _Type As String
    Public Property Type() As String
        Get
            Return _Type
        End Get
        Set(ByVal value As String)
            _Type = value
        End Set
    End Property
    Private _Levels As String
    Public Property Levels() As String
        Get
            Return _Levels
        End Get
        Set(ByVal value As String)
            _Levels = value
        End Set
    End Property
    Private _PPA As String
    Public Property PPA() As String
        Get
            Return _PPA
        End Get
        Set(ByVal value As String)
            _PPA = value
        End Set
    End Property
    Private _isCanceled As Boolean
    Public Property isCanceled() As Boolean
        Get
            Return _isCanceled
        End Get
        Set(ByVal value As Boolean)
            _isCanceled = value
        End Set
    End Property
    Private _isOccupied As Boolean
    Public Property isOccupied() As Boolean
        Get
            Return _isOccupied
        End Get
        Set(ByVal value As Boolean)
            _isOccupied = value
        End Set
    End Property
    Private _Region As String
    Public Property Region() As String
        Get
            Return _Region
        End Get
        Set(ByVal value As String)
            _Region = value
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
    Private _CreatedBy As String
    Public Property CreatedBy() As String
        Get
            Return _CreatedBy
        End Get
        Set(ByVal value As String)
            _CreatedBy = value
        End Set
    End Property
    Private _CreatedDate As DateTime
    Public Property CreatedDate() As DateTime
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As DateTime)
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
    Private _UpdatedDate As DateTime
    Public Property UpdatedDate() As DateTime
        Get
            Return _UpdatedDate
        End Get
        Set(ByVal value As DateTime)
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
    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property
    Private _LastName As String
    Public Property LastName() As String
        Get
            Return _LastName
        End Get
        Set(ByVal value As String)
            _LastName = value
        End Set
    End Property
    Private _Email As String
    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property
    Private _Contact As String
    Public Property Contact() As String
        Get
            Return _Contact
        End Get
        Set(ByVal value As String)
            _Contact = value
        End Set
    End Property
    Private _Marked As Boolean
    Public Property Marked() As Boolean
        Get
            Return _Marked
        End Get
        Set(ByVal value As Boolean)
            _Marked = value
        End Set
    End Property
    Private _DateRegistered As DateTime
    Public Property DateRegistered() As DateTime
        Get
            Return _DateRegistered
        End Get
        Set(ByVal value As DateTime)
            _DateRegistered = value
        End Set
    End Property


    Private _ApplicantGuid As String
    Public Property ApplicantGuid() As String
        Get
            Return _ApplicantGuid
        End Get
        Set(ByVal value As String)
            _ApplicantGuid = value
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
    Private _FilePath As String
    Public Property FilePath() As String
        Get
            Return _FilePath
        End Get
        Set(ByVal value As String)
            _FilePath = value
        End Set
    End Property
    Private _Category As String
    Public Property Category() As String
        Get
            Return _Category
        End Get
        Set(ByVal value As String)
            _Category = value
        End Set
    End Property


    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property
    Private _DatePosted As DateTime
    Public Property DatePosted() As DateTime
        Get
            Return _DatePosted
        End Get
        Set(ByVal value As DateTime)
            _DatePosted = value
        End Set
    End Property


    Private _UserGuid As String
    Public Property UserGuid() As String
        Get
            Return _UserGuid
        End Get
        Set(ByVal value As String)
            _UserGuid = value
        End Set
    End Property
    Private _AppointmentDate As DateTime
    Public Property AppointmentDate() As DateTime
        Get
            Return _AppointmentDate
        End Get
        Set(ByVal value As DateTime)
            _AppointmentDate = value
        End Set
    End Property
    Private _Active As Boolean
    Public Property Active() As Boolean
        Get
            Return _Active
        End Get
        Set(ByVal value As Boolean)
            _Active = value
        End Set
    End Property


    Private _isSalaryConfidential As Boolean
    Public Property NewProperty() As Boolean
        Get
            Return _isSalaryConfidential
        End Get
        Set(ByVal value As Boolean)
            _isSalaryConfidential = value
        End Set
    End Property
    Private _Urgent As Boolean
    Public Property Urgent() As Boolean
        Get
            Return _Urgent
        End Get
        Set(ByVal value As Boolean)
            _Urgent = value
        End Set
    End Property


    Private _S1 As Decimal
    Public Property S1() As Decimal
        Get
            Return _S1
        End Get
        Set(ByVal value As Decimal)
            _S1 = value
        End Set
    End Property
    Private _S2 As Decimal
    Public Property S2() As Decimal
        Get
            Return _S2
        End Get
        Set(ByVal value As Decimal)
            _S2 = value
        End Set
    End Property
    Private _S3 As Decimal
    Public Property S3() As Decimal
        Get
            Return _S3
        End Get
        Set(ByVal value As Decimal)
            _S3 = value
        End Set
    End Property
    Private _S4 As Decimal
    Public Property S4() As Decimal
        Get
            Return _S4
        End Get
        Set(ByVal value As Decimal)
            _S4 = value
        End Set
    End Property
    Private _NewStandard As String
    Public Property NewStandard() As String
        Get
            Return _NewStandard
        End Get
        Set(ByVal value As String)
            _NewStandard = value
        End Set
    End Property



End Class


Public Class Careers

    Private Shared pltring As String = WebConfigurationManager.ConnectionStrings("PlString").ConnectionString
    Private Shared constring As String = WebConfigurationManager.ConnectionStrings("ConString").ConnectionString

    Public Function ReadOffice(search As String) As DataTable

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Office WHERE Description LIKE '%' + @s + '%' "
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Public Sub InsertPositions(c As Career)

        Dim con As New SqlConnection(pltring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Plantilla WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", c.Guid.ToString)
        cmd.Parameters.AddWithValue("@ItemNumber", c.ItemNumber.ToString)
        cmd.Parameters.AddWithValue("@Position", c.Position.ToString)
        cmd.Parameters.AddWithValue("@SalaryGrade", c.SalaryGrade)
        cmd.Parameters.AddWithValue("@AuthorizedSalary", c.AuthorizedSalary)
        cmd.Parameters.AddWithValue("@ActualSalary", c.ActualSalary)
        cmd.Parameters.AddWithValue("@Step", c.Steps)
        cmd.Parameters.AddWithValue("@Code", c.Code.ToString)
        cmd.Parameters.AddWithValue("@Type", c.Type.ToString)
        cmd.Parameters.AddWithValue("@Levels", c.Levels.ToString)
        cmd.Parameters.AddWithValue("@PPA", c.PPA.ToString)
        cmd.Parameters.AddWithValue("@isCanceled", c.isCanceled)
        cmd.Parameters.AddWithValue("@isOccupied", c.isOccupied)
        cmd.Parameters.AddWithValue("@Region", c.Region.ToString)
        cmd.Parameters.AddWithValue("@Office", c.Office.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", c.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", c.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", c.CreatedDate)
        cmd.Parameters.AddWithValue("@UpdatedDate", c.UpdatedDate)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Plantilla SET ItemNumber=@ItemNumber, Position=@Position, SalaryGrade=@SalaryGrade, AuthorizedSalary=@AuthorizedSalary, ActualSalary=@ActualSalary, Step=@Step, Code=@Code, Type=@Type, Levels=@Levels, PPA=@PPA, Region=@Region, Office=@Office, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE Guid=@Guid "
            Else
                cmd.CommandText = "INSERT INTO Plantilla(Guid, ItemNumber, Position, SalaryGrade, AuthorizedSalary, ActualSalary, Step, Code, Type, Levels, PPA, isCanceled, isOccupied, Region, Office, CreatedBy, CreatedDate, UpdatedDate) VALUES (@Guid, @ItemNumber, @Position, @SalaryGrade, @AuthorizedSalary, @ActualSalary, @Step, @Code, @Type, @Levels, @PPA, @isCanceled, @isOccupied, @Region, @Office, @CreatedBy, @CreatedDate, @UpdatedDate)"
            End If
            cmd.ExecuteNonQuery()

        End Using



    End Sub

    Public Function ReadPositions(Office As String) As DataTable

        Dim con As New SqlConnection(pltring)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Plantilla WHERE Office=@Office"
        cmd.Parameters.AddWithValue("@Office", Office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function

    Public Function ReadOtherJobs(Office As String) As DataTable

        Dim con As New SqlConnection(pltring)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OtherJobs WHERE Office=@Office"
        cmd.Parameters.AddWithValue("@Office", Office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Function ReadPlantilla(id As String) As Career

        Dim con As New SqlConnection(pltring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Plantilla WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", id.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Career

            While reader.Read
                c.Guid = reader("Guid").ToString
                c.ItemNumber = reader("ItemNumber").ToString
                c.Position = reader("Position").ToString
                c.SalaryGrade = reader("SalaryGrade").ToString
                c.AuthorizedSalary = reader("AuthorizedSalary").ToString
                c.ActualSalary = reader("ActualSalary").ToString
                c.Steps = reader("Step").ToString
                c.Code = reader("Code").ToString
                c.Type = reader("Type").ToString
                c.Levels = reader("Levels").ToString
                c.PPA = reader("PPA").ToString
                c.isCanceled = reader("isCanceled").ToString
                c.isOccupied = reader("isOccupied").ToString
                c.Region = reader("Region").ToString
                c.Office = reader("Office").ToString
                c.CreatedBy = reader("CreatedBy").ToString
                c.CreatedDate = reader("CreatedDate").ToString
                c.UpdatedBy = reader("UpdatedBy").ToString
                c.UpdatedDate = reader("UpdatedDate").ToString

            End While
            reader.Close()

            cmd.CommandText = "SELECT * FROM Description WHERE PlantillaGuid=@PlantillaGuid"
            cmd.Parameters.AddWithValue("@PlantillaGuid", id.ToString)
            reader = cmd.ExecuteReader

            While reader.Read
                c.Description = reader("Description").ToString
            End While

            Return c

        End Using


    End Function




    Public Sub InsertDescription(c As Career)

        Dim con As New SqlConnection(pltring.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Description WHERE PlantillaGuid=@PlantillaGuid"
        cmd.Parameters.AddWithValue("@PlantillaGuid", c.PlantillaGuid)
        cmd.Parameters.AddWithValue("@Description", c.Description)
        cmd.Parameters.AddWithValue("@DatePosted", c.DatePosted)
        cmd.Parameters.AddWithValue("@CreatedBy", c.CreatedBy)
        cmd.Parameters.AddWithValue("@CreatedDate", c.CreatedDate)
        cmd.Parameters.AddWithValue("@UpdatedBy", c.UpdatedBy)
        cmd.Parameters.AddWithValue("@UpdatedDate", c.UpdatedDate)


        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Description SET Description=@Description, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE PlantillaGuid=@PlantillaGuid"
            Else
                cmd.CommandText = "INSERT INTO Description(PlantillaGuid, Description, DatePosted, CreatedBy, CreatedDate, UpdatedDate) VALUES (@PlantillaGuid, @Description, @DatePosted, @CreatedBy, @CreatedDate, @UpdatedDate)"

            End If
            cmd.ExecuteNonQuery()
        End Using



    End Sub



    Shared Function StepIncrements() As DataTable

        Dim con As New SqlConnection(pltring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM StepIncrement"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Sub StepIncementBulkUpdate(id As Integer, S1 As Decimal, S2 As Decimal, S3 As Decimal, S4 As Decimal, UpdatedBy As String, UpdatedDate As DateTime)

        Dim con As New SqlConnection(pltring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE StepIncrement SET S1=@S1, S2=@S2, S3=@S3, S4=@S4 WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)
        cmd.Parameters.AddWithValue("@S1", S1)
        cmd.Parameters.AddWithValue("@S2", S2)
        cmd.Parameters.AddWithValue("@S3", S3)
        cmd.Parameters.AddWithValue("@S4", S4)
        cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

        End Using

    End Sub


    Shared Function GetApplicants(PlantillaGuid As String) As DataTable
        Dim con As New SqlConnection(pltring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT (Name + ' ' + LastName) as fullName,* FROM Applicants WHERE PlantillaGuid=@PlantillaGuid AND Marked=1"
        cmd.Parameters.AddWithValue("@PlantillaGuid", PlantillaGuid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using
    End Function


    Shared Function GetLatestOccupier(Guid As String) As Career

        Dim con As New SqlConnection(constring.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Occupiers WHERE Active=1 AND PlantillaGuid=@PlantillaGuid"
        cmd.Parameters.AddWithValue("@PlantillaGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim c As New Career
            While reader.Read

                c.UserGuid = reader("UserGuid").ToString
                c.AppointmentDate = reader("AppointmentDate").ToString
                c.Active = reader("Active").ToString

            End While


            Return c
        End Using

    End Function









End Class
