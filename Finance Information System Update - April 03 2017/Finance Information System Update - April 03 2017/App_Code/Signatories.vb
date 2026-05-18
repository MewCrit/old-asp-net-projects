Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class Signatories

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    Private _id As Integer
    Private _guid As String
    Private _Name As String
    Private _Designation As String
    Private _Module As String
    Private _Active As Boolean
    Private _Office As String
    Private _Direction As String
    Private _UpdatedBy As String
    Private _UpdatedDate As String
    Private _CreatedBy As String
    Private _CreatedDate As String
     
    Public Property id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property
    Public Property Guid() As String
        Get
            Return _guid
        End Get
        Set(value As String)
            _guid = value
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
    Public Property Designation() As String
        Get
            Return _Designation
        End Get
        Set(value As String)
            _Designation = value
        End Set
    End Property 
    Public Property Modules() As String
        Get
            Return _Module
        End Get
        Set(value As String)
            _Module = value
        End Set
    End Property 
    Public Property Active() As Boolean
        Get
            Return _Active
        End Get
        Set(value As Boolean)
            _Active = value
        End Set
    End Property
    Public Property Office() As String
        Get
            Return _Office
        End Get
        Set(value As String)
            _Office = value
        End Set
    End Property
    Public Property Direction() As String
        Get
            Return _Direction
        End Get
        Set(value As String)
            _Direction = value
        End Set
    End Property
    Public Property UpdatedBy() As String
        Get
            Return _UpdatedBy
        End Get
        Set(value As String)
            _UpdatedBy = value
        End Set
    End Property
    Public Property UpdatedDate() As String
        Get
            Return _UpdatedDate
        End Get
        Set(value As String)
            _UpdatedDate = value
        End Set
    End Property
    Public Property CreatedBy() As String
        Get
            Return _CreatedBy
        End Get
        Set(value As String)
            _CreatedBy = value
        End Set
    End Property
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(value As String)
            _CreatedDate = value
        End Set
    End Property


    Shared Sub NewSignatory(guid As String, Name As String, Designation As String, Modules As String, Office As String, Direction As String, CreatedBy As String, CreatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficeSignatories(guid, Name, Designation, Modules, office, Direction, CreatedBy, CreatedDate)VALUES(@guid, @Name, @Designation, @Modules, @office, @Direction, @CreatedBy, @CreatedDate)"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Designation", Designation.ToString)
        cmd.Parameters.AddWithValue("@Modules", Modules.ToString)
        cmd.Parameters.AddWithValue("@Direction", Direction.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
         cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Shared Sub EditSignatory(guid As String, Name As String, Designation As String, Direction As String, UpdatedBy As String, UpdatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeSignatories SET Name=@Name, Designation=@Designation,   Direction=@Direction, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Designation", Designation.ToString)
        cmd.Parameters.AddWithValue("@Direction", Direction.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub

     
    Function ReadSignatories(office As String, location As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeSignatories WHERE Modules=@Module AND office=@office"
        cmd.Parameters.AddWithValue("@Module", office.ToString)
        cmd.Parameters.AddWithValue("@office", location.ToString)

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
     
    Shared Sub DeleteSignatory(guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficeSignatories WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function GetSignatoryRight(modulez As String, office As String) As Signatories

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeSignatories WHERE Modules=@Modules  AND office=@office   AND Direction='Right' "
        cmd.Parameters.AddWithValue("@Modules", modulez.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim s As New Signatories
            While reader.Read

                s.Guid = reader("Guid").ToString
                s.Name = reader("Name").ToString
                s.Designation = reader("Designation").ToString


            End While
            Return s
            con.Close()

        End Using


    End Function





    Shared Function GetSignatoryLeft(modulez As String, office As String) As Signatories

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeSignatories WHERE Modules=@Modules  AND office=@office AND Direction='Left' "
        cmd.Parameters.AddWithValue("@Modules", modulez.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim s As New Signatories
            While reader.Read

                s.Guid = reader("Guid").ToString
                s.Name = reader("Name").ToString
                s.Designation = reader("Designation").ToString


            End While
            Return s
            con.Close()

        End Using


    End Function


    Shared Sub InitiateDeactivateRight(office As String, modulez As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeSignatories SET Active=0 WHERE Active='True' AND office=@office AND Modules=@Modules AND Direction='Right'"
        cmd.Parameters.AddWithValue("@office", office.ToString)
        cmd.Parameters.AddWithValue("@Modules", modulez.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub InitiateDeactivateLeft(office As String, modulez As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficeSignatories SET Active=0 WHERE Active='True' AND office=@office AND Modules=@Modules AND Direction='Left'"
        cmd.Parameters.AddWithValue("@office", office.ToString)
        cmd.Parameters.AddWithValue("@Modules", modulez.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    ' Administrator Section

    Function GetAllSignatory() As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeSignatories"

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


    Function GetAllSignatoryLeft(modules As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeSignatories WHERE Direction='Left' AND Modules=@mod AND Office=@Office"
        cmd.Parameters.AddWithValue("@mod", modules.ToString)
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

    Function GetAllSignatoryRight(modules As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeSignatories WHERE Direction='Right' AND Modules=@mod AND Office=@Office"
        cmd.Parameters.AddWithValue("@mod", modules.ToString)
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

 



End Class
