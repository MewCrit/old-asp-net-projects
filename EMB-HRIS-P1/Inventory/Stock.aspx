<%@ Page Title="Stock Inventory" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="Stock.aspx.vb" Inherits="Inventory_Stock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    
    <section class="content">  
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info ">
                        <div class="box-header with-border"> 
                            <h4><i class="fa fa-file-o"></i> Stock Inventory</h4>
                            </div>

                            <div class="box-body pad table-responsive"> 
                                <asp:MultiView ID="MultiView1" runat="server">

                                    <%-- Viewer  --%>

                                    <asp:View ID="View1" runat="server">

                                        <p>List of stock for the client to request an order.</p>
                                        <br />
                                        <div class="pull-right">

                                            <table>
                                                <tr>
                                                    <td> <asp:LinkButton ID="btnSearch1" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                                    <td><asp:TextBox ID="txtSearch1" placeholder="Search.." CssClass="form-control " runat="server"></asp:TextBox></td>
                                                </tr>
                                            </table>
                                            
                                        </div>

                                        <div class="pull-left ">
                                            <asp:LinkButton ID="btnMyStock" CssClass="btn btn-flat btn-info" runat="server"><i class="fa fa-file-text-o "></i> List of Requests</asp:LinkButton>
                                        </div>

                                          <asp:GridView ID="GVStockRequest" CssClass="table table-bordered table-hover" DataKeyNames="Guid"    AutoGenerateColumns="false"  Width="100%" runat="server">
                                                  <Columns>
                                                      <asp:TemplateField>
                                                          <ItemTemplate >
                                                              <asp:Image ID="imgProduct" CssClass="img-circle img-lg img-bordered" Height="70" Width="80" ImageUrl='<%#Eval("FilePath") %>' runat="server" />
                                                              <asp:Label ID="lblFileSize" CssClass="hidden" runat="server" Text="Label"></asp:Label>
                                                          </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <asp:BoundField DataField="Product" HeaderText="Product" SortExpression="Product" />
                                                      <asp:BoundField DataField="StockCode" HeaderText="Stock Code" SortExpression="StockCode" />
                                                      <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Description" />
                                                      <asp:BoundField DataField="Unit" HeaderText="Unit" SortExpression="Unit" />
                                                      <asp:BoundField DataField="CreatedBy" HeaderText="Created By"   SortExpression="CreatedBy" />
                                                      <asp:BoundField DataField="CreatedDate" HeaderText="CreatedDate" DataFormatString="{0:MMM dd, yyyy}" SortExpression="CreatedDate" />
                                                  <asp:TemplateField HeaderText="Request">
                                                          <ItemTemplate  >
                                                              <asp:LinkButton ID="btnRequest" CommandName="Select" CssClass="btn btn-info btn-xs" data-toggle="tooltip" title="Request" runat="server"><i class="fa fa-edit "></i></asp:LinkButton>
                                                          </ItemTemplate>
                                                      </asp:TemplateField>
                                                  </Columns>
                                              </asp:GridView> 






                                    </asp:View> 

                                    <%-- // Viewer  --%>


                                    <%-- Admin --%>

                                      <asp:View ID="View2" runat="server">

                                          <p>Display list of all stock inventory from property.</p>

                                        
                                          <div class="pull-right">
                                              <asp:Panel ID="Panel1" DefaultButton="Button1" runat="server">
                                              <table>
                                                  <tr>
                                                      <td> <asp:LinkButton Id="btnSearchStock" CssClass="btn btn-info btn-flat" runat="server" ><i class="fa fa-search"></i> </asp:LinkButton></td>
                                                      <td> <asp:TextBox ID="txtSearchStock" placeholder="Search Item" CssClass="form-control " runat="server"></asp:TextBox></td>
                                                  </tr>
                                                  
                                              </table>
                                                  <asp:Button ID="Button1" CssClass="hidden" runat="server" Text="Button" />
                                              </asp:Panel>
                                          </div>
                                          <a href="NewStock.aspx" class="btn btn-info btn-flat"><i class="fa fa-plus"></i> Add Product</a>
                                           <asp:LinkButton Id="btnListRequest" CssClass="btn btn-info btn-flat" runat="server" ><i class="fa  fa-list"></i> List of Request</asp:LinkButton>


                                          <div>
                                              <asp:GridView ID="GvStockCards" CssClass="table table-bordered table-striped table-hover" DataKeyNames="Guid" OnRowCommand="GvStockCards_RowCommand" AutoGenerateColumns="false"  Width="100%" runat="server">
                                                  <Columns>
                                                      <asp:TemplateField>
                                                          <ItemTemplate >
                                                              <asp:ImageButton ID="imgProduct" CssClass="img-circle img-lg img-bordered" Height="70" Width="80" ImageUrl='<%#Eval("FilePath") %>' runat="server" />
                                                              <asp:Label ID="lblFileSize" CssClass="hidden" runat="server" Text="Label"></asp:Label>
                                                          </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <asp:BoundField DataField="Product" HeaderText="Product" SortExpression="Product" />
                                                      <asp:BoundField DataField="StockCode" HeaderText="Stock Code" SortExpression="StockCode" />
                                                        <asp:BoundField DataField="Amount" HeaderText="Amount" SortExpression="Amount" DataFormatString="{0:N}" />
                                                     <asp:BoundField DataField="Description" HeaderText="Description" SortExpression="Description" />
                                                      <asp:BoundField DataField="Unit" HeaderText="Unit" SortExpression="Unit" />
                                                      <asp:BoundField DataField="CreatedBy" HeaderText="Created By"   SortExpression="CreatedBy" />
                                                      <asp:BoundField DataField="CreatedDate" HeaderText="CreatedDate" DataFormatString="{0:MMM dd, yyyy}" SortExpression="CreatedDate" />
                                                  <asp:TemplateField HeaderText="Actions">
                                                          <ItemTemplate  >
                                                              <asp:LinkButton ID="btnEdit" CommandName="Select" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Item Details" runat="server"><i class="fa fa-search "></i></asp:LinkButton>
                                                           </ItemTemplate>
                                                      </asp:TemplateField>
                                                  </Columns>
                                              </asp:GridView> 
                                          </div>


                                      </asp:View>

                                    <%-- // Admin --%>


                                    <%-- List of Request --%>

                                    <asp:View ID="View3" runat="server" >


                                        <div class="pull-right ">
                                            <asp:LinkButton ID="btnBack1" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-chevron-circle-left"></i> Go Back</asp:LinkButton>
                                        </div>

                                        <p> List of client requests for you to approve or disapproved.</p>
                                        <br />
                                        <div class="pull-right ">
                                            <table>
                                                <tr>
                                                    <td> <asp:LinkButton ID="btnSearchRequest" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                                    <td> <asp:TextBox ID="txtSearchRequest" CssClass="form-control " placeholder="Search Name" runat="server"></asp:TextBox></td>
                                                </tr>
                                            </table>
                                        </div>
                                        <div class="pull-left ">
                                            <asp:LinkButton ID="btnEditTransact" CssClass="btn btn-info btn-flat" data-toggle="tooltip" title="Edit Quantity" runat="server"><i class="fa fa-edit"></i> Edit</asp:LinkButton>
                                        </div>
                                         
                                        <asp:GridView ID="GVRequestList" CssClass="table table-bordered table-striped" Width="100%" AllowPaging="true" PageSize="50"  OnPageIndexChanging="GVRequestList_PageIndexChanging"  OnRowCommand="GVRequestList_RowCommand" AutoGenerateColumns="false" OnRowDataBound="GVMyRequestList_RowDataBound"  runat="server">
                                            <Columns>
                                               <asp:BoundField DataField="Product" HeaderText="Product" ItemStyle-Font-Bold="true" SortExpression ="Product" />
                                               <asp:BoundField DataField="StockCode" HeaderText="Stock Code" SortExpression ="StockCode" />
                                               <asp:TemplateField HeaderText="Quantity">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="Quantity" Text='<%#Eval("Qty") %>' TextMode="Number" Width="90"   runat="server" CssClass="form-control" />
                                                    </ItemTemplate>
                                               </asp:TemplateField>  
                                               <asp:BoundField DataField="Remarks" HeaderText="Remarks" SortExpression ="Remarks" />
                                               <asp:BoundField DataField="Accepted" HeaderText="Approved" SortExpression ="Accepted" />
                                               <asp:BoundField DataField="RequestedBy" HeaderText="Requested By" SortExpression ="RequestedBy" />
                                               <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" DataFormatString="{0: MMM dd, yyyy}" SortExpression ="RequestedBy" />
                                               <asp:BoundField DataField="Guid" HeaderText="Guid" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression ="Guid" />
                                               <asp:TemplateField HeaderText="Take Action">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnApproved" CssClass="btn btn-primary btn-xs" CommandName="Select" CommandArgument='<%#Eval("Guid") %>'  data-toggle="tooltip" title="Take Action: Approve / Disapprove" runat="server"><i class="fa fa-refresh "></i></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    


                                    </asp:View>


                                   <%-- // List of Request --%>


                                    <asp:View ID="View4" runat="server">

                                        <p> <asp:Label ID="lblMyOffice" runat="server" Text="Label"></asp:Label>  </p>


                                        <div class="pull-right ">
                                            <table>
                                                <tr>
                                                    <td><asp:LinkButton ID="btnSearchMyRequest" CssClass="btn btn-flat btn-info" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                                    <td><asp:TextBox ID="txtSearchMyRequest" CssClass="form-control" runat="server"></asp:TextBox></td>
                                                </tr>
                                            </table>
                                        </div>
                                        <asp:GridView ID="GVMyRequestList" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" OnRowDataBound="GVMyRequestList_RowDataBound"  Width="100%" runat="server">
                                            <Columns>
                                               <asp:BoundField DataField="Product" HeaderText="Product" ItemStyle-Font-Bold="true" SortExpression ="Product" />
                                               <asp:BoundField DataField="StockCode" HeaderText="Stock Code" SortExpression ="StockCode" />
                                               <asp:BoundField DataField="Qty" HeaderText="Quantity" SortExpression ="Product" />
                                               <asp:BoundField DataField="Remarks" HeaderText="Remarks" SortExpression ="Remarks" />
                                               <asp:BoundField DataField="Accepted" HeaderText="Approved" SortExpression ="Accepted" />
                                               <asp:BoundField DataField="RequestedBy" HeaderText="Requested By" SortExpression ="RequestedBy" />
                                               <asp:BoundField DataField="CreatedDate" HeaderText="Created Date" DataFormatString="{0: MMM dd, yyyy}" SortExpression ="RequestedBy" />
                                           </Columns>
                                        </asp:GridView> 
                                    </asp:View>



                            

                                   <%-- //   Transaction List --%>

                            
                                </asp:MultiView>

                      
                             </div>

                        </div>
                    </div>
                </div>
        </section>

   



    <%-- ************************************** Notification Modal **************************************  --%>

    <div id="NotificationModal" class="modal fade " role="dialog">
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

    <%-- ************************************** // Notification Modal **************************************  --%>




    

    
      <%-- ************************************** Request Modal **************************************  --%>

    <div id="RequestModal" class="modal fade " role="dialog">
              <div class="modal-dialog  ">
                    <div class="modal-content">
                          <div class="modal-header" style="background-color:#9b59b6">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-edit"></i> Request</h4>
                             </div>
                        <div class="modal-body">
                            <asp:Label ID="lblStockGuid" CssClass="hidden"  runat="server" Text="Label"></asp:Label>
                              <asp:Label ID="lblStockCode" CssClass="hidden"  runat="server" Text="Label"></asp:Label>
                            <p>Submit a Request to Property Section </p>
                             
                           <br />
                            <table width="100%" class="table table-bordered ">
                                <tr>
                                    <td colspan="6"><b>Quantity</b></td>
                                    <td colspan="6"> <asp:TextBox ID="StockQuantity" CssClass="form-control" TextMode ="Number"  runat="server"></asp:TextBox></td>

                                </tr>
                                
                                  <tr>
                                    <td colspan="6"><b>Employee No</b></td>
                                    <td colspan="6"> <asp:TextBox ID="StockEmployeeNo" CssClass="form-control"   runat="server"></asp:TextBox></td>

                                </tr>
                                
                                <tr>
                                    <td colspan="12"><b>Remarks / Reasons</b> <br />
                                        <asp:TextBox ID="StockRemarks" CssClass="form-control" Height="150" TextMode="MultiLine" runat="server" ></asp:TextBox>
                                    </td> 
                                </tr>
                            </table>


                           
                        </div>
                         <div class="modal-footer">

                             <asp:LinkButton ID="btnSaveRequest" CssClass="btn btn-success btn-flat" Width="150" runat="server">Save</asp:LinkButton>
                          </div>
                       </div>
                   </div>
              </div>

      <%-- ************************************** // Request Modal **************************************  --%>


    


    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />


    <script>
        function openModal() {
            $('#NotificationModal').modal('show');
        }
        function openModal1() {
            $('#NewStockModal').modal('show');
        } 
        function openModal3() {
            $('#RequestModal').modal('show');
        }
        function openModal4() {
            $('#AddStockModal').modal('show');
        }
    </script>



</asp:Content>

