<%@ Page Title="Careers" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Careers.aspx.vb" Inherits="Personnel_Careers" %>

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

                          <h4> <i class="  fa fa-black-tie"></i> Careers </h4>
                            </div>

                          <div class="box-body pad table-responsive">

                              <div class="pull-right ">
                                  <asp:Panel ID="Panel1" runat="server" DefaultButton="Button1">
                                  <table>
                                      <tr>
                                          <td>  <asp:TextBox ID="txtSearch" CssClass="form-control " runat="server"></asp:TextBox></td>
                                          <td>  <asp:LinkButton ID="btnSearch" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                      </tr>
                                  </table>
                                      <asp:Button ID="Button1" CssClass="hidden " runat="server" Text="Button" />
                                </asp:Panel>
                              </div>

                              <div class="pull-left">
                                  <asp:LinkButton ID="btnAddNew" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-black-tie"></i> Position Managment</asp:LinkButton>
                              </div>
                               
                              <br />
                              <asp:Repeater ID="RptOffice" OnItemDataBound="RptOffice_ItemDataBound" runat="server">

                                  <ItemTemplate>
                                      <div class="col-md-12">
                                          <div class="box box-solid">
                                              
                                            <div class="box-body">
                                              <div class="box-group" id="accordion">
                                                <!-- we are adding the .panel class so bootstrap.js collapse plugin detects it -->
                                                <div class="panel box box-primary">
                                                  <div class="box-header  bg-primary  with-border">
                                                    <h4 class="box-title  " >
                                                      <a data-toggle="collapse" style="color:white" data-parent="#accordion" href="#collapseOne">
                                                    <asp:Label ID="lblOffice" runat="server" Text='<%#Eval("Description") %>' />
                                                      </a>
                                                    </h4>
                                                  </div>
                                                  <div id="collapseOne" class="panel-collapse collapse in">
                                                    <div class="box-body">

                                                        <h4><b>REGULAR POSITIONS</b></h4>
                                                      <asp:GridView ID="GVPositions" CssClass="table table-bordered " DataKeyNames="Guid" OnSelectedIndexChanging="GVPositions_SelectedIndexChanging" OnRowDataBound="GVPositions_RowDataBound" AutoGenerateColumns="false"  runat="server">
                                                          <Columns>
                                                                 <asp:TemplateField HeaderText="Position">
                                                                  <ItemTemplate>
                                                                      <asp:HyperLink ID="hlPositions" NavigateUrl='<%# Eval("Guid", "~/Personnel/Position.aspx?id={0}") %>' runat="server"><%#Eval("Position") %></asp:HyperLink>
                                                                  </ItemTemplate>
                                                                 </asp:TemplateField>
                                                                 <asp:BoundField DataField="ItemNumber" HeaderText="ItemNumber" />
                                                                 <asp:BoundField DataField="SalaryGrade" HeaderText="Salary Grade" />
                                                                 <asp:BoundField DataField="ActualSalary" HeaderText="Actual Salary" DataFormatString="{0:N}" />
                                                                 <asp:BoundField DataField="isOccupied" HeaderText="Occupied" /> 
                                                          </Columns>
                                                        <EmptyDataTemplate>
                                                            <h4><i class="fa fa-close"></i> No Records Found</h4>
                                                        </EmptyDataTemplate>
                                                      </asp:GridView>
                                                          <hr />
                                                             <h4><b>OTHER JOBS</b></h4>
                                                            <asp:GridView ID="GVOtherJobs" CssClass="table table-bordered " OnRowDataBound="GVOtherJobs_RowDataBound" DataKeyNames="Guid" AutoGenerateColumns="false"  runat="server">
                                                          <Columns>
                                                                 <asp:TemplateField HeaderText="Position">
                                                                  <ItemTemplate>
                                                                      <asp:HyperLink ID="hlPositions" NavigateUrl='<%# Eval("Guid", "~/Personnel/Position.aspx?id={0}") %>' runat="server"><%#Eval("Position") %></asp:HyperLink>
                                                                  </ItemTemplate>
                                                                 </asp:TemplateField>
                                                                 <asp:BoundField DataField="Type" HeaderText="Type" />
                                                                 <asp:BoundField DataField="Salary" HeaderText="Salary" DataFormatString="{0:N}"/> 
                                                          </Columns>
                                                         <EmptyDataTemplate>
                                                            <h4><i class="fa fa-close"></i> No Records Found</h4>
                                                        </EmptyDataTemplate>
                                                      </asp:GridView>
                                                    </div>
                                                  </div>
                                                </div>
                  
                                              </div>
                                            </div><!-- /.box-body -->
                                          </div><!-- /.box -->
                                        </div>
                                  </ItemTemplate>
                              </asp:Repeater>

                      

                              </div>
                        </div>
                    </div>
                </div>
            </section>





        <asp:HiddenField ID="AccessLevel" runat="server" />

</asp:Content>

