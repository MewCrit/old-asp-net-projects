<%@ Page Title="" Language="VB" MasterPageFile="~/Portal/MasterPage.master" AutoEventWireup="false" CodeFile="Home.aspx.vb" Inherits="Portal_Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


    <script type="text/javascript" > 
        $(function () {
            $("#Apps").hide();
            $("#Apps").fadeIn(1000); 

        }); 
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
        <div class="box box-success"  style="height:100%">
              <div class="box-header with-border">
                <h3 class="box-title">Welcome</h3>
              </div>
              <div class="box-body">
                  
                  

                            <asp:MultiView ID="MultiView1" runat="server">


                              <%--  Home --%> 

                                <asp:View ID="View1" runat="server">
                                   <%-- <div class="pull-right ">
                                        <asp:LinkButton ID="btnApps" CssClass="btn btn-primary btn-flat" runat="server">Applications</asp:LinkButton>
                                    </div>--%>
                                   
                                    <p style="font-size:17px">Welcome! You’ve reached the integrated system for planning and administrative services. Please click from the icons below to load corresponding module.

                                    </p>
                                    <br />
                                    <div class="page-header">
                                        <h4>Applications</h4> 
                                    </div>
                                    <div style="text-align:center "> 
                                  
                                        <table id="Apps"  > 
                                        <tr>
                                            
                                              <td>  <asp:ImageButton ID="btnNewPDS" Width="190" Height="160" data-toggle="tooltip" title="Personnel Data Sheet" ImageUrl="~/img/PDSTile.png" runat="server" />&nbsp;</td>
                                              <td>  <asp:ImageButton ID="btnDotx" Width="190" Height="160" data-toggle="tooltip" title="Document Tracking" ImageUrl="~/img/DotxTile.png" runat="server" />&nbsp;</td>
                                               <td>  <asp:ImageButton ID="btnMR" Width="190" Height="160"  data-toggle="tooltip" title="Property Inventory" ImageUrl="~/img/PropertyTile.png" runat="server" />&nbsp;</td>
                                              <td>  <asp:ImageButton ID="btnEvent" Width="190" Height="160"  data-toggle="tooltip" title="Event Manager" ImageUrl="~/img/EventTile.png" runat="server" />&nbsp;</td>
                                            <td>  <asp:ImageButton ID="btnMisc" Width="190" Height="160" data-toggle="tooltip" title="Miscellaneous Forms" ImageUrl="~/img/MiscTiles.png" runat="server" /></td>

                                        </tr>
                                            <tr>
                                             
                                            <td>  <asp:ImageButton ID="btnDispatch" Width="190" Height="160" data-toggle="tooltip" title="Dispatcher" ImageUrl="~/img/DispatcherTile.png" runat="server" /></td>
                                            <td>  <asp:ImageButton ID="btnFeedback" Width="190" Height="160" data-toggle="tooltip" title="Feedbacks" ImageUrl="~/img/FeedTile.png" runat="server" /></td>

                                            </tr>
                                       
                                    </table>
                                     
                                      </div> 
                                </asp:View>

                              <%-- / Home --%> 


                                <%--  Applications --%> 

                                <asp:View ID="View2" runat="server">
                                    <div class="pull-right ">
                                        <asp:LinkButton ID="btnBack" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-angle-double-left"></i> Go Back</asp:LinkButton>
                                    </div>
                                


                                </asp:View>

                                
                                <%--  / Applications --%> 

                            </asp:MultiView>



                        </div>
                    </div>
            

    <asp:HiddenField ID="AccessLevel" runat="server" />
      <asp:HiddenField ID="UserId" runat="server" />
    <asp:HiddenField ID="Username" runat="server" />



     


</asp:Content>

