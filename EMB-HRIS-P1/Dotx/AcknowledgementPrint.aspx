<%@ Page Language="VB" AutoEventWireup="false" CodeFile="AcknowledgementPrint.aspx.vb" Inherits="Dotx_AcknowledgementPrint" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <script type="text/javascript" language="javascript">  
        window.print(); 
        window.onfocus = function() { window.close(); 
        window.resizeTo(screen.availWidth + (2 * offset), screen.availHeight + (2 * offset)); 
        }
      </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div style="text-align: center">
                <img src="../img/DENR_Logo.png" height="120" width="120" />
                <h4>ENVIRONMENT MANAGEMENT BUREAU<br />
                    DOCUMENT TRACKING SYSTEM
                </h4>
            </div>
            <br />
            <br />
            <div style="text-align: center">

                <table width="100%">
                    <tr>
                        <td><b>Name</b> :
                            <asp:Label ID="lblSender" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td><b>Date:  </b>
                            <asp:Label ID="lblDate" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                    <tr>
                        <td><b>Address</b> :
                            <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label>
                        </td>
                        <td><b>DOTX: </b>
                            <asp:Label ID="lblDotx" runat="server" Text="Label"></asp:Label></td>
                    </tr>
                </table>

            </div>
            <br />
            <br />
            <div style="text-align: center">
                <h3>ACKNOWLEDGEMENT RECEIPT</h3>

                <br />
                <p> <asp:Label ID="lblAcknowledgement" runat="server" Text="Label"></asp:Label>
                </p> 
            <br />
            <br />
            <br />
           The said document was refered to  <asp:Label ID="lblOffice" runat="server" Text="Label"></asp:Label>
                </div>
        </div>
    </form>
</body>
</html>
