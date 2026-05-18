<%@ Page Title="Budget Report" Language="VB" MasterPageFile="~/Budget/Site.master"  maintainScrollPositionOnPostback="true"  AutoEventWireup="false" CodeFile="BudgetReport.aspx.vb" Inherits="Budget_BudgetReport" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
        <link href="../Styles/Pop.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     
 <asp:Label ID="lbllevel" CssClass="hide" runat="server" Text="Label"></asp:Label>
 <asp:Label ID="lbluserguid" CssClass="hide" runat="server" Text=""></asp:Label>
     
       <%-- Contents --%>
    
        <div>
            <%-- Header --%>
            <section class="content">
                <section class="content-header">
                    <h1>   Budget Reporting  </h1>

                    <%-- Body  --%>
                </section>

                <section class="content">

                    <div class="row">
                        <div class="col-md-12">

                            <div class="box">
                                <div class="box-header with-border">
                                  
                                 <div class="breadcrumb">
                                  <i class="fa fa-question-circle"></i>  Report Panel Select any type of reports. Click the textboxes and determine the date range of your reports.
                                </div> 
                                   

                             <h3>Actual Reporting</h3>

                                <table width="100%" class="table table-bordered table-hover">
                                     <tr>
                                         <td>
                                             <asp:LinkButton ID="btnBUR" Font-Size="Large"  runat="server">BudgetUtilizationRate.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Get budget utilization rate
                                         </td>
                                         <td>
                                               
                                         </td>
                                     </tr>
                                    <tr class="danger">
                                         <td >
                                             <asp:LinkButton ID="btnFAR1" Font-Size="Large"  runat="server">FARNo1.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Generate FARNO. 1 Report
                                         </td>
                                     </tr>
                                     <tr class="danger">
                                         <td>
                                             <asp:LinkButton ID="btnFAR1A" Font-Size="Large"  runat="server">FARNo1A.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Generate FARNO. 1-A Report
                                         </td>
                                     </tr>
                                    <tr class="danger">
                                         <td>
                                             <asp:LinkButton ID="btnFAR1B" Font-Size="Large"  runat="server">FARNo1B.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Generate FARNO. 1-B Report
                                         </td>
                                     </tr>
                                    <tr class="danger">
                                         <td>
                                             <asp:LinkButton ID="btnFAR2" Font-Size="Large"  runat="server">FARNo2.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Generate FARNO. 2 Report
                                         </td>
                                     </tr>
                                     <tr class="danger">
                                         <td>
                                             <asp:LinkButton ID="btnFAR2A" Font-Size="Large"  runat="server">FARNo2A.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Generate FARNO. 2-A Report
                                         </td>
                                     </tr>
                                </table>
                                    <hr />
                                <h3>Basic Reporting</h3>
                                
                                 <table width="100%" class="table table-bordered table-hover"  >
                                     
                                    <tr>
                                      <td>
                                        <asp:LinkButton ID="lnk1" Font-Size="Large" runat="server">Obligation_report.xlsx</asp:LinkButton>
                                    </td>
                                         <td>
                                             Extract all obligation in the system
                                         </td>
                                    </tr>
                                     <tr>
                                         <td>
                                             <asp:LinkButton ID="lnk2" Font-Size="Large"  runat="server">Obligation_of_PS.xlsx</asp:LinkButton>
                                         </td> 
                                         <td>
                                             Extract all obligation with PS in the system
                                         </td>
                                     </tr>
                                     <tr>
                                         <td>
                                             <asp:LinkButton ID="lnk3" Font-Size="Large"   runat="server">Obligation_of_MOOE.xlsx</asp:LinkButton>
                                         </td>
                                    
                                         <td>
                                             Extract all obligation with MOOE in the system
                                         </td>
                                     </tr>
                                     <tr>
                                         <td>
                                             <asp:LinkButton ID="lnk4" Font-Size="Large"  runat="server">Obligation_of_CO.xlsx</asp:LinkButton>
                                         </td>
 
                                         <td>
                                             Extract all obligation with CO in the system
                                         </td>
                                     </tr> 
                                       <tr>
                                         <td>
                                             <asp:LinkButton ID="btnPerCodes" Font-Size="Large"  runat="server">GAA_Obligations.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Get Obligations Per General Appropriation Act and Object codes 
                                         </td>
                                     </tr>
                                   
                                    
                                       <tr>
                                         <td>
                                             <asp:LinkButton ID="btnResponibilityCenter" Font-Size="Large"  runat="server">ResponsibilityCenter.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Get Obligations Per Responsibility Center.
                                         </td>
                                     </tr>
                                       <tr>
                                         <td>
                                             <asp:LinkButton ID="btnYear" Font-Size="Large"  runat="server">AllocationYear.xlsx</asp:LinkButton>
                                         </td>
                                         
                                         <td>
                                            Get Obligations that will be allocated for a specific year.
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


    <%-- Modals --%>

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

                <asp:DropDownList ID="ddlYear"  CssClass="form-control"  runat="server"> </asp:DropDownList>
                <asp:DropDownList ID="ddlResponsibilityCenter"  CssClass="form-control"   runat="server"></asp:DropDownList>
                <asp:DropDownList ID="ddlSourceDocuments"    CssClass="form-control"  runat="server">
                  
                    <asp:ListItem>Expense</asp:ListItem>
                    <asp:ListItem>Contract</asp:ListItem>
                    <asp:ListItem>Memorandum of Agreement</asp:ListItem>
                    <asp:ListItem>Voucher</asp:ListItem>
                    <asp:ListItem>Payroll</asp:ListItem>
                    <asp:ListItem>Purchase Request</asp:ListItem>
                    <asp:ListItem>Others</asp:ListItem>
                </asp:DropDownList>
                 <hr />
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
                Select Signatory
                 <table width="100%"   >
                         <tr> 
                                <td> <asp:DropDownList ID="ddlSignatoryLeft" CssClass="form-control"  runat="server"></asp:DropDownList></td> 
                                <td> <asp:DropDownList ID="ddlSignatoryRight" CssClass="form-control"  runat="server"></asp:DropDownList></td> 
                           </tr> 
                    
                     </table>
                
                
                <hr />
                <div style="text-align:center ">
                <asp:LinkButton ID="btnGenerate" CssClass="btn btn-primary btn-lg btn-flat"  runat="server">Generate Report </asp:LinkButton>
                    <br />
                </div>
                </div>

            </asp:Panel> 

 
    
    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

</asp:Content>

