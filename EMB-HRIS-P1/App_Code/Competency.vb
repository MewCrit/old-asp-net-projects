Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class Competency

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

    Private _Code As String
    Public Property Code() As String
        Get
            Return _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property

    Private _Competency As String
    Public Property Competency() As String
        Get
            Return _Competency
        End Get
        Set(ByVal value As String)
            _Competency = value
        End Set
    End Property
    Private _Definition As String
    Public Property Definition() As String
        Get
            Return _Definition
        End Get
        Set(ByVal value As String)
            _Definition = value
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

    Private _isActive As Boolean
    Public Property isActive() As Boolean
        Get
            Return _isActive
        End Get
        Set(ByVal value As Boolean)
            _isActive = value
        End Set
    End Property

    Private _CompetencyType As String
    Public Property CompetencyType() As String
        Get
            Return _CompetencyType
        End Get
        Set(ByVal value As String)
            _CompetencyType = value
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

    Private _Basic As String
    Public Property Basic() As String
        Get
            Return _Basic
        End Get
        Set(ByVal value As String)
            _Basic = value
        End Set
    End Property
    Private _Intermediate As String
    Public Property Intermediate() As String
        Get
            Return _Intermediate
        End Get
        Set(ByVal value As String)
            _Intermediate = value
        End Set
    End Property
    Private _Advance As String
    Public Property Advance() As String
        Get
            Return _Advance
        End Get
        Set(ByVal value As String)
            _Advance = value
        End Set
    End Property
    Private _Superior As String
    Public Property Superior() As String
        Get
            Return _Superior
        End Get
        Set(ByVal value As String)
            _Superior = value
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


    Private _CompetentGuid As String
    Public Property CompetentGuid() As String
        Get
            Return _CompetentGuid
        End Get
        Set(ByVal value As String)
            _CompetentGuid = value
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
    Private _CoreDescription As String
    Public Property CoreDescription() As String
        Get
            Return _CoreDescription
        End Get
        Set(ByVal value As String)
            _CoreDescription = value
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

    Private _Indicators As String
    Public Property Indicators() As String
        Get
            Return _Indicators
        End Get
        Set(ByVal value As String)
            _Indicators = value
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

    Private _OtherCompetencyGuid As String
    Public Property OtherCompetencyGuid() As String
        Get
            Return _OtherCompetencyGuid
        End Get
        Set(ByVal value As String)
            _OtherCompetencyGuid = value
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


    Private _Grade As String
    Public Property Grade() As String
        Get
            Return _Grade
        End Get
        Set(ByVal value As String)
            _Grade = value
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


    Private _CompetencyGuid As String
    Public Property CompetencyGuid() As String
        Get
            Return _CompetencyGuid
        End Get
        Set(ByVal value As String)
            _CompetencyGuid = value
        End Set
    End Property


End Class



