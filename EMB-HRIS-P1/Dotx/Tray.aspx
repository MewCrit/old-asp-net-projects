<%@ Page Title="Document Tray" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Tray.aspx.vb" Inherits="Dotx_Tray" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
             

    <div class="box box-info" style="height: 100%">
        <div class="box-body">

                     

                  <h4><i class="fa fa-cart-arrow-down" ></i> Document Tray</h4> 
                      
                 <p>Listed below the documents that were added to the tray, select from the list to print equivalent disposition form or click the clear button. </p>

                 <br />


                 <div class="pull-right ">
                     <table>
                         <tr>
                            <td> <asp:LinkButton ID="btnPrint" CssClass="btn btn btn-info btn-flat" runat="server"><i class="fa fa-print"></i> Print Disposition Form</asp:LinkButton></td>
                            <td> <asp:LinkButton ID="btnClearTray" OnClientClick="return confirm('Are you sure you want to clear your tray?')" CssClass="btn btn btn-info btn-flat" runat="server"><i class="fa fa-refresh"></i> Clear</asp:LinkButton></td>
                         </tr>
                     </table>

                 </div>

                 <div class="pull-left ">
                     <asp:Label ID="lblDocumentNo" Font-Size="Medium"  runat="server" Text="Label"></asp:Label>
                 </div>

                 <asp:GridView ID="GVTray" CssClass="table table-bordered table-striped table-hover" AutoGenerateColumns="false" OnRowCommand="GVTray_RowCommand" DataKeyNames="TrackNumber"  Width="100%" runat="server">
                     <Columns>
                        
                          <asp:TemplateField  ItemStyle-Width="50">
                              <HeaderTemplate>
                                  <asp:CheckBox ID="ckHeader"  OnCheckedChanged="ck_CheckedChanged"  AutoPostBack="true" runat="server" />  
                              </HeaderTemplate>
                              <ItemTemplate>
                                  <asp:CheckBox ID="chkRow" runat="server" />
                              </ItemTemplate>
                          </asp:TemplateField>
                           <asp:TemplateField HeaderText="Document Number" ItemStyle-Width="150">
                              <ItemTemplate>
                                  <asp:LinkButton ID="btnDotxNumber"  ForeColor="Blue" Font-Size="Medium"   CommandName="Select" runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                              </ItemTemplate>
                          </asp:TemplateField>
                          <asp:BoundField DataField="Office" HeaderText="Forward To" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="100" SortExpression="Office" />
                          <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-Width="480" SortExpression="Subject" />
                          <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" ItemStyle-Width="150" DataFormatString="{0:MMM dd, yyyy - hh:mm tt}"   />
                          <asp:BoundField DataField="Guid"  HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " SortExpression="Remarks" />
                          <asp:TemplateField HeaderText="Remove" ItemStyle-Width="50">
                              <ItemTemplate>
                                  <asp:LinkButton ID="btnRemove" Font-Bold="true" data-toggle="tooltip" title="Remove From Tray" CommandArgument='<%#Eval("Guid") %>' OnClientClick="return confirm('Are you sure you want to remove this from your tray?')"  CommandName="Remove" CssClass="btn btn-xs btn-danger" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                              </ItemTemplate>
                          </asp:TemplateField>
                      </Columns>
                     
                 </asp:GridView>


        </div>
    </div>
             

    <div id="myModal2" class="modal fade " role="dialog">
        <div class="modal-dialog  ">
            <div class="modal-content">
                <div class="modal-header" runat="server" id="nothead">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color: white"><i class="fa fa-bell-o"></i> System Notification</h4>
                </div>
                <div class="modal-body">
                    <asp:Label ID="lblMessages" Font-Size="Large" runat="server" Text="Label"></asp:Label>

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
        //$(document).ready(function () {
        //    $('input').iCheck({
        //        checkboxClass: 'icheckbox_flat-green', 
        //    });
        //});
    </script>

    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



          </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

