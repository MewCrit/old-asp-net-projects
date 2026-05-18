<%@ Page Title="Releasing" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" EnableEventValidation="false" CodeFile="Releases.aspx.vb"   Inherits="Cashier_Releases" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%-- Header --%>


    <section class="content">
        <section class="content-header">
            <h1>Releases </h1>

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

                <br />
                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">



                                <table>
                                    <tr>
                                        <td>
                                            <asp:LinkButton ID="btnSearch" class="btn btn-flat btn-primary" CausesValidation="false" runat="server"><i class="fa fa-search"></i> </asp:LinkButton>
                                            <span class="input-group-btn"></span>

                                        </td>
                                        <td>
                                            <asp:TextBox ID="Search" class="form-control" placeholder="Search Payee and Disbursement control number" runat="server" Width="350px"></asp:TextBox>
                                        </td>
                                         <td colspan="10">
                                              <div class="pull-right">
                                    <asp:LinkButton ID="btnAddNew" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-plus" ></i> New Release</asp:LinkButton>
                                </div>
                                        </td>
                                        <td>
                                          &nbsp;  <asp:LinkButton ID="btnSort"   CssClass="btn btn-primary btn-flat btn-sm" datatoggle="tooltip" title="Sorting" runat="server">  <i class="fa  fa-search-plus"></i></asp:LinkButton>

                                        </td>
                                        <td>
                                            <asp:LinkButton ID="btnStatus"    CssClass="btn btn-primary btn-flat btn-sm" datatoggle="tooltip" title="View Release Status" CausesValidation="false" runat="server"><i class="fa  fa-pie-chart" ></i></asp:LinkButton>

                                        </td>
                                       
                                    </tr>
                                </table>

                              
                            </div>

                            <div class="box-body">


                                <asp:GridView ID="GridView1" AllowPaging="true"    CssClass="table table-hover table-bordered" runat="server" Width="100%" CellPadding="4" OnPageIndexChanging="OnPageIndexChanging" DataKeyNames="Guid" Font-Size="Small" OnRowDataBound="OnRowDataBound" OnSelectedIndexChanged="OnSelectedIndexChanged" AutoGenerateColumns="False" ForeColor="Black" PageSize="100" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px">
                                    <Columns> 
                                         <asp:TemplateField HeaderText="Control No." ItemStyle-Width="350px"  ItemStyle-HorizontalAlign="Center" >
                                             <ItemTemplate> 
                                                 <asp:LinkButton ID="btnControl" CommandName="Select" Font-Size="Medium"  runat="server"><%#Eval("CheckNo")%></asp:LinkButton>
                                             </ItemTemplate>  
                                         </asp:TemplateField>
                                         <asp:BoundField DataField="FundSource" HeaderText="Source of Fund"    HtmlEncode="false"  />
                                        <asp:BoundField DataField="RelAmount" HeaderText="Net Amount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"   HtmlEncode="false"  />
                                         <asp:BoundField DataField="ModeofPayment" HeaderText="Payment Mode"   HtmlEncode="false"  />
                                        <asp:BoundField DataField="RelesDate" ItemStyle-Width="140"  HeaderText="Date of Release"   DataFormatString="{0: MMM dd, yyyy}"  HtmlEncode="false"  />
                                          
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h4>
                                            <i class="fa fa-close"></i> No Records Found 
                                        </h4>
                                    </EmptyDataTemplate>
                                    <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                    <PagerSettings Position="TopAndBottom" />
                                    <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                </asp:GridView>
                            </div>

                        </div>
                    </div>
                </div>

                <%-- Modals --%>

                <asp:ModalPopupExtender ID="mp1" TargetControlID="btnSort" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" PopupControlID="Panel5" runat="server" />
                <asp:Panel ID="Panel5" CssClass="modalPopupz" Width="50%" Style="display: none;" runat="server">

                    <div style="width: 100%; background-color: #fff;">
                      <div class="header">
                                <table class="activity">
                                    <tr>
                                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-search-plus"></i> Filter By  </td>
                                        <td style="text-align: right; width: 2.3%;">
                                            <asp:Button ID="btnCancel1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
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
                                                <b>Sort by Year </b>

                                                <asp:DropDownList ID="ddlyear" AutoPostBack="true" CssClass="form-control" Width="70%" runat="server">   </asp:DropDownList>
                                            </div>
                                        </td>
                          <%--              <td>
                                             <div class="form-group">
                                                <b>Payment Mode</b>

                                                <asp:DropDownList ID="ddlPayment" AutoPostBack="true"  CssClass="form-control" runat="server">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>ADA</asp:ListItem>
                                           <asp:ListItem>Check</asp:ListItem>

                                        </asp:DropDownList>                      

                                             </div>
                                        </td>--%>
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
                             

                            <div class="form-group">
                                <label class="control-sidebar-subheading">
                       
                                </label>
                                    
                             
                            </div>

                        </div>

                    </div>
                </asp:Panel>

                <asp:ModalPopupExtender ID="mp2" TargetControlID="btnStatus" BackgroundCssClass="modalBackground" CancelControlID="Button1" PopupControlID="PanelZZ" runat="server" />
                <asp:Panel ID="PanelZZ" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
                    <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                        <table class="activity">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-money"></i> Status of Release  </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                        <hr />
                        <div class="pull-left" >
                        <asp:DropDownList ID="ddlReleaseYear" CssClass="form-control" AutoPostBack="true"   runat="server"></asp:DropDownList>

                        </div>
                        <div class="form-group">
                            <asp:GridView ID="GVT" Width="99%" CssClass="table table-bordered" AutoGenerateColumns="false" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Mode of Payment">
                                        <ItemTemplate>
                                            <h4><%#Eval("ModeofPayment" )%></h4>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Released Amount">
                                        <ItemTemplate>
                                            <h4><%#Eval("ReleaseAmount", "{0:N}")%></h4>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            </asp:GridView>
                        </div>

                        <div>
                        </div>
                        <br />


                    </div>
                    <br />

                </asp:Panel>

                <%--/  Modals --%>
       </ContentTemplate>
        </asp:UpdatePanel> 

    </section>



    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>


    <%-- Scripts --%>
</asp:Content>

