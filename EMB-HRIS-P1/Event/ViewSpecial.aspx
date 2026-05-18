<%@ Page Title="" Language="VB" MasterPageFile="~/Event/site.master" AutoEventWireup="false" CodeFile="ViewSpecial.aspx.vb" Inherits="Event_ViewSpecial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


       <section class="content">
             <div class="row">
                <div class="col-md-12">

           <asp:MultiView ID="MultiView1" runat="server">

      <%---------------------------------------- Event ----------------------------------------%>
           
               <asp:View ID="View1" runat="server">
     
            <div class="box box-info">
                <div class="box-header with-border"> 
                  <h3 class="box-title">  <asp:Label ID="EventName" Font-Size="XX-Large"  Font-Italic="true" Font-Bold="true" runat="server" Text=""></asp:Label> </h3>
                </div> 
                <div class="box-body">

                    <div style="background-color:#1abc9c">
                         
                    <div style="text-align:center ">
                      <asp:Image ID="Banner" Height="350" Width="60%" CssClass="img-bordered " runat="server" />

                    </div>
                         </div>
                    <div class="pull-right ">
                            <asp:Label ID="CreatedDate" Font-Bold="true" Font-Size="Large"   runat="server" Text="Label"></asp:Label>
                          </div>
                    <br />
                    <hr />
                   <div class="col-md-12"> 
                       <h3><i class="fa fa-pencil "></i>About</h3>
                         
                           <asp:Label ID="Remarks" runat="server"  Font-Size="Medium"  Text="Label"></asp:Label> 
                    
                      
                    </div>
                </div>
           </div>
              
            <div class="col-md-6"> 
                  <div class="box box-info">
                       <div class="box-header with-border">
                                 <h4><i class="fa fa-file"></i> Contacts / Venue Address</h4>
                           </div>
                    <div class="box-body">

                                   
                  <strong><i class="fa fa-book margin-r-5"></i>  Info</strong>
                  <p  >
                    <asp:Label ID="lblInfo" runat="server" Text="Label"></asp:Label>
                  </p>

                  <hr/>

                  <strong><i class="fa fa-map-marker margin-r-5"></i> Location</strong>
                      <p  >
                     <asp:Label ID="lblAddress" runat="server" Text="Label"></asp:Label>
                     </p>
                  <hr/>
                         
                  <strong><i class="fa fa-file-text-o margin-r-5"></i> Registration</strong>
                   <br />
                <asp:LinkButton ID="btnregister" runat="server"></asp:LinkButton>
                <hr/>
                        
                  <strong><i class="fa fa-calendar margin-r-5"></i> Add To Calandar</strong>
                   <br /> <br />
                    <asp:LinkButton ID="btnSavetoCalendar" CssClass="btn btn-success " data-toggle="tooltip" title="Save to your calendar" runat="server"><i class="fa fa-save"></i> Save</asp:LinkButton>
                </div>
                      

                                       
                             </div>
                       </div>

            <div class="col-md-6"> 
                            <div class="box box-info">
                                <div class="box-header with-border">
                                    <h4><i class="fa fa-map-marker"></i> Location</h4>
                                    </div>
                                   <div class="box-body">

                                       <div id="LoogleMap" style="width:100%;height:335px;">

                                       </div>

                                       <asp:TextBox ID="txtlat" CssClass="hidden" runat="server"></asp:TextBox>
                                       <asp:TextBox ID="txtlong" CssClass="hidden" runat="server"></asp:TextBox>

                                       <script>
                                        function myMap() {

                                            var lat = $('#<%=txtlat.ClientID%>').val(); 
                                            var long = $('#<%=txtlong.ClientID%>').val();
                                             
                                            var myCenter = new google.maps.LatLng(lat, long);
                                            var mapCanvas = document.getElementById("LoogleMap");
                                            var mapOptions = { center: myCenter, zoom: 15 };
                                            var map = new google.maps.Map(mapCanvas, mapOptions);
                                            var marker = new google.maps.Marker({ position: myCenter });
                                            marker.setMap(map); 
                                        }
                                    </script>
                                     <script src="https://maps.googleapis.com/maps/api/js?key=AIzaSyDZCfCD6PNXY4YzpzVRL4bX1Mx45hoKneE&callback=myMap"></script>

                                       </div>
                             </div>
                       </div>

            <div class="col-md-6"> 
                  <div class="box box-info">
                       <div class="box-header with-border">
                                 <h4><i class="fa fa-file-pdf-o  "></i> Attachments</h4>
                           </div>
                        <div class=" box-body" style="height:300px">
                             <asp:GridView ID="GVAttachment" CssClass="table table-bordered table-hover table-striped" AutoGenerateColumns="false"  runat="server">
                                  <Columns>
                                      <asp:TemplateField HeaderText="Attachments" HeaderStyle-CssClass="hidden" >
                                        <ItemTemplate>
                                           <asp:HyperLink ID="hlFile" runat="server" Font-Size="Medium" NavigateUrl='<%#Eval("FilePath") %>' Target="_blank" ><%#Eval("FileName") %></asp:HyperLink>
                                       </ItemTemplate>
                                      </asp:TemplateField> 
                                  </Columns>
                                  <EmptyDataTemplate>
                                      <h4><i class="fa fa-close"></i> No Attachments Available.</h4>
                                  </EmptyDataTemplate>
                              </asp:GridView>
                        </div>
                      

                                       
                             </div>
                       </div>


               </asp:View>
                
      <%-- -------------------------------------- // Event -------------------------------------- --%>
      




      <%-- -------------------------------------- Registration -------------------------------------- --%>
    

               <asp:View ID="View2" runat="server">
                    
                <div class="box box-info">
                       <div class="box-header with-border">


                           


                           <div class="pull-right">
                                  <asp:Label ID="lblDate" runat="server" Text="Label"></asp:Label>
                               <br />
                               <div id="clocks" style="font-size:medium; font-family:'Lucida Sans', 'Lucida Sans Regular', 'Lucida Grande', 'Lucida Sans Unicode', Geneva, Verdana, sans-serif ; color:forestgreen"></div> 
                           </div>

                                 <h4><i class="fa fa-pencil-square-o"></i> Registration</h4>
                           </div>
                          <div class="box-body">
                             
                              <div class="pull-right"> 
                                  <input id="btnRegisterModal" runat="server"  class="btn btn-info btn-flat" data-toggle="modal" data-target="#RegisterModal" type="button" value="Click to Register" />
                                  <asp:LinkButton ID="btnGoBack"  Cssclass="btn btn-info btn-flat"  runat="server"><i class="fa fa-chevron-circle-left"></i> Go Back</asp:LinkButton>
                              </div>
                             
                              <div class="pull-left">
                                  <dl>
                                      <dt>Maximum No. of Participants &nbsp;&nbsp; <asp:Label ID="lblMaximumParticipants" runat="server" Text="Label"></asp:Label></dt>
                                      <dd></dd>
                                  </dl>
                                  <asp:HiddenField ID="hfDate1" runat="server" />
                                   <asp:HiddenField ID="hfDate2" runat="server" />
                              </div><br /><br />

                          <div class="pull-left">
                                  <p>List of all participants in this event after you register you will no longer see the Register button. If you want to remove your name in the registration table contact the department that hosts the event.</p>
                          </div>
                            <asp:GridView ID="GVparticipants" CssClass="table table-bordered table-hover table-striped" OnRowDataBound="GVparticipants_RowDataBound" AutoGenerateColumns="false"  runat="server">
                                <Columns>
                                     <asp:BoundField DataField="Name" HeaderText="Name" ItemStyle-Font-Size="Medium"  SortExpression="Name" />
                                     <asp:BoundField DataField="Designation" HeaderText="Designation" SortExpression="Designation"  />
                                     <asp:BoundField DataField="Office" HeaderText="Office" SortExpression="Office"  />
                                     <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="Email"  />
                                     <asp:BoundField DataField="Contact" HeaderText="Contact" SortExpression="Contact"  />
                                     <asp:BoundField DataField="DateAdded" HeaderText="Date Register" DataFormatString="{0: MMM dd, yyyy}" SortExpression="Contact"  />
                                     <asp:BoundField DataField="isAttended" HeaderText="Attended" SortExpression="isAttended"  />
                                </Columns>
                            </asp:GridView>

                             </div>
                  </div>
                   


                   <script type="text/javascript" >

                       $("document").ready(function () {
                            
                                   var x = setInterval(function () { 
                                   var datez1 = new Date($('#<%=hfDate1.ClientID%>').val());
                                   var datez2 = new Date($('#<%=hfDate2.ClientID%>').val()); 
                                   var distance = datez2 - datez1; 
                                   var seconds = Math.floor((distance % (1000 * 60)) / 1000); 
                                   var days = Math.floor(distance / (1000 * 60 * 60 * 24));
                                   var hours = Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60));
                                   var minutes = Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60));

                                   document.getElementById("clocks").innerHTML = days + " days " + hours + " hours " + minutes + " minutes " + seconds + "s " + " Remaining";

                                   if (distance < 0) {  clearInterval(x);
                                       document.getElementById("clocks").innerHTML = "EXPIRED";
                                   }
                               }, 1000);

                         });

                           </script>


               </asp:View>


         <%-- -------------------------------------- // Registration -------------------------------------- --%>
   

           </asp:MultiView>


                    </div>
             </div>
       </section>






    
        <div id="RegisterModal" class="modal fade " role="dialog">
            <div class="modal-dialog   ">
                <div class="modal-content">
                        <div class="modal-header" style="background-color:#3498db">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                        <h4 class="modal-title" style="color:white"><i class="fa fa-pencil"></i> Register </h4>
                        </div>
                   <div class="modal-body">
                             <table class="table table-bordered">
                                 <tr>
                                     <td>Name</td>
                                     <td> <asp:Label ID="lblName" runat="server" Text="Label"></asp:Label> </td>
                                 </tr>
                                  <tr>
                                     <td>Designation</td>
                                     <td> <asp:Label ID="lblPosition" runat="server" Text="Label"></asp:Label></td>
                                 </tr>
                                   <tr>
                                     <td>Office</td>
                                     <td><asp:Label ID="lblOffice" runat="server" Text="Label"></asp:Label> </td>
                                 </tr>
                                  <tr>
                                     <td>Email</td>
                                     <td> <asp:Label ID="lblEmail" runat="server" Text="Label"></asp:Label></td>
                                 </tr>
                                   <tr>
                                     <td>Contact</td>
                                     <td><asp:Label ID="lblContact" runat="server" Text="Label"></asp:Label> </td>
                                 </tr>
                                
                                   <tr>
                                     <td>Remarks</td>
                                     <td> <asp:TextBox ID="txtReasons" TextMode="MultiLine" CssClass="form-control "  runat="server"></asp:TextBox></td>
                                 </tr>
                                 
                             </table>  
                       
                     </div>
                  <div class="modal-footer">
                      <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat" Width="150" OnClientClick="return confirm('Are you sure you want to sign-up for this Event?')" runat="server">Save</asp:LinkButton>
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
    <asp:HiddenField ID="hfEmail" runat="server" />
    <asp:HiddenField ID="hfContact" runat="server" /> 
    <asp:HiddenField ID="hfRole" runat="server" />


</asp:Content>

