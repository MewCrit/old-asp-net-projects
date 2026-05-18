<%@ Page Title="" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="ViewPackage.aspx.vb" Inherits="Dotx_ViewPackage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <div class="box box-info"  style="height:100%">
      <div class="box-body">
          <br />

          <div class="pull-right">
              <asp:Label ID="lblDate" runat="server" Font-Size="Medium" Text=""></asp:Label> 
          </div>

          <asp:Label ID="DotxNo" runat="server" Font-Size="X-Large" Text="Label" /><br />
          <p>Below the list of documents contained in this package. You can provide the package no to the receiving officer for acknowledgement using other device or click confirm receipt button.</p>
          <asp:Label ID="lblGuid" runat="server" Visible="false"  Text="Label"></asp:Label>
          <asp:Label ID="Label1" runat="server" Visible="false" Text="Label"></asp:Label>

            
           <asp:GridView ID="GVDocuments" CssClass="table table-bordered table-striped  table-hover" OnRowCommand="GVDocuments_RowCommand" OnRowDataBound="GVDocuments_RowDataBound" Width="100%" DataKeyNames="gx" runat="server" AutoGenerateColumns="false" >
              <Columns >  
                <asp:TemplateField  ItemStyle-Width="200" HeaderStyle-Width="200" HeaderText="Document Number"  > 
                    <ItemTemplate >
                        <asp:LinkButton ID="btnTrakNumber"    CommandName="Select" Font-Size="Medium" Font-Bold="true"   runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                    </ItemTemplate>
               </asp:TemplateField>
                <asp:BoundField DataField="Office" HeaderText="Forward To" ItemStyle-HorizontalAlign="Center"    ItemStyle-Width="100" SortExpression="Office" />
                <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-Width="480" SortExpression="Subject" />
                <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" ItemStyle-Width="150" DataFormatString="{0:MMMM dd, yyyy - hh:mm tt}"   />
                <asp:BoundField DataField="Guid"  HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " SortExpression="Remarks" /> 
                    <asp:TemplateField  ItemStyle-Width="50"> 
                          <ItemTemplate>
                             <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("Guid") %>'  OnClientClick="return confirm('Are you sure you want to remove this Document?')" CommandName="TakeOut" data-toggle="tooltip" title="Remove from Package"   runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                          </ItemTemplate>
                    </asp:TemplateField>
              </Columns>
         
          </asp:GridView> 

          <div class="pull-right ">
              <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat btn-sm" OnClientClick="return confirm('Are you sure you want to Delete this Package?')" Width="150" runat="server"><i class="fa fa-trash-o "></i> Delete Package</asp:LinkButton>
          </div>
          <div class="pull-left ">
                <asp:Label ID="lblAcknowlede"  ForeColor="#95a5a6"  runat="server" Text=""></asp:Label>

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


     <script type="text/javascript">
        function openModal() {
            $('#myModal2').modal('show');
        }
         </script>




     <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

</asp:Content>

