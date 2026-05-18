<%@ Page Title="" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="Signatory.aspx.vb" Inherits="Administrator_Signatory" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
        <section class="content">
            <section class="content-header">
                <h1>Signatories
                       </h1>

                <ol class="breadcrumb">
                    <li><a href="Signatory.aspx"><i class="fa fa-pencil"></i>Signatories</a></li>

                </ol>
            </section>

            <asp:Literal ID="Literal1" runat="server"></asp:Literal>

            <section class="content">
                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">
                                <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Monitor Signatures for checks and reporting   .
         
                                </div>
                                <div class="pull-right">
                                </div>

                                <asp:GridView ID="gvSignatories" DataKeyNames="guid" CssClass="table-bordered table table-stripped" Width="100%"    AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="Name" HeaderText="Signatory" />
                                        <asp:BoundField DataField="Designation" HeaderText="Designation" />
                                        <asp:BoundField DataField="Modules" HeaderText="Unit" />
                                        <asp:BoundField DataField="CreatedBy" HeaderText="Made by" />
                                        <asp:BoundField DataField="Active" HeaderText="Active" />
                                        <asp:BoundField DataField="Active" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Active" />
                                        <asp:BoundField DataField="Office" HeaderText="Office" />
                                        <asp:BoundField DataField="Direction" HeaderText="Signature" />

                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnView" CssClass="btn btn-xs btn-primary btn-flat" CommandName="Select" CommandArgument='<%#Eval("guid") %>' data-toggle="tooltip" title="View Signatory" runat="server"><i class="fa fa-eye" ></i></asp:LinkButton>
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

          

        <asp:ModalPopupExtender ID="mp3" TargetControlID="lblpanel" BackgroundCssClass="modalBackground" CancelControlID="Button2" PopupControlID="Panel1" runat="server" />
        <asp:Panel ID="Panel1" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-edit"></i>Edit Signatory  </td>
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
                        <tr>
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
                        <tr>
                            <td></td>
                            <td>
                                <asp:CheckBox ID="ckCheck" Text="Active?" runat="server" />
                            </td>

                        </tr>
                    </table>
                    <hr />
                    <div style="text-align: center">
                        <asp:LinkButton ID="btnEdit" CssClass="btn btn-flat btn-primary" Width="150" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>
                        <asp:LinkButton ID="btnDelete" CssClass="btn btn-flat btn-primary" Width="150" runat="server"><i class="fa fa-trash" ></i> Delete</asp:LinkButton>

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

