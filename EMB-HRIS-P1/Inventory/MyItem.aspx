<%@ Page Title="" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="MyItem.aspx.vb" Inherits="Inventory_MyItem" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../plugins/ckeditor/ckeditor.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content">


        <div class="pull-right">
            <asp:LinkButton ID="btnAttachment" CssClass="btn btn-info btn-flat" data-toggle="modal" data-target="#atchModal" Width="150" runat="server"><i class="fa fa-upload"></i> Attachment</asp:LinkButton>
            <asp:LinkButton ID="btnEdit" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-edit"></i> Edit</asp:LinkButton>

        </div>
        <div class="pull-left">
            <h4>
                <asp:Label ID="lblPropertyNumber" Font-Bold="true" ForeColor="Blue" runat="server" Text="Label"></asp:Label>
            </h4>

        </div>

        <div class="row">

            <div class="col-md-12">


                   

                    <asp:MultiView ID="MultiView1" runat="server">


                        <%-- User Display --%>

                        <asp:View ID="View1" runat="server">
                            <div class="box-header   box-info">


                            <div class="col-md-6">
                              <div class="box box-solid">
                                <div class="box-header with-border">
                                  <h3 class="box-title"><asp:Label ID="lblitem" runat="server" Text="Label"></asp:Label> </h3>
                                </div><!-- /.box-header -->
                                <div class="box-body text-center">
                               
                                      <asp:Image ID="ItemImage" Height="340" Width="490" CssClass="img-bordered " AlternateText="Image" runat="server" />
                                
                                </div><!-- /.box-body -->
                              </div><!-- /.box -->
                            </div>

                                <div class="col-md-6">
                                  <div class="box box-solid">
                                    <div class="box-header with-border">
                                      <h3 class="box-title"><i class="fa fa-dropbox "></i> Item Profile</h3>
                                    </div><!-- /.box-header -->
                                    <div class="box-body  ">
                                      <table width="100%">
                                            <tr>
                                                <td>Property Number</td>
                                                <td>
                                                    <asp:Label ID="PropertyNumber"   Font-Bold="true" runat="server" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Product</td>
                                                <td>
                                                    <asp:Label ID="Product" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Article</td>
                                                <td>
                                                    <asp:Label ID="Article" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Price</td>
                                                <td>
                                                    <asp:Label ID="Price" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Year</td>
                                                <td>
                                                    <asp:Label ID="Years" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>unit</td>
                                                <td>
                                                    <asp:Label ID="unit" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Status</td>
                                                <td>
                                                    <asp:Label ID="Status" runat="server" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>AccountCode</td>
                                                <td>
                                                    <asp:Label ID="AccountCode" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Date Acquired</td>
                                                <td>
                                                    <asp:Label ID="DateAcquired" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Serial Number</td>
                                                <td>
                                                    <asp:Label ID="SerialNumber" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Model Number</td>
                                                <td>
                                                    <asp:Label ID="ModelNumber" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>Other Status</td>
                                                <td>
                                                    <asp:Label ID="OtherStatus" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>LifeCycle</td>
                                                <td>
                                                    <asp:Label ID="LifeCycle" runat="server"   Font-Bold="true" Text="Label"></asp:Label></td>
                                            </tr>

                                        </table>
                                    </div><!-- /.box-body -->
                                  </div><!-- /.box -->
                                </div>
                                   <div class="col-md-12">
                                  <div class="box box-solid">
                                    <div class="box-header with-border">
                                      <h3 class="box-title"><i class="fa fa-pencil "></i> Description</h3>
                                    </div><!-- /.box-header -->
                                    <div class="box-body  ">
                                        <p>  <asp:Label ID="Description" runat="server" Text="Label"></asp:Label></p>
                                         
                                   </div><!-- /.box-body -->
                                  </div><!-- /.box -->
                                </div>
                                 
                                 <div class="col-md-12">
                                  <div class="box box-solid">
                                    <div class="box-header with-border">
                                      <h3 class="box-title"><i class="fa fa-user "></i> Accountable Person</h3>
                                    </div><!-- /.box-header -->
                                    <div class="box-body  ">
                                        <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Fullname" runat="server" Text="Label"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="IDNo" runat="server" Text="Label"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Office" runat="server" Text="Label"></asp:Label></td>
                                        </tr>
                                    </table>
                                      </div><!-- /.box-body -->
                                  </div><!-- /.box -->
                                </div>

                                 

                            </div>

                        </asp:View>





                        <%-- Admin Edit --%>

                        <asp:View ID="View2" runat="server">
                             
                     
                                <div class="box box-info">
                                    <div class="box-header with-border">
                                          Add New item to assigned it to someone.
 
                                    </div>
                                     
                                    <div class="box-body pad table-responsive">

                                          <hr />

                                <table width="70%">
                                    <tr>
                                        <td>
                                            <label style="font-size: 20px">Property Number</label>
                                            <asp:RequiredFieldValidator ID="r1" CssClass="Validators" Display="Dynamic" ControlToValidate="txtPropertyNumber" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="* "></asp:RequiredFieldValidator></td>
                                        <td>
                                            <asp:TextBox ID="txtPropertyNumber" Font-Size="Medium" CssClass="form-control " runat="server"></asp:TextBox>

                                        </td>


                                    </tr>
                                </table>
                                <hr />

                                <b><i class="fa fa-user"></i> Employee Information</b>

                                <table width="100%" class="table table-bordered">

                                    <tr>
                                        <td>
                                            <br />
                                            <button type="button" class="btn btn-info " data-toggle="modal" data-target="#myModal"><i class="fa fa-users"></i>Search</button></td>
                                        <td>Employee Name  
                                            <asp:RequiredFieldValidator ID="r2" CssClass="Validators" Display="Dynamic" ControlToValidate="txtEmployee" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtEmployee" Enabled="false" CssClass="form-control " runat="server"></asp:TextBox>
                                        </td>
                                        <td>Id no 
                                            <asp:RequiredFieldValidator ID="r3" CssClass="Validators" Display="Dynamic" ControlToValidate="txtIdNo" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtIdNo" CssClass="form-control " Enabled="false" runat="server"></asp:TextBox>
                                        </td>
                                        <td>Designated Office
                                            <asp:RequiredFieldValidator ID="r4" CssClass="Validators" Display="Dynamic" ControlToValidate="txtOffice" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtOffice" CssClass="form-control " Enabled="false" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                </table>
                                <asp:Label ID="lblUserID" Visible="false" runat="server" Text="Label"></asp:Label>
                                <hr />

                                <b><i class="fa fa-opencart"></i> Item / Product Information</b>

                                <br />

                                <table width="100%" class="table table-bordered">
                                    <tr>
                                        <td colspan="10">Name of Product
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="Validators" Display="Dynamic" ControlToValidate="txtProduct" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtProduct" CssClass="form-control " placeholder="PlayStation 4, Narra Desk, Lamp Shade" runat="server"></asp:TextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Article
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators" Display="Dynamic" ControlToValidate="txtArticle" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtArticle" CssClass="form-control " placeholder="Laptops, Desks, Shoes, etc..." runat="server"></asp:TextBox>
                                        </td>
                                        <td>Account Code
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlAccountCode" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="ddlAccountCode" CssClass="form-control " runat="server"></asp:DropDownList>

                                        </td>

                                        <td>Price of the Product
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="Validators" Display="Dynamic" ControlToValidate="txtPricing" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtPricing" CssClass="form-control " placeholder="0.00" TextMode="Number" runat="server"></asp:TextBox>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td>Year
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlYear" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="ddlYear" CssClass="form-control " runat="server"></asp:DropDownList>
                                        </td>
                                        <td>Unit
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlUnit" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="ddlUnit" CssClass="form-control " runat="server">
                                                <asp:ListItem> </asp:ListItem>
                                                <asp:ListItem>pax</asp:ListItem>
                                                <asp:ListItem>unit</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>Status
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlStatus" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:DropDownList ID="ddlStatus" CssClass="form-control " runat="server">
                                            </asp:DropDownList>
                                        </td>
                                        <td>Date Acquired
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" CssClass="Validators" Display="Dynamic" ControlToValidate="txtAcquired" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtAcquired" CssClass="form-control " runat="server"></asp:TextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Serial Number
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" CssClass="Validators" Display="Dynamic" ControlToValidate="txtSerial" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtSerial" CssClass="form-control " placeholder="Serial Number of Item" runat="server"></asp:TextBox>

                                        </td>
                                        <td>Model Number
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" CssClass="Validators" Display="Dynamic" ControlToValidate="txtModel" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtModel" CssClass="form-control " placeholder="Model Number of Item" runat="server"></asp:TextBox>

                                        </td>
                                        <td>Product Life Cycle 
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" CssClass="Validators" Display="Dynamic" ControlToValidate="txtLife" ValidationGroup="inv" runat="server" ForeColor="Red" ErrorMessage="*"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtLife" CssClass="form-control " TextMode="Number" placeholder="Number of Years" runat="server"></asp:TextBox>

                                        </td>
                                        <td>OtherStatus
                                                      <asp:DropDownList ID="ddlOtherStatus" CssClass="form-control " runat="server"></asp:DropDownList>

                                        </td>

                                    </tr>
                                </table>

                                <hr />

                                <b><i class="fa fa-camera"></i> Item Photo</b>
                                <br />
                                <p>Upload a picture file(.jpg and .png) for the Item</p>

                                <table>
                                    <tr>
                                        <td>
                                            <asp:Image ID="Image1" Height="120" Width="115" CssClass="img-circle img-lg img-bordered " AlternateText="Image Here" runat="server" />
                                            &nbsp;&nbsp;</td>

                                        <td>
                                            <asp:FileUpload ID="FileUpload1" CssClass="form-control " runat="server" /></td>
                                        <td>
                                            <asp:LinkButton ID="btnUpload" CssClass="btn btn-info btn-sm btn-flat" runat="server"><i class="fa fa-upload"></i>  </asp:LinkButton></td>
                                        <td>
                                            <asp:Label ID="lblFileName" Visible="false" runat="server" Text="Label"></asp:Label>
                                            <asp:Label ID="lblFileSize" Visible="false" runat="server" Text="Label"></asp:Label>
                                            <asp:Label ID="lblFilePath" Visible="false" runat="server" Text="Label"></asp:Label>
                                        </td>
                                    </tr>
                                </table>

                                <hr />

                                <b><i class="fa fa-pencil"></i>Description</b>

                                <CKEditor:CKEditorControl ID="txtDescription" BasePath="/ckeditor/" runat="server" Width="100%" Height="400px" Toolbar="Basic"></CKEditor:CKEditorControl>

                                <br />

                                <div style="text-align: center">
                                    <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat" Width="150" runat="server">Save</asp:LinkButton>
                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat" Width="150" OnClientClick="return confirm('Are you sure you want to delete this Item?')" runat="server">Remove</asp:LinkButton>

                                </div>

                                        </div>
                                    </div>
                        
                             
                        </asp:View>


                    </asp:MultiView>





                
            </div>
         </div>
    </section>




    <%-- Employees --%>
    <div id="myModal" class="modal fade" role="dialog">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3498db">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color: white"><i class="fa fa-users"></i> Search an Employee</h4>
                </div>
                <div class="modal-body">
                    <p>Search an Employee and click the check box to get their record.</p>

                    <h3>PRESS CTRL + F to SEARCH</h3>
                    <table class="hidden">
                        <tr>
                            <td>
                                <asp:LinkButton ID="btnSearch" CssClass="btn btn-default btn-sm" runat="server"><i class="fa fa-search"></i></asp:LinkButton></td>
                            <td>
                                <asp:TextBox ID="txtSearch" CssClass="form-control" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                    <hr />
                    <asp:GridView ID="GVEmployee" CssClass="table table-bordered table-striped" DataKeyNames="UserId" Width="100%" AutoGenerateColumns="false" runat="server">
                        <Columns>
                            <asp:TemplateField HeaderText="Get">
                                <ItemTemplate>
                                    <asp:LinkButton ID="ckSelect" CssClass="btn btn-xs btn-default " data-toggle="tooltip" title="Click to Select" CommandName="Select" runat="server"><i class="fa fa-check"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="UserId" HeaderText="UserId" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden" />
                            <asp:BoundField DataField="EmployeeNumber" ItemStyle-Width="150" HeaderText="Employee Number" />
                            <asp:BoundField DataField="FullName" HeaderText="FullName" />
                            <asp:BoundField DataField="Office" HeaderText="Office" />
                        </Columns>

                    </asp:GridView>

                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>
            </div>

        </div>
    </div>

    <%-- Notifications --%>
    <div id="myModal2" class="modal fade " role="dialog">
        <div class="modal-dialog  ">


            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-bell-o"></i>System Notification</h4>
                </div>
                <div class="modal-body">


                    <asp:Label ID="lblMessages" Font-Size="Large" runat="server" Text="Label"></asp:Label>


                </div>
                <div class="modal-footer">
                </div>
            </div>

        </div>
    </div>



    <%-- Attachments --%>
    <div id="atchModal" class="modal fade " role="dialog">
        <div class="modal-dialog modal-lg  ">


            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-file-o"></i> Attachments</h4>
                </div>
                <div class="modal-body">
                    <table>
                        <tr>
                            <td>
                                <asp:FileUpload ID="FuAttach" CssClass="form-control " runat="server" />

                            </td>
                            <td>
                                <asp:Button ID="btnUploads" CssClass="btn btn-info btn-flat" runat="server" Text="Upload" /></td>
                        </tr>
                    </table>
                    <br />
                    <asp:GridView ID="GVAttachments" AutoGenerateColumns="false" OnRowCommand="GVAttachments_RowCommand" CssClass="table table-bordered table-striped" Width="100%" runat="server">
                        <Columns>
                            <asp:TemplateField HeaderText="File">
                                <ItemTemplate>
                                    <asp:HyperLink ID="hlAttachments" Target="_blank" Font-Size="Large" NavigateUrl='<%#Eval("FilePath") %>' runat="server"><%#Eval("FileName") %></asp:HyperLink>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="DateUploaded" HeaderText="Date Uploaded" />
                            <asp:TemplateField HeaderText="Remove">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnRemove" CommandName="Remove" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('Are you sure you want to delete this record?')" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <h5><i class="fa fa-close"></i>No Attachments</h5>
                        </EmptyDataTemplate>
                    </asp:GridView>

                </div>
                <div class="modal-footer">
                </div>
            </div>

        </div>
    </div>


    <script src="../plugins/moneyMask.js"></script>
    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        function msModal() {
            $('#myModal2').modal('show');
        }
        function atchModal() {
            $('#atchModal').modal('show');
        }
    </script>


    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



</asp:Content>

