<%@ Page Title="New Route"  Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" maintainScrollPositionOnPostback="true"  CodeFile="NewRoute.aspx.vb" Inherits="Dotx_NewRoute" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="../plugins/jquery.webcam.js"></script>
      <script type="text/javascript">
      var pageUrl = '<%=ResolveUrl("~/Dotx/NewRoute.aspx") %>';
        $(function () {
            jQuery("#s").webcam({
                width: 370,
                height: 540,
                mode: "save",
                swffile: '<%=ResolveUrl("jscam.swf") %>',
                debug: function (type, status) {
                    $('#camStatus').append(type + ": " + status + ' <br />');
                },
                 onSave: function (data) {
                    $.ajax({
                        type: "POST",
                        url: pageUrl + "/GetCapturedImage",
                        data: '',
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (r) {
                            $("[id*=imgCapture]").attr("src", r.d); 
                        },
                        failure: function (response) {
                            alert(response.d);
                        }
                    });
                },
                onCapture: function () {
                    webcam.save(pageUrl); 
                }
            });
        });
        function Capture() {
            webcam.capture(); 
            return false; 
        } 
         function saveImage()
         {  $("#<%=lblDirectory.ClientID%>").val($("#<%=imgCapture.ClientID%>").attr('src'));   
         }

      </script>


        

     
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <div class="box box-info"  style="height:100%">
      <div class="box-body  ">
          
             <%-- Route --%>
         <asp:MultiView ID="MultiView1" runat="server">
              
             <asp:View ID="View1" runat="server">


                  <%-- Document Info --%>
                  <div> 
              
                      <div class="pull-right"> 
                          <a href="Tray.aspx" class="btn hidden btn-info btn-flat">Document Tray&nbsp;&nbsp; <asp:Label ID="CountDocument" CssClass="badge bg-red" runat="server" Text=""></asp:Label></a>
                       </div>

                  <h4><i class="fa fa-edit"></i>  New or Reply Document</h4> 
                     <asp:Label ID="lblTrackNumber" Visible="false"  runat="server" Text="Label"></asp:Label>
                       
                   <label style="color:red "> Reminder: Search first for any previous entries of the document before adding to avoid redundant entries.</label>
                      <br /> <br />  
                       <table width="100%"  class="  ">
                           <tr>
                               <td colspan="2">&nbsp;<b>Document Type</b>
                                   <asp:DropDownList ID="DocumentType" CssClass="form-control " runat="server"></asp:DropDownList>
                               </td>
                               <td colspan="2">
                                   &nbsp;<b>Courier</b>
                                    <asp:DropDownList ID="Courier"  CssClass="form-control " runat="server"></asp:DropDownList>
                               </td>
                               <td colspan="2">
                                  &nbsp; <b>Document Date    <asp:RequiredFieldValidator id="r1" runat="server"  ControlToValidate="DocumentDate" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></b>
                                   <asp:TextBox ID="DocumentDate" CssClass="form-control" AutoComplete="Off" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                         <asp:CalendarExtender ID="c1" PopupButtonID="DocumentDate" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="DocumentDate" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                               </td>
                                <td colspan="2">
                                   &nbsp;<b>Date Recieved <asp:RequiredFieldValidator id="r2" runat="server"  Font-Size="Medium"  ControlToValidate="DateRecieved"  ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></b>
                                   <asp:TextBox ID="DateRecieved" CssClass="form-control " AutoComplete="Off" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                          <asp:CalendarExtender ID="c2" PopupButtonID="DateRecieved" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="DateRecieved" Format="MMM dd, yyyy"></asp:CalendarExtender>
                               </td>
                           </tr>
                           <tr>
                               <td colspan="5">
                                       &nbsp;<b>Address  <asp:RequiredFieldValidator id="r3" runat="server"  Font-Size="Medium"  ControlToValidate="Address"  ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></b>
                                <asp:TextBox ID="Address" CssClass="form-control " placeholder="Address of Sender" runat="server"></asp:TextBox>

                                 
                               </td>
                               <td colspan="5">
                                &nbsp; <b>Sender <asp:RequiredFieldValidator id="r4" runat="server"  Font-Size="Medium"  ControlToValidate="Sender"  ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></b>
                                <asp:TextBox ID="Sender" CssClass="form-control " placeholder="Name of Sender" runat="server"></asp:TextBox>

                               </td>
                           </tr>
                           <tr>
                               <td colspan="10">
                                 &nbsp;  <b>Subject</b>
                                     <asp:TextBox ID="Subject" TextMode="MultiLine"  placeholder="Document Subject" CssClass="form-control " runat="server"></asp:TextBox>

                               </td>
                           </tr>
                           <tr>
                               <td colspan="5">
                                <table>
                                    <tr>
                                        <td>
                                              &nbsp; <b>Reference Document </b><small style="color:gray">(Optional)</small>
                                               <asp:DropDownList ID="Application" CssClass="form-control " runat="server">
                                                      <asp:ListItem></asp:ListItem>
                                                      <asp:ListItem Value="PTS">Procurement Tracking System</asp:ListItem>
                                                      <asp:ListItem Value="EM">Event Manager</asp:ListItem>
                                               </asp:DropDownList>
                                        </td>
                                        <td>  &nbsp; <b>Reference Document No </b> <small style="color:gray">(Optional)</small>
                                                 <asp:TextBox ID="ApplicationNumber" placeholder="Application No" CssClass="form-control " runat="server"></asp:TextBox>
                                    </td>
                                        <td><br />
                                             <asp:LinkButton ID="LinkButton1" data-toggle="modal" data-target="#Help"  CssClass="btn btn-info  btn-xs" runat="server"><i class="fa fa-question "></i></asp:LinkButton> 
                                        </td>
                                    </tr>
                                </table>
                               
                               </td> 

                               <td colspan="5">
                                   
                               </td>
                           </tr>
                            
                       </table>


                         <div id="Help" class="modal fade" role="dialog">
                          <div class="modal-dialog">

                            <!-- Modal content-->
                            <div class="modal-content">
                              <div class="modal-header bg-blue ">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title"><i class="fa fa-question"></i> Application Number</h4>
                              </div>
                              <div class="modal-body">
                                <p style="font-size:17px">This fields are optional because there will be an instance that you will route a document that comes with a special control number from diffrent applications under the Planning and Administrative Support System or PASS.</p>
                              </div>
                              <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                              </div>
                            </div>

                          </div>
                        </div>
                     
                          </div>
                  <%-- / Document Info --%>

                 <br />

              
                  <%-- Digital Copy --%> 
                  <div>

                 
                            <h4>
                               <i class="fa  fa-upload"></i>  Digital Copy 
                            </h4>
                                   You can attach scanned copy of files or take a photo of the document. Attachment should not be greater than 15MB per file.  

                              <div class="pull-right ">
                                    <asp:LinkButton ID="btnphoto" CssClass="btn btn-info btn-flat btn-sm" data-toggle="tooltip" title="Take Photo of the Document" runat="server"><i class="fa  fa-camera"></i> Take Photo</asp:LinkButton> 
                                    <asp:LinkButton ID="btnUpload" CssClass="btn btn-info btn-flat btn-sm"  data-toggle="tooltip" title="Upload Document" runat="server"><i class="fa  fa-upload"></i> Upload </asp:LinkButton> 
                              </div>


                         <asp:GridView ID="GVDocument" AutoGenerateColumns="false" OnRowDeleting="GVDocument_RowDeleting"  CssClass="table table-bordered table-hover" Width="100%" runat="server">
                             <Columns>
                                  <asp:BoundField DataField="FileName" ItemStyle-Font-Size="Medium"  HeaderText="File" />
                                  <asp:BoundField DataField="FileSize" ItemStyle-Font-Size="Medium"  HeaderText="Size in KB" />
                                  <asp:BoundField DataField="FilePath" ItemStyle-Font-Size="Medium"  HeaderText="Directory" />
                                  <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" DeleteText='x' ItemStyle-Font-Bold="true"  ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                             </Columns> 
                              <EmptyDataTemplate>
                                    <i class="fa fa-close"></i> No Files 
                                </EmptyDataTemplate>

                         </asp:GridView>
 
       
                     </div>
                  <%-- / Digital Copy --%>
                    <br />
                  <%-- Route --%>  
                  <div>

                     <h4>
                               <i class="fa  fa-paper-plane-o"></i>  Route to
                            </h4>
                  <table width="100%"  >
                      <tr>
                          <td >
                              <%-- style="height: 150px; width: 40%; overflow: auto"--%>

                              <b>Select an Office <asp:RequiredFieldValidator id="r6" runat="server"  Font-Size="Medium"  ControlToValidate="lstOffice"  ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></b>
                      <br />

                              <script>
                                  $(document).ready(function () {

                                      $('#<%=Panel1.ClientID%>').css("display", "none");
                                       
                                     
                                      $('#<%=lstOffice.ClientID%>').change(function () {
                                            
                                          var value = $('#<%=lstOffice.ClientID%>').val(); 
                                          $('#<%=SelfAcknowledge.ClientID%>').val(value);

                                          if ( ($('#<%=hfOffice.ClientID%>').val() == $('#<%=SelfAcknowledge.ClientID%>').val()) == true ) {
                                                  $('#<%=Panel1.ClientID%>').css("display", "");
                                  
                                          } else {
                                                 $('#<%=Panel1.ClientID%>').css("display", "none");
                                          }  
                                      });  
                                  });
                              </script>


                           <asp:ListBox ID="lstOffice" runat="server" SelectionMode="Multiple">    </asp:ListBox>
                            
                          </td>
                          <td><b>Action Needed </b>

                              <script type="text/javascript" >
                                     $(function () { 
                                        var selectedValue = $("#<%=ActionNeeded.ClientID%> option:selected").text();
                                                     $('#<%=Remarks.ClientID%>').val(selectedValue); 
                                                });
                                                   $(document).ready(function(){
                                                       $('#<%=ActionNeeded.ClientID%>').change(function () {
                                                           var selectedText = $(this).find("option:selected").text();
                                                           
                                                           $('#<%=Remarks.ClientID%>').val(selectedText); 
                                                    }); 
                                                }) 
                              </script>

                          <asp:DropDownList ID="ActionNeeded"  CssClass="form-control"   runat="server">
                            <asp:ListItem Text="" Value="" /> 
                            <asp:ListItem Text="For approval/signature" Value="For approval/signature" /> 
                            <asp:ListItem Text="For appropriate action" Value="For appropriate action" /> 
                            <asp:ListItem Text="For notation/comments" Value="For notation/comments" /> 
                            <asp:ListItem Text="For recommendation" Value="For recommendation" /> 
                            <asp:ListItem Text="For information" Value="For information" /> 
                            <asp:ListItem Text="For compliance" Value="For compliance" /> 
                            <asp:ListItem Text="Please prepare reply" Value="Please prepare reply" /> 
                            <asp:ListItem Text="Please note and return" Value="Please note and return" /> 
                            <asp:ListItem Text="Please file" Value="Please file" /> 
                            <asp:ListItem Text="RUSH/URGENT" Value="RUSH/URGENT" />  
                        </asp:DropDownList>
                          </td>
                      </tr>
                      <tr>
                           <td>
                          <asp:Panel ID="Panel1" runat="server">
                            <br /><b>Accountable Person <small> - This section will appear if you select your own office.</small></b> 
                          <br />
                              <asp:TextBox ID="SelfAcknowledge" CssClass="hidden"  runat="server"></asp:TextBox>
                              <asp:DropDownList ID="AccountablePerson"  CssClass="form-control" runat="server"></asp:DropDownList> 

                          </asp:Panel>
                        

                      </td>
                      </tr>
                      <tr>
                          <td colspan="10"><b>Remarks <asp:RequiredFieldValidator id="r7" runat="server"  Font-Size="Medium"  ControlToValidate="Remarks"  ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></b> <br />
                                <asp:TextBox ID="Remarks" TextMode="MultiLine"  CssClass="form-control" runat="server"></asp:TextBox>
                          </td>
                      </tr>
                  </table>
                   
                  </div>
                  <%-- / Route --%>
                    <br />
   

                  <%-- Associated Document --%>
                <div  >
                      <h4><i class="fa fa-share "></i> Associated Document</h4>
                         Please provide the tracking number of the preceding document, if any, to link the documents and provide convenience when tracking document status. This is applicable specifically for reply or related document.
                     <br />
                                      <table class="pull-right">
                                          <tr>
                                              <td>  <asp:TextBox ID="txtTrackNo" CssClass="form-control " placeholder="Search for DOTX No"  runat="server"></asp:TextBox></td>
                                              <td> <asp:LinkButton ID="btnAddTrackNo" CssClass="btn btn-info btn-sm btn-flat" data-toggle="tooltip" title="Add Dotx No." runat="server"><i class="fa fa-plus"></i></asp:LinkButton></td>
                                          </tr>
                                      </table>
                           <asp:GridView ID="GVAssociated" Width="100%" HeaderStyle-CssClass="hidden " OnRowDeleting="GVAssociated_RowDeleting" AutoGenerateColumns="false" CssClass="table table-bordered table-hover" runat="server">
                                  <Columns>
                                      <asp:BoundField  DataField="TrackNumber"  ItemStyle-Font-Size="Large" HeaderText="Dotx No" />
                                      <asp:BoundField  DataField="Subject"  ItemStyle-Width="900"  HeaderText="Subject" />
                                      <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" DeleteText='x' ItemStyle-Font-Bold="true"  ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                                  </Columns>
                          <EmptyDataTemplate>
                              <i class="fa fa-close"></i> No Associated Documents. 
                          </EmptyDataTemplate>
                                    <HeaderStyle BackColor="#2c3e50" ForeColor="White"  />
                       </asp:GridView>
                                 

               </div>
                  <%-- / Associated doument --%>
               
                            
                 
                <%--  <br />--%>
                  <br />

                     <div style="text-align:center ">
                            <asp:LinkButton ID="btnRouteNow" CssClass="btn btn-success btn-flat btn-lg" ValidationGroup="dotx"  Width="150" runat="server"><i class="fa fa-paper-plane-o "></i> Route</asp:LinkButton>
                            <asp:LinkButton ID="btnClear" CssClass="btn btn-danger btn-flat btn-lg" Width="150" runat="server"><i class="fa fa-refresh "></i> Clear</asp:LinkButton>
                       </div> 
             <%-- / Route --%>

             </asp:View>
              
              
         </asp:MultiView>

         


        <br />
              
             

          </div>
         </div>






      <%-- Photo Modal --%>
                 <div id="myModal" class="modal fade " role="dialog">
                              <div class="modal-dialog modal-lg">

          
                                <div class="modal-content">
                                  <div class="modal-header"  style="background-color:#3498db">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-camera"></i> Document Snap shot</h4>
                                  </div>
                                  <div class="modal-body">
                                      <p>Note: Requirements for webcam you need to download the latest <b>ADOBE FLASH PLAYER</b> and <b>MOZILLA FIREFOX</b> from Adobe. if you can't download the requirements contact SISMS 920-22-32.</p>
                                      <asp:Label ID="lblMessage" runat="server" Font-Size="X-Large" ForeColor="Green"  Text=""></asp:Label>
                                       <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td  >
                                                       <h4>Web Camera </h4> 
                                                    </td>
                                                    <td>
                                                    </td>
                                                    <td  >
                                                       <h4>Document </h4>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div id="s"> 
                                                           </div>
                                                    </td>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                    <td>   
                                                        <asp:Image ID="imgCapture" AlternateText="Document" runat="server" Style="width: 500px; height: 530px" />
                                                        <br />
                                                      
                                                    </td>
                                                    
                                                </tr>
                                           </table> 
                                      <div style="overflow:auto; height:50px">
                                             <span id="camStatus"></span>
                                      </div>
                                      <asp:TextBox ID="lblDirectory" runat="server"  CssClass="hidden"  Text=""></asp:TextBox>
                                      <div style="text-align:center ">
                                            <asp:Button ID="btnCapture" Text="Capture" Width="150" CssClass="btn btn-info btn-flat" runat="server" OnClientClick="return Capture();" />
                                            <asp:Button ID="btnSaves" Text="Save" Width="150" CssClass="btn btn-success btn-flat" runat="server"  OnClientClick="return saveImage();"  />
                                  
                                      </div>
                                       

                                  </div>
                                  <div class="modal-footer">
                    
                                  </div>
                                </div>

                                  </div>
                                </div>


        <%-- // Photo Modal --%>


        <%-- Upload Modal --%>

               <div id="myModal1" class="modal fade " role="dialog">
                              <div class="modal-dialog ">

          
                                <div class="modal-content">
                                  <div class="modal-header" style="background-color:#3498db">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white;"><i class="fa fa-upload"></i> Document Upload</h4>
                                  </div>
                                  <div class="modal-body">
                                      <p>Upload a PDF file under 5mb.</p>

                                <div style="text-align:right">
                                    <table>
                                        <tr>
                                            <td>  <asp:FileUpload ID="FileUpload1" CssClass="form-control " runat="server" /></td>
                                            <td> <asp:Button ID="btnFileUpload" Text="Upload"  CssClass="btn btn-info btn-flat" runat="server"   /></td>
                                        </tr>
                                    </table>
                                   
                                           
                                      </div>
                                      <div style="height:150px;" width="100%">
                                        <br />
                                          <table width="100%">
                                              <tr>
                                                   <td>File Name</td>
                                                  <td>  <asp:Label ID="lblFileName"   runat="server" Text=""></asp:Label></td>
                                              </tr>
                                              <tr>
                                                    <td>File Size</td>
                                                  <td>  <asp:Label ID="lblFileSize"   runat="server" Text=""></asp:Label></td>
                                              </tr>
                                              <tr>
                                                 
                                                  <td>File Path</td>
                                                  <td> <asp:Label ID="lblFilePath" runat="server"  ForeColor="Green"  Text=""></asp:Label></td>
                                              </tr>
                                          </table> 

                                      </div> 
                                      <asp:Label ID="Label2" runat="server" Text=""></asp:Label>
                                      
                                       

                                  </div>
                                  <div class="modal-footer">
                                      <asp:Button ID="btnSaveFile" CssClass="btn btn-success btn-flat" runat="server" Width="150" Text="Save" />
                                  </div>
                                </div>

                                  </div>
                                </div>

         <%-- // Upload Modal --%>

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


        
        



  
    <link href="../plugins/Multi-Select/bootstrap-multiselect.css" rel="stylesheet" />
    <script src="../plugins/Multi-Select/bootstrap-multiselect.js"></script>

        <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        function openModal1() {
            $('#myModal1').modal('show');
        } 
        function msModal() {
            $('#myModal2').modal('show');
        }
        $(function () {
            $('[id*=lstOffice]').multiselect({
                includeSelectAllOption: true
            }); 
        });
        $(function () {
            $('[id*=Officex]').multiselect({
                includeSelectAllOption: true
            });
        });
        //$(document).ready(function () {
        //    $('input').iCheck({
        //        checkboxClass: 'icheckbox_flat-red',
        //     });
        //});
    </script>
    
    
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />




</asp:Content>

