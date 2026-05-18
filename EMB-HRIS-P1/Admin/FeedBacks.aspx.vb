
Imports System.Data

Partial Class Admin_FeedBacks
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            ApplicationAccess()
            ReadFeedBack()

        End If

    End Sub


    '<!------------- Application Access ---------------------> 
    Sub ApplicationAccess()

        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString.ToLower())

        If AccessLevel.Value = 1 Then
        ElseIf AccessLevel.Value = 0 Then
            Response.Redirect("NotFound.aspx")
        End If

    End Sub

    '<!------------- FeedBack Chart --------------------->  
    Sub ReadFeedBackChart()

        Dim dt As DataTable = Dashboard.ReadFeedBacks()

        Dim sb As New StringBuilder

        For Each row As DataRow In dt.Rows
            sb.Append(" {y: '" + row("Category").ToString + "', a: " + row("CategoryCount").ToString + " },")
        Next

        ' PlaceHolder1.




    End Sub


    '<!------------- Read Feedbacks --------------------->  
    Sub ReadFeedBack()

        GvFeedBack.DataSource = Dashboard.ReadFeedBacks("df", "")
        GvFeedBack.DataBind()

    End Sub





End Class
