Imports Microsoft.VisualBasic
Imports System.Data.SqlClient
Imports System.Data
Imports System.Web.Configuration


Public Class ServerName

    Private Shared ConString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    Private _ServerName As String
    Public Property ServerName() As String
        Get
            Return _ServerName
        End Get
        Set(ByVal value As String)
            _ServerName = value
        End Set
    End Property
    Private _IPAddress As String
    Public Property IPAddress() As String
        Get
            Return _IPAddress
        End Get
        Set(ByVal value As String)
            _IPAddress = value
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
    Private _DateAdded As String
    Public Property DateAdded() As String
        Get
            Return _DateAdded
        End Get
        Set(ByVal value As String)
            _DateAdded = value
        End Set
    End Property

    Shared Function ReadServerName() As String

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand("SELECT ServerName FROM ftp_ServerName WHERE Active=1", con)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
        End Using

    End Function






End Class
