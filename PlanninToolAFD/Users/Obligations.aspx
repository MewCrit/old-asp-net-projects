<%@ Page Title="Obligations" Language="VB" Debug="true"      MasterPageFile="~/Users/Site.master" AutoEventWireup="false" CodeFile="Obligations.aspx.vb" Inherits="Users_Obligations" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

         <section class="content-header">
             <h1>
            <asp:Label ID="lblTitle" runat="server" Text="Label"></asp:Label> Obligations
            </h1>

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

                            <i class="fa fa-question-circle"></i> Check the list of all your obligations in your division or section.
                        </div>
                        <table>
                            <tr>
                                <td>  <asp:LinkButton ID="btnSearch" CssClass="btn btn-flat btn-primary" runat="server"><i class="fa fa-search"></i></asp:LinkButton></td>
                                <td>  <asp:TextBox ID="txtSearch" CssClass="form-control" Width="400px" placeholder="Search your Obligation here." runat="server"></asp:TextBox></td>
                                <td>
                                    <asp:DropDownList ID="ddlType" AutoPostBack="True" CssClass="form-control" runat="server">
                                        <asp:ListItem></asp:ListItem>
                                        <asp:ListItem Value="MOOE">MOOE - Maintenance Other Operating Expenses</asp:ListItem>
                                        <asp:ListItem Value="CO">CO - Capital Outlay</asp:ListItem>
                                        <asp:ListItem Value="PS">PS - Personnel Services</asp:ListItem>
                                    </asp:DropDownList> 
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlYear" CssClass="form-control" AutoPostBack="True" runat="server">
                                    
                                    </asp:DropDownList></td>
                                <td></td>
                            </tr>
                        </table>


                          <asp:GridView ID="GridView1" CssClass="table table-hover table-bordered" OnPageIndexChanging="OnPageIndexChanging"     OnRowDataBound="OnRowDataBound"  AllowPaging="True" PageSize="50" Width="100%" DataKeyNames="guid" AutoGenerateColumns="false" runat="server">
                                <Columns>
                                    <asp:TemplateField  ItemStyle-Width="50">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnViewExpense"  CommandName="Select" CommandArgument='<%#Eval("guid") %>' data-toggle="tooltip" title="View Obligation" CssClass="btn btn-success btn-xs" runat="server"><i class="fa fa-search" ></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Type" HeaderText="Type" ItemStyle-Width="100" HtmlEncode="false" />
                                    <asp:TemplateField HeaderText="Control Number" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:Label ID="lblControlNumber" ForeColor="blue" Font-Bold="true"  runat="server"><%#Eval("ObligationCN") %></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Payee" HeaderText="Payee" HtmlEncode="false" />
                                    <asp:BoundField DataField="Amount" ItemStyle-HorizontalAlign="Right"   DataFormatString="{0:N}" HeaderText="Amount" HtmlEncode="false" />
                                    <asp:BoundField DataField="ObligationDate" HeaderText="Obligation Date" DataFormatString="{0: MMM dd, yyyy}" HtmlEncode="false" />
                                 
                                </Columns>
                                <EmptyDataTemplate> 

                                    <h4><i class="fa fa-close"></i> Sorry No Records found</h4> 
                                </EmptyDataTemplate>
                                    <PagerSettings Position="TopAndBottom" />
                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                            </asp:GridView>
                


                            </div>
                        </div>

                    </div>
                </div>
                 </section>

       

                </ContentTemplate>
                   </asp:UpdatePanel>
        <asp:HiddenField ID="lblOffice" runat="server" />
      <asp:HiddenField ID="lblDepartment" runat="server" />


</asp:Content>

