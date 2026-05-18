<%@ Application Language="VB" %>
<%@ Import Namespace="System.Web.Optimization" %>
<%@ Import Namespace="System.Data.SqlClient" %>
<%@ Import Namespace="System.Configuration" %>
<%@ Import Namespace="Microsoft.AspNet.SignalR" %>
<%@ Import Namespace="System.Globalization" %>
<%@ Import Namespace="System.Threading" %>

<script runat="server">


    ReadOnly conString As String = ConfigurationManager.ConnectionStrings("DotxString").ConnectionString


    Protected Sub Application_BeginRequest(sender As [Object], e As EventArgs)

        Dim newCulture As CultureInfo = DirectCast(System.Threading.Thread.CurrentThread.CurrentCulture.Clone(), CultureInfo)
        newCulture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy"
        newCulture.DateTimeFormat.DateSeparator = "/"
        Thread.CurrentThread.CurrentCulture = newCulture
    End Sub

    Sub Application_Start(ByVal sender As Object, ByVal e As EventArgs)


        'BundleConfig.RegisterBundles(BundleTable.Bundles)
        'SqlDependency.Start(conString.ToString)



    End Sub

    Sub Application_End(ByVal sender As Object, ByVal e As EventArgs)
        SqlDependency.Stop(conString.ToString)

    End Sub

    Sub Application_Error(ByVal sender As Object, ByVal e As EventArgs)
        ' Code that runs when an unhandled error occurs
    End Sub

    Sub Session_Start(ByVal sender As Object, ByVal e As EventArgs)

        'If Session("LoginUserName") Is Nothing Then
        '    Response.Redirect("~/Accounts/Login.aspx")
        'End If

    End Sub

    Sub Session_End(ByVal sender As Object, ByVal e As EventArgs)

    End Sub

</script>