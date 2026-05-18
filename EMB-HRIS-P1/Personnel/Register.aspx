<%@ Page Title="" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Register.aspx.vb" Inherits="Personnel_Register" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
         <div class="container">
     <div class="main">
         <div class="col-lg-12">

             <br />
  
        <section class="content">

       
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">

                        <div>
                            Employee Registration Page. Create new user for simple user or system admin.
                        </div>
                            <br />

                             

                            </div>
                   


          
    <section id="loginForm"  >
         <asp:CreateUserWizard ID="CreateUserWizard1" runat="server" ContinueDestinationPageUrl="~/Personnel/Employees.aspx">
        <LayoutTemplate>
            <asp:PlaceHolder runat="server" ID="wizardStepPlaceholder" />
            <asp:PlaceHolder runat="server" ID="navigationPlaceholder" />
        </LayoutTemplate>
        <WizardSteps>
            <asp:CreateUserWizardStep runat="server" ID="RegisterUserWizardStep">
                <ContentTemplate>
                     <br /> 
                    <p class="validation-summary-errors">
                        <asp:Literal runat="server" ID="ErrorMessage" />
                    </p>

                    <fieldset>

                      <legend> &nbsp;&nbsp; Employee Registration Form </legend>
                        <ol>
                            <li>
                                <asp:Label ID="Label1" runat="server" AssociatedControlID="UserName">User name</asp:Label>
                                <asp:TextBox runat="server" ID="UserName" CssClass="form-control"  />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Register" ControlToValidate="UserName"  CssClass="field-validation-error" ForeColor="Red" ErrorMessage="The user name field is required." />
                            </li>
                            <li>
                                <asp:Label ID="Label2" runat="server" AssociatedControlID="Email">Email address</asp:Label>
                                <asp:TextBox runat="server" ID="Email" TextMode="Email" CssClass="form-control" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="Email"
                                    CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="The email address field is required." />
                            </li>
                            <li>
                                <asp:Label ID="Label3" runat="server" AssociatedControlID="Password">Password</asp:Label>
                                <asp:TextBox runat="server" ID="Password" TextMode="Password" CssClass="form-control" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="Password"
                                    CssClass="field-validation-error" ValidationGroup="Register" ForeColor="Red" ErrorMessage="The password field is required." />
                            </li>
                            <li>
                                <asp:Label ID="Label4" runat="server" AssociatedControlID="ConfirmPassword">Confirm password</asp:Label>
                                <asp:TextBox runat="server" ID="ConfirmPassword" TextMode="Password" CssClass="form-control" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="Register" runat="server" ControlToValidate="ConfirmPassword"
                                     CssClass="field-validation-error" Display="Dynamic" ForeColor="Red" ErrorMessage="The confirm password field is required." />
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="Password" ControlToValidate="ConfirmPassword"
                                     CssClass="field-validation-error" ForeColor="Red" ValidationGroup="Register" Display="Dynamic" ErrorMessage="The password and confirmation password do not match." />
                            </li>
                            <li> 
                              
                                <asp:Label ID="Label5" runat="server" AssociatedControlID="AccessLevel">AccessLevel</asp:Label>
                                         <asp:DropDownList ID="AccessLevel" CssClass="form-control"  runat="server">
                                               <asp:ListItem  > </asp:ListItem>
                                             <asp:ListItem Value="0">User</asp:ListItem>
                                             <asp:ListItem Value="1">Admin</asp:ListItem>
                                         </asp:DropDownList>
                               <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="AccessLevel"
                                     CssClass="field-validation-error" Display="Dynamic" ValidationGroup="Register" ForeColor="Red" ErrorMessage="Role of user is required." />
                          
                           </li>
                          
                        </ol> <br />
                        <div class= "pull-right ">
                              <asp:Button ID="Button1" runat="server" ValidationGroup="Register1" CssClass="btn btn-success btn-block btn-flat" Width="150" CommandName="MoveNext" Text="Register" />

                        </div>
                        <br />
                        <br /> 
                    </fieldset>
                </ContentTemplate>
                <CustomNavigationTemplate />
            </asp:CreateUserWizardStep>
        </WizardSteps>
    </asp:CreateUserWizard>
        
    </section>

                        </div>
                    </div>
                </div>
                    </section>

              <br />
         </div>
         </div> 
        </div> 
      
             

        <div id="myModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification</h4>
              </div>
              <div class="modal-body">
               <h3> <asp:Label ID="lblModalMessage" Font-Size="Large"  runat="server" Text="Label"></asp:Label></h3>  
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

</asp:Content>


