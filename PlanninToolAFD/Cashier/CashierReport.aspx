<%@ Page Title="Reporting" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" CodeFile="CashierReport.aspx.vb" Inherits="Cashier_CashierReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

 
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div >
        <%-- Header --%>
        <section class="content">
            <section class="content-header">
                <h1>Cashier Reporting
           
                </h1>

                <%-- Body  --%>
            </section>

            <section class="content">

                <div class="row">
                    <div class="col-lg-12">

                        <div class="box">
                            <div class="box-header with-border">
                                <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Report Panel Select any type of reports. Select an Account name and click the textboxes and determine the date range of your reports.
                                </div>
                           
 
                           
                             
                                <h3>Basic Reporting</h3>
                                 <table width="100%" class="table table-bordered table-hover"  >
                                    
                                     <tr>
                                         <td>
                                             <asp:LinkButton ID="lnk1" Font-Size="Large" runat="server">Extract_Release.xlsx</asp:LinkButton>
                                         </td>
                                     
                                         <td>
                                          Extract Release and Check Issuances.
                                         </td>
                                         
                                     </tr>
                                      <tr>
                                         <td>
                                             <asp:LinkButton ID="btnPrintChecks" Font-Size="Large" runat="server">PrintChecks.xlsx</asp:LinkButton>
                                         </td>
                                     
                                         <td>
                                         Get all released checks.
                                         </td>
                                         
                                     </tr>
                                        <tr>
                                         <td>
                                             <asp:LinkButton ID="btnPrintBankSpending" Font-Size="Large" runat="server">BankReports.xlsx</asp:LinkButton>
                                         </td>
                                     
                                         <td>
                                       Get all bank remaining amounts.
                                         </td>
                                         
                                     </tr>
                                      <tr>
                                         <td>
                                             <asp:LinkButton ID="btnAccounts" Font-Size="Large" runat="server">BankTransaction.xlsx</asp:LinkButton>
                                         </td>
                                     
                                         <td>
                                             Get the a bank transaction.
                                         </td>
                                         
                                     </tr>
                                 </table>  
                             </div>
                        </div>
                    </div>
                </div>


            </section>
        </section>
    </div>

 <asp:Label ID="lblpanel" runat="server"  ></asp:Label>

       <asp:ModalPopupExtender ID="mpReportModal" TargetControlID="lblpanel" BackgroundCssClass="modalBackground" CancelControlID="btnCancel2" PopupControlID="Panel5" runat="server" />
        <asp:Panel ID="Panel5" Style="border: solid; display: none; width: 50%; border-color: #66a3ff;" CssClass="modalPopupz" runat="server">
            <div style="padding: 0px;">
                <div class="header">
                    <table class="activity" width="100%">
                        <tr>
                            <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-file-excel-o"></i>  <asp:Label ID="lbltitle" runat="server" Text=""></asp:Label></td> 
                                 <td style="text-align: right; width: 2.3%;">
                                <asp:Button ID="btnCancel2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                <br />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <br />
            <div class="col-lg-12">
                Select Account Name
                 <asp:DropDownList ID="ddlAccountName" CssClass="form-control"  runat="server"> 
                </asp:DropDownList>
                <br />
                  <asp:DropDownList ID="ddlModeofPayment" CssClass="form-control"  runat="server"> 
                     <asp:ListItem>ADA</asp:ListItem>
                     <asp:ListItem>MDS Check</asp:ListItem>
                     <asp:ListItem>Commercial Check</asp:ListItem>
                </asp:DropDownList>
                <br />
                Select Date Range for your Report

               
                <table width="100%">
                         <tr> 
                           <td>
                               <asp:TextBox ID="txtd1" CssClass="form-control" placeholder="First Date" runat="server"></asp:TextBox>
                               <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="txtd1" runat="server" TargetControlID="txtd1" ></asp:CalendarExtender>
                            </td>
                             <td>
                                 <asp:TextBox ID="txtd2"  CssClass="form-control" placeholder="Up to" runat="server"></asp:TextBox>
                                 <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="txtd2" runat="server" TargetControlID="txtd2"></asp:CalendarExtender>
                             </td> 
                         </tr>
                </table>
                <hr />
<%--                Select Signatory--%>
                 <table width="100%" class="hidden">
                         <tr> 
                                <td> <asp:DropDownList ID="ddlSignatoryLeft" CssClass="form-control"  runat="server"></asp:DropDownList></td> 
                                <td> <asp:DropDownList ID="ddlSignatoryRight" CssClass="form-control"  runat="server"></asp:DropDownList></td> 
                           </tr> 
                    
                     </table>
                
                
                <hr />
                <asp:LinkButton ID="btnGenerate" CssClass="btn btn-primary btn-lg btn-flat"  runat="server">Generate Report </asp:LinkButton>
                </div>

            </asp:Panel> 

 
    



    
    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
</asp:Content>

