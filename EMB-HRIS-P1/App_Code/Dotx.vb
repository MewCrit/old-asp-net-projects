Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.Services
Imports System.IO
Imports System.Configuration
Imports System.Drawing
Imports System.Drawing.Image
Imports System.Net

Public Class Dotx


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("DotxString").ToString


    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property



    Private _RouteGuid As String
    Public Property RouteGuid() As String
        Get
            Return _RouteGuid
        End Get
        Set(ByVal value As String)
            _RouteGuid = value
        End Set
    End Property


    Private _RoutingGuid As String
    Public Property RoutingGuid() As String
        Get
            Return _RoutingGuid
        End Get
        Set(ByVal value As String)
            _RoutingGuid = value
        End Set
    End Property

    Private _UsersID As String
    Public Property UsersID() As String
        Get
            Return _UsersID
        End Get
        Set(ByVal value As String)
            _UsersID = value
        End Set
    End Property

    Private _TrackNumber As String
    Public Property TrackNumber() As String
        Get
            Return _TrackNumber
        End Get
        Set(ByVal value As String)
            _TrackNumber = value
        End Set
    End Property


    Private _DocumentType As String
    Public Property DocumentType() As String
        Get
            Return _DocumentType
        End Get
        Set(ByVal value As String)
            _DocumentType = value
        End Set
    End Property

    Private _Courier As String
    Public Property Courier() As String
        Get
            Return _Courier
        End Get
        Set(ByVal value As String)
            _Courier = value
        End Set
    End Property

    Private _DocumentDate As DateTime
    Public Property DocumentDate() As DateTime
        Get
            Return _DocumentDate
        End Get
        Set(ByVal value As DateTime)
            _DocumentDate = value
        End Set
    End Property

    Private _DateRecieved As DateTime
    Public Property DateRecieved() As DateTime
        Get
            Return _DateRecieved
        End Get
        Set(ByVal value As DateTime)
            _DateRecieved = value
        End Set
    End Property

    Private _Sender As String
    Public Property Sender() As String
        Get
            Return _Sender
        End Get
        Set(ByVal value As String)
            _Sender = value
        End Set
    End Property


    Private _Others As String
    Public Property Others() As String
        Get
            Return _Others
        End Get
        Set(ByVal value As String)
            _Others = value
        End Set
    End Property

    Private _BarCode As String
    Public Property BarCode() As String
        Get
            Return _BarCode
        End Get
        Set(ByVal value As String)
            _BarCode = value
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


    Private _Subject As String
    Public Property Subject() As String
        Get
            Return _Subject
        End Get
        Set(ByVal value As String)
            _Subject = value
        End Set
    End Property


    Private _ExpectedNeeded As String
    Public Property ExpectedNeeded() As String
        Get
            Return _ExpectedNeeded
        End Get
        Set(ByVal value As String)
            _ExpectedNeeded = value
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


    Private _isCanceled As Boolean
    Public Property isCanceled() As Boolean
        Get
            Return _isCanceled
        End Get
        Set(ByVal value As Boolean)
            _isCanceled = value
        End Set
    End Property

    Private _Year As String
    Public Property Year() As String
        Get
            Return _Year
        End Get
        Set(ByVal value As String)
            _Year = value
        End Set
    End Property
    Private _Month As String
    Public Property Month() As String
        Get
            Return _Month
        End Get
        Set(ByVal value As String)
            _Month = value
        End Set
    End Property
    Private _Sequence As String
    Public Property Sequence() As String
        Get
            Return _Sequence
        End Get
        Set(ByVal value As String)
            _Sequence = value
        End Set
    End Property



    Private _ForBulletin As Boolean
    Public Property ForBulletin() As Boolean
        Get
            Return _ForBulletin
        End Get
        Set(ByVal value As Boolean)
            _ForBulletin = value
        End Set
    End Property

    Private _ForDisposition As Boolean
    Public Property ForDisposition() As Boolean
        Get
            Return _ForDisposition
        End Get
        Set(ByVal value As Boolean)
            _ForDisposition = value
        End Set
    End Property

    Private _RoutedBy As String
    Public Property RoutedBy() As String
        Get
            Return _RoutedBy
        End Get
        Set(ByVal value As String)
            _RoutedBy = value
        End Set
    End Property


    Private _RoutedDate As DateTime
    Public Property RoutedDate() As DateTime
        Get
            Return _RoutedDate
        End Get
        Set(ByVal value As DateTime)
            _RoutedDate = value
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




    Private _ForwardTo As String
    Public Property ForwardTo() As String
        Get
            Return _ForwardTo
        End Get
        Set(ByVal value As String)
            _ForwardTo = value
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

    Private _ForOffice As String
    Public Property ForOffice() As String
        Get
            Return _ForOffice
        End Get
        Set(ByVal value As String)
            _ForOffice = value
        End Set
    End Property


    Private _FromOffice As String
    Public Property FromOffice() As String
        Get
            Return _FromOffice
        End Get
        Set(ByVal value As String)
            _FromOffice = value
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
    Private _FileType As String
    Public Property FileType() As String
        Get
            Return _FileType
        End Get
        Set(ByVal value As String)
            _FileType = value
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

    Private _IPAddress As String
    Public Property IPAddress() As String
        Get
            Return _IPAddress
        End Get
        Set(ByVal value As String)
            _IPAddress = value
        End Set
    End Property
    Private _MachineName As String
    Public Property MachineName() As String
        Get
            Return _MachineName
        End Get
        Set(ByVal value As String)
            _MachineName = value
        End Set
    End Property

    Private _Special As String
    Public Property Special() As String
        Get
            Return _Special
        End Get
        Set(ByVal value As String)
            _Special = value
        End Set
    End Property
    Private _SpecialNumber As String
    Public Property SpecialNumber() As String
        Get
            Return _SpecialNumber
        End Get
        Set(ByVal value As String)
            _SpecialNumber = value
        End Set
    End Property

    Private _Outgoing As String
    Public Property Outgoing() As String
        Get
            Return _Outgoing
        End Get
        Set(ByVal value As String)
            _Outgoing = value
        End Set
    End Property

    ' Dec 25, 2017
    Private _Recall As String
    Public Property Recall() As String
        Get
            Return _Recall
        End Get
        Set(ByVal value As String)
            _Recall = value
        End Set
    End Property




    ' NEW ROUTING

    Public Sub NewRouting(r As Dotx)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM  RouteDocument WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", r.Guid.ToString)
        cmd.Parameters.AddWithValue("@TrackNumber", r.TrackNumber.ToString)
        cmd.Parameters.AddWithValue("@DocumentType", r.DocumentType.ToString)
        cmd.Parameters.AddWithValue("@Courier", r.Courier.ToString)
        cmd.Parameters.AddWithValue("@DocumentDate", r.DocumentDate.ToString)
        cmd.Parameters.AddWithValue("@DateRecieved", r.DateRecieved.ToString)
        cmd.Parameters.AddWithValue("@Sender", r.Sender.ToString)
        cmd.Parameters.AddWithValue("@Others", r.Others.ToString)
        cmd.Parameters.AddWithValue("@Address", r.Address.ToString)
        cmd.Parameters.AddWithValue("@Subject", r.Subject.ToString)
        cmd.Parameters.AddWithValue("@ExpectedNeeded", r.ExpectedNeeded.ToString)
        cmd.Parameters.AddWithValue("@Remarks", r.Remarks.ToString)
        cmd.Parameters.AddWithValue("@isCanceled", r.isCanceled)
        cmd.Parameters.AddWithValue("@Year", r.Year.ToString)
        cmd.Parameters.AddWithValue("@Month", r.Month.ToString)
        cmd.Parameters.AddWithValue("@Sequence", r.Sequence.ToString)
        cmd.Parameters.AddWithValue("@RoutedBy", r.RoutedBy.ToString)
        cmd.Parameters.AddWithValue("@Office", r.Office.ToString)
        cmd.Parameters.AddWithValue("@RoutedDate", r.RoutedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", r.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", r.UpdatedDate.ToString)
        cmd.Parameters.AddWithValue("@SpecialNumber", r.SpecialNumber.ToString)
        cmd.Parameters.AddWithValue("@Special", r.Special.ToString)
        cmd.Parameters.AddWithValue("@Barcode", r.BarCode.ToString)
        cmd.Parameters.AddWithValue("@Recall", r.Recall.ToString)


        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE RouteDocument SET DocumentType=@DocumentType, Courier=@Courier, DocumentDate=@DocumentDate, DateRecieved=@DateRecieved, Sender=@Sender, Others=@Others, Address=@Address, Subject=@Subject, ExpectedNeeded=@ExpectedNeeded, Remarks=@Remarks, isCanceled=@isCanceled, Year=@Year, Month=@Month, Sequence=@Sequence, UpdatedBy=@UpdatedBy, Office=@Office, UpdatedDate=@UpdatedDate, SpecialNumber=@SpecialNumber, Special=@Special WHERE Guid=@Guid"
            Else
                cmd.CommandText = "INSERT INTO RouteDocument(Guid, TrackNumber, DocumentType, Courier, DocumentDate, DateRecieved, Sender, Others, Address, Subject, ExpectedNeeded, Remarks, isCanceled, Year, Month, Sequence, RoutedBy, Office, RoutedDate, SpecialNumber, Special, Barcode, Disposition, Recall) VALUES(@Guid, @TrackNumber, @DocumentType, @Courier, @DocumentDate, @DateRecieved, @Sender, @Others, @Address, @Subject, @ExpectedNeeded, @Remarks, 1,  @Year, @Month, @Sequence, @RoutedBy, @Office, @RoutedDate, @SpecialNumber, @Special, @Barcode, 1, @Recall)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub

    Public Sub EditRouting(r As Dotx)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "UPDATE RouteDocument SET DocumentType=@DocumentType, Courier=@Courier, DocumentDate=@DocumentDate, DateRecieved=@DateRecieved,   Address=@Address, Subject=@Subject,   Remarks=@Remarks,  UpdatedBy=@UpdatedBy,  UpdatedDate=@UpdatedDate  WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", r.Guid.ToString)
        cmd.Parameters.AddWithValue("@DocumentType", r.DocumentType.ToString)
        cmd.Parameters.AddWithValue("@Courier", r.Courier.ToString)
        cmd.Parameters.AddWithValue("@DocumentDate", r.DocumentDate.ToString)
        cmd.Parameters.AddWithValue("@DateRecieved", r.DateRecieved.ToString)
        cmd.Parameters.AddWithValue("@Address", r.Address.ToString)
        cmd.Parameters.AddWithValue("@Remarks", r.Remarks.ToString)
        cmd.Parameters.AddWithValue("@Subject", r.Subject.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", r.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", r.UpdatedDate.ToString)

        Using con
            con.Open()

            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub
    'Shared Function SearchReRoute(ByRef dotx As String) As Dotx

    '    Dim con As New SqlConnection(conString.ToString)
    '    Dim cmd As New SqlCommand

    '    cmd.Connection = con
    '    cmd.CommandText = "SELECT * FROM RouteDocument WHERE TrackNumber=@TrackNumber"
    '    cmd.Parameters.AddWithValue("@TrackNumber", dotx.ToString)

    '    Using con
    '        con.Open()
    '        Dim reader As SqlDataReader = cmd.ExecuteReader
    '        Dim d As New Dotx
    '        While reader.Read



    '        End While
    '        Return d
    '        con.Close()
    '    End Using

    'End Function





    Shared Function ReadDocumentInformation(ByRef px As String) As Dotx

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RouteDocument WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", px.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim d As New Dotx
            While reader.Read

                d.Guid = reader("Guid").ToString
                d.TrackNumber = reader("TrackNumber").ToString
                d.DocumentType = reader("DocumentType").ToString
                d.Courier = reader("Courier").ToString
                d.DocumentDate = reader("DocumentDate").ToString
                d.DateRecieved = reader("DateRecieved").ToString
                d.Sender = reader("Sender").ToString
                d.Others = reader("Others").ToString
                d.Address = reader("Address").ToString
                d.Subject = reader("Subject").ToString
                d.ExpectedNeeded = reader("ExpectedNeeded").ToString
                d.Remarks = reader("Remarks").ToString
                d.RoutedBy = reader("RoutedBy").ToString
                d.RoutedDate = reader("RoutedDate").ToString
                d.isCanceled = reader("isCanceled")
                d.Special = reader("Special").ToString
                d.SpecialNumber = reader("SpecialNumber").ToString
                d.Office = reader("Office").ToString
            End While
            Return d
            con.Close()
        End Using

    End Function



    '
    ''' <summary>
    ''' October 12, 2017
    ''' </summary>
    ''' <returns></returns>

    Shared Function MachineAddress() As String
        Dim ip As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")

        If ip = "" Or ip Is Nothing Then
            ip = HttpContext.Current.Request.ServerVariables("REMOTE_ADDR")
        End If

        Return ip.ToString

    End Function

    Shared Function ComputerName() As String

        Dim machine As String = HttpContext.Current.Request.ServerVariables("HTTP_X_FORWARDED_FOR")

        If machine = "" Or machine Is Nothing Then
            machine = HttpContext.Current.Request.ServerVariables("REMOTE_HOST")
        End If

        Return machine.ToString
    End Function




    ' Dec 25, 2017 - Added AcknowledgedBy 
    Public Sub Forwardings(d As Dotx)
        Dim strHostName As String = Dns.GetHostName()
        Dim ipEntry As IPHostEntry = Dns.GetHostEntry(strHostName)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Routings(Guid, RouteGuid, RoutingNumber, ForwardTo, Office, FromOffice, Remarks,  Disposition, RoutedBy,  RoutedDate, AcknowledgeBy, AcknowledgeDate, IpAddress, MachineName)VALUES(@Guid,  @RouteGuid, @RoutingNumber, @ForwardTo, @Office, @FromOffice, @Remarks, 1, @RoutedBy, @RoutedDate, @AcknowledgeBy, @AcknowledgeDate, @IpAddress, @MachineName)"
        cmd.Parameters.AddWithValue("@Guid", d.Guid.ToString)
        cmd.Parameters.AddWithValue("@RouteGuid", d.RoutingGuid.ToString)
        cmd.Parameters.AddWithValue("@RoutingNumber", d.TrackNumber.ToString)
        cmd.Parameters.AddWithValue("@ForwardTo", d.ForwardTo.ToString)
        cmd.Parameters.AddWithValue("@Office", d.Office.ToString)
        cmd.Parameters.AddWithValue("@FromOffice", d.FromOffice.ToString)
        cmd.Parameters.AddWithValue("@Remarks", d.Remarks.ToString)
        cmd.Parameters.AddWithValue("@RoutedBy", d.RoutedBy.ToString)
        cmd.Parameters.AddWithValue("@RoutedDate", d.RoutedDate.ToString)
        cmd.Parameters.AddWithValue("@AcknowledgeBy", d.AcknowledgeBy.ToString)
        cmd.Parameters.AddWithValue("@AcknowledgeDate", d.AcknowledgeDate.ToString)
        cmd.Parameters.AddWithValue("@IpAddress", MachineAddress.ToString)
        cmd.Parameters.AddWithValue("@MachineName", ipEntry.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub










    Shared Function RoutingHistory(Guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.*, (SELECT COUNT(*) FROM Attachments WHERE Routings.Guid=Attachments.RoutingsGuid) As CF FROM Routings WHERE RouteGuid=@RouteGuid ORDER BY RoutedDate DESC"
        cmd.Parameters.AddWithValue("@RouteGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function RetireveFiles(Guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Attachments WHERE RoutingsGuid=@RoutingsGuid"
        cmd.Parameters.AddWithValue("@RoutingsGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Shared Sub DeleteForwarding(i As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM Routings WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", i)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    ' Insert Files


    Public Sub InsertFiles(f As Dotx)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Attachments(RoutingsGuid, FileName, FileType, FileSize, FilePath, UploadedDate, UploadedBy )VALUES(@RouteGuid, @FileName, @FileType, @FileSize, @FilePath, @UploadedDate, @UploadedBy )"

        cmd.Parameters.AddWithValue("@RouteGuid", f.RouteGuid.ToString)
        cmd.Parameters.AddWithValue("@FileName", f.FileName.ToString)
        cmd.Parameters.AddWithValue("@FileType", f.FileType.ToString)
        cmd.Parameters.AddWithValue("@FilePath", f.FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", f.FileSize.ToString)
        cmd.Parameters.AddWithValue("@UploadedDate", f.RoutedDate.ToString)
        cmd.Parameters.AddWithValue("@UploadedBy", f.RoutedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function ReadFiles(guid As String) As DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  SELECT * FROM  Attachments WHERE RouteGuid=@RouteGuid "

        cmd.Parameters.AddWithValue("@RouteGuid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Shared Sub DeleteFile(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM Attachments WHERE id=@id"

        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    ' Associated Documents


    Public Sub InsertAssociatedDox(f As Dotx)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO AssociatedRoute(RouteGuid, DocTrackNo )VALUES( @RouteGuid, @DocTrackNo )"

        cmd.Parameters.AddWithValue("@RouteGuid", f.RouteGuid.ToString)
        cmd.Parameters.AddWithValue("@DocTrackNo", f.TrackNumber.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function ReadAssociated(guid As String) As DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT AssociatedRoute.RouteGuid, AssociatedRoute.DocTrackNo, Routings.Remarks, Routings.Office, Routings.RoutedBy, Routings.RoutedDate FROM  AssociatedRoute INNER JOIN Routings ON AssociatedRoute.RouteGuid=Routings.Guid  WHERE AssociatedRoute.RouteGuid=@RouteGuid "
        cmd.Parameters.AddWithValue("@RouteGuid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using


    End Function



    Shared Sub DeleteAssociatedDox(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " DELETE FROM AssociatedRoute WHERE id=@id"

        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    ' SEARCH DOCUMENTS

    Shared Function SearchRoutedDocuments(search As String, office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RouteDocument WHERE (TrackNumber LIKE '%' + @s + '%' OR Subject LIKE '%' + @s + '%' OR Sender LIKE '%' + @s + '%' ) AND Guid IN (SELECT RouteGuid FROM Routings WHERE Office=@Office OR FromOffice=@Office) ORDER BY DocumentDate DESC"
        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@office", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function CountDocuments(office As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Routings WHERE Office=@Office"
        cmd.Parameters.AddWithValue("@Office", office.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()
        End Using

    End Function




    ' Find Control Number 

    Shared Function CheckTrackingNumber(cn As String) As Boolean

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM RouteDocument WHERE TrackNumber=@TrackNumber"
        cmd.Parameters.AddWithValue("@TrackNumber", cn.ToString)

        Using con
            con.Open()
            cmd.ExecuteScalar()
            Return True
            con.Close()
        End Using

    End Function

    Shared Function GetLastControlNumber() As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT  TrackNumber  FROM RouteDocument WHERE id=(SELECT MAX(id) FROM RouteDocument) "

        ' Previous Track SQL code with no reset if the new month and year arrives.
        ' SELECT LEFT(SUBSTRING(TrackNumber,  CHARINDEX('-', TrackNumber ) + 3, 10), CHARINDEX('-', TrackNumber) - 3) As RightSequence  WHERE id=(SELECT MAX(id) FROM RouteDocument)	

        Using con
            con.Open()

            ' Dim i As Integer = CType(cmd.ExecuteScalar, Integer)
            ' Return i  

            Return cmd.ExecuteScalar.ToString

            con.Close()

        End Using

    End Function



    ' DISPOSITION FORMS


    Shared Sub DispositonForms(RouteGuid As String, UsersID As String, CreatedBy As String, CreatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Dispositioning(RouteGuid, UsersID, ForDisposition, CreatedBy, CreatedDate) VALUES (@RouteGuid, @UsersID, 1, @CreatedBy, @CreatedDate)"

        cmd.Parameters.AddWithValue("@RouteGuid", RouteGuid.ToString)
        cmd.Parameters.AddWithValue("@UsersID", UsersID.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub







    Shared Sub RemoveDispositonForms(UsersID As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " UPDATE Dispositioning SET ForDisposition=0 WHERE UsersID=@UsersID"

        cmd.Parameters.AddWithValue("@UsersID", UsersID.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub




    Shared Function SearchDotx(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RouteDocument WHERE TrackNumber LIKE '%' + @s + '%' ORDER BY TrackNumber"

        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using


    End Function



    Shared Function ForDispositionView(UsersID As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT TrackNumber, Subject, (SELECT )"

        cmd.Parameters.AddWithValue("@UsersID", UsersID.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            con.Close()

        End Using


    End Function







    ' Web Cam

    Shared Function Hexes(hex As String) As Byte()

        Dim bytes As Byte() = New Byte(hex.Length / 2 - 1) {}
        For i As Integer = 0 To hex.Length - 1 Step 2
            bytes(i / 2) = Convert.ToByte(hex.Substring(i, 2), 16)
        Next
        Return bytes

    End Function




    ' Dropdown Bindings

    Shared Function BindCourier() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Courier ORDER BY Courier"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function



    Shared Function BindDocumentType() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM DocumentType ORDER BY DocumentType"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function


    ' Associated Document

    ' Dec 2, 2017 - Query Select only that were acknowledged
    Shared Function GetDotxSubject(dotx As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.Subject FROM RouteDocument RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE TrackNumber=@TrackNumber AND AcknowledgeBy IS NOT NULL AND Routings.RoutedDate=(SELECT MAX(Routings.RoutedDate) FROM Routings INNER jOIN RouteDocument ON Routings.RouteGuid=RouteDocument.Guid WHERE TrackNumber=@TrackNumber)"
        cmd.Parameters.AddWithValue("@TrackNumber", dotx.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()
        End Using

    End Function



    ' Dec 2, 2017 - Query Select only that were acknowledged
    Shared Function GetDotxGuid(dotx As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.Guid FROM RouteDocument RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE TrackNumber=@TrackNumber AND AcknowledgeBy IS NOT NULL AND Routings.RoutedDate=(SELECT MAX(Routings.RoutedDate) FROM Routings INNER jOIN RouteDocument ON Routings.RouteGuid=RouteDocument.Guid WHERE TrackNumber=@TrackNumber)"

        cmd.Parameters.AddWithValue("@TrackNumber", dotx.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()
        End Using

    End Function


    ' Dec 11, 2017 - Get Routedby if office is the same router
    Shared Function RetrieveUser(dotx As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.RoutedBy FROM RouteDocument RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE TrackNumber=@TrackNumber AND AcknowledgeBy IS NOT NULL AND Routings.RoutedDate=(SELECT MAX(Routings.RoutedDate) FROM Routings INNER jOIN RouteDocument ON Routings.RouteGuid=RouteDocument.Guid WHERE TrackNumber=@TrackNumber)"
        cmd.Parameters.AddWithValue("@TrackNumber", dotx.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
        End Using

    End Function


    ' Dec 11, 2017 - Get Office if office is the same router, this is for validation to open the dropdown of users of that specific office
    Shared Function RetrieveOffice(dotx As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.Office FROM RouteDocument RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE TrackNumber=@TrackNumber AND AcknowledgeBy IS NOT NULL AND Routings.RoutedDate=(SELECT MAX(Routings.RoutedDate) FROM Routings INNER jOIN RouteDocument ON Routings.RouteGuid=RouteDocument.Guid WHERE TrackNumber=@TrackNumber)"
        cmd.Parameters.AddWithValue("@TrackNumber", dotx.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
        End Using

    End Function

    ' Dec 25, 2017 - Validates the document if applicable for routing 
    Shared Function RetrieveAcknowldge(dotx As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.AcknowledgeBy FROM RouteDocument RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE TrackNumber=@TrackNumber AND Routings.RoutedDate=(SELECT MAX(Routings.RoutedDate) FROM Routings INNER jOIN RouteDocument ON Routings.RouteGuid=RouteDocument.Guid WHERE TrackNumber=@TrackNumber)"
        cmd.Parameters.AddWithValue("@TrackNumber", dotx.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
        End Using

    End Function



    ' Search Document per Office 

    Shared Function SearchDocumentOffice(search As String, office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RouteDocument WHERE Office=@Office "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND TrackNumber LIKE '%' + @s + '%'    "
        End If
        cmd.CommandText += " ORDER BY RoutedDate DESC"

        cmd.Parameters.AddWithValue("@s", search.ToString)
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



    ' Bulletin

    Shared Sub PublishDocument(RouteGuid As String, ForBulletin As Boolean, ExpirationDate As String, Remarks As String, PublishedBy As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Bulletin(RouteGuid, ForBulletin, ExpirationDate, Remarks, PublishedBy) VALUES (@RouteGuid, @ForBulletin, @ExpirationDate, @Remarks, @PublishedBy )"

        cmd.Parameters.AddWithValue("@RouteGuid", RouteGuid.ToString)
        cmd.Parameters.AddWithValue("@ForBulletin", ForBulletin)
        cmd.Parameters.AddWithValue("@ExpirationDate", ExpirationDate.ToString)
        cmd.Parameters.AddWithValue("@Remarks", Remarks.ToString)
        cmd.Parameters.AddWithValue("@PublishedBy", PublishedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function ReadBulletin() As DataTable


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.TrackNumber, RouteDocument.Guid, RouteDocument.Subject, Bulletin.ForBulletin, Bulletin.ExpirationDate FROM RouteDocument INNER JOIN Bulletin ON  RouteDocument.Guid=Bulletin.RouteGuid WHERE ForBulletin=1 AND ExpirationDate>=Getdate()"


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt

            con.Close()
        End Using

    End Function


    ' Disposition


    Shared Sub DocumentDisposition(RouteGuid As String, UsersID As String, ForDisposition As Boolean, DispositionOffice As String, CreatedBy As String, CreatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Dispositioning(RouteGuid, UsersID, ForDisposition, DispositionOffice, CreatedBy, CreatedDate) VALUES(@RouteGuid, @UsersID, @ForDisposition, @DispositionOffice, @CreatedBy, @CreatedDate)"
        cmd.Parameters.AddWithValue("@RouteGuid", RouteGuid.ToString)
        cmd.Parameters.AddWithValue("@UsersID", UsersID.ToString)
        cmd.Parameters.AddWithValue("@ForDisposition", ForDisposition)
        cmd.Parameters.AddWithValue("@DispositionOffice", DispositionOffice.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using
    End Sub





    Shared Function DispositionView(UserID As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.RoutedDate,  Dispositioning.* FROM RouteDocument INNER JOIN Dispositioning ON RouteDocument.Guid=Dispositioning.RouteGuid WHERE UsersId=@UserID AND ForDisposition=1 "
        cmd.Parameters.AddWithValue("@UserID", UserID.ToString)


        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Sub DispositionDeleteAll(UserID As String)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  DELETE FROM Dispositioning WHERE  UsersID=@UsersID"
        cmd.Parameters.AddWithValue("@UsersID", UserID.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DispositionDelete(id As Integer)
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "  DELETE FROM Dispositioning WHERE  id=@id"
        cmd.Parameters.AddWithValue("@id", id.ToString)


        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Public Shared Function CheckFileType(ByVal fn As String) As Boolean
        Dim ext As String = Path.GetExtension(fn)
        Select Case ext.ToLower()
            Case ".pdf"
                Return True
            Case Else
                Return False
        End Select
    End Function


    Shared Function ReadControlNumber(year As String, Month As String, Sequence As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RouteDocument WHERE Year=@Year AND Month=@Month AND Sequence=@Sequence "

        cmd.Parameters.AddWithValue("@Year", year.ToString)
        cmd.Parameters.AddWithValue("@Month", Month.ToString)
        cmd.Parameters.AddWithValue("@Sequence", Sequence.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function


    Shared Function SelecTopSequence(office As String, months As String) As Integer
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COALESCE(MAX(Sequence),0) as seq FROM RouteDocument WHERE Office=@Office AND Month=@Month "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Month", months.ToString)

        Using con
            con.Open()
            Return CType(cmd.ExecuteScalar(), Integer)
            con.Close()
        End Using
    End Function


    ' Disposition

    Shared Function ForAction(ByVal user As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.Guid, RouteDocument.TrackNumber, Subject, Routings.Office,  RouteDocument.Remarks,  Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON  RouteDocument.Guid=Routings.RouteGuid  WHERE Routings.RoutedBy=@RoutedBy AND  Routings.Disposition=1"
        cmd.CommandText += " ORDER BY Routings.RoutedDate DESC"
        cmd.Parameters.AddWithValue("@RoutedBy", user.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function CountForAction(User As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Routings WHERE Disposition=1 AND RoutedBy=@RoutedBy"
        cmd.Parameters.AddWithValue("@RoutedBy", User.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar())
            con.Close()
        End Using

    End Function


    Shared Function FilterTackNumber(ByVal name As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT TrackNumber FROM RouteDocument WHERE  RoutedBy=@RoutedBy AND  Disposition=1 UNION SELECT NULL FROM RouteDocument ORDER BY TrackNumber"
        cmd.Parameters.AddWithValue("@RoutedBy", name.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Sub RemoveForAction(ByVal Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Routings SET Disposition=0 WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub RemoveForActionAll(ByVal user As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Routings SET Disposition=0 WHERE RoutedBy=@RoutedBy"
        cmd.Parameters.AddWithValue("@RoutedBy", user.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Sub OnDependencyChange(ByVal sender As Object, ByVal e As SqlNotificationEventArgs)
        ' Handle the event (for example, invalidate this cache entry).  
    End Sub

    Sub Termination()

        '  SqlDependency.Stop(conString, queueName)
    End Sub
    '    Select Case UsersLedger.FullName, PersonalDataSheet.ShirtSize, PersonalDataSheet.ShoeSize,  Gender.Male , Gender.Female  As Gender
    'FROM UsersLedger INNER JOIN PersonalDataSheet On UsersLedger.UserId=PersonalDataSheet.UserId INNER JOIN
    'Gender ON PersonalDataSheet.Guid=Gender.PDSguid 




    Shared Function RetrieveRoutings(dotx As String) As Dotx


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT MAX(id), Office, Remarks, RoutedDate, RoutedBy FROM Routings WHERE RouteGuid=@RouteGuid GROUP BY Office, Remarks, RoutedDate, RoutedBy"
        cmd.Parameters.AddWithValue("@RouteGuid", dotx.ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim d As New Dotx

            While reader.Read

                d.Office = reader("Office").ToString
                d.Remarks = reader("Remarks").ToString
                d.RoutedDate = reader("RoutedDate").ToString
                d.RoutedBy = reader("RoutedBy").ToString

            End While
            Return d
            con.Close()

        End Using

    End Function


    Shared Function PrintDisposition(user As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid  WHERE Routings.Disposition=1 And Routings.RoutedBy=@RoutedBy"
        cmd.Parameters.AddWithValue("@RoutedBy", user)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function PrintSelectedDisposition(Guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid  WHERE   Routings.Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function SelectAcknowledgement(guid As String) As Dotx

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = " SELECT RouteDocument.*, Office.* FROM RouteDocument INNER JOIN Office ON RouteDocument.Office=Office.OfficeCode WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            While reader.Read

                Dim d As New Dotx

                d.Sender = reader("Sender").ToString
                d.Address = reader("Address").ToString
                d.DocumentDate = reader("DocumentDate").ToString
                d.TrackNumber = reader("TrackNumber").ToString
                d.Subject = reader("Subject").ToString
                d.Remarks = reader("Remarks").ToString
                d.Office = reader("Description").ToString
                d.SpecialNumber = reader("Directory").ToString
                d.RoutedDate = reader("RoutedDate").ToString

                Return d
            End While
            con.Close()
        End Using


    End Function







    Shared Function ForReceipt(ByVal user As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT ForwardTo, Office, COUNT(Guid) as countdocs  FROM Routings WHERE RoutedBy=@RoutedBy AND AcknowledgeBy Is Null GROUP BY Office, ForwardTo"
        cmd.Parameters.AddWithValue("@RoutedBy", user.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function DocumentsForReceipt(ByVal user As String, office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid  WHERE Acknowledgeby IS NULL AND Routings.Office=@Office And Routings.RoutedBy=@RoutedBy"
        cmd.Parameters.AddWithValue("@RoutedBy", user.ToString)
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


    Shared Sub CreatPackage(Guid As String, PackageNumber As String, DocumentCount As Integer, Sender As String, Reciever As String, OTP As String, Year As String, Month As String, Sequence As String, Office As String, CreatedBy As String, CreatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Package(Guid, PackageNumber, DocumentCount, Sender, Reciever, OTP, Year, Month, Sequence, Office, CreatedBy, CreatedDate) VALUES (@Guid, @PackageNumber, @DocumentCount, @Sender, @Reciever, @OTP, @Year, @Month, @Sequence, @Office, @CreatedBy, @CreatedDate)"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@PackageNumber", PackageNumber.ToString)
        cmd.Parameters.AddWithValue("@DocumentCount", DocumentCount)
        cmd.Parameters.AddWithValue("@Sender", Sender.ToString)
        cmd.Parameters.AddWithValue("@Reciever", Reciever.ToString)
        cmd.Parameters.AddWithValue("@OTP", OTP.ToString)
        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@Month", Month.ToString)
        cmd.Parameters.AddWithValue("@Sequence", Sequence.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Shared Sub WraptoPackage(ByVal guid As String, office As String, routedBy As String, routeGuid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Routings SET PackageGuid=@PackageGuid, AcknowledgeBy='Packaged' WHERE Office=@Office AND RoutedBy=@RoutedBy AND Guid=@Guid"
        cmd.Parameters.AddWithValue("@PackageGuid", guid.ToString)
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@RoutedBy", routedBy.ToString)
        cmd.Parameters.AddWithValue("@Guid", routeGuid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function SelecTopPackageSequence(office As String, months As String) As Integer
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COALESCE(MAX(Sequence),0) as seq FROM Package WHERE Office=@Office AND Month=@Month "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Month", months.ToString)

        Using con
            con.Open()
            Return CType(cmd.ExecuteScalar(), Integer)
            con.Close()
        End Using
    End Function




    Shared Function OneTimePassword() As String

        Dim letters As String = "ABCDEFGHIJKLMNOPQRSTWXYZ"
        Dim numbers As String = "1234567890"

        Dim chars As String = numbers
        chars += Convert.ToString(letters) & numbers

        Dim i As Integer = 4
        Dim otp As String = String.Empty

        For c As Integer = 0 To i - 1
            Dim ch As String = String.Empty
            Do
                Dim inx As Integer = New Random().Next(0, chars.Length)
                ch = chars.ToCharArray()(inx).ToString()
            Loop While otp.IndexOf(ch) <> -1
            otp += ch
        Next
        Return otp

    End Function





    Private _PackageNumber As String
    Public Property PackageNumber() As String
        Get
            Return _PackageNumber
        End Get
        Set(ByVal value As String)
            _PackageNumber = value
        End Set
    End Property


    Private _DocumentCount As Integer
    Public Property DocumentCount() As Integer
        Get
            Return _DocumentCount
        End Get
        Set(ByVal value As Integer)
            _DocumentCount = value
        End Set
    End Property


    Private _Reciever As String
    Public Property Reciever() As String
        Get
            Return _Reciever
        End Get
        Set(ByVal value As String)
            _Reciever = value
        End Set
    End Property


    Private _OTP As String
    Public Property OTP() As String
        Get
            Return _OTP
        End Get
        Set(ByVal value As String)
            _OTP = value
        End Set
    End Property


    Private _OTPConfirm As String
    Public Property OTPConfirm() As String
        Get
            Return _OTPConfirm
        End Get
        Set(ByVal value As String)
            _OTPConfirm = value
        End Set
    End Property



    Private _AcknowledgeBy As String
    Public Property AcknowledgeBy() As String
        Get
            Return _AcknowledgeBy
        End Get
        Set(ByVal value As String)
            _AcknowledgeBy = value
        End Set
    End Property

    Private _AcknowledgeDate As String
    Public Property AcknowledgeDate() As String
        Get
            Return _AcknowledgeDate
        End Get
        Set(ByVal value As String)
            _AcknowledgeDate = value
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

    Private _CreatedDate As String
    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As String)
            _CreatedDate = value
        End Set
    End Property


    Shared Function ViewPackage(office As String, user As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Package WHERE Office=@Office AND CreatedBy=@CreatedBy ORDER BY CreatedDate DESC"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", user.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function



    Shared Function InsidePackage(dotx As String) As Dotx

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Package WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", dotx.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim d As New Dotx
            While reader.Read

                d.Guid = reader("Guid").ToString
                d.PackageNumber = reader("PackageNumber").ToString
                d.DocumentCount = reader("DocumentCount").ToString
                d.Sender = reader("Sender").ToString
                d.Reciever = reader("Reciever").ToString
                d.OTP = reader("OTP").ToString
                d.OTPConfirm = reader("OTPConfirm").ToString
                d.AcknowledgeBy = reader("AcknowledgeBy").ToString
                d.AcknowledgeDate = reader("AcknowledgeDate").ToString
                d.Office = reader("Office").ToString
                d.CreatedBy = reader("CreatedBy").ToString
                d.CreatedDate = reader("CreatedDate").ToString

            End While

            con.Close()
            Return d
        End Using


    End Function


    Shared Function PackageDocuments(Guid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.Guid As gx,  Routings.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid  WHERE Routings.PackageGuid=@PackageGuid"
        cmd.Parameters.AddWithValue("@PackageGuid", Guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using


    End Function



    Shared Function OfficePackage(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM Package WHERE Package.Reciever=@Reciever AND OTPConfirm IS NULL    "
        cmd.Parameters.AddWithValue("@Reciever", office.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using


    End Function

    Shared Function AcknowledgedPackage(search As String, office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  * FROM Package WHERE Package.Reciever=@Reciever   "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (PackageNumber LIKE '%' + @s + '%') OR (AcknowledgeBy LIKE '%' + @s + '%') "

        End If

        cmd.CommandText += "AND OTPConfirm IS NOT NULL ORDER BY AcknowledgeDate DESC"
        cmd.Parameters.AddWithValue("@Reciever", office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using


    End Function


    Shared Function ConfirmOTP(package As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OTP FROM Package WHERE PackageNumber=@PackageNumber"
        cmd.Parameters.AddWithValue("@PackageNumber", package.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString
            con.Close()
        End Using

    End Function


    Shared Sub OTPUpdate(package As String, otp As String, AcknowledgeBy As String, AcknowledgeDate As String)


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Package SET OTPConfirm=@OTPConfirm, AcknowledgeBy=@AcknowledgeBy, AcknowledgeDate=@AcknowledgeDate WHERE PackageNumber=@PackageNumber  "
        cmd.Parameters.AddWithValue("@PackageNumber", package.ToString)
        cmd.Parameters.AddWithValue("@OTPConfirm", otp.ToString)
        cmd.Parameters.AddWithValue("@AcknowledgeBy", AcknowledgeBy.ToString)
        cmd.Parameters.AddWithValue("@AcknowledgeDate", AcknowledgeDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub AcknowledgeDocument(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Package SET AcknowledgeBy=@AcknowledgeBy, AcknowledgeDate=@AcknowledgeDate  WHERE Guid=@Guid  "
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub




    ' Removing Package

    Shared Sub DeletePackage(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Package WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

            cmd.CommandText = "UPDATE Routings SET AcknowledgeBy=NULL, PackageGuid=NULL WHERE PackageGuid=@PackageGuid"
            cmd.Parameters.AddWithValue("@PackageGuid", Guid)
            cmd.ExecuteNonQuery()

            con.Close()
        End Using


    End Sub

    Shared Sub RemoveFromPackage(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Routings SET AcknowledgeBy=NULL, PackageGuid=NULL WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

            con.Close()
        End Using
    End Sub





    ' Acknowledgement
    ' Dec 2, 2017 add ORDER BY DESC
    Shared Function ViewForAcknowledgeDocuments(office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routings.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE Routings.Office=@Office AND AcknowledgeBy='Pending' ORDER BY Routings.RoutedDate DESC "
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


    Shared Sub Acknowledge(ByVal Guid As String, ByVal Name As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE Routings SET AcknowledgeBy=@Name, AcknowledgeDate=getdate() WHERE Guid=@Guid "
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using


    End Sub


    Function AcknowledgeLog(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.RoutedDate, Routings.RoutedBy,  AcknowledgeBy, AcknowledgeDate FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid " &
                         " WHERE   Routings.Office=@Office "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (AcknowledgeBy LIKE '%' + @s + '%')  OR  (TrackNumber LIKE '%' + @s + '%') "
        End If

        cmd.CommandText += " AND AcknowledgeDate IS NOT NULL ORDER BY AcknowledgeDate DESC "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)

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





    Shared Function OfficeAcknowledgeLog(search As String, office As String) As DataSet

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.RoutedDate, Routings.RoutedBy,  AcknowledgeBy, AcknowledgeDate FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid " &
                         " WHERE   Routings.FromOffice=@Office "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " AND (AcknowledgeBy LIKE '%' + @s + '%')  OR  (TrackNumber LIKE '%' + @s + '%') "
        End If

        cmd.CommandText += " AND AcknowledgeDate IS NOT NULL ORDER BY AcknowledgeDate DESC "
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)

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




    Shared Function CountinTray(user As String) As Integer

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Count(*) FROM Routings WHERE Disposition=1 AND RoutedBy=@RoutedBy"
        cmd.Parameters.AddWithValue("@RoutedBy", user.ToString)

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()

        End Using


    End Function


    Shared Function LatestRemark(UserID As String) As String

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  Remarks, MAX(id) FROM Routings WHERE RouteGuid=@RouteGuid GROUP BY id, Remarks ORDER BY id DESC"
        cmd.Parameters.AddWithValue("@RouteGuid", UserID.ToString)

        Using con
            con.Open()
            Return cmd.ExecuteScalar.ToString()
            con.Close()

        End Using

    End Function


    ' 
    ' Dec 25, 2017 Change call value
    Shared Function DisplayDocumentsSuccess(recall As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.Guid as docGuid, Routings.Guid, RouteDocument.TrackNumber, Subject, Routings.Office,  RouteDocument.Remarks,  Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON  RouteDocument.Guid=Routings.RouteGuid  WHERE Recall=@Recall ORDER BY TrackNumber"

        cmd.Parameters.AddWithValue("@Recall", recall.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt

            con.Close()

        End Using


    End Function



    Shared Function DisplayControlSuccess(RoutingGuid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT RouteDocument.Guid As docGuid, Routings.Guid, RouteDocument.TrackNumber, Subject, Routings.Office,  Routings.Remarks,  Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON  RouteDocument.Guid=Routings.RouteGuid  WHERE Routings.Guid=@Guid "

        cmd.Parameters.AddWithValue("@Guid", RoutingGuid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt

            con.Close()

        End Using


    End Function

    Shared Function GetOffice() As DataTable

        Dim dt As New DataTable
        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Office ORDER BY Description"
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
        End Using
        Return dt

    End Function

    Shared Function SelectRoute(Guid As String) As Dotx

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Routings WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            Dim d As New Dotx
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read
                d.Office = reader("Office").ToString
                d.Remarks = reader("Remarks").ToString
                d.RoutedBy = reader("RoutedBy").ToString
            End While
            Return d

        End Using

    End Function


    Shared Sub EditRoute(Guid As String, Office As String, Remarks As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "UPDATE Routings SET Office=@Office, Remarks=@Remarks WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Remarks", Remarks.ToString)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using


    End Sub




End Class

Public Class DotxAdmin


    Private Shared ConString As String = WebConfigurationManager.ConnectionStrings("DotxString").ConnectionString


    Shared Function SearchDotx(search As String) As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM RouteDocument WHERE TrackNumber LIKE '%' + @s + '%' OR Sender LIKE '%' + @s + '%' OR Subject LIKE '%' + @s + '%' ORDER BY DocumentDate DESC "

        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using
    End Function


    Shared Sub InsertDocumentType(DocumentType As String, Description As String)

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO DocumentType(DocumentType, Description) VALUES(@DocumentType, @Description)"
        cmd.Parameters.AddWithValue("@DocumentType", DocumentType.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteDocument(id As Integer)

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM DocumentType WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function GetDocumentType() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM DocumentType"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Sub InsertCourier(Courier As String, CourierType As String, AddedBy As String, AddedDate As String)

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Courier(Courier, CourierType, AddedBy, AddedDate) VALUES(@Courier, @CourierType, @AddedBy, @AddedDate)"
        cmd.Parameters.AddWithValue("@Courier", Courier.ToString)
        cmd.Parameters.AddWithValue("@CourierType", CourierType.ToString)
        cmd.Parameters.AddWithValue("@AddedBy", AddedBy.ToString)
        cmd.Parameters.AddWithValue("@AddedDate", AddedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Shared Sub DeleteCourier(id As Integer)

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Courier WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Function GetCouriers() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Courier"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using

    End Function



    Shared Function GetRouting(search As String) As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  RouteDocument.TrackNumber, Routings.*  FROM Routings INNER JOIN RouteDocument ON RouteDocument.Guid=Routings.RouteGuid WHERE TrackNumber LIKE '%' + @s + '%' OR Routings.RoutedBy LIKE '%' + @s + '%' ORDER BY Routings.RoutedDate DESC "
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Shared Function CountRouting() As Integer

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Routings"

        Using con
            con.Open()
            Return CInt(cmd.ExecuteScalar)
            con.Close()
        End Using


    End Function


    Shared Function CountRoutingsOffice() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT FromOffice, COUNT(*) As Route_Document FROM Routings GROUP BY FromOffice"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function CountDocuments() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Office, COUNT(*) as Offices FROM RouteDocument GROUP BY Office ORDER BY Office"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function CountDocumentTypes() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT DocumentType, COUNT(*) as CountDocs FROM RouteDocument GROUP BY DocumentType"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function


    Shared Function CountCouriers() As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Courier, COUNT(*) as Couriers FROM RouteDocument GROUP BY Courier"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function CountRouters(search As String) As DataTable

        Dim con As New SqlConnection(ConString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Routedby as Users, COUNT(*) as routers FROM Routings WHERE Routedby LIKE  '%' + @s + '%'"

        cmd.CommandText += "  GROUP BY Routedby ORDER BY routers DESC "
        cmd.Parameters.AddWithValue("@s", search.ToString)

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


' ******************************************************************* Outgoing *******************************************************************

Public Class Outgoing
    Inherits Dotx

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("DotxString").ConnectionString



    Public Sub InsertOutgoing(d As Dotx)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()
        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Outgoing(Guid, TrackNumber, Outgoing, DateRecieved, Address, Subject, Office, Remarks, FromOffice, CreatedBy, CreatedDate) VALUES(@Guid, @TrackNumber, @Outgoing, @DateRecieved, @Address, @Subject, @Office, @Remarks, @FromOffice, @CreatedBy, @CreatedDate)"
        cmd.Parameters.AddWithValue("@Guid", d.Guid)
        cmd.Parameters.AddWithValue("@TrackNumber", d.TrackNumber.ToString)
        cmd.Parameters.AddWithValue("@Outgoing", d.Outgoing.ToString)
        cmd.Parameters.AddWithValue("@DateRecieved", d.DateRecieved)
        cmd.Parameters.AddWithValue("@Address", d.Address.ToString)
        cmd.Parameters.AddWithValue("@Subject", d.Subject.ToString)
        cmd.Parameters.AddWithValue("@Office", d.Office.ToString)
        cmd.Parameters.AddWithValue("@Remarks", d.Remarks.ToString)
        cmd.Parameters.AddWithValue("@FromOffice", d.FromOffice.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", d.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", d.CreatedDate)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub



    Public Sub UpdateOutgoing(d As Dotx)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()
        cmd.Connection = con
        cmd.CommandText = " UPDATE Outgoing SET Outgoing=@Outgoing, DateRecieved=@DateRecieved, Address=@Address, Subject=@Subject, Office=@Office, Remarks=@Remarks, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", d.Guid)
        cmd.Parameters.AddWithValue("@Outgoing", d.Outgoing.ToString)
        cmd.Parameters.AddWithValue("@DateRecieved", d.DateRecieved.ToString)
        cmd.Parameters.AddWithValue("@Address", d.Address.ToString)
        cmd.Parameters.AddWithValue("@Subject", d.Subject.ToString)
        cmd.Parameters.AddWithValue("@Office", d.Office.ToString)
        cmd.Parameters.AddWithValue("@Remarks", d.Remarks.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", d.UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", d.UpdatedDate)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using
    End Sub



    Shared Sub DeleteOutGoing(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Outgoing WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con

            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub



    Shared Function ReadOutgoing(search As String, Office As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Outgoing WHERE FromOffice=@FromOffice AND TrackNumber LIKE '%'+ @s + '%' "
        cmd.Parameters.AddWithValue("@FromOffice", Office.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)

        Dim dt As New DataTable

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)


        End Using

        Return dt
    End Function





End Class



' ******************************************************************* Outgoing *******************************************************************







' ******************************************************************* SIGNAL R CLASS *******************************************************************


'Public Class AcknowledeRepository

'    ReadOnly _connString As String = ConfigurationManager.ConnectionStrings("DotxString").ConnectionString

'    Public Function GetAllAcknowledgement(office As String) As IEnumerable(Of Acknowledge)

'        Dim ack As New List(Of Acknowledge)()

'        Using connection = New SqlConnection(_connString)
'            connection.Open()
'            Using command = New SqlCommand("SELECT Routings.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE Routings.Office=@Office AND AcknowledgeBy IS NULL", connection)
'                command.Parameters.AddWithValue("@Office", office.ToString)
'                command.Notification = Nothing

'                Dim dependency = New SqlDependency(command)
'                AddHandler dependency.OnChange, AddressOf dependency_OnChange

'                If connection.State = ConnectionState.Closed Then
'                    connection.Open()
'                End If

'                Dim reader = command.ExecuteReader()
'                While reader.Read()
'                    ack.Add(New Acknowledge() With {.Guid = reader("Guid").ToString,
'                                                    .TrackNumber = reader("TrackNumber").ToString,
'                                                    .Subject = reader("Subject").ToString,
'                                                    .DocumentDate = reader("DocumentDate").ToString,
'                                                    .FromOffice = reader("FromOffice").ToString,
'                                                    .Office = reader("Office").ToString,
'                                                    .RoutedBy = reader("RoutedBy").ToString,
'                                                    .RoutedDate = reader("RoutedDate").ToString
'                            })
'                End While
'            End Using
'        End Using
'        Return ack
'    End Function

'    Private Sub dependency_OnChange(sender As Object, e As SqlNotificationEventArgs)
'        If e.Type = SqlNotificationType.Change Then
'            MyHub.Show()
'        End If
'    End Sub


'    Public Function GetAcknowledge() As DataTable
'        'ByVal Office As String
'        Dim con As New SqlConnection(_connString.ToString)
'        Dim cmd As New SqlCommand

'        cmd.Connection = con
'        cmd.CommandText = "SELECT Routings.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE Routings.Office='CMS' AND AcknowledgeBy IS NULL"
'        ' cmd.Parameters.AddWithValue("@Office", Office.ToString)
'        cmd.Notification = Nothing

'        Dim dpd As New SqlDependency(cmd)
'        AddHandler dpd.OnChange, AddressOf dependency_OnChange

'        If con.State = ConnectionState.Closed Then
'            con.Open()
'        End If

'        Using con
'            con.Open()

'            Dim reader As SqlDataReader = cmd.ExecuteReader
'            Dim dt As New DataTable
'            dt.Load(reader)
'            Return dt

'            con.Close()

'        End Using


'    End Function







'End Class







'Public Class Acknowledge

'    Private _Guid As String
'    Public Property Guid() As String
'        Get
'            Return _Guid
'        End Get
'        Set(ByVal value As String)
'            _Guid = value
'        End Set
'    End Property
'    Private _TrackNumber As String
'    Public Property TrackNumber() As String
'        Get
'            Return _TrackNumber
'        End Get
'        Set(ByVal value As String)
'            _TrackNumber = value
'        End Set
'    End Property
'    Private _Subject As String
'    Public Property Subject() As String
'        Get
'            Return _Subject
'        End Get
'        Set(ByVal value As String)
'            _Subject = value
'        End Set
'    End Property

'    Private _DocumentDate As String
'    Public Property DocumentDate() As String
'        Get
'            Return _DocumentDate
'        End Get
'        Set(ByVal value As String)
'            _DocumentDate = value
'        End Set
'    End Property

'    Private _FromOffice As String
'    Public Property FromOffice() As String
'        Get
'            Return _FromOffice
'        End Get
'        Set(ByVal value As String)
'            _FromOffice = value
'        End Set
'    End Property

'    Private _Office As String
'    Public Property Office() As String
'        Get
'            Return _Office
'        End Get
'        Set(ByVal value As String)
'            _Office = value
'        End Set
'    End Property

'    Private _Remarks As String
'    Public Property Remarks() As String
'        Get
'            Return _Remarks
'        End Get
'        Set(ByVal value As String)
'            _Remarks = value
'        End Set
'    End Property

'    Private _RoutedDate As String
'    Public Property RoutedDate() As String
'        Get
'            Return _RoutedDate
'        End Get
'        Set(ByVal value As String)
'            _RoutedDate = value
'        End Set
'    End Property

'    Private _RoutedBy As String
'    Public Property RoutedBy() As String
'        Get
'            Return _RoutedBy
'        End Get
'        Set(ByVal value As String)
'            _RoutedBy = value
'        End Set
'    End Property





'End Class





















'Public Class DataRepository

'    Public Function Acknowledgement(Office As String) As IEnumerable(Of GetAcknowledgement)
'        Using connection = New SqlConnection(ConfigurationManager.ConnectionStrings("conString").ConnectionString)
'            connection.Open()
'            Using command As New SqlCommand("SELECT Routings.Guid, RouteDocument.TrackNumber, RouteDocument.Subject, RouteDocument.DocumentDate, FromOffice, Routings.Office, Routings.Remarks, Routings.RoutedDate, Routings.RoutedBy FROM RouteDocument INNER JOIN Routings ON RouteDocument.Guid=Routings.RouteGuid WHERE Routings.Office=@Office AND AcknowledgeBy IS NULL", connection)
'                command.Parameters.AddWithValue("@Office", Office.ToString)
'                command.Notification = Nothing

'                Dim dpd As New SqlDependency(command)
'                AddHandler dpd.OnChange, AddressOf dependency_OnChange

'                If connection.State = ConnectionState.Closed Then
'                    connection.Open()
'                End If

'                'Using reader = command.ExecuteReader()
'                '    Return reader.Cast(Of IDataRecord)().[Select](Function(x) New GetAcknowledgement() With {
'                '     ' TrackNumber = x.GetString(0),
'                '     'Subject = x.GetString(1),
'                '     'Office = x.GetString(2),
'                '     'RoutedDate = x.GetDateTime(3),
'                '}).ToList()

'                'End Using
'            End Using
'        End Using


'    End Function

'    Private Sub dependency_OnChange(sender As Object, e As SqlNotificationEventArgs)
'        MyHub.Show()
'    End Sub

'End Class



'Public Class GetAcknowledgement


'    Private _TrackNumber As String
'    Public Property TrackNumber() As String
'        Get
'            Return _TrackNumber
'        End Get
'        Set(ByVal value As String)
'            _TrackNumber = value
'        End Set
'    End Property


'    Private _Subject As String
'    Public Property Subject() As String
'        Get
'            Return _Subject
'        End Get
'        Set(ByVal value As String)
'            _Subject = value
'        End Set
'    End Property

'    Private _Office As String
'    Public Property Office() As String
'        Get
'            Return _Office
'        End Get
'        Set(ByVal value As String)
'            _Office = value
'        End Set
'    End Property


'    Private _RoutedDate As String
'    Public Property RoutedDate() As String
'        Get
'            Return _RoutedDate
'        End Get
'        Set(ByVal value As String)
'            _RoutedDate = value
'        End Set
'    End Property


'End Class




