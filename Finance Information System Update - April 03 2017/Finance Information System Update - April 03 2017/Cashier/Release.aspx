<%@ Page Title="Release" Language="VB" MasterPageFile="~/Cashier/Site.master"   AutoEventWireup="false" CodeFile="Release.aspx.vb" Inherits="Cashier_Release" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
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
        
        <section class="content-header">
            <h1>Release No# -  <asp:Label ID="lblReleaseNo" runat="server"   Text="Label"></asp:Label>  <small>Manage Release</small>
                   
             </h1>
            <ol class="breadcrumb">
                <li><a href="Releases.aspx"><i class="fa fa-sticky-note-o"></i>Release</a></li>
                <li class="active">View Release</li>
            </ol>
        </section>

             
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

             <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">
    
                            <div class="breadcrumb">
                                   <div class="pull-right" >

                             Status:  <asp:Label ID="lblStatus" runat="server"   Text="Label"></asp:Label>
                            </div>
                                <i class="fa fa-question-circle"></i> Display Release      
                                  
                            </div>
                              
                            <asp:Label ID="lblNCAScheduleGUID" CssClass="hidden" runat="server" Text=""></asp:Label>
                            <asp:Label ID="lblAccounName" runat="server" CssClass="hidden" Text="Label"></asp:Label>
                            <asp:Label ID="lblORNumber" runat="server" CssClass="hidden" Text="Label"></asp:Label>


                            <div class="col-lg-12" > 

                               <table width="100%">
                                   <tr>
                                        <td>
                                            Serial No. <br />
                                            <asp:Label ID="lblCheckNo" Font-Size="Medium"  runat="server"  /></td>
                                        <td>Fud Source <br />
                                            <asp:Label ID="lblFundSource" Font-Size="Medium"  runat="server"  /></td>
                                        <td>
                                            Payment Mode <br />
                                            <asp:Label ID="lblModeOfPayment" Font-Size="Medium"  runat="server"  /></td>
                                        <td>
                                            Total Release Amount <br />
                                            <asp:Label ID="lblRelAmount" Font-Size="Medium"  runat="server"  /></td>
                                        <td>
                                            Date of Release <br />
                                            <asp:Label ID="lblRelDate" Font-Size="Medium"  runat="server"  /></td>
                                   </tr>
                               </table>
                                  </div>
                            <br /> 
                             <asp:Label ID="lblRelAmount1" CssClass="hidden"  runat="server"  />
                            <hr />
                            <br />
                            <div class="col-lg-12" >

                                <div class="pull-right"  >
                                    <asp:LinkButton ID="btnNewRelease" CssClass="btn btn-primary btn-flat" Width="120"     runat="server"><i class="fa fa-pencil" ></i> New Release</asp:LinkButton>
                                      <asp:LinkButton ID="btnRetrieve" CssClass="btn btn-primary btn-flat"   runat="server"><i class="fa fa-card" ></i> Account Numbers</asp:LinkButton>
                                    <asp:LinkButton ID="btnPrinting" CssClass="btn btn-primary btn-flat" Width="120"  runat="server"><i class="fa fa-print" ></i> Print</asp:LinkButton>
                                    <asp:LinkButton ID="btnSearchPayee" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i> Search Payee</asp:LinkButton>
                                </div>

                          
                            <h4>Release Payee</h4>
                            <asp:GridView ID="GvReleasePayees" CssClass="table table-bordered"   Width="100%" OnRowCommand="GvReleasePayees_RowCommand" OnPageIndexChanging="GvReleasePayees_PageIndexChanging" OnRowDataBound="GVR_RowDataBound"  AllowPaging="true" PageSize="50" AutoGenerateColumns="false"  runat="server">
                                <Columns>
                                    <asp:BoundField DataField="DisbursementPayeeGuid" HeaderText="Payee" ItemStyle-Font-Size="Medium" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"  SortExpression="Payee" />
                                    <asp:BoundField DataField="Payee" HeaderText="Payee" ItemStyle-Font-Size="Medium"  SortExpression="Payee" />
                                      <asp:TemplateField HeaderText="Net Amount">
                                       <ItemTemplate>
                                           <asp:TextBox ID="txtAmount" CssClass="form-control"  runat="server" Text='<%#Eval("Amount", "{0:N}")%>' />
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Account Number">
                                       <ItemTemplate>
                                           <table>
                                               <tr>
                                                   <td>  <asp:TextBox ID="txtAccount" CssClass="form-control"  runat="server" Text='<%#Eval("AccountNumber")%>' /></td>
