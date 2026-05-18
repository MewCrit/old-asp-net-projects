<%@ Page Title="New Stock" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="NewStock.aspx.vb" Inherits="Inventory_NewStock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <section class="content">
        <div class="row">
            <div class="col-md-12">
                <div class="box box-info ">
                    <div class="box-header with-border">

                        <div class="pull-right">
                            <a href="Stock.aspx" class="btn btn-flat btn-info"><i class="fa fa-chevron-circle-left "></i> Back</a>
                        </div>

                        <h4><i class="fa fa-file-o"></i> New Stock</h4>
                    </div>

                    <div class="box-body pad table-responsive">

                        <div class="col-md-12">

                   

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
                        <br />
                        <div style="text-align:center ">
                             <asp:LinkButton ID="btnSaveStock" CssClass="btn btn-success btn-flat" Width="150" runat="server">Save</asp:LinkButton>
                        </div>
                          <br />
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

