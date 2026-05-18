<%@ Page Title="Log Changes" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="LogChange.aspx.vb" Inherits="Admin_LogChange" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="../plugins/ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      <section class="content">

            
            <div class="row">
             
                <div class="col-md-12">
                     
                    <div class="box box-info">
                        <div class="box-header with-border"> 
                                <div class="pull-right ">
                      <asp:LinkButton ID="btnChanges" data-toggle="modal" data-target="#myModal" CssClass ="btn btn-primary btn-flat" runat="server"><i class="fa fa-plus"></i> Add Changes</asp:LinkButton>
                     </div>

                        <h4> <i class="fa fa-refresh"></i> CHANGE LOG </h4>
                            </div>

                          <div class="box-body pad table-responsive">
                             
                              <asp:Repeater ID="Repeater1" OnItemDataBound="Repeater1_ItemDataBound" runat="server">
                                  <ItemTemplate>


                                <div class="col-lg-6">
                                  <div class="panel panel-primary">
                                      <div class="panel-heading">
                                       <div class="pull-right">
                                           <asp:LinkButton ID="btnRemove" OnCommand="btnRemove_Command" OnClientClick="return confirm('Are you sure you want to remove this record?')"  CommandName="Remove" CommandArgument='<%#Eval("id") %>' CssClass="btn btn-danger btn-xs" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                       </div>
                                        <h3 class="panel-title"><%#Eval("Application") %> - <%#Eval("Version") %></h3>
                                      </div>
                                          <div class="panel-body">
                                                   <div class="pull-right">
                                                       <asp:Label ID="lblDateChanged" runat="server" Text=' <%#Eval("DateOfChange")  %>' />
                                                   </div>
                                              <br /> 
                                              <p> 
                                                  <%#Eval("Change") %>
                                              </p> 

                                          </div>
                                     </div>
                                    <br />
                              </div>



                                  </ItemTemplate>


                              </asp:Repeater>
                              


                          </div>
                        </div>
                    </div>
                </div>
          </section>





    <div id="myModal" class="modal fade" role="dialog">
              <div class="modal-dialog modal-lg"> 
          
                <div class="modal-content">
                  <div class="modal-header" style="background-color:#9b59b6">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color:white"><i class="fa fa-plus"></i> Add Changes</h4>
                  </div>
                  <div class="modal-body">
                      
                <table class="table table-bordered">
                    <tr>
                        <td>
                            <b>Name Version for Changes</b>
                             <asp:TextBox ID="txtVersion" CssClass="form-control" placeholder="Version eg: HR-Version1.2.3" runat="server" />   </td> 
                    </tr>
                    <tr>
                       <td> <b>Select a Module</b>
                            <asp:DropDownList ID="ddlApplications"  CssClass="form-control"  runat="server"></asp:DropDownList>   </td>
                    </tr>
                    <tr>
                        <td><b>Date Changed</b>
                            <asp:TextBox ID="txtDateChange" CssClass="form-control" placeholder="Date of Changes" runat="server" /> 
                              <asp:CalendarExtender ID="c1" PopupButtonID="txtDateChange"  PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="txtDateChange" Format="MM/dd/yyyy"></asp:CalendarExtender>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <b>Remarks list the changes or fixes from the system</b>
                                <CKEditor:CKEditorControl ID="txtChanges"   BasePath="/ckeditor/" runat="server" Width="100%" Height="350px" Toolbar="Basic"  ></CKEditor:CKEditorControl>
                       
                        
                        </td>
                    </tr>
                </table>
                
               
                  </div>
                  <div class="modal-footer">
                      <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" style="width:150px;" runat="server">Save</asp:LinkButton>
                  </div>
                </div>

              </div>
            </div>


    <div id="NotificationModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification</h4>
              </div>
              <div class="modal-body">
               <h3> <asp:Label ID="lblModalMessage" Font-Size="Large"  runat="server" Text="Label"></asp:Label></h3>  
              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-info" data-dismiss="modal">Close</button>
              </div>
            </div>

          </div>
        </div>




   <script type="text/javascript"> 
        function openModal() {
            $('#NotificationModal').modal('show');
        } 
    </script>




</asp:Content>

