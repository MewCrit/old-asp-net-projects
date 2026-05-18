<%@ Page Title="" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="ViewBank.aspx.vb" Inherits="Administrator_ViewBank" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
       <section class="content">
        <section class="content-header">
            <h1>View Bank Account
                   </h1>

            <ol class="breadcrumb">
                <li><a href="BankAccounts.aspx"><i class="fa fa-bank"></i>Bank Accounts</a></li>
                <li class="active">View Bank Account</li>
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

                <asp:Literal ID="Literal1" runat="server"></asp:Literal>

                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                                <div class="box-header with-border">
                                    <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Listed below are the transactions related to the selected account.These include the NCA received/deposits, disbursements and fund transfers. You can also Edit or Delete the Bank Account Details
                                    </div>

                                    <div class="nav-tabs-custom">
                                        <ul class="nav nav-tabs">
                                            <li class="active"><a href="#tab_2" data-toggle="tab"><i class="fa fa-edit"></i> Bank Account </a></li>
                                            <li><a href="#tab_1" data-toggle="tab"><i class="fa fa-bank"></i> Transactions </a></li>
                                        </ul>
                                        <div class="tab-content">


                                            <%-- Edit Bank Account --%>

                                            <div class="tab-pane active" id="tab_2">
                                                <br />
                                                <div style="overflow: scroll; overflow-x: hidden; overflow-y: hidden; height: 100%">
                                                    <div style="text-align: center">
                                                        <asp:Label ID="lblAccountName" Font-Size="Large"  ForeColor="Blue"  runat="server" Text=""></asp:Label>
                                                    </div>
                                                    <br />
                                                    
                                                    <div class="col-lg-9">
                                                        <table class="table-bordered" width="100%">
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Account Name</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                <asp:TextBox ID="txtAccountName" CssClass="form-control" placeholder="eg: xxxx-xxxxx-x or others" runat="server"></asp:TextBox>


                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="ddlAccountFund" ErrorMessage="*Name of Account"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Account No.</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtAccountNo" CssClass="form-control" placeholder="eg: xxxx-xxxxx-x or others" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r2" runat="server" ValidationGroup="bank" ForeColor="Red" ControlToValidate="txtAccountNo" ErrorMessage="*Account No#"></asp:RequiredFieldValidator>
                                                                </td>

                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Account Type</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlAccountType" CssClass="form-control" runat="server">
                                                                        <asp:ListItem Text="Savings" Selected="true" Value="Savings" />
                                                                        <asp:ListItem Text="Current" Value="Current" />
                                                                    </asp:DropDownList>

                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r3" runat="server" ValidationGroup="bank" ForeColor="Red" ControlToValidate="ddlAccountType" ErrorMessage="*Account Type"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Bank Name</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtBankName" CssClass="form-control" placeholder="eg: LandBank, BDO" runat="server"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r4" ValidationGroup="bank" runat="server" ForeColor="Red" ControlToValidate="txtBankName" ErrorMessage="*Name of bank"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Agency Code</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtAgencyCode" CssClass="form-control" placeholder="eg: D-8560" runat="server"></asp:TextBox>

                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r5" ValidationGroup="bank" runat="server" ForeColor="Red" ControlToValidate="txtAgencyCode" ErrorMessage="*Agency Code"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Area Code</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtAreaCode" CssClass="form-control" placeholder="eg: 1118" runat="server"></asp:TextBox>

                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r6" ValidationGroup="bank" runat="server" ForeColor="Red" ControlToValidate="txtAreaCode" ErrorMessage="*Area Code"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Contact Name</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtManagers" CssClass="form-control" placeholder="eg: Sharmaine Tayco" runat="server"></asp:TextBox>

                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r10" ValidationGroup="bank" runat="server" ForeColor="Red" ControlToValidate="txtManagers" ErrorMessage="*Manager"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Designation</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtDesignation" CssClass="form-control" placeholder="eg: Chief Executive Officer" runat="server"></asp:TextBox>

                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r7" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtDesignation" ErrorMessage="*Designation of Manager"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Title</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtTitle" CssClass="form-control" placeholder="eg: Madam, Sir" runat="server"></asp:TextBox>

                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r8" runat="server" ValidationGroup="bank" ForeColor="Red" ControlToValidate="txtTitle" ErrorMessage="*Title"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Fund Code</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                        <asp:DropDownList ID="ddlAccountFund" CssClass="form-control" runat="server"></asp:DropDownList>

 
                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r11" runat="server" ValidationGroup="bank" ForeColor="Red" ControlToValidate="txtTitle" ErrorMessage="*Fund Code"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr class="hidden">
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Book</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlBook" CssClass="form-control" runat="server">
                                                                            <asp:ListItem Text=" "  />

                                                                        <asp:ListItem Text="Regular Agency" Value="Regular Agency" />
                                                                        <asp:ListItem Text="National Government" Value="National Government" />
                                                                    </asp:DropDownList>
                                                                </td>
                                                                <td>
                                                                    <asp:RequiredFieldValidator ID="r9" runat="server" ValidationGroup="bank" ForeColor="Red" ControlToValidate="ddlBook" ErrorMessage="*Book"></asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <div class="col-lg-12">
                                                                        <b>Non-Continuing</b>
                                                                    </div>
                                                                </td>
                                                                <td>
                                                                    <asp:CheckBox ID="CKContinue" runat="server" />
                                                                </td>
                                                                <td></td>
                                                            </tr>
                                                        </table>
                                                        <hr />
                                                        <div style="text-align: right;">
                                                            <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="bank" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>
                                                            <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-flat" Width="150" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" runat="server"><i class="fa fa-close" ></i> Remove</asp:LinkButton>

                                                        </div>
                                                    </div>

                                                    <div class="col-lg-3">
                                                        <h4>Visibility</h4>
                                                        <hr />
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:CheckBox ID="ckDeposit" Text="Deposit&nbsp;&nbsp;" runat="server" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:CheckBox ID="ckDisbursement" Text="Disbursement&nbsp;&nbsp;" runat="server" /></td>
                                                            </tr>
                                                            <tr>
                                                                <td>
                                                                    <asp:CheckBox ID="ckCollection"   Text="Collection&nbsp;&nbsp;" runat="server" /></td>
                                                            </tr>
                                                        </table>


                                                    </div>

                                                </div>
                                            </div>



                                            <%-- List of Transactions --%>

                                            <div class="tab-pane " id="tab_1">
                                                <div style="overflow: scroll; overflow-x: hidden; overflow-y: hidden; height: 100%">

                                                    <asp:GridView ID="gvTransactions" Width="100%" CssClass="table table-bordered" ShowFooter="true" OnRowDataBound="gvTransactions_RowDataBound" runat="server" AutoGenerateColumns="False" DataKeyNames="GUID">
                                                        <Columns>
                                                            <asp:BoundField DataField="TransactionModule" HeaderText="Transaction" SortExpression="TransactionModule" />
                                                            <asp:BoundField DataField="TransactionDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="False" ItemStyle-HorizontalAlign="Center" HeaderText="Transaction Date" SortExpression="TransactionDate" />
                                                            <asp:TemplateField HeaderText="Amount"  ItemStyle-HorizontalAlign="right" >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblAmountDue" runat="server" ReadOnly="True" Text='<%#Eval("AmountDue", "{0:N}")%>'></asp:Label>
                                                                </ItemTemplate>
                                                              <%--  <FooterTemplate>
                                                                     Total:&nbsp;&nbsp;&nbsp; <asp:Label ID="lblTotalAmount" ForeColor="Black" runat="server"  /> 
                                                                </FooterTemplate>--%>
                                                            </asp:TemplateField> 
                                                             <asp:BoundField DataField="UpdatedBy" HeaderText="UpdatedBy" SortExpression="UpdatedBy" />
                                                            <asp:BoundField DataField="UpdatedDate" HeaderText="UpdatedDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss}" HtmlEncode="False" ItemStyle-HorizontalAlign="center" SortExpression="UpdatedDate" />
                                                        
                                                        </Columns>
                                                        
                                                        <EmptyDataTemplate>
                                                            <h4><i class="fa fa-close"></i>No Transaction Found</h4>
                                                        </EmptyDataTemplate>
                                                        <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                                    </asp:GridView>

                                                </div>
                                            </div>



                                        </div>

                                    </div>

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





</asp:Content>

