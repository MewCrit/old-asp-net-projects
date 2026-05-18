<%@ Page Language="VB" AutoEventWireup="false" Debug="true"  CodeFile="PrintOfficialReceipt.aspx.vb" Inherits="Cashier_Report_PrintOfficialReceipt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body style="font-family:Tahoma; font-size:8pt; margin:0;  ">
    <form id="form1" runat="server">
    <div style="padding-top:130px; " >
       
        <table style="width:333px; border:Solid 1px Black;" cellspacing="0"  >
            <tr>    
                <td style="text-align:right;  height:20px;    padding-right:5px;  " >
                    <asp:Label ID="TransactionDate" Font-Size="10pt" Font-Bold="true"   runat="server" Text=""></asp:Label></td>
            </tr>
            <tr>
                <td style="vertical-align:middle;   height:28px; " >
                    <table style="width:100%;" >
                        <tr>
                                        <td style="padding-left:70px; " >
                    <asp:Label ID="SystemOwner" runat="server" Text=""></asp:Label></td>
                   <td style=" text-align:right;  " >
                       <asp:Label ID="FundCode" runat="server" Text=""></asp:Label>
                   </td>        

                        </tr>
                    </table>
                </td>
            </tr>
            
            
            
             <tr>
                  <td style="padding-left:50px; vertical-align:middle; height:30px;   " >
                <asp:Label ID="Payor" runat="server" Text=""></asp:Label>
                </td>
            </tr>
            
                <tr>
                    <td style="height:35px; ">&nbsp;</td>
                </tr>
              <tr>
                <td style="height:168px; vertical-align:top;    padding-right:5px;  " >
                    <asp:GridView ID="gvBreakDown"   RowStyle-Height="20px"  RowStyle-VerticalAlign="top" OnRowDataBound="gvBreakDown_RowDataBound"  GridLines="NONE"   PageSize="8"  ShowHeader="false"   runat="server" AutoGenerateColumns="False">
                        <Columns>
                           
                            <asp:BoundField DataField="Particular" HeaderText="Nature" SortExpression="Particular" ItemStyle-Width="170px"  />
                            <asp:BoundField DataField="AccountCode" HeaderText="AccountCode" SortExpression="AccountCode" ItemStyle-Width="80px"  />
                            <asp:BoundField DataField="Amount"  ItemStyle-HorizontalAlign="right"  DataFormatString="{0:N}"  HeaderText="Amount" SortExpression="Amount"  ItemStyle-Width="100px"  />
                          
                        </Columns>
                    
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td style="text-align:right; font-weight:bold;  padding-right:5px; vertical-align:middle;  " >
                    <asp:Label ID="lblTotalBreakDown" Height="18px" runat="server" Text=""></asp:Label></td>
            </tr>
            
            <tr>
                <td style="padding-left:100px; "  >
                    <asp:Label ID="AmountInWord1" runat="server"   Height="20px"  Text="&nbsp;"></asp:Label></td>
            </tr>


            <tr>
                <td >
                    <asp:Label ID="AmountInWord2"  Height="25px"  runat="server" Text=""></asp:Label></td>
            </tr>


            <tr>
                <td style="vertical-align:top;"  >
                        <table    cellspacing="0"    >
                            <tr>
                                <td style="width:100px; vertical-align:middle;  padding-left:10px;  " >
                                    <table cellspacing ="0" >
                                        <tr>
                                            <td>
                                                <asp:Label ID="Cash"  Height="20px"   runat="server" Text=""></asp:Label></td>
                                                 
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Check"  Height="20px"  runat="server" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="CheckInfo" runat="server" Text=""></asp:Label></td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <asp:Label ID="MoneyOrder"  Height="20px"  runat="server" Text=""></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="MoneyOrderInfo" runat="server" Text=""></asp:Label></td>

                                        </tr>

                                    </table>
                                
                                </td>
                                
                              
                            </tr>
                        </table>
                
                    </td>
            </tr>
            <tr>
                <td style="height:80px; padding-left:100px; text-align:center;   " >
                    <asp:Label ID="CollectingOfficer" runat="server" Text=""></asp:Label>
                </td>
            </tr>
           
        </table>
        
    </div>
    </form>
</body>
</html>
