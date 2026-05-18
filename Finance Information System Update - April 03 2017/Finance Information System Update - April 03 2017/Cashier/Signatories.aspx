<%@ Page Title="Signatory" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" Debug="true" CodeFile="Signatories.aspx.vb" Inherits="Cashier_Signatories" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     
    
        <section class="content">
            <section class="content-header">
                <h1>Signatories </h1>
                 
            </section>

            <asp:Literal ID="Literal1" runat="server"></asp:Literal>

        <section class="content">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">
                                <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Add Signatures for checks and printing.
         
                                </div>
                                <div class="pull-right">
                                    <asp:LinkButton ID="btnAdd" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-user-plus"></i> Add New Signatory</asp:LinkButton>
                                </div>

                                <asp:GridView ID="gvSignatories" DataKeyNames="guid" CssClass="table-bordered table table-stripped" Width="100%" OnRowDataBound="gvSignatories_RowDataBound"  AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="Name" HeaderText="Signatory" />
                                        <asp:BoundField DataField="Designation" HeaderText="Designation" />
                                        <asp:BoundField DataField="Direction" HeaderText="Signature" />

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnView" CssClass="btn btn-xs btn-primary  " CommandName="Select" CommandArgument='<%#Eval("guid") %>' data-toggle="tooltip" title="View Signatory" runat="server"><i class="fa fa-eye" ></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <HeaderStyle BackColor="#2980b9" ForeColor="White" />

                                </asp:GridView>
                                 
                            </div>
                        </div>
                    </div>
                </div>
            </section>


        </section>


        <%-- Modal --%>

        <asp:ModalPopupExtender ID="mp2" TargetControlID="btnAdd" BackgroundCssClass="modalBackground" CancelControlID="Button1" PopupControlID="PanelZZ" runat="server" />
        <asp:Panel ID="PanelZZ" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-user-plus"></i> Add New Signatory  </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
                <hr />
                <div class="form-group">
                    <table class="table table-bordered">
                        <tr>
                            <td>Name</td>
                            <td>
                                <asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>Designation</td>
                            <td>
                                <asp:TextBox ID="txtDesignation" CssClass="form-control" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr class="hidden">
                            <td>Office</td>
                            <td>
                                <asp:TextBox ID="txtModule" CssClass="form-control" runat="server" /></td>
                        </tr>
                        <tr>
                            <td>Direction</td>
                            <td>
                                <asp:DropDownList ID="ddlDirection" CssClass="form-control" runat="server">
                                    <asp:ListItem>Right</asp:ListItem>
                                    <asp:ListItem>Left</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                    <hr />
                    <div style="text-align: center">
                        <asp:LinkButton ID="btnSubmit" CssClass="btn btn-flat btn-primary" Width="150" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>

                    </div>
                </div>
            </div>


        </asp:Panel>

        <asp:ModalPopupExtender ID="mp3" TargetControlID="lblpanel" BackgroundCssClass="modalBackground" CancelControlID="Button2" PopupControlID="Panel1" runat="server" />
        <asp:Panel ID="Panel1" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-edit"></i> Edit Signatory  </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
                <hr />
                <div class="form-group">
                    <asp:Label ID="lblguids" runat="server" Text="" CssClass="hidden"></asp:Label>

                    <table class="table table-bx`ordered">
                        <tr>
                            <td>Name</td>
                            <td>
                                <asp:TextBox ID="txtName01" CssClass="form-control" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>Designation</td>
                            <td>
                                <asp:TextBox ID="txtDesignatin01" CssClass="form-control" runat="server"></asp:TextBox></td>
                        </tr>
                        <tr class="hidden">
                            <td>Office</td>
                            <td>
                                <asp:TextBox ID="txtOffice01" CssClass="form-control" runat="server" /></td>
                        </tr>
                        <tr>
                            <td>Direction</td>
                            <td>
                                <asp:DropDownList ID="ddlDirection01" CssClass="form-control" runat="server">
                                    <asp:ListItem>Right</asp:ListItem>
                                    <asp:ListItem>Left</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                         
                    </table>
                    <hr />
                    <div style="text-align: center">
                        <asp:LinkButton ID="btnEdit" CssClass="btn btn-flat btn-primary" Width="150" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>
                        <asp:LinkButton ID="btnDelete" CssClass="btn btn-flat btn-primary" OnClientClick="return confirm('Are you sure you want to delete this signatory.');" Width="150" runat="server"><i class="fa fa-trash" ></i> Delete</asp:LinkButton>

                    </div>
                </div>
            </div>


        </asp:Panel>

        <asp:Label ID="lblpanel" runat="server" Text=""></asp:Label>

        <%-- Labels --%>
        <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
        <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
</asp:Content>

