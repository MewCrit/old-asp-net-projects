<%@ Page Title="User Management" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" Debug="true"  AutoEventWireup="false" MaintainScrollPositionOnPostback="true"  CodeFile="EMBusers.aspx.vb" Inherits="Administrator_EMBusers" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
        <link href="../Styles/Pager.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">


        <section class="content-header">

            <h1>Ordinary User Management  </h1>

            <ol class="breadcrumb">
                <li><i class="fa fa-users"></i> Ordinary User Management</li>
            </ol>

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


        <asp:Literal ID="Literal1" runat="server"></asp:Literal> 
        <section class="content"> 
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">
                            <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> Regular FIS Users database and management.
         
                            </div>
                            <table>
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"   runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                    <td>
                                        <asp:TextBox ID="txtSearch" CssClass="form-control"  runat="server"></asp:TextBox></td><td><asp:DropDownList ID="ddlOfficez" AutoPostBack="true" CssClass="hidden" runat="server"></asp:DropDownList></td>
                               <td>  <asp:LinkButton ID="btnAdd" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-user-plus" ></i> Add New User</asp:LinkButton></td>
                                     </tr>
                            </table>

                          
                            <asp:GridView ID="GridView1" AutoGenerateColumns="false" AllowPaging="True" DataKeyNames="Guid" OnPageIndexChanging="GridView1_PageIndexChanging" PageSize="100" CssClass="table table-bordered" Width="100%" runat="server">
                                <Columns>
                                      <asp:TemplateField    ItemStyle-Width="40">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex +1 %>.
                                                    </ItemTemplate>
                                                         </asp:TemplateField> 
                                    <asp:BoundField DataField="Employeeid" HeaderText="ID" HtmlEncode="false" SortExpression="ID" />
                                    <asp:BoundField DataField="Name"  HeaderText="Name" HtmlEncode="false" SortExpression="Name" />
                                    <asp:BoundField DataField="Mobile" HeaderText="Mobile"  HtmlEncode="false" SortExpression="Mobile" />
                                    <asp:BoundField DataField="Email"  HeaderText="Email" HtmlEncode="false" SortExpression="Email" />
                                    <asp:BoundField DataField="Office"  HeaderText="Office" HtmlEncode="false" SortExpression="Office" />
                                     <asp:BoundField DataField="Previlege"  HeaderText="Previlege" HtmlEncode="false" SortExpression="Office" />

                                       <asp:TemplateField ItemStyle-Width="50" >
                                           <ItemTemplate>
                                               <asp:LinkButton ID="btnView" CssClass="btn btn-primary btn-xs" CommandName="Select"   runat="server"><i class="fa fa-search" ></i></asp:LinkButton>
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                </Columns>
                                         <PagerSettings Position="TopAndBottom" />
                                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                            </asp:GridView>

                        </div>
                    </div>
                </div>
            </div>
        </section>

    </section>


    <%-- Modals --%>

    <asp:ModalPopupExtender ID="mp3" TargetControlID="btnAdd" BackgroundCssClass="modalBackground" CancelControlID="Button2" PopupControlID="Panel1" runat="server" />
    <asp:Panel ID="Panel1" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
        <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
            <table class="activity">
                <tr>
                    <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-user-plus"></i> Add New User  </td>
                    <td style="text-align: right; width: 2.3%;">
                        <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                        <br />
                    </td>
                </tr>
            </table>
            <div class="modal-body">
                <div class="breadcrumb">
                    <i class="fa fa-question-circle"></i> Create new user for regular employees.
                </div>
                <table width="100%">
                    <tr>
                        <td>Employee ID </td>
                        <td>
                            <asp:TextBox ID="txtID" CssClass="form-control" TextMode="Number" placeholder="4 Digit Number only" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Name </td>
                        <td>
                            <asp:TextBox ID="txtName" CssClass="form-control" placeholder="Juan Dela Cruz" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Office</td>
                        <td>
                            <asp:DropDownList ID="ddlOffice" CssClass="form-control" runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                      <tr>
                        <td>Previlege</td>
                        <td>
                            <asp:DropDownList ID="ddlprevilege" CssClass="form-control" runat="server">
                                <asp:ListItem></asp:ListItem>
                                  <asp:ListItem>Regular User</asp:ListItem>
                                  <asp:ListItem>Executive</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                </table>
                <hr />
                <div style="text-align: center">
                    <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>

                </div>

            </div>
        </div>


    </asp:Panel>


     <asp:ModalPopupExtender ID="mp2" TargetControlID="lblpanel" BackgroundCssClass="modalBackground" CancelControlID="Button1" PopupControlID="Panel2" runat="server" />
    <asp:Panel ID="Panel2" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
        <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
            <table class="activity">
                <tr>
                    <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-search"></i> Display User  </td>
                    <td style="text-align: right; width: 2.3%;">
                        <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                        <br />
                    </td>
                </tr>
            </table>
            <div class="modal-body">
                <div class="breadcrumb">
                    <i class="fa fa-question-circle"></i> Display and edit users.
                </div>
                <asp:Label ID="lblid" runat="server" Text="" CssClass="hidden"></asp:Label>

                <table width="100%">
                    <tr>
                        <td>Employee ID </td>
                        <td>
                            <asp:TextBox ID="txtID1" CssClass="form-control" TextMode="Number" placeholder="4 Digit Number only" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Name </td>
                        <td>
                            <asp:TextBox ID="txtName1" CssClass="form-control" placeholder="Juan Dela Cruz" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>Office</td>
                        <td>
                            <asp:DropDownList ID="ddlOffice1" CssClass="form-control" runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                     <tr>
                        <td>Previlege</td>
                        <td>
                            <asp:DropDownList ID="ddlPrevilege1" CssClass="form-control" runat="server">
                                <asp:ListItem></asp:ListItem>
                                  <asp:ListItem>Regular User</asp:ListItem>
                                  <asp:ListItem>Executive</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                </table>
                <hr />
                <div style="text-align: center">
                     
                    <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>
                     <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat" Width="150" runat="server"><i class="fa fa-trash" ></i> Remove</asp:LinkButton>

                </div>

            </div>
        </div> 
    </asp:Panel>


    <asp:Label ID="lblpanel" runat="server" Text=""></asp:Label>


                </ContentTemplate> 
            </asp:UpdatePanel> 

</section> 
</asp:Content>

