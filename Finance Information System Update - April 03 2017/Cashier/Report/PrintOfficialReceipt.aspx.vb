Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports NumericCurrencyWord


Partial Class Cashier_Report_PrintOfficialReceipt
    Inherits System.Web.UI.Page


    Private Shared conString As String = WebConfigurationManager.ConnectionStrings("ApplicationServices").ConnectionString


    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadRecieptBreakDown()
        GetBreakDown()
    End Sub


    Dim total As Decimal = 0


    Protected Sub gvBreakDown_RowDataBound(sender As Object, e As GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then


            total += CType(e.Row.Cells(2).Text, Decimal)
            Me.lblTotalBreakDown.Text = total.ToString("#,##0.00")
            Dim ncm As New NumericCurrencyToWord
            AmountInWord2.Text = ncm.Convert(lblTotalBreakDown.Text.ToUpper, "Peso", "Centavo")

        End If

    End Sub




    Sub LoadRecieptBreakDown()

        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeReceiptRegistry WHERE GUID=@GUID"
        cmd.Parameters.AddWithValue("@GUID", Request.QueryString("guid").ToString)

        Using con
            con.Open()

            Dim reader As SqlDataReader = cmd.ExecuteReader

            While reader.Read

                Me.TransactionDate.Text = reader("TransactionDate").ToString.Replace("12:00:00 AM", "")
                Me.FundCode.Text = reader("AccountName").ToString
                Me.Payor.Text = reader("Payor").ToString
                If reader("AmountInCash") > 0 Then
                    Me.Cash.Text = "x"
                End If

                If reader("AmountInCheck") > 0 Then
                    Me.Check.Text = "x"
                    Me.CheckInfo.Text = reader("CheckInfo").ToString
                End If


                If reader("AmountInMoneyOrder") > 0 Then
                    Me.MoneyOrder.Text = "x"
                    Me.MoneyOrderInfo.Text = reader("MoneyOrderInfo").ToString
                End If

                Me.CollectingOfficer.Text = reader("CollectingOfficer").ToString

            End While

            con.Close()

        End Using


    End Sub



    Sub GetBreakDown()


        Dim con As New SqlConnection(conString.ToString)
        Dim cmd As New SqlCommand

        cmd.Connection = con
        cmd.CommandText = "SELECT * FROM OfficeRegistryBreakdown WHERE ReceiptRegistryGUID=@ReceiptRegistryGUID"
        cmd.Parameters.AddWithValue("@ReceiptRegistryGUID", Request.QueryString("guid").ToString)

        Using con
            con.Open()
            Dim reader As SqlDataReader = cmd.ExecuteReader
            Dim dt As New DataTable
            dt.Load(reader)
            Dim ds As New DataSet
            ds.Tables.Add(dt)
            gvBreakDown.DataSource = ds.Tables(0)
            gvBreakDown.DataBind()
            con.Close()

        End Using



    End Sub


End Class
