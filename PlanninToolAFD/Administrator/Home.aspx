<%@ Page Title="" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" Debug="true" CodeFile="Home.aspx.vb" Inherits="Administrator_Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   
    
    
       <section class="content">
                <section class="content-header">

                    <h1>Dashboard</h1>

                    <%-- Body  --%>
                </section>

               <section class="content">

                    <div class="row">
                        <div class="col-md-12">

                            <div class="box">
                                <div class="box-header with-border">
               <div class="breadcrumb">
                  <i class="fa fa-question-circle"></i> List of FundSource Encoded By Budget Section
                </div> 
                <table>
                  <tr>
                      <td><b>Select Year</b></td>
                      <td colspan="5"> <asp:DropDownList ID="ddlYear" AutoPostBack="true"  CssClass="form-control"   runat="server">
                                        <asp:ListItem>2016</asp:ListItem>
                                        <asp:ListItem>2017</asp:ListItem>
                                         </asp:DropDownList>
                     </td>
                    <td colspan="7">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="TotalAmount" ForeColor="Blue" Font-Size="Large" runat="server" Visible="false" Text=""></asp:Label>&nbsp;&nbsp;</td>
                    <td colspan="7">  <asp:Label ID="Obligated" ForeColor="#2c3e50"  Visible="false" runat="server" Text=""></asp:Label> &nbsp;&nbsp;</td>
                    <td colspan="7">  <asp:Label ID="Disbursed" ForeColor="#2c3e50" Visible="false" runat="server" Text=""></asp:Label>&nbsp;&nbsp;</td>
                    <td colspan="7">  <asp:Label ID="Releases" ForeColor="#2c3e50" Visible="false" runat="server" Text=""></asp:Label></td>
                  </tr>
                </table>
                                    
           <div class="row">

               <%-- Pie Chart --%>

               <div class="col-md-6">

             <div class="box box-default">
                <div class="box-header with-border">
                  <h4 class="box-title"><i class="fa fa-pie-chart" ></i> Comparative Allocated Amount per Fund Type </h4>
                  <div class="box-tools pull-right">
   
                  </div>
                </div>
                <div class="box-body">
                  <div class="chart">
                 
                    <div id="my_chart" style="width: 500px; height: 300px">
                    </div>
               
                </div> 
                    <hr />
                     <div class="footer" >
                    Compare fund type allocated amount Central Office
                  </div>
              </div>
                   </div>  

            </div> 

               <%-- / Pie Chart --%>


               <%-- Donut Chart --%>

              <div class="col-md-6">
        <div class="box box-default">
                <div class="box-header with-border">
                  <h3 class="box-title"> <i class="fa  fa-pie-chart"></i> Obligation, Disbursements and Release</h3>
                  <div class="box-tools pull-right">
                  
                  </div>
                </div>
                <div class="box-body">
                  <div class="chart">

                        <div id="Div1" style="width: 500px; height: 300px">
                            </div> 
                </div> 
                    <hr />
                     <div class="footer" >
                Comparing Performance Status of Obligation, Disbursement and Release
                  </div>
              </div>
                   </div>

                    </div> 

               <%-- / Dounut Chart --%>


            
               
               <%-- Performance per Fund Charts --%>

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
                      <h3 class="box-title">PS Performance &nbsp; </h3>
                      <div class="box-tools pull-right">
                        
                      </div>
                    </div>
                    <div class="box-body">
                      <div class="chart">
                  
                         <div id="pss" style="width: 400px; height: 300px"></div>  
                   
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

              <%--/ Performance per Fund Charts --%>




       <%-- Bar Chart --%> 

       <div class="col-md-12">
        <div class="box box-default">
                <div class="box-header with-border">
                  <h3 class="box-title"><i class="fa fa-bar-chart" ></i> Obligated Amounts per Responsibility Center</h3>
                  <div class="box-tools pull-right">
                    
                  </div>
                </div>
                <div class="box-body">
                   <div style="height:1200px"> 
                    <div id="barchart_values"  ></div>  
                         
                </div> 
                    <hr />
                     <div class="footer" >
               
                   </div>
              </div>
                   </div>

                    </div> 

               
        <%-- / Bar Chart --%>
  </div> 

       <div class="col-md-12">
        <div class="box box-default">
                <div class="box-header with-border">
                  <h3 class="box-title"> <i class="fa fa-bar-chart" ></i> Obligated Amounts per Responsibility Center in Regional Offices</h3>
                  <div class="box-tools pull-right">
                  
                  </div>
                </div>
                <div class="box-body">
                
                    <h1> There is no data in the system.     <i class="fa fa-meh-o" ></i></h1>
                  <div >
                    <div id="Canvas2" ></div>  
                    
                </div> 
                    <hr />
                     <div class="footer" >
               
                   </div>
              </div>
                   </div>

                    </div>
       <div class="col-md-12">
                <div class="box box-default">
                        <div class="box-header with-border">
                          <h3 class="box-title"><i class="fa fa-table"></i> Table view for allocated amounts per Offices </h3>
                          <div class="box-tools pull-right">
                  
                          </div>
                        </div>
                        <div class="box-body">
                  
                          <div style="height:700px; overflow:scroll; overflow-x:hidden">
                            <asp:GridView ID="GridView1"  CssClass="table table-bordered table-hover" AutoGenerateColumns="False"   runat="server" CellPadding="4" ForeColor="#333333" GridLines="None">
                                <AlternatingRowStyle BackColor="White" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Offices">
                                        <ItemTemplate>
                                            <b><%#Eval("OfficeCode")%></b>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Total Amount">
                                        <ItemTemplate>
                                         <asp:Label ID="lbl1" runat="server" Font-Size="Medium" Text=' <%#Eval("Total", "{0:N}")%> ' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Amount Allocated">
                                        <ItemTemplate>
                                           <asp:Label ID="lbl1" runat="server" Font-Size="Medium" Text='  <%#Eval("Column1", "{0:N}")%> ' />
                                        </ItemTemplate>
                                    </asp:TemplateField> 
                                     <asp:TemplateField HeaderText="Remaining">
                                        <ItemTemplate>
                                           <asp:Label ID="lbl1" runat="server" Font-Size="Medium" Text='  <%#Eval("Column2", "{0:N}")%> ' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                            <EmptyDataTemplate>
                                <h1>There is no data for this year <i class="fa fa-meh-o" ></i></h1>
                            </EmptyDataTemplate>
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                       
                            </asp:GridView>
                        </div> 
                            <hr />
                             <div class="footer" >
               
                           </div>
                      </div>
                           </div>

                            </div>



                                    </div>
                                </div>
                            </div>
                        </div>



                   </section>
</section>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

     <script src="../plugins/jQuery/jQuery-2.1.4.min.js"></script>
     <script src="../plugins/jsapi.js"></script>

     <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
     <asp:PlaceHolder ID="PlaceHolder2" runat="server"></asp:PlaceHolder>
     <asp:PlaceHolder ID="PlaceHolder3" runat="server"></asp:PlaceHolder> 
     <asp:PlaceHolder ID="PlaceHolder4" runat="server"></asp:PlaceHolder> 
     <asp:PlaceHolder ID="PlaceHolder5" runat="server"></asp:PlaceHolder> 
     <asp:PlaceHolder ID="PlaceHolder6" runat="server"></asp:PlaceHolder>
</asp:Content>

