<%@ Page Title="Dashboard" Language="VB" MasterPageFile="~/Dotx/Site.master"  EnableEventValidation="true" AutoEventWireup="false" CodeFile="Dashboard.aspx.vb" Inherits="Dotx_Dashboard" %>
<%@ OutputCache Duration = 5 VaryByParam = "*"%>  


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
      <link rel="stylesheet" href="../plugins/morris/morris.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
       <section class="content">

    <div class="box box-info" style="height: 100%">
        <div class="box-header with-border">
            <h3 class="box-title"><i class="fa fa-dashboard"></i> Dashboard</h3>
        </div>

        <div class="box-body">
            <br />

            <div class="pull-right">
                <table>
                    <tr>
                         <td>  <asp:LinkButton ID="btnDashboard" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa fa-dashboard "></i> Dashboard</asp:LinkButton></td>
                         <td>  <asp:LinkButton ID="btnRoute" CssClass="btn btn-info btn-flat" Width="150" runat="server"><i class="fa  fa-paper-plane-o "></i> Route Monitoring</asp:LinkButton></td>
                         
                    </tr>
                </table>

            </div>
            <br />


            <asp:MultiView ID="MultiView1" runat="server">


                <asp:View ID="View1" runat="server">
                  
                <br /> 
                <br />
                <div class="col-md-4" >
                   
                <div class="panel panel-primary">
                  <div class="panel-heading">
                    <h3 class="panel-title"><i class="fa fa-paper-plane-o"></i> Number of Routed documents</h3>
                  </div>
                  <div class="panel-body">
   
                      <div class="col-md-12" >
                       
                                        <div class="jco">
                                               <div class="chart" id="Dotx-Chart" style="height: 270px; position: relative;"></div>
                                        </div>
                          <hr />
                           <div style="overflow:auto; height:250px">

                                         <asp:GridView ID="GVRouteOffice" CssClass="table table-bordered table-striped" Width="100%" AutoGenerateColumns="false"   runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="FromOffice" HeaderText="Office" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" SortExpression="Office" />
                                                <asp:BoundField DataField="Route_Document" HeaderText="No. of Routes" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"  HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" SortExpression="Office" />
                                            </Columns>
                                        </asp:GridView>
                          
                          </div>
                     </div> 
                     

                       </div>
                </div>
                           </div>
                <div class="col-md-4" >
                <div class="panel panel-default">
                  <div class="panel-heading bg-red">
                    <h3 class="panel-title"><i class="fa fa-file-o"></i> Number of Document Types</h3>
                  </div>
                  <div class="panel-body">
   
                      <div class="col-md-12" >
                            <div class="jco">
                                 <div class="chart" id="Dotx-Doc" style="height: 270px; position: relative;"></div>
                              </div> 
                          <hr />
                          <div style="overflow:auto; height:250px">

                                         <asp:GridView ID="GvDocType" CssClass="table table-bordered table-striped" Width="100%" AutoGenerateColumns="false"   runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="DocumentType" HeaderText="Document Type" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" SortExpression="Office" />
                                                <asp:BoundField DataField="CountDocs" HeaderText="No. of Document" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"  HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" SortExpression="Office" />
                                            </Columns>
                                        </asp:GridView>      
                          
                       
                          </div>

                          </div>
                     
                          
                          </div>
                      
                </div>
                </div>
                <div class="col-md-4" >
                   <div class="panel panel-default">
                  <div class="panel-heading bg-green">
                    <h3 class="panel-title"><i class="fa fa-truck "></i> Number of Courier Types</h3>
                  </div>
                  <div class="panel-body">
   
                      <div class="col-md-12" >
                               <div class="jco">
                                               <div class="chart" id="Dotx-Courier" style="height: 270px; position: relative;"></div>
                                        </div>
                          <hr />
                           <div style="overflow:auto; height:250px">

                                        <asp:GridView ID="GVCourierType" CssClass="table table-bordered table-striped" Width="100%" AutoGenerateColumns="false"   runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Courier" HeaderText="Courier" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" SortExpression="Office" />
                                                <asp:BoundField DataField="Couriers" HeaderText="No. of Couriers" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"  HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" SortExpression="Office" />
                                            </Columns>
                                        </asp:GridView>       
                          
                         
                          </div>
                         </div>
                       
                       </div>
                </div>
             
                </div>

                <div class="col-md-6" >
                   <div class="panel panel-default  ">
                  <div class="panel-heading  bg-purple">
                    <h3 class="panel-title"><i class="fa fa-user"></i> Active Routers</h3>
                  </div>
                  <div class="panel-body">
   
                      <div class="col-md-12" >
                              <asp:UpdateProgress ID="UpdateProgress2" runat="server" AssociatedUpdatePanelID="UpdatePanel2">
                                <ProgressTemplate>
                                    <div class="xx">
                                        <div class="cx">
                                            <img src="../img/loading.gif" alt="" />
                                          </div>
                                    </div>
                                </ProgressTemplate>
                         </asp:UpdateProgress>
                          <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                              <ContentTemplate>
                                   

                           <table class="pull-right ">
                              <tr>
                                  <td>
                                      <asp:LinkButton ID="btnSearchs"  CssClass="btn btn-sm btn-primary" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                   <td>
                                       <asp:TextBox ID="txtSearchs" CssClass="form-control " placeholder="Search User" runat="server"></asp:TextBox></td>
                              </tr>
                          </table>
                          <br />  <br />  
                                 <asp:GridView ID="GvRouters" CssClass="table table-bordered table-striped" PageSize="10" AllowPaging="true" OnPageIndexChanging="GvRouters_PageIndexChanging" Width="100%" AutoGenerateColumns="false"   runat="server">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           <asp:BoundField DataField="Users" HeaderText="Users" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" SortExpression="Office" />
                                           <asp:BoundField DataField="routers" HeaderText="No. of Routes" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"  HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" SortExpression="Office" />
                                       </Columns> 
                                       <EmptyDataTemplate>
                                                <h4><i class="fa fa-close "></i> User Not Found</h4>
                                            </EmptyDataTemplate>
                                     <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                </asp:GridView>       
                               <br />  <br />       <br />  
                                  </ContentTemplate>
                          </asp:UpdatePanel>
                        
                         </div>
                       
                       </div>
                </div>
             
                </div> 
                <div class="col-md-6" >
                   <div class="panel panel-default  ">
                  <div class="panel-heading  bg-fuchsia ">
                    <h3 class="panel-title"><i class="fa fa-file-text-o"></i> Number of Documents</h3>
                  </div>
                  <div class="panel-body">
   
                      <div class="col-md-12" >
                              
                                 <div class="jco">
                                      <div class="chart" id="Dotx-Docu" style="height: 270px; position: relative;"></div>
                                 </div>
                            <hr />
                            <div style="overflow:auto; height:250px">

                                        <asp:GridView ID="GVDocu" CssClass="table table-bordered table-striped" Width="100%" AutoGenerateColumns="false"   runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Office" HeaderText="Offices" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" SortExpression="Office" />
                                                <asp:BoundField DataField="Offices" HeaderText="No. of Document" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"  HeaderStyle-HorizontalAlign="Center" ItemStyle-Font-Bold="true" SortExpression="Office" />
                                            </Columns>
                                          
                                        </asp:GridView>       
                          
                         
                          </div>
                          
                         </div>

                                               
                       </div>
                </div>
             
                </div>



                </asp:View>




                <asp:View ID="View2" runat="server">
                        <br />
                       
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



                    <div class="pull-left">
                        <asp:Label ID="lblCountRoute" runat="server" Text="Label"></asp:Label>
                    </div>

                    <div class="pull-right">
                        <table>
                            <tr> 
                             <td> <asp:TextBox ID="txtSearch" CssClass="form-control" runat="server" /></td>  
                             <td> <asp:LinkButton ID="btnSearch" CssClass="btn btn-info btn-flat" placeholder="Search Name or Tracking Number" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                            </tr>
                        </table>
                    </div>
                
                    <asp:GridView ID="GVRoutings" CssClass="table table-bordered table-hover table-striped" Width="100%" AutoGenerateColumns="false" AllowPaging="true" PageSize="100" OnPageIndexChanging="GVRoutings_PageIndexChanging"  runat="server">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>.
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="TrackNumber" HeaderText="TrackNumber" SortExpression="TrackNumber" />
                            <asp:BoundField DataField="FromOffice" HeaderText="From Office" SortExpression="FromOffice" />
                            <asp:BoundField DataField="Office" HeaderText="Office" SortExpression="Office" />
                            <asp:BoundField DataField="IpAddress" HeaderText="IP Address" SortExpression="IpAddress" />
                            <asp:BoundField DataField="RoutedBy" HeaderText="Routed By" SortExpression="RoutedBy" />
                            <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" ItemStyle-Width="200" ItemStyle-HorizontalAlign="Right" DataFormatString="{0: MMM dd, yyyy - hh:mm:ss tt}" SortExpression="RoutedDate" />
                        </Columns> 
                          <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                    </asp:GridView>
                          
        </ContentTemplate>
    </asp:UpdatePanel>
                </asp:View>




            </asp:MultiView>

        </div>
         

    </div>


    </section>
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

    <script src="../plugins/morris/Raphael-min.js"></script>
    <script src="../plugins/morris/morris.min.js"></script>
    <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
    <asp:PlaceHolder ID="PlaceHolder3" runat="server"></asp:PlaceHolder>
    <asp:PlaceHolder ID="PlaceHolder4" runat="server"></asp:PlaceHolder>


        <asp:PlaceHolder ID="PlaceHolder5" runat="server"></asp:PlaceHolder>

</asp:Content>