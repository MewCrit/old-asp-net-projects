<%@ Page Title="" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Action.aspx.vb" Inherits="Dotx_Action" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     
      <div class="box box-default"  style="height:100%"> 
              <div class="box-header with-border">  
                <h3 class="box-title"><i class="fa  fa-list"></i> FOR ACTION</h3>
              </div>
              <div class="box-body">
            

          <asp:MultiView ID="MultiView1" runat="server">


              <%-- Document Pending in Tray --%>
              <asp:View ID="View1" runat="server">
                        <p>  Listed below the documents that were added to the tray. You can tick the corresponding box and select appropriate action below</p>

                  <div class="pull-right ">
                      <table>
                          <tr>
                                 <td> <asp:LinkButton ID="btnClear" CssClass="btn-default btn btn-sm btn-flat" OnClientClick="return confirm('Using this Action will remove all the documents on this tray. Click OK to continue.')" runat="server"><i class="fa fa-refresh"></i> Clear </asp:LinkButton></td>
                                 <td><asp:LinkButton ID="btnPrint" CssClass="btn-default btn btn-sm btn-flat" runat="server"><i class="fa fa-print"></i> Print Disposition Form </asp:LinkButton></td> 
                           </tr>
                      </table>
                  </div>


                  <div class="pull-left">
                      <asp:Label ID="lblPendingDocument" Font-Size="Medium"  runat="server" Text="Label"></asp:Label><br />
                      
                  <asp:DropDownList ID="FilterControlNumber" CssClass="form-control " AutoPostBack="true"  runat="server"></asp:DropDownList>

                  </div>



                  <asp:GridView ID="GVPendingDocument" AutoGenerateColumns="false"  DataKeyNames="TrackNumber" OnRowCommand="GVPendingDocument_RowCommand" CssClass="table table-bordered table-striped table-hover " Width="100%" runat="server">
                      <Columns>
                           <asp:TemplateField  >
                              <ItemTemplate>
                                  <%# Container.DataItemIndex + 1 %>.
                              </ItemTemplate>
                          </asp:TemplateField>
                          <asp:TemplateField  >
                              <HeaderTemplate>
                                  <asp:CheckBox ID="ck" runat="server" /> Select
                              </HeaderTemplate>
                              <ItemTemplate>
                                  <asp:CheckBox ID="ck1" runat="server" />
                              </ItemTemplate>
                          </asp:TemplateField>
                           <asp:TemplateField HeaderText="Document Number">
                              <ItemTemplate>
                                  <asp:LinkButton ID="btnDotxNumber" Font-Bold="true"  CommandName="Select" runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                              </ItemTemplate>
                          </asp:TemplateField>
