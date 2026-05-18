<%@ Page Title="Check Books" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false"   EnableEventValidation="false"  CodeFile="CheckBooks.aspx.vb" Debug="true" Inherits="Cashier_CheckBooks" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content">
          <section class="content-header">
                  <h1>
                 Check Books
                   </h1> 
             
        </section>
         <br />
               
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

              <div class="row">
                <div class="col-md-12">
                  <div class="box">
                    <div class="box-header with-border">
                      
                  <asp:MultiView ID="MultiView1" runat="server">

                      <asp:View ID="View1" runat="server">
                           
                            <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i>   Select the corresponding Account below to view or add check book.	
                               </div>
                            <div class="pull-right" >
                            <asp:LinkButton ID="btnAddNew" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-plus" ></i> New Checkbook</asp:LinkButton>
                         </div>
                           <asp:GridView ID="gvCheckBooks"   Width="100%" AutoGenerateColumns="False" CssClass="table table-bordered"    runat="server" DataKeyNames="GUID"    >
                                <Columns> 
                                            <asp:ButtonField DataTextField="AccountName" ControlStyle-Font-Underline="false"  CommandName="Select" HeaderText="Account" SortExpression="AccountName" />
                                            <asp:BoundField DataField="SerialNoStart" ItemStyle-HorizontalAlign="center"  HeaderText="Serial Start" SortExpression="SerialNoStart" />
                                            <asp:BoundField DataField="SerialNoEnd" ItemStyle-HorizontalAlign="center"  HeaderText="Serial End" SortExpression="SerialNoEnd" />
                                            <asp:BoundField DataField="FaceValue" ItemStyle-HorizontalAlign="center" DataFormatString="{0:N}"  HeaderText="Face Value" SortExpression="FaceValue" />
                                            <asp:BoundField DataField="QtyAvailable"  ItemStyle-HorizontalAlign="center"    HeaderText="Available" />
                                            <asp:BoundField DataField="DateReceived"  DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false"  ItemStyle-HorizontalAlign="center"    HeaderText="Date Received" />
                                            <asp:BoundField DataField="UpdatedBy" HeaderText="Updated By" SortExpression="UpdatedBy" />
                                            <asp:BoundField DataField="UpdatedDate" HeaderText="Updated Date" SortExpression="UpdatedDate" />
                
                                </Columns>
                               <EmptyDataTemplate>
                                   <h4><i class="fa fa-close"></i> No Records Found</h4>
                               </EmptyDataTemplate>
                               <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                            </asp:GridView> 


                      </asp:View>

                       <asp:View ID="View2" runat="server">
                             
                            <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i>  Please provide below the check book information.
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
                                            <asp:DropDownList ID="ddlAccount" CssClass="form-control"  AutoPostBack="true"    runat="server"></asp:DropDownList>
<%--                                            <asp:Label ID="lblAccountname" runat="server" Text="Label"></asp:Label>--%>
                                             <asp:Label ID="lblAccountCode" Visible="false"  runat="server" Text="Label"></asp:Label>
                                             </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="ddlAccount"  ErrorMessage="*Select Account from Bank Accounts"></asp:RequiredFieldValidator>
                                        </td>
                                     </tr>
                                     <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>Serial No Start</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSerialStart" CssClass="form-control"   placeholder="Numbers are only allowed"      runat="server"></asp:TextBox>

                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="r2" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="txtSerialStart"  ErrorMessage="*Serial Start"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                   <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>Serial No End</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtSerialEnd" CssClass="form-control"   placeholder="Numbers are only allowed"   runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="r3" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="txtSerialEnd"  ErrorMessage="*Serial End"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                   <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>Fund Value per Check</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtFund" CssClass="form-control"   onkeyup = "javascript:this.value=Mask(this.value);"  runat="server"></asp:TextBox>

                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="f5" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="txtFund"  ErrorMessage="*Fund"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <div class="col-lg-12" >
                                              <b>Date Received</b>  
                                            </div> 
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtDateReceived" CssClass="form-control"    runat="server"></asp:TextBox>
                                            <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtDateReceived" runat="server" TargetControlID="txtDateReceived" Format="MMM dd, yyyy"></asp:CalendarExtender> 

                                        </td>
                                        <td>
                                            <asp:RequiredFieldValidator ID="r4" runat="server" ForeColor="Red"    ValidationGroup="bank" ControlToValidate="txtDateReceived"  ErrorMessage="*Date Received"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                </table>
                                
                              <hr />
                             <div style="text-align:right">
                                   <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150"  ValidationGroup="bank" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                               </div>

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



    
    <asp:Label ID="Name" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
         <script src="../plugins/moneyMask.js"></script> 


</asp:Content>

