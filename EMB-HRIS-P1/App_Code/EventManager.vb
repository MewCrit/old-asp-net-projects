Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.IO



Public Class EventConnection
    Public Shared ConString As String = WebConfigurationManager.ConnectionStrings("EvmString").ConnectionString
    Public Shared pdsString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

End Class


Public Class EventManager

    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property
    Private _EventName As String
    Public Property EventName() As String
        Get
            Return _EventName
        End Get
        Set(ByVal value As String)
            _EventName = value
        End Set
    End Property
    Private _EventCategory As String
    Public Property EventCategory() As String
        Get
            Return _EventCategory
        End Get
        Set(ByVal value As String)
            _EventCategory = value
        End Set
    End Property
    Private _EventReferenceNo As String
    Public Property EventReferenceNo() As String
        Get
            Return _EventReferenceNo
        End Get
        Set(ByVal value As String)
            _EventReferenceNo = value
        End Set
    End Property
    Private _Lock As Boolean
    Public Property Lock() As Boolean
        Get
            Return _Lock
        End Get
        Set(ByVal value As Boolean)
            _Lock = value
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
    Private _Status As String
    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal value As String)
            _Status = value
        End Set
    End Property
    Private _CreatedDate As String
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As String)
            _CreatedDate = value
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
    Private _UpdatedDate As String
    Public Property UpdatedDate() As String
        Get
            Return _UpdatedDate
        End Get
        Set(ByVal value As String)
            _UpdatedDate = value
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
    Private _Post As Boolean
    Public Property Post() As Boolean
        Get
            Return _Post
        End Get
        Set(ByVal value As Boolean)
            _Post = value
        End Set
    End Property

    Sub Create(em As EventManager)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Event WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", em.Guid.ToString)

        cmd.Parameters.AddWithValue("@EventName", em.EventName.ToString)
        cmd.Parameters.AddWithValue("@EventCategory", em.EventCategory.ToString)
        cmd.Parameters.AddWithValue("@EventReferenceNo", em.EventReferenceNo.ToString)
        cmd.Parameters.AddWithValue("@Status", em.Status.ToString)
        cmd.Parameters.AddWithValue("@Office", em.Office.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", em.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", em.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", em.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", em.UpdatedBy.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE Event SET EventName=@EventName, EventCategory=@EventCategory, EventReferenceNo=@EventReferenceNo, Lock=0, Status=@Status, UpdatedDate=@UpdatedDate, UpdatedBy=@UpdatedBy WHERE Guid=@Guid "
            Else
                cmd.CommandText = "INSERT INTO Event(Guid, EventName, EventCategory, EventReferenceNo, Lock, Status, Office, CreatedDate, CreatedBy, Post) VALUES(@Guid, @EventName, @EventCategory, @EventReferenceNo, 0, @Status, @Office, @CreatedDate, @CreatedBy, 0) "
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub Delete(id As Integer)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Event WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function Read(EventGuid As String) As EventManager

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Event WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", EventGuid.ToString)

        Using con

            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim em As New EventManager
            While reader.Read

                em.Guid = reader("Guid").ToString
                em.EventName = reader("EventName").ToString
                em.EventCategory = reader("EventCategory").ToString
                em.EventReferenceNo = reader("EventReferenceNo").ToString
                em.Lock = reader("Lock").ToString
                em.Status = reader("Status").ToString
                em.Post = reader("Post")
                em.Office = reader("Office").ToString
                em.CreatedDate = reader("CreatedDate").ToString
                em.CreatedBy = reader("CreatedBy").ToString
                em.UpdatedDate = reader("UpdatedDate").ToString
                em.UpdatedBy = reader("UpdatedBy").ToString

            End While

            Return em
            con.Close()

        End Using

    End Function




End Class


Public Class EventCodes

    Shared Function EventReferenceCode() As String

        Dim em As String = "1234567890QWERTYUIOPASDFGHJKLZXCVBNM"
        Dim length As Integer = 7
        Dim code As String = String.Empty
        For i As Integer = 0 To length - 1

            Dim cr As String = String.Empty
            Do
                Dim index As Integer = New Random().Next(0, em.Length)
                cr = em.ToCharArray()(index).ToString()
            Loop While code.IndexOf(cr) <> -1
            code += cr
        Next

        Return code

    End Function

End Class


Public Class EventDetails

    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property
    Private _EventGuid As String
    Public Property EventGuid() As String
        Get
            Return _EventGuid
        End Get
        Set(ByVal value As String)
            _EventGuid = value
        End Set
    End Property
    Private _StartingDate As String
    Public Property StartingDate() As String
        Get
            Return _StartingDate
        End Get
        Set(ByVal value As String)
            _StartingDate = value
        End Set
    End Property
    Private _EndingDate As String
    Public Property EndingDate() As String
        Get
            Return _EndingDate
        End Get
        Set(ByVal value As String)
            _EndingDate = value
        End Set
    End Property
    Private _Duration As Integer
    Public Property Duration() As Integer
        Get
            Return _Duration
        End Get
        Set(ByVal value As Integer)
            _Duration = value
        End Set
    End Property
    Private _Host As String
    Public Property Host() As String
        Get
            Return _Host
        End Get
        Set(ByVal value As String)
            _Host = value
        End Set
    End Property
    Private _HostOffice As String
    Public Property HostOffice() As String
        Get
            Return _HostOffice
        End Get
        Set(ByVal value As String)
            _HostOffice = value
        End Set
    End Property
    Private _Venue As String
    Public Property Venue() As String
        Get
            Return _Venue
        End Get
        Set(ByVal value As String)
            _Venue = value
        End Set
    End Property
    Private _Address As String
    Public Property Address() As String
        Get
            Return _Address
        End Get
        Set(ByVal value As String)
            _Address = value
        End Set
    End Property
    Private _Latitude As Decimal
    Public Property Latitude() As Decimal
        Get
            Return _Latitude
        End Get
        Set(ByVal value As Decimal)
            _Latitude = value
        End Set
    End Property
    Private _Longitude As Decimal
    Public Property Longitude() As Decimal
        Get
            Return _Longitude
        End Get
        Set(ByVal value As Decimal)
            _Longitude = value
        End Set
    End Property
    Private _NumberofParticioants As Integer
    Public Property NumberofParticioants() As Integer
        Get
            Return _NumberofParticioants
        End Get
        Set(ByVal value As Integer)
            _NumberofParticioants = value
        End Set
    End Property
    Private _TotalCost As Decimal
    Public Property TotalCost() As Decimal
        Get
            Return _TotalCost
        End Get
        Set(ByVal value As Decimal)
            _TotalCost = value
        End Set
    End Property
    Private _Remarks As String
    Public Property Remarks() As String
        Get
            Return _Remarks
        End Get
        Set(ByVal value As String)
            _Remarks = value
        End Set
    End Property
    Private _CreatedDate As String
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As String)
            _CreatedDate = value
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
    Private _UpdatedDate As String
    Public Property UpdatedDate() As String
        Get
            Return _UpdatedDate
        End Get
        Set(ByVal value As String)
            _UpdatedDate = value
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
    Private _VenueGuid As String
    Public Property VenueGuid() As String
        Get
            Return _VenueGuid
        End Get
        Set(ByVal value As String)
            _VenueGuid = value
        End Set
    End Property


    Sub Create(ed As EventDetails)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM EventDetails WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@Guid", ed.Guid.ToString)
        cmd.Parameters.AddWithValue("@EventGuid", ed.EventGuid.ToString)
        cmd.Parameters.AddWithValue("@StartingDate", ed.StartingDate.ToString)
        cmd.Parameters.AddWithValue("@EndingDate", ed.EndingDate.ToString)
        cmd.Parameters.AddWithValue("@Duration", ed.Duration)
        cmd.Parameters.AddWithValue("@Host", ed.Host.ToString)
        cmd.Parameters.AddWithValue("@HostOffice", ed.HostOffice.ToString)
        cmd.Parameters.AddWithValue("@Venue", ed.Venue.ToString)
        cmd.Parameters.AddWithValue("@Address", ed.Address.ToString)
        cmd.Parameters.AddWithValue("@Latitude", ed.Latitude)
        cmd.Parameters.AddWithValue("@Longitude", ed.Longitude)
        cmd.Parameters.AddWithValue("@NumberofParticioants", ed.NumberofParticioants)
        cmd.Parameters.AddWithValue("@TotalCost", ed.TotalCost)
        cmd.Parameters.AddWithValue("@Remarks", ed.Remarks.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", ed.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", ed.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@EditedDate", ed.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@EditedBy", ed.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@VenueGuid", ed.VenueGuid.ToString)


        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE EventDetails SET StartingDate=@StartingDate, EndingDate=@EndingDate, Duration=@Duration, Host=@Host, HostOffice=@HostOffice, Venue=@Venue, Address=@Address, Latitude=@Latitude, Longitude=@Longitude, NumberofParticioants=@NumberofParticioants, TotalCost=@TotalCost, Remarks=@Remarks, EditedDate=@EditedDate, EditedBy=@EditedBy, VenueGuid=@VenueGuid WHERE EventGuid=@EventGuid"
            Else
                cmd.CommandText = "INSERT INTO EventDetails(Guid, EventGuid, StartingDate, EndingDate, Duration, Host, HostOffice, Venue, Address, Latitude, Longitude, NumberofParticioants, TotalCost, Remarks, CreatedBy, CreatedDate, VenueGuid) VALUES(@Guid, @EventGuid, @StartingDate, @EndingDate, @Duration, @Host, @HostOffice, @Venue, @Address, @Latitude, @Longitude, @NumberofParticioants, @TotalCost, @Remarks, @CreatedBy, @CreatedDate, @VenueGuid)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function Read(EventGuid As String) As EventDetails

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM EventDetails WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)

        Using con

            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim ed As New EventDetails
            While reader.Read

                ed.EventGuid = reader("EventGuid").ToString
                ed.StartingDate = reader("StartingDate").ToString
                ed.EndingDate = reader("EndingDate").ToString
                ed.Duration = reader("Duration")
                ed.Host = reader("Host").ToString
                ed.HostOffice = reader("HostOffice").ToString
                ed.Venue = reader("Venue").ToString
                ed.Address = reader("Address").ToString
                ed.Latitude = reader("Latitude").ToString
                ed.Longitude = reader("Longitude").ToString
                ed.NumberofParticioants = reader("NumberofParticioants")
                ed.TotalCost = reader("TotalCost").ToString
                ed.Remarks = reader("Remarks").ToString
                ed.CreatedBy = reader("CreatedBy").ToString
                ed.CreatedDate = reader("CreatedDate").ToString
                ed.UpdatedDate = reader("EditedDate").ToString
                ed.UpdatedBy = reader("EditedBy").ToString

            End While

            Return ed
            con.Close()

        End Using

    End Function


