<%@ Page Title="" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="EmbPersonnels.aspx.vb" Inherits="Personnel_EmbPersonnels" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
    
   
           <section class="content">
                <div class="pull-right">

                    </div>
                <div class="row">
                
                <div class="col-md-12">
                    <div class="box box-info ">
                        
                     
               <div class="box-header  ">

                   <p><i class="fa fa-users"></i> List of EMB Personnel</p>

                    <div class="pull-right">
                            <asp:LinkButton ID="btnSearch" CssClass="btn btn-success" Width="150" runat="server"><i class="fa fa-search"></i> Search</asp:LinkButton>

                        </div>
                    <div class="input-group">
                                   <span class="input-group-addon"><i class="fa fa-search"></i></span>
                                   <asp:TextBox ID="txtSearch" AutoPostBack="true"  CssClass="form-control " placeholder=" Type Name Here" runat="server"></asp:TextBox>
                         </div>
                     

                   <br />
                   <asp:GridView ID="GridView1" Width="50%" AutoGenerateColumns="false" PageSize="50" AllowPaging="true"  OnPageIndexChanging="GridView1_PageIndexChanging"  CssClass="table table-bordered " HeaderStyle-CssClass="hidden " runat="server">
                       <Columns>
                           <asp:TemplateField >
                               <ItemTemplate>
                                   <asp:ImageButton ID="ImageButton1" class="img-circle" Height="50" Width="55" CommandName="Select"  ImageUrl='<%#Eval("PhotoPath") %>' runat="server" />
                               </ItemTemplate>
                           </asp:TemplateField>
                           <asp:TemplateField >
                               <ItemTemplate>
                                 <asp:Label ID="Label1" runat="server" Font-Size="Medium"  Text=" "> <%#Eval("FullName") %></asp:Label> <br /> 
                                   <small><label style="color:#b6b4b4"><%#Eval("Description") %></label> </small>
                               </ItemTemplate>
                           </asp:TemplateField>


                           <asp:BoundField DataField="PhotoPath" ItemStyle-CssClass="hidden " />
                             <asp:BoundField DataField="FullName" ItemStyle-CssClass="hidden " />
                         <asp:BoundField DataField="Description" ItemStyle-CssClass="hidden " />
                            <asp:BoundField DataField="About" ItemStyle-CssClass="hidden " />
                             <asp:BoundField DataField="Position" ItemStyle-CssClass="hidden " />

                       </Columns>
                            <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                   </asp:GridView>
                   </div>
                              
                          </div>
                    </div>
                    </div>
               </section>




     
<!-- Modal -->
           

        <div id="myModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"> </h4>
              </div>
              <div class="modal-body">
                                

                                <div style="text-align:center ">
                                <asp:ImageButton ID="UserImage"  CssClass="profile-user-img img-responsive img-circle"  Width="140" Height="140" runat="server" />
                                      <br />
                                      <asp:Label ID="lblName"  Font-Size="X-Large"  Font-Bold="true"  runat="server" Text=" "></asp:Label><br />
                                     <asp:Label ID="lblPosition" Font-Size="Larger"  runat="server"  > </asp:Label> <br />
                                     <asp:Label ID="lblOffice" Font-Size="Larger"  runat="server" Text=" "></asp:Label>
                                 
                                </div>
                              
                                <hr />

                                <h5>About</h5>
                                 <asp:Label ID="lblAbout"    runat="server" Text="Lorem ipsum dolor sit amet, consectetur adipiscing elit "></asp:Label>
                               
                             
                             

                       
              </div>
              <div class="modal-footer">
              </div>
            </div>

          </div>
        </div>
   
<!--//  Modal -->
                                     
                       


    <%-- Modal Opener --%>

    <script src="../plugins/moneyMask.js"></script>
        <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }

    </script>



</asp:Content>

