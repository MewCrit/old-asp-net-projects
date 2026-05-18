<%@ Page Title="Check Books" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false"   CodeFile="ViewCheckBooks.aspx.vb" Inherits="Cashier_ViewCheckBooks" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content">
        <section class="content-header">
            <h1>View Check Book
                   </h1>

            <ol class="breadcrumb">
                <li><a href="CheckBooks.aspx"><i class="fa fa-book"></i>Check Books</a></li>
                <li class="active">View Check Books</li>
            </ol>
        </section>


        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">
                            <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> Listed below the registered checks for this check book. You're only allowed to Edit the Date or Delete the Check Book Details.
                                <label style="color: red">Note Deleting a Check book will affect all check registry.</label>
                            </div>

                            <div class="nav-tabs-custom">
                                <ul class="nav nav-tabs">
                                    <li class="active"><a href="#tab_2" data-toggle="tab"><i class="fa fa-edit"></i> Check Book </a></li>
                                    <li><a href="#tab_1" data-toggle="tab"><i class="fa fa-list-ul"></i> Check Registry </a></li>
                                </ul>
                                <div class="tab-content">


                                    <%-- Edit CheckBooks --%>

                                    <div class="tab-pane active" id="tab_2">
                                        <br />
                                        <div style="overflow: scroll; overflow-x: hidden; overflow-y: hidden; height: 100%">


                                            <div class="col-lg-9">
                                                <table class="table-bordered" width="100%">
                                                    <tr>
                                                        <td>
                                                            <div class="col-lg-12">
                                                                <b>Account</b>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlAccount" CssClass="form-control" runat="server"></asp:DropDownList>

                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div class="col-lg-12">
                                                                <b>Serial No Start</b>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtSerialStart" CssClass="form-control" placeholder="Numbers are only allowed" runat="server"></asp:TextBox>

                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="r2" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtSerialStart" ErrorMessage="*Serial Start"></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div class="col-lg-12">
                                                                <b>Serial No End</b>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtSerialEnd" CssClass="form-control" placeholder="Numbers are only allowed" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="r3" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtSerialEnd" ErrorMessage="*Serial End"></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div class="col-lg-12">
                                                                <b>Fund Value per Check</b>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtFund" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="f5" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtFund" ErrorMessage="*Fund"></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <div class="col-lg-12">
                                                                <b>Date Received</b>
                                                            </div>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtDateReceived" CssClass="form-control" runat="server"></asp:TextBox>
                                                            <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtDateReceived" PopupPosition="Right" runat="server" TargetControlID="txtDateReceived" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="r4" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtDateReceived" ErrorMessage="*Date Received"></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                </table>
                                                <br />
                                                <br />
                                                <br />
                                                <hr />
                                                <div style="text-align: right;">
                                                    <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="bank" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                                                    <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-flat" Width="150" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" runat="server"><i class="fa fa-close" ></i> Remove</asp:LinkButton>

                                                </div>
                                            </div>



                                        </div>
                                    </div>


                                    <%-- List of Check --%>

                                    <div class="tab-pane " id="tab_1">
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
                                                <div style="overflow: scroll; overflow-x: hidden; overflow-y: hidden; height: 100%">
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                                            <td colspan="10">
                                                                <asp:TextBox ID="txtSearch" CssClass="form-control" Width="300" placeholder="Search Serial" runat="server"></asp:TextBox></td>
                                                        </tr>
                                                    </table>

                                                    <asp:GridView ID="gvCheckStatus" Width="100%" AllowPaging="true" OnPageIndexChanging="gvCheckStatus_PageIndexChanging" OnRowDataBound="gvCheckStatus_RowDataBound" CssClass="table  table-bordered" PageSize="100" runat="server" DataKeyNames="ReleaseGUID" AutoGenerateColumns="False">
                                                        <Columns>
                                                            <asp:BoundField DataField="DisbursementScheduleGUID" ItemStyle-HorizontalAlign="center" ControlStyle-Font-Bold="true"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"   />
                                                            <asp:BoundField DataField="ReleaseGUID" ItemStyle-HorizontalAlign="center" ControlStyle-Font-Bold="true"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"   />
                                                            <asp:BoundField DataField="SerialNo" ItemStyle-HorizontalAlign="center" ControlStyle-Font-Bold="true"  ItemStyle-Width="150px" HeaderText="Serial No."  SortExpression="SerialNo" />
                                                            <asp:BoundField DataField="Status" ItemStyle-HorizontalAlign="center" ItemStyle-Width="150px" HeaderText="Status" SortExpression="Status" />
                                                            <asp:BoundField DataField="Payee" HeaderText="Payee" SortExpression="Payee" />
                                                            <asp:BoundField DataField="AmountNet" ItemStyle-Width="150px" DataFormatString="{0:N}" HtmlEncode="false" ItemStyle-HorizontalAlign="right" HeaderText="Amount" SortExpression="AmountNet" />
                                                            <asp:BoundField DataField="AmountDebited" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" ItemStyle-Width="150px" DataFormatString="{0:N}" HtmlEncode="false" ItemStyle-HorizontalAlign="right" HeaderText="Amount" SortExpression="AmountNet" />
                                                            <asp:TemplateField HeaderStyle-Width="80px" HeaderText="[Cancel/Revert]" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="center">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnCancelCheck" data-toggle="tooltip" title="Cancel Check" CommandName="Select" CssClass="btn btn-warning btn-xs"  runat="server"><i class="fa fa-refresh" ></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                        <EmptyDataTemplate>
                                                            <h4><i class="fa fa-close"></i>No Records Found</h4>
                                                        </EmptyDataTemplate>

                                                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                                        <PagerSettings Position="TopAndBottom" />
                                                        <HeaderStyle BackColor="#2980b9" ForeColor="White" HorizontalAlign="Center" />
                                                    </asp:GridView>

                                                </div>


                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                    </div>



                                </div>

                            </div>

                        </div>
                    </div>
                </div>

            </div>
        </section>


    </section>


    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>



</asp:Content>

