<%@ Page Title="Contacts" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Contact.aspx.vb" Inherits="Personnel_Contact" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
   <script src="../plugins/ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      
  
        <section class="content">
            
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info">
                        <div class="box-header with-border"> 
                        <h4> <i class="fa fa-mobile-phone"></i> CONTACT MANAGEMENT </h4>
                            </div>

                          <div class="box-body pad table-responsive">

                       
                          
                            <div class="pull-right ">
                                  <asp:LinkButton ID="btnSearch" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-search"></i> Search</asp:LinkButton>
  
                            </div>
                            <div class="input-group">
                                   <span class="input-group-addon"><i class="fa fa-search"></i></span>
                               <asp:Panel ID="Panel2" DefaultButton="Button1" runat="server">  
                                <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder=" Search Name" runat="server"></asp:TextBox> 
                                    <asp:Button ID="Button1" CssClass="hidden" runat="server" Text="Button" />
                                     </asp:Panel>
                                 </div> 
                               
                                
                            <br />
                             <div class="pull-right ">
                                    <table>
                                    <tr><td> </td>
                                        <td class="bg-blue  ">&nbsp;&nbsp; Filtering : &nbsp;&nbsp;</td> 
                                           <td>
                                                <asp:DropDownList ID="ddlOffice" CssClass="form-control" AutoPostBack="true"  runat="server"></asp:DropDownList> 
                                        </td>
                                          <td>
                                            <asp:DropDownList ID="ddlAppointment" CssClass="form-control" AutoPostBack="true"  runat="server"></asp:DropDownList>

                                        </td>
                                        
                                    </tr>
                                    
                                </table>
                                </div>
                            <div class="pull-left ">
                             <asp:LinkButton ID="btnMessaging" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-envelope-o"></i> Create Message</asp:LinkButton> 
                              </div>

                             <br />
                           <div style ="background-image:url(nav_03.gif);background-repeat:repeat-x;   height:30px;width:100%; margin:0;padding:0">
                                <table cellspacing="0" cellpadding = "0" rules="all" border="1" id="tblHeader" class="table table-bordered" style="font-family:Arial;font-size:10pt;width:100%;color:black; border-collapse:collapse;height:100%; ">
                                    <tr>
                                       <td style ="width:25px;text-align:center;"></td>
                                       <td style ="width:150px;text-align:center"><b>Name</b></td>
                                       <td style ="width:150px;text-align:center"><b>Mobile Contact</b></td>
                                       <td style ="width:150px;text-align:center"><b>Email Address</b></td>
                                       <td style ="width:100px;text-align:center"><b>Office</b></td>
                                       <td style ="width:100px;text-align:center"><b>Appointment</b></td>
                                    </tr>
                                </table>
                                </div>
                            <div style = "width:100%;  overflow:auto;">
                                <br />
                            <asp:GridView ID="GVEmployeeContact" class="table table-bordered"  OnRowDataBound="GVEmployeeContact_RowDataBound"  Width="100%" AutoGenerateColumns = "false" Font-Names = "Arial" ShowHeader = "false" Font-Size ="11pt"    runat="server">
                                <Columns>
                                     <asp:TemplateField ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkSelect" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:BoundField DataField="FullName" HeaderText="Name" ItemStyle-Width="300" ItemStyle-ForeColor="Blue" SortExpression="FullName" />
                                    <asp:BoundField DataField="Contact" HtmlEncode="false" ItemStyle-Width="289px" HeaderText="Mobile Contact" />
                                     <asp:TemplateField HeaderText="Email"  ItemStyle-Width="289px">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="lnkEmail" runat="server" Text='<%# Eval("Email") %>' NavigateUrl='<%# Eval("Email", "mailto:{0}") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                     <asp:BoundField DataField="Office" HtmlEncode="false" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="190px"  HeaderText="Office" />
                                    <asp:BoundField DataField="Appointment" HtmlEncode="false" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="190px"  HeaderText="Office" />

                                </Columns>

                            </asp:GridView>
                                </div>
                          
                        </div>


                           
                        </div>
                    </div>
                </div>

             
        </section>
     
     
