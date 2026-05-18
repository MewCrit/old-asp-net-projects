<%@ Page Title="New Event" Language="VB" MasterPageFile="~/Event/site.master" AutoEventWireup="false" CodeFile="NewEvent.aspx.vb" Inherits="Event_NewEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


     
        <section class="content">
             

            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info">
                        <div class="box-header with-border"> 
                            <h4> <i class="fa fa-bell-o"></i> Manage Event</h4>
                             
                            </div>

                            <div class="box-body pad table-responsive">
                                

                                <table width="70%" class="table table-bordered">
                                     <tr>
                                        <td>
                                            <asp:ImageButton ID="MT1" class="img-circle  img-bordered  user-image"  Height="130"  Width="140"  ImageUrl="~/img/Meeting.png" runat="server" />
                                                
                                        </td>
                                        <td>
                                            <h4>Meeting</h4>
                                            <p>Arrange meetings. </p>
                                        </td>
                                    </tr>
                                      <tr>
                                        <td>
                                            <asp:ImageButton ID="WP1" class="img-circle  img-bordered  user-image"  Height="130"  Width="140"  ImageUrl="~/img/Workshops.png" runat="server" />
                                                
                                        </td>
                                        <td>
                                            <h4>Trainings / Workshops</h4>
                                            <p>Arrange meetings. </p>
                                        </td>
                                    </tr>
                                    <tr>

                                        <td>
                                            <asp:ImageButton ID="SE1" class="img-circle  img-bordered  user-image"  Height="130"  Width="140"  ImageUrl="~/img/Se1.png" runat="server" />
                                                
                                        </td>
                                        <td>
                                            <h4>SPECIAL EVENT</h4>
                                            <p>Create an Event for everyone. </p>
                                        </td>
                                    </tr>

                                </table>

                            
                            </div>

                        </div>
                    </div>
                </div>
            </section>

       
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



</asp:Content>

