Imports Microsoft.VisualBasic
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class FileServers


    Private Shared ConString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    Private _id As Integer
    Public Property id() As Integer
        Get
            Return _id
        End Get
        Set(ByVal value As Integer)
            _id = value
        End Set
    End Property

    Private _ServerName As String
    Public Property ServerName() As String
        Get
            Return _ServerName
        End Get
        Set(ByVal value As String)
            _ServerName = value
        End Set
    End Property

    Private _ipAddress As String
    Public Property IpAddress() As String
        Get
            Return _ipAddress
        End Get
        Set(ByVal value As String)
            _ipAddress = value
        End Set
    End Property

    Private _Domain As String
    Public Property Domain() As String
        Get
            Return _Domain
        End Get
        Set(ByVal value As String)
            _Domain = value
        End Set
    End Property

    Private _FolderName As String
    Public Property FolderName() As String
        Get
            Return _FolderName
        End Get
        Set(ByVal value As String)
            _FolderName = value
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

    Private _DateAdded As String
    Public Property DateAdded() As String
        Get
            Return _DateAdded
        End Get
        Set(ByVal value As String)
            _DateAdded = value
        End Set
    End Property


    Public Sub InsertNewServer(fs As FileServers)

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM ftp_ServerName WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", fs.id)


        cmd.Parameters.AddWithValue("@ids", fs.id)
        cmd.Parameters.AddWithValue("@ServerName", fs.ServerName.ToString)
        cmd.Parameters.AddWithValue("@IPAddress", fs.IpAddress.ToString)
        cmd.Parameters.AddWithValue("@Domain", fs.Domain.ToString)
        cmd.Parameters.AddWithValue("@FolderName", fs.FolderName.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", fs.DateAdded.ToString)



        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then

                cmd.CommandText = "UPDATE ftp_ServerName SET ServerName=@ServerName, IPAddress=@IPAddress, Domain=@Domain, FolderName=@FolderName, Active=@Active, DateAdded=@DateAdded WHERE id=@ids"

            Else

                cmd.CommandText = "INSERT INTO ftp_ServerName(ServerName, IPAddress, Domain, FolderName, Active, DateAdded) VALUES(@ServerName, @IPAddress, @Domain, @FolderName, 0, @DateAdded)"
            End If
            cmd.ExecuteNonQuery()

            con.Close()
        End Using


    End Sub


    Shared Function ViewServers() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand("SELECT * FROM ftp_ServerName", con)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Function FolderPath() As String

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand("SELECT (Domain +  IpAddress + '/' + FolderName + '/') As iisPath FROM ftp_ServerName WHERE Active=1", con)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
        End Using

    End Function







End Class
