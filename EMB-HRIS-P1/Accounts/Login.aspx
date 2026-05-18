<%@ Page Title="" Language="VB" MasterPageFile="~/Accounts/Site.master" EnableEventValidation="false" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Accounts_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

   
    <div class="container"  >
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

        <div class="login-box">

            <div class="login-box-body">
                <div class="login-logo">
                    <img src="../img/DENR_Logo.png" height="70" />
                </div>
                <h3 class="login-box-msg ">EMB - PASS</h3>

                <asp:Login ID="LoginUser" runat="server" DestinationPageUrl="~/Portal/Home.aspx" OnLoginError="LoginUser_LoginError" EnableViewState="false" RenderOuterTable="false">
                    <LayoutTemplate>
                        <span class="failureNotification">
                            <asp:Literal ID="FailureText" runat="server"></asp:Literal>
                        </span>
                        <asp:ValidationSummary ID="LoginUserValidationSummary" runat="server" CssClass="failureNotification" ForeColor="Red" ValidationGroup="LoginUserValidationGroup" />

                        <div class="form-group has-feedback">
                            <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName"> </asp:Label>
                            <asp:TextBox ID="UserName" runat="server" class="form-control" placeholder="Name" CssClass="textEntry form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="UserNameRequired" ForeColor="Red" runat="server" Display="Static" ControlToValidate="UserName"
                                CssClass="failureNotification" ErrorMessage="User Name is required." ToolTip="User Name is required."
                                ValidationGroup="LoginUserValidationGroup">* Required</asp:RequiredFieldValidator>

                            <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password"> </asp:Label>
                            <asp:TextBox ID="Password" runat="server" class="form-control" placeholder="Password" CssClass="passwordEntry form-control" TextMode="Password"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="PasswordRequired" ForeColor="Red" runat="server" Display="Static" ControlToValidate="Password"
                                CssClass="failureNotification " ErrorMessage="Password is required." ToolTip="Password is required."
                                ValidationGroup="LoginUserValidationGroup">* Required</asp:RequiredFieldValidator>


                        </div>
                        <div class="row">
                            <div class="col-xs-8">
                                <asp:Button ID="LoginButton" runat="server" CssClass="btn btn-primary btn-flat" Width="100" CommandName="Login" Text="LOGIN" ValidationGroup="LoginUserValidationGroup" />

                            </div>
                            <!-- /.col -->
                            <div class="col-xs-4">
                                <a href="Resetpassword.aspx" style="font-size: small">Forgot Password?</a>

                            </div>
                            <!-- /.col -->
                        </div>


                    </LayoutTemplate>
                </asp:Login>
                <hr />
                  <div class="row">
                            <div class="col-xs-8">
                               <a href="../GS.html"  target="_blank" data-toggle="tooltip" title="HTTPS Provider Click for more information." > <img src="../img/GlobalSign-Trust-Seal.png" height="40" /></a>
                            </div>
                            <!-- /.col -->
                            <div class="col-xs-4">
                              
                            </div>
                            <!-- /.col -->
                        </div>
               
                 

            </div>
        </div>



    </div>


</asp:Content>

