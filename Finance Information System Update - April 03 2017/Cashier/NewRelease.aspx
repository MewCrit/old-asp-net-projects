<%@ Page Title="New Release" Language="VB" EnableEventValidation="false"  MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false"  Debug="true" CodeFile="NewRelease.aspx.vb" Inherits="Cashier_NewRelease" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content">
        <section class="content-header">
            <h1>New Release </h1>
              <ol class="breadcrumb">
                <li><a href="Releases.aspx"><i class="fa fa-sticky-note-o"></i>Release</a></li>
                <li class="active">New Release</li>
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


                            
                            <asp:MultiView ID="MultiView1" runat="server">



                        <%-- Add Release --%>


                          <asp:View ID="View1" runat="server">


                               <div class="col-lg-12" > 

                                <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> Add New Releases. ADA, MDS Check and Comercial Checks.     
                            </div> 
  

                               <%-- Add Release --%>

                                      <asp:Label ID="lblCheckDate" CssClass="hidden" runat="server" Text=""></asp:Label> 
                           
                                <div class="col-lg-6" >
                                       <h4>  Add Release </h4>   <br /> 
    
                                <table width="100%" >
                                    <tr>
                                        <td> FundSource </td><td> <asp:DropDownList ID="ddlFundSource"  AutoPostBack="true"   CssClass="form-control" runat="server"></asp:DropDownList></td>
                                    </tr>
                                    <tr>
                                        <td> Mode</td>
                                        <td>
                                            <asp:DropDownList ID="MP" AutoPostBack="true" CssClass="form-control" runat="server">
                                                <asp:ListItem>ADA</asp:ListItem>
                                                <asp:ListItem>MDS Check</asp:ListItem>
                                                <asp:ListItem>Commercial Check</asp:ListItem>
                                               <%-- <asp:ListItem>NTA Received</asp:ListItem>
                                                <asp:ListItem>Others</asp:ListItem>--%>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic"  ValidationGroup="Release" ControlToValidate="MP" runat="server" ForeColor="Red" ErrorMessage="Select"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                         <asp:Label ID="Serial1" runat="server" Text="Check Serial No. "></asp:Label>
                                        <asp:Label ID="Serial2" runat="server" Text="Control Number "></asp:Label>

                                        </td>
                                        <td>
                                      
                                        <asp:TextBox ID="txtSerial" CssClass="form-control" runat="server"></asp:TextBox>

                                        <asp:DropDownList ID="CL" Enabled="false"  CssClass="form-control" runat="server">
                                        </asp:DropDownList>

                                    </td>
                                    </tr>
                                    <tr>
                                        <td> Date &nbsp; <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators"  Display="Dynamic" ControlToValidate="RD" ValidationGroup="Release" runat="server" ForeColor="Red" ErrorMessage="*Release Date"></asp:RequiredFieldValidator></td>
                                          <td>

                                        <asp:CalendarExtender ID="Calendar1" PopupButtonID="RD" runat="server" TargetControlID="RD" Format="MMM dd, yyyy">
                                        </asp:CalendarExtender>
                                        <asp:TextBox ID="RD" CssClass="form-control" runat="server" placeholder="Click to open calendar"></asp:TextBox>
                                        
                                    </td>

                                    </tr>
                                    <tr>
                                        <td>OR number(optional)</td>
                                          <td>
                                  <asp:TextBox ID="OR" CssClass="form-control" runat="server"></asp:TextBox>
                                     <%--   <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="Validators"
                                            Display="Dynamic" ControlToValidate="OR" runat="server" ForeColor="Red" ErrorMessage="*OR"></asp:RequiredFieldValidator>--%>
                                    </td>
                                    </tr>
                                </table>
                                   
                                         
                                             </div>

                             <%--/  Add Release --%>


                                   <div class="col-lg-6" >

                                    <h4>&nbsp;</h4>
                                    <br />

                                   <table width="100%">
                                    <tr>
                                        <td>
                                            Account
                                           <asp:DropDownList ID="ddlAccountNames" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>
                                              
                                        </td> 
                                         
                                    </tr>
                                       <tr>
                                            <td>
                                          Disbursement Schedule <asp:TextBox ID="lblBalance" Enabled="false"  CssClass="hidden"   runat="server" Text=""></asp:TextBox> 
                                         <%--<asp:CompareValidator runat="server" id="cmpNumbers" ValidationGroup="Release" controltovalidate="lblBalance" controltocompare="lblTotalReleasePayeeAmount" operator="GreaterThanEqual"  type="Currency" ForeColor="Red"    errormessage="*Amount Exceeded..." />--%>  
                                         <asp:DropDownList ID="ddlCashNo" CssClass="form-control" AutoPostBack="true"  runat="server"></asp:DropDownList>
                                        
                                        </td>
                                       </tr>
                                       <tr>
                                   <%-- <td>Payee
                                        <asp:DropDownList ID="ddlPayee" CssClass="form-control"  runat="server"></asp:DropDownList>
                                    </td>--%>
                                    
                                <%--    <td>Amount 
                                      <asp:TextBox ID="AM" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>--%>
                                 <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators"  Display="Dynamic" ControlToValidate="AM" runat="server" ForeColor="Red" ErrorMessage="*Amount"  ></asp:RequiredFieldValidator>
                                    </td>
                                    --%>
                                     
                                    <td>
                                        <br /> <br />
                                        <asp:Label ID="lblNCA" runat="server"   CssClass="hidden"  Text="Label"></asp:Label>
                                         <asp:Label ID="guidhidden"  CssClass="hidden"   runat="server" />

                                    </td>
                                </tr>
                                </table>




                                </div>


                        </div> 
                              
                             <%-- Payee --%>
                                     
                                 <hr />   
                                    <div class="col-lg-12" >
                                        <br />
                                  
                                 <h4>  Payees</h4>
                                   <asp:LinkButton ID="btnSearchpayee" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Search Payee Voucher"  runat="server"><i class="fa fa-search" ></i> Search Payee</asp:LinkButton> 
                                   <asp:LinkButton ID="btnAccountNumber" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Account Numbers"  runat="server"><i class="fa fa-card" ></i> Account Number</asp:LinkButton> 
                                
                                          <table width="100%" class="hidden">
                                    <tr>
                                        <td> <asp:TextBox ID="txtReleasePayee" CssClass ="form-control"  placeholder="eg. John Doe"  runat="server"></asp:TextBox></td>
                                        <td> <asp:TextBox ID="txtReleasePayeeAmount"  placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" CssClass ="form-control"  runat="server"></asp:TextBox></td>
                                        <td> <asp:LinkButton ID="btnAddReleasePayee" CssClass="btn btn-primary btn-flat"  runat="server">Add Payee</asp:LinkButton></td>
                                        
                                     </tr>
                                </table>

                                <div class="body">
