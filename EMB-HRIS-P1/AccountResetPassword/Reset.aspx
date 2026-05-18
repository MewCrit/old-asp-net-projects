<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Reset.aspx.vb" Inherits="AccountResetPassword_Reset" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>New Password</title>

    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1" />

    <link type="text/css" href="../dist/css/jquery-ui.css" rel="stylesheet" />
    <link rel="stylesheet" href="../bootstrap/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../dist/css/BSTemp.min.css" />
    <link rel="stylesheet" href="../dist/css/skins/_all-skins.min.css" />


    <link href="../bootstrap/Pager.css" rel="stylesheet" />
    <link href="../plugins/font-awesome/css/font-awesome.min.css" rel="stylesheet" />
    <link href="../plugins/DateJs/CalendarAjaxVersion.css" rel="stylesheet" />
    <link href="../bootstrap/loading.css" rel="stylesheet" />

</head>
<body class="hold-transition skin-black-light layout-top-nav">
    <form id="form1" runat="server">
        <div>
            <div class="wrapper">

                <header class="main-header">
                    <nav class="navbar navbar-static-top">
                        <div class="container">
                            <div class="navbar-header">
                                <a href="Login.aspx" class="navbar-brand"><b>EMB - </b>Human Resource Online System</a>
                                <button type="button" class="navbar-toggle collapsed" data-toggle="collapse" data-target="#navbar-collapse">
                                    <i class="fa fa-bars"></i>
                                </button>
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
                    <div class="content-wrapper" style="height: 1000px">
                        <div class="container">




                            <section class="content">


                                <div class="box box-info">
                                    <div class="box-header with-border">
                                        <h3 class="box-title"><i class="fa  fa-refresh"></i> Change Password    </h3>
                                    </div>
                                    <div class="box-body">
                                        <p>Enter your new password.</p>
                                        <br />

                                        <div class="col-lg-7 ">
                                            <table class="table table-bordered " width="50%">
                                                <tr>
                                                    <td>New Password</td>
                                                    <td>
                                                        <asp:TextBox ID="txtNewPassword" CssClass="form-control " TextMode="Password" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red" ControlToValidate="txtNewPassword" Display="Dynamic" ErrorMessage="*Required"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>Confirm Password</td>
                                                    <td>
                                                        <asp:TextBox ID="txtConfirmPassword" CssClass="form-control " TextMode="Password" runat="server"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="r2" runat="server" ForeColor="Red" ControlToValidate="txtConfirmPassword" Display="Dynamic" ErrorMessage="*Required"></asp:RequiredFieldValidator>
                                                        <asp:CompareValidator ID="c1" runat="server" ForeColor="Red" ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword" ErrorMessage="*Password does not match"></asp:CompareValidator>
                                                    </td>
                                                </tr>
                                                <tr>

                                                    <td></td>
                                                    <td>
                                                        <asp:LinkButton ID="btnResetPassword" CssClass="btn btn-primary btn-flat" Width="150" runat="server">Change Password</asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>

                                        </div>
                                    </div>
                                </div>


                            </section>
                        </div>
                    </div>


                </div>
                <footer class="main-footer">
                    <div class="container">
                        <div class="pull-right hidden-xs">
                            Developed by EMB-Personnel 
                        </div>
                        <strong>Environment Management Bureau - Human Resource Online System</strong>
                    </div>
                </footer>


                <%-- Scripts --%>
                <script src="../plugins/jQuery/jQuery-2.1.4.min.js"></script>
                <script src="../bootstrap/js/bootstrap.min.js"></script>
                <%-- / Scripts --%>
            </div>
        </div>
    </form>
</body>
</html>
