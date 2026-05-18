<%@ Page Title="Chart of Accounts" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="ChartofAccounts.aspx.vb" Inherits="Administrator_ChartofAccounts" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <asp:Label ID="lbllevel" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="lbluserguid" CssClass="hide" runat="server" Text=""></asp:Label>

    <section class="content">
        <section class="content-header">
            <h1>Chart of Accounts UACS Codes </h1>

            <%-- Body  --%>
        </section>

        <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
            <ProgressTemplate>
                <div class="modal1">
                    <div class="center1">
                        <img src="../Images/Loadings.gif" />
                    </div>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>


            <section class="content">

                            <div class="row">
                                <div class="col-md-12">

                                    <div class="box">
                                        <div class="box-header with-border">

                                     <div class="breadcrumb">
                                          <i class="fa fa-question-circle"></i>    Search for the UACS code for PPA Expenditures and Account Types
                                        </div>

                        <ul class="nav nav-tabs">
                        <li class="active"><a data-toggle="tab" href="#First"><b>Accounts</b></a></li>
                        <li><a data-toggle="tab" href="#Second"><b>PPA Expenditures</b></a></li>
                
                    </ul>
                    <div class="tab-content">

                        <%-- Obligation --%>

                        <div id="First" class="tab-pane fade in active">
                            <br />


                                     <table>
                                                <tr>
                                                    <td><asp:LinkButton ID="btnSearch" class="btn btn-flat btn-primary" CausesValidation="false" runat="server"><i class="fa fa-search"></i></asp:LinkButton>
                                                        </td>
                                                    <td><asp:TextBox ID="txtSearch" class="form-control" placeholder="Search UACS code..." runat="server" Width="350px"></asp:TextBox>
                                                        </td>
                                                    <td>&nbsp;</td>
                                                    <td class="hidden">
                                                        <asp:DropDownList ID="ddlClass"  AutoPostBack="true" CssClass="form-control" runat="server">
                                                                                      <asp:ListItem></asp:ListItem>
                                                                                      <asp:ListItem>Expense</asp:ListItem>
                                                                                      <asp:ListItem>Income</asp:ListItem>
                                                                                   <asp:ListItem>Liabilities</asp:ListItem>
                                                                                    </asp:DropDownList>
                                                    </td>
                                                    <td style="text-align: left;"> <asp:DropDownList ID="ddlType"  AutoPostBack="true" CssClass="form-control" runat="server">
                                                                                      <asp:ListItem></asp:ListItem>
                                                                                      <asp:ListItem Value="MOOE">Maintenance and Other Operating Expenses</asp:ListItem>
                                                                                      <asp:ListItem Value="CO">Capital Outlay</asp:ListItem>
                                                                                      <asp:ListItem Value="PS">Personnel Service</asp:ListItem>
                                                                                      <asp:ListItem Value="TL">Trust Liabilities</asp:ListItem>
                                                                                     <asp:ListItem Value="FL">Financial Liabilities</asp:ListItem>
                                                                                     <asp:ListItem Value="Inter-AP">Inter-Agency Payables</asp:ListItem>
                                                                                     <asp:ListItem Value="Intra-AP">Intra-Agency Payables</asp:ListItem>
                                                                                      <asp:ListItem Value="DC/UI">Deffered Credits/Unearned Income</asp:ListItem>
                                                                                     <asp:ListItem Value="Prv">Provisions</asp:ListItem>
                                                                                     <asp:ListItem Value="TR">Tax Revenue</asp:ListItem>
                                                                                     <asp:ListItem Value="SBI">Service and Business Income</asp:ListItem>
                                                                                     <asp:ListItem Value="AS">Assistance and Subsidy</asp:ListItem>
                                                                                     <asp:ListItem Value="SGD">Shares, Grants and Donations</asp:ListItem>
                                                                                     <asp:ListItem Value="Gains">Gains</asp:ListItem>
                                                                                    <asp:ListItem Value="ONOI">Other Non-Operating Income</asp:ListItem>
                                                                                    <asp:ListItem Value="NCE">Non-Cash Expense</asp:ListItem>
                                                                                     <asp:ListItem Value="DC">Direct Cost</asp:ListItem>
                                                                                   </asp:DropDownList></td>
                                                    <td>
                                                      &nbsp; &nbsp;  <asp:Label ID="lblType" Font-Size="Large"  runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                            </table> 
      

                                  <div class="box-body">
                                            <asp:GridView ID="GridView1" CssClass="table table-hover table-stripped table-bordered" AutoGenerateColumns="false"    runat="server">
                                               <Columns>
                                                     <asp:TemplateField HeaderText="No.">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex +1 %>.
                                                    </ItemTemplate>
                                                         </asp:TemplateField> 
                                                   <asp:BoundField DataField="Classification" HeaderText="Classification" />
                                                   <asp:TemplateField HeaderText="Code" ItemStyle-ForeColor="#2980b9" ItemStyle-HorizontalAlign="left"   >
                                                       <ItemTemplate >
                                                          <b><%#Eval("UACSs")%></b> 
                                                       </ItemTemplate>
                                                   </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="Object"        >
                                                       <ItemTemplate >
                                                           
                                                                <%#Eval("At")%> 
                                                          
                                                       
                                                       </ItemTemplate>
                                                   </asp:TemplateField>
                                               </Columns>
                                                 <EmptyDataTemplate>
                                                    <h4><i class="fa fa-close" ></i> No Codes Found</h4>
                                                </EmptyDataTemplate>
                                                <HeaderStyle BackColor="#2980b9" ForeColor="White" /> 
                                            </asp:GridView>
                                     
                                        </div>
                                 </div>
               

                          <div id="Second" class="tab-pane  ">

                              <asp:GridView ID="GridView2" CssClass="table  table-hover table-bordered" AutoGenerateColumns="false"  runat="server">
                                  <Columns>
                                      <asp:TemplateField HeaderText="Code" ItemStyle-ForeColor="#2980b9" ItemStyle-HorizontalAlign="center"  HeaderStyle-Width="100px">
                                          <ItemTemplate>
                                             <b> <%#Eval("UACS") %></b>
                                          </ItemTemplate>
                                      </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Appropriation"    >
                                          <ItemTemplate>
                                              <%#Eval("Description")%>
                                          </ItemTemplate>
                                      </asp:TemplateField>
                                        
                                  </Columns>
                                  <HeaderStyle BackColor="#2980b9" ForeColor="White" /> 

                              </asp:GridView>
                            </div> 


                          </div> 

                                    </div> 

                                    </div>

                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-4">
                                </div>
                            </div>


                        </section>

                <%-- MODALS --%>
                <asp:Panel ID="Panel1" Width="70%" CssClass="modalPopupz" Style="display: none" runat="server">
                    <div style="padding: 0px;"></div>

                    <asp:Label ID="Label2" runat="server" CssClass="hide" Text=""></asp:Label>
                    <asp:HiddenField ID="ET" runat="server" />
                    <%-- New Guid --%>
                    <asp:Label ID="lblShowFinancial" CssClass="hide" runat="server" Text=""></asp:Label>


                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">Add new UACS code&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; </td>
                                <td style="text-align: right; right: 0; width: 2.3%;">
                                    <asp:Button ID="Button4" runat="server" CausesValidation="false" CssClass="btn btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div class="body" style="height: 100%">
                        <br />
                        <table width="100%">
                            <tr>
                                <td style="padding: 5px; background-color: #0094ff; color: white">EXPENSE TYPE</td>
                                <td style="padding: 5px; background-color: #0094ff; color: white">Accounts</td>
                                <td style="padding: 5px; background-color: #0094ff; color: white">SpecificAccounts</td>
                                <td style="padding: 5px; background-color: #0094ff; color: white">SpecificSubAccounts</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlexpense1" CssClass="form-control" runat="server">
                                        <asp:ListItem>MOOE</asp:ListItem>
                                        <asp:ListItem>PS</asp:ListItem>
                                        <asp:ListItem>CO</asp:ListItem>
                                        <asp:ListItem>NCE</asp:ListItem>
                                        <asp:ListItem>FE</asp:ListItem>
                                    </asp:DropDownList></td>
                                <td>
                                    <asp:TextBox ID="txtAccounts1" Width="" runat="server"></asp:TextBox></td>
                                <td>
                                    <asp:TextBox ID="txtSpecificAccounts1" runat="server"></asp:TextBox></td>
                                <td>
                                    <asp:TextBox ID="txtSpecificSubAccounts1" runat="server"></asp:TextBox></td>
                            </tr>
                        </table>

                    </div>

                    <asp:Label ID="lblget" ForeColor="Green" CssClass="hide" runat="server" Text="Label"></asp:Label>
                    &nbsp;&nbsp;&nbsp;&nbsp;
            
         
 

                </asp:Panel>


            </ContentTemplate>
        </asp:UpdatePanel>

    </section>
     


    <%-- Hidden Values --%>
    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

</asp:Content>

