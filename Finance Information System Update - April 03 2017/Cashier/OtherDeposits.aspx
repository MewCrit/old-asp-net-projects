<%@ Page Title="Other Deposits" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" CodeFile="OtherDeposits.aspx.vb" Inherits="Cashier_OtherDeposits" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">
        <section class="content-header">
            <h1>Other Deposits
                   </h1>

            <ol class="breadcrumb">
                <li><a href="OtherDeposits.aspx"><i class="fa fa-pencil"></i>Other Deposits</a></li>

            </ol>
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

        <asp:Label ID="lblGUID" runat="server" CssClass="hidden" Text="Label"></asp:Label>

        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">
                            <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> Include only deposits made by collection officer or from other sources such as special projects.
                                <label style="color: red">EXCLUDING cash allocations FROM DBM.</label>
                            </div>

                            <asp:MultiView ID="MultiView1" runat="server">
                                <asp:View ID="View1" runat="server">

                                    <div class="pull-right">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                                <td>
                                                    <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder="Search" runat="server"></asp:TextBox></td>
                                                <td>
                                                    <asp:LinkButton ID="btnAddNew" CssClass="btn btn-primary btn-flat"    runat="server"><i class="fa fa-plus" ></i> Add New</asp:LinkButton></td>
                                            </tr>
                                        </table>

                                    </div>
                                    <asp:GridView ID="gvDeposits" OnRowCommand="gvDeposits_RowCommand" AllowPaging="true" PageSize="50" OnPageIndexChanging="gvDeposits_PageIndexChanging" DataKeyNames="GUID" CssClass="table table-bordered" Width="100%" runat="server" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:TemplateField  HeaderText="Transaction No.">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LinkButton1" CommandName="Select"  runat="server"><%#Eval("TransactionNo") %></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:BoundField DataField="TransactionDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false" HeaderText="Transaction Date" SortExpression="TransactionDate" />
                                            <asp:BoundField DataField="AccountName" HeaderText="Account" SortExpression="AccountName" />
                                            <asp:BoundField DataField="AmountNet" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Amount" SortExpression="AmountNet" />
                                            <asp:BoundField DataField="Source" ItemStyle-HorizontalAlign="right" HeaderText="Source" SortExpression="Source" />
                                            <asp:BoundField DataField="UpdatedBy" HeaderText="CreatedBy" SortExpression="UpdatedBy" />
                                            <asp:BoundField DataField="UpdatedDate" HeaderText="Updated Date" SortExpression="UpdatedDate" />


                                              <asp:BoundField DataField="TransactionNo" HeaderText="Updated Date" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden " SortExpression="UpdatedDate" />
                                              <asp:BoundField DataField="AmountInCash" HeaderText="Updated Date" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden " SortExpression="UpdatedDate" />
                                            <asp:BoundField DataField="AmountInCheck" HeaderText="Updated Date" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden " SortExpression="UpdatedDate" />
                                            <asp:BoundField DataField="Source" HeaderText="Updated Date" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden " SortExpression="UpdatedDate" />

                                            <asp:TemplateField HeaderText="Actions">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnDelete" CommandName="Remove" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" CommandArgument='<%#Eval("GUID")%>' CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Delete" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <h4><i class="fa fa-close"></i>No Records Found.</h4>
                                        </EmptyDataTemplate>
                                          <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                          <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                          <PagerSettings Position="TopAndBottom" />
                                    </asp:GridView>

                                </asp:View>

                                <asp:View ID="View2" runat="server">
                                    <div class="pull-right">
                                        <asp:LinkButton ID="btnGoback" CssClass="btn btn-flat btn-primary" runat="server"><i class="fa fa-arrow-circle-o-left" ></i> Go Back</asp:LinkButton>
                                    </div>

                                    <div class="col-lg-12">
                                        <table class="table-bordered" width="100%">
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Account</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlAccount" CssClass="form-control" runat="server"></asp:DropDownList>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="ddlAccount" ErrorMessage="*Select Account from Bank Accounts"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Transaction No#</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTransactionNo" CssClass="form-control" placeholder="Numbers are only allowed" runat="server"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="r2" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtTransactionNo" ErrorMessage="*Transaction Number"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Transaction Date</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTransactionDate" CssClass="form-control" placeholder="Click to open Calendar" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtTransactionDate" runat="server" PopupPosition="right" TargetControlID="txtTransactionDate" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="r3" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtTransactionDate" ErrorMessage="*Transaction Date"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Fund</b>
                                                    </div>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlSource" CssClass="form-control" runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem>Collection</asp:ListItem>
                                                        <asp:ListItem>Others</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="f5" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="ddlSource" ErrorMessage="*Fund"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Amount In Cash</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAmountInCash" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="r4" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtAmountInCash" ErrorMessage="*Amount In Cash"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Amount In Check</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAmountCheck" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                                                </td>
                                                <td>
                                                    <asp:RequiredFieldValidator ID="r5" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtAmountCheck" ErrorMessage="*Amount In Check"></asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                        </table>

                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnSave" CssClass="btn btn-flat btn-primary" Width="150" ValidationGroup="bank" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                                        </div>

                                    </div>

                                </asp:View>

                                <asp:View ID="View3" runat="server">
                                    <asp:Label ID="lblDepositGuid" Visible="false"  runat="server" Text="Label"></asp:Label>
                                       <div class="pull-right">
                                        <asp:LinkButton ID="btnGoBack2" CssClass="btn btn-flat btn-primary" runat="server"><i class="fa fa-arrow-circle-o-left" ></i> Go Back</asp:LinkButton>
                                    </div>
                                    <br /><br />
                                    <div class="col-lg-10">
                                        <table class="table-bordered" width="100%">
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Account</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlAccountName2" CssClass="form-control" runat="server"></asp:DropDownList>

                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Transaction No#</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTransaction2" CssClass="form-control" placeholder="Numbers are only allowed" runat="server"></asp:TextBox>

                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Transaction Date</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtTransactionDate2" CssClass="form-control" placeholder="Click to open Calendar" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtTransactionDate2" runat="server" PopupPosition="right" TargetControlID="txtTransactionDate2" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                </td>
                                                
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Fund</b>
                                                    </div>
                                                </td>
                                                <td>

                                                    <asp:DropDownList ID="ddlFund2" CssClass="form-control" runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem Value="Collection">Collection</asp:ListItem>
                                                        <asp:ListItem Value="Others">Others</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                              
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Amount In Cash</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAmountinCash2" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                                                </td>
                                              
                                            </tr>
                                            <tr>
                                                <td>
                                                    <div class="col-lg-12">
                                                        <b>Amount In Check</b>
                                                    </div>
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txtAmountinCheck2" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                                                </td>
                                                
                                            </tr>
                                        </table>

                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnEditDeposit" CssClass="btn btn-flat btn-primary" Width="150"  runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                                               <asp:LinkButton ID="btnDelete" CssClass="btn btn-flat btn-danger" Width="150" OnClientClick="return confirm ('Remove this Deposit Record?')"  runat="server"><i class="fa fa-close" ></i> Remove</asp:LinkButton>
                                       
                                     
                                            
                                             </div>

                                    </div>


                                </asp:View>

                            </asp:MultiView>

                        </div>
                    </div>
                </div>

            </div>
        </section>


                </ContentTemplate> 
            </asp:UpdatePanel> 


    </section>


    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <script src="../plugins/moneyMask.js"></script>

</asp:Content>

