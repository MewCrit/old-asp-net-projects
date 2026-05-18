<%@ Page Title="Records" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Records.aspx.vb" Inherits="Dotx_Records" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<%--
     <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
    <ProgressTemplate>
        <div class="xx">
            <div class="cx">
                <img src="../img/loading.gif" alt="" />
              </div>
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
             
      <div class="box box-info"  style="height:100%">
              <div class="box-header with-border">
                 
                <h3 class="box-title"><i class="fa  fa-archive"></i> Records Management</h3>
              </div>

                     <div class="box-body"> 
                         <div class="pull-right">
                             <table>
                                 <tr>
                                    <td> <asp:LinkButton ID="btnDocumentType" CssClass="btn btn-info btn-flat" Width="150" runat="server"> <i class="fa fa-file-text-o"></i> DocumentType</asp:LinkButton></td>
                                    <td> <asp:LinkButton ID="btnCourier" CssClass="btn btn-info btn-flat" Width="150" runat="server"> <i class="fa  fa-truck"></i> Courier</asp:LinkButton></td>
                                  </tr>
                             </table> 
                         </div>

                         <br /><br />
                         <div class="col-md-12">

                         <asp:MultiView ID="MultiView1" runat="server">


                             <%-- Document Type --%>

                             <asp:View ID="View1" runat="server">
                                 
                                
                                 <br />
                                 <div class="pull-left ">
                                     <button id="btnOpen1" class="btn btn-primary btn-flat" data-toggle="modal" data-target="#AddDocument" type="button" ><i class="fa fa-plus"></i></button>
                                 </div>
                                 <asp:GridView ID="GVDocumentType" CssClass="table table-bordered table-striped" OnRowCommand="GVDocumentType_RowCommand" AutoGenerateColumns="false"  Width="100%" runat="server">
                                     <Columns>
                                         <asp:BoundField DataField="DocumentType" HeaderText="Document Type" ItemStyle-Font-Size="Medium"  SortExpression="DocumentType" />
                                         <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-Font-Size="Medium"  SortExpression="DocumentType" />
                                         <asp:TemplateField>
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('Are you sure you eant to remove this?')" data-toggle="tooltip" title="Remove" CommandName="Remove" CommandArgument='<%#Eval("id") %>'  runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField> 
                                     </Columns>
                                 </asp:GridView>



                                 <div id="AddDocument" class="modal fade" role="dialog">
                                    <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                            <div class="modal-header bg-primary ">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4 class="modal-title"><i class="fa fa-plus"></i> Add Document Type</h4>
                                            </div>
                                            <div class="modal-body">
                                                <table class="table">
                                                        <tr>
                                                            <td><b>Document Type</b> 
                                                                <asp:TextBox ID="txtDocumentType" CssClass="form-control" runat="server"></asp:TextBox></td>
                                                           
                                                        </tr>
                                                        <tr>
                                                              <td><b>Description</b>  
                                                                <asp:TextBox ID="txtDescription" CssClass="form-control" runat="server"></asp:TextBox></td>
                                                        </tr>
                                                    </table>

                                            </div>
                                            <div class="modal-footer">
                                              <asp:Button ID="btnSave" Width="150" CssClass="btn btn-primary btn-flat" runat="server" Text="Save" />
                                            </div>
                                        </div>

                                    </div>
                                </div>


                             </asp:View>



                             <%-- Courier --%>
                              
                             <asp:View ID="View2" runat="server">

                                      
                                
                                 <br />
                                 <div class="pull-left ">
                                     <button id="btnOpen2" data-toggle="modal" data-target="#AddCourier" type="button" class="btn btn-primary btn-flat"><i class="fa fa-plus"></i></button>
                                 </div>
                                 <asp:GridView ID="GVCourier" CssClass="table table-bordered table-striped" AutoGenerateColumns="false"  OnRowCommand="GVCourier_RowCommand" Width="100%" runat="server">
                                     <Columns>

                                         <asp:BoundField DataField="Courier" ItemStyle-Font-Size="Medium"  HeaderText="Courier" />
                                          <asp:BoundField DataField="CourierType" ItemStyle-Font-Size="Medium"  HeaderText="Courier Type" />

                                         <asp:TemplateField >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandName="Remove" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to remove this?')" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>


                                     </Columns>


                                 </asp:GridView>



                                 <div id="AddCourier" class="modal fade" role="dialog">
                                    <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                            <div class="modal-header bg-primary ">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4 class="modal-title"><i class="fa fa-plus"></i> Add Courier</h4>
                                            </div>
                                            <div class="modal-body">
                                         <table class="table">
                                            <tr>
                                                <td><b>Courier</b> 
                                                    <asp:TextBox ID="txtCourier" CssClass="form-control" runat="server"></asp:TextBox></td>
                                     
                                                <td> 
                                            </tr>
                                             <tr>
                                               <td><b>Courier Type</b>  
                                            <asp:DropDownList ID="ddlCourierType" CssClass="form-control" runat="server">
                                                <asp:ListItem></asp:ListItem> 
                                                    <asp:ListItem>Courier</asp:ListItem>
                                                    <asp:ListItem>Hand-carried</asp:ListItem>
                                                    <asp:ListItem>Mail</asp:ListItem>
                                                    <asp:ListItem>E-Mail</asp:ListItem>
                                                    <asp:ListItem>Air</asp:ListItem>
                                                    <asp:ListItem>Land</asp:ListItem>
                                                    <asp:ListItem>Sea</asp:ListItem>
                                                    <asp:ListItem>Other</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                     </tr>

                                </table>

                                            </div>
                                            <div class="modal-footer">
                                            <asp:Button ID="Button1" Width="150" CssClass="btn btn-primary btn-flat" runat="server" Text="Save" /></td>
                                            </div>
                                        </div>

                                    </div>
                                </div>

                             </asp:View>




                             <%-- Action Needed --%> 

                             <asp:View ID="View3" runat="server">




                             </asp:View>


                         </asp:MultiView>


                             
                        </div>



                     </div>


                  </div>
             

        <div id="myModal2" class="modal fade " role="dialog">
             <div class="modal-dialog  "> 
                  <div class="modal-content">
                       <div class="modal-header"  runat="server" id="nothead">
                               <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-bell-o"></i> System Notification</h4>
                         </div>
                          <div class="modal-body"> 
                               <asp:Label ID="lblMessages" Font-Size="Large"  runat="server" Text="Label"></asp:Label>
 
                                      </div>
                            <div class="modal-footer">
                                     
                           </div>
                      </div>
                   </div>
             </div>


    
     <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />
            
       <script type="text/javascript">
        function openModal() {
            $('#myModal2').modal('show');
        } 
        
    </script>
 <%--  </ContentTemplate>
    </asp:UpdatePanel>--%>

</asp:Content>

