<%@ Page Title="Obligation" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="Obligation.aspx.vb" Inherits="Administrator_Obligation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">
        <section class="content-header">
            <h1>Obligation
           
            </h1>

            <%-- Body  --%>
        </section>

        <section class="content">

            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">

                            <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> List of Obligations grouped by year.
                            </div>

                            <asp:GridView ID="GridView1" DataKeyNames="Column1" AutoGenerateColumns="false" CssClass="table table-bordered" runat="server">
                                <Columns>
                                    <asp:TemplateField HeaderText="Year">
                                        <ItemTemplate>
                                            <asp:Label ID="lblObligationYear" runat="server" ForeColor="Blue" Font-Size="Large" Text=' <%#Eval("Column1") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Description">
                                        <ItemTemplate>
                                            <p>List of all Obligations Obligated this Year.</p>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="No. of Obligation">
                                        <ItemTemplate>
                                            <div style="font-size: 20px">
                                                <span class="badge bg-red"><%#Eval("Column2") %></span>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="View">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnSelect" runat="server" CommandName="Select" CssClass="btn btn-success btn-xs"><i class="fa fa-search" ></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>

                            </asp:GridView>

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
</asp:Content>