Public Class CompetencyRepositories

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("PlString").ConnectionString


    Public Function ReadCompetency(office As String, search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Competency WHERE isActive=1 AND RegionalOffice=@RegionalOffice AND Code LIKE '%' + @s +'%' AND Competency LIKE '%'+ @s +'%' "
        cmd.Parameters.AddWithValue("@RegionalOffice", office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt

        End Using

    End Function


    Public Sub InsertCompetency(c As Competency)

        Dim con As New SqlConnection(conString.ToString())
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Competency WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", c.Guid)
        cmd.Parameters.AddWithValue("@Code", c.Code)
        cmd.Parameters.AddWithValue("@Competency", c.Competency)
        cmd.Parameters.AddWithValue("@Definition", c.Definition)
        cmd.Parameters.AddWithValue("@Office", c.Office)
        cmd.Parameters.AddWithValue("@RegionalOffice", c.RegionalOffice)
        cmd.Parameters.AddWithValue("@CompetencyType", c.CompetencyType)
        cmd.Parameters.AddWithValue("@Basic", c.Basic)
        cmd.Parameters.AddWithValue("@Intermediate", c.Intermediate)
        cmd.Parameters.AddWithValue("@Advance", c.Advance)
        cmd.Parameters.AddWithValue("@Superior", c.Superior)
        cmd.Parameters.AddWithValue("@CreatedBy", c.CreatedBy)
        cmd.Parameters.AddWithValue("@CreatedDate", c.CreatedDate)
        cmd.Parameters.AddWithValue("@UpdatedBy", c.UpdatedBy)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then

                cmd.CommandText = "UPDATE Competency SET Code=@Code, Definition=@Definition, Office=@Office, CompetencyType=@CompetencyType, Basic=@Basic, Intermediate=@Intermediate, Advance=@Advance, Superior=@Superior, UpdatedBy=@UpdatedBy WHERE Guid=@Guid"
            Else
                cmd.CommandText = "INSERT INTO Competency(Guid, Code, Competency, Definition, Office, isActive, Basic, Intermediate, Advance, Superior, CompetencyType, RegionalOffice, CreatedBy, CreatedDate, UpdatedDate) VALUES (@Guid, @Code, @Competency, @Definition, @Office, 1, @Basic, @Intermediate, @Advance, @Superior, @CompetencyType, @RegionalOffice, @CreatedBy, @CreatedDate, getdate())"

            End If
            cmd.ExecuteNonQuery()

        End Using

    End Sub



    Shared Sub DeleteCompetency(id As Integer)

        Dim con As New SqlConnection(conString.ToString())
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Competency WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

        End Using

    End Sub


    Shared Function CompetencyProfile(guid As String) As Competency

        Dim c As New Competency

        Dim con As New SqlConnection(conString.ToString())
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Competency WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read

                c.Guid = reader("Guid").ToString
                c.Code = reader("Code").ToString
                c.Competency = reader("Competency").ToString
                c.Definition = reader("Definition").ToString
                c.Office = reader("Office").ToString
                c.RegionalOffice = reader("RegionalOffice").ToString
                c.Basic = reader("Basic").ToString
                c.Intermediate = reader("Intermediate").ToString
                c.Advance = reader("Advance").ToString
                c.Superior = reader("Superior").ToString
                c.CreatedBy = reader("CreatedBy").ToString
                c.CreatedDate = reader("CreatedDate").ToString

            End While
            Return c
        End Using

    End Function





    Sub InsertIndicator(c As Competency)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Indicators(CompetencyGuid, Levels, Indicators, CreatedBy, CreatedDate, UpdatedDate) VALUES (@CompetencyGuid, @Levels, @Indicators, @CreatedBy, @CreatedDate, getdate())"
        cmd.Parameters.AddWithValue("@CompetencyGuid", c.CompetentGuid)
        cmd.Parameters.AddWithValue("@Levels", c.Levels)
        cmd.Parameters.AddWithValue("@Indicators", c.Indicators)
        cmd.Parameters.AddWithValue("@CreatedBy", c.CreatedBy)
        cmd.Parameters.AddWithValue("@CreatedDate", c.CreatedDate)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

        End Using
    End Sub


    Shared Function ReadIndicator(Guid As String, Levels As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Indicators WHERE CompetencyGuid=@CompetencyGuid AND Levels=@Levels "
        cmd.Parameters.AddWithValue("@CompetencyGuid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Levels", Levels.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Sub DeleteIndicator(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Indicators WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Shared Sub DeleteCompetency(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Competency WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub



    Public Sub InsertOtherCompetency(c As Competency)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OtherCompetency(Guid, Type, Code, Description, CreatedDate, CreatedBy) VALUES(@Guid, @Type, @Code, @Description, @CreatedDate, @CreatedBy)"

        cmd.Parameters.AddWithValue("@Guid", c.Guid)
        cmd.Parameters.AddWithValue("@Type", c.Type)
        cmd.Parameters.AddWithValue("@Code", c.Code)
        cmd.Parameters.AddWithValue("@Description", c.Description)
        cmd.Parameters.AddWithValue("@CreatedDate", c.CreatedDate)
        cmd.Parameters.AddWithValue("@CreatedBy", c.CreatedBy)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Shared Function ReadOtherCompetencies(types As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OtherCompetency WHERE Type=@Type ORDER BY Code "
        cmd.Parameters.AddWithValue("@Type", types.ToString)

        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt

        End Using

    End Function



    Shared Sub DeleteOtherCompetencies(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OtherCompetency WHERE Guid=@Guid "
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Shared Function ReadOffice(region As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DISTINCT Office FROM Plantilla WHERE Region=@Region ORDER BY Office "
        cmd.Parameters.AddWithValue("@Region", region.ToString)

        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt

        End Using

    End Function


    Shared Function ReadCareers(office As String, region As String) As DataTable

        Dim dt As New DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Plantilla WHERE Office=@Office AND Region=@Region ORDER BY SalaryGrade DESC"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Region", region.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Function ReadComptency(region As String) As DataTable


        Dim dt As New DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT Code, (Code + ' - ' + Competency) as Description FROM Competency WHERE RegionalOffice=@Region ORDER BY Code"
        cmd.Parameters.AddWithValue("@Region", region.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Sub InsertGrade(c As Competency, type As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        Using con
            con.Open()

            Select Case type.ToLower
                Case "function"

                    cmd.CommandText = "INSERT INTO PlantillaCompetency (PlantillaGuid, CompetencyGuid, Code, Grade, Office) VALUES (@PlantillaGuid, @CompetencyGuid, @Code, @Grade, @Office) "

                    cmd.Parameters.AddWithValue("@PlantillaGuid", c.PlantillaGuid.ToString)
                    cmd.Parameters.AddWithValue("@CompetencyGuid", c.CompetencyGuid.ToString)
                    cmd.Parameters.AddWithValue("@Code", c.Code.ToString)
                    cmd.Parameters.AddWithValue("@Grade", c.Grade.ToString)
                    cmd.Parameters.AddWithValue("@Office", c.Office.ToString)

                Case "other"

                    cmd.CommandText = "INSERT INTO PlantillaOtherCompetency (PlantillaGuid, OtherCompetencyGuid, Grade ) VALUES (@PlantillaGuid, @OtherCompetencyGuid, @Grade ) "

                    cmd.Parameters.AddWithValue("@PlantillaGuid", c.PlantillaGuid.ToString)
                    cmd.Parameters.AddWithValue("@OtherCompetencyGuid", c.OtherCompetencyGuid.ToString)
                    cmd.Parameters.AddWithValue("@Grade", c.Grade.ToString)

            End Select

            cmd.ExecuteNonQuery()
        End Using


    End Sub


    Sub InsertCompetencyOffice(c As Competency)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeCompetency(Code, Office ) VALUES (@Code, @Office )"

        cmd.Parameters.AddWithValue("@Code", c.Code)
        cmd.Parameters.AddWithValue("@Office", c.Office.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Shared Function ReadCompetencyOffice(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Competency INNER JOIN OfficeCompetency ON Competency.Code=OfficeCompetency.Code WHERE OfficeCompetency.Office=@Office"
        cmd.Parameters.AddWithValue("@Office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function

    Public Sub InsertCode(c As Competency)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO PlantillaCompetency(PlantillaGuid, Code )  VALUES(@PlantillaGuid, @Code )"
        cmd.Parameters.AddWithValue("@PlantillaGuid", c.PlantillaGuid)
        cmd.Parameters.AddWithValue("@Code", c.Code)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Shared Function ReadplantillaCompetency(guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM PlantillaCompetency WHERE PlantillaGuid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using


    End Function


    Sub GradeCompetency(c As Competency)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE PlantillaCompetency SET Grade=@Grade WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", c.id)
        cmd.Parameters.AddWithValue("@Grade", c.Grade)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Public Sub InsertCareerOtherCompetency(c As Competency)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO PlantillaOtherCompetency(PlantillaGuid, Code) VALUES (@PlantillaGuid, @Code)"
        cmd.Parameters.AddWithValue("@PlantillaGuid", c.PlantillaGuid)
        cmd.Parameters.AddWithValue("@Code", c.Code)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub






End Class