<%--                              <asp:BoundField DataField="Office" HeaderText="Forward To" SortExpression="Office" />--%>
                          <asp:BoundField DataField="Subject" HeaderText="Subject" SortExpression="Subject" />
                           <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" DataFormatString="{0:MMMM dd, yyyy - hh:mm tt}" SortExpression="Remarks" />
                            <asp:BoundField DataField="Guid"  HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " SortExpression="Remarks" />
                           <asp:TemplateField HeaderText="Remove">
                              <ItemTemplate>
                                  <asp:LinkButton ID="btnRemove" Font-Bold="true" data-toggle="tooltip" title="Remove From Tray" CommandArgument='<%#Eval("Guid") %>' OnClientClick="return confirm('Are you sure you want to remove this from your tray?')"  CommandName="Remove" CssClass="btn btn-xs btn-danger" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                              </ItemTemplate>
                          </asp:TemplateField>
                        </Columns>

                  </asp:GridView>





              </asp:View>
              <%-- / Document Pending in Tray --%>


             

              <%-- Disposition Form --%>
              <asp:View ID="View2" runat="server">
                  <div class="pull-right ">
                      <table>
                          <tr>
                              <td> <asp:LinkButton ID="btnPrintNow" CssClass="btn btn-sm btn-default btn-flat" OnClientClick = "return PrintPanel();" runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton></td>
                                <td> <asp:LinkButton ID="btnGoBack" CssClass="btn btn-sm btn-default btn-flat" runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton></td>
                          </tr>
                      </table>
                  </div>
                  <br /><hr />
                  <div class="col-lg-12 ">

                <script type = "text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=PanelPrint.ClientID %>");
            var printWindow = window.open('', '', 'height=900%,width=1000%');
            printWindow.document.write('<html><head><title>EMB DOTX v6 - Dispotion Form</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
        }
    </script> 
              <asp:Panel ID="PanelPrint" runat="server">
                  <div style="font-family:Times New Roman, Verdana, Tahoma, Arial; font-weight:bold; text-align:center; font-size:12pt;    " >
                            ENVIRONMENTAL MANAGEMENT BUREAU 
                            <div style="padding:5px;">
                            DISPOSITION FORM
                                </div>
                            </div>
                     <br />

                   

                  <table style="width:100%;vertical-align:top; border:Solid 1px Black;  font-size:10pt; " cellpadding="3" cellspacing="0"  border="1">
                          <tr>
                             <td style=" border-right:Solid 1px Black; height:30px; vertical-align:top; ">Subject:</td>
                               <td style="vertical-align:top; "  colspan="3"  >
                                  <asp:Label ID="Subject" Font-Bold="true"   runat="server" Text=""></asp:Label></td>
                           </tr>
                             <tr>
                                <td style="width:10%;" >Document Date:</td>
                                    <td style="width:25%;"  >
                                        <asp:Label ID="DocumentDate" Font-Bold="true"  runat="server" Text=""></asp:Label>
                                    </td>

                                    <td style="width:25%;" >
                                    Document No:  
                                    </td>
                                    <td style="width:25%;" >
                                        <asp:Label ID="DocumentNo"  Font-Bold="true"  runat="server" Text=""></asp:Label>
                                        </td>
                                </tr>


                                    <tr>
                                        <td style="width:15%;">To/For</td>
                                        <td >Remarks</td>
                                        <td style="width:10%;">From</td>
                                        <td style="width:10%;">Date</td>

                                    </tr>
                                <tr>
                                    <td colspan="4" style="height:6.5in; vertical-align :top;">
                                        <br />
                                          <asp:Table ID="tblRouting" CellSpacing="0" CellPadding="5"  Width="100%" runat="server" >
                                            </asp:Table>  
                                        <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
                                    </td>

                                </tr>

                                    <tr>
                                        <td  style="vertical-align:top;  " colspan="4" >
                    
                        <table width="50%" cellspacing="0" cellpadding="0" >
                            <tr>
                                <td style=" font-weight:bold; " colspan="2" >Action Taken/Status</td>
                            </tr>
 
                            <tr>
                                <td>  A.  For approval/signature			  </td>
                                 <td>F.  For Compliance</td>
                            </tr>

                            <tr>
                                <td>    B.  For appropriate action			  
                        </td>
                                 <td>G. Please prepare reply</td>
                            </tr>

                            <tr>
                                <td>C.  For notation/comments			  </td>
                                <td>H. Please note and return</td>
                            </tr>
                            <tr>
                                <td>D.  For recommendation			  </td>
                                <td>I. Please file</td>
                            </tr>
                            <tr>
                                <td>  E.  For information			  
                        </td>
                                <td>J. RUSH/URGENT</td>
                            </tr>
                            <tr>
                                <td>
                                &nbsp;
                                </td>
                            </tr>

</table> 
    

                </td>
              
            </tr>
    </table>

                </asp:Panel>
                   </div>

              </asp:View>
              <%-- / Disposition Form --%>



            

          </asp:MultiView>


              
              </div>
          </div>
       <div id="myModal" class="modal fade " role="dialog">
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
        </script>

      
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



</asp:Content>