<%--  --%>
                                <asp:GridView ID="GvReleasePayee" CssClass="table table-bordered" OnRowDataBound="GvReleasePayee_RowDataBound" OnRowDeleting="GvReleasePayee_RowDeleting" Width="100%" OnRowCommand="GvReleasePayee_RowCommand" AutoGenerateColumns="false"  runat="server">
                                    <Columns> 
                                        <asp:BoundField DataField="Payee" ItemStyle-Font-Size="Medium" ItemStyle-Width="150"  HeaderText="Payee" />
                                        <asp:TemplateField ItemStyle-Width="150" HeaderText="Net Amount">
                                            <ItemTemplate>
                                                 <asp:TextBox ID="txtAmount" CssClass="form-control"  onkeyup="javascript:this.value=Mask(this.value);" Width="200px"  runat="server" Text='<%#Eval("Amount")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField ItemStyle-Width="150" HeaderText="Account Number">
                                            <ItemTemplate>
                                                <table>
                                                    <tr>
                                                        <td> <asp:TextBox ID="txtAccount" CssClass="form-control"    Width="200px"  runat="server"   /></td>
<%--                                                        <td><asp:LinkButton ID="btnAccount" CommandName="GetAccount" CssClass="btn btn-xs btn-info" data-toggle="tooltip" title="Retrieve Account Number"  runat="server"><i class="fa fa-credit-card"></i></asp:LinkButton></td>--%>
                                                    </tr>
                                                </table>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"   HeaderText="Amount" /> 
                                         <asp:BoundField DataField="VoucherNo" ItemStyle-Width="100" HeaderText="Voucher No" /> 
                                         <asp:BoundField DataField="Date" ItemStyle-Width="100"   HeaderText="Disburse Date" /> 

                                        <asp:CommandField ShowDeleteButton="True"     ButtonType="Button" DeleteText='X' HeaderText="Remove" ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                                    </Columns>
                                    <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                    <EmptyDataTemplate>
                                        <h4><i class="fa fa-close" ></i> No Payees Found</h4>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                                    
                                    <table class="hidden">
                                        <tr>
                                            <td> Total Amount: </td>
                                            <td><asp:Textbox ID="lblTotalReleasePayeeAmount" CssClass="form-control"  ForeColor="Blue" Font-Size="Medium"  Font-Bold="true"  runat="server" Text=""></asp:Textbox> </td>
                                        </tr>
                                    </table>
                                <hr />
                                     
                                <div style="text-align:center"> 
                                     <asp:LinkButton ID="SaveMe" CausesValidation="true"  ValidationGroup="Release" Width="150"  CssClass="btn btn-flat btn-primary" OnClientClick="return confirm('Save data?');" runat="server">Save</asp:LinkButton>
                                </div>
                                     
                                   </div> 
                                      </div>


                             <%-- / Payee --%>

                          </asp:View>
 
                       <%-- Add Release --%>

                                 
                         

                            <asp:View ID="View2" runat="server">

                            </asp:View>



                         </asp:MultiView>





                            </div>
                        </div>
                    </div>
                </div>





    </section>


    <asp:ModalPopupExtender ID="mpextPayees" PopupControlID="Panel4" BackgroundCssClass="modalBackground" CancelControlID="Button3" TargetControlID="btnSearchpayee" runat="server" />
         <asp:Panel ID="Panel4" CssClass="modalPopupz" Style="display: none" Width="90%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-users"></i> Search for Payees </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="Button3" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />  
                    
                     <div class="col-lg-12">
                                  <div class="pull-right" >
                             <asp:LinkButton ID="btnGetPayees" CssClass="btn btn-primary btn-flat" CausesValidation ="false"   runat="server"><i class="fa fa-plus" ></i> Add Selected Payees</asp:LinkButton>
                         </div>
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i>  Search for Payee. Click the checkbox and click Add Selected Payee. Search for Payee. 
                      </div> 
                              
                         <table   class="activity">
                             <tr>
                                 <td>
                                     <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                 <td colspan="20"> <asp:TextBox ID="txtSearchPayee" Width="99%" CssClass="form-control" placeholder="Search Payee or Voucher Control no."  runat="server"></asp:TextBox></td>
                                    <td>  <asp:DropDownList ID="ddlDisburseYear" AutoPostBack="true"  CssClass="form-control" runat="server"></asp:DropDownList> </td>
                                   </tr>
                         </table>
                            
                          <div class="col-lg-12" > 
                      
                        <div style="overflow: auto; overflow-x: hidden; height: 500px">
                         
                            <asp:GridView ID="GVdisbursePayee" CssClass="table table-bordered" DataKeyNames="Guid"  Width="100%" AutoGenerateColumns="false" PageSize="100" AllowPaging="true" OnPageIndexChanging="GVdisbursePayee_PageIndexChanging"   OnRowDataBound="GVdisbursePayee_RowDataBound"   runat="server">
                               <Columns>
                                   <asp:TemplateField>
                                    <HeaderTemplate>
                                      <asp:CheckBox ID="chkAll" AutoPostBack="true"  OnCheckedChanged="chkAll_CheckedChanged" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                      <asp:CheckBox ID="chk" OnCheckedChanged="chkAll_CheckedChanged" runat="server" />
                                    </ItemTemplate>
                                   </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Voucher No.">
                                     <ItemTemplate>
                                         <asp:LinkButton ID="btnVoucherNumber" CommandName="Select" runat="server"><%#Eval("DisburseCN")%></asp:LinkButton>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                                   <asp:BoundField DataField="Payee"  HeaderText="Payee" /> 
                                   <asp:BoundField DataField="TotalAmount" DataFormatString="{0:N}" HeaderText="Net Ammount" />
                                   <asp:BoundField DataField="DisburseDate" HeaderText="Dirsbursement Date"  DataFormatString="{0: MMM dd, yyyy}" />
                                   <asp:BoundField DataField="Guid" HeaderText="Gu" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                   <asp:BoundField DataField="DisburseCN" HeaderText="Gu" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                      <asp:TemplateField ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden">
                                             <ItemTemplate>
                                                 <asp:TextBox ID="txtAccount" runat="server" Text=""></asp:TextBox>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                        <%--<asp:BoundField DataField="ReleasePayee" ItemStyle-Width="50"  HeaderText="Available"   />--%>

                               </Columns>
                                <EmptyDataTemplate>
                                   <h4>  <i class="fa fa-user"></i> No Payees Found </h4>
                                </EmptyDataTemplate>
                                <HeaderStyle BackColor="#2980b9"  ForeColor="White" />
                            </asp:GridView>
                                         
                          </div>

                          </div>
                                    

                    </div>
                           

                        

                </asp:Panel>



     <asp:ModalPopupExtender ID="mpextDisbursement" PopupControlID="Panel1" BackgroundCssClass="modalBackground" CancelControlID="Button1" TargetControlID="lblpanel" runat="server" />
         <asp:Panel ID="Panel1" CssClass="modalPopupz" Style="display: none" Width="60%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-file"></i>  Disbursement Voucher </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />  
                    
                     <div class="col-lg-12">
                                   
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Original Disbursement Voucher.
                      </div> 

                         <asp:Label ID="lblDisbursementGuid" CssClass="hidden" runat="server" Text="Label"></asp:Label>
                               <div class="nav-tabs-custom">
                <ul class="nav nav-tabs">
                  <li class="active"><a href="#tab_1" data-toggle="tab"> Disbursement Voucher     </a></li>
                  <li><a href="#tab_2" data-toggle="tab">Payee   </a></li>
                </ul>
                <div class="tab-content">
                  <div class="tab-pane active" id="tab_1">
                       
                        <div style="overflow: auto; overflow-x: hidden; height: 250px">
                                <br />
                         <table width="100%" class="table table-bordered" >
                             <tr>
                                 <td>   Disbursement Voucher No. </td>
                                 <td> <asp:Label ID="lblDisbursementVoucherNo" Font-Size="Medium"  runat="server" Text="Label"></asp:Label></td>
                             </tr>
                              <tr class="hidden">
                                 <td>  Payee  </td>
                                 <td>   <asp:Label ID="lblPayee" Font-Size="Medium"  runat="server" Text="Label"></asp:Label> </td>
                             </tr>
                              <tr>
                                 <td> Disbursement Date </td>
                                 <td> <asp:Label ID="lblDisburseDate" Font-Size="Medium"  runat="server" Text="Label"></asp:Label>  </td>
                             </tr>
                               <tr>
                                 <td>  Gross Amount  </td>
                                 <td>     <asp:Label ID="lblGrossAmount" Font-Size="Medium"  runat="server" Text="Label"></asp:Label> </td>
                             </tr>
                               <tr>
                                 <td> Deductions   </td>
                                 <td>   <asp:Label ID="lblDeductions" Font-Size="Medium"  runat="server" Text="Label"></asp:Label>  </td>
                             </tr>
                                  <tr>
                                 <td> Net Amount </td>
                                 <td>   <asp:Label ID="lblNetAmount" Font-Size="Medium"  runat="server" Text="Label"></asp:Label></td>
                             </tr>
                         </table>
                             
                                         
                          </div>
                       
                      </div> 
                          
                                 
                  <div class="tab-pane" id="tab_2">    
                      <div style="overflow: auto; overflow-x: hidden; height: 250px">
                        <br />
                          <asp:GridView ID="GvPayees" AutoGenerateColumns="false" DataKeyNames="Guid"      CssClass="table table-bordered" width="100%"  runat="server">
                                                  <Columns>
                                                            <asp:TemplateField ItemStyle-Width="20">
                                                                  <ItemTemplate>
                                                                   <%#Container.DataItemIndex +1 %>.
                                                                 </ItemTemplate>
                                                             </asp:TemplateField>
                                                            <asp:BoundField DataField="Payee" ItemStyle-Font-Size="Medium"  HeaderText="Payee" />
                                                            <asp:BoundField DataField="NetAmount"  HeaderText="Gross Amount (a)" DataFormatString="{0:N}" />
                                                      
                                                            <asp:BoundField DataField="Deductions" HeaderText="Deductions (b)" DataFormatString="{0:N}" /> 
                                                            <asp:BoundField DataField="TotalAmount" HeaderText="Total Net Amount (a-b)" DataFormatString="{0:N}" />                                                             
                                                            
                                                     </Columns>
                                                  <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                          </asp:GridView>
                                         
                          </div>
                    </div>
                           
                    </div> 
                        </div> 
                         </div> 
                </asp:Panel>

       <asp:Label ID="lblpanel" runat="server" Text=" "></asp:Label>


                                    

  

                                                
            </ContentTemplate> 
       </asp:UpdatePanel> 


         </section>


    


     <script src="../plugins/moneyMask.js"></script>
     <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:HiddenField ID="HiddenField1" runat="server" />
 
   


</asp:Content>

