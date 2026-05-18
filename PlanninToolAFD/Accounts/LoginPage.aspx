<%@ Page Language="VB" AutoEventWireup="false" Debug="false" CodeFile="LoginPage.aspx.vb" Inherits="Accounts_LoginPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <title>Finance Information System</title>

    <link rel="shortcut icon" type="image/x-icon" href="../favicon1.ico" />

    <%-- Styles --%>

    <link href="../Styles/Site2.css" rel="stylesheet" />
    <link rel="stylesheet" href="../bootstrap/css/bootstrap.min.css" />
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.4.0/css/font-awesome.min.css" />
    <link rel="stylesheet" href="https://code.ionicframework.com/ionicons/2.0.1/css/ionicons.min.css" />
    <link rel="stylesheet" href="../dist/css/BSTemp.min.css" />
    <link rel="stylesheet" href="../dist/css/skins/_all-skins.min.css" />

    <%-- Styles --%>
</head>
<body class="hold-transition skin-blue layout-top-nav">
    <form id="form1" runat="server">
        <div class="wrapper">

            <header class="main-header">
                <nav class="navbar navbar-static-top">
                    <div class="container">
                        <div class="navbar-header">
                            <a href="LoginPage.aspx" class="navbar-brand"><b>EMB-</b>Finance Information System</a>
                            <button type="button" class="navbar-toggle collapsed" data-toggle="collapse" data-target="#navbar-collapse">
                                <i class="fa fa-bars"></i>
                            </button>
                        </div>


                        <div class="collapse navbar-collapse pull-left" id="navbar-collapse">
                            <ul class="nav navbar-nav">
                                <li class="dropdown">
                                    <a href="#" class="dropdown-toggle" data-toggle="dropdown">Visit Other Links <span class="caret"></span></a>
                                    <ul class="dropdown-menu" role="menu">
                                        <li><a href="http://119.92.161.10/PlanningTool/Accounts/Login.aspx">Planning Tool: Activity Report Monitoring System</a></li>
 
                                        <li class="divider"></li>
                                         <li><a href="http://119.92.161.10/pis/PIS.aspx">EMB Property Inventory Online System</a></li>
                                        <li><a href="http://192.168.88.6/dotx/Requirements.aspx?AspxAutoDetectCookieSupport=1">EMB-DotX</a></li>


                                    </ul>
                                </li>
                            </ul>

                        </div>

                        <div class="navbar-custom-menu">
                            <ul class="nav navbar-nav">


                                <li class="dropdown user user-menu">
                                    <a href="#" class="dropdown-toggle" data-toggle="dropdown">
                                        <span class="hidden-xs">For technical concerns, please call (02) 920-2232 or email support@emb.gov.ph </span>
                                    </a>

                                </li>
                            </ul>
                        </div>
                    </div>
                </nav>
            </header>
            <div class="content-wrapper">
                <div class="container">
                    <div class="main">
                        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                        <div class="login-box">
                            <div class="login-box-body">
                                <div class="login-logo">
                                    <div>
                                        <img src="../Images/FIS.PNG" height="100" />
                                    </div>
                                    <br />
                                    <a href="#"><b>Finance
                                        <br />
                                        Information System</b></a>
                                </div>

                                <p>
                                </p>
                                <form action="../../index2.html" method="post">
                                    <asp:Label ID="Label1" runat="server" ForeColor="Red" Text=" "></asp:Label>
                                    <br />
                                    <div class="form-group has-feedback">
                                        <asp:TextBox ID="txtNAM" placeholder="Name" class="form-control" runat="server" Height="30px" Width="325px"></asp:TextBox>

                                        <span class="glyphicon glyphicon-user form-control-feedback"></span>
                                    </div>      
                                    <div class="form-group has-feedback">
                                        <asp:TextBox ID="txtPW" placeholder="Password" TextMode="Password" class="form-control" runat="server" Height="30px" Width="325px"></asp:TextBox>

                                        <span class="glyphicon glyphicon-lock form-control-feedback"></span>
                                    </div>
                                    <div class="row">
                                        <div class="col-lg-12">
                                            <asp:Button ID="btnEnter" Width="325px" class="btn btn-flat btn-primary " runat="server" Text="Login" />
                                            <br />
                                            <hr />
                                            <a href="#" data-toggle="modal" data-target="#myModal">Forgot Password?</a><br />
                                        </div>

                                    </div>




                                    <div id="myModal" class="modal fade" role="dialog">
                                        <div class="modal-dialog">


                                            <div class="modal-content">
                                                <div class="modal-header">
                                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                    <h4 class="modal-title"><i class="glyphicon glyphicon-refresh"></i>Reset Password</h4>
                                                </div>
                                                <div class="modal-body">
                                                    Enter your Email Address a link will be sent to you after you Click Reset
                                                  <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>
                                                    <div style="text-align: center">
                                                        <asp:LinkButton ID="btnReset" CssClass="btn btn-primary btn-flat" ForeColor="White" Width="150" runat="server"><i class="fa fa-refresh"></i>  RESET</asp:LinkButton>

                                                    </div>
                                                </div>

                                            </div>

                                        </div>
                                    </div>





                                </form>



                            </div>
                        </div>

                    </div>
                </div>
            </div>
            <footer class="main-footer">
                <div class="container">
                    <div class="pull-right hidden-xs">
                        Developed by PPPDD-SISMS
             
                    </div>
                    <strong>Environment Management Bureau - Finance Information System </strong>
                </div>
            </footer>



            <%-- Modals --%>


            <%-- / Modals --%>
        </div>

        <%-- Scripts --%>

        <script src="../plugins/jQuery/jQuery-2.1.4.min.js"></script>
        <script type="text/javascript" src="../bootstrap/js/bootstrap.min.js"></script>
        <script type="text/javascript" src="../dist/js/app.min.js"></script>
        <script type="text/javascript" src="../dist/js/demo.js"></script>

        <%-- / Scripts --%>
    </form>
</body>
</html>
