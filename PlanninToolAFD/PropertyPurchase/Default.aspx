<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" debug="true" Inherits="PropertyPurchase_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
   <h2>Auo Generate PR QR Code DEMO</h2> 
        <hr />
        <asp:PlaceHolder ID="plBarCode" runat="server" />
    </div>
        <asp:Image ID="Image1" runat="server" />
        <asp:HyperLink ID="HyperLink1" runat="server">HyperLink</asp:HyperLink>
    </form>
</body>
</html>
