Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration


Public Class Reporting

    Private Shared ConString As String = WebConfigurationManager.ConnectionStrings("ConString").ConnectionString

    Shared Function RetrieveEmployeeSize(ByVal search As String, ByVal office As String, regional As String) As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT UsersLedger.FullName, ShirtSize, ShoeSize FROM PersonalDataSheet INNER JOIN UsersLedger ON PersonalDataSheet.UserId=UsersLedger.UserId WHERE RegionalOffice=@RegionalOffice  "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND  (UsersLedger.FullName LIKE  '%' + @s + '%' ) "
        End If
        If Not String.IsNullOrEmpty(office.ToString) Then
            cmd.CommandText += " AND UsersLedger.Office=@Office "
        End If

        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@RegionalOffice", regional.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using


    End Function


End Class
