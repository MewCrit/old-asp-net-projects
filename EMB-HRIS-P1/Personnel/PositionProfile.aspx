<%@ Page Title="Position Profile" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="PositionProfile.aspx.vb" Inherits="Personnel_PositionProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


      <section class="content">

        <div class="row">

            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">

                                <div class="pull-right ">
                                    <asp:DropDownList ID="ddlRegionalOffice" AutoPostBack="true" CssClass="form-control " runat="server"></asp:DropDownList>
                                </div> 

                         <h4><i class="  fa fa-wrench"></i>
                            Position Profile
                        </h4>
                          
                        <asp:MultiView ID="MultiView1" runat="server">

                            <asp:View ID="View1" runat="server">
                                 <br />
                                <p>List of all Offices. Click the following Offices to check all the positions and add competency to the job positions.</p>  <br />
                                <asp:GridView ID="GVOffive" CssClass ="table table-bordered table-hover" HeaderStyle-CssClass="hidden" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:TemplateField  ItemStyle-BackColor="#3498db" ItemStyle-ForeColor="White">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnOffice" Font-Size="Large" ForeColor="White" CommandName="Select" runat="server"><%#Eval("Office") %></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Office" ItemStyle-CssClass="hidden " />
                                    </Columns>
                                </asp:GridView>

                            </asp:View>



                            <asp:View ID="View2" runat="server">
                                <br />
                                <div class="pull-right ">
                                    <asp:LinkButton ID="btnBack1" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton>
                                </div>
                                <asp:Label ID="lblOffice" Font-Size="Larger" runat="server" Text="" />
                                          <asp:Label ID="lblRegion" Font-Size="Medium" CssClass="hidden"  runat="server" Text="" />
                                <br />
                                <div class="row">
                                    <div class="col-md-12">
                                      <div class="box box-solid">
                                        <div class="box-header with-border">
                                         
                                        </div><!-- /.box-header -->
                                        <div class="box-body">

                                             

                                       <div class="panel panel-primary">
                                      <div class="panel-heading">
                                      
                                        <h3 class="panel-title"> FUNCTIONAL  </h3>
                                      </div>
                                          <div class="panel-body">
                                                 <div class="pull-right ">
                                                  <asp:LinkButton ID="btnAdd" CssClass="btn btn-success btn-flat"  data-toggle="modal" data-target="#addModal" runat="server"><i class="fa fa-plus"></i></asp:LinkButton>
                                              </div>
                                              <p>List of Competency for this Office. To Add a Competency click the add button.</p>   
                                              <br /> 
                                              
                                              <asp:GridView ID="GVCode" CssClass="table table-bordered table-hover" AutoGenerateColumns="false"  runat="server">
                                                  <Columns>
                                                      <asp:BoundField DataField="Code" HeaderText="Code" />
                                                       <asp:BoundField DataField="Definition" HeaderText="Definition" />

                                                  </Columns>
                                              </asp:GridView>


                                           <div id="addModal" class="modal fade" role="dialog">
                                            <div class="modal-dialog"> 
                                                <div class="modal-content">
                                                    <div class="modal-header bg-green">
                                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                                        <h4 class="modal-title"><i class="fa fa-plus"></i> Add Code</h4>
                                                    </div>
                                                    <div class="modal-body">
                                                        <div class="form-group ">
                                                            <b>  Code</b>
                                                                <asp:DropDownList ID="Competency" CssClass="form-control " runat="server">
                                                                    </asp:DropDownList>
                                                        </div>
                                                         
                                                        
                                                    </div>
                                                    <div class="modal-footer">
                                                        <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat" Width="150" runat="server">Save</asp:LinkButton>
                                                    </div>
                                                </div>

                                            </div>
                                        </div>

                                          </div>
                                     </div>

                                            <br />

                                   <div class="panel panel-success">
                                      <div class="panel-heading bg-green"> 
                                            <h3 class="panel-title"> PLANTILLA POSITIONS </h3>
                                        </div>
                                          <div class="panel-body">
                                                   
                                             <p>Click the following Plantilla Positions to grade their Competency.</p>

                                          
                                       <asp:GridView ID="GvPosition" CssClass="table table-bordered table-hover" DataKeyNames="Guid" AutoGenerateColumns="false"  runat="server">
                                         <Columns> 
                                             <asp:TemplateField HeaderText="Position">
                                                 <ItemTemplate>
                                                     <asp:LinkButton ID="btnSelectPosition" CommandName="Select" Font-Size="Medium"  runat="server"><%#Eval("Position") %></asp:LinkButton>
                                                 </ItemTemplate>
                                             </asp:TemplateField> 
                                              <asp:BoundField DataField="SalaryGrade"  HeaderText="Salary Grade" ItemStyle-Font-Size ="Medium"  />
                                              <asp:BoundField DataField="Guid" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  HeaderText="Salary Grade" ItemStyle-Font-Size ="Medium"  />
                                               <asp:BoundField DataField="Position"  HeaderText="Salary Grade" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  ItemStyle-Font-Size ="Medium"  />

                                         
                                         </Columns> 
                                         </asp:GridView>

                                          </div>
                                     </div>


                                    


                                        </div><!-- /.box-body -->
                                      </div><!-- /.box -->
                                    </div><!-- /.col -->
                                     <!-- /.col -->
                                  </div>

                            </asp:View>
                              
                            <asp:View ID="View3" runat="server">
                                <br />
                                <div class="pull-right ">
                                    <asp:LinkButton ID="btnBack2" CssClass="btn btn-flat btn-primary "  runat="server"><i class="fa fa-chevron-circle-left"></i> Back</asp:LinkButton>
                                </div>
                                <asp:Label ID="lblPlantilla" Font-Size="Large" Font-Bold="true" runat="server" Text="Label"></asp:Label>
                                <asp:Label ID="lblCareerGuid" Visible="false"    runat="server" Text="Label"></asp:Label>
                                <br /> 
                                    <br /> 

                             


                                   <h4><b><i class="fa  fa-map-marker"></i> LEGEND</b>:</h4>
                                <p>Competency Level  (<b>B</b> - basic; <b>I</b> - intermediate; <b>A</b> - advance; <b>S</b> - superior)</p>
                                <br />
                              
                                <div class="col-md-3" >
                                    <div style="padding:3px; background-color:#0094ff; color:white ">
                                      <h4><i class="fa fa-circle-thin"></i> FUNCTIONAL</h4>

                                    </div>
                              
                                  <asp:GridView ID="GvFunctional"   OnRowDataBound="GvFunctional_RowDataBound" HeaderStyle-CssClass="hidden"  AutoGenerateColumns="false" CssClass="table table-bordered table-hover" Width="100%" runat="server">
                                    <Columns>
                                      <asp:BoundField DataField="Code" HeaderText="Code" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlGrade" CssClass="form-control " runat="server">
                                                      <asp:ListItem> </asp:ListItem>
                                                       <asp:ListItem Value="BASIC">BASIC</asp:ListItem>
                                                       <asp:ListItem Value="INTERMEDIATE">INTERMEDIATE</asp:ListItem>
                                                       <asp:ListItem Value="ADVANCE">ADVANCE</asp:ListItem>
                                                       <asp:ListItem Value="SUPERIOR">SUPERIOR</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lblGrade" CssClass="hidden" runat="server" Text='<%#Eval("Grade") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="id" ItemStyle-CssClass="hidden " HeaderStyle-CssClass="hidden" HeaderText="Code" />
                                    </Columns>
                                </asp:GridView>
                                
                                </div>

                                <div class="col-md-3">
                                    <div style="padding:3px; background-color:#da9ffa; color:white ">
                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnAddCross" CssClass="btn btn-primary btn-sm" runat="server"><i class="fa fa-plus"></i></asp:LinkButton>
                                        </div>

                                        <h4><i class="fa fa-circle-thin"></i>  CROSS-CUTTING</h4>

                                    </div>
                                      <asp:GridView ID="GridView1"   OnRowDataBound="GvFunctional_RowDataBound" HeaderStyle-CssClass="hidden"  AutoGenerateColumns="false" CssClass="table table-bordered table-hover" Width="100%" runat="server">
                                    <Columns>
                                      <asp:BoundField DataField="Code" HeaderText="Code" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlGrade" CssClass="form-control " runat="server">
                                                      <asp:ListItem> </asp:ListItem>
                                                       <asp:ListItem Value="BASIC">BASIC</asp:ListItem>
                                                       <asp:ListItem Value="INTERMEDIATE">INTERMEDIATE</asp:ListItem>
                                                       <asp:ListItem Value="ADVANCE">ADVANCE</asp:ListItem>
                                                       <asp:ListItem Value="SUPERIOR">SUPERIOR</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lblGrade" CssClass="hidden" runat="server" Text='<%#Eval("Grade") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="id" ItemStyle-CssClass="hidden " HeaderStyle-CssClass="hidden" HeaderText="Code" />
                                    </Columns>
                                </asp:GridView>
                                </div>
                                  <div class="col-md-3">
                                      <div style="padding:3px; background-color:#00ff21; color:white ">
                                           <div class="pull-right">
                                            <asp:LinkButton ID="LinkButton1" CssClass="btn btn-primary btn-sm" runat="server"><i class="fa fa-plus"></i></asp:LinkButton>
                                        </div>
                                          <h4> <i class="fa fa-circle-thin"></i> ORGANIZATIONAL</h4>

                                      </div>
                                        <asp:GridView ID="GridView2"   OnRowDataBound="GvFunctional_RowDataBound" HeaderStyle-CssClass="hidden"  AutoGenerateColumns="false" CssClass="table table-bordered table-hover" Width="100%" runat="server">
                                    <Columns>
                                      <asp:BoundField DataField="Code" HeaderText="Code" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlGrade" CssClass="form-control " runat="server">
                                                      <asp:ListItem> </asp:ListItem>
                                                       <asp:ListItem Value="BASIC">BASIC</asp:ListItem>
                                                       <asp:ListItem Value="INTERMEDIATE">INTERMEDIATE</asp:ListItem>
                                                       <asp:ListItem Value="ADVANCE">ADVANCE</asp:ListItem>
                                                       <asp:ListItem Value="SUPERIOR">SUPERIOR</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lblGrade" CssClass="hidden" runat="server" Text='<%#Eval("Grade") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="id" ItemStyle-CssClass="hidden " HeaderStyle-CssClass="hidden" HeaderText="Code" />
                                    </Columns>
                                </asp:GridView>
                                </div>
                                  <div class="col-md-3">
                                      <div style="padding:3px; background-color:#70c3ed; color:white ">
                                           <div class="pull-right">
                                            <asp:LinkButton ID="LinkButton2" CssClass="btn btn-primary btn-sm" runat="server"><i class="fa fa-plus"></i></asp:LinkButton>
                                        </div>
                                          <h4><i class="fa fa-circle-thin"></i>  LEADERSHIP</h4>

                                      </div>
                                        <asp:GridView ID="GridView3"   OnRowDataBound="GvFunctional_RowDataBound" HeaderStyle-CssClass="hidden"  AutoGenerateColumns="false" CssClass="table table-bordered table-hover" Width="100%" runat="server">
                                    <Columns>
                                      <asp:BoundField DataField="Code" HeaderText="Code" />
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlGrade" CssClass="form-control " runat="server">
                                                      <asp:ListItem> </asp:ListItem>
                                                       <asp:ListItem Value="BASIC">BASIC</asp:ListItem>
                                                       <asp:ListItem Value="INTERMEDIATE">INTERMEDIATE</asp:ListItem>
                                                       <asp:ListItem Value="ADVANCE">ADVANCE</asp:ListItem>
                                                       <asp:ListItem Value="SUPERIOR">SUPERIOR</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lblGrade" CssClass="hidden" runat="server" Text='<%#Eval("Grade") %>' />

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="id" ItemStyle-CssClass="hidden " HeaderStyle-CssClass="hidden" HeaderText="Code" />
                                    </Columns>
                                </asp:GridView>
                                </div>
                                

                              <div class="col-lg-12 ">
                                    <div style="text-align:center ">
                                    <asp:LinkButton ID="btnSaves" CssClass="btn btn-primary btn-flat" Width="150" runat="server">Save</asp:LinkButton>
                                </div>

                              </div>
                            </asp:View>



                        </asp:MultiView>


                        </div>
                    </div>
                </div>
            </div>
          </section>

    <div id="notificationModal" class="modal fade" role="dialog">
        <div class="modal-dialog"> 
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification  </h4>
                </div>
                <div class="modal-body">

                    <asp:Label ID="lblMessage" runat="server" Font-Size="Medium" Text=" "></asp:Label>


                </div>
                <div class="modal-footer">
                </div>
            </div>

        </div>
    </div>
    
      <asp:HiddenField ID="AccessLevel" runat="server" />
     <script>
        function openModal() {
            $('#notificationModal').modal('show');
        }
    </script>

</asp:Content>

