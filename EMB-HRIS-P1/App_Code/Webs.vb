Imports System.Data.SqlClient
Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
<System.Web.Script.Services.ScriptService()>
<WebService(Namespace:="http://tempuri.org/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Public Class Webs
    Inherits System.Web.Services.WebService

    <WebMethod()>
    Public Function GetEmployees(ByVal prefixText As String, ByVal count As Integer) As List(Of String)
        Dim con As New SqlConnection
        con.ConnectionString = ConfigurationManager.ConnectionStrings("conString").ConnectionString
        Dim cmd As SqlCommand = New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "select FullName from UsersLedger inner join UserPhoto on UsersLedger.UserID=UserPhoto.UserID where  FullName like @s + '%'"
        cmd.Parameters.AddWithValue("@s", prefixText)
        Dim emp As List(Of String) = New List(Of String)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read
                emp.Add(reader("FullName").ToString)
            End While
            con.Close()
        End Using
        Return emp
    End Function





End Class