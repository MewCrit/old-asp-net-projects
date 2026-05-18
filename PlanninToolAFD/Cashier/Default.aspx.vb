Imports System.IO
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Security.Cryptography
Imports System.Web.Configuration
Imports System.Linq
Partial Class Cashier_Default
    Inherits System.Web.UI.Page

    Private Shared ConTring As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString



    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            '   LoadSampleText("e0740110-d79f-433e-9e14-c63fc916bf9f")
        End If


         


    End Sub



    Sub LoadSampleText(guid As String) 
        Dim con As New SqlConnection(ConTring)
        Dim cmd As New SqlCommand 
        cmd.Connection = con
        cmd.CommandText = "SELECT Particulars FROM OfficeObligation  WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)
        Using con
            con.Open() 
            Dim reader As SqlDataReader = cmd.ExecuteReader 
            While reader.Read 
                 
                Dim gets As String = reader("Particulars").ToString
                Dim x As String = String.Empty
                Dim f As String() = gets.Split(" "c).Take(5)
                Dim words As IEnumerable(Of String) = gets.Split().Take(5)
              
                For index As Integer = 0 To f.Length - 1
                    If index < 5 Then
                        x += f(index) + "</Br> "
                    Else
                        x += f(index) + "  "
                    End If
                Next

            End While
            con.Close() 
        End Using 
    End Sub



End Class
