<%@ Page Language="VB" AutoEventWireup="false" Debug="true" CodeFile="Disbursements.aspx.vb" Inherits="Accounting_Reports_Disbursements" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Panel ID="Panel1" runat="server">

            <h2>Basic Disbursement Report</h2>

            Reported by : <asp:Label ID="lblreportedby" Font-Size="Medium"  runat="server" Text="Label"></asp:Label> <br />
            <asp:Label ID="lblDateExtracted" runat="server" Text=""></asp:Label><br />
           
            <hr />
            <asp:GridView ID="GridView1" Width="100%" ShowFooter="true"  AutoGenerateColumns="false"  runat="server">
                <Columns>
                      <asp:BoundField ItemStyle-Width="150px" DataField="ObligationCN" HeaderText="Voucher Number" />
                      <asp:BoundField ItemStyle-Width="150px" DataField="Type" HeaderText="Expense Type" />
                      <asp:BoundField ItemStyle-Width="250px" DataField="Payee" HeaderText="Payee" />
                     <asp:TemplateField ItemStyle-Width="150px" HeaderText="Disbursement Date">
                        <ItemTemplate>
                            <asp:Label ID="DisburseDate" runat="server" Text='<%#Eval("DisburseDate", "{0:MMM dd, yyyy}")%>' />
                        </ItemTemplate>
                        <FooterTemplate>
                           <b>TOTAL:</b> 
                        </FooterTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField ItemStyle-Width="150px" HeaderText="Amount (a)">
                        <ItemTemplate>
                            <asp:Label ID="lblGrossAmount" runat="server" Text='<%#Eval("DisAmount", "{0:N}")%>' />
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lbltotal1" Font-Bold="true"  runat="server" Text="Label"></asp:Label>
                        </FooterTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField ItemStyle-Width="150px" HeaderText="Tax Deduction (b)">
                        <ItemTemplate>
                            <asp:Label ID="lblDeductAmount" runat="server" Text='<%#Eval("DisLessAmount", "{0:N}")%>' />
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lbltotal2" runat="server"  Font-Bold="true"  Text="Label"></asp:Label>

                        </FooterTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField ItemStyle-Width="150px" HeaderText="Total (a-b)">
                        <ItemTemplate>
                            <asp:Label ID="lblDisAmountTotal" runat="server" Text='<%#Eval("DisAmountTotal", "{0:N}")%>' />
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:Label ID="lbltotal3" runat="server"  Font-Bold="true"  Text="Label"></asp:Label>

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
