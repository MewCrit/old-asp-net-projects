<%@ Page Title="" Language="VB"  MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="Deductions.aspx.vb" Inherits="Administrator_Deductions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    

         <section class="content">
                <section class="content-header">
                    <h1>   Deduction
           
                    
                    </h1>

                    <%-- Body  --%>
                </section>
             <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                <section class="content">

                    <div class="row">
                        <div class="col-md-12">

                            <div class="box">
                                <div class="box-header with-border">


                                       <div class="breadcrumb">
                  <i class="fa fa-question-circle"></i>  Add a deduction record into the database.
                </div> 
                                    <table>
                                        <tr>
                                           
                                            <td> <asp:TextBox ID="txtDecuduct" placeholder="Deduction" CssClass="form-control" Width="300"  runat="server"></asp:TextBox>
                                                  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic" ControlToValidate="txtDecuduct" ForeColor="Red" runat="server" ErrorMessage="Please add FundSource Code*"></asp:RequiredFieldValidator>
                                            </td>
                                            <td class="hidden"> <asp:TextBox ID="txtDescription" placeholder="Description" CssClass="form-control" Width="300"  runat="server"></asp:TextBox>
                                             </td>
                                            <td>
                                                 <asp:DropDownList ID="ddlTypings" AutoPostBack="true"  CssClass="form-control" runat="server">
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
                                                 </asp:DropDownList>
                                            </td>
                                             <td>  
                                                 <asp:DropDownList ID="ddlCode" CssClass="form-control" runat="server"></asp:DropDownList>
                                             </td>
                                            <td><asp:LinkButton ID="btnAddNew" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Add New FundSource"  runat="server"><i class="fa fa-plus" ></i> </asp:LinkButton></td>
                                        </tr>
                                    </table>
                                    <hr />
                                 
                                       <asp:GridView ID="GVDeduction"  AutoGenerateColumns="false"  Width="100%"   OnRowCommand="GVDeduction_RowCommand" CssClass="table table-bordered table-hover table-condensed"   runat="server">
                                        <Columns>
                                             <asp:BoundField DataField="Deductions" HeaderText="Deduction"  SortExpression="FundSource" />
                                             <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="FundSource" />
                                             <asp:BoundField DataField="Code" HeaderText="Code" SortExpression="FundSource" />
                                             
                                              <asp:TemplateField HeaderText="Delete" ItemStyle-Width="50" >
                                               <ItemTemplate>
                                                    <asp:LinkButton ID="btnDelete" CommandName="Remove" CausesValidation="false" data-toggle="tooltip" title="Delete" OnClientClick="return confirm ('Delete this deduction?')"  CommandArgument='<%#Eval("id")%>' CssClass="btn btn-danger btn-xs"  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>

                                               </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                           <HeaderStyle BackColor="#2980b9" ForeColor="White"  />
                                    </asp:GridView>





                                    </div>
                                </div>
                            </div>
                        </div>
                    </section>
             </section>

    
    
    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

    <%--/ Hidden Values --%> 


</asp:Content>

