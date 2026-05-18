<%@ Page Title="Stocks" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="Stock.aspx.vb" Inherits="Inventory_Stock" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    
        <section class="content">
          
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">   
                            <h4> <i class="fa fa-sticky-note-o "></i> Stocks </h4> 
                        </div>

                  <div class="box-body pad table-responsive"> 
                      <div class="pull-right ">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtSearch" CssClass="form-control " placeholder="Search for an Item" runat="server"></asp:TextBox></td>
                                        <td>
                                            <asp:LinkButton ID="btnSearch" CssClass="btn btn-default btn-sm" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                    </tr>
                                </table>

                            </div>
                          <br /> <br />
                                <asp:LinkButton ID="btnAdd" CssClass="btn btn-default btn-flat" runat="server"><i class="fa fa-plus"></i></asp:LinkButton>
                             <br />  
                            <asp:Datalist ID="rptProducts" runat="server" RepeatDirection="Horizontal" CssClass="table table-bordered " OnItemCommand="rptProducts_ItemCommand"   OnItemDataBound="rptProducts_ItemDataBound" Width="100%" RepeatColumns="3" >
                                  <ItemTemplate> 
                                      <div class="pull-right ">
                                          <asp:LinkButton ID="btnRequest" CssClass="btn btn-xs btn-flat btn-warning" CommandName="Client" data-toggle="tooltip" title="Request" runat="server"><i class="fa fa-pencil"></i>  </asp:LinkButton>
                                         <asp:LinkButton ID="btnEdit" CssClass="btn btn-xs btn-flat btn-primary" CommandName="Select" data-toggle="tooltip" title="Edit Item" runat="server"><i class="fa fa-edit"></i>  </asp:LinkButton>
                                         <asp:LinkButton ID="btnClientList" CssClass="btn btn-xs btn-flat btn-success" CommandName="ClientList" data-toggle="tooltip" title="List of Client Request" runat="server"><i class="fa fa-user"></i>  </asp:LinkButton>
                                      </div>

                                 <asp:Image ID="Image1" CssClass="img-circle img-lg img-bordered  " ImageUrl='<%#Eval("Picture") %>'   runat="server" />
                                    <br />
                                   &nbsp;&nbsp; <asp:Label ID="lblProduct" runat="server" Font-Bold="true" Font-Size="Medium" Text='<%#Eval("Product") %>' /> <br />
                                   &nbsp;&nbsp;  Qty: x <asp:Label ID="lblAvailable" runat="server" ForeColor="Red" Font-Size="Medium" Font-Bold="true"   Text='<%#Eval("Available") %>' /> <br />
                                   &nbsp;&nbsp;  As off: <asp:Label ID="lblAsoff" runat="server"  Text='<%#Eval("AsOff", "{0:MMM dd, yyyy}") %>' />
                                  <br />
                             <asp:Label ID="hiddenGuid" runat="server" Visible="false"  Text='<%#Eval("Guid") %>' /> 
                             <asp:Label ID="lblDescription" runat="server" Visible="false"  Text='<%#Eval("Description") %>' /> 
                             <asp:Label ID="lblPrice" runat="server" Visible="false"  Text='<%#Eval("Price") %>' /> 

                                </ItemTemplate>                
                            </asp:Datalist>


                                   </div>


                    </div>
                </div>
            </div>
        </section>
   



    <div id="myModal3" class="modal fade " role="dialog">
        <div class="modal-dialog">


            <div class="modal-content">
                <div class="modal-header" style="background-color:#3498db">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color:white ">  <asp:Label ID="lblModalTitle" runat="server" Text="Label"></asp:Label></h4>
                </div>
                <div class="modal-body">
                    <asp:Label ID="hiddenGuid"  Visible="false"   runat="server" Text="Label"></asp:Label>
                    <table width="100%" class="table table-bordered ">
                        <tr>
                            <td colspan="10">
                                <asp:Image ID="Image1" CssClass="img-circle img-lg img-bordered  "   runat="server" />&nbsp;&nbsp;
                                <br />
                             <table>
                                 <tr>
                                     <td>  <asp:FileUpload ID="imgUpload"  runat="server" /></td>
                                     <td>  <asp:LinkButton ID="btnUpload" CssClass="btn btn-sm btn-default " runat="server"><i class="fa fa-upload "></i></asp:LinkButton> </td>
                                 </tr>
                             </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5"> <b>Product</b> </td> <td colspan="5"> <asp:TextBox ID="txtProduct" CssClass="form-control " runat="server"></asp:TextBox> </td>
                        </tr>
                          <tr>
                            <td colspan="5"> <b>Description</b> </td> <td colspan="5"> <asp:TextBox ID="txtDescription" CssClass="form-control " TextMode="MultiLine"  runat="server"></asp:TextBox> </td>
                        </tr>
                          <tr>
                            <td colspan="5"> <b>Available</b> </td> <td colspan="5"> <asp:TextBox ID="txtAvailable" TextMode="Number"  CssClass="form-control " runat="server"></asp:TextBox> </td>
                        </tr>
                          <tr>
                            <td colspan="5"> <b>Price</b> </td> <td colspan="5"> <asp:TextBox ID="txtPricing" CssClass="form-control " onkeypress="return num(event);" ondrop="return false;" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" runat="server"></asp:TextBox> </td>
                        </tr>
                           <tr>
                            <td colspan="5"> <b>As off</b> </td> <td colspan="5"> <asp:TextBox ID="txtAsoff" placeholder="MMM dd, yyyy"    CssClass="form-control " runat="server"></asp:TextBox> </td>
                                   <asp:CalendarExtender ID="c1" PopupButtonID="txtAsoff" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="txtAsoff" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                                </tr>
                    </table>


                </div>
                <div class="modal-footer">
                    <asp:LinkButton ID="btnSave" CssClass="btn btn-flat btn-primary " Width="150" runat="server">SAVE</asp:LinkButton>
                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-flat btn-danger " OnClientClick="return confirm('Are you sure you want to remove this item?')" Width="150" runat="server">REMOVE</asp:LinkButton>

                </div>
            </div>

        </div>
    </div>

    <div id="myModal2" class="modal fade " role="dialog">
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

    <div id="myModal1" class="modal fade " role="dialog">
                              <div class="modal-dialog  ">

          
                                <div class="modal-content">
                                  <div class="modal-header" style="background-color:#f39c12">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-pencil"></i> Client Request</h4>
                                  </div>
                                  <div class="modal-body">
                                      <asp:Label ID="ItemGuid" runat="server" Visible="false"  Text="Label"></asp:Label>
                                  
                                      <table class="table table-bordered ">
                                          <tr>
                                              <td>Name</td> <td>  <asp:TextBox ID="txtClient" CssClass="form-control " runat="server"></asp:TextBox></td>
                                          </tr>
                                            <tr>
                                              <td>Employee No</td> <td>  <asp:TextBox ID="txtEmployeeNo" CssClass="form-control " runat="server"></asp:TextBox></td>
                                          </tr>
                                           <tr>
                                              <td>Office</td> <td> <asp:DropDownList ID="ddlOffice" CssClass="form-control " runat="server"></asp:DropDownList> </td>
                                          </tr>
                                           <tr>
                                              <td>Quantity   
                                               </td> 
                                               <td>    
                                                  <table>
                                                      <tr>  
                                                          <td><asp:TextBox ID="txtQuantity" CssClass="form-control " ValidationGroup="Qty" TextMode="Number"   runat="server"></asp:TextBox></td>
                                                          <td style="text-align:right"> <asp:TextBox ID="txtAvailableTake" CssClass="form-control " Enabled="false"    runat="server"></asp:TextBox></td>
                                                      </tr>
                                                  </table> 
                                               </td>

                                          </tr>
                                          <tr>
                                              <td>
                                                  Remarks
                                              </td>
                                              <td>
                                                  <asp:TextBox ID="txtRemarks" CssClass="form-control" TextMode="MultiLine"  runat="server"></asp:TextBox>
                                              </td>
                                          </tr>
                                      </table> 
                                  
                                      </div>
                                  <div class="modal-footer">
                                      <asp:LinkButton ID="btnSaveClient" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="Qty" runat="server">Save</asp:LinkButton>
                                   </div>
                                </div>

                                  </div>
                                </div>

    <div id="myModal0" class="modal fade " role="dialog">
                              <div class="modal-dialog modal-lg ">

          
                                <div class="modal-content">
                                  <div class="modal-header" style="background-color:#2ecc71">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-users"></i> List of Client Request</h4>
                                  </div>
                                  <div class="modal-body">
                                      <asp:Label ID="lblItemGuid" Visible="false"  runat="server" Text="Label"></asp:Label>
                                      <asp:GridView ID="GVClientRequest" Width="100%" AutoGenerateColumns="false" CssClass="table table-striped table-bordered" DataKeyNames="StockGuid" OnRowDataBound="GVClientRequest_RowDataBound" PageSize="50" OnRowCommand="GVClientRequest_RowCommand" AutoGenerateColumn="false" AllowPaging="true" OnPageIndexChanging="GVClientRequest_PageIndexChanging"  runat="server">
                                          <Columns>
                                              <asp:TemplateField>
                                                  <ItemTemplate>
                                                      <%# Container.DataItemIndex + 1 %>.
                                                  </ItemTemplate>
                                              </asp:TemplateField>
                                              <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                                              <asp:BoundField DataField="EmployeeNo" HeaderText="Employee No" SortExpression="Name" />
                                              <asp:BoundField DataField="Office" HeaderText="Office" SortExpression="Name" />
                                              <asp:BoundField DataField="Quantity" HeaderText="Quantity" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" SortExpression="Name" />
                                              <asp:BoundField DataField="DateAdded" HeaderText="Date Added" DataFormatString="{0:MMM dd, yyyy}" SortExpression="Name" />
                                              <asp:BoundField DataField="id" HeaderText="Date Added" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="Name" />
                                              <asp:BoundField DataField="StockGuid" HeaderText="Date Added" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="Name" />
                                               <asp:BoundField DataField="Remarks" HeaderText="Remarks"    />
                                              <asp:TemplateField >
                                                  <ItemTemplate>
                                                      <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-xs" CommandArgument="<%# Container.DataItemIndex %>" data-toggle="tooltip" runat="server" title="Remove" OnClientClick="return confirm('Remove this Record?')" CommandName="Remove"><i class="fa fa-close"></i></asp:LinkButton> 
                                                  </ItemTemplate>
                                              </asp:TemplateField>

                                          </Columns>
                                            <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" /> 

                                      </asp:GridView>
                                  
                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div>

                                  </div>
                                </div>



    <script type="text/javascript">
        function openModal() {
            $('#myModal3').modal('show');
        }
        function openModal1() {
            $('#myModal2').modal('show');
        }
        function openModalz() {
            $('#myModal1').modal('show');
        }
        function openModalx() {
            $('#myModal0').modal('show');
        }
    </script>


    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



</asp:Content>

