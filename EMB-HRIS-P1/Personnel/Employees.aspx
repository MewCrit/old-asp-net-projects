<%@ Page Title="Home" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" EnableEventValidation="false" CodeFile="Employees.aspx.vb" Inherits="Personnel_Employees" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server"> 
    <link href="../plugins/Typeahead/typehead.css" rel="stylesheet" />
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   
       <section class="content">

            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info">
                        <div class="box-header with-border">

                            
                            <div class="pull-right">
                                  <asp:LinkButton ID="btnSearch" CssClass="btn btn-info btn-flat" Width="150" data-toggle="tooltip" title="Click to Search" runat="server">  Search</asp:LinkButton>
                                  <asp:LinkButton ID="btnAvanceSearch" CssClass="btn btn-info btn-flat" data-toggle="modal" data-target="#myModal"     runat="server"><i class="fa fa-search-plus"></i></asp:LinkButton>
                               </div> 

                          <div class="input-group">
                                   <span class="input-group-addon"><i class="fa fa-search"></i></span>
                              <asp:TextBox ID="txtSearch" AutoPostBack="true" AutoComplete="off"   CssClass="form-control " Width="100%" placeholder="  Search Employee here.." runat="server"></asp:TextBox>
                                            
                                           <asp:AutoCompleteExtender ServiceMethod="GetEmployees" ServicePath="~/Personnel/Webs.asmx"
                                                MinimumPrefixLength="2"    
                                                CompletionListItemCssClass="cli" CompletionListCssClass="cl" CompletionListHighlightedItemCssClass="clh" 
                                                CompletionInterval="100" EnableCaching="true" CompletionSetCount="100"
                                                TargetControlID="txtSearch"  
                                                ID="AutoCompleteExtender1" runat="server" FirstRowSelected = "false">
                                            </asp:AutoCompleteExtender>
                                
                                </div>
                                  </div>
                        </div>
            
                       <div class="col-lg-9">
                             <div class="box">
                             <div class="box-header with-border">

                          
                                    
                            <asp:Label ID="lblSearchResult" Font-Size="Medium"  runat="server" Text=""></asp:Label>
                             <br />       <br />

                           
                            <asp:GridView ID="GVEmployee" BorderStyle="None" OnRowCommand="GVEmployee_RowCommand" DataKeyNames="UserID" PageSize="30" AllowPaging="true" OnPageIndexChanging="GVEmployee_PageIndexChanging"  OnRowDataBound="GVEmployee_RowDataBound"   Width="100%"  GridLines="None"  runat="server" AutoGenerateColumns="false" HeaderStyle-CssClass="hidden">
                                <Columns>
                                    <asp:TemplateField >
                                        <ItemTemplate>
                                              <div class="pull-right">
                                                  <asp:Label ID="lblpresent" runat="server" Text='<%#Eval("Present") %>' />
                                              </div>
                                    <table>
                                        <tr>
                                            <td> <asp:ImageButton ID="Image1" CssClass="img-circle" CommandArgument='<%#Eval("UserID") %>' CommandName="Profile" Height="80" Width="85" ImageUrl='<%#Eval("PhotoPath") %>' runat="server" /></td>
                                            <td>&nbsp;&nbsp;&nbsp;<asp:LinkButton ID="btnName" CommandName="Select" CommandArgument='<%#Eval("UserID") %>' Font-Size="Large" Font-Bold="true"    runat="server"><%#Eval("FullName") %></asp:LinkButton><br />
                                                &nbsp;&nbsp;&nbsp; <asp:Label ID="lblPosition" runat="server" Text=""><%#Eval("Position") %></asp:Label><br />
                                                &nbsp;&nbsp;&nbsp; <small> <asp:Label ID="lblOffice" ForeColor="Gray"  runat="server" Text=" "><%#Eval("Description") %></asp:Label></small>
                                            </td>
                                        </tr>
                                        
                                    </table>
                                  <hr />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                    <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                            </asp:GridView>



                             
                            

                            </div>  
                         
                       </div>
                 </div> 

                       <div class="col-lg-3">
                                   <div class="box">
                                     

                                    <div class="box-header with-border">
                                          <h4><i class="fa fa-gear"></i> Menu</h4>
                                
                                     <%--   <a href="Register.aspx"  style="height:18px; " ><i class="fa fa-user-plus"></i> Create New User</a>--%>
                                      
                                          <a href="EmbPersonnels.aspx"    style="height:18px" ><i class="fa fa-search"></i> Simple Search</a> <br />
                                          <a href="Submitted.aspx"   style="height:18px" ><i class="fa  fa-check"></i> PDS Submitted</a> <br />
                                          <a href="Submission.aspx"    style="height:18px" ><i class="fa  fa-file-o"></i> PDS Soft Copy Submissions</a>  <br />
                                          <a href="AdvanceSearching.aspx"    style="height:18px" ><i class="fa  fa-search-plus"></i> Employee Filtering</a>  
                                        

                                          
                                           
                                        <br />  <hr />
                                        <i class="fa fa-users" style="color:#48d776" ></i>  <asp:Label ID="lblCountEmployee"   runat="server" Text="Label"></asp:Label>
                                         <br />     <i class="fa fa-users" style="color:#3a7cd8" ></i>  <asp:Label ID="lblAllEmployee"   runat="server" Text="Label"></asp:Label>

                                        </div>
                                       </div>

                           </div>

                    </div>
                </div>
            </section>
       

    
        <div id="myModal" class="modal fade" role="dialog">
          <div class="modal-dialog modal-lg ">
               
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-search-plus"></i> Advance Searching</h4>
              </div>
              <div class="modal-body">
               
                  <table class="table hidden table-bordered" style="font-size:18px">
                      <tr >
                          <td colspan="2">Office</td><td colspan="8"> <asp:DropDownList ID="ddloffice"    CssClass="form-control " runat="server"></asp:DropDownList></td>
                      </tr>
                       <tr>
                          <td  colspan="2">Appointment</td><td colspan="8"> <asp:DropDownList ID="ddlAppointment" CssClass="form-control " runat="server"></asp:DropDownList></td>
                      </tr>
                        <tr>
                          <td  colspan="2">Salary Grade</td><td colspan="8"> <asp:DropDownList ID="ddlSalaryGrade" CssClass="form-control " runat="server">
                                                                              <asp:ListItem></asp:ListItem>
                                                                               <asp:ListItem>1</asp:ListItem>
                                                                               <asp:ListItem>2</asp:ListItem>
                                                                               <asp:ListItem>3</asp:ListItem>
                                                                               <asp:ListItem>4</asp:ListItem>
                                                                               <asp:ListItem>5</asp:ListItem>
                                                                               <asp:ListItem>6</asp:ListItem>
                                                                               <asp:ListItem>7</asp:ListItem>
                                                                               <asp:ListItem>8</asp:ListItem>
                                                                               <asp:ListItem>9</asp:ListItem>
                                                                               <asp:ListItem>10</asp:ListItem>
                                                                               <asp:ListItem>11</asp:ListItem>
                                                                               <asp:ListItem>12</asp:ListItem>
                                                                               <asp:ListItem>13</asp:ListItem>
                                                                               <asp:ListItem>14</asp:ListItem>
                                                                               <asp:ListItem>15</asp:ListItem>
                                                                               <asp:ListItem>16</asp:ListItem>
                                                                               <asp:ListItem>17</asp:ListItem>
                                                                               <asp:ListItem>18</asp:ListItem>
                                                                               <asp:ListItem>19</asp:ListItem>
                                                                               <asp:ListItem>20</asp:ListItem>
                                                                               <asp:ListItem>21</asp:ListItem>
                                                                               <asp:ListItem>22</asp:ListItem>
                                                                               <asp:ListItem>23</asp:ListItem>
                                                                               <asp:ListItem>24</asp:ListItem>
                                                                               <asp:ListItem>25</asp:ListItem>
                                                                               <asp:ListItem>26</asp:ListItem>
                                                                               <asp:ListItem>27</asp:ListItem>
                                                                               <asp:ListItem>28</asp:ListItem>
                                                                               <asp:ListItem>29</asp:ListItem>
                                                                               <asp:ListItem>30</asp:ListItem>
                                                                               <asp:ListItem>31</asp:ListItem>
                                                                               <asp:ListItem>32</asp:ListItem>
                                                                              <asp:ListItem>obj 29</asp:ListItem>
                                                                            </asp:DropDownList>
                                       
                                                            </td>
                      </tr>
                      <tr>
                          <td  colspan="2">Date Hired</td>
                          <td colspan="4"><asp:TextBox ID="d1" CssClass="form-control " placeholder="Click To Open Calendar" runat="server"></asp:TextBox>

                                <asp:CalendarExtender ID="c1" PopupButtonID="d1" PopupPosition="TopRight"  runat="server" TargetControlID="d1" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                          </td>
                           <td colspan="4"><asp:TextBox ID="d2" CssClass="form-control "  placeholder="Click To Open Calendar" runat="server"></asp:TextBox>
                                 <asp:CalendarExtender ID="c2" PopupButtonID="d2" PopupPosition="TopRight"  runat="server" TargetControlID="d2" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                           </td>
                      </tr>
                  </table>


                  <div class="form-group">
                      
                  </div>

              </div>
              <div class="modal-footer">
                  <asp:LinkButton ID="btnSave"  class="btn btn-flat btn-primary" Width="150" runat="server">Search</asp:LinkButton>
                <button type="button" class="btn btn-flat btn-danger" style="width:150px;" data-dismiss="modal">Close</button>
              </div>
            </div>

          </div>
        </div>

    
     <asp:HiddenField ID="AccessLevel" runat="server" />
     <script src="../plugins/moneyMask.js"></script>
        <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }

    </script>


</asp:Content>

