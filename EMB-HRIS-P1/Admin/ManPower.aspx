<%@ Page Title="Man Power" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="ManPower.aspx.vb" Inherits="Admin_ManPower" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  
     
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
      
    <section class="content">

        <div class="row">
            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">
                         
                        <div class="pull-right">
                             <asp:DropDownList ID="ddlRegionalOffice" AutoPostBack="true" CssClass="form-control " runat="server"></asp:DropDownList>
                        </div>

                        <div class="pull-left">
                            <h4><i class="fa  fa-dashboard"></i> DASHBOARD </h4> 
                        </div>

                    </div>


                    <div class="box-body pad table-responsive">

                        <asp:MultiView ID="MultiView1" runat="server">


                            <%-- Manpower --%>
                            <asp:View ID="View1" runat="server">

                                <div style="text-align: center">
                                    <h4><i class="fa fa-users"></i> Manpower Personnel</h4>
                                </div>

                                <hr />
                                <div class="col-lg-3 col-xs-6">
                                  <!-- small box -->
                                  <div class="small-box bg-blue">
                                    <div class="inner">
                                      <h3> <asp:Label ID="lblCountRegular" runat="server" Text="0"></asp:Label></h3>
                                      <p><asp:LinkButton ID="lblRegular" ForeColor="White" runat="server" Text="REGULAR"></asp:LinkButton></p>
                                    </div>
                                    <div class="icon">
                                      <i class="fa fa-user"></i>
                                    </div>
                                     
                                  </div>
                                </div>
                                <div class="col-lg-3 col-xs-6">
                                  <!-- small box -->
                                  <div class="small-box bg-green">
                                    <div class="inner">
                                      <h3> <asp:Label ID="lblCountContract" runat="server" Text="0"></asp:Label></h3>
                                      <p> <asp:LinkButton ID="lblContractual" ForeColor="White" runat="server" Text="CONTRACTUAL"></asp:LinkButton></p>
                                    </div>
                                    <div class="icon">
                                        <i class="fa fa-user"></i>
                                    </div>
                                   </div>
                                </div>
                                <div class="col-lg-3 col-xs-6">
                                  <!-- small box -->
                                  <div class="small-box bg-red">
                                    <div class="inner">
                                      <h3> <asp:Label ID="lblCountConsultant" runat="server" Text="0"></asp:Label></h3>
                                      <p> <asp:LinkButton ID="lblConsultant"  ForeColor="White" runat="server" Text="CONSULTANT"></asp:LinkButton></p>
                                    </div>
                                    <div class="icon">
                                      <i class="fa fa-user"></i>
                                    </div>
                                   </div>
                                </div>
                                
                                <div class="col-lg-3 col-xs-6">
                                  <!-- small box -->
                                  <div class="small-box bg-yellow">
                                    <div class="inner">
                                      <h3> <asp:Label ID="lblCountCasual" runat="server" Text="0"></asp:Label></h3>
                                      <p> <asp:LinkButton ID="lblCasual"  ForeColor="White" runat="server" Text="CASUAL"></asp:LinkButton></p>
                                    </div>
                                    <div class="icon">
                                         <i class="fa fa-user"></i>
                                    </div>
                                   </div>
                                </div>

                                 
                                <br /> 
                                <hr />
                                <div class="col-lg-12 ">


                                    <asp:GridView ID="GridView1" CssClass="table table-bordered table-responsive table-striped  table-hover " OnRowDataBound="GridView1_RowDataBound" AutoGenerateColumns="False" Width="100%" runat="server" BackColor="White" BorderColor="#999999" BorderStyle="None" BorderWidth="1px" CellPadding="3" GridLines="Vertical">
                                        <AlternatingRowStyle BackColor="#DCDCDC" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="Office">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnOffice" runat="server" CommandName="Select" ForeColor="Black"><%#Eval("Office") %></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Code" HeaderText="Code" ItemStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Personnel" HeaderText="Personnel" ItemStyle-Font-Size="Medium" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Size="Medium" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="RegCount" HeaderText="Regular" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#3366ff" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#3366FF" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="DetCount" HeaderText="Detailed" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#993366" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#993366" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ConCount" HeaderText="Contractual" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#00cc66" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#00CC66" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="ConsCount" HeaderText="Consultant" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#ff5050" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#FF5050" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="CasCount" HeaderText="Casual" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#cc33ff" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#CC33FF" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="TempCount" HeaderText="Temporary" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#ff9900" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#FF9900" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="Plantillas" HeaderText="Plantilla" ItemStyle-Font-Bold="true" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="#ffcc00" ItemStyle-HorizontalAlign="Center">
                                            <ItemStyle Font-Bold="True" Font-Size="Medium" ForeColor="#FFCC00" HorizontalAlign="Center" />
                                            </asp:BoundField>
                                        </Columns>
                                        <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                                        <HeaderStyle BackColor="#2196F3" Font-Bold="True" ForeColor="White" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <RowStyle BackColor="#EEEEEE" ForeColor="Black" />
                                       
                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="#0000A9" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#000065" />

                                    </asp:GridView>



                                </div>

                                 
                               
                                 <div id="FilterUsers" class="modal fade" role="dialog">
                                  <div class="modal-dialog  ">

                                    <!-- Modal content-->
                                    <div class="modal-content">
                                      <div class="modal-header" runat="server" id="nothead">
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 class="modal-title"> <asp:Label ID="lblAppotinmentTitle" runat="server" Text="Label"></asp:Label></h4>
                                      </div>
                                      <div class="modal-body">
                                          <asp:GridView ID="GvUsers" CssClass="table table-bordered table-hover" AutoGenerateColumns="false"  runat="server">
                                              <Columns>
                                                  <asp:TemplateField>
                                                      <ItemTemplate>
                                                          <asp:Image ID="Image1" ImageUrl='<%#Eval("PhotoPath") %>' Height="70" Width="70" CssClass="user-image img-bordered img-circle " runat="server" />
                                                      </ItemTemplate>
                                                  </asp:TemplateField>
                                                  <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Name"  SortExpression="FullName" />
                                                   <asp:BoundField DataField="Position" ItemStyle-Font-Size="Medium"  HeaderText="Position" SortExpression="Position" />
                                              </Columns> 
                                          </asp:GridView>
                                      </div>
                                      <div class="modal-footer">
                                        <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                                      </div>
                                    </div>

                                  </div>
                                </div>


                                <div id="FilterUsersOffice" class="modal fade" role="dialog">
                                  <div class="modal-dialog  ">

                                    <!-- Modal content-->
                                    <div class="modal-content">
                                      <div class="modal-header"  >
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 class="modal-title"> Employees of <asp:Label ID="lblUserFilterOffice" runat="server" Text="Label"></asp:Label></h4>
                                      </div>
                                      <div class="modal-body">
                                          <asp:GridView ID="GVUsersOffice" CssClass="table table-bordered table-hover" OnRowDataBound="GVUsersOffice_RowDataBound" AutoGenerateColumns="false"  runat="server">
                                              <Columns>
                                                  <asp:TemplateField>
                                                      <ItemTemplate>
                                                          <asp:Image ID="Image1" ImageUrl='<%#Eval("PhotoPath") %>'  Height="70" Width="70" CssClass="user-image img-bordered img-circle " runat="server" />
                                                      </ItemTemplate>
                                                  </asp:TemplateField>
                                                 <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Name"  SortExpression="FullName" />
                                                 <asp:BoundField DataField="Position" ItemStyle-Font-Size="Medium"  HeaderText="Position" SortExpression="Position" />
                                                 <asp:BoundField DataField="Appointment" ItemStyle-Font-Size="Medium"  HeaderText="Appointment" SortExpression="Position" />
                                              </Columns> 
                                          </asp:GridView>
                                      </div>
                                      <div class="modal-footer">
                                        <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                                      </div>
                                    </div>

                                  </div>
                                </div>

                            </asp:View>


 
                        </asp:MultiView>


                    </div>

                </div>
            </div>
        </div>

    </section>


     




    <asp:HiddenField ID="AccessLevel" runat="server" />
             

    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        function openModal1() {
            $('#FilterUsers').modal('show');
        }
        function openModal2() {
            $('#FilterUsersOffice').modal('show');
        }
    </script>

            </ContentTemplate>
        </asp:UpdatePanel>

</asp:Content>

