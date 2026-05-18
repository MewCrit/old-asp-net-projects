<%@ Page Title="" Language="VB" MasterPageFile="~/Personnel/site.master" MaintainScrollPositionOnPostback="true" AutoEventWireup="false" CodeFile="Profile.aspx.vb" Inherits="Personnel_Profile" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <link href="../bootstrap/profileHeader.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="hero">
        <a id="home" name="home"></a>
        <div class="container">

            <div class="grid">
                <div class="col-1-2">
                    <h1>
                        <asp:Label ID="lblName" Font-Size="XX-Large" Font-Bold="true" ForeColor="White" runat="server" Text=" "></asp:Label><br />
                    </h1>
                    <h2>

                        <asp:Label ID="lblPosition" Font-Size="Medium" runat="server" ForeColor="White"> </asp:Label>
                        <br />
                        <asp:Label ID="lblOffice" Font-Size="Medium" runat="server" ForeColor="White" Text=" "></asp:Label>
                        <asp:Label ID="lblSalaryGrade" Font-Size="Larger" Visible="false" ForeColor="White" runat="server" Text=" "></asp:Label>

                    </h2>

                </div>
                <div class="col-1-2">
                    <asp:ImageButton ID="UserImage" CssClass="profile-user-img img-responsive img-circle" data-toggle="modal" data-target="#myModal" OnClientClick="return false;" Width="220" Height="220" runat="server" />

                </div>
            </div>
        </div>
    </section>




    <div class="row">



        <asp:MultiView ID="Multiview1" runat="server">

            <%-- Profile --%>

            <asp:View runat="server">

                <div>
                    <div class="box box-header " style="background-color: #34495e; color: white">


                        <div class="pull-right">

                            <asp:LinkButton ID="btnEdit" CssClass="btn btn-info btn-flat" data-toggle="modal" data-target="#myModal1" runat="server"><i class="fa fa-edit"></i> Edit Profile</asp:LinkButton>
                            <a href="../Portal/Home.aspx" data-toggle="tooltip" title="Redirects you to portal" class="btn btn-info btn-flat"><i class="fa fa-home"></i> Back To Portal</a>
                            <asp:LinkButton ID="btnChangePassword" data-toggle="tooltip" title="Change password page" class="btn btn-info btn-flat" runat="server"><i class="fa fa-refresh"></i> Change Password</asp:LinkButton>
                            <button type="button" class="btn btn-info btn-flat" data-toggle="modal" data-target="#PointModal"><i class="fa fa-gears"></i> Settings</button>
                            &nbsp;  &nbsp;
                        </div>


                    </div>
                </div>

                <div class="col-md-12">



                    <div class="col-md-6">
                        <div class="panel panel-primary">
                            <div class="panel-heading">
                                <h3 class="panel-title"><i class="fa fa-user"></i> About</h3>
                            </div>
                            <div class="panel-body">
                                <div class="nav-tabs-custom">
                                    <ul class="nav nav-tabs">
                                        <li class="active"><a href="#tab_1" data-toggle="tab"><i class="fa fa-pencil"></i>About</a> </li>
                                        <li><a href="#tab_2" data-toggle="tab"><i class="fa fa-user"></i>Profile</a></li>

                                    </ul>
                                    <div class="tab-content">
                                        <div class="tab-pane active" id="tab_1">
                                            <div style="height: 250px; overflow: auto;">

                                                <br />

                                                <p>
                                                    <asp:Label ID="lblAbout" Font-Size="Medium" runat="server" Text="Lorem ipsum dolor sit amet, consectetur adipiscing elit "></asp:Label></p>

                                            </div>
      



                                        </div>
                                        <div class="tab-pane" id="tab_2">
                                            <div style="height: 270px; overflow: auto;">
                                                <br />
                                                <div class="col-md-12">
                                                    <table width="100%" class="table table-bordered ">
                                                        <tr>
                                                            <td>Employee ID : </td>
                                                            <td>
                                                                <asp:Label ID="lblID" runat="server" Text=" "></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>Contact :</td>
                                                            <td>
                                                                <asp:Label ID="lblContact" runat="server" Text=" "></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>Email :</td>
                                                            <td>
                                                                <asp:Label ID="lblEmail" runat="server" Text=" "></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>Date Hired :</td>
                                                            <td>
                                                                <asp:Label ID="lblHired" runat="server" Text=" "></asp:Label></td>
                                                        </tr>
                                                        <tr>
                                                            <td>Appointment :</td>
                                                            <td> <asp:Label ID="lblStatus" runat="server" Text=" "></asp:Label></td>
                                                        </tr>
                                                          <tr>
                                                            <td>Years in Service :</td>
                                                            <td> <asp:Label ID="lblYearsService" runat="server" Text=" "></asp:Label></td>
                                                        </tr>
                                                    </table>
                                                </div>



                                            </div>

                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>


                    </div>

                    <div class="col-md-6">
                        <div class="panel panel-primary">
                            <div class="panel-heading">
                                <h3 class="panel-title"><i class="glyphicon glyphicon-star "></i> Point System </h3>
                            </div>
                            <div class="panel-body">
                                <div class="row  ">
                                    <link href="../plugins/css-circle/css-circle/css/circle.css" rel="stylesheet" />
                                    <table width="100%">
                                        <tr>
                                            <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                                            <td>
                                                <div id="divPercentage" class="c100 p0 big" runat="server">
                                                    <span>
                                                        <asp:Label ID="lblPercent" runat="server" Text="0%"></asp:Label>% </span>
                                                    <div class="slice">
                                                        <div class="bar"></div>
                                                        <div class="fill"></div>
                                                    </div>
                                                </div>
                                                <br />
                                                <asp:Label ID="lblRank" Font-Italic="true" Font-Bold="true" Font-Size="XX-Large" runat="server" Text="Label"></asp:Label>
                                                <br />
                                                <ul class="">
                                                    <li>
                                                        <asp:Label ID="lblEducation" ForeColor="#1abc9c" runat="server" Text="Education : 5"></asp:Label>
                                                    </li>
                                                    <li>
                                                        <asp:Label ID="lblEligibility" ForeColor="#e74c3c" runat="server" Text="Eligibility: 3 "></asp:Label></li>
                                                    <li>
                                                        <asp:Label ID="lblWorkExperience" ForeColor="#3498db" runat="server" Text="WorkExperience: 14" /></li>
                                                    <li>
                                                        <asp:Label ID="lblVoluntary" ForeColor="#9b59b6" runat="server" Text="Voluntary: 4" /></li>
                                                    <li>
                                                        <asp:Label ID="lblTraining" ForeColor="#e67e22" runat="server" Text="Training: 31" /></li>
                                                    <li>
                                                        <asp:Label ID="lblOthers" ForeColor="#9b59b6" runat="server" Text="Others: 7" /></li>

                                                </ul>
                                            </td>
                                        </tr>
                                    </table>

                                </div>
                            </div>
                        </div>




                    </div>

                </div>




            </asp:View>


            <%-- Change Password --%>

            <asp:View runat="server">
                <br />
                <section class="container">


                    <div class="col-md-12">
                        <div class="panel panel-primary">
                            <div class="panel-heading">
                                <h3 class="panel-title"><i class="fa fa-refresh"></i> Change Password Tool:</h3>
                            </div>
                            <div class="panel-body">
                                <div class="pull-right">
                                    <asp:LinkButton ID="btnGoback1" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-chevron-left "></i> Go Back</asp:LinkButton>
                                </div>

                                <table width="100%">
                                    <tr>
                                        <td>
                                            <h3></h3>

                                        </td>

                                    </tr>
                                </table>
                                <p style="font-weight: normal;">To change your password, you need to provide the current and new password. The new password should be at least 8-character length with a minimum of 1 non-alphanumeric. <span style="color: Red; font-weight: bold;">DO NOT FORGET YOUR PASSWORD.</span></p>
                                <br />

                                <div class="col-lg-10 ">


                                    <table width="100%">
                                        <tr>
                                            <td>
                                                <label style="font-size: 17px;">Old Password:</label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="OldPassword" placeholder="Type here" TextMode="Password" CssClass="form-control " EnableViewState="false" runat="server" />

                                            </td>
                                        </tr>

                                        <tr>
                                            <td width="150px">
                                                <label style="font-size: 17px;">New Password:</label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="NewPassword" placeholder="Type here" TextMode="Password" CssClass="form-control " EnableViewState="false" runat="server" />

                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <label style="font-size: 17px;">Confirm Password:</label></td>
                                            <td>
                                                <asp:TextBox ID="ConfirmPassword" CssClass="form-control " TextMode="Password" placeholder="Type here" runat="server" />


                                            </td>
                                        </tr>

                                        <tr>
                                            <td></td>

                                            <td>
                                                <br />
                                                <div class="pull-right">
                                                    <asp:Button ID="ChangePassword" EnableViewState="false" BorderWidth="1px" CssClass="btn btn-success btn-flat " Font-Bold="true" Width="150px" runat="server" Text="Change Password" />

                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td></td>
                                            <td>
                                                <br />

                                                <asp:Label ID="ErrorMessage" Font-Bold="true" ForeColor="red" EnableViewState="false" runat="server" Text=""></asp:Label>


                                            </td>
                                        </tr>
                                    </table>
                                </div>

                            </div>
                        </div>



                    </div>
                </section>
            </asp:View>



        </asp:MultiView>


    </div>





    <%-- *************************************************** Crop Photo *************************************************** --%>

    <div id="myModal" class="modal fade" role="dialog">
        <div class="modal-dialog   ">

            <div class="modal-content">
                <div class="modal-header" style="background-color: #2980b9">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color: white"><i class="fa fa-file-picture-o "></i> Avatar</h4>
                </div>
                <div class="modal-body">
         


                    <div class="modal-footer">
                        <asp:LinkButton ID="btnSave" class="btn btn-flat btn-primary" Width="150" runat="server">Save</asp:LinkButton>
                        <button type="button" class="btn btn-flat btn-danger" style="width: 150px;" data-dismiss="modal">Close</button>
                    </div>
                </div>

            </div>
        </div>
    </div>

    <%-- *************************************************** // Crop Photo *************************************************** --%>



    <%-- *************************************************** About Yourself ***************************************************  --%>

    <div id="myModal1" class="modal fade" role="dialog">
        <div class="modal-dialog  modal-lg  ">

            <div class="modal-content">
                <div class="modal-header" style="background-color: #2980b9">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color: white"><i class="fa fa-edit "></i> Edit </h4>
                </div>
                <div class="modal-body">
                    <table class="table" width="100%" style="font-size: 17px">
                        <tr>
                            <td>Full Name</td>
                            <td>
                                <asp:TextBox ID="txtFullName" CssClass="form-control " runat="server"></asp:TextBox></td> 
                        </tr>
                        <tr>
                            <td>Contact</td>
                            <td>
                                <asp:TextBox ID="txtContact" CssClass="form-control " runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>
                            <td>Email</td>
                            <td>
                                <asp:TextBox ID="txtEmail" CssClass="form-control " runat="server"></asp:TextBox></td>
                        </tr>
                        <tr>

                            <td colspan="12">
                                <br />
                                <i class="fa fa-pencil"></i>About<br />
                                <asp:TextBox ID="txtAbout" CssClass="form-control " TextMode="MultiLine" Height="150" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                    </table>

                    <asp:Panel ID="PanelAdmin" runat="server">
                        <br />
                        <p>This Section is for admin to edit. Job Possitions can't be edited visit this link : <a href="Plantilla.aspx">Plantilla Management</a> </p>

                        <table width="100%"  class="table" style="font-size: 17px">
                            <tr>
                                <td>Employee Number</td>
                                <td>
                                    <asp:TextBox ID="txtEmployeeNumber" CssClass="form-control " runat="server"></asp:TextBox></td>
                            </tr>

                            <tr>
                                <td>Appointment</td>
                                <td>
                                    <asp:DropDownList ID="ddlAppointmentStatus" CssClass="form-control " runat="server"></asp:DropDownList></td>
                            </tr>

                            <tr>
                                <td>Position</td>
                                <td>
                                    <asp:TextBox ID="txtPosition" CssClass="form-control " Enabled="false" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>ItemNo</td>
                                <td>
                                    <asp:TextBox ID="txtItemNo" CssClass="form-control " Enabled="false" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>Salary Grade</td>
                                <td>
                                    <asp:DropDownList ID="ddlSalaryGrade" CssClass="form-control " Enabled="false" runat="server">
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
                                <td> Actual Salary</td>
                                <td>
                                    <asp:TextBox ID="txtActualSalary" CssClass="form-control" runat="server"></asp:TextBox></td>
                            </tr>

                            <tr>
                                <td>Office</td>
                                <td>
                                    <asp:DropDownList ID="ddlOffice" CssClass="form-control " runat="server"></asp:DropDownList></td>
                            </tr>
                            <tr>
                                <td>DateHired</td>
                                <td>
                                    <asp:TextBox ID="txtDateHired" CssClass="form-control " runat="server"></asp:TextBox>
                                    <asp:CalendarExtender ID="c2" PopupButtonID="txtDateHired" PopupPosition="TopRight"  CssClass="cal_Theme1" runat="server" TargetControlID="txtDateHired" Format="MMM dd, yyyy">
                                    </asp:CalendarExtender>
                                </td>
                            </tr>
                            
                            <tr>
                                <td>Date of Appointment</td>
                                <td>
                                    <asp:TextBox ID="txtDateAppointment" CssClass="form-control " runat="server"></asp:TextBox>
                                     <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtDateAppointment"  CssClass="cal_Theme1" PopupPosition="TopRight" runat="server" TargetControlID="txtDateAppointment" Format="MMM dd, yyyy">
                                    </asp:CalendarExtender>
                                </td>
                            </tr>
                            
                            <tr>
                                <td>Date of last Appointment</td>
                                <td>
                                    <asp:TextBox ID="txtDateLastAppointment" CssClass="form-control " runat="server"></asp:TextBox>
                                     <asp:CalendarExtender ID="CalendarExtender2"  CssClass="cal_Theme1" PopupButtonID="txtDateLastAppointment" PopupPosition="TopRight" runat="server" TargetControlID="txtDateLastAppointment" Format="MMM dd, yyyy">
                                    </asp:CalendarExtender>
                                </td>
                            </tr>

                            <tr>
                                <td>Present</td>
                                <td>
                                    <asp:CheckBox ID="ckPresent" runat="server" Text="&nbsp;&nbsp;Uncheck if this person is not in the agency anymore." />

                                </td>
                            </tr>
                        </table>

                    </asp:Panel>


                </div>
                <div class="modal-footer">
                    <asp:LinkButton ID="btnSaveProfile" class="btn btn-flat btn-primary" Width="150" runat="server">Save</asp:LinkButton>

                </div>
            </div>

        </div>
    </div>


    <%-- *************************************************** // About Yourself ***************************************************  --%>



    <div class="modal fade" id="PointModal" role="dialog">
        <div class="modal-dialog  ">
            <div class="modal-content">
                <div class="modal-header  bg-aqua  ">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color: white;"><i class="fa fa-gear"></i>Settings</h4>
                </div>
                <div class="modal-body">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>



    <!-- Modal -->


    <div id="myModal2" class="modal fade" role="dialog">
        <div class="modal-dialog">


            <div class="modal-content">
                <div class="modal-header" id="nothead" runat="server">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title" style="color: white"><i class="fa fa-bell"></i>System Notification</h4>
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











    <asp:HiddenField ID="AccessLevel" runat="server" />

    <script type="text/javascript">

        function openModal2() {
            $('#myModal2').modal('show');
        }
        $(document).ready(function () {
            $('input').iCheck({
                checkboxClass: 'icheckbox_flat-blue',
                radioClass: 'iradio_flat-blue'
            });
        });

    </script>



</asp:Content>

