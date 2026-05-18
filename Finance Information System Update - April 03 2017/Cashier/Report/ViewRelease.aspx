<%@ Page Title="Release" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" debug="true" CodeFile="ViewRelease.aspx.vb" Inherits="Cashier_ViewRelease" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     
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

    <%-- Header --%>
    <section class="content">
        <section class="content-header">
            <h1> <asp:Label ID="lblPayeeTitle" runat="server"   Text="Label"></asp:Label> - <small>Manage Release</small>
                   
             </h1>
            <ol class="breadcrumb">
                <li><a href="Releases.aspx"><i class="fa fa-sticky-note-o"></i>Release</a></li>
                <li class="active">View Release</li>
            </ol>
        </section>


        <asp:Literal ID="Literal1" runat="server"></asp:Literal>




        <%-- Content --%>

        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">


                            <asp:MultiView ID="MultiView1" runat="server">

                                <asp:View ID="View1" runat="server">
                                     

                            <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> Review the disbursed Obligation and a Check release. by choosing ADA and Others you can add a serial number but if you have to choose check a dropdown will appear to see the available checks.
                            </div>
                            <div >
                                
                                <div class="pull-right" >
                                           <asp:LinkButton ID="btnFundings" CssClass="btn btn-primary btn-flat" Visible="false"  data-toggle="tooltip" title="Bank Account Profile" CausesValidation="false" runat="server"><i class="fa fa-bank" ></i> Bank Profile </asp:LinkButton>
                                           <asp:LinkButton ID="btnReleaseGrid" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="List of Release" CausesValidation="false" runat="server">  Release <span class="badge"> <asp:Label ID="lblcountRelease" runat="server" Text="Label"></asp:Label></span> </asp:LinkButton>
                                 </div>

                                Obligation Number: <asp:LinkButton ID="lblObligationNumber" data-toggle="tooltip" title="Display Obligation"  Font-Bold="true" ForeColor="Blue" runat="server" Text="Label"></asp:LinkButton><br />
                                Voucher Number:   <asp:Label ID="lblDisburseNo" Font-Bold="true" ForeColor="Blue" runat="server" Text=""></asp:Label><br />



                            <br />
                                <h4>  Add Release </h4>   <br /> 

                                <table width="100%">
                                    <tr>
                                        <td>FundSource
                                            <asp:DropDownList ID="ddlFundSource"  AutoPostBack="true"   CssClass="form-control" runat="server"></asp:DropDownList>
                                        </td>
                                        <td>
                                          Account Names:
                                           <asp:DropDownList ID="ddlAccountNames" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>
                                              
                                        </td>
                                        <td>
                                          NCA <asp:TextBox ID="lblBalance"  CssClass="hidden"   runat="server" Text="Label"></asp:TextBox> 
                                            <asp:CompareValidator runat="server" id="cmpNumbers" ValidationGroup="Release" controltovalidate="lblBalance" controltocompare="lblTotalReleasePayeeAmount" operator="GreaterThanEqual"  type="Currency" ForeColor="Red"    errormessage="*Amount Exceeded..." />  
                                         <asp:DropDownList ID="ddlCashNo" CssClass="form-control" runat="server"></asp:DropDownList>
                                         <asp:HiddenField ID="guidhidden" runat="server" />

                                        </td>
                                        <td>Payment
                                            <asp:DropDownList ID="MP" AutoPostBack="true" CssClass="form-control" runat="server">
                                                <asp:ListItem>ADA</asp:ListItem>
                                                <asp:ListItem>MDS Check</asp:ListItem>
                                                <asp:ListItem>Commercial Check</asp:ListItem>
                                               <%-- <asp:ListItem>NTA Received</asp:ListItem>
                                                <asp:ListItem>Others</asp:ListItem>--%>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic"  ValidationGroup="Release" ControlToValidate="MP" runat="server" ForeColor="Red" ErrorMessage="Select"></asp:RequiredFieldValidator>
                                        </td>
                                         
                                    </tr><tr>
                                   <%-- <td>Payee
                                        <asp:DropDownList ID="ddlPayee" CssClass="form-control"  runat="server"></asp:DropDownList>
                                    </td>--%>
                                    <td>
                                        <asp:Label ID="Serial1" runat="server" Text="Check Serial No. "></asp:Label>
                                        <asp:Label ID="Serial2" runat="server" Text="Control Number "></asp:Label>

                                        <asp:TextBox ID="txtSerial" CssClass="form-control" runat="server"></asp:TextBox>

                                        <asp:DropDownList ID="CL" CssClass="form-control" runat="server">
                                        </asp:DropDownList>

                                    </td>
                                <%--    <td>Amount 
                          <asp:TextBox ID="AM" Enabled="false" CssClass="form-control" runat="server"></asp:TextBox>--%>
                                        <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators" 
                                                         Display="Dynamic" ControlToValidate="AM" runat="server" ForeColor="Red" ErrorMessage="*Amount"  ></asp:RequiredFieldValidator>
                                    </td>
                                    --%>
                                    
                                    <td>OR number(optional)
                          <asp:TextBox ID="OR" CssClass="form-control" runat="server"></asp:TextBox>
                                     <%--   <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="Validators"
                                            Display="Dynamic" ControlToValidate="OR" runat="server" ForeColor="Red" ErrorMessage="*OR"></asp:RequiredFieldValidator>--%>
                                    </td>
                            <td>Payment Date&nbsp; <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators"  Display="Dynamic" ControlToValidate="RD" ValidationGroup="Release" runat="server" ForeColor="Red" ErrorMessage="*Release Date"></asp:RequiredFieldValidator>

                            <asp:CalendarExtender ID="Calendar1" PopupButtonID="RD" runat="server" TargetControlID="RD" Format="MMM dd, yyyy">
                            </asp:CalendarExtender>
                                        <asp:TextBox ID="RD" CssClass="form-control" runat="server" placeholder="Click to open calendar"></asp:TextBox>
                                        
                                    </td>


                                    <td>

                                        <br />
                                    </td>
                                </tr>
                                </table>

                            </div>

                             <%-- Payee --%>
                                     
                                 <br />
                                 <h4>  Payees</h4>
                                   <asp:LinkButton ID="btnSearchpayee" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Search for Payee in Voucher"  runat="server"><i class="fa fa-search" ></i> Search Payee</asp:LinkButton> 
                                <table width="100%" class="hidden">
                                    <tr>
                                        <td> <asp:TextBox ID="txtReleasePayee" CssClass ="form-control"  placeholder="eg. John Doe"  runat="server"></asp:TextBox></td>
                                        <td> <asp:TextBox ID="txtReleasePayeeAmount"  placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" CssClass ="form-control"  runat="server"></asp:TextBox></td>
                                        <td> <asp:LinkButton ID="btnAddReleasePayee" CssClass="btn btn-primary btn-flat"  runat="server">Add Payee</asp:LinkButton></td>
                                        
                                     </tr>
                                </table>

                                <div class="body">

                                <asp:GridView ID="GvReleasePayee" CssClass="table table-bordered" Width="90%" OnRowDataBound="GvReleasePayee_RowDataBound" OnRowDeleting="GvReleasePayee_RowDeleting"  AutoGenerateColumns="false"  runat="server">
                                    <Columns>
                                       
                                        <asp:BoundField DataField="Payee" ItemStyle-Font-Size="Medium"   HeaderText="Payee" />
                                        <asp:BoundField DataField="Amount" DataFormatString="{0:N}" HeaderText="Amount" /> 
                                        <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"   HeaderText="Amount" /> 
                                        <asp:CommandField ShowDeleteButton="True"     ButtonType="Button" DeleteText='X' HeaderText="Remove" ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />

                                    </Columns>
                                    <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                    <EmptyDataTemplate>
                                        <h4><i class="fa fa-close" ></i> No Payees Found</h4>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                                    
                                    <table>
                                        <tr>
                                            <td> Total Amount: </td>
                                            <td><asp:Textbox ID="lblTotalReleasePayeeAmount" CssClass="form-control"  ForeColor="Blue" Font-Size="Medium"  Font-Bold="true"  runat="server" Text=""></asp:Textbox> </td>
                                        </tr>
                                    </table>
                                <hr />
                                     
                                <div style="text-align:center"> 
                                     <asp:LinkButton ID="SaveMe" CausesValidation="true"  ValidationGroup="Release" Width="150" data-toggle="tooltip" title="Save Release" CssClass="btn btn-flat btn-primary" OnClientClick="return confirm('Save data?');" runat="server">Save</asp:LinkButton>
                                </div>
                                     
                                   </div> 
                             <%-- / Payee --%>


                              </asp:View>

                             <asp:View ID="View2" runat="server">

                            <div class="body"> 
                       
                                <div class="pull-right" >
                                    <asp:LinkButton ID="btnGoback" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-angle-left" ></i> Go Back</asp:LinkButton>
                                </div>

                                <h4><i class="fa fa-map-o" ></i> Release / Checks or ADA</h4>
                                <hr />
                                <asp:GridView ID="GVR" AutoGenerateColumns="false" runat="server" DataKeyNames="GuId" OnRowDataBound="GVR_RowDataBound" OnRowCommand="GVR_RowCommand" Width="99%" ForeColor="Black" GridLines="Horizontal" BackColor="White" BorderColor="#CCCCCC" CssClass="table table-bordered table-hover" BorderStyle="None" BorderWidth="1px">
                                    <Columns>
                                        <asp:BoundField DataField="GuId" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                        <asp:BoundField DataField="RelesDate"  HeaderText="Date of Release" ItemStyle-Width="150" DataFormatString="{0: MMM dd, yyyy}" />
                                        <asp:BoundField DataField="Payee"  HeaderText="Payee"  ItemStyle-Width="300"  />
                                        <asp:BoundField DataField="FundSource"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  />
                                        <asp:BoundField DataField="ModeofPayment" HeaderText="Mode of Payment" SortExpression="Payment Mode" HtmlEncode="false" />
                                        <asp:BoundField DataField="CheckNo" HeaderText="CheckNo" SortExpression="Check No" HtmlEncode="false" />
                                        <asp:TemplateField HeaderText="Control Number">
                                            <ItemStyle CssClass="hidden" />
                                            <HeaderStyle CssClass="hidden" />
                                            <ItemTemplate>
                                                <asp:Label ID="lblr2" runat="server" Text=""><%#Eval("ReleasesCN")%></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RelAmount" HeaderText="Amount Release" DataFormatString="{0:N}" SortExpression="Check No" HtmlEncode="false" />
                                            <asp:BoundField DataField="ORnumber" HeaderText="OR number" SortExpression="Check No" HtmlEncode="false" />
                                            <asp:BoundField DataField="Status"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  />

                                       
                                         <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="DELRES" CommandName="Remove" data-toggle="tooltip" title="Delete" CausesValidation="false" ForeColor="White" class="btn   btn-xs btn-danger" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" CommandArgument='<%#Eval("id")%>' runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                                <asp:LinkButton ID="btnPrint" CommandName="Select" data-toggle="tooltip" title="Print" CommandArgument='<%#Eval("CheckNo") %>' CausesValidation="false" ForeColor="White" class="btn  btn-xs btn-primary" runat="server"><i class="fa fa-print" ></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h4><i class="fa fa-close" ></i> No Release</h4>
                                    </EmptyDataTemplate>
                                    <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                    <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                    <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                                  
                                </asp:GridView>
                            </div>

                                </asp:View>

                            </asp:MultiView>
                            


                        </div>
                    </div>
                </div>
            </div>
        </section>

        <%-- / Content --%>









        <%-- Modals --%>


       <asp:ModalPopupExtender ID="mpextObligation" PopupControlID="Panel1" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" TargetControlID="lblObligationNumber" runat="server" />
         <asp:Panel ID="Panel1" CssClass="modalPopupz" Style="display: none" Width="70%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-search-plus"></i>  View Obligation </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="btnCancel1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />  
                    
                     <div class="col-lg-12">
                               
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Display Obligation Profile.
                                    </div>

                        <div style="overflow: auto; overflow-x: hidden; height: 480px">
                         
                               
                                        <table width="100%" border="1">
                                            <tr >
                                                <td style="text-align: left;  padding:3px "><span>Obligation Date </span> </td> 
                                                <td style="text-align: center; padding:3px  "><asp:Label ID="lblObligationDate" runat="server" ></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left; padding:3px  ">Obligation CN </td>
                                                <td style="text-align: center; padding:3px  ">   <asp:Label ID="lblControlNumber" runat="server" ></asp:Label></td>
                                            </tr>

                                           <%-- <tr>
                                                  <td style="text-align: left;  padding:3px ">Source of Funds    </td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblFundSource"    runat="server"  > </asp:Label></td>
                                            </tr>--%>
                                               <tr>
                                                 <td style="text-align: left;  padding:3px ">Charge FY    </td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblForYear"    runat="server"  > </asp:Label></td>
                                            </tr>
                                            <%--  <tr>
                                                 <td style="text-align: left;  padding:3px ">Responsibility Center</td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblResponsibilityCenter"    runat="server"  > </asp:Label></td>
                                            </tr>--%>
                                            <tr>
                                                <td style="text-align: left;  padding:3px ">Payee </td>
                                                <td style="text-align: center; padding:3px  "> <asp:Label ID="lblPayee" Font-Bold="true" runat="server" ></asp:Label></td>
                                             
                                            </tr> 
                                             <tr>
                                                <td  style="text-align: left;   padding:3px">Expense Type  </td>
                                                 <td style="text-align: center; padding:3px  "><asp:Label ID="lblExpenseClass" runat="server"   ></asp:Label></td>
                                            </tr>   
                                                    <tr>

                                                    <td colspan="10" style="padding:3px">  
                                                        <br />                                                  
                                                        <b> List of Expenses</b>
                                                          <asp:GridView ID="GVObligations" DataKeyNames="id" Width="100%" CssClass="table-bordered table"   AutoGenerateColumns="false" runat="server">
                                                            <Columns>
                                                                 <asp:BoundField DataField="FundSource" HeaderText="FundSource" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="RCenter" HeaderText="Responsibility Center" ItemStyle-Width="170" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="Appropriationz" HeaderText="Appropriation" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="ExpenseType" HeaderText="ExpenseType" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" HtmlEncode="false" />  
                                                              </Columns>
                                                        <HeaderStyle BackColor="#66a3ff" HorizontalAlign="Center" ForeColor="White" />
                                                              <EmptyDataTemplate>
                                                                   <i class="fa fa-close" ></i> No Record 
                                                              </EmptyDataTemplate>
                                                    </asp:GridView>
                                                      <b> Source Documents</b> 
                                                          <asp:GridView ID="GVPR" DataKeyNames="id" Width="100%" CssClass="table-bordered table-hover table" AutoGenerateColumns="false" runat="server">
                                                            <Columns>
                                                                 <asp:BoundField DataField="SourceDocuments" HeaderText="Documents" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="DocumentDate" HeaderText="Date" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="DocumentControlNo" HeaderText="Control" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="abcAmount" HeaderText="ABC Amount" DataFormatString="{0:N}" HtmlEncode="false" />  
                                                          </Columns> 
                                                        <HeaderStyle BackColor="#66a3ff" HorizontalAlign="Center" ForeColor="White" />
                                                               <EmptyDataTemplate>
                                                                   <i class="fa fa-close" ></i> No Record 
                                                              </EmptyDataTemplate>
                                                    </asp:GridView>
                                                    </td>
                                                </tr>
                                            <tr>
                                                <td style=" padding:3px">&nbsp;&nbsp;Total Amount: 
                                                    <asp:Label ID="lblTotalAmount" Font-Size="Large" runat="server" ForeColor="Green" Text=""></asp:Label>

                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="10" style=" padding:3px">Particulars 
                                                   
                                                    <p>
                                                          <asp:Label ID="lblParticular"   runat="server"> </asp:Label>
                                                            </p>
                                                </td>
                                            </tr> 
                                            <tr>
                                                <td style=" padding:3px"><%--Document Type--%></td>
                                                <td style="text-align: center; padding:3px  ">
                                                    <asp:Label ID="lblDocumentType"   runat="server"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                            <hr />
                            <div>
                                <table >
                                    <tr>
                                        <td> <asp:Label ID="lbluser" runat="server" Text="Label"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td> <asp:Label ID="lbldatecreated" runat="server" Text="Label"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>


                                    </div>
                                    

                           </div>
                           

                        

                </asp:Panel>

        <asp:ModalPopupExtender ID="mpextFunding" PopupControlID="Panel2" BackgroundCssClass="modalBackground" CancelControlID="Button1" TargetControlID="btnFundings" runat="server" />
        <asp:Panel ID="Panel2" CssClass="modalPopupz" Style="display: none" Width="40%" runat="server">
            <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-bank"></i> Bank Profile
                            <asp:Label ID="lblfundsource1" runat="server" Visible="false"  Text=""></asp:Label>
                        </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
            <div class="col-lg-12">
                <div class="breadcrumb">
                    <i class="fa fa-question-circle"></i> Bank Account detail.
         
                </div>

                <div class="col-lg-12">
                  

                    <asp:Label ID="lblhiddenGUID" CssClass="hidden" runat="server" Text=""></asp:Label>

                    <table class="table-bordered" width="100%">
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    Account Name 
                                </div>
                            </td>
                            <td>
                                <asp:Label ID="lblAccountFund" runat="server"></asp:Label>

                            </td>

                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    Account No# 
                                </div>
                            </td>
                            <td>
                                <asp:Label ID="lblAccountNo" placeholder="eg: xxxx-xxxxx-x or others" runat="server"></asp:Label>
                            </td>


                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    Account Type 
                                </div>
                            </td>
                            <td>
                                <asp:Label ID="lblAccountType" runat="server">  </asp:Label>

                            </td>

                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    Bank Name 
                                </div>
                            </td>
                            <td>
                                <asp:Label ID="lblBankName" placeholder="eg: LandBank, BDO" runat="server"></asp:Label>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    Agency Code 
                                </div>
                            </td>
                            <td>
                                <asp:Label ID="lblAgencyCode" placeholder="eg: D-8560" runat="server"></asp:Label>

                            </td>

                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    Area Code 
                                </div>
                            </td>
                            <td>
                                <asp:Label ID="lblAreaCode" placeholder="eg: 1118" runat="server"></asp:Label>

                            </td>

                        </tr>
                    </table>
                    <hr />
                </div>
                  <div class="pull-right">
                        <asp:LinkButton ID="btnFullBankAccount" CausesValidation="false" CssClass="btn btn-info btn-flat"  runat="server"><i class="fa  fa-external-link-square"></i> Click here to edit bank account</asp:LinkButton>

                    </div>

              
                    <asp:Label ID="lblCheckDate" CssClass="hidden" runat="server" Text=""></asp:Label> 
                <hr />
               

            </div>
        </asp:Panel>
         
        <asp:ModalPopupExtender ID="mpextPrinting" PopupControlID="Panel3" BackgroundCssClass="modalBackground" CancelControlID="Button2" TargetControlID="lblPrint" runat="server" />
        <asp:Panel ID="Panel3" CssClass="modalPopupz" Style="display: none" Width="70%" runat="server">
            <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-print"></i> Print Check </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
            <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Print Check" OnClientClick="return PrintPanel();" runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>
            <hr />
            <asp:Panel ID="PanelPrint" runat="server">

                <div class="col-lg-12">

                    <asp:Label ID="lblguids" runat="server" Text=""></asp:Label>

                    <asp:Label ID="lblAccountNumber" runat="server" Text=""></asp:Label><br />

                    <div style="float: right; width: 170px;">
                        <asp:Label ID="lblDateNow" runat="server" Font-Size="Medium" Font-Underline="true" Text="Label"></asp:Label><br />
                        <asp:Label ID="lblCash" runat="server" Font-Size="Larger" Font-Underline="true" Text="Label"></asp:Label>
                    </div>
                    <br />
                    <table style="font-size: 18px">
                        <tr>
                            <td>Pay to the Order of&nbsp;&nbsp;</td>
                            <td style="text-decoration: underline; text-align: center" colspan="10">***<asp:Label ID="lblPayeex" Font-Underline="true" runat="server" Text="Label"></asp:Label>***</td>
                        </tr>
                        <tr>
                            <td>PESOS&nbsp;&nbsp;</td>
                            <td style="text-decoration: underline; text-align: center" colspan="10">***<asp:Label ID="lblCurrency" Font-Underline="true" runat="server" Text="lblPesos"></asp:Label>***</td>
                        </tr>
                    </table>

                    <div style="float: right; width: 220px;">
                        <table class="table table-bordered" width="70%">
                            <tr>
                                <td>Fund</td>
                                <td>Agency</td>
                                <td>Area</td>
                                <td>Allotment</td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblfund1" runat="server" Text=""></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblagency1" runat="server" Text=""></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblarea1" runat="server" Text=""></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblallotment1" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />
                    <br />
                    <br />
                    <br />
                    <br />
                    <div style="float: right; width: 50%;">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="lbleft" runat="server" Font-Size="Large" Font-Bold="true" Text="Label"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<br />
                                </td>

                                <td>
                                    <asp:Label ID="lblRight" runat="server" Font-Size="Large" Font-Bold="true" Text="Label"></asp:Label><br />
                                </td>

                            </tr>
                            <tr>
                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblDesignation0" Font-Size="Small" Font-Bold="true" runat="server" Text="Label"></asp:Label>
                                </td>
                                <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblDesignation" Font-Size="Small" Font-Bold="true" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                        </table>

                    </div>

                </div>

            </asp:Panel>
        </asp:Panel>

        <asp:Label ID="lblPrint" CssClass="hidden" runat="server" Text="Label"></asp:Label>

          <asp:ModalPopupExtender ID="mpextPayees" PopupControlID="Panel4" BackgroundCssClass="modalBackground" CancelControlID="Button3" TargetControlID="btnSearchpayee" runat="server" />
         <asp:Panel ID="Panel4" CssClass="modalPopupz" Style="display: none" Width="70%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-users"></i>  List of Payees </td>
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
                             <asp:LinkButton ID="btnGetPayees" CssClass="btn btn-primary btn-flat" CausesValidation ="false"   runat="server">Get Selected Payees</asp:LinkButton>
                         </div>
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Search for Payee
                      </div> 
                        <div class="pull-left" >
                             
                         <table>
                             <tr>
                                 <td>
                                     <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                 <td> <asp:TextBox ID="txtSearchPayee" CssClass="form-control"  runat="server"></asp:TextBox></td>
                             </tr>
                         </table>
                           </div>
                          <div class="col-lg-12" > 
                       <hr />
                        <div style="overflow: auto; overflow-x: hidden; height: 400px">
                         
                            <asp:GridView ID="GVdisbursePayee" CssClass="table table-bordered"  Width="100%" AutoGenerateColumns="false"      runat="server">
                               <Columns>
                                   <asp:TemplateField>
                                    <HeaderTemplate>
                                      <asp:CheckBox ID="chkAll" AutoPostBack="true"  OnCheckedChanged="chkAll_CheckedChanged" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                      <asp:CheckBox ID="chk" OnCheckedChanged="chkAll_CheckedChanged"    runat="server" />
                                    </ItemTemplate>
                                   </asp:TemplateField>
                                   <asp:BoundField DataField="Payee" ItemStyle-Font-Size="Medium"   HeaderText="Payee" />
                                   <asp:BoundField DataField="NetAmount" DataFormatString="{0:N}" HeaderText="NetAmount" />
                                   <asp:BoundField DataField="Deductions" DataFormatString="{0:N}" HeaderText="Deductions" />
                                   <asp:BoundField DataField="TotalAmount" DataFormatString="{0:N}" HeaderText="Total" />
                                   <asp:BoundField DataField="DateAdded" HeaderText="Date" />
                                   <asp:BoundField DataField="Guid" HeaderText="Gu" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />

                               </Columns>
                                <HeaderStyle BackColor="#2980b9"  ForeColor="White" />
                            </asp:GridView>
                                         
                          </div>

                          </div>
                                    

                    </div>
                           

                        

                </asp:Panel>




        <%-- / Modals --%>
    </section>

        </ContentTemplate>
    </asp:UpdatePanel> 
    <script src="../plugins/moneyMask.js"></script>
     <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:HiddenField ID="HiddenField1" runat="server" />
 
   
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=PanelPrint.ClientID%>");
            var printWindow = window.open('', '', 'height=350,width=750');
            printWindow.document.write('<html><head><title>Check</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
        }
    </script>

</asp:Content>

