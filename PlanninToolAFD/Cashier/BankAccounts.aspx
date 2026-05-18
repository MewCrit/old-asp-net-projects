<%@ Page Title="Bank Accounts" Language="VB" MasterPageFile="~/Cashier/Site.master" Debug="true" EnableEventValidation="false" AutoEventWireup="false" CodeFile="BankAccounts.aspx.vb" Inherits="Cashier_BankAccounts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

   <section class="content">
        <section class="content-header">
            <h1>Bank Accounts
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


                <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                 <br />

                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">



                                <asp:MultiView ID="MultiView1" runat="server">
                                    <asp:View ID="View1" runat="server">
                                        <div class="breadcrumb">
                                            <i class="fa fa-question-circle"></i> Below is the list of bank accounts. if not listed, click the 'Add New Account' button.
                                        </div>

                                        <div class="pull-left">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                                    <td>
                                                        <asp:TextBox ID="txtSearch" CssClass="form-control"  runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>

                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnAddNew" CssClass="btn btn-flat btn-primary" runat="server"><i class="fa fa-plus" ></i> Add New</asp:LinkButton>
                                        </div>
                                        <asp:GridView ID="gvBankAccounts" Width="100%" AutoGenerateColumns="False" CssClass="table table-bordered" runat="server" OnPageIndexChanging="gvBankAccounts_PageIndexChanging" AllowPaging="true" PageSize="50" DataKeyNames="GUID">
                                            <Columns>

                                                <asp:ButtonField DataTextField="AccountNo" ControlStyle-Font-Underline="false" ControlStyle-ForeColor="blue" HeaderStyle-HorizontalAlign="left" CommandName="Select" HeaderText="Account No." SortExpression="AccountNo" />
                                                <asp:BoundField DataField="AccountName" HeaderText="Account Title" SortExpression="AccountName" />
                                                <asp:BoundField DataField="BankName" HeaderText="Bank Name" SortExpression="BankName" />
                                                <asp:BoundField DataField="AgencyCode" HeaderText="Agency Code" SortExpression="AgencyCode" />
                                                <asp:BoundField DataField="CashBalance" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Cash Balance" />
                                                <asp:BoundField DataField="CreatedDate" ItemStyle-HorizontalAlign="right" HtmlEncode="false" HeaderText="Date" DataFormatString="{0: MMM dd, yyyy}" />

                                            </Columns>
                                            <EmptyDataTemplate>
                                                <h4><i class="fa fa-close"></i>No Records Found</h4>
                                            </EmptyDataTemplate>
                                            <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                              <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                              <PagerSettings Position="TopAndBottom" />
                                        </asp:GridView>


                                    </asp:View>
                                    <asp:View ID="View2" runat="server">
                                        <div class="breadcrumb">
                                            <div class="pull-right">
                                                <a href="AddUacs.aspx" target="_blank"><i class="fa fa-info"></i> View UACS code</a>
                                            </div>
                                            <i class="fa fa-question-circle"></i> Please provide below the bank account information.
                                        </div>
                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnGoBack" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-arrow-circle-o-left" ></i> Go Back</asp:LinkButton>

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
                                                        <asp:TextBox ID="txtAccountName" placeholder="Account Name" CssClass="form-control" runat="server"></asp:TextBox>
                                                      
                                                    </td>
                                                    <td>
                                                        <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="ddlAccountFund" ErrorMessage="*Name of Account"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Account No#</b>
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
                                                            <b>Contact Person</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtManagers" CssClass="form-control" placeholder="eg: John Doe" runat="server"></asp:TextBox>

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
                                                             <asp:ListItem Text=" " Value=" " />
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
                                                <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="bank" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                                                <asp:LinkButton ID="btnClear" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-refresh" ></i> Clear</asp:LinkButton>

                                            </div>
                                        </div>

                                        <div class="col-lg-3">
                                            <h4>Visible for</h4>
                                            <hr />
                                            <table>
                                                <tr>
                                                    <td>  <asp:CheckBox ID="ckDeposit" Text="Deposit&nbsp;&nbsp;" runat="server" /></td>
                                                </tr>
                                                <tr>
                                                    <td> <asp:CheckBox ID="ckDisbursement" Text="Disbursement&nbsp;&nbsp;" runat="server" /></td>
                                                </tr>
                                                <tr>
                                                    <td> <asp:CheckBox ID="ckCollection" Text="Collection&nbsp;&nbsp;" runat="server" /></td>
                                                </tr>
                                            </table>


                                        </div>


                                    </asp:View>
                                </asp:MultiView>





                            </div>
                        </div>
                    </div>
                </div>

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

