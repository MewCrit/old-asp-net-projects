<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Release.aspx.vb"   Inherits="Cashier_Report_Release" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
       <asp:Panel ID="Panel1" runat="server">

            <h2>Basic Release Report</h2>
           <br />
             Account Name: <asp:Label ID="lblAccountName" Font-Size="Medium" Font-Bold="true"   runat="server" Text="Label"></asp:Label><br />
           Payment Mode: <asp:Label ID="lblPaymentMode" Font-Size="Medium" Font-Bold="true"   runat="server" Text="Label"></asp:Label><br />
              Reported by : <asp:Label ID="lblreportedby" Font-Size="Medium"  runat="server" Text="Label"></asp:Label> <br />
            <asp:Label ID="lblDateExtracted" runat="server" Text=""></asp:Label><br />
          
            <hr />
            <asp:GridView ID="GridView1" Width="100%" ShowFooter="true"  AutoGenerateColumns="false"  runat="server">
                <Columns>
                      <asp:BoundField ItemStyle-Width="150px" DataField="Payee" ItemStyle-HorizontalAlign="Center"  HeaderText="Payee" />
                      <asp:BoundField ItemStyle-Width="150px" DataField="DisburseCN" ItemStyle-HorizontalAlign="Center"  HeaderText="Voucher Number" />
                      <asp:BoundField ItemStyle-Width="250px" DataField="ModeofPayment" ItemStyle-HorizontalAlign="Center"   HeaderText="Mode of Payment" />
                      <asp:BoundField ItemStyle-Width="150px" DataField="ReleasesCN" HeaderText="Release Control Number" />
                      <asp:BoundField ItemStyle-Width="150px" DataField="ORnumber"   HeaderText="OR Number" />
                      <asp:BoundField ItemStyle-Width="150px" DataField="RelesDate" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:MMM dd, yyyy}"   HeaderText="Date" />
                 
                        <asp:TemplateField ItemStyle-Width="150px" HeaderText="Amount" ItemStyle-HorizontalAlign="Right" >
                            <ItemTemplate>
                                <asp:Label ID="lblReleaseAmount" runat="server" Text='<%#Eval("RelAmount", "{0:N}")%>' />
                            </ItemTemplate>
                            <FooterTemplate  > 
                               
                                <div style="text-align:right">
                                    <asp:Label ID="lblTotalReleaseAmount" Font-Bold="true"  runat="server" Text="" />

                                </div>   
                            </FooterTemplate>
                        </asp:TemplateField>

                      
                </Columns>

            </asp:GridView>


        </asp:Panel>
    </div>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" style="display:none"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

    </form>
</body>
</html>
