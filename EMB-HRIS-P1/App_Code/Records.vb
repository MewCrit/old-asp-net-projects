Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.IO

Public Class Records

    ' EMB-HRIS
    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ToString
    ' EMB-Inventory
    Private Shared invString As String = WebConfigurationManager.ConnectionStrings("InvString").ConnectionString



    '' Office Record '''

    Shared Sub NewOffice(OfficeCode As String, Description As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Office(OfficeCode, Description) VALUES(@OfficeCode, @Description)"
        cmd.Parameters.AddWithValue("@OfficeCode", OfficeCode.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub InsertRegionalOffice(Regional As String, description As String, DateAdded As String, AddedBy As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO RegionalOffices(Regional, Description, DateAdded, AddedBy) VALUES (@Regional, @Description, @DateAdded, @AddedBy)"
        cmd.Parameters.AddWithValue("@Regional", Regional.ToString)
        cmd.Parameters.AddWithValue("@Description", description.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)
        cmd.Parameters.AddWithValue("@AddedBy", AddedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub




    Shared Sub DeleteOffice(ByVal id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Office WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DeleteRegionalOffice(ByVal id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM RegionalOffices WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function ViewOffice() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Office ORDER BY OfficeCode"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function


    Shared Function ViewRegionalOffice() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RegionalOffices ORDER BY Regional"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function



    ''' Appointment '''

    Shared Sub NewAppointment(Appointment As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO AppointmentStatus(Appointment ) VALUES(@Appointment)"
        cmd.Parameters.AddWithValue("@Appointment", Appointment.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteAppointment(ByVal id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM AppointmentStatus WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function ViewAppointment() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM AppointmentStatus ORDER BY Appointment"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function



    ' PDS Versions

    Shared Sub InsertPDSVerion(PDSVersion As String, UseVerion As Boolean, FilePath As String, FileSize As String, DateAdded As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO PDSVersions(PDSVersion, UseVerion, FilePath, FileSize, DateAdded) VALUES (@PDSVersion, @UseVerion, @FilePath, @FileSize, @DateAdded)"
        cmd.Parameters.AddWithValue("@PDSVersion", PDSVersion.ToString)
        cmd.Parameters.AddWithValue("@UseVerion", UseVerion)
        cmd.Parameters.AddWithValue("@FilePath", FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", FileSize.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub


    Shared Function ReadPDSVersions() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM PDSVersions "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Sub RemoveVersion(id As Integer)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con

        Using con
            con.Open()
            cmd.CommandText = "DELETE FROM PDSVersions WHERE id=@id"
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub



    Shared Sub SetActivePDSVerion(id As Integer, Active As Boolean)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con

        Using con
            con.Open()
            cmd.CommandText = "UPDATE PDSVersions SET UseVerion=0"
            cmd.CommandText = "UPDATE PDSVersions SET UseVerion=@UseVerion WHERE id=@id"
            cmd.Parameters.AddWithValue("@id", id)
            cmd.Parameters.AddWithValue("@UseVerion", Active)
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub


    Shared Function ActiveVersion() As String
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

            cmd.Connection = con
            cmd.CommandText = "SELECT PDSVersion FROM PDSVersions WHERE UseVerion=1"

            Using con
                con.Open()
                Return cmd.ExecuteScalar.ToString
                con.Close()

            End Using


    End Function


    Public Shared Function CheckFileType(ByVal xs As String) As Boolean
        Dim ext As String = Path.GetExtension(xs)
        Select Case ext.ToLower()
            Case ".xls"
                Return True
            Case ".xlsx"
                Return True
            Case Else
                Return False
        End Select
    End Function



    ' Property Inverntory

    Shared Sub InsertNewFile(Attachment As String, FileName As String, FileSize As String, Description As String, DateUploaded As String, UploadedBy As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Attachments(Attachment, FileName, FileSize, Description, DateUploaded, UploadedBy) VALUES(@Attachment, @FileName, @FileSize, @Description, @DateUploaded, @UploadedBy)"

        cmd.Parameters.AddWithValue("@Attachment", Attachment.ToString)
        cmd.Parameters.AddWithValue("@FileName", FileName.ToString)
        cmd.Parameters.AddWithValue("@FileSize", FileSize.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", DateUploaded.ToString)
        cmd.Parameters.AddWithValue("@UploadedBy", UploadedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteFile(id As Integer)
        Dim con As New SqlConnection(invString.ToString)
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


    Shared Function GetAttachments() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Attachments"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Public Shared Function PropertyCheckFileType(ByVal xs As String) As Boolean
        Dim ext As String = Path.GetExtension(xs)
        Select Case ext.ToLower()
            Case ".pdf"
                Return True
            Case Else
                Return False
        End Select
    End Function



    Shared Sub InsertAccountCodes(AccountCode As String, Description As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO AccountCodes( AccountCode, Description) VALUES( @AccountCode, @Description)"

        cmd.Parameters.AddWithValue("@AccountCode", AccountCode.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteAccountCodes(id As Integer)
        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM AccountCodes WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function GetAccountCodes() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM AccountCodes"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function




    Shared Sub InsertStatus(Status As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Status(Status) VALUES(@Status)"

        cmd.Parameters.AddWithValue("@Status", Status.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteStatus(id As Integer)
        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Status WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function GetStatus() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Status"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function





    Shared Sub InsertOtherStatus(OtherStatuses As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OtherStatuses(OtherStatuses) VALUES(@OtherStatuses)"

        cmd.Parameters.AddWithValue("@OtherStatuses", OtherStatuses.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteOtherStatus(id As Integer)
        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OtherStatuses WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function GetOtherStatus() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OtherStatuses"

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
