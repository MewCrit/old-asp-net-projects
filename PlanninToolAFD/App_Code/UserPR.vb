Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.IO

Public Class UserPR

    Private Shared Connection As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString

    ' PR
    Private _id As Integer
    Private _guid As String
    Private _Type As String
    Private _ReferenceNo As String
    Private _PRNo As String
    Private _SAIno As String
    Private _ALOBSno As String
    Private _Payee As String
    Private _ResponsibilityCenter As String
    Private _Particulars As String
    '  Private _EstimatedCost As Decimal
    Private _PRCN As String
    Private _QR As String
    Private _TotalQty As Integer
    Private _Total As Decimal
    Private _Status As String
    Private _Obligated As Boolean
    Private _CreatedDate As String
    Private _CreatedBy As String

    Public Property id() As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property
    Public Property guid() As String
        Get
            Return _guid
        End Get
        Set(value As String)
            _guid = value
        End Set
    End Property
    Public Property Type() As String
        Get
            Return _Type
        End Get
        Set(value As String)
            _Type = value
        End Set
    End Property
    Public Property ReferenceNo() As String
        Get
            Return _ReferenceNo
        End Get
        Set(value As String)
            _ReferenceNo = value
        End Set
    End Property
    Public Property PRNo() As String
        Get
            Return _PRNo
        End Get
        Set(value As String)
            _PRNo = value
        End Set
    End Property
    Public Property SAIno() As String
        Get
            Return _SAIno
        End Get
        Set(value As String)
            _SAIno = value
        End Set
    End Property
    Public Property ALOBSno() As String
        Get
            Return _ALOBSno
        End Get
        Set(value As String)
            _ALOBSno = value
        End Set
    End Property
    Public Property Payee() As String
        Get
            Return _Payee
        End Get
        Set(value As String)
            _Payee = value
        End Set
    End Property
    Public Property ResponsibilityCenter() As String
        Get
            Return _ResponsibilityCenter
        End Get
        Set(value As String)
            _ResponsibilityCenter = value
        End Set
    End Property
    Public Property Particulars() As String
        Get
            Return _Particulars
        End Get
        Set(value As String)
            _Particulars = value
        End Set
    End Property
    'Public Property EstimatedCost() As Decimal
    '    Get
    '        Return _EstimatedCost
    '    End Get
    '    Set(value As Decimal)
    '        _EstimatedCost = value
    '    End Set
    'End Property
    Public Property PRCN() As String
        Get
            Return _PRCN
        End Get
        Set(value As String)
            _PRCN = value
        End Set
    End Property
    Public Property QR() As String
        Get
            Return _QR
        End Get
        Set(value As String)
            _QR = value
        End Set
    End Property
    Public Property TotalQTY() As Integer
        Get
            Return _TotalQty
        End Get
        Set(value As Integer)
            _TotalQty = value
        End Set
    End Property
    Public Property Total() As Decimal
        Get
            Return _Total
        End Get
        Set(value As Decimal)
            _Total = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(value As String)
            _Status = value
        End Set
    End Property

    Public Property Obligated() As Boolean
        Get
            Return _Obligated
        End Get
        Set(value As Boolean)
            _Obligated = value
        End Set
    End Property

    Public Property CreatedDate() As String
        Get
            Return _CreatedDate
        End Get
        Set(value As String)
            _CreatedDate = value
        End Set
    End Property
    Public Property CreatedBy() As String
        Get
            Return _CreatedBy
        End Get
        Set(value As String)
            _CreatedBy = value
        End Set
    End Property

    ' Multiple Items

    Private _prguid As String
    Private _Quantity As Integer
    Private _Item As String
    Private _Stock As String
    Private _unit As String
    Private _UnitCost As Decimal
    Private _TotalCost As Decimal

    Public Property prguid() As String
        Get
            Return _prguid
        End Get
        Set(value As String)
            _prguid = value
        End Set
    End Property
    Public Property Quantity() As Integer
        Get
            Return _Quantity
        End Get
        Set(value As Integer)
            _Quantity = value
        End Set
    End Property
    Public Property Item() As String
        Get
            Return _Item
        End Get
        Set(value As String)
            _Item = value
        End Set
    End Property
    Public Property Stock() As String
        Get
            Return _Stock
        End Get
        Set(value As String)
            _Stock = value
        End Set
    End Property
    Public Property unit() As String
        Get
            Return _unit
        End Get
        Set(value As String)
            _unit = value
        End Set
    End Property
    Public Property UnitCost() As Decimal
        Get
            Return _UnitCost
        End Get
        Set(value As Decimal)
            _UnitCost = value
        End Set
    End Property
    Public Property TotalCost() As Decimal
        Get
            Return _TotalCost
        End Get
        Set(value As Decimal)
            _TotalCost = value
        End Set
    End Property

    ' PR Signatories

    Private _Name As String
    Private _Designation As String
    Private _Office As String
    Private _Direction As String
    Private _Active As Boolean

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(value As String)
            _Name = value
        End Set
    End Property
    Public Property Designation() As String
        Get
            Return _Designation
        End Get
        Set(value As String)
            _Designation = value
        End Set
    End Property
    Public Property Office() As String
        Get
            Return _Office
        End Get
        Set(value As String)
            _Office = value
        End Set
    End Property
    Public Property Direction() As String
        Get
            Return _Direction
        End Get
        Set(value As String)
            _Direction = value
        End Set
    End Property
    Public Property Active() As Boolean
        Get
            Return _Active
        End Get
        Set(value As Boolean)
            _Active = value
        End Set
    End Property

    ' Upload Extra Details

    Private _FileName As String
    Private _FilePath As String
    Private _FileSize As String
    Private _DateUploaded As String

    Public Property FileName() As String
        Get
            Return _FileName
        End Get
        Set(value As String)
            _FileName = value
        End Set
    End Property
    Public Property FilePath() As String
        Get
            Return _FilePath
        End Get
        Set(value As String)
            _FilePath = value
        End Set
    End Property
    Public Property FileSize() As String
        Get
            Return _FileSize
        End Get
        Set(value As String)
            _FileSize = value
        End Set
    End Property
    Public Property DateUploaded() As String
        Get
            Return _DateUploaded
        End Get
        Set(value As String)
            _DateUploaded = value
        End Set
    End Property

    ' QRCodes

    Private _QRcode As String
    Private _ContentType As String
    Private _Data As String


    Public Property QRcode() As String
        Get
            Return _QRcode
        End Get
        Set(value As String)
            _QRcode = value
        End Set
    End Property
    Public Property ContentType() As String
        Get
            Return _ContentType
        End Get
        Set(value As String)
            _ContentType = value
        End Set
    End Property
    Public Property Data() As String
        Get
            Return _Data
        End Get
        Set(value As String)
            _Data = value
        End Set
    End Property



    Sub InsertNewPR(pr As UserPR)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficePurchaseRequest(guid, Type, ReferenceNo, PRNo, SAIno, ALOBSno, Payee, ResponsibilityCenter,  Particulars,  QR, TotalQTY, Total, Office, Status, Obligated, CreatedDate, CreatedBy) VALUES (@guid, @Type, @ReferenceNo, @PRNo, @SAIno, @ALOBSno, @Payee, @ResponsibilityCenter, @Particulars, @QR, @TotalQTY, @Total, @Office, @Status, @Obligated, @CreatedDate, @CreatedBy)"
        cmd.Parameters.AddWithValue("@guid", pr.guid.ToString)
        cmd.Parameters.AddWithValue("@Type", pr.Type.ToString)
        cmd.Parameters.AddWithValue("@ReferenceNo", pr.ReferenceNo.ToString)
        cmd.Parameters.AddWithValue("@PRNo", pr.PRNo.ToString)
        cmd.Parameters.AddWithValue("@SAIno", pr.SAIno.ToString)
        cmd.Parameters.AddWithValue("@ALOBSno", pr.ALOBSno.ToString)
        cmd.Parameters.AddWithValue("@Payee", pr.Payee.ToString)
        cmd.Parameters.AddWithValue("@ResponsibilityCenter", pr.ResponsibilityCenter.ToString)
        cmd.Parameters.AddWithValue("@Particulars", pr.Particulars.ToString)
        '   cmd.Parameters.AddWithValue("@EstimatedCost", pr.EstimatedCost.ToString)
        cmd.Parameters.AddWithValue("@QR", pr.QR.ToString)
        cmd.Parameters.AddWithValue("@TotalQTY", pr.TotalQTY)
        cmd.Parameters.AddWithValue("@Total", pr.Total)
        cmd.Parameters.AddWithValue("@Office", pr.Office.ToString)
        cmd.Parameters.AddWithValue("@Status", pr.Status.ToString)
        cmd.Parameters.AddWithValue("@Obligated", pr.Obligated)
        cmd.Parameters.AddWithValue("@CreatedDate", pr.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", pr.CreatedBy.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub InsertMultipleItems(prguid As String, Quantity As Integer, Item As String, Stock As String, unit As String, UnitCost As Decimal, TotalCost As Decimal)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficePurchaseRequestMultiple(prguid, Quantity, Item, Stock, unit, UnitCost, TotalCost) VALUES (@prguid, @Quantity, @Item, @Stock, @unit, @UnitCost, @TotalCost)"
        cmd.Parameters.AddWithValue("@prguid", prguid.ToString)
        cmd.Parameters.AddWithValue("@Quantity", Quantity)
        cmd.Parameters.AddWithValue("@Item", Item.ToString)
        cmd.Parameters.AddWithValue("@Stock", Stock.ToString)
        cmd.Parameters.AddWithValue("@unit", unit.ToString)
        cmd.Parameters.AddWithValue("@UnitCost", UnitCost)
        cmd.Parameters.AddWithValue("@TotalCost", TotalCost)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Function GetListofPR(search As String, office As String, date1 As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT guid, PRNo, ReferenceNo, Payee, Status, CreatedDate, Total FROM OfficePurchaseRequest WHERE ResponsibilityCenter=@Rcenter"

        If Not String.IsNullOrEmpty(search.ToString) Then

            cmd.CommandText += " AND PRNo LIKE '%' + @s + '%' OR Payee LIKE '%' + @s + '%' OR ReferenceNo LIKE '%' + @s + '%'"

        End If


        If Not String.IsNullOrEmpty(date1.ToString) Then

            cmd.CommandText += " AND  DATEPART(YEAR, CreatedDate)=@Year"

        End If

        cmd.CommandText += " ORDER BY id DESC"

        cmd.Parameters.AddWithValue("@Year", date1.ToString)
        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@RCenter", office.ToString)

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


    Shared Function PurchaseRequestProfile(guid As String) As UserPR

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePurchaseRequest WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim pr As New UserPR
            While reader.Read

                pr.guid = reader("guid").ToString
                pr.Type = reader("Type").ToString
                pr.ReferenceNo = reader("ReferenceNo").ToString
                pr.PRNo = reader("PRNo").ToString
                pr.SAIno = reader("SAIno").ToString
                pr.ALOBSno = reader("ALOBSno").ToString
                pr.Payee = reader("Payee").ToString
                pr.ResponsibilityCenter = reader("ResponsibilityCenter").ToString
                pr.Particulars = reader("Particulars").ToString
                pr.QR = reader("QR").ToString
                pr.TotalQTY = reader("TotalQTY").ToString
                pr.Total = reader("Total").ToString
                pr.CreatedDate = reader("CreatedDate").ToString
                pr.CreatedBy = reader("CreatedBy").ToString

            End While
            Return pr
            con.Close()

        End Using

    End Function


    Sub DeletePR(guid As String)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficePurchaseRequest WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub



    Function GetMultipleEntries(prguid As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePurchaseRequestMultiple WHERE prguid=@prguid"
        cmd.Parameters.AddWithValue("@prguid", prguid.ToString)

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


    Sub AddNewSignatory(pr As UserPR)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficePRSignatories(Name, Designation, unit, Office, Direction, CreatedBy, CreatedDate, Active)VALUES(@Name, @Designation, @unit, @Office, @Direction, @CreatedBy, @CreatedDate, @Active)"
        cmd.Parameters.AddWithValue("@Name", pr.Name.ToString)
        cmd.Parameters.AddWithValue("@Designation", pr.Designation.ToString)
        cmd.Parameters.AddWithValue("@unit", pr.unit.ToString)
        cmd.Parameters.AddWithValue("@Office", pr.Office.ToString)
        cmd.Parameters.AddWithValue("@Direction", pr.Direction.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", pr.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", pr.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@Active", pr.Active.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Sub EditSignatory(pr As UserPR)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE OfficePRSignatories SET Name=@Name, Designation=@Designation, Direction=@Direction WHERE id=@id "
        cmd.Parameters.AddWithValue("@id", pr.id)
        cmd.Parameters.AddWithValue("@Name", pr.Name.ToString)
        cmd.Parameters.AddWithValue("@Designation", pr.Designation.ToString)
        cmd.Parameters.AddWithValue("@Direction", pr.Direction.ToString)
        cmd.Parameters.AddWithValue("@Active", pr.Active.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub DeleteSignatory(id As Integer)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficePRSignatories WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using


    End Sub


    Function GetPRSignatoriesbyOffice(office As String) As DataSet

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePRSignatories WHERE Office=@Office"
        cmd.Parameters.AddWithValue("@Office", office.ToString)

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


    Shared Function GetSignatoryPlace(office As String, direction As String) As UserPR

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePRSignatories WHERE Office=@Office AND Direction=@Direction AND Active=1"
        cmd.Parameters.AddWithValue("@Office", office.ToString)
        cmd.Parameters.AddWithValue("@Direction", direction.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim pr As New UserPR
            While reader.Read

                pr.Name = reader("Name").ToString
                pr.Designation = reader("Designation").ToString

            End While
            Return pr
            con.Close()

        End Using

    End Function

    Public Shared Function CheckFileType(ByVal fileName As String) As Boolean
        Dim ext As String = Path.GetExtension(fileName)
        Select Case ext.ToLower()
            Case ".pdf"
                Return True
            Case ".docx"
                Return True
            Case ".doc"
                Return True
            Case ".xls"
                Return True
            Case ".xlsx"
                Return True

            Case Else
                Return False
        End Select
    End Function

    Sub UploadNewFile(pr As UserPR)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficePRSignatories(prguid, FileName, FilePath, FileSize, DateUploaded)VALUES(@prguid, @FileName, @FilePath, @FileSize, @DateUploaded)"
        cmd.Parameters.AddWithValue("@prguid", pr.prguid.ToString)
        cmd.Parameters.AddWithValue("@FileName", pr.FileName.ToString)
        cmd.Parameters.AddWithValue("@FilePath", pr.FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", pr.FileSize.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", pr.DateUploaded.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Sub DeleteExtraInfo(id As Integer)

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM OfficePRMoreInfo WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Function getAllAttachments(prguid As String) As DataSet


        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficePRMoreInfo WHERE prguid=@prguid"
        cmd.Parameters.AddWithValue("@prguid", prguid.ToString)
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

    ' QR 

    Shared Sub GenerateQRCode(prguid As String, QR As String, ContentType As String, Data As Byte())

        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO OfficePurchaseRequestQR(prguid, QRcode, ContentType, Data) VALUES(@prguid, @QRcode, @ContentType, @Data)"
        cmd.Parameters.AddWithValue("@prguid", prguid.ToString)
        cmd.Parameters.AddWithValue("@QRcode", QR.ToString)
        cmd.Parameters.AddWithValue("@ContentType", QR.ToString)
        cmd.Parameters.AddWithValue("@Data", Data)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub


    Shared Function RetrieveQrCode(guid As String) As UserPR
        Dim con As New SqlConnection(Connection.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Data FROM OfficePurchaseRequestQR WHERE prguid=@prguid"
        cmd.Parameters.AddWithValue("@prguid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim qr As New UserPR
            While reader.Read

                Dim bytes As Byte() = DirectCast(reader("Data"), Byte())
                Dim s64String As String = Convert.ToBase64String(bytes, 0, bytes.Length)
                qr.Data = Convert.ToString("data:image/png;base64,") & s64String

            End While
            Return qr
            con.Close()
        End Using
    End Function

    



End Class
