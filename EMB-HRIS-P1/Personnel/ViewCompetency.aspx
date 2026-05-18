<%@ Page Title="" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="ViewCompetency.aspx.vb" Inherits="Personnel_ViewCompetency" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">

        <div class="row">

            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">
                        <h4><i class="  fa fa-wrench"></i>
                            <asp:Label ID="lblCoreCompetency" Font-Bold="true" runat="server" Text="Label"></asp:Label>
                        </h4>

                        <br />
                        <div class="pull-right">
                            <table>
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="btnCoreDescription" CssClass="btn btn-primary btn-flat" runat="server">Core Indicators</asp:LinkButton></td>
                                    <td>
                                        <asp:LinkButton ID="btnNew" CssClass="btn btn-primary btn-flat" runat="server">New Core Indicators</asp:LinkButton></td>
                                    <td>
                                        <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" runat="server">Edit / Remove Competency</asp:LinkButton></td>
                                </tr>
                            </table>
                        </div>
                        <br />


                        <asp:MultiView ID="MultiView1" runat="server">

                            <%-- Core Indicators --%>
                            <asp:View ID="View1" runat="server">
                                <br />
                                <h4><b><i class="fa  fa-map-marker"></i> LEGEND</b>:</h4>
                                <p>Competency Level  (<b>B</b> - basic; <b>I</b> - intermediate; <b>A</b> - advance; <b>S</b> - superior)</p>
                                <div class="nav-tabs-custom">
                                    <ul class="nav nav-tabs">
                                        <li class="active"><a href="#tab_1" data-toggle="tab"><b>BASIC</b> <span class="badge bg-red">
                                            <asp:Label ID="CountBasic" runat="server" Text="0"></asp:Label></span></a></li>
                                        <li><a href="#tab_2" data-toggle="tab"><b>INTERMEDIATE</b> <span class="badge bg-red">
                                            <asp:Label ID="CountIntermediate" runat="server" Text="0"></asp:Label></span></a></li>
                                        <li><a href="#tab_3" data-toggle="tab"><b>ADVANCE</b> <span class="badge bg-red">
                                            <asp:Label ID="CountAdvance" runat="server" Text="0"></asp:Label></span></a></li>
                                        <li><a href="#tab_4" data-toggle="tab"><b>SUPERIOR</b> <span class="badge bg-red">
                                            <asp:Label ID="CountSuperior" runat="server" Text="0"></asp:Label></span></a></li>

                                    </ul>
                                    <div class="tab-content">
                                        <div class="tab-pane active" id="tab_1">

                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <h3>Basic</h3>

                                                    <p>
                                                        <asp:Label ID="lblBasic" runat="server" Text="Label"></asp:Label>
                                                    </p>
                                                    <hr />
                                                    <h3>Competency Indicators</h3>
                                                    <asp:GridView ID="GvBasic" CssClass="table table-bordered table-hover" OnRowCommand="GvBasic_RowCommand" HeaderStyle-CssClass="hidden " AutoGenerateColumns="false" runat="server">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <%#Container.DataItemIndex + 1 %>.
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Indicators" ItemStyle-Font-Size="Medium" SortExpression="Indicators" />
                                                            <asp:TemplateField HeaderText="Remove">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Remove Indicator?')" data-toggle="tooltip" title="Remove" CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>




                                        </div>
                                        <!-- /.tab-pane -->
                                        <div class="tab-pane" id="tab_2">


                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <h3>Intermediate</h3>
                                                    <p>
                                                        <asp:Label ID="lblIntermediate" runat="server" Text="Label"></asp:Label>
                                                    </p>

                                                    <hr />
                                                    <h3>Competency Indicators</h3>
                                                    <asp:GridView ID="GVIntermediate" CssClass="table table-bordered table-hover" OnRowCommand="GVIntermediate_RowCommand" HeaderStyle-CssClass="hidden " AutoGenerateColumns="false" runat="server">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <%#Container.DataItemIndex + 1 %>.
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Indicators" ItemStyle-Font-Size="Medium" SortExpression="Indicators" />
                                                            <asp:TemplateField HeaderText="Remove">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Remove Indicator?')" data-toggle="tooltip" title="Remove" CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                        <!-- /.tab-pane -->
                                        <div class="tab-pane" id="tab_3">

                                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                                <ContentTemplate>

                                                    <h3>Advance</h3>
                                                    <p>
                                                        <asp:Label ID="lblAdvance" runat="server" Text="Label"></asp:Label>

                                                    </p>
                                                    <hr />
                                                    <h3>Competency Indicators</h3>
                                                    <asp:GridView ID="GVAdvance" CssClass="table table-bordered table-hover" HeaderStyle-CssClass="hidden " OnRowCommand="GVAdvance_RowCommand" AutoGenerateColumns="false" runat="server">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <%#Container.DataItemIndex + 1 %>.
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Indicators" ItemStyle-Font-Size="Medium" SortExpression="Indicators" />
                                                            <asp:TemplateField HeaderText="Remove">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Remove Indicator?')" data-toggle="tooltip" title="Remove" CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                        <!-- /.tab-pane -->
                                        <div class="tab-pane" id="tab_4">

                                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                                <ContentTemplate>
                                                    <h3>Superior</h3>
                                                    <p>
                                                        <asp:Label ID="lblSuperior" runat="server" Text="Label"></asp:Label>

                                                    </p>
                                                    <hr />
                                                    <h3>Competency Indicators</h3>
                                                    <asp:GridView ID="GVSuperior" CssClass="table table-bordered table-hover" HeaderStyle-CssClass="hidden " OnRowCommand="GVSuperior_RowCommand" AutoGenerateColumns="false" runat="server">
                                                        <Columns>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <%#Container.DataItemIndex + 1 %>.
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField DataField="Indicators" ItemStyle-Font-Size="Medium" SortExpression="Indicators" />
                                                            <asp:TemplateField HeaderText="Remove">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Remove Indicator?')" data-toggle="tooltip" title="Remove" CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>

                                        </div>
                                    </div>
                                    <!-- /.tab-content -->
                                </div>
                            </asp:View>


                            <%-- New Core Indicator --%>
                            <asp:View ID="View2" runat="server">
                                <br />
                                <p>Add Competency Indicator for this Competency.</p>
                                <div class="col-md-12">
                                    <br />
                                    <div class="form-group">
                                        <b>Level</b>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" ValidationGroup="Indicator" ControlToValidate="Levels" runat="server" Display="Static" ErrorMessage="*Level is Required"></asp:RequiredFieldValidator>
                                        <asp:DropDownList ID="Levels" CssClass="form-control " runat="server">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem>BASIC</asp:ListItem>
                                            <asp:ListItem>INTERMEDIATE</asp:ListItem>
                                            <asp:ListItem>ADVANCE</asp:ListItem>
                                            <asp:ListItem>SUPERIOR</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="form-group">
                                        <b>Description</b>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" ValidationGroup="Indicator" ControlToValidate="Description" runat="server" Display="Static" ErrorMessage="*Description is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Description" CssClass="form-control " TextMode="MultiLine" Height="150px" runat="server"></asp:TextBox>
                                    </div>
                                    <br />
                                    <div style="text-align: center">
                                        <asp:LinkButton ID="btnSaveIndicator" CssClass="btn btn-success btn-flat btn-lg" ValidationGroup="Indicator" Width="150" runat="server">Save</asp:LinkButton>

                                    </div>
                                </div>

                            </asp:View>


                            <%-- Edit Competency --%>
                            <asp:View ID="View3" runat="server">
                                <br />
                                <div class="col-md-12">
                                    <h4>Functional Competency </h4>
                                    <div class="form-group">
                                        <b>Code</b>
                                        <asp:RequiredFieldValidator ID="rq1" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Code" Display="Static" runat="server" ErrorMessage="*Code is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Code" CssClass="form-control " placeholder="eg: EO1" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">
                                        <b>Competency</b>
                                        <asp:RequiredFieldValidator ID="rq2" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Competencies" Display="Static" runat="server" ErrorMessage="*Competency is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Competencies" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">
                                        <b>Definition</b>
                                        <asp:RequiredFieldValidator ID="rq3" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Definition" runat="server" Display="Static" ErrorMessage="*Definition is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Definition" CssClass="form-control " TextMode="MultiLine" Height="150px" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">
                                        <b>Office</b>
                                        <asp:RequiredFieldValidator ID="rq4" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Office" runat="server" Display="Static" ErrorMessage="*Office is Required"></asp:RequiredFieldValidator>
                                        <asp:DropDownList ID="Office" CssClass="form-control " runat="server" />
                                    </div>
                                    <h4>Levels</h4>
                                    <div class="form-group">
                                        <b>Basic</b>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Basic" runat="server" Display="Static" ErrorMessage="*Basic is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Basic" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">
                                        <b>Intermediate</b>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Intermediate" runat="server" Display="Static" ErrorMessage="*Intermediate is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Intermediate" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">
                                        <b>Advance</b>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Advance" runat="server" Display="Static" ErrorMessage="*Advance is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Advance" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>
                                    <div class="form-group">
                                        <b>Superior</b>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Superior" runat="server" Display="Static" ErrorMessage="*Superior is Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Superior" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>

                                    <br />
                                    <div style="text-align: center">
                                        <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat btn-lg" ValidationGroup="Competency" Width="150" runat="server">Save</asp:LinkButton>
                                        <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat btn-lg" Width="150" OnClientClick="return confirm('Are you sure you want to remove this Competency and all of its contents?')" runat="server">Remove</asp:LinkButton>

                                    </div>

                                </div>
                            </asp:View>


                        </asp:MultiView>


                    </div>
                </div>
            </div>
        </div>
    </section>

    <asp:HiddenField ID="AccessLevel" runat="server" />

    <div id="notificationModal" class="modal fade" role="dialog">
        <div class="modal-dialog">


            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-bell"></i>System Notification  </h4>
                </div>
                <div class="modal-body">

                    <asp:Label ID="lblMessage" runat="server" Font-Size="Medium" Text=" "></asp:Label>


                </div>
                <div class="modal-footer">
                </div>
            </div>

        </div>
    </div>

    <script>
        function openModal() {
            $('#notificationModal').modal('show');
        }
    </script>

</asp:Content>

