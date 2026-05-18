<%@ Page Title="Finance-Dashboard" Language="VB" MasterPageFile="~/Users/Site.master" AutoEventWireup="false" CodeFile="Home.aspx.vb" Inherits="Users_Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     
    <asp:MultiView ID="MultiView1" runat="server">


     <%--   Regular User --%>

        <asp:View ID="View1" runat="server"> 
    <section class="content">
        <section class="content-header">

            <div class="pull-right" >
                <table>
                    <tr>
                        <td><asp:LinkButton ID="btnGoback" CssClass="btn btn-flat btn-success"  runat="server"><i class="fa fa-dashboard" ></i> Executive Dashboard</asp:LinkButton></td>
                 <td>            <asp:DropDownList ID="DDLYear" CssClass="form-control" AutoPostBack="true" runat="server"></asp:DropDownList>
</td>
                           </tr>
                </table>
            </div> 

            <h1> <img src="../Images/FIS.png" height="50" width="60" />Finance - <small>Information System</small>  </h1>
        </section>


            <section class="content">

            <div class="row">
                <div class="col-lg-12">
                    <div class="box">
                        <div class="box-header with-border">
 

               <%-- Line Charts --%>

                            
                           <h4><i class="fa fa-line-chart" ></i> Line Chart</h4>
                            
                         <div class="pad">
                         <div id="linechart_material" style="width: 99%; height: 300px;"></div>
                          </div> 
                                 
                         
               <%-- / Line Charts --%>
   
               <%-- Pie Charts --%>
            <asp:Panel ID="Panel1" Visible="false"  runat="server">



                   <hr />
                            <h4><i class="fa fa-pie-chart" ></i> Pie Charts</h4>
                            <br />

                                    <div class="col-md-4"> 
                                <div class="box box-primary">
                                        <div class="box-header with-border">
                                          <h3 class="box-title">MOOE Performance &nbsp; </h3>
                                          <div class="box-tools pull-right">
                        
                                          </div>
                                        </div>
                                        <div class="box-body">
                                          <div class="chart">
                  
                                             <div id="Mooe" style="width: 400px; height: 300px"></div>  
                   
                                            </div>
                      
                
                                        </div> 
                                            <hr />
                                             <div class="footer" >
                       
                                          </div>
                                      </div>
                         </div>

                                    <div class="col-md-4"> 
                                <div class="box box-success">
                                        <div class="box-header with-border">
                                          <h3 class="box-title">PS Performance &nbsp;<small>All PS belongs to AFD</small> </h3>
                                          <div class="box-tools pull-right">
                        
                                          </div>
                                        </div>
                                        <div class="box-body">
                                          <div class="chart"> 
                                             <div id="ps" style="width: 400px; height: 300px"></div>  
                   
                                            </div> 
                                        </div> 
                                            <hr />
                                             <div class="footer" >
                       
                                          </div>
                                      </div>
                                 </div>

                                    <div class="col-md-4"> 
                                <div class="box box-danger">
                                        <div class="box-header with-border">
                                          <h3 class="box-title">CO Performance &nbsp; </h3>
                                          <div class="box-tools pull-right">
                        
                                          </div>
                                        </div>
                                        <div class="box-body">
                                          <div class="chart">
                  
                                             <div id="co" style="width: 400px; height: 300px"></div>  
                   
                                            </div>
                      
                
                                        </div> 
                                            <hr />
                                             <div class="footer" >
                       
                                          </div>
                                      </div>
                         </div>
            </asp:Panel>
            <%-- / Pie Charts --%>
 
                            <hr />
                    <h4><i class="fa fa-table" ></i> Tables</h4>
                            <br />

                <asp:GridView ID="GvAllocationGrid" OnRowDataBound="GvAllocationGrid_RowDataBound" CssClass="table table-bordered" AutoGenerateColumns="false"  Width="100%"  runat="server">
                    <Columns>
                        <asp:TemplateField >
                            <HeaderTemplate>
                               <label style="color:#3498db;"> MOOE (a)</label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="MOOE" runat="server" Font-Size="Large"  Text='<%#Eval("MOOE", "{0:N}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField >
                            <HeaderTemplate>
                                <label style="color:#e74c3c;">  CO (b) </label> 
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="CO" runat="server" Font-Size="Large"  Text='<%#Eval("CO", "{0:N}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <HeaderTemplate>
                                Total (c = a + b)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Total" runat="server" Font-Size="Large"  Text='<%#Eval("totalallocation", "{0:N}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField >
                            <HeaderTemplate>
                                Obligated (a1)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="obligated" runat="server" Font-Size="Large"  Text='<%#Eval("obligated", "{0:N}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField >
                            <HeaderTemplate>
                                Disburse (b1)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="disburse" runat="server" Font-Size="Large"  Text='<%#Eval("disburse", "{0:N}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                          <asp:TemplateField >
                            <HeaderTemplate>
                                Release (c1)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="release" runat="server" Font-Size="Large"  Text='<%#Eval("release", "{0:N}")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField >
                            <HeaderTemplate>
                                Balance (d = c - a1)
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="balance" runat="server" Font-Size="Large"  Text=""></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                      </div>
                   </div> 

                        </div>
                    </div>
 
                </section> 

        </section>
       </asp:View>

     <%--  / Regular User --%>


         <%--   Admin User --%>

        <asp:View ID="View2" runat="server">

            <section class="content">
        <section class="content-header">

            <div class="pull-right" >
                <table>
                    <tr>
                        <td><asp:LinkButton ID="btnoffice"  CssClass="btn btn-flat btn-success" runat="server"><i class="fa fa-dashboard " ></i> My Office Dashboard</asp:LinkButton></td>
                        <td><asp:DropDownList ID="DDLYear1" CssClass="form-control" AutoPostBack="true" runat="server"></asp:DropDownList></td>
                   </tr>
                </table>
                                  

            
            </div> 

            <h1> <img src="../Images/FIS.png" height="50" width="60" />Finance Information System : Executive View  </h1>
        </section>


            <section class="content">

            <div class="row">
                <div class="col-lg-12">
                    <div class="box">
                        <div class="box-header with-border">
              
                            
                             <%-- Line Charts --%>

                              <div class="col-md-12">
                          
                                    <div class="box-header with-border">

                                        <div class="pull-right" >
                                        </div>

                                      <h3 class="box-title"><i class="fa fa-bar-chart" ></i> Obligated Amounts per Responsibility Center</h3>
                                      <div class="box-tools pull-right">
                    
                                      </div>
                                    </div>
                                    <div class="box-body">
                                       <div> 
                                        <div id="barchart_values"  ></div>  
                         
                                    </div> 
                                        <hr />
                                         <div class="footer" >
               
                                       </div>
                                  </div>
                                    

                                        </div> 

               
        <%-- / Bar Chart --%>

                            <hr />

                            <h4>Allocation per Office</h4>
                            <asp:GridView ID="GvAllocation" CssClass="table table-bordered" AutoGenerateColumns="false" Width="100%"  runat="server">
                                  <Columns>
                                        <asp:BoundField DataField="OfficeCode" HeaderText="Office" />
                                        <asp:BoundField DataField="MOOE" HeaderText="MOOE" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />
                                        <asp:BoundField DataField="MOOEObligated" HeaderText="MOOE Obligated" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />
                                        <asp:BoundField DataField="PS" HeaderText="PS" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />
                                        <asp:BoundField DataField="PSObligated" HeaderText="PS Obligated" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />    
                                        <asp:BoundField DataField="CO" HeaderText="CO"  ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}" />
                                        <asp:BoundField DataField="COObligated" HeaderText="CO Obligated"  ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}" />
                                                <asp:BoundField DataField="Total" HeaderText="Total" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"   ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />
                                             <%-- <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Delete this Internal Allocation?')" CommandName="Remove" CommandArgument='<%#Eval("GUID") %>'  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                                         
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                        </Columns>
                                <HeaderStyle  BackColor="#2980b9" ForeColor="White" />
                            </asp:GridView>

                            
                            <%--<div class="col-lg-4" >
                    <div class="box">
                        <div class="box-header with-border">

                              <div class="box-body">
                              <div class="chart">
                  
                                 <div id="divCompare" style="width: 400px; height: 300px"></div>  
                   
                                </div>
                      
                
                            </div> 


                            </div>
                        </div>
              
                            
                </div>--%>
  </div> 


                            </div>



                        </div>


                

                    </div>
              
                </section>
                </section>
        </asp:View>

         <%-- /  Admin User --%>
        <asp:View ID="View3" runat="server">
            Comming Soon
        </asp:View>


   </asp:MultiView>

                     
      <asp:HiddenField ID="lblOffice" runat="server" />
     <asp:HiddenField ID="lblPrevilege" runat="server" />
   <asp:HiddenField ID="lbldepartment" runat="server" />

      <script src="../plugins/jQuery/jQuery-2.1.4.min.js"></script>
      <script src="../plugins/jsapi.js"></script>

    <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
    <asp:PlaceHolder ID="PlaceHolder2" runat="server"></asp:PlaceHolder>
    <asp:PlaceHolder ID="PlaceHolder3" runat="server"></asp:PlaceHolder>
    <asp:PlaceHolder ID="PlaceHolder4" runat="server"></asp:PlaceHolder>
 
     <asp:PlaceHolder ID="PlaceHolder5" runat="server"></asp:PlaceHolder> 
     <asp:PlaceHolder ID="PlaceHolder6" runat="server"></asp:PlaceHolder>
 



</asp:Content>

