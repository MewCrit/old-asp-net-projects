<%@ Page Title="" Language="VB" MasterPageFile="~/Users/Site.master" AutoEventWireup="false" CodeFile="Manage.aspx.vb" Inherits="Users_Manage" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content">
        <section class="content-header">
                        <h1> <img src="../Images/FIS.png" height="50" width="60" />Finance - <small>Information System</small>  </h1>

            </section>


           <section class="content">

            <div class="row">
                <div class="col-lg-9">
                    <div class="box">
                        <div class="box-header with-border">
                            
                            <div class="pull-right" >
                                <h3> <asp:Label ID="lblId" runat="server" Text="Label"></asp:Label></h3>
                            </div> 

                            <h3> <asp:Label ID="lblName" runat="server" Text="Label"></asp:Label><br />
                                 <asp:Label ID="lblOffice" runat="server" Text="Label"></asp:Label><br />
                            </h3>
                          <hr />

                            <div class="pull-right" >
                                <asp:LinkButton ID="btnEditContact"   runat="server"><i class="fa  fa-bell" ></i>  Manage Contact</asp:LinkButton><br />
                                 <asp:LinkButton ID="btnMembers"   runat="server"><i class="fa  fa-users" ></i>  Members</asp:LinkButton><br />
                                 <asp:LinkButton ID="btnhelp"  runat="server"><i class="fa  fa-question" ></i>  About</asp:LinkButton>

                            </div>

                            <h4><i class="fa  fa-bell" ></i>  Notification Contact<br /><br />
                                 <asp:Label ID="lblEmail" runat="server" Text="Label"></asp:Label><br />
                                 <asp:Label ID="lblMobile" runat="server" Text="Label"></asp:Label>
                            </h4>
                            </div>
                        </div>
                    </div>
                </div>



               </section>

         </section>
      <asp:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panel2" TargetControlID="btnEditContact" CancelControlID="Button1" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel2" runat="server" Style="display: none" CssClass="modal-dialog " Width="40%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3498db; color: white">
                    <asp:Button ID="Button1" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-bell"></i> Manage Contact </h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> By entering your email and mobile the system will notify you if you have any updates on your expenses.
                                </div>
                    <br />
                    <asp:TextBox ID="txtEmail" CssClass="form-control" placeholder="Email"  runat="server"></asp:TextBox>
                    <asp:TextBox ID="txtMobile" CssClass="form-control" placeholder="Mobile No."  runat="server"></asp:TextBox>
                   
                     
                    <hr />
                    <div style="text-align: right">
                        <asp:LinkButton ID="btnSave1" CssClass="btn btn-primary" Width="150" Enabled="false"  runat="server">  Coming Soon...</asp:LinkButton>

                    </div>
                </div>
            </div>
        </asp:Panel>



</asp:Content>