End Class

Public Class EventBanner

    Private _EventGuid As String
    Public Property EventGuid() As String
        Get
            Return _EventGuid
        End Get
        Set(ByVal value As String)
            _EventGuid = value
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


    Sub Upload(eb As EventBanner)
        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM EventBanner WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", eb.EventGuid.ToString)
        cmd.Parameters.AddWithValue("@FileName", eb.FileName.ToString)
        cmd.Parameters.AddWithValue("@FileSize", eb.FileSize.ToString)
        cmd.Parameters.AddWithValue("@FilePath", eb.FilePath.ToString)
        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE EventBanner SET FileName=@FileName, FileSize=@FileSize, FilePath=@FilePath WHERE EventGuid=@EventGuid"
            Else
                cmd.CommandText = "INSERT INTO EventBanner(EventGuid, FileName, FileSize, FilePath)VALUES(@EventGuid, @FileName, @FileSize, @FilePath)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
    End Sub

    Shared Sub Delete(id As Integer)
        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM EventBanner WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
    End Sub

    Shared Function FileType(fp As String) As Boolean
        Dim pp As String = Path.GetExtension(fp)
        Select Case pp.ToLower
            Case ".jpg"
                Return True
            Case ".png"
                Return True
            Case Else
                Return False
        End Select
    End Function

    Shared Function Read(EventGuid As String) As EventBanner

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM EventBanner WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)

        Using con

            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim eb As New EventBanner
            While reader.Read

                eb.EventGuid = reader("EventGuid").ToString
                eb.FilePath = reader("FilePath").ToString
            End While

            Return eb
            con.Close()

        End Using

    End Function

