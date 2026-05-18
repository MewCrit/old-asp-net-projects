<%@ Page Title="Acknowledgement" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" EnableEventValidation="true" CodeFile="Acknowledgement.aspx.vb" Inherits="Dotx_Acknowledgement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server"> 

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



    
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
        <ContentTemplate> 

    <div class="box box-info"  style="height:100%">

          <div class="box-header with-border">
                <h3 class="box-title">   <i class="fa fa-share"></i>  Incoming</h3>
              </div>
      
      <div class="box-body">
     

          <div class="pull-right">
              <table>
                  <tr>
                      <td><asp:LinkButton ID="btnDocument" Width="150" CssClass="btn btn btn-info btn-flat" runat="server"><i class="fa fa-file-o"></i> Documents</asp:LinkButton></td>
                      <td><asp:LinkButton ID="btnPackage" Width="150" CssClass="btn btn btn-info btn-flat " runat="server"><i class="fa fa-archive"></i> Package</asp:LinkButton></td>
                      <td><a href="Logbook.aspx" style="width:150px" class="btn hidden btn btn-info btn-flat "> <i class="fa fa-book"></i> Log book </a></td>
                   
                  </tr>
              </table>
          </div>
       <div class="col-md-12">

     
        <asp:MultiView ID="MultiView1" runat="server">


             
            <%-- Document --%>
            <asp:View ID="View1" runat="server"> 
                 
                <br />
           
                <p>Listed below are the documents forwarded TO YOUR OFFICE pending for delivery and receipt</p>
                    <div class="pull-left">
                    <asp:LinkButton ID="btnSave" CssClass="btn btn-info btn-flat" OnClientClick="return confirm('Are you sure you want to Acknowlwdge the selected Documents?')" runat="server"><i class="fa fa-check "></i> Acknowledge</asp:LinkButton>
                </div>
                <asp:GridView ID="GVDocument" CssClass="table table-bordered table-striped table-hover" DataKeyNames="Guid" Width="100%" runat="server" AutoGenerateColumns="false">

                    <Columns>   
                            <asp:TemplateField>
                                    <HeaderTemplate>
                                  <asp:CheckBox ID="chkHeader" AutoPostBack="true" OnCheckedChanged="ck_CheckedChanged" runat="server" />  
                              </HeaderTemplate>
                              <ItemTemplate>
                                  <asp:CheckBox ID="chkRow" runat="server" />
                              </ItemTemplate>
                          </asp:TemplateField>
                          
                            <asp:BoundField DataField="TrackNumber" HeaderText="TrackNumber" ItemStyle-Width="150" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="Blue"  SortExpression="TrackNumber" />
                            <asp:BoundField DataField="Office" HeaderText="Forward To" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="100" SortExpression="Office" />
                            <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-Width="480" SortExpression="Subject" />
                            <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" ItemStyle-Width="150" DataFormatString="{0:MMMM dd, yyyy - hh:mm tt}"   />
                            <asp:BoundField DataField="RoutedBy"  ItemStyle-Width="150" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  />
                            <asp:BoundField DataField="Guid"  HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " SortExpression="Remarks" /> 
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" >
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnAcknowledgement" CssClass="badge bg-green" data-toggle="tooltip" title="Acknowledge Document"   CommandName="Select"  runat="server">Acknowledge</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                    </Columns> 

                         <EmptyDataTemplate>
                                <h5><i class="fa fa-close"></i> No Pending Documents Found.</h5>
                         </EmptyDataTemplate>
               
                </asp:GridView>

            </asp:View>


            <%-- Package --%>
            <asp:View ID="View2" runat="server">

                <br />
                <p>List of Pending Packages</p>

                <div class="pull-left">
                    <asp:LinkButton ID="btnAcknowledgePackage" CssClass="btn btn-info btn-flat" OnClientClick="return confirm('Are you sure you want to Acknowledge the selected packages?')"  runat="server"><i class="fa fa-check "></i> Acknowledge</asp:LinkButton>
                </div>
                   <asp:GridView ID="GVPackage" CssClass="table table-bordered table-striped table-hover  "   OnRowDataBound="GVPackage_RowDataBound"  OnRowCommand="GVPackage_RowCommand"  DataKeyNames="Guid" AutoGenerateColumns="false"  Width="100%" runat="server">
                       <Columns>
                              <asp:TemplateField>
                                    <HeaderTemplate>
                                  <asp:CheckBox ID="chkHeader1" AutoPostBack="true" OnCheckedChanged="ck_CheckedChanged1" runat="server" />  
                              </HeaderTemplate>
                              <ItemTemplate>
                                  <asp:CheckBox ID="chkRow1" runat="server" />
                              </ItemTemplate>
                          </asp:TemplateField>
                           <asp:TemplateField ItemStyle-Width="200"  HeaderStyle-Width="200"  >
                               <HeaderTemplate>
                                   <i class="fa fa-archive "></i> Package Number
                               </HeaderTemplate>
                               <ItemTemplate>
                                   <asp:LinkButton ID="btnPackageNumber"  Font-Size="Medium"  CommandName="Select"  runat="server"><%#Eval("PackageNumber") %></asp:LinkButton>
                               </ItemTemplate>
                           </asp:TemplateField> 
                           <asp:BoundField DataField="DocumentCount" HeaderText="No. of Documents" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="Tomato"  ItemStyle-Width="150" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"    />
                           <asp:BoundField DataField="Sender" HeaderText="RoutedBy"  />
                           <asp:BoundField DataField="Reciever" HeaderText="Reciever"  /> 
                           <asp:BoundField DataField="OTP" ItemStyle-ForeColor="#0000ff" ItemStyle-CssClass="hidden "  HeaderStyle-CssClass="hidden" ItemStyle-Font-Bold="true"  ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="170" HeaderStyle-Width="140"  HeaderText="One Time Password"  /> 
                           <asp:BoundField DataField="OTPConfirm" ItemStyle-HorizontalAlign="Center" HeaderText="Acknowledged"  /> 
                           <asp:BoundField DataField="CreatedDate" HeaderText="Date" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="140"   DataFormatString="{0: MMM dd, yyyy}"  />
                           <asp:BoundField DataField="AcknowledgeDate" HeaderText="Acknowledge Date" ItemStyle-Width="140" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0: MMM dd, yyyy}"  />
                             <asp:BoundField DataField="Guid"   HeaderStyle-CssClass="hidden " ItemStyle-CssClass="hidden" />

                              <asp:TemplateField ItemStyle-HorizontalAlign="Center" >
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnAcknowledgement" CssClass="badge bg-green" data-toggle="tooltip" CommandName="Package" title="Acknowledge Package" CommandArgument='<%#Eval("Guid") %>' runat="server">Acknowledge</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                       </Columns>
                           <EmptyDataTemplate>
                <h5><i class="fa fa-close"></i> No Packages Found.</h5>
            </EmptyDataTemplate>
                      
                   </asp:GridView>
                   


            </asp:View>



           


        </asp:MultiView>

            </div>

        
          </div>
        
        </div>



            <%-- ***************************** Acknowledgement ***************************** --%>
                   
             <div id="AcknowledgeDocumentModal" class="modal fade " role="dialog">
                         <div class="modal-dialog  "> 
                                <div class="modal-content">
                                  <div class="modal-header" style="background-color:#3498db;"  runat="server" id="Div1">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white " ><i class="fa fa-pencil"></i> Acknowledgement</h4>
                                  </div>
                                  <div class="modal-body"> 
                                    <asp:Label ID="lblGuid" Font-Size="Large" Visible="false"   runat="server" Text="Label"></asp:Label>
                                     
                                      
                                       <asp:TextBox ID="txtAcknowledge" style="text-align:center " Visible="false" CssClass="form-control" placeholder="Type your Name" runat="server"></asp:TextBox>
                                       
                                      <br />

                                      <div style="text-align:center ">
                                          <asp:LinkButton ID="btnSubmit" OnClientClick="return confirm('Are you sure you want to Acknowledge this Document.')" CssClass="btn btn-success  btn-flat" Width="150" runat="server"><i class="fa fa-pencil "></i> Acknowledge </asp:LinkButton>
                                      </div>

                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div> 
                            </div>
                      </div>

            <%-- ***************************** // Acknowledgement ***************************** --%>





             <%-- *****************************  Acknowledgement Package ***************************** --%>
               <div id="AcknowledgePackageModal" class="modal fade " role="dialog">
                         <div class="modal-dialog modal-lg "> 
                                <div class="modal-content">
                                  <div class="modal-header" style="background-color:#3498db;"  runat="server" id="Div2">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white " ><i class="fa fa-archive"></i> Acknowledge Package</h4>
                                  </div>
                                  <div class="modal-body"> 
                                      
                                      <asp:HiddenField ID="packageGuid" runat="server" />
                                         <asp:HiddenField ID="otphidden" runat="server" />

                                   <asp:Label ID="lblPackageNumber" Font-Size="Large"  Font-Bold="true"    runat="server" Text="Label"></asp:Label>
                                      
                                      <p><i class="fa fa-list "></i>  List of Documents inside this package.</p>
                                      <asp:GridView ID="GVPacDoc" CssClass="table table-bordered table-hover table-striped" AutoGenerateColumns="false"  Width="100%" runat="server">
                                          <Columns>
                                            <asp:BoundField DataField="TrackNumber" HeaderText="TrackNumber" ItemStyle-HorizontalAlign="Center" ItemStyle-ForeColor="Blue"  ItemStyle-Font-Size="Medium"    SortExpression="Office" />
                                            <asp:BoundField DataField="Office" HeaderText="Forward To" ItemStyle-HorizontalAlign="Center"    ItemStyle-Width="100" SortExpression="Office" />
                                            <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-Width="480" SortExpression="Subject" />
                                            <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" ItemStyle-Width="150" DataFormatString="{0:MMMM dd, yyyy - hh:mm tt}"   />
                                          </Columns>
                                      </asp:GridView>


                                       
                                        
                                     <br />
                                      <div style="text-align:center ">
                                          <asp:LinkButton ID="btnAcknowledge" OnClientClick="return confirm('Are you sure you want to Acknowledge this Package.')" CssClass="btn btn-success  btn-flat" Width="150" runat="server"><i class="fa fa-pencil "></i> Acknowledge </asp:LinkButton>
                                      </div>

                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div> 
                            </div>
                      </div>


            <%-- *****************************  Acknowledgement Package ***************************** --%>

        

                   <div id="NotficationModal" class="modal fade " role="dialog">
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
            $('#NotficationModal').modal('show');
        } function openModal1() {
            $('#AcknowledgeDocumentModal').modal('show');
        }
        function openModal2() {
            $('#AcknowledgePackageModal').modal('show');
        }
     </script>

     

  
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />
       
            
             </ContentTemplate>  
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSubmit"   />
            <asp:PostBackTrigger ControlID="btnAcknowledge" />
        </Triggers>
    </asp:UpdatePanel>


</asp:Content>

