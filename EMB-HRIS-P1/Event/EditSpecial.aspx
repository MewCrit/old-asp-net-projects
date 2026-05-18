<%@ Page Title="" Language="VB" MasterPageFile="~/Event/site.master" AutoEventWireup="false" CodeFile="EditSpecial.aspx.vb" Inherits="Event_EditSpecial" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
          <script src="../plugins/ckeditor/ckeditor.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script type="text/javascript">  
        $("document").ready(function () {
            $("#divi > h4").css("background-color", "#34495e");
            $("#divi > h4").css("padding", "10px");
            $("#divi > h4").css("color", "white"); 
            $("#Register > *").css("color", "black");
            $("#Register > *").css("background-color", "white"); 
         }); 
    </script>
    
   <section class="content">
        <div class="row">
          <div class="col-md-12">
             
            <div class="box box-info">
              <div class="box-header with-border"> 
                        <div class="pull-right"> 
                            <asp:Label ID="lblPost" runat="server" Text="Label"></asp:Label>    &nbsp;&nbsp;      <asp:LinkButton ID="btnPublic" CssClass="btn btn-success btn-flat" Width="150" runat="server">Publish</asp:LinkButton>
                        </div>
                         <h4> <asp:Image ID="SE1" class="img-circle  img-bordered  user-image"  Height="60"  Width="70"  ImageUrl="~/img/Se1.png" runat="server" />
                            &nbsp;Special Event -  <asp:Label ID="lblEventNames" Font-Italic="true" ForeColor="Blue"  runat="server" Text="Label"></asp:Label></h4>
             </div> 

                <div class="box-body">  

                     <div class="pull-right ">
                            <asp:LinkButton ID="btnEvent" CssClass="btn btn-info btn-flat" Width="120" runat="server"><i class="fa fa-bell-o  "></i> Event</asp:LinkButton>
                            <asp:LinkButton ID="btnAttachments" CssClass="btn btn-info btn-flat" Width="120" runat="server"><i class="fa fa-upload "></i> Attachments</asp:LinkButton>
                            <asp:LinkButton ID="btnRegistration" CssClass="btn btn-info btn-flat"  Width="120" runat="server"><i class="fa fa-pencil "></i> Registrations</asp:LinkButton>
                     </div>

                    <div class="pull-left ">
                            <asp:Label ID="lblEventCode" runat="server" Font-Size="Medium" Font-Bold="true" Text="Label"></asp:Label><br />
                            <asp:Label ID="lblEventCategory" runat="server"   Text="Label"></asp:Label> <br />
                            <asp:Label ID="lblOffice" runat="server"   Text="Label"></asp:Label>  <br />
                            <asp:Label ID="lblCreatedBy" runat="server"   Text="Label"></asp:Label>  <br />
                            <asp:Label ID="lblCreatedDate" runat="server"   Text="Label"></asp:Label>  <br />
                    </div>

                   <hr />
                    <div class="col-lg-12 ">
                     <br /> 
                        <asp:MultiView ID="MultiView1" runat="server">



                <%-- -------------------------------------- EVENT -------------------------------------- --%>

                    <asp:View ID="View1" runat="server">
                            
                  <div id="divi" class="box-body pad table-responsive">
                                 
                                <p>Review your Event you're allowed to edit and Publish the Event.</p>

                                 
                       
                                <h4 id="" ><i class="fa fa-magic"></i> EVENT</h4>
                                <table class="table table-bordered ">
                                    <tr>
                                        <td colspan="12">
                                            <b>Name of Event</b>
                                            <asp:TextBox ID="EventName" CssClass="form-control " placeholder="Name of Event eg: Fun Run or Christmas Party" runat="server"></asp:TextBox>
                                            </td>
                                       
                                    </tr>
                                    <tr>
                                       <td  colspan="4">
                                            <b>Starting Date</b>
                                            <asp:TextBox ID="StartDate" CssClass="form-control" placeholder="MMM dd, yyyy"  runat="server"></asp:TextBox>
                                              <asp:CalendarExtender ID="c1" PopupButtonID="StartDate" PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="StartDate" Format="MMM dd, yyyy">
                                               </asp:CalendarExtender>
                                        </td>
                                          <td  colspan="4">
                                            <b>Ending Date</b>
                                            <asp:TextBox ID="EndDate" CssClass="form-control"  placeholder="MMM dd, yyyy"   runat="server"></asp:TextBox>
                                              <asp:CalendarExtender ID="c2" PopupButtonID="EndDate"  PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="EndDate" Format="MMM dd, yyyy">
                                               </asp:CalendarExtender>
                                        </td>
                                        <td colspan="4">
                                            <b>Duration</b>
                                            <asp:TextBox ID="Duration" CssClass="form-control" placeholder="Duration in Hours" TextMode="Number"  runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="4">

                                             <script type="text/javascript" >
                                                $(function () { 
                                                     var selectedValue = $("#<%=ddlOffice.ClientID%> option:selected").text();
                                                     $('#<%=HostOffice.ClientID%>').val(selectedValue); 
                                                });
                                                   $(document).ready(function(){
                                                       $('#<%=ddlOffice.ClientID%>').change(function () {
                                                        var selectedText = $(this).find("option:selected").text();
                                                        $('#<%=HostOffice.ClientID%>').val(selectedText); 
                                                    }); 
                                                }) 
                                                </script> 

                                            <b>Select Office</b>
                                            <asp:DropDownList ID="ddlOffice" CssClass="form-control " runat="server"></asp:DropDownList>
                                        </td>
                                         <td colspan="4">
                                            <b>Host Sector</b>
                                             <asp:TextBox ID="HostOffice" CssClass="form-control " placeholder="You can add other agencies" runat="server"></asp:TextBox>
                                        </td>
                                        <td colspan="4">
                                            <b>Person to Host (optional)</b>
                                             <asp:TextBox ID="Host" CssClass="form-control " placeholder="Eg: Resource Speakers" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                                <h4><i class="fa fa-building-o "></i> VENUE</h4> 
                                <table class="table table-bordered ">
                                    <tr>
                                        <td colspan="10">
                                            <b>Name of Venue</b>
                                            <asp:TextBox ID="Venue" CssClass="form-control " placeholder="Eg: Hotels, Departments, etc.." runat="server"></asp:TextBox>

                                        </td>
                                       <td colspan="2">
                                           <br />
                                           <asp:LinkButton ID="btnVenue" CssClass="btn btn-info" OnClientClick="return false;" data-toggle="modal" data-target="#VenueModal"  runat="server"><i class="fa fa-building-o "></i> Search for a Venue</asp:LinkButton>
                                       </td>
                                    </tr>
                                             <tr>
                                       <td  colspan="6">
                                            <b>Address</b>
                                            <asp:TextBox ID="Address" CssClass="form-control" placeholder="Address"  runat="server"></asp:TextBox>
                                           
                                        </td>
                                          <td  colspan="3">
                                            <b>Latitude</b>
                                            <asp:TextBox ID="Latitude" CssClass="form-control"     runat="server"></asp:TextBox>
                                             
                                        </td>
                                          <td  colspan="3">
                                            <b>Longitude</b>
                                            <asp:TextBox ID="Longitude" CssClass="form-control"     runat="server"></asp:TextBox>
                                             
                                        </td>
                                    </tr>                            
                                </table>
                                  <br />
                                 <h4><i class="fa  fa-pencil"></i> REMARKS</h4> 

                                 <CKEditor:CKEditorControl ID="Remarks"   BasePath="/ckeditor/" runat="server" Width="100%" Height="100%" Toolbar="Basic"  ></CKEditor:CKEditorControl>
                       
                                    <br />
                                    <table id="tb1">
                                            <tr>
                                                <td > <h4>Open for Registration?   </h4> </td><asp:HiddenField ID="RegConfirm"  runat="server"  />
                                                <asp:HiddenField ID="hfRegistration"  runat="server"  />
                                                <td>&nbsp;&nbsp;<button id="show" onclick="return false;"  class="btn btn-info">Yes</button></td>
                                            </tr>
                                        </table> 

                                            <script type="text/javascript" >

                                                $("document").ready(function () {
                                                        
                                                   if( $('#<%=hfRegistration.ClientID%>').val() == "True")
                                                   { 
                                                        $("#Register").show();
                                                   }
                                                    else if ($('#<%=hfRegistration.ClientID%>').val() == "False")
                                                    {
                                                          
                                                        $("#Register").hide();
                                                   } 

                                                }) 
                                                $(function () {  
                                                  });
                                                    $(document).ready(function(){
                                                    $("#hide").click(function(){
                                                        $("#Register").hide();
                                                        $('#<%=RegConfirm.ClientID%>').val("Close");    
                                                  });
                                                    $("#show").click(function(){
                                                        $("#Register").show();
                                                        $('#<%=RegConfirm.ClientID%>').val("Open");   
                                                  });
                                                });
                                                </script> 
                                      
                                        <div id="Register" class="col-lg-12 ">
                                              
                                             <div class="pull-right ">
                                                 <button id="hide" onclick="return false;" data-toggle="tooltip" title="Close"  class="btn btn-xs btn-info"><i class="fa fa-close "></i></button>
                                            </div>

                                            <p>Manage Registration Format</p>
                                            
                                        
                                            <table id="tb2" width="100%">
                                                <tr>
                                                    <td colspan="4"> <b>Starting Date</b> <asp:TextBox ID="RegStart" CssClass="form-control " placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                                                                          <asp:CalendarExtender ID="c3" PopupButtonID="RegStart" PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="RegStart" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                    </td>
                                                    <td colspan="4"> <b>Ending Date</b>   <asp:TextBox ID="RegEnd" CssClass="form-control " placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                                                                          <asp:CalendarExtender ID="c4" PopupButtonID="RegEnd" PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="RegEnd" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                    </td>
                                                      <td colspan="4"> <b>Maximum of Participants</b>   <asp:TextBox ID="MaxParticipants" CssClass="form-control " TextMode="Number" runat="server"></asp:TextBox>
                                                          </td>
                                                   
                                                </tr>
                                                <tr>
                                                     <td colspan="12">
                                                         <b>Remarks</b>
                                                        <asp:TextBox ID="RegRemark" CssClass="form-control" TextMode="MultiLine" Height="120" runat="server"></asp:TextBox>
                                                   <br />
                                                         <p>
                                                             If you want to close the Registration just click close the button and click Save button to remove Registrations.
                                                         </p>
                                                           <br />
                                                          </td>
                                                </tr>
                                            </table>
                                            
                                        
                                        </div>
                                        
                                       
                                        <hr />
                                       
                                
                                        <div class="col-lg-12 ">

                                 
                                        <h4>
                                            Upload a Bannner (optional) an image just for display. Requires image files: <label style="color:red">.jpg and .png</label>
                                        </h4>
                                        <br />
                                       <table>
                                           <tr>
                                               <td><asp:FileUpload ID="FileUpload1"  runat="server" /></td>
                                               <td> <asp:LinkButton ID="btnUpload" CssClass="btn btn-info btn-sm" runat="server"><i class="fa fa-upload "></i></asp:LinkButton></td>
                                           </tr>
                                       </table>
                                        <br />

                                        <asp:Image ID="Image1" Width="70%" Height="350" runat="server" />
                                        <br />
                                        <br />
                                        <hr />
                                        <div style="text-align:center ">
                                            <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-lg" Width="150" OnClientClick="return confirm('Are you sure you want to save this Event?')" runat="server"> Save </asp:LinkButton>
                                            <asp:LinkButton ID="btnBack" CssClass="btn btn-danger btn-lg" Width="150" runat="server"> Cancel </asp:LinkButton>
 
                                        </div>

                                    </div>  

                                </div>


                    </asp:View>

               <%-- -------------------------------------- // EVENT -------------------------------------- --%>
         
                        



               <%-- -------------------------------------- Attachment -------------------------------------- --%>
                
                     <asp:View ID="View2" runat="server">
                        
                          <div   class="box-body pad table-responsive">
             
                         <p>Upload any attachments to this event if available.  File Requirement is PDF under 1mb.</p>
                                  
                                 <div class="pull-left">
                                     <table>
                                         <tr>
                                             <td> <asp:FileUpload ID="FuAttachments" CssClass="form-control " runat="server" /></td>
                                             <td> <asp:LinkButton ID="btnUpload1" data-toggle="tooltip" title="Upload File"  CssClass="btn btn-flat btn-info btn-sm" runat="server"><i class="fa fa-upload "></i></asp:LinkButton></td>
                                              
                                         </tr>
                                     </table>    
                                 </div>
                              <br />
                              <asp:GridView ID="GVAttachment" CssClass="table table-bordered table-hover table-striped" OnRowCommand="GVAttachment_RowCommand" OnRowDataBound="GVAttachment_RowDataBound" AutoGenerateColumns="false"  runat="server">
                                  <Columns>
                                      <asp:TemplateField HeaderText="Attachments" >
                                          <ItemTemplate>
                                              <asp:HyperLink ID="hlFile" runat="server" NavigateUrl='<%#Eval("FilePath") %>' Target="_blank" ><%#Eval("FileName") %></asp:HyperLink>
                                          </ItemTemplate>
                                      </asp:TemplateField>
                                      <asp:BoundField DataField="FileSize" HeaderText="File Size" SortExpression="FileSize" />
                                    <asp:BoundField DataField="FileType" HeaderText="File Type" SortExpression="FileType" />
                                      <asp:BoundField DataField="DateUploaded" HeaderText="Date Uploaded" DataFormatString="{0: MMMM dd, yyyy - hh:mm tt}" SortExpression="DateUploaded" />
                                 <asp:BoundField DataField="UploadedBy" HeaderText="Uploaded By" SortExpression="UploadedBy" />
                                  <asp:TemplateField HeaderText="Delete" >
                                          <ItemTemplate>
                                              <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' CommandName="Remove" OnClientClick="return confirm('Are you sure you want to Remove this file?')" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                          </ItemTemplate>
                                      </asp:TemplateField>
                                  
                                  </Columns>
                                  <EmptyDataTemplate>
                                      <h4><i class="fa fa-close"></i> No Attachments Available.</h4>
                                  </EmptyDataTemplate>
                              </asp:GridView>

                              </div> 

                        </asp:View>

              <%-- -------------------------------------- // Attachment -------------------------------------- --%>
       


 






               <%-- -------------------------------------- Registration -------------------------------------- --%>
           
                   <asp:View ID="View4" runat="server">
                       <div class="pull-left ">
                           <asp:LinkButton  ID="btnEmail" runat="server" CssClass="btn btn-primary btn-flat"><i class="fa fa-envelope-o "></i> Send Email</asp:LinkButton>
                       </div>
                       <br />  <br />
                        
                       <asp:Panel ID="pnlRegistration" runat="server">
                             
                            <p>List of people that are registered for this event.</p>
                             <br />



                       </asp:Panel>
                

                   </asp:View>

                             

               <%-- -------------------------------------- // Registration -------------------------------------- --%>
           




               </asp:MultiView>
                    
                    </div>

               </div>


           </div>
         </div>
       </div>
     </section>


         <div id="VenueModal" class="modal fade " role="dialog">
                 <div class="modal-dialog  modal-lg">
                    <div class="modal-content">
                           <div class="modal-header" style="background-color:#3498db">
                               <button type="button" class="close" data-dismiss="modal">&times;</button>
                               <h4 class="modal-title" style="color:white "><i class="fa fa-building"></i> List of Venues</h4>
                            </div>
                            <div class="modal-body">
                               

                                  
                              </div>
                             <div class="modal-footer">
                                     
                             </div>
                            </div>

                             </div>
                     </div>


                 <div id="SystemNotification" class="modal fade " role="dialog">
                              <div class="modal-dialog  ">

          
                                <div class="modal-content">
                                  <div class="modal-header">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title"><i class="fa fa-bell-o"></i> System Notification</h4>
                                  </div>
                                  <div class="modal-body">
                               
                                   
                                    <asp:Label ID="lblMessages" Font-Size="Large"  runat="server" Text="Label"></asp:Label>

                                  
                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div>

                                  </div>
                                </div>

       <script type="text/javascript">
        function openModal() {
           $('#SystemNotification').modal('show');
         } 

           </script>


       <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />


</asp:Content>