<!-- Modal -->
           

            <div id="myModal" class="modal fade" role="dialog">
              <div class="modal-dialog">

          
                <div class="modal-content">
                  <div class="modal-header" style="background-color:#9b59b6">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color:white"><i class="fa fa-paper-plane"></i> Send Message - Bulk</h4>
                  </div>
                  <div class="modal-body">
                      
                      <p>Select a contact method Email or SMS.</p>
                    <br />
                   <div style="text-align:center ">
                 <table width="100%">
                       <tr>
                           <td>  <asp:LinkButton ID="btnMail" CssClass="btn btn-primary btn-lg" OnClientClick="if (!Page_ClientValidate()){ return false; } this.disabled = true; this.value = 'Sending...';"   UseSubmitBehavior="false" Width="200" runat="server"><i class="fa fa-envelope"></i> Email</asp:LinkButton></td>
                             <td>  <asp:LinkButton ID="btnPhone" CssClass="btn btn-success btn-lg" Width="200" runat="server"><i class="fa fa-mobile"></i> SMS</asp:LinkButton></td>
                             </tr>
                            <tr>
                                <td>Send through Email</td>
                                <td>Send through SMS text Messages</td>
                            </tr>
                   </table>
                   </div>
               
                  </div>
                  <div class="modal-footer">
                    
                  </div>
                </div>

              </div>
            </div>



            <div id="myModal1" class="modal fade" role="dialog">
              <div class="modal-dialog">

          
                <div class="modal-content">
                  <div class="modal-header" style="background-color:#9b59b6">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color:white "><i class="fa fa-paper-plane"></i> Send Message - For Selected Recipient</h4>
                  </div>
                  <div class="modal-body">

                      <asp:Label ID="lblMessage" runat="server" Font-Size="X-Large" ForeColor="Green"  Text=""></asp:Label>

                      <asp:Panel ID="Panel1" runat="server">
                      <p>Select a contact method Email or SMS.</p>
                    <br />
                   <div style="text-align:center ">
                 <table width="100%">
                       <tr>
                           <td>  <asp:LinkButton ID="btnEmail" CssClass="btn btn-primary btn-lg" OnClientClick="return confirm('You're about to send a bulk message')" Width="200" runat="server"><i class="fa fa-envelope"></i> Email</asp:LinkButton></td>
                             <td>  <asp:LinkButton ID="btnMobilePhone" CssClass="btn btn-success btn-lg" Width="200" runat="server"><i class="fa fa-mobile"></i> SMS</asp:LinkButton></td>
                             </tr>
                            <tr>
                                <td>Send through Email</td>
                                <td>Send through SMS text Messages</td>
                            </tr>
                   </table>
                   </div>
</asp:Panel>
               
                  </div>
                  <div class="modal-footer">
                    
                  </div>
                </div>

              </div>
            </div>





    <div id="myModal2" class="modal fade" role="dialog">
              <div class="modal-dialog modal-lg ">

          
                <div class="modal-content">
                  <div class="modal-header" style="background-color:#9b59b6">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color:white;"><i class="fa fa-paper-plane"></i> Create Message</h4>
                  </div>
                  <div class="modal-body">

                      <div class="pull-right">
                                <asp:LinkButton ID="btnMessage" CssClass="btn btn-info btn-flat" runat="server">Send Message</asp:LinkButton>
                                <asp:LinkButton ID="btnBulkMessage" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-email"></i> Send Bulk Message</asp:LinkButton>
                            </div>
                            <br /><br />
                            <asp:TextBox ID="txtSubject" CssClass="form-control " placeholder="Subject of Email" ForeColor="Blue" Font-Bold="true"  runat="server"></asp:TextBox>
                           <CKEditor:CKEditorControl ID="txtDescription"   BasePath="/ckeditor/" runat="server" Width="100%" Height="350px" Toolbar="Basic"  ></CKEditor:CKEditorControl>
                        
                            <br />
               
                  </div>
                  <div class="modal-footer">
                    
                  </div>
                </div>

              </div>
            </div>
   
<!--//  Modal -->

            

        <div id="myModal3" class="modal fade" role="dialog">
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


      <asp:HiddenField ID="AccessLevel" runat="server" />

     <script src="../plugins/moneyMask.js"></script>
        <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        function openModal1() {
            $('#myModal1').modal('show');
        }
        function openModal2() {
            $('#myModal2').modal('show');
        }
        function openModal3() {
            $('#myModal3').modal('show');
        }
        $(document).ready(function () {
            $('input').iCheck({
                checkboxClass: 'icheckbox_flat-blue', 
            });
        });
    </script>
 
</asp:Content>

