<%@ Page Title="Records" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Records.aspx.vb" Inherits="Personnel_Records" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <section class="content">


        <div class="row">
            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">

                        <div class="pull-right">
                            <asp:LinkButton ID="btnOffice" CssClass="btn btn-flat btn-info" Width="150" runat="server"><i class="fa fa-building"></i> Office</asp:LinkButton>
                            <asp:LinkButton ID="btnRegionalOffice" CssClass="btn  btn-flat btn-info" Width="150" runat="server"><i class="fa fa-map"></i> Regional Office</asp:LinkButton>
                            <asp:LinkButton ID="btnAppointment" CssClass="btn  btn-flat btn-info" Width="150" runat="server"><i class="fa fa-black-tie"></i> Appointment</asp:LinkButton>
                            <asp:LinkButton ID="btnPDSVerions" CssClass="btn  btn-flat btn-info" Width="150" runat="server"><i class="fa fa-file-excel-o"></i> PDS Verions</asp:LinkButton>
                        </div>

                        <div class="pull-left ">
                            <h4><i class="fa  fa-archive"></i> RECORDS MANAGEMENT </h4>
                        </div>


                    </div>

                    <div class="box-body pad table-responsive">
                        <asp:MultiView ID="MultiView1" runat="server">


                            <%-- Office --%>
                            <asp:View ID="View1" runat="server">

                                <p>Office record page. Add and delete office.</p>




                                <br />


                                <div class="pull-right ">
                                    <asp:Label ID="lblCountOffice" Font-Size="Medium" runat="server" Text="Label"></asp:Label>
                                </div>


                                <button type="button" class="btn btn-primary btn-flat" data-toggle="modal" data-target="#AddOffice"><i class="fa fa-plus"></i></button>
                                <asp:GridView ID="GVOffice" CssClass="table table-bordered table-striped " OnRowCommand="GVOffice_RowCommand" AutoGenerateColumns="false" Width="100%" runat="server">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="30">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>.
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="OfficeCode" HeaderText="Code" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium" />
                                        <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-Font-Size="Medium" ItemStyle-Width="700" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnDelete" CommandName="Remove" OnClientClick="return confirm('Delete this Record?')" data-toggle="tooltip" ItemStyle-Width="50" CommandArgument='<%#Eval("id") %>' title="Delete" CssClass="btn btn-danger btn-xs" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                </asp:GridView>


                                <div id="AddOffice" class="modal fade" role="dialog">
                                    <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                            <div class="modal-header bg-primary ">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4 class="modal-title"><i class="fa fa-plus"></i> Add Office</h4>
                                            </div>
                                            <div class="modal-body">
                                                <table width="100%">
                                                    <tr>
                                                        <td>
                                                            <b>Office Code</b>
                                                            <asp:TextBox ID="txtOfficeCode" placeholder="Acronym of the Office eg: Human Resource Department - HRD" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>

                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <b>Description</b>
                                                            <asp:TextBox ID="txtDescription" placeholder="Name of the Office" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="modal-footer">
                                                <asp:Button ID="btnAddOffice" CssClass="btn btn-primary btn-flat" Width="150" runat="server" Text="Save" />

                                            </div>
                                        </div>

                                    </div>
                                </div>


                            </asp:View>


                            <%-- Regional Office --%>
                            <asp:View ID="View2" runat="server">

                                <p>Add Regional Offices</p>


                                <br />

                                <div class="pull-right ">
                                    <asp:Label ID="lblRegionalCount" Font-Size="Medium" runat="server" Text="Label"></asp:Label>
                                </div>

                                <button type="button" class="btn btn-primary btn-flat" data-toggle="modal" data-target="#AddRegionalOffice"><i class="fa fa-plus"></i></button>
                                <asp:GridView ID="GVRegional" CssClass="table table-bordered table-striped table-hover" OnRowCommand="GVRegional_RowCommand" AutoGenerateColumns="false" Width="100%" runat="server">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>.
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:BoundField DataField="Regional" HeaderText="Regional" ItemStyle-Font-Size="Medium" SortExpression="Regional" />
                                        <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-Font-Size="Medium" SortExpression="Regional" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server" OnClientClick="return confirm('Are you sure you want to remove this Regional Office?')" data-toggle="tooltip" title="Remove"><i class="fa fa-close"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h5><i class="fa fa-close"></i>No records Found</h5>
                                    </EmptyDataTemplate>
                                </asp:GridView>



                                <div id="AddRegionalOffice" class="modal fade" role="dialog">
                                    <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                            <div class="modal-header bg-primary ">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4 class="modal-title"><i class="fa fa-plus"></i> Add Regional Office</h4>
                                            </div>
                                            <div class="modal-body">
                                                <table width="100%">
                                                    <tr>
                                                        <td>
                                                            <b>Regional Office Code</b>
                                                            <asp:TextBox ID="txtRegionalCode" CssClass="form-control " placeholder="Code eg: Region 4A - R4A" runat="server"></asp:TextBox>
                                                        </td>


                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <b>Description</b>
                                                            <asp:TextBox ID="txtRegionalDescription" CssClass="form-control " placeholder="Description" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="modal-footer">
                                                <asp:Button ID="btnSaveRegional" runat="server" CssClass="btn btn-primary btn-flat" Width="150" Text="Save" />

                                            </div>
                                        </div>

                                    </div>
                                </div>


                            </asp:View>


                            <%-- Appointment --%>
                            <asp:View ID="View3" runat="server">

                                <p>Employees appointment status record page. Add and delete employees appointment status.</p>


                                <br />

                                <div class="pull-right ">
                                    <asp:Label ID="lblCountAppointment" Font-Size="Medium" runat="server" Text="Label"></asp:Label>
                                </div>
                                <button type="button" class="btn btn-primary btn-flat" data-toggle="modal" data-target="#AddAppointment"><i class="fa fa-plus"></i></button>

                                <asp:GridView ID="GVAppointment" CssClass="table table-bordered table-striped " OnRowCommand="GVAppointment_RowCommand" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="30">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>.
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Appointment" HeaderText="Appointment" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnDelete" CommandName="Remove" OnClientClick="return confirm('Delete this Record?')" data-toggle="tooltip" ItemStyle-Width="50" CommandArgument='<%#Eval("id") %>' title="Delete" CssClass="btn btn-danger btn-xs" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>

                                </asp:GridView>

                                <div id="AddAppointment" class="modal fade" role="dialog">
                                    <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                            <div class="modal-header bg-primary ">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4 class="modal-title"><i class="fa fa-plus"></i> Add Appointment</h4>
                                            </div>
                                            <div class="modal-body">
                                                <table width="100%">
                                                    <tr>
                                                        <td>
                                                            <b>Appointment</b>
                                                            <asp:TextBox ID="txtAppointment" placeholder="Appointment eg: Regular" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>

                                                    </tr>
                                                </table>

                                            </div>
                                            <div class="modal-footer">
                                                <asp:Button ID="btnAddAppointment" CssClass="btn btn-primary btn-flat" Width="150" runat="server" Text="Save" />

                                            </div>
                                        </div>

                                    </div>
                                </div>

                            </asp:View>


                            <%-- PDS Verions --%>
                            <asp:View ID="View4" runat="server">
                                <p>Add new Personal Data Sheet Versions. Versions of PDS will be given by HRD</p>



                                <br />
                                <div class="pull-right ">
                                    <asp:Label ID="lblPDSCount" Font-Size="Medium" runat="server" Text="Label"></asp:Label>
                                </div>
                                <button type="button" class="btn btn-primary btn-flat" data-toggle="modal" data-target="#AddPDS"><i class="fa fa-plus"></i></button>

                                <asp:GridView ID="GVPDSVersion" AutoGenerateColumns="false" DataKeyNames="id" OnRowDataBound="GVPDSVersion_RowDataBound" OnRowCommand="GVPDSVersion_RowCommand" CssClass="table table-bordered table-striped " runat="server">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="btnVersion" NavigateUrl='<%#Eval("FilePath") %>' runat="server" Font-Size="Medium"><%#Eval("PDSVersion") %></asp:HyperLink>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="UseVerion" ItemStyle-HorizontalAlign="Center" HeaderText="Used" />
                                        <asp:BoundField DataField="DateAdded" HeaderText="Date Added" />
                                        <asp:TemplateField HeaderText="Actions">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnActives" CommandName="Select" data-toggle="tooltip" runat="server"> </asp:LinkButton>
                                                <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandName="Remove" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Are you sure you want to remove this record?')" data-toggle="tooltip" title="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                                <div id="AddPDS" class="modal fade" role="dialog">
                                    <div class="modal-dialog">

                                        <!-- Modal content-->
                                        <div class="modal-content">
                                            <div class="modal-header bg-primary ">
                                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                <h4 class="modal-title"><i class="fa fa-plus"></i> Add PDS Version</h4>
                                            </div>
                                            <div class="modal-body">
                                                <table width="100%">
                                                    <tr>

                                                        <td><b>Add New PDS Version:</b>
                                                            <asp:TextBox ID="txtPDSVersions" CssClass="form-control" placeholder="Add PDS Versions name eg: PDS2.1" runat="server"></asp:TextBox>
                                                        </td> 
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <br />
                                                            <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <div class="modal-footer">
                                                <asp:Button ID="btnSavePDS" Width="150" CssClass="btn btn-primary btn-flat" runat="server" Text="Save" />

                                            </div>
                                        </div>

                                    </div>
                                </div>

                            </asp:View>


                        </asp:MultiView>

                    </div>


                </div>
            </div>
        </div>
    </section>



    <%-- Modal --%>


    <%--   Message --%>


    <div id="myModal3" class="modal fade" role="dialog">
        <div class="modal-dialog">


            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification  </h4>
                </div>
                <div class="modal-body">

                    <asp:Label ID="lblMessage" runat="server" Font-Size="Medium" Text=" "></asp:Label>


                </div>
                <div class="modal-footer">
                </div>
            </div>

        </div>
    </div>

    <%--  / Message --%>



    <div id="myModal4" class="modal fade" role="dialog">
        <div class="modal-dialog">


            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-sort"></i>Sort  </h4>
                </div>
                <div class="modal-body">

                    <table width="100%">
                        <tr>

                            <td>Salary Grade
                                 <asp:DropDownList ID="ddlSalaryGrade" AutoPostBack="true" CssClass="form-control " runat="server">
                                     <asp:ListItem> </asp:ListItem>
                                     <asp:ListItem>1</asp:ListItem>
                                     <asp:ListItem>2</asp:ListItem>
                                     <asp:ListItem>3</asp:ListItem>
                                     <asp:ListItem>4</asp:ListItem>
                                     <asp:ListItem>5</asp:ListItem>
                                     <asp:ListItem>6</asp:ListItem>
                                     <asp:ListItem>7</asp:ListItem>
                                     <asp:ListItem>8</asp:ListItem>
                                     <asp:ListItem>9</asp:ListItem>
                                     <asp:ListItem>10</asp:ListItem>
                                     <asp:ListItem>11</asp:ListItem>
                                     <asp:ListItem>12</asp:ListItem>
                                     <asp:ListItem>13</asp:ListItem>
                                     <asp:ListItem>14</asp:ListItem>
                                     <asp:ListItem>15</asp:ListItem>
                                     <asp:ListItem>16</asp:ListItem>
                                     <asp:ListItem>17</asp:ListItem>
                                     <asp:ListItem>18</asp:ListItem>
                                     <asp:ListItem>19</asp:ListItem>
                                     <asp:ListItem>20</asp:ListItem>
                                     <asp:ListItem>21</asp:ListItem>
                                     <asp:ListItem>22</asp:ListItem>
                                     <asp:ListItem>23</asp:ListItem>
                                     <asp:ListItem>24</asp:ListItem>
                                     <asp:ListItem>25</asp:ListItem>
                                     <asp:ListItem>26</asp:ListItem>
                                     <asp:ListItem>27</asp:ListItem>
                                     <asp:ListItem>28</asp:ListItem>
                                     <asp:ListItem>29</asp:ListItem>
                                     <asp:ListItem>30</asp:ListItem>
                                     <asp:ListItem>31</asp:ListItem>
                                     <asp:ListItem>32</asp:ListItem>

                                 </asp:DropDownList></td>
                            <td>Office
                                                      <asp:DropDownList ID="ddlOffice" AutoPostBack="true" CssClass="form-control " runat="server">
                                                      </asp:DropDownList>
                            </td>
                        </tr>
                    </table>

                </div>
                <div class="modal-footer">
                </div>
            </div>

        </div>
    </div>

    <asp:HiddenField ID="AccessLevel" runat="server" />

    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        function openModal1() {
            $('#myModal2').modal('show');
        }
        function openModal2() {
            $('#myModal3').modal('show');
        }
        function openModal3() {
            $('#myModal4').modal('show');
        }
    </script>


</asp:Content>

