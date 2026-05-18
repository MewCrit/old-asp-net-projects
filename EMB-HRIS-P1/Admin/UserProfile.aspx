<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="UserProfile.aspx.vb" Inherits="Admin_UserProfile" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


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
            <section class="content">



                <div class="row">
                    <div class="col-md-12">

                        <div class="row">
                            <div class="col-md-6">
                                <div class="box box-info">
                                    <div class="box-header with-border">
                                         <i class="fa fa-user"></i>
                                        <h3 class="box-title"> User Profile </h3>
                                    </div>
                                    <!-- /.box-header -->
                                    <div class="box-body">
                                        <div class="col-md-12">
                                    <div style="text-align: center">
                                        <asp:Image ID="Image2" CssClass="user-image img-bordered img-circle" Height="190" Width="190" runat="server" />

                                        <br />
                                        <br />
                                        <asp:Label ID="lblName" Font-Size="X-Large" runat="server" Text="Label"></asp:Label>
                                        
                                        <br />
                                        <br />
                                            <br />
                                            <hr />
                                        <table class="pull-right ">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblLockMessage" Font-Bold="true" Font-Size="Large" runat="server" Text=""></asp:Label>
                                                    &nbsp;</td>
                                                <td>
                                                    <label class="switch">
                                                        <asp:CheckBox ID="ckLoeckedOut" AutoPostBack="true" runat="server" />
                                                        <span class="slider round"></span>
                                                    </label>
                                                </td>
                                                <td>&nbsp;&nbsp;
                                                            <asp:LinkButton ID="btnAutoReset" OnClientClick="return confirm('Users Password will Return to Default Password Continue? ')" CssClass="btn btn-app" runat="server"><i class="fa fa-refresh"></i> Password Auto Reset</asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>
                                    </div>
                                    <!-- /.box-body -->
                                </div>
                                <!-- /.box -->
                            </div>
                            <!-- /.col -->

                            <div class="col-md-6">
                                <div class="box box-info">
                                    <div class="box-header with-border">
                                        <i class="fa fa-edit"></i>
                                        <h3 class="box-title">Edit Profile</h3>
                                    </div>
                                    <!-- /.box-header -->
                                    <div class="box-body">

                                        <div class="col-md-12">

                                            <table width="70%" class="table table-bordered">
                                                <tr>
                                                    <td>ID Number</td>
                                                    <td>
                                                        <asp:TextBox ID="txtIDNumber1" CssClass="form-control " runat="server"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Office</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlOffice1" CssClass="form-control " runat="server"></asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td>Regional Office</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlRegionalOffice1" CssClass="form-control " runat="server"></asp:DropDownList></td>
                                                </tr>

                                                <tr>
                                                    <td>System role</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlRole1" CssClass="form-control " runat="server">
                                                            <asp:ListItem> </asp:ListItem>
                                                            <asp:ListItem Value="0">User</asp:ListItem>
                                                            <asp:ListItem Value="2">Executive</asp:ListItem>
                                                            <asp:ListItem Value="1">Admin</asp:ListItem>
                                                        </asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td>Appointment</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAppointment1" CssClass="form-control " runat="server"></asp:DropDownList></td>
                                                </tr>
                                                <tr>
                                                    <td>Date Hired</td>
                                                    <td>
                                                        <asp:TextBox ID="txtDateHired1" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:CalendarExtender ID="c3" PopupButtonID="txtDateHired1" PopupPosition="TopLeft" CssClass="cal_Theme1" runat="server" TargetControlID="txtDateHired1" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Date Regular</td>
                                                    <td>
                                                        <asp:TextBox ID="txtDateRegular1" CssClass="form-control" runat="server"></asp:TextBox>
                                                        <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtDateRegular" PopupPosition="TopLeft" CssClass="cal_Theme1" runat="server" TargetControlID="txtDateRegular1" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                    </td>
                                                </tr>
                                                                                                <tr>
                                                    <td>Position</td>
                                                    <td>
                                                        <asp:TextBox ID="txtPosition1" CssClass="form-control" runat="server"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td>Item-Code</td>
                                                    <td>
                                                        <asp:TextBox ID="txtItemCode1" CssClass="form-control" runat="server"></asp:TextBox></td>
                                                </tr>
                                                 <tr>
                                                    <td>Actual Salary</td>
                                                    <td>
                                                        <asp:TextBox ID="txtActualSalary" CssClass="form-control" runat="server"></asp:TextBox></td>
                                                </tr>
                                                <tr>
                                                    <td>Salary Grade</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlSalaryGrade1" CssClass="form-control " runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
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
                                                            <asp:ListItem>33</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Active</td>
                                                    <td> <asp:CheckBox ID="ckActive"  runat="server" /></td>
                                                </tr>
                                            </table>
                                            <div class="pull-right ">
                                                <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-save"></i> Save </asp:LinkButton>
                                            </div>

                                        </div>


                                    </div>
                                    <!-- /.box-body -->
                                </div>
                                <!-- /.box -->
                            </div>
                            <!-- /.col -->
                        </div>


                        <div class="box box-info">
                            <div class="box-header with-border">

                                <div>
                                     <h3><i class="fa  fa-briefcase"></i> Manage User Accessibility to all Modules.</h3>
                                </div>

                            </div>
                            <div class="box-body pad table-responsive">

                                 
                                <asp:Label ID="lblGid" Visible="false" runat="server" Text="Label"></asp:Label>

                     <div class="col-md-12">
                                    <link href="../bootstrap/Switcher.css" rel="stylesheet" />
                                    <div class="pull-right ">
                                        
                                    </div>
                                    
                                </div>
                             
                                <br />
                                <div class="col-md-12">
                                    <table width="70%">
                                        <tr>
                                            <td><b>Modules</b>
                                                <asp:DropDownList ID="ddlModuleRoles" AutoPostBack="true" CssClass="form-control" runat="server" /></td>
                                            <td>&nbsp;<b>Module Roles</b>
                                                &nbsp;<asp:DropDownList ID="ddlAccessLevel" AutoPostBack="true" CssClass="form-control" runat="server" /></td>
                                            <td>
                                                <br />
                                                <asp:Button ID="btnSaveApp" CssClass="btn btn-primary btn-flat " runat="server" Text="Save" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="10">
                                                <asp:Label ID="lblDescription" Font-Size="Medium" runat="server" Text="Label"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>


                                    <br />
                                </div>

                                <br />
                                <br />
                                <asp:GridView ID="GVModules" CssClass="table table-bordered table-striped" OnRowCommand="GVModules_RowCommand" OnRowDataBound="GVModules_RowDataBound" AutoGenerateColumns="false" Width="100%" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="Application" ItemStyle-Font-Size="Medium" HeaderText="Application" />
                                        <asp:BoundField DataField="AccessLevel" ItemStyle-HorizontalAlign="Center" HeaderText="Role" />
                                        <asp:BoundField DataField="AccessLevel" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium" HeaderText="AccessLevel" />
                                        <%--  <asp:TemplateField>
                                             <ItemTemplate>
                                                   <asp:LinkButton ID="btnRemove" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandName="Remove" CssClass="btn btn-xs btn-danger" data-toggle="tooltip" title="Remove Access"  runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>--%>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h5><i class="fa fa-close"></i>No Module Access</h5>
                                    </EmptyDataTemplate>
                                </asp:GridView>


                                <br />
                                <br />

                            </div>
                        </div>
                    </div>
                </div>
            </section>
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


            <asp:HiddenField ID="AccessLevel" runat="server" />

            <script src="../plugins/moneyMask.js"></script>
            <script type="text/javascript">
                function openModal() {
                    $('#myModal').modal('show');
                }

            </script>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