<%--                                                    <td><asp:LinkButton ID="btnAccount" CommandName="GetAccount" CssClass="btn btn-xs btn-info" data-toggle="tooltip" title="Retrieve Account Number"  runat="server"><i class="fa fa-credit-card"></i></asp:LinkButton></td>--%>

                                               </tr>
                                           </table>
                                         
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                     <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MMM dd, yyyy}" />
                                     <asp:BoundField DataField="Guid"  HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"   />
                                    <asp:TemplateField ItemStyle-Width="100" HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove Payee" CommandName="Remove" CommandArgument='<%#Eval("id")%>' OnClientClick="return confirm ('Delete Payee?')"  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle BackColor="#2980b9"  ForeColor="White" />
                                  <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                    <PagerSettings Position="TopAndBottom" />
                            </asp:GridView>
                              </div>
                            <hr />
                            <div class="col-lg-5" >
                                <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="120" runat="server"><i class="fa fa-edit" ></i> Save</asp:LinkButton>
                                <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat" Width="120"  OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" runat="server"><i class="fa fa-close" ></i> Remove</asp:LinkButton>
                              
                            </div>

                            </div>
                        </div>
                    </div>
                </div>
                 </section>
 

    <%-- Modal PopUps --%>

      
        <asp:Label ID="lblPrint" runat="server" Text=""></asp:Label>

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


            <%-- panel Check --%>

            <asp:Panel ID="PanelCheck" runat="server">

         
                <asp:LinkButton ID="btnCopies" CssClass="btn btn-primary btn-flat" Width="120"     runat="server"><i class="fa fa-ticket" ></i> Print Copies</asp:LinkButton>

            <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-flat" data-toggle="tooltip"  title="Print Check"  runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>
            <hr />
            <asp:Panel ID="PanelPrint" runat="server" Height="215" Width="575">

                <div class="col-lg-12">

                    <asp:Label ID="lblguids" runat="server" Text=""></asp:Label>

                    <asp:Label ID="lblAccountNumber" Visible ="false"  runat="server" Text=""></asp:Label><br />

                    <div style="float: right; width: 170px;">
                      <asp:Label ID="lblDateNow" runat="server" Font-Size="Medium" Font-Underline="true" Text="Label"></asp:Label> <br />
                         <asp:Label ID="lblCheckNso" runat="server" Font-Size="Medium" Font-Underline="true" Visible="false"  Text="Label"></asp:Label> 
                         <asp:Label ID="lblCash" runat="server"  Font-Underline="true"  Text="Label"></asp:Label> 
                    </div>
                    <br />
                    <table style="font-size: 18px">
                        <tr>
                            <td>Pay to the Order of&nbsp;&nbsp;</td>
                            <td style="text-decoration: underline; text-align: center" colspan="10">***<asp:Label ID="lblPayeex" Font-Underline="true" runat="server" Text="Label"></asp:Label>***</td>
                        </tr>
                        <tr>
                            <td>PESOS&nbsp;&nbsp;</td>
                            <td style="text-decoration: underline; text-align: center" colspan="10">***<asp:Label ID="lblCurrency" Font-Underline="true" runat="server" Text="lblPesos"></asp:Label>*** </td>
                        </tr>
                    </table>

                    <div style="float: right; width: 270px;">
                        <table class="table table-bordered" width="70%">
                            <tr>
                                <td>Fund</td>
                                <td>Agency</td>
                                <td>Area</td>
                                <td>Allotment</td>
                            </tr>
                            <tr>
                                <td >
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
                    <br />   <br />     <br />     <br />     <br />   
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

          <%-- /  panel Check --%>

              <%--  panel ADA --%>

            <asp:Panel ID="PanelADA" runat="server"  >
                <asp:LinkButton ID="btnPrintADA" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Print Check" OnClientClick="return PrintPanel();" runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>
            <hr />
  

                 </asp:Panel>

             <%--  /  panel ADA --%>


        </asp:Panel>
           
    <asp:ModalPopupExtender ID="mpextFunding" PopupControlID="Panel2" BackgroundCssClass="modalBackground" CancelControlID="Button1" TargetControlID="lblfundsource1" runat="server" />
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
     
    <asp:ModalPopupExtender ID="mpextPayees" PopupControlID="Panel4" BackgroundCssClass="modalBackground" CancelControlID="Button3" TargetControlID="btnSearchPayee" runat="server" /> 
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
                                
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Search for Payee. Click the checkbox and click the Mouse Icon.
                      </div> 
                              
                         <table width="20%" class="activity">
                             <tr>
                                 <td>
                                     <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                 <td colspan="20"> <asp:TextBox ID="txtSearchPayee" Width="99%" CssClass="form-control" placeholder="Search Payee or Voucher Control no."  runat="server"></asp:TextBox></td>
                             </tr>
                         </table>
                            
                          <div class="col-lg-12" > 
                      
                        <div style="overflow: auto; overflow-x: hidden; height:500px">
                         
                            <asp:GridView ID="GVdisbursePayee" CssClass="table table-bordered"  Width="100%" AutoGenerateColumns="false" PageSize="100" AllowPaging="true" DataKeyNames="Guid"     runat="server">
                               <Columns>
                                   <asp:TemplateField ItemStyle-Width="70" > 
                                    <ItemTemplate>
                                        
                                        <asp:LinkButton ID="btnGet" ForeColor="Green" data-toggle="tooltip" title="Select" CommandName="Select" OnClientClick="return confirm('Add This Payee?')" runat="server"><i class="fa fa-mouse-pointer"  ></i></asp:LinkButton>
                                    </ItemTemplate>
                                   </asp:TemplateField>
                                   <asp:BoundField DataField="DisburseCN" ItemStyle-Font-Size="Medium"   HeaderText="Voucher No." /> 
                                   <asp:BoundField DataField="Payee" ItemStyle-Font-Size="Medium" HeaderText="Payee" /> 
                                   <asp:BoundField DataField="TotalAmount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right" ItemStyle-Font-Size="Medium"   HeaderText="Net Amount" />
                                   <asp:BoundField DataField="DisburseDate" HeaderText="Voucher Date" ItemStyle-Width="150"  DataFormatString="{0: MMM dd, yyyy}" />
                                   <asp:BoundField DataField="Guid" HeaderText="Gu"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                <%--   <asp:BoundField DataField="ReleasePayee" ItemStyle-Width="50"  HeaderText="Available"   />--%>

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


     <%-- / Modal PopUps --%>


              </section>
              
 
           </section> 


                            </ContentTemplate> 
                        </asp:UpdatePanel>


     <script src="../plugins/moneyMask.js"></script>
     <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Modulz" runat="server" Visible="false"></asp:Label>
    <asp:HiddenField ID="HiddenField1" runat="server" />
 
      <script type="text/javascript">
          function PrintPanel() {
              var panel = document.getElementById("<%=PanelPrint.ClientID%>");
            var printWindow = window.open('', '', 'height=900,width=1000');
            printWindow.document.write('<html><head><title>Purchase_Request_Draft</title>');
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

