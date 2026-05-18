<%@ Page Title="Receipt" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Document.aspx.vb" Inherits="Dotx_Document" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <script src="../plugins/jquery.webcam.js"></script>
      <script type="text/javascript">
      var pageUrl = '<%=ResolveUrl("~/Dotx/Document.aspx") %>';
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

        <asp:Label Id="Guids" runat="server" Visible="false"  Text="Label"></asp:Label>

              <div class="box-header with-border">
                  <div class="pull-right ">
                         <asp:Label ID="DocumentDate"   runat="server" Font-Size="Medium"  Text="Label"></asp:Label>
                  </div>

                <h3 class="box-title"><i class="fa  fa-file-o"></i> Document: <asp:Label ID="DocumentNo" ForeColor="Blue" Font-Bold="true"  runat="server" Text="Label"></asp:Label></h3>
              </div>
              <div class="box-body">
                  <div class="col-lg-12 ">

                      <div class="pull-right ">
                          <asp:HyperLink ID="hlPrinting" CssClass="btn btn-info btn-xs" data-toggle="tooltip" title="Print Acknowledgement"   Target="_blank" runat="server"><i class="fa fa-print "></i></asp:HyperLink>
                          <asp:LinkButton ID="btnEdit" CssClass="btn btn-success btn-xs" data-toggle="modal"   data-target="#EditModal"   runat="server"><i class="fa fa-edit"></i>  </asp:LinkButton>
                          <asp:Label ID="Application" runat="server" Text=""></asp:Label>
                      </div>
                  <b>Document Information :</b>
                  <br />  <br /> 
                      <asp:Label ID="Subject" Font-Size="Medium"  runat="server" Text="Label"></asp:Label> 
                  </div>
                  <br />
                  <br />
                     <hr />  
                   <div class="col-lg-12 ">     <br />
              
                       <div class="pull-right ">
                               <b><i class="fa  fa-history"></i> Routing History: </b> 
              
                       </div>
                        <div class="pull-left">
                           <small><asp:Label ID="lblType" runat="server" Text="Label"></asp:Label></small>
                       </div>         
          <asp:GridView ID="GVRoute" CssClass="table table-bordered table-hover table-striped" OnRowDataBound="GVRoute_RowDataBound" AutoGenerateColumns="false" OnRowCommand="GVRoute_RowCommand" DataKeyNames="Guid"  Width="100%" runat="server">
              <Columns>  
            <asp:TemplateField HeaderText="With">
                <ItemTemplate>
                    <asp:LinkButton ID="btnOffice" CommandName="Office"  ForeColor="Black" data-toggle="tooltip" Font-Bold="true" CommandArgument='<%#Eval("Guid") %>' runat="server"><%#Eval("Office") %></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
                 <asp:BoundField DataField="RoutedDate" HeaderText="On" DataFormatString="{0:MMM dd, yyyy - hh:mm tt}" HtmlEncode="false"  SortExpression="Office" />
                 <asp:BoundField DataField="Remarks" HeaderText="Action/Remarks"   HtmlEncode="false"  SortExpression="Remarks" />
                 <asp:BoundField DataField="Routedby" HeaderText="Routed by"   HtmlEncode="false"  SortExpression="Routedby" /> 
                  <asp:TemplateField  HeaderText="Actions">
                      <ItemTemplate>
                              <asp:LinkButton ID="btnAttachments" CssClass="badge bg-teal" data-toggle="tooltip" CommandName="Select" Font-Size="Medium"     runat="server"> &nbsp;<b><%#Eval("CF") %></b>&nbsp;</asp:LinkButton>
                              <asp:HyperLink ID="hlPrint" Target="_blank"   CssClass="badge bg-maroon" data-toggle="tooltip" title="Print Disposition Form" NavigateUrl='<%# Eval("GUID", "~/Dotx/SelectPrint.aspx?dotx={0}") %>' Font-Size="Medium" CommandName="Select" runat="server"> <i class="fa fa-print"></i></asp:HyperLink>
                              <asp:LinkButton ID="btnPrint" Visible="false" CssClass="badge bg-maroon" data-toggle="tooltip" CommandName="Print"   title="Print Disposition Form" Font-Size="Medium" CommandArgument='<%#Eval("Guid") %>' runat="server"> <i class="fa fa-print"></i></asp:LinkButton>
                              <asp:LinkButton ID="btnAssociate" CssClass="badge bg-green " data-toggle="tooltip" CommandName="Associate"   title="Associate Documents" Font-Size="Medium" CommandArgument='<%#Eval("Guid") %>' runat="server"> <i class="fa fa-file-text-o"></i></asp:LinkButton>
                       </ItemTemplate>
                  </asp:TemplateField>
                   <asp:BoundField DataField="CF"  HeaderStyle-CssClass="hidden " ItemStyle-CssClass="hidden"   HtmlEncode="false"  SortExpression="Routedby" /> 
              </Columns>
              
          </asp:GridView>

                     
               
                       <div class="pull-right ">
                       <asp:Label ID="lblGenerated" ForeColor="#95a5a6" runat="server" Text="Label"></asp:Label> 
                       </div>

                           </div>

                    

                  </div>
       </div>


                     <div id="myModals" class="modal fade " role="dialog">
                              <div class="modal-dialog  modal-lg "> 
                                <div class="modal-content">
                                  <div class="modal-header"  runat="server" style="background-color:#3498db"  >
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white;"  ><i class="fa fa-file-o"></i> Attachments</h4>
                                  </div>
                                  <div class="modal-body"> 

                                      <asp:Label ID="lblRouteGuid" runat="server"  Visible="false"  Text="Label"></asp:Label>
                                         <asp:Label ID="lblName" runat="server"  Visible="false"  Text="Label"></asp:Label>

                                      <asp:MultiView ID="MultiView1" runat="server">

                                          <asp:View ID="View1" runat="server">
                                      
                                      
                                     <table>
                                          <tr>
                                             <td><asp:LinkButton ID="btnPhoto"  runat="server"  CssClass="btn btn btn-info btn-flat"><i class="fa fa-camera"></i> Take Photo</asp:LinkButton></td>
                                             <td><asp:LinkButton ID="btnUpload"  runat="server"  CssClass="btn btn btn-info btn-flat"><i class="fa fa-upload"></i> Upload </asp:LinkButton></td>
                                          </tr>
                                      </table>

                                      <asp:GridView ID="GVAttachments" CssClass="table table-bordered table-striped" AutoGenerateColumns="false"  Width="100%" runat="server">
                                          <Columns>
                                               <asp:TemplateField HeaderText="Attachment" ><ItemTemplate><asp:HyperLink ID="hlFile" Target="_blank" Font-Size="Medium"   NavigateUrl='<%#Eval("FilePath") %>' runat="server"><%#Eval("FileName") %></asp:HyperLink></ItemTemplate></asp:TemplateField>
                                              <asp:BoundField DataField="FileSize" HeaderText="File Size in KB" />
                                              <asp:BoundField DataField="UploadedDate"  DataFormatString="{0:MMM dd, yyyy - hh:mm tt}" HeaderText="Date & Time" />

                                          </Columns>
                                          <EmptyDataTemplate>
                                              <h5><i class="fa fa-close "></i> No Attachments Available</h5>
                                          </EmptyDataTemplate>
                                      </asp:GridView>

                                          </asp:View>


                                          <asp:View ID="View2" runat="server">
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
                                                        <asp:Image ID="imgCapture" AlternateText="Document"   runat="server" Style="width: 500px; height: 530px" />
                                                        <br />
                                                      
                                                    </td>
                                                    
                                                </tr>
                                           </table> 
                                      <div style="overflow:auto; height:50px">
                                             <span id="camStatus"></span>
                                      </div>
                                      <asp:TextBox ID="lblDirectory" runat="server"  CssClass="hidden"  Text=""></asp:TextBox>
                                      <div style="text-align:center ">
                                            <asp:Button ID="btnCapture" Text="Capture" Width="150" CssClass="  btn btn-info btn-flat" runat="server" OnClientClick="return Capture();" />
                                            <asp:Button ID="btnSaves" Text="Save" Width="150" CssClass="  btn btn-success btn-flat" runat="server"  OnClientClick="return saveImage();"  />
                                  
                                      </div>
                                       

                                          </asp:View>

                                           
                                          <asp:View ID="View3" runat="server">
                                                   <p>Upload a PDF file under 5mb.</p>

                                <div style="text-align:right">
                                    <table>
                                        <tr>
                                            <td>  <asp:FileUpload ID="FileUpload1" CssClass="form-control " runat="server" /></td>
                                            <td> <asp:Button ID="btnFileUpload" Text="Upload"  CssClass="btn btn btn-info btn-flat" runat="server"   /></td>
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
                                       <asp:Button ID="btnSaveFile" CssClass="  btn btn-success btn-flat" runat="server" Width="150" Text="Save" />
                                       

                                          </asp:View>


                                      </asp:MultiView>

                                      
                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div>

                                  </div>
                                </div>


        
                     <div id="myModals2" class="modal fade " role="dialog">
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

    
                      
                     <div id="myModals3" class="modal fade " role="dialog">
                              <div class="modal-dialog modal-lg  "> 
                                <div class="modal-content">
                                  <div class="modal-header"  runat="server" style="background-color:#2ecc71" >
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-file-text-o"></i> Associated Document</h4>
                                  </div>
                                  <div class="modal-body"> 
                                    
                                      <p>List of Associated Documents from this routings.</p>
                                     
                                      <asp:GridView ID="GVAssociate" CssClass="table table-bordered table-striped" Width="100%" AutoGenerateColumns="false" runat="server">
                                          <Columns>
                                              <asp:BoundField DataField="DocTrackNo" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="Blue" ItemStyle-Font-Size="Medium"  HeaderText="TrackNumber" SortExpression="TrackNumber" />
                                              <asp:BoundField DataField="Remarks" HeaderText="Subject" SortExpression="Subject" />
                                              <asp:BoundField DataField="Office" HeaderText="Office" SortExpression="Subject" />
                                              <asp:BoundField DataField="RoutedBy"  HeaderText="Routed By" SortExpression="RoutedBy" />
                                              <asp:BoundField DataField="RoutedDate" DataFormatString="{0:MMM dd, yyyy}"  HeaderText="Routed Date" SortExpression="RoutedDate" />
                                          </Columns>
                                      </asp:GridView>
                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div>

                                  </div>
                                </div>
   
                     <div id="EditModal" class="modal fade " role="dialog">
                              <div class="modal-dialog  "> 
                                <div class="modal-content">
                                  <div class="modal-header  bg-green"  runat="server" id="Div1">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-edit"></i> Edit Document</h4>
                                  </div>
                                  <div class="modal-body"> 
                                     <table class="table">
                                           <tr>
                                             <td colspan="12"><b>Document Type</b>
                                                 <br />
                                                  <asp:DropDownList ID="ddlDocumentType" CssClass="form-control " runat="server"></asp:DropDownList>   
                                             </td>
                                            
                                         </tr>
                                           <tr>
                                             <td colspan="12"><b>Courier</b>
                                                 <br />
                                                <asp:DropDownList ID="ddlCourier"  CssClass="form-control " runat="server"></asp:DropDownList>   
                                             </td>
                                            
                                         </tr>
                                          <tr>
                                             <td colspan="12"><b>Document Date</b>
                                                 <br />
                                                 <asp:TextBox ID="txtDocumentDates" CssClass="form-control " runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="c1" PopupButtonID="txtDocumentDates" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="txtDocumentDates" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                                             </td>
                                            
                                         </tr>
                                           <tr>
                                             <td colspan="12"><b>Date Received </b>
                                                 <br />
                                                 <asp:TextBox ID="txtDateRecieved" CssClass="form-control " runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtDateRecieved" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="txtDateRecieved" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                                             </td>
                                            
                                         </tr>
                                          <tr>
                                             <td colspan="12"><b>Address</b>
                                                 <br />
                                                 <asp:TextBox ID="txtAddress"   CssClass="form-control " runat="server"></asp:TextBox>

                                             </td>
                                            
                                         </tr>
                                         <tr>
                                             <td colspan="12"><b>Subject</b>
                                                 <br />
                                                 <asp:TextBox ID="txtSubjects" TextMode="MultiLine" CssClass="form-control " runat="server"></asp:TextBox>

                                             </td>
                                            
                                         </tr>
                                          <tr>
                                             <td colspan="12"><b>Remarks</b>
                                                 <br />
                                                 <asp:TextBox ID="txtRemarks" TextMode="MultiLine" CssClass="form-control " runat="server"></asp:TextBox>

                                             </td>
                                            
                                         </tr>
                                         
                                     </table>
                                  </div>
                                  <div class="modal-footer">
                                <asp:LinkButton ID="btnSavesDocument" CssClass="btn btn-success btn-flat"   Style="width:150px"   runat="server">Save</asp:LinkButton>

                                   </div>
                                </div>

                                  </div>
                                </div>

                     <div id="EditRouteModal" class="modal fade" role="dialog">
                              <div class="modal-dialog    "> 
                                <div class="modal-content">
                                  <div class="modal-header  bg-green"  runat="server" id="Div2">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-paper-plane"></i> Edit Route</h4>
                                  </div>
                                  <div class="modal-body"> 
                                      <asp:Label ID="lblID" runat="server" Visible="false" Text="Label"  ></asp:Label>
                                  
                                      <table class="table">
                                          <tr>
                                              <td colspan="6"><b>Office</b>
                                                  <asp:DropDownList ID="ddlOffice" CssClass="form-control " runat="server"></asp:DropDownList>
                                              </td> 
                                             <%-- <td  colspan="6"><b>Action Needed</b>
                                                    <asp:DropDownList ID="ddlActions" CssClass="form-control " runat="server">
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
                                              </td>--%>
                                          </tr>
                                           <tr>
                                              <td colspan="12">
                                                  <b>Remarks</b>
                                                  <asp:TextBox ID="txtActionNeeded" CssClass="form-control "  Style="height:150px"  TextMode="MultiLine" runat="server"></asp:TextBox>
                                               </td>
                                          </tr>
                                      </table>
                                     <%--   <script type="text/javascript" >
                                        $(function () { 
                                        var selectedValue = $("#<%=ddlActions.ClientID%> option:selected").text();
                                                     $('#<%=txtActionNeeded.ClientID%>').val(selectedValue); 
                                                });
                                                   $(document).ready(function(){
                                                       $('#<%=ddlActions.ClientID%>').change(function () {
                                                        var selectedText = $(this).find("option:selected").text();
                                                        $('#<%=txtActionNeeded.ClientID%>').val(selectedText); 
                                                    }); 
                                                }) 
                                         </script>--%>
                                  </div>
                                  <div class="modal-footer">
                                <asp:LinkButton ID="btnEditRoute" CssClass="btn btn-success btn-flat"   Style="width:150px"   runat="server">Save</asp:LinkButton>

                                   </div>
                                </div>

                                  </div>
                                </div>


   <script type="text/javascript">
        function openModal() {
            $('#myModals').modal('show');
        }  
        function openModal1() {
            $('#myModals2').modal('show');
        }
        function openModal2() {
            $('#myModals3').modal('show');
        }
        function openModal3() {
            $('#EditRouteModal').modal('show');
        }
     </script>
    
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

</asp:Content>

