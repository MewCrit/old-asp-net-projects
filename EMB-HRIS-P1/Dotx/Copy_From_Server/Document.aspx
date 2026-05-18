<%@ Page Title="Receipt" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Document.aspx.vb" Inherits="Dotx_Document" %>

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
                               
          <asp:GridView ID="GVRoute" CssClass="table table-bordered table-hover table-striped" OnRowDataBound="GVRoute_RowDataBound" AutoGenerateColumns="false" OnRowCommand="GVRoute_RowCommand" DataKeyNames="Guid"  Width="100%" runat="server">
              <Columns>  
                 <asp:BoundField DataField="Office" HeaderText="With" HtmlEncode="false" ItemStyle-Font-Bold="true"   SortExpression="Office" /> 
                 <asp:BoundField DataField="RoutedDate" HeaderText="On" DataFormatString="{0:MMM dd, yyyy - hh:mm tt}" HtmlEncode="false"  SortExpression="Office" />
                 <asp:BoundField DataField="Remarks" HeaderText="Action/Remarks"   HtmlEncode="false"  SortExpression="Remarks" />
                 <asp:BoundField DataField="Routedby" HeaderText="Routed by"   HtmlEncode="false"  SortExpression="Routedby" /> 
                  <asp:TemplateField  HeaderText="Actions">
                      <ItemTemplate>
                              <asp:LinkButton ID="btnAttachments" CssClass="badge bg-teal" data-toggle="tooltip" CommandName="Select" Font-Size="Medium"     runat="server"> &nbsp;<b><%#Eval("CF") %></b>&nbsp;</asp:LinkButton>
                              <asp:LinkButton ID="btnPrint" CssClass="badge bg-maroon " data-toggle="tooltip" CommandName="Print"   title="Pint Disposition Form" Font-Size="Medium" CommandArgument='<%#Eval("Guid") %>' runat="server"> <i class="fa fa-print"></i></asp:LinkButton>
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
                                    <asp:Label ID="lblFileFolder" runat="server"     Visible="false"    Text="Label"></asp:Label>
    
                                      <asp:MultiView ID="MultiView1" runat="server">

                                          <asp:View ID="View1" runat="server">
                                      
                                      
                                     <table>
                                          <tr>
                                             <td><asp:LinkButton ID="btnPhoto"  runat="server"  CssClass="btn btn btn-info btn-flat"><i class="fa fa-camera"></i> Take Photo</asp:LinkButton></td>
                                             <td><asp:LinkButton ID="btnUpload"  runat="server"  CssClass="btn btn btn-info btn-flat"><i class="fa fa-upload"></i> Upload </asp:LinkButton></td>
                                          </tr>
                                      </table>

                                      <asp:GridView ID="GVAttachments" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" OnRowDataBound="GVAttachments_RowDataBound" Width="100%" runat="server">
                                          <Columns>
                                               <asp:TemplateField HeaderText="Attachment" >
                                                   <ItemTemplate>
                                                       <asp:HyperLink ID="hlFile" Target="_blank" Font-Size="Medium"   NavigateUrl='<%#Eval("FilePath").ToString.Replace("C:\Dotx_Document\", lblFileFolder.Text) %>' runat="server"><%#Eval("FileName") %></asp:HyperLink>

                                                   </ItemTemplate> 
                                               </asp:TemplateField>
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
     </script>
    
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

</asp:Content>



