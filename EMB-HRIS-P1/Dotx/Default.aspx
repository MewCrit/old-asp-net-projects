<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Inherits="Dotx_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

  <%-- <script src="../plugins/jQuery/jQuery-2.1.4.min.js"></script>
   <script src="../Scripts/jquery.signalR-2.2.1.min.js"></script>
   <script src="../signalr/hubs"  type="text/javascript"></script>
     
     <script type="text/javascript"> 
         $(function () {
             var notify = $.connection.MyHub; 
             notify.client.displayStatus = function () {
                 $("#GridView1").html();
             }; 
             $.connection.hub.start();
         });
      </script> --%>
     
</head>
<body>
    <form id="form1" runat="server">
    <div>
        
     <%--   <asp:GridView ID="GridView1" runat="server"></asp:GridView>--%>

        <asp:FileUpload ID="FileUpload1" runat="server" />
        <asp:Button ID="Button1" runat="server" Text="Upload" />
    </div>
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    </form>
</body>
</html>
