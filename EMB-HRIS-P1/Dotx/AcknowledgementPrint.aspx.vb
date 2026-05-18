
Partial Class Dotx_AcknowledgementPrint
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim d As New Dotx
        d = Dotx.SelectAcknowledgement(Request.QueryString("dotx").ToString)
        lblDotx.Text = d.TrackNumber.ToString
        lblDate.Text = d.DocumentDate.ToString.Replace("12:00:00 AM", "")
        lblSender.Text = d.Sender.ToString
        lblAddress.Text = d.Address.ToString
        lblAcknowledgement.Text = "This to acknowlwedge receipt of the following " + d.Subject + " forwarded to " + d.Office + " - " + d.Remarks
        lblOffice.Text = d.Office.ToString + " " + d.SpecialNumber + " " + d.RoutedDate

    End Sub



End Class
