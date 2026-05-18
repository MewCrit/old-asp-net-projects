<%@ Page Title="" Language="VB" MasterPageFile="~/Accounts/Site.master" AutoEventWireup="false" CodeFile="Resetpassword.aspx.vb" Inherits="Accounts_Resetpassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper" style="height: 1000px">
        <div class="container">

             
            <section class="content">

               <!-- Password Reset --> 
                <div class="box box-info">
                    <div class="box-header with-border">
                        <h3 class="box-title"><i class="fa  fa-refresh"></i> Password Reset  </h3>
                    </div>
                    <div class="box-body">
                        <p>Provide your valid email address in the field below that you've provided unto your account, an email to reset your password will be sent to you.</p>
                        <br />
                        <table>
                            <tr>
                                <td style="">&nbsp;&nbsp; <i class="fa fa-envelope-o "></i><b> Valid Email : </b>&nbsp;&nbsp;</td>
                                <td>
                                    <asp:TextBox ID="txtEmail" CssClass="form-control " runat="server"></asp:TextBox></td>
                                <td>
                                    <asp:RequiredFieldValidator ID="r1Email" ValidationGroup="A" runat="server" ErrorMessage="*Your valid email is Required!" ControlToValidate="txtEmail" Display="Dynamic" ForeColor="Red" />
                                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ErrorMessage="**Please enter an email format.**" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="A" ForeColor="Red" CssClass="Validation-Msg" Display="Dynamic"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                                <td>
                                    <br />
                                    <asp:LinkButton ID="btnReset" ValidationGroup="A" CssClass="btn btn-success btn-flat" runat="server"><i class="fa fa-paper-plane-o "></i> Send  </asp:LinkButton>  <a href="Login.aspx" class="btn btn-success btn-flat"><i class="fa fa-chevron-circle-left "></i> Back</a></td>
                                <td>
                                    <br />
                                  
                                </td>
                                 </tr>
                        </table>


                    </div>
                </div>


            </section>
        </div>
    </div>


   <!-- Dialog Box --> 
    <div id="SystemNotification" class="modal fade" role="dialog">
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
                    <button type="button" class="btn btn-info" data-dismiss="modal">Close</button>
                </div>
            </div>

        </div>
    </div>

   <!-- Scripts --> 
    <script type="text/javascript"> 
        function fModal() {
            $('#SystemNotification').modal('show');
        } 
    </script>

</asp:Content>

