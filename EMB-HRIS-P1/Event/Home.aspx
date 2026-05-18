<%@ Page Title="" Language="VB" MasterPageFile="~/Event/site.master" AutoEventWireup="false" CodeFile="Home.aspx.vb" Inherits="Event_Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <section class="content">
              

            <div class="row">
           <div class="col-md-9"> 
              

           <div class="box box-info">
                <div class="box-header with-border">
                  <h3 class="box-title">EMB - Event Management</h3>
                 
                </div> 
                <div class="box-body">
                  
                      <asp:MultiView ID="MultiView1" runat="server">


                      <%-- *************************** Events *************************** --%>

                               <asp:View ID="View1" runat="server">


                                   <div style="text-align:center ">
                                       
                                   <h4>Upcoming Events</h4>
                                       <br />
                                   </div>
                                    
                                <asp:GridView ID="GvSpecialEvent" AutoGenerateColumns="false" DataKeyNames="Guid" HeaderStyle-CssClass="hidden" AllowPaging="true" PageSize="20" OnPageIndexChanging="GvSpecialEvent_PageIndexChanging"  CssClass="table-bordered table-condensed table" runat="server">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="100">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="ImageButton1" CssClass="img-bordered " CommandName="Select" Height="120" Width="170" ImageUrl='<%#Eval("FilePath") %>' runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                          <asp:TemplateField>
                                              <ItemTemplate>
                                              <div class="pull-right ">
                                                   <b>   <%#Eval("CreatedDate", "{0: MMMM dd, yyyy}") %></b>
                                                  </div>
                                                   <div class="pull-left ">
                                                     <h4> <asp:LinkButton ID="btnReview" CommandName="Review" runat="server"><%#Eval("EventName") %></asp:LinkButton></h4>
                                                  </div>
                                                      
                                                  <div class="col-lg-12 ">
                                                      <p>
                                                       <%#Eval("Remarks") %>
                                                  </p>
                                                  </div>
                                                  <hr />
                                              </ItemTemplate>

                                              </asp:TemplateField> 
                                             </Columns>
                                            <PagerStyle CssClass="pagination-ys" />
                                        </asp:GridView>




                                  </asp:View>

                    
                      <%-- *************************** Events *************************** --%>

                         


                          
                      <%-- *************************** Birthday *************************** --%>
                           
                             <asp:View ID="View2" runat="server">

                                 <p> List of all Birthdays for this month.</p>

                                 <br />

                                 <asp:Repeater ID="rptBirthDay" runat="server">
                                     <ItemTemplate>
                                          
                                        <table>
                                            <tr>
                                                <td><asp:Image ID="Image1" class="img-circle " Height="80" Width="90" ImageUrl='<%#Eval("PhotoPath") %>' runat="server" /><br /></td>
                                                <td><h4><label style="font-family:'Century Gothic'; color:#34495e"><%#Eval("Name") %></label> - &nbsp;&nbsp;&nbsp;<i class="fa fa-birthday-cake " style="color:#ffadf3"></i> &nbsp;&nbsp;<%#Eval("BirthDay", "{0:MMMM dd }") %></h4></td>
                                            </tr>
                                        </table>
                                          
                                     </ItemTemplate> 

                                 </asp:Repeater>


                                </asp:View>

                     <%-- *************************** Birthday *************************** --%>

                      


               </asp:MultiView>

                  
                </div> 
                 
              </div>
              
               
               



              </div> 

            <div class="col-md-3 ">
                <div class="box box-info">
                <div class="box-header with-border">
                  <h3 class="box-title">Others</h3>
                   
                </div> 
                <div class="box-body">
                  <ul class="products-list product-list-in-box">
                        <li class="item">
                      
                      <div class="product-info">
                         <span class="product-description">
                          <asp:LinkButton ID="btnEvent" Font-Size="Medium" runat="server"><i class="fa fa-circle-o " style="color:#2ab8e6"></i> &nbsp;Event</asp:LinkButton>
                        </span>
                      </div>
                    </li> 
                    <li class="item"> 
                      <div class="product-info">
                         <span class="product-description">
                          <asp:LinkButton ID="btnBirthdays" Font-Size="Medium" runat="server"><i class="fa fa-birthday-cake " style="color:#ffadf3"></i> &nbsp;Birthdays</asp:LinkButton>
                        </span>
                      </div>
                    </li> 
                    <li class="item"> 
                      <div class="product-info">
                         <span class="product-description">
                         <asp:LinkButton ID="btnHolidays" Font-Size="Medium" runat="server"><i class="fa fa-star " style="color:#fffaa5"></i> &nbsp;Holidays</asp:LinkButton>
                        </span>
                      </div>
                    </li> 
                    <li class="item">
                       
                      <div class="product-info">
                         <span class="product-description">
                             <asp:LinkButton ID="btnVenues" Font-Size="Medium" runat="server"><i class="fa fa-building-o " style="color:#00ff21"></i> &nbsp;Venues</asp:LinkButton>

                        </span>
                      </div>
                    </li> 
                  
                  </ul>
                </div> 
               
              </div>
           </div>
           </div>
       </section>


</asp:Content>

