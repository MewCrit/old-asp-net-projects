<%@ Page Title="" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="OfficeRecord.aspx.vb" Inherits="Administrator_OfficeRecord" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    
    <section class="content">


        <section class="content-header" >

            <h1>
                Office Management
            </h1>

            <ol class="breadcrumb">
                <li><i class="fa fa-building" ></i> Office Management</li>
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
                                    <i class="fa fa-question-circle"></i> Office management database   .
         
                                </div>

                                <asp:LinkButton ID="btnAdd" runat="server"    CssClass="btn btn-primary btn-flat"><i class="fa fa-plus" ></i> Add New Office</asp:LinkButton> 

                               <br />  <br />
                                <asp:GridView ID="GVOffice" OnRowCommand="GVOffice_RowCommand" AutoGenerateColumns="false"  CssClass="table table-bordered" Width="100%"   runat="server">
                                    <Columns>
                                             <asp:BoundField DataField="Code" HeaderText="Code" />
                                             <asp:BoundField DataField="Description" HeaderText="Office Description" />
                                             <asp:TemplateField>
                                                 <ItemTemplate>
                                                     <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandName="Remove" OnClientClick="return confirm('Are you sure you want to delete this?')" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("ID") %>'  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                                 </ItemTemplate>
                                             </asp:TemplateField>
                                    </Columns >
                                    <HeaderStyle BackColor="#2980b9" ForeColor="White"  />

                                </asp:GridView>


                                </div>
                            </div>
                        </div>
                    </div>



        </section>


   
    <%-- Modals --%>


       <asp:ModalPopupExtender ID="mp3" TargetControlID="btnAdd" BackgroundCssClass="modalBackground" CancelControlID="Button2" PopupControlID="Panel1" runat="server" />
        <asp:Panel ID="Panel1" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-building"></i> Add New Office  </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
                <hr />
                <div class="form-group">
                    <asp:Label ID="lblguids" runat="server" Text="" CssClass="hidden"></asp:Label>

                     <table class="table table-bordered">
                         <tr>
                             <td style="font-size:15px ">Code</td><td><asp:TextBox ID="txtCode" CssClass="form-control" runat="server" placeholder="eg: MIS"></asp:TextBox></td>
                        
                         </tr>
                         <tr>
                             <td style="font-size:15px ">Description </td><td><asp:TextBox ID="txtDescription" CssClass="form-control" runat="server" placeholder="eg: Management Information System"></asp:TextBox></td>
                         </tr>
                         <tr>
                             <td style="font-size:15px">Select</td><td>
                                 <asp:DropDownList ID="ddlCentral" CssClass="form-control" runat="server">
                                   
                                      <asp:ListItem>Central Office</asp:ListItem>
                                      <asp:ListItem>Regional Office</asp:ListItem>
                                 </asp:DropDownList>
                                                              </td>
                         </tr>
                          
                       
                     </table>
                    <hr />
                    <div style="text-align: right">
                    <asp:LinkButton ID="btnAddMember" runat="server" CssClass="btn btn-flat btn-primary  " Width="150" ><i class="fa fa-save" ></i> Save</asp:LinkButton>
                    </div>
                </div>
            </div>


        </asp:Panel>

                  </ContentTemplate> 
            </asp:UpdatePanel> 

    </section>

               
    <%-- / Modals --%>


       <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>




</asp:Content>

