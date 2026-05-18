Imports Microsoft.VisualBasic
Imports System.Web.Configuration
Imports System.Data.SqlClient
Imports System.Data



Public Class FeedBacks

    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property
    Private _FeedBackGuid As String
    Public Property FeedBackGuid() As String
        Get
            Return _FeedBackGuid
        End Get
        Set(ByVal value As String)
            _FeedBackGuid = value
        End Set
    End Property
    Private _UserId As String
    Public Property UserId() As String
        Get
            Return _UserId
        End Get
        Set(ByVal value As String)
            _UserId = value
        End Set
    End Property
    Private _Modules As String
    Public Property Modules() As String
        Get
            Return _Modules
        End Get
        Set(ByVal value As String)
            _Modules = value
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
    Private _Category As String
    Public Property Category() As String
        Get
            Return _Category
        End Get
        Set(ByVal value As String)
            _Category = value
        End Set
    End Property
    Private _CreatedDate As DateTime
    Public Property CreatedDate() As DateTime
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As DateTime)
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
    Private _Filepath As String
    Public Property Filepath() As String
        Get
            Return _Filepath
        End Get
        Set(ByVal value As String)
            _Filepath = value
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


End Class



Public Class FeedBackRepository

    Private Shared fbString As String = WebConfigurationManager.ConnectionStrings("FbString").ConnectionString
    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ConString").ConnectionString

    Public Sub InsertModule(f As FeedBacks)

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO ModuleFeedBack(Guid, Modules, Remarks, CreatedDate, CreatedBy) VALUES(@Guid, @Modules, @Remarks, @CreatedDate, @CreatedBy)"

        cmd.Parameters.AddWithValue("@Guid", f.Guid.ToString)
        cmd.Parameters.AddWithValue("@Modules", f.Modules.ToString)
        cmd.Parameters.AddWithValue("@Remarks", f.Remarks.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", f.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", f.CreatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Public Sub DeleteModule(id As Integer)

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM ModuleFeedBack WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub

    Shared Function ReadModule() As DataTable

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT *, (SELECT COUNT(*) FROM Feedback WHERE ModuleFeedBack.Guid=Feedback.FeedBackGuid) as FeedBacks, (SELECT COUNT(*) FROM Feedback WHERE ModuleFeedBack.Guid=Feedback.FeedBackGuid AND Category='LIKE') as Likes, (SELECT COUNT(*) FROM Feedback WHERE ModuleFeedBack.Guid=Feedback.FeedBackGuid AND Category='SUGGESTION') as Suggestion, (SELECT COUNT(*) FROM Feedback WHERE ModuleFeedBack.Guid=Feedback.FeedBackGuid AND Category='BAD') as Bad, (SELECT COUNT(*) FROM Feedback WHERE ModuleFeedBack.Guid=Feedback.FeedBackGuid AND Category='CONCERN') as Concern FROM ModuleFeedBack "

        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function



    Public Sub InsertFeedBack(f As FeedBacks)

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO Feedback(Guid, FeedBackGuid, UserId, Category, Remarks, CreatedDate, CreatedBy ) VALUES(@Guid, @FeedBackGuid, @UserId, @Category, @Remarks, @CreatedDate, @CreatedBy )"

        cmd.Parameters.AddWithValue("@Guid", f.Guid.ToString)
        cmd.Parameters.AddWithValue("@FeedBackGuid", f.FeedBackGuid.ToString)
        cmd.Parameters.AddWithValue("@UserId", f.UserId.ToString)
        cmd.Parameters.AddWithValue("@Category", f.Category.ToString)
        cmd.Parameters.AddWithValue("@Remarks", f.Remarks.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", f.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", f.CreatedBy.ToString)
        'cmd.Parameters.AddWithValue("@UpdatedBy", f.UpdatedBy.ToString)
        'cmd.Parameters.AddWithValue("@UpdatedDate", f.UpdatedDate.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub



    Public Sub DeleteFeedBack(id As Integer)

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Feedback WHERE id=@id "
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
        End Using

    End Sub


    Shared Function ReadFeedBack(guid As String) As DataTable

        Dim con As New SqlConnection(fbString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM Feedback WHERE FeedBackGuid=@FeedBackGuid ORDER BY CreatedDate DESC"
        cmd.Parameters.AddWithValue("@FeedBackGuid", guid.ToString)
        Using con
            con.Open()
            Dim dt As New DataTable
            Dim reader As SqlDataReader = cmd.ExecuteReader
            dt.Load(reader)
            Return dt
        End Using

    End Function

    Shared Function ReadUsers(UserId As String) As PDS

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT aspnet_Users.UserName, UserPhoto.PhotoPath FROM aspnet_Users INNER JOIN UserPhoto ON aspnet_Users.UserId=UserPhoto.UserId WHERE aspnet_Users.UserId=@Id"
        cmd.Parameters.AddWithValue("@Id", UserId.ToString)
        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            Dim p As New PDS
            While reader.Read
                p.Firstname = reader("UserName").ToString
                p.TinNo = reader("PhotoPath").ToString
            End While
            Return p
        End Using

    End Function



    Sub InsertQuickFeedBack(fb As FeedBacks)

        Dim con As New SqlConnection(fbString.ToString())
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO QuickFeedback(Guid, Category, Remarks, Modules, CreatedDate, CreatedBy) VALUES(@Guid, @Category, @Remarks, @Modules, @CreatedDate, @CreatedBy)"
        cmd.Parameters.AddWithValue("@Guid", fb.Guid)
        cmd.Parameters.AddWithValue("@Category", fb.Category)
        cmd.Parameters.AddWithValue("@Remarks", fb.Remarks)
        cmd.Parameters.AddWithValue("@Modules", fb.Modules)
        cmd.Parameters.AddWithValue("@CreatedDate", fb.CreatedDate)
        cmd.Parameters.AddWithValue("@CreatedBy", fb.CreatedBy)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()

        End Using

    End Sub






End Class