<%@ Page Title="Release List" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" CodeFile="ReleaseList.aspx.vb" Inherits="Cashier_ReleaseList" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
    <section class="content">
        <section class="content-header">
            <h1>List Releases of ADA and Checks </h1>

        </section>

       <%-- <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
            <ProgressTemplate>
                <div class="modal1">
                    <div class="center1">
                        <img src="../Images/Loadings.gif" />
                    </div>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>--%>
     <%--   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>--%>

                <br />
                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">

                                <div class="breadcrumb" >
                                    <i class="fa fa-question-circle" ></i> List of all releases.
                                </div>

                                <div class="pull-left" >
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>  
                                            <td> <asp:TextBox ID="txtSearch" CssClass="form-control"  runat="server"></asp:TextBox></td>
                                            <td>&nbsp; <asp:LinkButton ID="btnSort" CssClass="btn btn-primary btn-flat btn-sm" Visible="false"  runat="server"><i class="fa fa-search-plus" ></i></asp:LinkButton></td>
                                        </tr>
                                    </table>
                                </div>
                                
                                
                                <br />
                                <hr />
                                <asp:GridView ID="GridView1" CssClass="table table-bordered" Width="100%" DataKeyNames="Guid" AllowPaging="true" PageSize="100" OnPageIndexChanging="GridView1_PageIndexChanging"  AutoGenerateColumns="false"  runat="server">
                                    <Columns>
                                          <asp:TemplateField  >
                                            <ItemTemplate>
                                                  <%# Container.DataItemIndex  + 1%>.
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Release Control Number ">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnControlNumber" Font-Size="Medium" CommandName="Select"  runat="server"><%#Eval("CheckNo")%> </asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      <asp:BoundField DataField="Payee" SortExpression="Payee" HtmlEncode="false" HeaderText="Payee" />
                                      <asp:BoundField DataField="RelAmount" SortExpression="Release Amount" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Amount Released" />
                                      <asp:BoundField DataField="ModeofPayment" SortExpression="Mode of Payment" HtmlEncode="false" HeaderText="Mode of Payment" />
                                     <asp:BoundField DataField="RelesDate" SortExpression="Mode of Payment" HtmlEncode="false" DataFormatString="{0: MMM dd, yyyy}" HeaderText="Date of Issued" />
    
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h4><i class="fa fa-close" ></i> No Records Found.</h4>
                                    </EmptyDataTemplate>
                                     <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                    <PagerSettings Position="TopAndBottom" />
                                    <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div> 


                <%-- Sorting --%>

         <asp:ModalPopupExtender ID="mp1" TargetControlID="btnSort" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" PopupControlID="Panel5" runat="server" />
                <asp:Panel ID="Panel5" CssClass="modalPopupz" Width="50%" Style="display: none;" runat="server">

                    <div style="width: 100%; background-color: #fff;">
                      <div class="header">
                                <table class="activity">
                                    <tr>
                                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-search-plus"></i> Advance Searching and Sorting    </td>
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
                                    <i class="fa fa-question-circle" ></i> Select one of the following dropdowns and the table of Obligations will be filtered according to your selection.
                                </div>
                                 <table width="100%">
                                    <tr>
                                        <td>
                                            <div class="form-group">
                                                <b>Sort by Year </b>

                                                <asp:DropDownList ID="ddlyear" AutoPostBack="true" CssClass="form-control" Width="70%" runat="server">   </asp:DropDownList>
                                            </div>
                                        </td>
                                        <td>
                                             <div class="form-group">
                                                <b>Payment Mode</b>

                                            <asp:DropDownList ID="ddlPayment" AutoPostBack="true"  CssClass="form-control" runat="server">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>ADA</asp:ListItem>
                                           <asp:ListItem>Check</asp:ListItem>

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
                             

                            <div class="form-group">
                                <label class="control-sidebar-subheading">
                       
                                </label>
                                    
                             
                            </div>

                        </div>

                    </div>
                </asp:Panel>






<%--                </ContentTemplate>
            </asp:UpdatePanel>--%>
        </section>


    
    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>


</asp:Content>

