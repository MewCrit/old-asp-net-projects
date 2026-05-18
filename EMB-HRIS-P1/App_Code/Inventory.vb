Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports System.Web.Services
Imports System.IO

Public Class Inventory

    Inherits UserProfile

    Private Shared invString As String = WebConfigurationManager.ConnectionStrings("InvString").ConnectionString
    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString




    Shared Sub InsertNewItem(guid As String, PropertyNumber As String, UserId As String, FullName As String, IDno As String, Office As String, Article As String, Product As String, Price As Decimal, Year As String, unit As String, Status As String, DateAcquired As String, AccountCode As String, SerialNumber As String, ModelNumber As String, Description As String, OtherStatus As String, LifeCycle As Integer, CreatedBy As String, CreatedDate As String, UpdatedBy As String, UpdatedDate As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM Item WHERE guid=@guid "
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        cmd.Parameters.AddWithValue("@PropertyNumber", PropertyNumber.ToString)
        cmd.Parameters.AddWithValue("@UserId", UserId.ToString)
        cmd.Parameters.AddWithValue("@FullName", FullName.ToString)
        cmd.Parameters.AddWithValue("@IDno", IDno.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Article", Article.ToString)
        cmd.Parameters.AddWithValue("@Product", Product.ToString)
        cmd.Parameters.AddWithValue("@Price", Price)
        cmd.Parameters.AddWithValue("@Year", Year.ToString)
        cmd.Parameters.AddWithValue("@unit", unit.ToString)
        cmd.Parameters.AddWithValue("@Status", Status.ToString)
        cmd.Parameters.AddWithValue("@DateAcquired", DateAcquired.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", AccountCode.ToString)
        cmd.Parameters.AddWithValue("@SerialNumber", SerialNumber.ToString)
        cmd.Parameters.AddWithValue("@ModelNumber", ModelNumber.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        cmd.Parameters.AddWithValue("@OtherStatus", OtherStatus.ToString)
        cmd.Parameters.AddWithValue("@LifeCycle", LifeCycle)
        cmd.Parameters.AddWithValue("@CreatedBy", CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = " UPDATE Item SET  PropertyNumber=@PropertyNumber, UserId=@UserId, FullName=@FullName, IDno=@IDno, Office=@Office, Article=@Article, Product=@Product, Price=@Price, Year=@Year, unit=@unit, Status=@Status, DateAcquired=@DateAcquired, AccountCode=@AccountCode, SerialNumber=@SerialNumber, ModelNumber=@ModelNumber, Description=@Description, OtherStatus=@OtherStatus, LifeCycle=@LifeCycle, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE guid=@guid"
            Else
                cmd.CommandText = " INSERT INTO Item(guid, PropertyNumber, UserId, FullName, IDno, Office, Article, Product, Price, Year, unit, Status, DateAcquired, AccountCode, SerialNumber, ModelNumber, Description, OtherStatus, LifeCycle, CreatedBy, CreatedDate) VALUES(@guid, @PropertyNumber, @UserId, @FullName, @IDno, @Office, @Article, @Product, @Price, @Year, @unit, @Status, @DateAcquired, @AccountCode, @SerialNumber, @ModelNumber, @Description, @OtherStatus, @LifeCycle, @CreatedBy, @CreatedDate)"
            End If
            cmd.ExecuteNonQuery()

            con.Close()

        End Using

    End Sub


    Shared Sub InsertPhoto(ItemGuid As String, FileName As String, FilePath As String, FileSize As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM ItemPhotos WHERE ItemGuid=@ItemGuid "
        cmd.Parameters.AddWithValue("@ItemGuid", ItemGuid.ToString)
        cmd.Parameters.AddWithValue("@FileName", FileName.ToString)
        cmd.Parameters.AddWithValue("@FilePath", FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", FileSize.ToString)

        Using con
            con.Open()

            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE ItemPhotos SET FileName=@FileName, FilePath=@FilePath, FileSize=@FileSize WHERE ItemGuid=@ItemGuid"
            Else
                cmd.CommandText = "INSERT INTO ItemPhotos(ItemGuid, FileName, FilePath, FileSize) VALUES(@ItemGuid, @FileName, @FilePath, @FileSize)"

            End If
            cmd.ExecuteNonQuery()

            con.Close()

        End Using


    End Sub

    Shared Function DisplayAllItems(search As String, code As String) As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Item.guid, Item.PropertyNumber, Item.Product, Item.FullName, Item.AccountCode, Item.Status, Item.DateAcquired, ItemPhotos.FilePath  FROM Item LEFT JOIN ItemPhotos ON Item.guid=ItemPhotos.ItemGuid WHERE  (Item.PropertyNumber LIKE '%' + @s + '%' OR Item.FullName LIKE '%' + @s + '%' OR Item.Product LIKE '%' + @s + '%')"


        'If Not String.IsNullOrEmpty(search.ToString) Then
        '    cmd.CommandText += " "
        'End If 

        If Not String.IsNullOrEmpty(code.ToString) Then
            cmd.CommandText += " AND (AccountCode=@AccountCode)"
        End If



        cmd.Parameters.AddWithValue("@s", search.ToString)
        cmd.Parameters.AddWithValue("@AccountCode", code.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function

    Shared Function DisplayMyItems(UserId As String) As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Item.guid, Item.PropertyNumber, Item.Product, Item.FullName, Item.AccountCode, Item.Status, Item.DateAcquired, ItemPhotos.FilePath  FROM Item LEFT JOIN ItemPhotos ON Item.guid=ItemPhotos.ItemGuid WHERE UserID=@UserID ORDER BY DateAcquired "

        cmd.Parameters.AddWithValue("@UserID", UserId.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using



    End Function


    Public Shared Function CheckFileType(ByVal fn As String) As Boolean
        Dim ext As String = Path.GetExtension(fn)
        Select Case ext.ToLower()
            Case ".png"
                Return True
            Case ".jpg"
                Return True
            Case ".jpeg"
                Return True
            Case ".bmp"
                Return True
            Case Else
                Return False
        End Select
    End Function



    Shared Function GetEmployee() As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT  UserId, EmployeeNumber, FullName, Office FROM UsersLedger ORDER BY FullName"

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Function GetAccountCode() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT AccountCode, Description FROM AccountCodes UNION SELECT NULL, NULL FROM AccountCodes ORDER BY AccountCode  "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function



    Shared Function GetStatus() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT Status FROM Status UNION SELECT NULL FROM Status     "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function


    Shared Function GetOtherStatus() As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT OtherStatuses FROM OtherStatuses UNION SELECT NULL FROM OtherStatuses     "

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
        End Using

    End Function




    ' item Profile

    Private _guid As String
    Public Property guid() As String
        Get
            Return _guid
        End Get
        Set(ByVal value As String)
            _guid = value
        End Set
    End Property
    Private _PropertyNumber As String
    Public Property PropertyNumber() As String
        Get
            Return _PropertyNumber
        End Get
        Set(ByVal value As String)
            _PropertyNumber = value
        End Set
    End Property
    Private _IDno As String
    Public Property IDno() As String
        Get
            Return _IDno
        End Get
        Set(ByVal value As String)
            _IDno = value
        End Set
    End Property
    Private _Article As String
    Public Property Article() As String
        Get
            Return _Article
        End Get
        Set(ByVal value As String)
            _Article = value
        End Set
    End Property

    Private _Product As String
    Public Property Product() As String
        Get
            Return _Product
        End Get
        Set(ByVal value As String)
            _Product = value
        End Set
    End Property
    Private _Price As Decimal
    Public Property Price() As Decimal
        Get
            Return _Price
        End Get
        Set(ByVal value As Decimal)
            _Price = value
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
    Private _unit As String
    Public Property unit() As String
        Get
            Return _unit
        End Get
        Set(ByVal value As String)
            _unit = value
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
    Private _DateAcquired As String
    Public Property DateAcquired() As String
        Get
            Return _DateAcquired
        End Get
        Set(ByVal value As String)
            _DateAcquired = value
        End Set
    End Property
    Private _AccountCode As String
    Public Property AccountCode() As String
        Get
            Return _AccountCode
        End Get
        Set(ByVal value As String)
            _AccountCode = value
        End Set
    End Property
    Private _SerialNumber As String
    Public Property SerialNumber() As String
        Get
            Return _SerialNumber
        End Get
        Set(ByVal value As String)
            _SerialNumber = value
        End Set
    End Property
    Private _ModelNumber As String
    Public Property ModelNumber() As String
        Get
            Return _ModelNumber
        End Get
        Set(ByVal value As String)
            _ModelNumber = value
        End Set
    End Property
    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Private _OtherStatus As String
    Public Property OtherStatus() As String
        Get
            Return _OtherStatus
        End Get
        Set(ByVal value As String)
            _OtherStatus = value
        End Set
    End Property
    Private _LifeCycle As Integer
    Public Property LifeCycle() As Integer
        Get
            Return _LifeCycle
        End Get
        Set(ByVal value As Integer)
            _LifeCycle = value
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


    Shared Function GetItemProfile(guid As String) As Inventory

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "SELECT Item.*, ItemPhotos.* FROM Item LEFT JOIN ItemPhotos ON Item.guid=ItemPhotos.ItemGuid WHERE Item.guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim t As New Inventory
            While reader.Read

                ' Item

                t.guid = reader("guid").ToString
                t.PropertyNumber = reader("PropertyNumber").ToString
                t.UserId = reader("UserId").ToString
                t.FullName = reader("FullName").ToString
                t.IDno = reader("IDno").ToString
                t.Office = reader("Office").ToString
                t.Article = reader("Article").ToString
                t.Product = reader("Product").ToString
                t.Price = reader("Price")
                t.Year = reader("Year").ToString
                t.unit = reader("unit").ToString
                t.Status = reader("Status").ToString
                t.DateAcquired = reader("DateAcquired").ToString
                t.AccountCode = reader("AccountCode").ToString
                t.SerialNumber = reader("SerialNumber").ToString
                t.ModelNumber = reader("ModelNumber").ToString
                t.Description = reader("Description").ToString
                t.OtherStatus = reader("OtherStatus").ToString
                t.LifeCycle = reader("LifeCycle").ToString
                t.CreatedBy = reader("CreatedBy").ToString
                t.CreatedDate = reader("CreatedDate").ToString
                t.UpdatedBy = reader("UpdatedBy").ToString
                t.UpdatedDate = reader("UpdatedDate").ToString

                ' ItemPhotos

                t.FileName = reader("FileName").ToString
                t.FilePath = reader("FilePath").ToString
                t.FileSize = reader("FileSize").ToString

            End While
            Return t
            con.Close()
        End Using


    End Function




    Shared Sub DeleteItem(guid As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM Item WHERE guid=@guid"
        cmd.Parameters.AddWithValue("@guid", guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



    Shared Sub InsertNewFile(ItemGuid As String, FileName As String, FileSize As String, FilePath As String, DateUploaded As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO ItemAttachments( ItemGuid, FileName, FileSize, FilePath, DateUploaded) VALUES( @ItemGuid, @FileName, @FileSize, @FilePath, @DateUploaded )"

        cmd.Parameters.AddWithValue("@ItemGuid", ItemGuid.ToString)
        cmd.Parameters.AddWithValue("@FileName", FileName.ToString)
        cmd.Parameters.AddWithValue("@FileSize", FileSize.ToString)
        cmd.Parameters.AddWithValue("@FilePath", FilePath.ToString)
        cmd.Parameters.AddWithValue("@DateUploaded", DateUploaded.ToString)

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
        cmd.CommandText = "DELETE FROM ItemAttachments WHERE id=@id"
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
        cmd.CommandText = "SELECT * FROM ItemAttachments"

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



Public Class StockInventory

    Private Shared invString As String = WebConfigurationManager.ConnectionStrings("InvString").ConnectionString
    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("conString").ConnectionString

    ' stock_card


    Private _Guid As String
    Public Property Guid() As String
        Get
            Return _Guid
        End Get
        Set(ByVal value As String)
            _Guid = value
        End Set
    End Property
    Private _StockCode As String
    Public Property StockCode() As String
        Get
            Return _StockCode
        End Get
        Set(ByVal value As String)
            _StockCode = value
        End Set
    End Property
    Private _Product As String
    Public Property Product() As String
        Get
            Return _Product
        End Get
        Set(ByVal value As String)
            _Product = value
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
    Private _Amount As Decimal
    Public Property Amount() As Decimal
        Get
            Return _Amount
        End Get
        Set(ByVal value As Decimal)
            _Amount = value
        End Set
    End Property
    Private _unit As String
    Public Property unit() As String
        Get
            Return _unit
        End Get
        Set(ByVal value As String)
            _unit = value
        End Set
    End Property
    Private _Description As String
    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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
    Private _Editedby As String
    Public Property Editedby() As String
        Get
            Return _Editedby
        End Get
        Set(ByVal value As String)
            _Editedby = value
        End Set
    End Property
    Private _EditedDate As String
    Public Property EditedDate() As String
        Get
            Return _EditedDate
        End Get
        Set(ByVal value As String)
            _EditedDate = value
        End Set
    End Property



    ' stock_transaction
    Private _StockGuid As String
    Public Property StockGuid() As String
        Get
            Return _StockGuid
        End Get
        Set(ByVal value As String)
            _StockGuid = value
        End Set
    End Property
    Private _TransactionDate As String
    Public Property TransactionDate() As String
        Get
            Return _TransactionDate
        End Get
        Set(ByVal value As String)
            _TransactionDate = value
        End Set
    End Property
    Private _TransactAmount As Decimal
    Public Property TransactAmount() As Decimal
        Get
            Return _TransactAmount
        End Get
        Set(ByVal value As Decimal)
            _TransactAmount = value
        End Set
    End Property
    Private _Quantity As Integer
    Public Property Quantity() As Integer
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Integer)
            _Quantity = value
        End Set
    End Property
    Private _RequestedBy As String
    Public Property RequestedBy() As String
        Get
            Return _RequestedBy
        End Get
        Set(ByVal value As String)
            _RequestedBy = value
        End Set
    End Property
    Private _RequestedOffice As String
    Public Property RequestedOffice() As String
        Get
            Return _RequestedOffice
        End Get
        Set(ByVal value As String)
            _RequestedOffice = value
        End Set
    End Property
    Private _RequestedDate As String
    Public Property RequestedDate() As String
        Get
            Return _RequestedDate
        End Get
        Set(ByVal value As String)
            _RequestedDate = value
        End Set
    End Property
    Private _Accepted As Boolean
    Public Property Accepted() As Boolean
        Get
            Return _Accepted
        End Get
        Set(ByVal value As Boolean)
            _Accepted = value
        End Set
    End Property


    'stock_add
    Private _Remarks As String
    Public Property Remarks() As String
        Get
            Return _Remarks
        End Get
        Set(ByVal value As String)
            _Remarks = value
        End Set
    End Property
    Private _Oty As Integer
    Public Property Oty() As Integer
        Get
            Return _Oty
        End Get
        Set(ByVal value As Integer)
            _Oty = value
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
    Private _AddedBy As String
    Public Property AddedBy() As String
        Get
            Return _AddedBy
        End Get
        Set(ByVal value As String)
            _AddedBy = value
        End Set
    End Property

    'stock request
    Private _Transactguid As String
    Public Property Transactguid() As String
        Get
            Return _Transactguid
        End Get
        Set(ByVal value As String)
            _Transactguid = value
        End Set
    End Property
    Private _Name As String
    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property
    Private _EmployeeNo As String
    Public Property EmployeeNo() As String
        Get
            Return _EmployeeNo
        End Get
        Set(ByVal value As String)
            _EmployeeNo = value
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

    Public Sub InsertCard(stc As StockInventory)
        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM stock_card WHERE Guid=@Guid"

        cmd.Parameters.AddWithValue("@Guid", stc.Guid)

        cmd.Parameters.AddWithValue("@StockCode", stc.StockCode.ToString)
        cmd.Parameters.AddWithValue("@FilePath", stc.FilePath.ToString)
        cmd.Parameters.AddWithValue("@FileSize", stc.FileSize.ToString)
        cmd.Parameters.AddWithValue("@Product", stc.Product.ToString)
        cmd.Parameters.AddWithValue("@Amount", stc.Amount)
        cmd.Parameters.AddWithValue("@unit", stc.unit.ToString)
        cmd.Parameters.AddWithValue("@Description", stc.Description.ToString)
        cmd.Parameters.AddWithValue("@CreatedBy", stc.CreatedBy.ToString)
        cmd.Parameters.AddWithValue("@CreatedDate", stc.CreatedDate.ToString)
        cmd.Parameters.AddWithValue("@Editedby", stc.Editedby.ToString)
        cmd.Parameters.AddWithValue("@EditedDate", stc.EditedDate.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE stock_card SET StockCode=@StockCode, FilePath=@FilePath, FileSize=@FileSize, Product=@Product, Amount=@Amount,  unit=@unit, Description=@Description, Editedby=@Editedby, EditedDate=@EditedDate WHERE  Guid=@Guid"
            Else
                cmd.CommandText = "INSERT INTO stock_card(Guid, StockCode, FilePath, FileSize, Product, Amount, unit, Description, CreatedBy, CreatedDate) VALUES (@Guid, @StockCode, @FilePath, @FileSize, @Product, @Amount, @unit, @Description, @CreatedBy, @CreatedDate)"

            End If
            cmd.ExecuteNonQuery()



            con.Close()
        End Using
    End Sub

    Public Function ReadCard(search As String) As DataTable
        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM stock_card WHERE Product LIKE '%' + @s + '%' ORDER BY CreatedDate DESC"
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


    Shared Function ReadCardDetails(guid As String) As StockInventory
        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM stock_card WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", guid.ToString)
        Dim si As New StockInventory

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                si.Guid = reader("Guid").ToString
                si.StockCode = reader("StockCode").ToString
                si.FilePath = reader("FilePath").ToString
                si.FileSize = reader("FileSize").ToString
                si.Amount = reader("Amount")
                si.Product = reader("Product").ToString
                si.unit = reader("unit").ToString
                si.Description = reader("Description").ToString
                si.CreatedBy = reader("CreatedBy").ToString
                si.CreatedDate = reader("CreatedDate").ToString


            End While

            con.Close()
        End Using
        Return si
    End Function

    Public Sub DeleteCard(Guid As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "DELETE FROM stock_card WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@id", Guid)
        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Public Sub InsertStockTransaction(st As StockInventory, transactiontype As String)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        Using con

            con.Open()
            cmd.CommandText = "INSERT INTO stock_transaction(Guid, StockGuid, StockCode, TransactionDate, TransactAmount, Quantity, RequestedBy, RequestedOffice, RequestedDate, Accepted) VALUES(@Guid, @StockGuid, @StockCode, @TransactionDate, @TransactAmount, @Quantity, @RequestedBy, @RequestedOffice, @RequestedDate, @Accepted)"
            cmd.Parameters.AddWithValue("@Guid", st.Guid)
            cmd.Parameters.AddWithValue("@StockGuid", st.StockGuid.ToString)
            cmd.Parameters.AddWithValue("@StockCode", st.StockCode.ToString)
            cmd.Parameters.AddWithValue("@TransactionDate", st.TransactionDate.ToString)
            cmd.Parameters.AddWithValue("@TransactAmount", st.TransactAmount)
            cmd.Parameters.AddWithValue("@Quantity", st.Quantity)
            cmd.Parameters.AddWithValue("@RequestedBy", st.RequestedBy.ToString)
            cmd.Parameters.AddWithValue("@RequestedOffice", st.RequestedOffice.ToString)
            cmd.Parameters.AddWithValue("@RequestedDate", st.RequestedDate.ToString)
            cmd.Parameters.AddWithValue("@Accepted", st.Accepted)
            cmd.ExecuteNonQuery()

            Select Case transactiontype.ToLower

                Case "add"
                    cmd.CommandText = "INSERT INTO stock_add(TransactGuid, Remarks, Oty, DateAdded, AddedBy) VALUES(@AddTransactGuid, @Remarks, @Oty, @DateAdded, @AddedBy)"

                    cmd.Parameters.AddWithValue("@AddTransactGuid", st.Transactguid.ToString)
                    cmd.Parameters.AddWithValue("@Remarks", st.Remarks.ToString)
                    cmd.Parameters.AddWithValue("@Oty", st.Quantity)
                    cmd.Parameters.AddWithValue("@DateAdded", st.DateAdded.ToString)
                    cmd.Parameters.AddWithValue("@AddedBy", st.AddedBy.ToString)
                    cmd.ExecuteNonQuery()

                Case "request"
                    cmd.CommandText = "INSERT INTO stock_request(Transactguid, Name, Qty, Remarks, EmployeeNo, Office, CreatedDate) VALUES(@RequestTransactguid, @Name, @Qty, @RRemarks, @EmployeeNo, @Office, @CreatedDate)"

                    cmd.Parameters.AddWithValue("@RequestTransactguid", st.Transactguid.ToString)
                    cmd.Parameters.AddWithValue("@Name", st.Name.ToString)
                    cmd.Parameters.AddWithValue("@Qty", st.Quantity)
                    cmd.Parameters.AddWithValue("@RRemarks", st.Remarks.ToString)
                    cmd.Parameters.AddWithValue("@EmployeeNo", st.EmployeeNo.ToString)
                    cmd.Parameters.AddWithValue("@Office", st.Office.ToString)
                    cmd.Parameters.AddWithValue("@CreatedDate", st.CreatedDate.ToString)
                    cmd.ExecuteNonQuery()

            End Select
            con.Close()

        End Using
    End Sub

    Shared Sub DeleteTransaction(id As Integer)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand '

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM stock_transaction WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        End Using

    End Sub

    Shared Function ReadStockTransaction(Guid As String) As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM stock_transaction WHERE StockGuid=@StockGuid AND Accepted=1"
        cmd.Parameters.AddWithValue("@StockGuid", Guid)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()

        End Using


    End Function


    Shared Function MyListofRequest(office As String, search As String) As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT stock_card.Product,  stock_transaction.*, stock_request.* FROM stock_transaction    INNER JOIN stock_request ON  stock_transaction.Guid=stock_request.TransactGuid INNER JOIN stock_card ON stock_card.Guid=stock_transaction.StockGuid WHERE Office=@Office"

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " And stock_request.Name Like '%' + @s + '%' "
        End If

        cmd.CommandText += " ORDER BY stock_request.CreatedDate DESC"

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




    Shared Function MyListofRequest(search As String) As DataTable

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT stock_card.Product,  stock_transaction.*, stock_request.* FROM stock_transaction    INNER JOIN stock_request ON  stock_transaction.Guid=stock_request.TransactGuid INNER JOIN stock_card ON stock_card.Guid=stock_transaction.StockGuid "

        If Not String.IsNullOrEmpty(search.ToString) Then
            cmd.CommandText += " And stock_request.Name Like '%' + @s + '%' "
        End If

        cmd.CommandText += " ORDER BY stock_request.CreatedDate DESC"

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


    Shared Sub UpdateQuantity(Guid As String, Qty As Integer)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        Using con
            con.Open()

            cmd.CommandText = "UPDATE stock_transaction SET  Quantity=@Quantity WHERE Guid=@Guid"

            cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
            cmd.Parameters.AddWithValue("@Quantity", Qty)

            cmd.ExecuteNonQuery()

            cmd.CommandText = "UPDATE stock_request SET  Qty=@Qty WHERE Transactguid=@Transactguid"

            cmd.Parameters.AddWithValue("@Transactguid", Guid.ToString)
            cmd.Parameters.AddWithValue("@Qty", Qty)

            cmd.ExecuteNonQuery()

            con.Close()
        End Using
    End Sub


    Shared Sub ApprovedTransaction(Guid As String, Accepted As Boolean)

        Dim con As New SqlConnection(invString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "UPDATE stock_transaction SET Accepted=@Accepted WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Accepted", Accepted)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub







End Class






Public Class Stocking

    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("InvString").ConnectionString

    ''' <summary>
    ''' ' Stock Item
    ''' </summary> 

    Shared Sub InsertStocks(Guid As String, Product As String, Description As String, Available As String, Price As Decimal, Picture As String, DateAdded As String, AsOff As String, AddedBy As String, UpdatedBy As String, UpdatedDate As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT COUNT(*) FROM StockItem WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)
        cmd.Parameters.AddWithValue("@Product", Product.ToString)
        cmd.Parameters.AddWithValue("@Description", Description.ToString)
        cmd.Parameters.AddWithValue("@Available", Available)
        cmd.Parameters.AddWithValue("@Price", Price)
        cmd.Parameters.AddWithValue("@Picture", Picture.ToString)
        cmd.Parameters.AddWithValue("@AsOff", AsOff.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)
        cmd.Parameters.AddWithValue("@AddedBy", AddedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedBy", UpdatedBy.ToString)
        cmd.Parameters.AddWithValue("@UpdatedDate", UpdatedDate.ToString)

        Using con
            con.Open()
            If cmd.ExecuteScalar > 0 Then
                cmd.CommandText = "UPDATE StockItem SET Product=@Product, Description=@Description, Available=@Available, Price=@Price, Picture=@Picture, AsOff=@AsOff, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate WHERE Guid=@Guid "
            Else
                cmd.CommandText = "INSERT INTO StockItem(Guid, Product, Description, Available, Price, Picture,  DateAdded, AsOff, AddedBy ) VALUES (@Guid, @Product, @Description, @Available, @Price, @Picture, @DateAdded, @AsOff, @AddedBy)"
            End If
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Sub DeleteStock(Guid As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE  FROM StockItem WHERE Guid=@Guid"
        cmd.Parameters.AddWithValue("@Guid", Guid.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub

    Shared Function ReadStock(search As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM StockItem WHERE Product LIKE '%' + @s + '%' ORDER BY DateAdded"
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


    ' Stock Client


    Shared Sub InsertClient(StockGuid As String, Name As String, EmployeeNo As String, Office As String, Quantity As Integer, Remarks As String, DateAdded As String, Addedby As String)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand()

        cmd.Connection = con
        cmd.CommandText = "INSERT INTO StockClient(StockGuid, Name, EmployeeNo, Office, Quantity, Remarks, DateAdded, Addedby) VALUES (@StockGuid, @Name, @EmployeeNo, @Office, @Quantity, @Remarks, @DateAdded, @Addedby)"
        cmd.Parameters.AddWithValue("@StockGuid", StockGuid.ToString)
        cmd.Parameters.AddWithValue("@Name", Name.ToString)
        cmd.Parameters.AddWithValue("@EmployeeNo", EmployeeNo.ToString)
        cmd.Parameters.AddWithValue("@Office", Office.ToString)
        cmd.Parameters.AddWithValue("@Quantity", Quantity)
        cmd.Parameters.AddWithValue("@Remarks", Remarks.ToString)
        cmd.Parameters.AddWithValue("@DateAdded", DateAdded.ToString)
        cmd.Parameters.AddWithValue("@Addedby", Addedby.ToString)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Sub DeleteClientRequest(id As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "DELETE FROM StockClient WHERE id=@id"
        cmd.Parameters.AddWithValue("@id", id)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub


    Shared Function ReadClientRequest(StockGuid As String) As DataTable

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM StockClient WHERE StockGuid=@StockGuid"
        cmd.Parameters.AddWithValue("@StockGuid", StockGuid.ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Return dt
            con.Close()
        End Using

    End Function



    Shared Sub UpdateAvailableStocks(Guid As String, qty As Integer)

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand
        cmd.Connection = con
        cmd.CommandText = "UPDATE StockItem  SET Available=Available + @Quantity WHERE Guid=@Guid "
        cmd.Parameters.AddWithValue("@Guid", Guid)
        cmd.Parameters.AddWithValue("@Quantity", qty)

        Using con
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End Using

    End Sub



End Class
