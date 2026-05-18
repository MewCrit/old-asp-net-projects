<%@ Page Title="Purchase Request" Language="VB"  MasterPageFile="~/PropertyPurchase/MasterPage.master"     AutoEventWireup="false" CodeFile="PurchaseRequest.aspx.vb" EnableEventValidation="false" Inherits="PropertyPurchase_PurchaseRequest" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
      
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">
        <section class="content-header">
            <h1>Purchase Request </h1>

            <ol class="breadcrumb">
                <li><a href="PurchaseRequest.aspx"><i class="fa fa-opencart"></i>Purchase Request</a></li>

            </ol>
        </section>
        <%--<asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
            <ProgressTemplate>
                <div class="modal1">
                    <div class="center1">
                        <img src="../Images/Loadings.gif" />
                    </div>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>--%>

                <asp:Literal ID="Literal1" runat="server"></asp:Literal>

                <section class="content">

                    <asp:MultiView ID="MultiView1" runat="server">

                        <%-- PR View --%>

                        <asp:View ID="View1" runat="server"> 
                            <div class="row">
                                <div class="col-md-12">
                                    <div class="box">
                                        <div class="box-header with-border">
                                     


                                            <div class="pull-left">
                                                <table width="100%">
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-search" ></i></asp:LinkButton>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder="Search..." Width="300px" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            &nbsp    <asp:LinkButton ID="btnSort" CssClass="btn btn-sm btn-flat btn-primary" data-toggle="tooltip" title="Advance Search and Sorting" runat="server">   <i class="fa  fa-search-plus"></i></asp:LinkButton>

                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <br />
                                            <br />
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <asp:Timer ID="Timer1" Interval="50000" runat="server"></asp:Timer>
                                               
                                            <asp:GridView ID="GridView1" runat="server" BorderColor="#dadada"  OnRowDataBound="OnRowDataBound" AllowPaging="true" PageSize="50" Width="100%" DataKeyNames="guid" Font-Size="Small" CssClass="table table-hover table-bordered" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:BoundField DataField="PRNo" SortExpression="PRNo" HtmlEncode="false" ItemStyle-Font-Size="Large"  HeaderText="Purchase request No." />
                                                     <asp:BoundField DataField="ReferenceNo" SortExpression="ReferenceNo" HtmlEncode="false" HeaderText="Reference No" />
                                                     <asp:BoundField DataField="ResponsibilityCenter" SortExpression="ResponsibilityCenter" HtmlEncode="false" HeaderText="Responsibility Center" />
                                                     <asp:BoundField DataField="Total" SortExpression="Total" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Total" />
                                                     <asp:BoundField DataField="Status" SortExpression="Status" HtmlEncode="false" HeaderText="Status" />
                                                     <asp:BoundField DataField="CreatedDate" SortExpression="CreatedDate" HtmlEncode="false" HeaderText="Date" />
                                                
                                                </Columns>
                                                <EmptyDataTemplate>
                                                    <h4><i class="fa fa-close"></i>Sorry No Records found</h4>
                                                </EmptyDataTemplate>
                                                <PagerSettings Position="TopAndBottom" />
                                                <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                                <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                            </asp:GridView>
                                                     </ContentTemplate>
                                                <Triggers>
                                                    <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                                                </Triggers>
                                            </asp:UpdatePanel>


                                        </div>





                                    </div>
                                </div>
                            </div>

                   <asp:ModalPopupExtender ID="mp2" TargetControlID="btnSort" BackgroundCssClass="modalBackground" PopupControlID="Panel5" runat="server" CancelControlID="Button1" />
                  <asp:Panel ID="Panel5" CssClass="modalPopupz" Style="border: solid; border-color: #66a3ff; display: none; width: 50%" runat="server">

                                    <div style="background-color: #fff;">
                                        <div style="background-color: #fff;">
                                            <div class="header">
                                                <table class="activity">
                                                    <tr>
                                                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-search-plus"></i> Filter By</td>
                                                        <td style="text-align: right; width: 2.3%;">
                                                            <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                                            <br />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <br />
                                            <div class="col-lg-12">

                                                <table width="100%" class="table table-bordered" >
                                                    <tr>
 
                                                        <td> Sort by Year </td>
                                                          <td>
                                                    <asp:DropDownList ID="ddlyear" AutoPostBack="true" CssClass="form-control"   runat="server">
                                                    </asp:DropDownList>
                                                        </td>
                                                       
                                                        
                                                    </tr>
                                                    <tr> <td>Sort by Status</td>
                                                            <td>
                                                        <asp:DropDownList ID="ddlStatus" AutoPostBack="true" CssClass="form-control"  runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem>PENDING</asp:ListItem>
                                                        <asp:ListItem>RETURN</asp:ListItem>
                                                        <asp:ListItem>APPROVED</asp:ListItem>
                                                    </asp:DropDownList>
                                                        </td>
                                                      
                                                    </tr>
                                                    <tr> 
                                                        <td>Sort By Responsibility Center</td>
                                                      <td>
                                                         <asp:DropDownList ID="ddlRCenter" AutoPostBack="true" CssClass="form-control"  runat="server">
                                                        
                                                    </asp:DropDownList>
                                            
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

                        <%-- Approved --%>

                        <asp:View ID="View2" runat="server">

                        </asp:View>
                    </asp:MultiView>
                </section>

             

            <%--</ContentTemplate>
          
        </asp:UpdatePanel>--%>
    </section>

     
    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office1" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>

</asp:Content>

