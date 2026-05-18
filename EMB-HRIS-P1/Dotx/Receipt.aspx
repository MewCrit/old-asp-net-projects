<%@ Page Title="Receipt" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Receipt.aspx.vb" Inherits="Dotx_Receipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('input').iCheck({
                checkboxClass: 'icheckbox_flat-green',
            });
        });
    </script>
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
                <h3 class="box-title"> <i class="fa  fa-reply"></i>  Outgoing</h3>
              </div>
      <div class="box-body">  

           <asp:MultiView ID="MultiView1" runat="server">


               <%-- Display Pending Document in each office --%>

               <asp:View ID="View1" runat="server"> 
                    
                     <p>   Listed below are the documents forwarded BY YOUR OFFICE pending for delivery and receipt </p>

           <div class="col-md-12 ">
               <div class="pull-right ">
                   <asp:LinkButton ID="btnPackahes" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-archive"></i> List of Packages</asp:LinkButton>
               </div>

            <asp:GridView ID="GVForReceipt" CssClass="table table-bordered   table-striped table-hover" Width="100%" runat="server" AutoGenerateColumns="false" >
                 <Columns>
                  <asp:TemplateField>
                      <ItemTemplate>
                          <asp:LinkButton ID="btnSelect" data-toggle="tooltip" title="Select" CommandName="Select" CssClass="btn btn-success btn-xs " OnClick="ck_CheckedChanged" runat="server"  ><i class="fa fa-mouse-pointer "></i></asp:LinkButton>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:BoundField DataField="Office" ItemStyle-Font-Size="Medium"  HeaderText="Office" SortExpression="Office" />
                  <asp:BoundField DataField="ForwardTo" ItemStyle-Font-Size="Medium"  HeaderText="Description" SortExpression="ForwardTo" />
                  <asp:TemplateField HeaderText="Pending"  ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" >
                      <ItemTemplate>
                          <asp:LinkButton ID="btnCount" Enabled="false"    CommandName="Select" Font-Bold="true"  Font-Size="Medium"  runat="server"  ><%#Eval("countdocs") %></asp:LinkButton>
                      </ItemTemplate>
                  </asp:TemplateField>
              </Columns>
                 <EmptyDataTemplate>
                <h5><i class="fa fa-close"></i> No Pending Documents Found.</h5>
            </EmptyDataTemplate>
                
          </asp:GridView>
                </div>


                      </asp:View>




               <%-- Create Package --%>

               <asp:View ID="View2" runat="server">
                   <asp:Label ID="lblOffice" runat="server" Visible="false"  Text="Label"></asp:Label>
                   <p>Listed below the documents routed to selected office for receipt. Tick the applicable documents only then click the “Create Package” button.</p>
               
                 
                    <div class="pull-right ">
                        <table>
                            <tr>
                               <td><asp:LinkButton ID="btnGoBack" CssClass="btn btn-info    btn-flat"   runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton></td>
                                <td> <asp:LinkButton ID="btnClear" CssClass="btn btn-info    btn-flat" runat="server"><i class="fa fa-refresh"></i> Clear</asp:LinkButton></td>
                                <td><asp:LinkButton ID="btnConvertPackage" OnClientClick="return confirm('A Package will be made after this Action, Click yes to Proceed')" CssClass="btn btn-info    btn-flat" runat="server"><i class="fa fa-archive"></i> Create Package</asp:LinkButton></td>
                            </tr>
                        </table>
                   </div>
                <%--   <script src="../plugins/jquery-1.8.3.min.js"></script>--%>
               <%--     <script type="text/javascript">
                        $("[id*=chkHeader]").live("click", function () {
                            var chkHeader = $(this);
                            var grid = $(this).closest("table");
                            $("input[type=checkbox]", grid).each(function () {
                                if (chkHeader.is(":checked")) {
                                    $(this).attr("checked", "checked");
                                    $("td", $(this).closest("tr")).addClass("selected");
                                } else {
                                    $(this).removeAttr("checked");
                                    $("td", $(this).closest("tr")).removeClass("selected");
                                }
                            });
                        });
                        $("[id*=chkRow]").live("click", function () {
                            var grid = $(this).closest("table");
                            var chkHeader = $("[id*=chkHeader]", grid);
                            if (!$(this).is(":checked")) {
                                $("td", $(this).closest("tr")).removeClass("selected");
                                chkHeader.removeAttr("checked");
                            } else {
                                $("td", $(this).closest("tr")).addClass("selected");
                                if ($("[id*=chkRow]", grid).length == $("[id*=chkRow]:checked", grid).length) {
                                    chkHeader.attr("checked", "checked");
                                }
                            }
                        });
                    </script>--%>


      <asp:GridView ID="GVDocuments" CssClass="table table-bordered  table-striped   table-hover" Width="100%" runat="server" AutoGenerateColumns="false" >
              <Columns > 
                   <asp:TemplateField ItemStyle-Width="50" HeaderStyle-Width="50"  >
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
                <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" ItemStyle-Width="150" DataFormatString="{0:MMM dd, yyyy - hh:mm tt}"   />
                     <asp:BoundField DataField="RoutedBy"  ItemStyle-Width="150" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  />
                <asp:BoundField DataField="Guid"  HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " SortExpression="Remarks" /> 
              </Columns>
            <EmptyDataTemplate>
                <h5><i class="fa fa-close"></i> No Documents Found.</h5>
            </EmptyDataTemplate>
           
          </asp:GridView>

                    

               </asp:View>
                


               <%-- List of Packages --%>

               <asp:View ID="View3" runat="server"> 
                   <p>Below the list of packages that were routed to or by your office pending for acceptance. Click the corresponding Package No. to load documents</p>

                   <br />
                   <div class="col-lg-12 ">
                         <div class="col-md-12 ">

                             <div class="pull-right">
                <asp:LinkButton ID="btnBack" Width="150" CssClass="btn btn-info    btn-flat" runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton> 

                             </div>

                   <asp:GridView ID="GVPackage" CssClass="table table-bordered table-striped table-hover  " OnRowDataBound="GVPackage_RowDataBound" DataKeyNames="Guid" AutoGenerateColumns="false"  Width="100%" runat="server">
                       <Columns>
                           <asp:TemplateField ItemStyle-Width="200"  HeaderStyle-Width="200"  >
                               <HeaderTemplate>
                                   <i class="fa fa-archive "></i> Package Number
                               </HeaderTemplate>
                               <ItemTemplate>
                                   <asp:LinkButton ID="btnPackageNumber" CommandName="Select" Font-Size="Medium"  runat="server"><%#Eval("PackageNumber") %></asp:LinkButton>
                               </ItemTemplate>
                           </asp:TemplateField> 
                             <asp:BoundField DataField="DocumentCount" HeaderText="No. of Documents" ItemStyle-Width="150" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"    />
                            <asp:BoundField DataField="Sender" HeaderText="RoutedBy"  />
                            <asp:BoundField DataField="Reciever" HeaderText="Reciever"  /> 
                            <asp:BoundField DataField="OTPConfirm" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="60" HeaderText="Acknowledged"  /> 
                            <asp:BoundField DataField="CreatedDate" HeaderText="Date" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0: MMM dd, yyyy}"  />
                            
                       </Columns>
                           <EmptyDataTemplate>
                <h5><i class="fa fa-close"></i> No Packages Found.</h5>
            </EmptyDataTemplate>
                     
                   </asp:GridView>
                   
                             </div>
                   </div>
               </asp:View>


            

           </asp:MultiView>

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
                </ContentTemplate>
    </asp:UpdatePanel>



</asp:Content>

