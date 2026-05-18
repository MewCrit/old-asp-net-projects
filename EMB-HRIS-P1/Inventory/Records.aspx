<%@ Page Title="Record Management" Language="VB" MasterPageFile="~/Inventory/MasterPage.master" AutoEventWireup="false" CodeFile="Records.aspx.vb" Inherits="Inventory_Records" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">


        <div class="row">

            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">


                        <div class="pull-right ">
                            <asp:LinkButton ID="btnAttachments" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-file-text-o"></i> Attachments</asp:LinkButton>
                            <asp:LinkButton ID="btnAccountCodes" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-code "></i> Account Codes</asp:LinkButton>
                            <asp:LinkButton ID="btnStatuses" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-sticky-note-o "></i> Status</asp:LinkButton>
                        </div>
                        <h4><i class="fa fa-archive "></i> RECORD MANAGEMENT </h4>

                    </div>

                    <div class="box-body pad table-responsive">
                        <asp:MultiView ID="MultiView1" runat="server">


                            <%-- Attachments --%>
                            <asp:View ID="View1" runat="server">


                                <p>List of attachments provided by property section</p>
                                <br />
                                

                                <div>
                                    <button type="button" class="btn btn-primary btn-flat  " data-toggle="modal" data-target="#Attachment"><i class="fa fa-plus"></i></button>

                                    <asp:GridView ID="GVAttachments" AutoGenerateColumns="false" OnRowCommand="GVAttachments_RowCommand" CssClass="table table-bordered table-striped table" Width="100%" runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="File">
                                                <ItemTemplate>
                                                    <asp:HyperLink ID="hlAttachments" Target="_blank" Font-Size="Large" NavigateUrl='<%#Eval("Attachment") %>' runat="server"><%#Eval("FileName") %></asp:HyperLink>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Description" HeaderText="Description" />
                                            <asp:BoundField DataField="DateUploaded" HeaderText="Date Uploaded" />
                                            <asp:TemplateField HeaderText="Remove">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnRemove" CommandName="Remove" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('Are you sure you want to delete this record?')" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>

                                    </asp:GridView>

                                </div>


                                <div id="Attachment" class="modal fade" role="dialog">
                                      <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                          <div class="modal-header bg-blue">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4 class="modal-title"><i class="fa fa-plus"></i> Add Attachment</h4>
                                          </div>
                                          <div class="modal-body">
                                          <table class="table" width="100%">
                                            <tr>
                                                <td><b>Upload File</b>
                                                    <asp:FileUpload ID="FileUpload1" CssClass="form-control " runat="server" /></td>
                                              
                                                
                                              </tr>
                                              <tr>
                                                 <td><b>Description</b>
                                                    <asp:TextBox ID="txtDescription" CssClass="form-control " placeholder="description" runat="server"></asp:TextBox>
                                                </td>
                                              </tr>
                                </table>
                                          </div>
                                          <div class="modal-footer">
                                           <asp:Button ID="btnUpload" CssClass="btn btn-success btn-flat" Width="150" runat="server" Text="Save" />
                                          </div>
                                        </div>

                                      </div>
                                    </div>

                            </asp:View>



                            <%-- Account Codes --%>
                            <asp:View ID="View2" runat="server">
                                <p>Display all the list of Account Codes.</p>
                                <br />

                                
                              <button type="button" class="btn btn-primary btn-flat  " data-toggle="modal" data-target="#AccountCode"><i class="fa fa-plus"></i></button>

                                <asp:GridView ID="GVAccountCode" AutoGenerateColumns="false" OnRowCommand="GVAccountCode_RowCommand" CssClass="table table-bordered table-striped" Width="100%" runat="server">
                                    <Columns>

                                        <asp:BoundField DataField="AccountCode" ItemStyle-Font-Size="Medium" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="Blue" HeaderText="Account Code" />
                                        <asp:BoundField DataField="Description" ItemStyle-Font-Size="Medium" HeaderText="Description" />
                                        <asp:TemplateField HeaderText="Remove">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnRemove" CommandName="Remove" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('Are you sure you want to delete this record?')" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                </asp:GridView>


                                <div id="AccountCode" class="modal fade" role="dialog">
                                      <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                          <div class="modal-header bg-blue">
                                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                                            <h4 class="modal-title"><i class="fa fa-plus"></i> Add Account Codes</h4>
                                          </div>
                                          <div class="modal-body">
                                           <table width="100%" class="table">
                                            <tr>
                                                <td>
                                                    <b>Account-Code</b>
                                                    <asp:TextBox ID="txtAccountCode" CssClass="form-control" placeholder="Account Code Type here" runat="server"></asp:TextBox>
                                                </td> 
                                            </tr>
                                               <tr>
                                                    <td>
                                                    <b>Description</b>
                                                    <asp:TextBox ID="txtAccountDescription" CssClass="form-control" placeholder="Description" runat="server"></asp:TextBox>
                                                </td>
                                               </tr>

                                        </table>
                                          </div>
                                          <div class="modal-footer">
                                            <asp:Button ID="btnSave" CssClass="btn btn-success btn-flat" Width="150" runat="server" Text="Save" />
                                          </div>
                                        </div>

                                      </div>
                                    </div>

                            </asp:View>




                            <%-- Statuses --%>
                            <asp:View ID="View3" runat="server">

                                <p>List of all Statuses for the Item</p>


                                <div class="col-lg-12">
                                    <br />
                                    <div class="col-lg-6 ">
                                        <b>Status</b><br />
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtStatus" CssClass="form-control " placeholder="Status" runat="server"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnAddStatus" runat="server" CssClass="btn btn-success btn-flat" Text="+" />
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="GVStatus" CssClass="table table-bordered table-striped" OnRowCommand="GVStatus_RowCommand" Width="100%" AutoGenerateColumns="false" runat="server">
                                            <Columns>

                                                <asp:BoundField DataField="Status" ItemStyle-Font-Size="Medium" HeaderText="Status" />
                                                <asp:TemplateField HeaderText="Remove">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnRemove" CommandName="Remove" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('Are you sure you want to delete this record?')" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>

                                        </asp:GridView>


                                    </div>

                                    <div class="col-lg-6 ">
                                        <b>Other Status</b><br />
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:TextBox ID="txtOtherStatus" CssClass="form-control " placeholder="Other Status" runat="server"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnOtherStatus" runat="server" CssClass="btn btn-success btn-flat" Text="+" />
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:GridView ID="GVOtherStatus" CssClass="table table-bordered table-striped" OnRowCommand="GVOtherStatus_RowCommand" Width="100%" AutoGenerateColumns="false" runat="server">
                                            <Columns>

                                                <asp:BoundField DataField="OtherStatuses" ItemStyle-Font-Size="Medium" HeaderText="Status" />
                                                <asp:TemplateField HeaderText="Remove">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnRemove" CommandName="Remove" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('Are you sure you want to delete this record?')" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-remove"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>

                                        </asp:GridView>

                                    </div>

                                </div>


                            </asp:View>







                        </asp:MultiView>


                    </div>


                </div>
            </div>
        </div>
    </section>


    <!-- Modal -->


    <div id="myModal" class="modal fade" role="dialog">
        <div class="modal-dialog">


            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-bell"></i>System Notification</h4>
                </div>
                <div class="modal-body">
                    <h3>
                        <asp:Label ID="lblModalMessage" Font-Size="Large" runat="server" Text="Label"></asp:Label></h3>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>
            </div>

        </div>
    </div>

    <!--//  Modal -->


    <%-- Modal Opener --%>

    <script src="../plugins/moneyMask.js"></script>
    <script type="text/javascript">
        function openModal() { $('#myModal').modal('show'); }
    </script>

    <%--// Modal Opener --%>
</asp:Content>

