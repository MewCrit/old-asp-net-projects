<%@ Page Title="Disbursement" Language="VB" MasterPageFile="~/Accounting/Site.master" AutoEventWireup="false" EnableEventValidation="false"  CodeFile="Disbursement.aspx.vb" Inherits="Accounting_Disbursement" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    
    <link href="../Styles/Pop.css" rel="stylesheet" />
    <link href="../Styles/Pager.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
    <%-- Header --%>
    <section class="content">
        <section class="content-header">
            <h1>Disbursements</h1>
            
        </section>
        
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
        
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




                <asp:MultiView ID="MultiView1" runat="server">



                    <%-- View Disbursement --%>

                    <asp:View ID="View1" runat="server">


                <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                                <div class="box-header with-border">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="btnSearch" class="btn btn-flat btn-primary" CausesValidation="false" runat="server"><i class="fa fa-primary"></i><i class="fa fa-search"></i></asp:LinkButton><span class="input-group-btn"> </span></td>

                                             <td>
                                                <asp:TextBox ID="Search" class="form-control" placeholder="Search an Obligation here..." runat="server" Width="350px"></asp:TextBox>
                                            </td>
                                            <td>
                                              &nbsp;  <asp:LinkButton ID="btnSort" data-toggle="tooltip" title="Advance Searching and Sorting"  CssClass="btn btn-sm btn-flat btn-primary" runat="server">   <i class="fa  fa-search-plus"></i></asp:LinkButton>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnStatus"  data-toggle="tooltip" title="Status Check" Visible="false"   CssClass="btn btn-sm btn-flat btn-primary" CausesValidation="false" runat="server"><i class="fa  fa-pie-chart" ></i></asp:LinkButton>

                                            </td>
                                            <td>
                                               &nbsp; <asp:LinkButton ID="btnAddNew" CssClass="btn btn-sm  btn-primary btn-flat"  runat="server"><i class="fa fa-plus" ></i> Add Disbursement</asp:LinkButton>
                                            </td>
                                        </tr>
                                    </table>

                                    <div class="hidden">
                                     <h4> Pending  <asp:Label ID="lblCountNone" CssClass="badge bg-red" Font-Size="Large"    runat="server" Text=""></asp:Label>
                                    </h4>
                                         </div>
                                </div>

                                <div class="box-body">
                                   
                                    <asp:GridView ID="GridView1" runat="server" BorderColor="#dadada" AllowPaging="true"  OnPageIndexChanging="OnPageIndexChanging" PageSize="50" Width="100%" DataKeyNames="guid" Font-Size="Small"   CssClass="table table-hover table-bordered"   AutoGenerateColumns="False">
                                        <Columns>
                                      <asp:TemplateField ItemStyle-Width="50">
                                             <ItemTemplate>
                                                 <%#Container.DataItemIndex + 1 %>.
                                             </ItemTemplate>
                                         </asp:TemplateField> 
                                      <asp:TemplateField HeaderText="Voucher No.">
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnDisburseCN" CommandName="Select" Font-Bold="true" Font-Size="Medium"   runat="server"><%#Eval("DisburseCN") %></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField> 
                                        <asp:BoundField DataField="DisAmount" HeaderText="Gross" DataFormatString="{0:N}" ItemStyle-Font-Size="Medium"  ItemStyle-HorizontalAlign="Right"  SortExpression="DisburseCN" />
                                        <asp:BoundField DataField="DisLessAmount" HeaderText="Deduction" ItemStyle-Font-Size="Medium"  DataFormatString="{0:N}"  ItemStyle-HorizontalAlign="Right" SortExpression="DisburseCN" />
                                        <asp:BoundField DataField="DisAmountTotal" HeaderText="Net Amount" ItemStyle-Font-Size="Medium"  DataFormatString="{0:N}"  ItemStyle-HorizontalAlign="Right" SortExpression="DisburseCN" />
                                        <asp:BoundField DataField="DisburseDate" HeaderText="Disburse Date" DataFormatString="{0: MMM dd, yyyy}" ItemStyle-Font-Size="Medium"  SortExpression="DisburseCN" />
                                       
                                            

                                        </Columns>
                                        <EmptyDataTemplate>
                                            <h4><i class="fa fa-close"></i>Sorry No Records found</h4>
                                        </EmptyDataTemplate>
                                        <PagerSettings Position="TopAndBottom" />
                                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                    </asp:GridView> 
                                </div>

                            </div>
                        </div>
                    </div>
                </section>


                <%-- Modals --%>


                <%-- Hovers --%>
                <asp:ModalPopupExtender ID="mp1" TargetControlID="btnStatus" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" PopupControlID="Panel4" runat="server" />
                <asp:Panel ID="Panel4" CssClass="modalPopupz" runat="server" Style="border: solid; width: 40%; display: none; border-color: #66a3ff;">
                    <div  >
                        <div style="background-color: #fff;">
                            <div class="header">
                                <table class="activity">
                                    <tr>
                                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-money"></i> Total disbursement   </td>
                                        <td style="text-align: right; width: 2.3%;">
                                            <asp:Button ID="btnCancel1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                            <br />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <br />
                            <div class="col-lg-12">
                                <div class="breadcrumb" >
                                    <i class="fa fa-question-circle" ></i>  All in all total of Disbursements from Gross and Deducted Amount.  

                                </div>
                            <asp:DropDownList ID="ddlDisbursedYear" CssClass="form-control" Width="20%"  AutoPostBack="true"  runat="server"></asp:DropDownList>
                            <%--<asp:GridView ID="GVT" Width="99%" CssClass="table table-bordered" OnRowDataBound="GVT_RowDataBound" AutoGenerateColumns="false" runat="server">
                                <Columns>
                                    <asp:BoundField DataField="da" HeaderText="Gross Amount (a)" ItemStyle-Font-Size="Medium" HtmlEncode="true"  ItemStyle-HorizontalAlign="Center"  DataFormatString="{0:N}" SortExpression="da" />
                                    <asp:BoundField DataField="dla" HeaderText="Tax- Amount (b)" ItemStyle-Font-Size="Medium" HtmlEncode="true" ItemStyle-HorizontalAlign="Center"  DataFormatString="{0:N}" SortExpression="da" />
                                   
                                    <asp:TemplateField HeaderText="Total (a-b)" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotalAmount" runat="server" Font-Size="Medium" Text="0.00"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>--%>
                            <hr />
                            <p>
                               
 
                            </p>

                            </div>
                        </div>
                    </div>


                </asp:Panel>

                <asp:ModalPopupExtender ID="mp2" TargetControlID="btnSort" BackgroundCssClass="modalBackground" PopupControlID="Panel5" runat="server" CancelControlID="Button1" />
                <asp:Panel ID="Panel5" CssClass="modalPopupz" Style="border: solid; border-color: #66a3ff; display: none; width: 40%" runat="server">

                    <div style="background-color: #fff;">
                        <div style="background-color: #fff;">
                            <div class="header">
                                <table class="activity">
                                    <tr>
                                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-search-plus"></i> Filter by </td>
                                        <td style="text-align: right; width: 2.3%;">
                                            <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                            <br />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <br />
                            <div class="col-lg-12">
                                 
                                <table width="100%">
                                    <tr>
                                        <td>
                                             <div class="form-group">
                                                     <b>Sort by Year</b>
                                                 <asp:DropDownList ID="ddlyear" AutoPostBack="true" CssClass="form-control"   runat="server">
                                                    
                                                </asp:DropDownList>
                                            </div>
                                        </td>
                                        <td>
                                            <div class="hidden">
                                                <b>Expense Class</b>

                                                <asp:DropDownList ID="ddlFilter" AutoPostBack="true" CssClass="form-control"   runat="server">
                                                    <asp:ListItem></asp:ListItem>
                                                    <asp:ListItem Value="MOOE">MOOE - Maintenance Other Operating Expenses</asp:ListItem>
                                                    <asp:ListItem Value="CO">CO - Capital Outlay</asp:ListItem>
                                                    <asp:ListItem Value="PS">PS - Personnel Services</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </td>
                                        
                                    </tr>
                                    <tr>
                                        <td><b>Get Date Range Only</b> 
                                            <asp:TextBox ID="txtDate1" CssClass="form-control" placeholder="First Date"  runat="server"></asp:TextBox>
                                            <asp:CalendarExtender ID="date1" PopupButtonID="txtDate1" runat="server" TargetControlID="txtDate1" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                        </td>
                                         <td><br />
                                            <asp:TextBox ID="txtDate2" CssClass="form-control" placeholder="Up To"  runat="server"></asp:TextBox>
                                               <asp:CalendarExtender ID="date2" PopupButtonID="txtDate2" runat="server" TargetControlID="txtDate2" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                        </td>
                                         <td><br />
                                             <asp:LinkButton ID="btnDateRange" CssClass="btn btn-primary btn-flat"  runat="server">Get Date Range</asp:LinkButton>
                                        </td>
                                    </tr>
                                </table>
                                  <br />
                            </div>

                            <div class="footer">
                            </div>

                        </div>

                    </div>


                </asp:Panel>


                    </asp:View>




                    <asp:View ID="View2" runat="server">

                             <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                                <div class="box-header with-border">
                                    <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Add disbursement page select an obligation control number. 
                                      </div>
                                      <div class="pull-right" >
                                        <asp:LinkButton ID="LinkButton1" CssClass="btn btn-primary btn-flat"    runat="server"><i class="fa  fa-angle-left"  ></i> Go back</asp:LinkButton>

                                        </div>
                                    <br />  <br />  
                                    <div class="col-lg-2" >

                                    </div>
                                    <div class="col-lg-8" > 
                                    <table class="table table-bordered" >
                                        <tr>
                                            <td>
                                              <h4>  Voucher Number</h4>
                                            </td>
                                             <td>
                                                 <asp:TextBox ID="txtVoucherNumber" CssClass="form-control"  runat="server"></asp:TextBox>
                                            </td>
                                        </tr>

                                         <tr>
                                            <td>
                                              <h4>  Date</h4>
                                            </td>
                                             <td>
                                                 <asp:TextBox ID="txtDate" CssClass="form-control"  runat="server"></asp:TextBox>
                                                     <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtDate" runat="server" TargetControlID="txtDate" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                             </td> 
                                        </tr>

                                        <tr>
                                            <td  ><h4>Particulars</h4></td>
                                            <td colspan="10">
                                                
                                                <asp:TextBox ID="txtRemarks" CssClass="form-control"  TextMode="MultiLine"  Height="70"  runat="server"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                         



                                        <div style="text-align:center " >
                                        <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150"  runat="server">Save</asp:LinkButton>

                                        </div>


                                      </div>
                                       <div class="col-lg-2" >

                                    </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                                 </section>

                    </asp:View>



                </asp:MultiView>






            </ContentTemplate>
        </asp:UpdatePanel>


    </section>
    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>

    <script src="../Scripts/Float.js"></script>
    <script src="../Scripts/jquery-1.4.1.min.js"></script>
    <script type="text/javascript">
        $(function () {
            $(".Validators").Float();
        });
    </script>





</asp:Content>

