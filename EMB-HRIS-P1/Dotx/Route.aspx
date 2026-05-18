<%@ Page Title="Route" Language="VB" MaintainScrollPositionOnPostback="true"  MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Route.aspx.vb" Inherits="Dotx_Route" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

 
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
        
   <script src="../plugins/jquery.webcam.js"></script>
      <script type="text/javascript">
      var pageUrl = '<%=ResolveUrl("~/Dotx/Route.aspx") %>';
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
         {
             $("#<%=lblDirectory.ClientID%>").val($("#<%=imgCapture.ClientID%>").attr('src'));   
         } 
      </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      
     <div class="box box-info"  style="height:100%">
      <div class="box-body">
          
         <asp:MultiView ID="MultiView1" runat="server">

             <asp:View ID="View1" runat="server">
                  
           <p>Provide below the tracking number then click the search button to locate and route existing document or Click the ‘<b>Route New Document</b>’ to enter document information to the system.</p>

           <div class="pull-right ">
               <asp:Button ID="btnSearch" CssClass="btn btn-info btn-flat" runat="server" Width="150" Text="SEARCH" />
               </div>

 
           <div class="input-group">
                <span class=" bg-blue input-group-addon"><b><i class="fa fa-search "></i> TRACKING NO:</b></span>
            
             <asp:TextBox ID="Search" CssClass="form-control" AutoPostBack="true" placeholder="  Type in here the document tracking number that where acknowledged." runat="server"></asp:TextBox>
             </div>
             <br /> 
            <div style="text-align:center;">

                <a href="NewRoute.aspx" style="font-size:17px; color:blue;" data-toggle="tooltip" title="Route New Document" ><i class="fa fa-paper-plane-o "></i> Route New Document</a>

              </div> 
                 <br />
          <div class="col-lg-12 ">

            
         <asp:GridView ID="GVDocument" CssClass="table table-bordered table-striped table-hover " OnRowDeleting="GVDocument_RowDeleting" AutoGenerateColumns="false"    runat="server">
             <Columns>
                <asp:BoundField DataField="Guid" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                <asp:BoundField DataField="TrackNumber" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="#3333ff"  HeaderText="Track Number" SortExpression="TrackNumber" />
                <asp:BoundField DataField="Subject"  HeaderText="Subject" SortExpression="Subject" />
                <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" ControlStyle-Font-Bold="true"    DeleteText='x' ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />

             </Columns>
          </asp:GridView>
          <div id="panel"  runat="server" class="col-lg-12 " >
                             <div class="pull-right ">
                                    <asp:LinkButton ID="btnphoto" CssClass="btn btn-info btn-flat btn-sm" data-toggle="tooltip" title="Take Photo of the Document" runat="server"><i class="fa  fa-camera"></i> Take Photo</asp:LinkButton> 
                                    <asp:LinkButton ID="btnUpload" CssClass="btn btn-info btn-flat btn-sm"  data-toggle="tooltip" title="Upload Document" runat="server"><i class="fa  fa-upload"></i> Upload </asp:LinkButton> 
                              </div>
            
              <h4><i class="fa fa-upload "></i> Attachments</h4>
                               
              <br />
                      <asp:GridView ID="GridView1" AutoGenerateColumns="false" OnRowDeleting="GridView1_RowDeleting"  CssClass="table table-bordered table-hover" Width="100%" runat="server">
                             <Columns>
                                  <asp:BoundField DataField="FileName" ItemStyle-Font-Size="Medium"  HeaderText="File" />
                                  <asp:BoundField DataField="FileSize" ItemStyle-Font-Size="Medium"  HeaderText="Size in KB" />
                                  <asp:BoundField DataField="FilePath" ItemStyle-Font-Size="Medium" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Directory" />
                                  <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" DeleteText='x' ItemStyle-Font-Bold="true"  ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                             </Columns> 
                              <EmptyDataTemplate>
                                    <i class="fa fa-close"></i> No Files 
                                </EmptyDataTemplate>
                         </asp:GridView>

               
              <h4><i class="fa fa-paper-plane-o "></i> Route Document</h4>
              <br />
                  <script type="text/javascript" >
                                     $(function () { 
                                        var selectedValue = $("#<%=Action.ClientID%> option:selected").text();
                                                     $('#<%=RRemarks.ClientID%>').val(selectedValue); 
                                                });
                                                   $(document).ready(function(){
                                                       $('#<%=Action.ClientID%>').change(function () {
                                                        var selectedText = $(this).find("option:selected").text();
                                                        $('#<%=RRemarks.ClientID%>').val(selectedText); 
                                                    }); 
                                                }) 
                              </script>


                    <script>
                        $(document).ready(function () {

                            $('#<%=Panel1.ClientID%>').css("display", "none");

                            $('#<%=Office.ClientID%>').change(function () {   

                                if (($('#<%=Office.ClientID%>').val() == $('#<%=hfOffice.ClientID%>').val()) == false) {
                                    $('#<%=SelfAcknowledge.ClientID%>').val("Acknowledge");
                                    $('#<%=Panel1.ClientID%>').css("display", "none");
                                } else {
                                    $('#<%=SelfAcknowledge.ClientID%>').val("AutoAcknowledge");
                                    $('#<%=Panel1.ClientID%>').css("display", "");
                                    $('#<%=AccountablePerson.ClientID%>').val($('#<%=hfName.ClientID%>').val());
                                }

                            });     
                        });
                    </script>

              <table width="100%">
                  <tr> 
                      <td><b>Forward To</b><br />
                          <asp:TextBox ID="SelfAcknowledge"  CssClass="hidden"  runat="server" Text=""></asp:TextBox>
                          <asp:DropDownList ID="Office" CssClass="form-control " runat="server"></asp:DropDownList></td>
                      <td> 
                          <b>Action/Remarks:	</b>
                            <asp:DropDownList ID="Action"   CssClass="form-control"   runat="server">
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
                     <tr id="hiddenUsers" runat="server">
                      <td>
                          <asp:Panel ID="Panel1" runat="server">
                            <br /><b>Accountable Person <small> - This section will appear if you select your own office.</small></b><asp:Label ID="lblOffice" CssClass="hidden" runat="server" Text="Label"></asp:Label>
                          <br />
                          <asp:DropDownList ID="AccountablePerson"  CssClass="form-control" runat="server"></asp:DropDownList>

                          </asp:Panel>
                        

                      </td>
                  </tr>
                   <tr>
                         <td colspan="4">
                             <b>Remarks</b>
                             <asp:TextBox ID="RRemarks"  CssClass ="form-control " TextMode="MultiLine" runat="server"></asp:TextBox>
                         </td>
                     </tr> 
                        
              </table> 

               <h4><i class="fa fa-share "></i> Associated Documents</h4>
              
              <p>Please provide the tracking number of the preceding document, if any, to link the documents and provide convenience when tracking document status. This is applicable specifically for reply or related document. </p>
               
                <table class="pull-right">
                        <tr>
                            <td> <asp:TextBox ID="txtTrackNo" CssClass="form-control " placeholder="Search for DOTX No"  runat="server"></asp:TextBox></td>
                            <td> <asp:LinkButton ID="btnAddTrackNo" CssClass="btn btn-info btn-sm btn-flat" data-toggle="tooltip" title="Add Dotx No." runat="server"><i class="fa fa-plus"></i></asp:LinkButton></td>
                         </tr>
                    </table>
                 <asp:GridView ID="GVAssociated" Width="100%" HeaderStyle-CssClass="hidden " OnRowDeleting="GVAssociated_RowDeleting" AutoGenerateColumns="false" CssClass="table table-bordered table-hover" runat="server">
                        <Columns>
                                <asp:BoundField  DataField="TrackNumber" ItemStyle-ForeColor="Blue"  ItemStyle-Font-Size="Large" HeaderText="Dotx No" />
                                <asp:BoundField  DataField="Subject"  ItemStyle-Width="700"  HeaderText="Subject" />
                                <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" DeleteText='x' ItemStyle-Font-Bold="true"  ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                        </Columns>
                        <EmptyDataTemplate>
                              <i class="fa fa-close"></i> No Associated Documents. 
                          </EmptyDataTemplate>
                        <HeaderStyle BackColor="#2c3e50" ForeColor="White"  />
                    </asp:GridView>
               <br /> 
               <br />
                  <br />

                 <div style="text-align:center ">
                                <asp:LinkButton ID="btnReRoute" CssClass="btn btn-success btn-lg btn-flat "  runat="server"><i class="fa fa-paper-plane-o"></i> Route Document</asp:LinkButton>
                            </div>
          </div>




   </div>
      
                </asp:View>


             <asp:View ID="View2" runat="server">

                   <div class="box-body">
            <br />
            <br />
           <asp:HiddenField ID="hiddenGuids" runat="server" />


            <div style="text-align: center">
                <div style="background: url(../img/icon--freelance.png); background-position: center; background-size: 150px 150px; background-repeat: no-repeat; height: 160px">
                </div>
                <h1>SUCCESSFULLY ROUTED <i class="fa fa-exclamation "></i></h1>
                   <br />
                <div class="col-md-1">
                </div>
                <div class="col-md-10">
                    <asp:GridView ID="GVDocs" CssClass="table table-bordered" OnRowCommand="GVDocs_RowCommand" AutoGenerateColumns="false" DataKeyNames="Guid" runat="server">
                        <Columns>
                            <asp:TemplateField HeaderText="TrackNumber">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnTrackNumber" CommandArgument='<%#Eval("docGuid") %>' Font-Bold="true" CommandName="Document" runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                                </ItemTemplate> 
                            </asp:TemplateField> 
                            <asp:BoundField DataField="Office" HeaderText="Destination" />
                            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                            <asp:TemplateField HeaderText="Print Acknowledge/Disposition Form">
                                <ItemTemplate>
                                      <asp:HyperLink ID="hlPrint" Target="_blank"  CssClass="badge bg-maroon  "  data-toggle="tooltip" title="Print Disposition Form" NavigateUrl='<%# Eval("GUID", "~/Dotx/SelectPrint.aspx?dotx={0}") %>'  Font-Size="Medium" CommandName="Select" runat="server"> <i class="fa fa-print"></i></asp:HyperLink>
                                      <asp:LinkButton ID="btnPrint" CssClass="badge bg-maroon  " Visible="false" data-toggle="tooltip" CommandName="Select" title="Print Disposition Form" Font-Size="Medium" CommandArgument='<%#Eval("Guid") %>' runat="server"> <i class="fa fa-print"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>


                </div>
                <div class="col-md-1">
                </div>

                <br />
                <div class="col-md-12">
                    <h5><a href="NewRoute.aspx">ROUTE NEW DOCUMENT</a>&nbsp;||&nbsp;  <a href="Route.aspx">ROUTE EXISTING DOCUMENT</a></h5>
                </div>
            </div>

            <br />
            <br />

                       </div>
             </asp:View>

         </asp:MultiView>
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
                                                    <td >
                                                       <h4>Web Camera </h4> 
                                                    </td>
                                                    <td>
                                                    </td>
                                                    <td >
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
                                                        <asp:Image ID="imgCapture" AlternateText="Document" runat="server" Style="  width: 500px; height: 530px" />
                                                        <br />
                                                   
                                                    </td>
                                                    
                                                </tr>
                                           </table> 
                                      <div style="overflow:auto; height:50px">
                                             <span id="camStatus"></span>
                                      </div>
                                      <asp:TextBox ID="lblDirectory" runat="server" CssClass="hidden"  Text=""></asp:TextBox>
                                      <div style="text-align:center ">
                                            <asp:Button ID="btnCapture" Text="Capture" Width="150" CssClass="btn btn-info btn-flat" runat="server" OnClientClick="return Capture();" />
                                            <asp:Button ID="btnSaves" Text="Save" Width="150" CssClass="btn btn-success btn-flat" runat="server" OnClientClick="return saveImage();"   />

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




                    <div id="myModalNotification" class="modal fade " role="dialog">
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

     

   <script type="text/javascript">
       function openModal() {
           $('#myModal').modal('show');
       }
       function openModal1() {
           $('#myModal1').modal('show');
       }
            function msModal() {
                $('#myModalNotification').modal('show');
            } 
    </script>


    <%-- Hidden Fields --%>
     
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />






</asp:Content>


