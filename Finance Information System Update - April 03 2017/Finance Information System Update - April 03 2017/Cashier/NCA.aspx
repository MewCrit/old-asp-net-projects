<%@ Page Title="Deposits" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" CodeFile="NCA.aspx.vb"    Inherits="Cashier_NCA" %>
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content">
          <section class="content-header">
                  <h1>  Deposits</h1> 
             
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
                                    <i class="fa fa-question-circle"></i>   Click the add button for new cash received from DBM.	
                               </div>
                            <div class="pull-right" >
                                <table>
                                    <tr>
                                        <td><asp:LinkButton ID="btnSearch" CssClass="btn btn-flat btn-primary" runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td> 
                                        <td>  <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder="Search"  runat="server"></asp:TextBox> </td>
                                        <td> <asp:LinkButton ID="btnAddNew" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-plus" ></i> New Deposit</asp:LinkButton>
                                        </td>
                                   </tr>
                                </table>
                         </div>
                          
                           <asp:GridView ID="gvDeposits" DataKeyNames="GUID"  Width="100%" CssClass="table table-bordered" OnPageIndexChanging="gvDeposits_PageIndexChanging" AllowPaging="true" PageSize="50" runat="server" AutoGenerateColumns="False"  >
                                <Columns>
                                    <asp:ButtonField CommandName="Select" ControlStyle-ForeColor="blue" ControlStyle-Font-Underline="false"   DatatextField="TransactionNo" HeaderText="Control No." SortExpression="TransactionNo" />
                                    <asp:BoundField DataField="TransactionDate" ItemStyle-HorizontalAlign="center"   DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false"   HeaderText="Transaction Date" SortExpression="TransactionDate" />
                                    <asp:BoundField DataField="AccountName"   HeaderText="Account" SortExpression="AccountName" />
                                    <asp:BoundField DataField="Amount" ItemStyle-HorizontalAlign="right"     DataFormatString="{0:N}" HtmlEncode="false"  HeaderText="Amount" SortExpression="Amount" />
                                    <asp:BoundField DataField="Balance" ItemStyle-HorizontalAlign="right"     DataFormatString="{0:N}" HtmlEncode="false"  HeaderText="Balance" SortExpression="Balance" />
                                    <asp:BoundField DataField="EffectiveDate"  ItemStyle-HorizontalAlign="center"     DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false"  HeaderText="Effective Date" SortExpression="EffectiveDate" />
                                    <asp:BoundField DataField="ExpirationDate" ItemStyle-HorizontalAlign="center"     DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false"  HeaderText="Expiration Date" SortExpression="ExpirationDate" />
                             
                               </Columns>
                              <EmptyDataTemplate>
                                        <h4><i class="fa fa-close" ></i> No Records Found</h4>
                              </EmptyDataTemplate>
                                    <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                    <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                    <PagerSettings Position="TopAndBottom" />
                            </asp:GridView>
                          
                      </asp:View>

                       <asp:View ID="View2" runat="server">
                             
                            <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Provide the NCA Information below and the distribution schedule. This module is for Non-Continuing Account Only.

                             </div>

                           <div class="pull-right" >
                            <asp:LinkButton ID="btnGoback" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-arrow-circle-o-left" ></i> Go Back</asp:LinkButton>
                         </div>
                           <br /> 
                           <div class="col-lg-9" >
                                <table class="table-bordered"   width="100%">
                                     <tr>
                                        <td >
                                            <div class="col-lg-12" >
                                              <b>Account</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlAccount" CssClass="form-control"  runat="server"></asp:DropDownList>
                                          
                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="ddlAccount"  ErrorMessage="*Select Account from Bank Accounts"></asp:RequiredFieldValidator>
                                        </td>
                                     </tr>
                                     <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>  Control Number</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtNCAControlNumber" CssClass="form-control"   placeholder="eg: NCA-BMB-G-xx-xxxxxxx"      runat="server"></asp:TextBox>

                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="r2" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="txtNCAControlNumber"  ErrorMessage="*NCA Control NUmber"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    
                                   <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>Transaction Date	</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTransactionDate" CssClass="form-control" AutoComplete="Off"  placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                            <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtTransactionDate" runat="server" TargetControlID="txtTransactionDate" Format="MMM dd, yyyy"></asp:CalendarExtender> 

                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="f5" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="txtTransactionDate"  ErrorMessage="*Transaction Date"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>Remarks</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtRemarks" CssClass="form-control"  TextMode="MultiLine"    runat="server"></asp:TextBox>

                                        </td>
                                        <td>
                                         </td>
                                    </tr>
                                </table>
                                 
                                
                              <hr />
                             <div style="text-align:right">
                                   <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150"  ValidationGroup="bank" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                               </div>

                           </div>
                         
                           <br />
                           <hr />
                          

                           
                      </asp:View>

                  </asp:MultiView>
                        





                        </div>
                      </div>
                    </div>
               </div>
                
             </ContentTemplate>
         </asp:UpdatePanel>
             
     </section> 



    
    <asp:Label ID="Name" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
       <script src="../plugins/moneyMask.js"></script> 


</asp:Content>

