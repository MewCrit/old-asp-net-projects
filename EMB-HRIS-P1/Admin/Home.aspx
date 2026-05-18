<%@ Page Title="" Language="VB" MasterPageFile="~/Admin/MasterPage.master" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" AutoEventWireup="false" CodeFile="Home.aspx.vb" Inherits="Admin_Home" %>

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
                        <div class="box box-info">
                            <div class="box-header with-border">

                                <div>
                                    <h3><i class="fa fa-users"></i> Users Management</h3>
                                </div>

                            </div>
                            <div class="box-body pad table-responsive">

                                <asp:MultiView ID="MultiView1" runat="server">


                                    <%-- User View --%>
                                    <asp:View ID="View1" runat="server">
                                        <p>User management page add, edit, add module access to users, lock or unlock their account and reset their passwords.</p>

                                        <br />

                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat" Width="150" data-toggle="tooltip" title="Click to Search" runat="server"><i class="fa fa-search"></i>  Search</asp:LinkButton><asp:Button ID="btnAduUser" data-toggle="tooltip" title="Add New User" CssClass="btn btn-flat btn-primary" runat="server" Text="Add New User" />
                                        </div>

                                        <div class="input-group">
                                            <span class="input-group-addon"><i class="fa fa-search"></i></span>
                                            <asp:TextBox ID="txtSearch" AutoPostBack="true" CssClass="form-control " Width="100%" placeholder="  Search Employee here.." runat="server"></asp:TextBox>

                                        </div>
                                        <br />
                                        <div class="pull-right ">
                                            <asp:LinkButton ID="btnGrid" CssClass="btn btn-sm btn-primary " data-toggle="tooltip" title="Grid View" runat="server"><i class="fa fa-table "></i></asp:LinkButton>
                                            <asp:LinkButton ID="btnPortfolio" CssClass="btn btn-sm btn-primary " data-toggle="tooltip" title="Portfolio View" runat="server"><i class="fa fa-picture-o "></i></asp:LinkButton>
                                        </div>

                                        <div class="pull-left">
                                            <asp:DropDownList ID="ddlFilterRegionalOffice" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>
                                        </div>

                                        <br />
                                        <br />
                                        <%-- Portfolio View --%>
                                        <asp:Repeater ID="Repeater1" OnItemDataBound="Repeater1_ItemDataBound" runat="server">
                                            <ItemTemplate>

                                                <div class="col-md-3 col-sm-3 col-xs-12 profile_details" style="border: solid 1px; border-color: #bdc3c7">

                                                    <div class="col-sm-12">
                                                        <h4 class="brief" style="background-color: #2980b9; color: white; padding: 10px">
                                                            <asp:Label ID="lblUsers" runat="server" Text='<%#Eval("UserName") %>' /></h4>
                                                        <div class="left col-xs-7">
                                                            <h5><%#Eval("Position") %></h5>
                                                            <%#Eval("Office") %><br />
                                                            <asp:Label ID="lblPresent" runat="server" Text='<%#Eval("Present") %>' />
                                                        </div>
                                                        <div class="right col-xs-5 text-center">
                                                            <asp:ImageButton ID="Image1" ImageUrl='<%#Eval("PhotoPath") %>' CommandArgument='<%#Eval("UserId") %>' CommandName="ViewProfile" CssClass="img-circle img-bordered " Height="90" Width="90" runat="server" />

                                                        </div>
                                                    </div>


                                                </div>


                                            </ItemTemplate>
                                        </asp:Repeater>



                                        <%-- Gridview --%>

                                        <asp:GridView ID="GridView1" AutoGenerateColumns="false" AllowPaging="true" DataKeyNames="UserId" OnRowCommand="GridView1_RowCommand" OnPageIndexChanging="GridView1_PageIndexChanging" PageSize="50" OnRowDataBound="GridView1_RowDataBound" CssClass="table table-bordered table-hover table-striped" Width="100%" runat="server">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>.
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Username">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnSelect" CommandName="Select" runat="server"><%#Eval("UserName") %></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:BoundField DataField="EmployeeNumber" HeaderText="Employee Number" />
                                                <asp:BoundField DataField="Contact" HeaderText="Contact" />
                                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                                <asp:BoundField DataField="Position" HeaderText="Position" />
                                                <asp:BoundField DataField="Office" HeaderText="Office" />
                                                <asp:BoundField DataField="DateHired" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                                <asp:BoundField DataField="Present" HeaderText="Present" />

                                                <asp:BoundField DataField="UserName" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " />


                                            </Columns>
                                            <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                        </asp:GridView>



                                    </asp:View>


                                    <%-- Add New User --%>
                                    <asp:View ID="View2" runat="server">

                                        <div>
                                        </div>

                                        <div class="box-header with-border">

                                            <div class="pull-right ">
                                                <asp:LinkButton ID="btnBack" CssClass="btn  btn-primary btn-flat" runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton>
                                            </div>

                                            <p>
                                                Employee Registration Page. Create new user for simple user or system admin. Remember to advice the user to change their password.
                                            </p>


                                            <br />

                                            <div class="col-lg-12 ">


                                                <table width="100%" class="table-bordered table">
                                                    <tr>
                                                        <td><b>Username</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtUserName" CssClass="form-control" placeholder="Provide the Full name of the User" runat="server"></asp:TextBox></td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Register" ControlToValidate="txtUserName" CssClass="field-validation-error" ForeColor="Red" ErrorMessage="The user name field is required." /></td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Password</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtPassword" TextMode="Password" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Register" ControlToValidate="txtPassword" CssClass="field-validation-error" ForeColor="Red" ErrorMessage="The password field is required." /></td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Confirm Password</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtConfirmPassword" TextMode="Password" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtPassword" ControlToValidate="txtConfirmPassword" CssClass="field-validation-error" ForeColor="Red" ValidationGroup="Register" Display="Dynamic" ErrorMessage="The password and confirmation password do not match." /></td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Employee Number</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtIdNo" placeholder="ID Number" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtEmail" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="The email address field is required." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Email</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtEmail" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="The email address field is required." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>System Role</b></td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlRole" CssClass="form-control" runat="server">
                                                                <asp:ListItem> </asp:ListItem>
                                                                <asp:ListItem Value="0">User</asp:ListItem>
                                                                <asp:ListItem Value="2">Executive</asp:ListItem>
                                                                <asp:ListItem Value="1">Admin</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlRole" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Role of User in the System is Required." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Regional Office</b></td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlRegionalOffice" CssClass="form-control" runat="server"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="ddlRegionalOffice" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Regional Office is Required." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Office</b></td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlOffice" CssClass="form-control" runat="server"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="ddlOffice" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Designated Office is Required." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Appointment</b></td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlAppointmentStatus" CssClass="form-control" runat="server"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlAppointmentStatus" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Appointment is Required." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td></td>
                                                        <td>Please choose a date field if the user is Contract or Regular</td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Date of Contract</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtDateHired" placeholder="Click to open Calendar" AutoComplete="Off" CssClass="form-control " runat="server"></asp:TextBox>
                                                            <asp:CalendarExtender ID="c2" PopupButtonID="txtDateHired" PopupPosition="TopLeft" CssClass="cal_Theme1" runat="server" TargetControlID="txtDateHired" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                        </td>
                                                        <td>
 
                                                        </td>
                                                    </tr>
                                                     <tr>
                                                        <td><b>Date Hired</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtDateRegular" placeholder="Click to open Calendar" AutoComplete="Off" CssClass="form-control " runat="server"></asp:TextBox>
                                                            <asp:CalendarExtender ID="c6" PopupButtonID="txtDateRegular" PopupPosition="TopLeft" CssClass="cal_Theme1" runat="server" TargetControlID="txtDateRegular" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                        </td>
                                                        <td>
                                                              
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Job Position</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtPlantilla" placeholder=" " CssClass="form-control " runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtPlantilla" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Job Position." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Item-Code</b></td>
                                                        <td>
                                                            <asp:TextBox ID="txtItemCode" CssClass="form-control " placeholder="Place Item-Code for Regular Position leave it blank for Job Order" runat="server"></asp:TextBox></td>
                                                        <td></td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Salary Grade</b></td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlSalaryGrade" CssClass="form-control " runat="server">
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
                                                            </asp:DropDownList></td>
                                                        <td>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" Display="Dynamic" ControlToValidate="txtPlantilla" CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Salary Grade is Required. For contractual match your salary equivalent to regular positions." />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td><b>Actual Salary</b></td>
                                                         <td>
                                                             <asp:TextBox ID="txtActualSalary" CssClass="form-control" runat="server"></asp:TextBox>
                                                         </td>
                                                    </tr>
                                                    <tr>
                                                        <td></td>
                                                        <td>
                                                            <div style="text-align: right">
                                                                <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat  " ValidationGroup="Register" Width="150" runat="server">  Save</asp:LinkButton>
                                                            </div>
                                                        </td>
                                                    </tr>
                                                </table>




                                            </div>

                                        </div>






                                    </asp:View>



                                    <%-- View/Edit User --%>
                                    <%--<asp:View ID="View3" runat="server">



                                        <asp:Label ID="lblGid" Visible="false" runat="server" Text="Label"></asp:Label>


                                        <hr />

                                        <div class="col-md-12">
                                            <link href="../bootstrap/Switcher.css" rel="stylesheet" />
                                            <div class="pull-right ">
                                                <table>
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

                                            <h3><i class="fa  fa-edit"></i> Edit User</h3>
                                        </div>
                                        <br />
                                        <br />

                                        <div class="col-md-4">
                                            <div style="text-align: center">
                                                <asp:Image ID="Image2" CssClass="user-image img-bordered img-circle" Height="190" Width="190" runat="server" />

                                                <br />
                                                <br />
                                                <asp:Label ID="lblName" Font-Size="X-Large" runat="server" Text="Label"></asp:Label>


                                            </div>
                                        </div>
                                        <div class="col-md-8">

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
                                            </table>
                                            <div class="pull-right ">
                                                <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-save"></i> Save </asp:LinkButton>
                                            </div>

                                        </div>

                                        <div class="col-md-12">
                                            <h3><i class="fa  fa-briefcase"></i> Manage User Accessibility to all Modules.</h3>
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
                                        <asp:GridView ID="GVModules" CssClass="table table-bordered table-striped" OnRowCommand="GVModules_RowCommand" OnRowDataBound="GVModules_RowDataBound" AutoGenerateColumns="false" Width="70%" runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Application" ItemStyle-Font-Size="Medium" HeaderText="Application" />
                                                <asp:BoundField DataField="AccessLevel" ItemStyle-HorizontalAlign="Center" HeaderText="Role" />
                                                <asp:BoundField DataField="AccessLevel" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium" HeaderText="AccessLevel" />
                                                <%--  <asp:TemplateField>
                                             <ItemTemplate>
                                                   <asp:LinkButton ID="btnRemove" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandName="Remove" CssClass="btn btn-xs btn-danger" data-toggle="tooltip" title="Remove Access"  runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"></i>No Module Access</h5>
                                            </EmptyDataTemplate>
                                        </asp:GridView>


                                        <br />
                                        <br />

                                    </asp:View>--%>




                                </asp:MultiView>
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
                            <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification</h4>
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
                 $(document).ready(function () {
                        $('input').iCheck({
                            checkboxClass: 'icheckbox_flat-blue',
                            radioClass: 'iradio_flat-blue'
                        });
                    }); 
            </script>


        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

