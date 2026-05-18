<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ResponsibilityCenter.aspx.vb" Inherits="Budget_Reportings_ResponsibilityCenter" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
      <div>
        <asp:Panel ID="Panel1" runat="server">

    <div style="font-family:Tahoma">
    <h2> <asp:Label ID="lblSource" runat="server" Text="Label"></asp:Label> Obligation: Report of <asp:Label ID="lblMonth" runat="server" Text=""></asp:Label> to <asp:Label ID="lblyear" runat="server" Text=""></asp:Label> </h2>
        <br />
        
        <table>
             <tr>
                <td>Agency</td><td>Environment Management Bureau</td>
            </tr>
              <tr>
                <td>Organization Code</td><td>10 002 00 00000</td>
            </tr>
            <tr>
                <td>Date Reported:&nbsp;</td> <td> <asp:Label ID="lbldate" runat="server" Text="Label"></asp:Label></td>
            </tr>
            <tr>
                <td>Made by:&nbsp;</td> <td> <asp:Label ID="lblreportedby" runat="server" Text="Label"></asp:Label></td>
                 <td></td>
            </tr>
           
        </table>
        <hr />



    </div>
 <asp:GridView ID="GridView1" runat="server" CssClass="table-bordered" ShowFooter="true" AutoGenerateColumns="false" Width="100%" DataKeyNames="guid" OnRowDataBound="GridView1_RowDataBound">
    <Columns> 
        <asp:TemplateField ItemStyle-Width="20">
            <ItemTemplate>
                <%#Container.DataItemIndex + 1 %>.
            </ItemTemplate>
        </asp:TemplateField>
         <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Center"  DataField="Type" HeaderText="Fund Type" />
         <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Center" DataField="Payee" HeaderText="Payee" />
         <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Center" DataField="ObligationCN" HeaderText="Control No# " />
<%--         <asp:BoundField ItemStyle-Width="200px" ItemStyle-HorizontalAlign="Center" DataField="ResponsibilityCenter" HeaderText="Responsibility Center" />--%>

         <asp:TemplateField HeaderText="Amount" ItemStyle-Width="150px" ItemStyle-HorizontalAlign="right">
            <ItemTemplate>
                <asp:Label ID="lblTotal" runat="server" Text='<%#Eval("TotalAmount", "{0:N}")%>' />
            </ItemTemplate>
            <FooterTemplate >
                <div style="text-align:right ">
                <asp:Label ID="lblAllAmountTotal" Font-Bold="true"  runat="server" Text=""></asp:Label>

                </div>
            </FooterTemplate>
        </asp:TemplateField>
        
         <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Center"  DataField="FundSource" HeaderText="Source" /> 
         <asp:TemplateField HeaderText="Expenses" ItemStyle-Width="500px">
             <HeaderTemplate>
                 <table width="100%">
                     <tr>
                         <td>Payee</td>
                          <td>FundSource</td>
                         <td>Guest Office</td>
                         <td>Appropriation</td>
                         <td>Object Codes</td>
                          <td>Amount</td>
                     </tr>
                 </table>
             </HeaderTemplate>
            <ItemTemplate> 
                     <asp:GridView ID="gvView" runat="server" Width="100%"  ShowHeader="false"   AutoGenerateColumns="false"  >
                        <Columns> 
                            <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  DataField="Payee" HeaderText=" " />
                             <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  DataField="FundSource" HeaderText=" " />
                            <asp:BoundField ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center"  DataField="RCenter" HeaderText=" " />
                            <asp:BoundField ItemStyle-Width="200px" ItemStyle-HorizontalAlign="Center"  DataField="Appropriation" HeaderText=" " />
                            <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="Center" DataField="ExpenseCode" HeaderText=" " />
                            <asp:BoundField ItemStyle-Width="150px" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" DataField="Amount" HeaderText=" " />
                        </Columns>
                    </asp:GridView> 
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
        <hr />

             <table width="100%">
              <tr>
                  <td> <asp:Label ID="LeftSignatory" runat="server" Font-Bold="true" Font-Size="Large"  Text="Batch"></asp:Label></td>
                  <td style="text-align:right "><small>Approved By:</small> <asp:Label ID="RightSignatory" Font-Size="Large"  Font-Bold="true"  runat="server" Text="Batch 2"></asp:Label></td>
              </tr>
             <%-- <tr>
                  <td><asp:Label ID="LeftDesignation" runat="server" Text="Diector V"></asp:Label></td>
                  <td style="text-align:right "><asp:Label ID="RigthDesignation" runat="server" Text="Diector VI"></asp:Label></td>

              </tr>--%>
          </table>
          <%-- Hidden Values --%>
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
