<%@ Page Title="" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="Users.aspx.vb" Inherits="Administrator_Users" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <section class="content">


        <section class="content-header" >

            <h1>
                User Management
            </h1>

            <ol class="breadcrumb">
                <li><i class="fa fa-users" ></i> User Management</li>
            </ol>

        </section>

         <asp:Literal ID="Literal1" runat="server"></asp:Literal>


        <section class="content">
             

                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">
                                <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> User management database.
         
                                </div>

                                <asp:LinkButton ID="btnAdd" runat="server" data-toggle="tooltip" title="Add new FIS user" CssClass="btn btn-primary btn-flat"><i class="fa fa-user-plus" ></i> Add New User</asp:LinkButton> 

                               <br /> <br />

                    <asp:DataList ID="DVMembers" runat="server" OnItemCommand="DVMembers_ItemCommand" OnItemDataBound="DVMembers_ItemDataBound"   RepeatDirection="Horizontal" CssClass="table table-bordered bs-glyphicons" RepeatColumns="2" Width="100%"    >
                            <FooterStyle />
                            <HeaderStyle    />
                            <ItemStyle  ForeColor="#000000" />
                            <ItemTemplate>
                            <div class="col-lg-5" >
                         <asp:ImageButton  ID="Image1"  CssClass="img-circle" CommandArgument='<%#Eval("guid") %>'  CommandName="GetValue"    Height="85" Width="95" runat="server" ImageUrl='<%#Eval("Avatar")%>'/>
                            </div>
                             <div class="col-lg-5">
                               <b><%# Eval("Name") %> </b>  <br />
                                   <%# Eval("Idno")%>  <br />
                                  <%# Eval("department")%>  <br />
                                  <%# Eval("Email")%>  <br />
                                 <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Locked")%> ' />
                              </div> 
                        </ItemTemplate>
                      
                    </asp:DataList>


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
                <hr />
                <div class="form-group">
                    <asp:Label ID="lblguids" runat="server" Text="" CssClass="hidden"></asp:Label>

                     <table class="table table-bordered">
                           <tr class="hidden">
                             <td style="font-size:15px ">Office</td><td><asp:DropdownList ID="ddlOffice" CssClass="form-control" runat="server" >
                                                                                      <asp:ListItem></asp:ListItem>
                                                                                      <asp:ListItem Value="R01">R01 - Region 01</asp:ListItem>
                                                                                      <asp:ListItem Value="R02">R02 - Region 02</asp:ListItem>
                                                                                      <asp:ListItem Value="R03">R03 - Region 03</asp:ListItem>
                                                                                      <asp:ListItem Value="R4A">R4A - Region 4A</asp:ListItem>
                                                                                      <asp:ListItem Value="R4B">R4B - Region 4B</asp:ListItem>
                                                                                      <asp:ListItem Value="R05">R05 - Region 05</asp:ListItem>
                                                                                      <asp:ListItem Value="R06">R06 - Region 06</asp:ListItem>
                                                                                      <asp:ListItem Value="R07">R07 - Region 07</asp:ListItem>
                                                                                      <asp:ListItem Value="R08">R08 - Region 08</asp:ListItem>
                                                                                      <asp:ListItem Value="R09">R09 - Region 09</asp:ListItem>
                                                                                      <asp:ListItem Value="R10">R10 - Region 10</asp:ListItem>
                                                                                      <asp:ListItem Value="R11">R11 - Region 11</asp:ListItem>
                                                                                      <asp:ListItem Value="R12">R12 - Region 12</asp:ListItem>
                                                                                      <asp:ListItem Value="R13">R13 - Region 13</asp:ListItem>
                                                                                      <asp:ListItem Value="NCR">NCR - Nation Capital Region</asp:ListItem>
                                                                                      <asp:ListItem Value="CAR">CAR - Cordillera Administrative Region</asp:ListItem>
                                                                                      <asp:ListItem Value="NIR">NIR - Negros Island Regions</asp:ListItem>
                                                                                      <asp:ListItem Value="CO">CO - EMB Central Office</asp:ListItem>
                                                                        </asp:DropdownList></td>
                         </tr>
                           <tr>
                             <td>Unit</td>
                             <td>
                                   <asp:DropDownList ID="ddlUnit" CssClass="form-control"  runat="server" >   

                                   </asp:DropDownList>
                             </td>
                         </tr>
                           <tr>
                             <td style="font-size:15px">Id No</td><td><asp:TextBox ID="txtID" runat="server" placeholder="Type your EMB ID no 4 digit number only" CssClass="form-control"  TextMode="Number" MaxLength="4"></asp:TextBox></td>
                         </tr>
                         <tr>
                             <td style="font-size:15px ">Name</td><td><asp:TextBox ID="txtName" CssClass="form-control" runat="server" placeholder="eg: John Doe"></asp:TextBox></td>
                        
                         </tr>
                       
                       
                          <tr>
                             <td style="font-size:15px">Mobile</td><td><asp:TextBox ID="txtMobile" runat="server" placeholder="Phone Number" CssClass="form-control"    ></asp:TextBox></td>
                         </tr>
                            <tr>
                             <td style="font-size:15px">Email</td><td><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Valid Email Address"></asp:TextBox></td> 
                         </tr>
                         <tr>
                             <td style="font-size:15px"> Module</td><td>
                                                  <asp:DropDownList ID="ddlDepartment" CssClass="form-control"  runat="server" >
                                                                           <asp:ListItem></asp:ListItem>
                                                                       <asp:ListItem Value="Budget">Budget</asp:ListItem>
                                                                      <asp:ListItem Value="Accounting">Accounting</asp:ListItem>
                                                                    <asp:ListItem Value="Cashier">Cashier</asp:ListItem>
                                                                 <asp:ListItem Value="Property">Property</asp:ListItem>
                                                                <asp:ListItem Value="Others">Others</asp:ListItem>
                                                                  </asp:DropDownList>
                                                                       </td>
                          </tr>
                         <tr>
                             <td>Privilege</td>
                             <td>
                                   <asp:DropDownList ID="ddlPrevilege" CssClass="form-control"  runat="server" > 
                                         <asp:ListItem >User</asp:ListItem>
                                         <asp:ListItem >Executive</asp:ListItem>
                                   </asp:DropDownList>
                             </td>
                         </tr>
                         
                      
                     </table>
                    <hr />
                    <div style="text-align: right">
                    <asp:LinkButton ID="btnAddMember" runat="server" CssClass="btn btn-flat btn-primary " Width="150" ><i class="fa fa-save" ></i> Save</asp:LinkButton>
                    </div>
                </div>
            </div>


        </asp:Panel>


    <%-- / Modals --%>


       <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>


</asp:Content>