End Class

Public Class EventParticipants


    Shared Sub Insert(Guid As String, UserId As String, EventGuid As String, Name As String, Designation As String, Office As String, Email As String, Contact As String, isAttended As Boolean, ReasonsofAttending As String, DateAdded As String, AddedBy As String)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO EventParticipants(Guid, UserId, EventGuid, Name, Designation, Office, Email, Contact, isAttended, ReasonsofAttending, DateAdded, AddedBy) VALUES (@Guid, @UserId, @EventGuid, @Name, @Designation, @Office, @Email, @Contact, @isAttended, @ReasonsofAttending, @DateAdded, @AddedBy)"

        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@Designation", Designation.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Email", Email.ToString)
        cmd.Parameters.AddWithValue("@Contact", Contact.ToString)
        cmd.Parameters.AddWithValue("@isAttended", isAttended)
        cmd.Parameters.AddWithValue("@ReasonsofAttending", ReasonsofAttending.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)
        cmd.Parameters.AddWithValue("@AddedBy", AddedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteParticipant(id As Integer)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM EventParticipants WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function Read(EventGuid As String) As DataTable

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM EventParticipants WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)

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

Public Class EventStatuses

    Shared Sub Create(EventGuid As String, Status As String, Remarks As String, CreatedDate As String, CreatedBy As String)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO EventStatus(EventGuid, Status, Remarks, CreatedDate, CreatedBy ) VALUES(@EventGuid, @Status, @Remarks, @CreatedDate, @CreatedBy)"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)
        cmd.Parameters.AddWithValue("@Status", Status.ToString)
        cmd.Parameters.AddWithValue("@Remarks", Remarks.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub Delete(id As Integer)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM EventStatus WHERE id=@id"
        cmd.Parameters.AddWithValue("@EventGuid", id.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
    End Sub

    Shared Function Read(EventGuid As String) As DataTable
        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM EventStatus WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)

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

Public Class EventAttachments

    Private _EventGuid As String
    Public Property EventGuid() As String
        Get
            Return _EventGuid
        End Get
        Set(ByVal value As String)
            _EventGuid = value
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
    Private _FilePath As String
    Public Property FilePath() As String
        Get
            Return _FilePath
        End Get
        Set(ByVal value As String)
            _FilePath = value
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
    Private _FileType As String
    Public Property FileType() As String
        Get
            Return _FileType
        End Get
        Set(ByVal value As String)
            _FileType = value
        End Set
    End Property
    Private _DateUploaded As String
    Public Property DateUploaded() As String
        Get
            Return _DateUploaded
        End Get
        Set(ByVal value As String)
            _DateUploaded = value
        End Set
    End Property
    Private _UploadedBy As String
    Public Property UploadedBy() As String
        Get
            Return _UploadedBy
        End Get
        Set(ByVal value As String)
            _UploadedBy = value
        End Set
    End Property


    Public Sub Upload(ea As EventAttachments)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO EventAttachments(EventGuid, FileName, FilePath, FileSize, FileType, DateUploaded, UploadedBy) VALUES (@EventGuid, @FileName, @FilePath, @FileSize, @FileType, @DateUploaded, @UploadedBy)"
        cmd.Parameters.AddWithValue("@EventGuid", ea.EventGuid.ToString)
        cmd.Parameters.AddWithValue("@FileName", ea.FileName.ToString)
        cmd.Parameters.AddWithValue("@FilePath", ea.FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", ea.FileSize.ToString)
        cmd.Parameters.AddWithValue("@FileType", ea.FileType.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", ea.DateUploaded.ToString)
        cmd.Parameters.AddWithValue("@UploadedBy", ea.UploadedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function CheckPDF(fp As String) As Boolean

        Dim ext As String = Path.GetExtension(fp).ToString

        Select Case ext.ToLower
            Case ".pdf"
                Return True
            Case Else
                Return False
        End Select

    End Function

    Shared Function Read(Guid As String) As DataTable

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM EventAttachments WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", Guid.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function



    Shared Sub Delete(id As Integer)


        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM EventAttachments WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub







End Class

Public Class SpecialEvent


    Private _EventGuid As String
    Public Property EventGuid() As String
        Get
            Return _EventGuid
        End Get
        Set(ByVal value As String)
            _EventGuid = value
        End Set
    End Property

    Private _SpecialEvent As String
    Public Property SpecialEvent() As String
        Get
            Return _SpecialEvent
        End Get
        Set(ByVal value As String)
            _SpecialEvent = value
        End Set
    End Property
    Private _RegistrationStart As String
    Public Property RegistrationStart() As String
        Get
            Return _RegistrationStart
        End Get
        Set(ByVal value As String)
            _RegistrationStart = value
        End Set
    End Property
    Private _RegistrationEnd As String

    Private _MaxParticipants As Integer
    Public Property MaxParticipants() As Integer
        Get
            Return _MaxParticipants
        End Get
        Set(ByVal value As Integer)
            _MaxParticipants = value
        End Set
    End Property
    Public Property RegistrationEnd() As String
        Get
            Return _RegistrationEnd
        End Get
        Set(ByVal value As String)
            _RegistrationEnd = value
        End Set
    End Property
    Private _Remarks As String
    Public Property Remarks() As String
        Get
            Return _Remarks
        End Get
        Set(ByVal value As String)
            _Remarks = value
        End Set
    End Property
    Private _OpenRegistration As Boolean
    Public Property OpenRegistration() As Boolean
        Get
            Return _OpenRegistration
        End Get
        Set(ByVal value As Boolean)
            _OpenRegistration = value
        End Set
    End Property
    Private _AddedBy As String
    Public Property AddedBy() As String
        Get
            Return _AddedBy
        End Get
        Set(ByVal value As String)
            _AddedBy = value
        End Set
    End Property
    Private _AddedDate As String
    Public Property AddedDate() As String
        Get
            Return _AddedDate
        End Get
        Set(ByVal value As String)
            _AddedDate = value
        End Set
    End Property

    Shared Sub Create(EventGuid As String, SpecialEvent As String, RegistrationStart As String, RegistrationEnd As String, MaxParticipants As Integer, Remarks As String, OpenRegistration As Boolean, AddedBy As String, AddedDate As String)

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select COUNT(*) FROM SpecialEvent WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)
        cmd.Parameters.AddWithValue("@SpecialEvent", SpecialEvent.ToString)

        If String.IsNullOrEmpty(Trim(RegistrationStart)) Then
            cmd.Parameters.AddWithValue("@RegistrationStart", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@RegistrationStart", RegistrationStart.ToString)

        End If
        If String.IsNullOrEmpty(Trim(RegistrationEnd)) Then
            cmd.Parameters.AddWithValue("@RegistrationEnd", DBNull.Value)
        Else
            cmd.Parameters.AddWithValue("@RegistrationEnd", RegistrationEnd.ToString)
        End If
        cmd.Parameters.AddWithValue("@MaxParticipants", MaxParticipants.ToString)
        cmd.Parameters.AddWithValue("@Remarks", Remarks.ToString)
        cmd.Parameters.AddWithValue("@OpenRegistration", OpenRegistration)
        cmd.Parameters.AddWithValue("@AddedBy", AddedBy.ToString)
        cmd.Parameters.AddWithValue("@AddedDate", AddedDate.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE SpecialEvent Set SpecialEvent=@SpecialEvent, RegistrationStart=@RegistrationStart, RegistrationEnd=@RegistrationEnd, MaxParticipants=@MaxParticipants, Remarks=@Remarks, OpenRegistration=@OpenRegistration, AddedBy=@AddedBy, AddedDate=@AddedDate WHERE EventGuid=@EventGuid"
            Else
                cmd.CommandText = "INSERT INTO SpecialEvent(EventGuid, SpecialEvent, RegistrationStart, RegistrationEnd, MaxParticipants, Remarks, OpenRegistration, AddedBy, AddedDate) VALUES (@EventGuid, @SpecialEvent, @RegistrationStart, @RegistrationEnd, @MaxParticipants,  @Remarks, @OpenRegistration, @AddedBy, @AddedDate)"
            End If
            cmd.ExecuteNonQuery()

            con.Close()

        End Using


    End Sub

    Shared Function Read(EventGuid As String) As SpecialEvent

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "Select * FROM SpecialEvent WHERE EventGuid=@EventGuid"
        cmd.Parameters.AddWithValue("@EventGuid", EventGuid.ToString)

        Using con

            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim es As New SpecialEvent
            While reader.Read

                es.EventGuid = reader("EventGuid").ToString
                es.SpecialEvent = reader("SpecialEvent").ToString
                es.RegistrationStart = reader("RegistrationStart").ToString
                es.RegistrationEnd = reader("RegistrationEnd").ToString
                es.MaxParticipants = reader("MaxParticipants")
                es.Remarks = reader("Remarks").ToString
                es.OpenRegistration = reader("OpenRegistration")
                es.AddedBy = reader("AddedBy")
                es.AddedDate = reader("AddedDate").ToString

            End While

            Return es
            con.Close()

        End Using

    End Function



    Shared Function ReadSpecialEvent(Office As String, Search As String) As DataTable

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "  SELECT Event.Guid, Event.EventName, Event.EventReferenceNo, Event.EventCategory, Event.Post,  EventDetails.Venue, EventDetails.StartingDate FROM dbo.Event INNER JOIN EventDetails ON Event.Guid=EventDetails.EventGuid   WHERE Event.Office=@Office"
        cmd.CommandText += " AND  EventName LIKE  '%' + @s + '%'  OR  EventReferenceNo LIKE '%' + @s + '%' "
        cmd.CommandText += " ORDER BY EventDetails.StartingDate DESC"

        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@s", Search.ToString)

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

Public Class PublishingEvents


    Shared Function Read() As DataTable

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " Select Event.Guid, Event.EventName, EventDetails.Remarks, EventDetails.CreatedDate, EventBanner.FilePath FROM " &
                          " Event INNER JOIN EventDetails On Event.Guid=EventDetails.EventGuid LEFT JOIN EventBanner On Event.Guid=EventBanner.EventGuid WHERE Event.Post=1 ORDER BY EventDetails.CreatedDate Desc "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Shared Function ReadMyEventsOffice(office As String) As DataTable

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " Select Event.EventName, EventDetails.Remarks, EventDetails.CreatedDate, EventBanner.FilePath FROM " &
                          " Event INNER JOIN EventDetails On Event.Guid=EventDetails.EventGuid LEFT JOIN EventBanner On Event.Guid=EventBanner.EventDetails WHERE  Office=@Office "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function




    Function ReadBirthDays(Months As Integer) As DataTable

        Dim con As New SqlConnection(EventConnection.pdsString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "Select PhotoPath, (Firstname  + ' ' + Surname  ) As Name,  FORMAT(Birthdate, 'MMMM dd') As BirthDay  FROM PersonalDataSheet INNER JOIN UserPhoto ON PersonalDataSheet.UserId=UserPhoto.UserID WHERE DATEPART(MONTH, Birthdate)=@Month ORDER BY Name, BirthDay"
        cmd.Parameters.AddWithValue("@Month", Months)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Sub PublishEvent(Guid As String, Post As Boolean)

        Dim con As New SqlConnection(EventConnection.ConString)
        Dim cmd As New SqlCommand("UPDATE Event SET Post=@Post WHERE Guid=@Guid", con)
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Post", Post)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub




End Class

Public Class Venue

    Public Function ListofVenues() As DataSet

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Venues"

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


    Shared Function IdentifyVenue(VenueName As String) As Boolean

        Dim con As New SqlConnection(EventConnection.ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT @Name FROM Venue"
        cmd.Parameters.AddWithValue("@Name", VenueName.ToString.ToLower())

        Using con
            con.Open()
            Return Boolean.Parse(cmd.ExecuteScalar())
            con.Close()
        End Using


    End Function






End Class


Public Class Calendars







End Class









