<%@ Page Title="" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="Item.aspx.vb" Inherits="Inventory_Item" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


     <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-info ">
                    <div class="box-header with-border">

                        <div class="pull-right">
                            <a href="Stock.aspx" class="btn btn-flat btn-info"><i class="fa fa-chevron-circle-left "></i> Back</a>
                        </div>

                        <h4><i class="fa fa-file-o"></i>  <asp:Label ID="lblItemName" runat="server" Text="Label"></asp:Label> </h4>
                    </div>

                    <div class="box-body pad table-responsive">

                        <div class="col-md-12">
                            <div class="box-group" id="accordion">
                    <!-- we are adding the .panel class so bootstrap.js collapse plugin detects it -->
                    <div class="panel box box-primary">
                      <div class="box-header with-border bg-blue">
                        <h4 class="box-title">
                          <a data-toggle="collapse" style="color:white" data-parent="#accordion" href="#collapseOne">
                           <i class="fa fa-edit"></i> Edit/Remove Item
                          </a>
                        </h4>
                      </div>
                      <div id="collapseOne" class="panel-collapse collapse in">
                        <div class="box-body">
                             <br />
                      
                        <table width="100%" class="table table-bordered ">
                            <tr>
                                <td>
                                    <asp:Image ID="Image1" CssClass="img-circle img-lg img-bordered " runat="server" /></td>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:FileUpload ID="FileUpload1" CssClass="form-control " runat="server" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnUpload" data-toggle="tooltip" title="Upload Image" CssClass="btn btn-flat btn-primary btn-sm " runat="server"><i class="fa fa-upload "></i></asp:LinkButton></td>
                                        </tr>
                                    </table>
                                    <p>Upload an  Image for the product upload image files:
                                        <label style="color: red">.jpg and .png</label></p>
                                    <asp:Label ID="FileSize" Visible="false" runat="server" Text="Label"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td><b>Stock Code</b></td>
                                <td>
                                    <asp:TextBox ID="StockCode" CssClass="form-control " runat="server"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td><b>Amount</b></td>
                                <td>
                                    <asp:TextBox ID="StockAmount" onkeypress="return num(event);" ondrop="return false;" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" CssClass="form-control " runat="server"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td><b>Product</b></td>
                                <td>
                                    <asp:TextBox ID="Product" CssClass="form-control " runat="server"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td><b>Unit</b></td>
                                <td>
                                    <asp:TextBox ID="Unit" CssClass="form-control " runat="server"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td><b>Description</b></td>
                                <td>
                                    <asp:TextBox ID="Description" CssClass="form-control " runat="server"></asp:TextBox></td>
                            </tr>

                        </table>
                        <br />  <br />
                        <div style="text-align:center ">
                             <asp:LinkButton ID="btnSaveStock" CssClass="btn btn-success btn-flat" Width="150" runat="server">Save</asp:LinkButton>
                             <asp:LinkButton ID="btnRemove" OnClientClick="return confirm('Are you sure you want to remove this item?')" CssClass="btn btn-danger btn-flat" Width="150" runat="server">Remove</asp:LinkButton>
                        </div>
                          <br />

                        </div>
                      </div>
                    </div>
                    <div class="panel box box-danger">
                      <div class="box-header with-border bg-red">
                        <h4 class="box-title">
                          <a data-toggle="collapse" style="color:white" data-parent="#accordion" href="#collapseTwo">
                          <i class="fa fa-plus"></i> Add Stock
                          </a>
                        </h4>
                      </div>
                      <div id="collapseTwo" class="panel-collapse collapse">
                        <div class="box-body">
                         <table width="100%">
                                <tr>
                                    <td colspan="12">
                                        <b>Remarks</b><br />
                                        <asp:TextBox ID="txtRemarks" TextMode="MultiLine" CssClass="form-control " Height="100" runat="server"></asp:TextBox>
                                    </td> 
                                </tr>
                                <tr>
                                    <td><b>Quantity</b>
                                        <asp:TextBox ID="txtQuantity" CssClass="form-control" TextMode="Number"  runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                  <tr>
                                    <td><b>Pricing per Each Item</b>
                                        <asp:TextBox ID="txtAmount" CssClass="form-control" onkeypress="return num(event);" ondrop="return false;" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00"  runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                            
                      <br />
                      <div style="text-align:center ">
                        <asp:LinkButton ID="btnAddStock" CssClass="btn btn-success btn-flat" Width="150" runat="server">Save</asp:LinkButton>

                      </div>
                        </div>
                      </div>
                    </div>
                    <div class="panel box box-success">
                      <div class="box-header with-border bg-green">
                        <h4 class="box-title ">
                          <a data-toggle="collapse" style="color:white " data-parent="#accordion" href="#collapseThree">
                           <i class="fa fa-table"></i> Transaction
                          </a>
                        </h4>
                      </div>
                      <div id="collapseThree" class="panel-collapse collapse">
                        <div class="box-body">
                          <p>Transaction History of this Stock Card.</p>

                            <asp:GridView ID="GVTransaction" AutoGenerateColumns="false" PageSize="50"     OnRowDataBound="GVTransaction_RowDataBound" AllowPaging="true" OnPageIndexChanging="GVTransaction_PageIndexChanging" ShowFooter="true" DataKeyNames="Guid"  CssClass="table table-bordered table-striped table-hover" runat="server">
                                <Columns>
                                     <asp:TemplateField HeaderText="Transaction Date">
                                        <ItemTemplate> 
                                         <asp:Label  ID="TransactionDate" runat="server" Text='<%#Eval("TransactionDate", "{0:MMM dd, yyyy}") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                               <b>Total</b>
                                        </FooterTemplate>
                                    </asp:TemplateField> 
                                      <asp:TemplateField HeaderText="Transaction Amount">
                                        <ItemTemplate> 
                                         <asp:Label  ID="TransactAmount" runat="server" Text='<%#Eval("TransactAmount", "{0:N}") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                               <asp:Label  ID="TotalTransactAmount" Font-Bold="true"    runat="server" Text=""   />
                                        </FooterTemplate>
                                    </asp:TemplateField> 
                                       <asp:TemplateField HeaderText="Quantity">
                                        <ItemTemplate> 
                                         <asp:Label  ID="Quantity" runat="server" Text='<%#Eval("Quantity") %>' />
                                        </ItemTemplate>
                                        <FooterTemplate>
                                               <asp:Label  ID="TotalQuantity"  runat="server"   />
                                        </FooterTemplate>
                                    </asp:TemplateField> 
                                    <asp:BoundField DataField="RequestedBy" HeaderText="Requested By"   />
                                    <asp:BoundField DataField="RequestedOffice" HeaderText="Requested Office"   />
                                    <asp:BoundField DataField="RequestedDate" HeaderText="Date" DataFormatString="{0: MMM dd, yyyy}"  />
                                </Columns>
                                     <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" /> 
                            </asp:GridView>
                      
                        </div>
                      </div>
                    </div>
                  </div>
                     
                          
                         </div>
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

    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

    
    <script>
        function openModal() {
            $('#NotificationModal').modal('show');
        } 
    </script>

</asp:Content>

