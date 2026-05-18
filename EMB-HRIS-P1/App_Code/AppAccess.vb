Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web
Imports System.Web.Profile
Imports System.Security.Cryptography
Imports System.IO

Public Class AppAccess


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString


    Private _Dotx As String = "Dotx"
    Public Property Dotx As String
        Get
            Return _Dotx
        End Get
        Set(value As String)
            value = Dotx
        End Set
    End Property


    Private _Property As String = "Property"
    Public Property Propertys As String
        Get
            Return _Property
        End Get
        Set(value As String)
            value = _Property
        End Set
    End Property


    Private _EM As String = "Event"
    Public Property EM As String
        Get
            Return _EM
        End Get
        Set(value As String)
            value = _EM
        End Set
    End Property


    Private _Payroll As String = "Payroll"
    Public Property Payroll As String
        Get
            Return _Payroll
        End Get
        Set(value As String)
            value = _Payroll
        End Set
    End Property

    ' Application Access

    Shared Function ApplicationAccess(guid As String, app As String) As Integer
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccessLevel FROM aspnet_ModuleAccess WHERE UserId=@UserID AND Application=@Application"

        cmd.Parameters.AddWithValue("@UserID", guid.ToString)
        cmd.Parameters.AddWithValue("@Application", app.ToString)

        Using con
            con.Open()
            Return CType(cmd.ExecuteScalar(), Integer)
            con.Close()
        End Using
    End Function


    Shared Sub InsertApplicationAccess(UserID As String, App As String, AccessLevel As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO aspnet_ModuleAccess(UserId, Application, Modules, AccessLevel) VALUES(@UserId, @Application, @Modules, @AccessLevel)"
        cmd.Parameters.AddWithValue("@UserId", UserID.ToString)
        cmd.Parameters.AddWithValue("@Application", App.ToString)
        cmd.Parameters.AddWithValue("@AccessLevel", AccessLevel.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



End Class
