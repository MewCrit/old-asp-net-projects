<%@ Page Title="New Positions" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="NewPositions.aspx.vb" Inherits="Personnel_NewPositions" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script src="../plugins/moneyMask.js"></script>  
     <script src="../plugins/ckeditor/ckeditor.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



    
    
        <section class="content">
           
            <div class="row">
              
                <div class="col-md-12">
                    <div class="box box-info"> 
                        <div class="box-header with-border"> 
 
                          <h4> <i class="  fa fa-black-tie"></i> Position Managment</h4>
                            </div>

                          <div class="box-body pad table-responsive">

                               
                
                              <div class="pull-left ">
                                  <table>
                                      <tr>
                                          <td> <asp:LinkButton ID="btnPlantilla" CssClass="btn btn-info btn-flat " runat="server">New Position</asp:LinkButton></td>
                                          <td> <asp:LinkButton ID="btnOtherJobs" CssClass="btn btn-info  btn-flat" runat="server">New Other Jobs</asp:LinkButton></td>
                                          <td> <asp:LinkButton ID="btnStepIncrements" CssClass="btn btn-info  btn-flat" runat="server">Step Increments</asp:LinkButton></td>
                                       </tr>
                                  </table>
                              </div>

                              <asp:MultiView ID="MultiView1" runat="server">


                                  <asp:View ID="View1" runat="server">
                                      <br />
                                      <br />
                                      <p>Create New Regular Position</p>
                                     
                                      <div class="col-lg-12 ">
                                    <h4><i class="fa fa-pencil "></i> Plantilla Details</h4>
                                       <div class="form-group">
                                           <label for="Position" class="col-sm-2 control-label">Position</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="Position" CssClass="form-control " placeholder="Position eg: Project Officer" runat="server"></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="rq1" runat="server" ControlToValidate="Position" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>
                                          </div>
                                        </div> 
                                       <div class="form-group">
                                           <label for="ItemNumber" class="col-sm-2 control-label"> Item Number</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="ItemNumber" CssClass="form-control " placeholder="Item Number eg: EMB-PO-12-2010" runat="server"></asp:TextBox>
                                                   <asp:RequiredFieldValidator ID="rq2" runat="server" ControlToValidate="ItemNumber" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>
                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="SalaryGrade" class="col-sm-2 control-label">Salary Grade</label>
                                          <div class="col-sm-10">
                                            <asp:DropDownList ID="SalaryGrade"  CssClass="form-control " runat="server">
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
                                                 <asp:ListItem>33</asp:ListItem>
                                            </asp:DropDownList>
                                             <asp:RequiredFieldValidator ID="rq3" runat="server" ControlToValidate="SalaryGrade" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="AuthorizedSalary" class="col-sm-2 control-label">Authorized Salary</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="AuthorizedSalary" CssClass="form-control " onkeyup="javascript:this.value=Mask(this.value);" placeholder="Authorized Salary" runat="server"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rq4" runat="server" ControlToValidate="AuthorizedSalary" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="ActualSalary" class="col-sm-2 control-label">Actual Salary</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="ActualSalary" CssClass="form-control " onkeyup="javascript:this.value=Mask(this.value);" placeholder="Actual Salary" runat="server"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rq5" runat="server" ControlToValidate="ActualSalary" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="Step" class="col-sm-2 control-label">Step</label>
                                          <div class="col-sm-10">
                                            <asp:DropDownList ID="StepIncrement" CssClass="form-control " runat="server">
                                                <asp:ListItem></asp:ListItem>
                                                <asp:ListItem>1</asp:ListItem>
                                                <asp:ListItem>2</asp:ListItem>
                                                <asp:ListItem>3</asp:ListItem>
                                                <asp:ListItem>4</asp:ListItem>
                                            </asp:DropDownList>
                                           <asp:RequiredFieldValidator ID="rq6" runat="server" ControlToValidate="StepIncrement" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="Code" class="col-sm-2 control-label">Code</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="Code" CssClass="form-control " placeholder="Code 000" runat="server"></asp:TextBox>
                                             <asp:RequiredFieldValidator ID="rq7" runat="server" ControlToValidate="Code" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="Type" class="col-sm-2 control-label">Type</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="Type" CssClass="form-control " placeholder="Type" runat="server"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rq8" runat="server" ControlToValidate="Type" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="Level" class="col-sm-2 control-label">Level</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="Level" CssClass="form-control " placeholder="Level" runat="server"></asp:TextBox>
                                                     <asp:RequiredFieldValidator ID="rq9" runat="server" ControlToValidate="Level" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="PPA" class="col-sm-2 control-label">PPA</label>
                                          <div class="col-sm-10">
                                            <asp:TextBox ID="PPA" CssClass="form-control " placeholder="PPA from DBM Expenditure" runat="server"></asp:TextBox>
                                                   <asp:RequiredFieldValidator ID="rq10" runat="server" ControlToValidate="PPA" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="Office" class="col-sm-2 control-label">Office</label>
                                          <div class="col-sm-10">
                                           <asp:DropDownList ID="Office" CssClass="form-control " runat="server"></asp:DropDownList>
                                              <asp:RequiredFieldValidator ID="rq11" runat="server" ControlToValidate="Office" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                       <div class="form-group">
                                           <label for="Region" class="col-sm-2 control-label">Region</label>
                                          <div class="col-sm-10">
                                           <asp:DropDownList ID="Region" CssClass="form-control " runat="server"></asp:DropDownList>
                                                   <asp:RequiredFieldValidator ID="rq12" runat="server" ControlToValidate="Region" ForeColor="Red" Display="Dynamic" ErrorMessage="*Required" ValidationGroup="Position"></asp:RequiredFieldValidator>

                                          </div>
                                        </div>
                                   
                                      </div>
                                      <br />
                                                
                                      <div class="col-lg-12 ">

                                    
                                      <h4><i class="fa fa-pencil "></i> Job Description</h4>
                                          <p>Write the requirements for this kind of position.</p>
                                      <CKEditor:CKEditorControl ID="txtDescription"   BasePath="/ckeditor/" runat="server" Width="100%" Height="350px" Toolbar="Basic"  ></CKEditor:CKEditorControl>
                                     </div>
                            <br /><br />
                                        <div class="form-group">
                                      <div style="text-align:center ">
                                          <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat " ValidationGroup="Position" Width="150" runat="server">Save</asp:LinkButton>
                                      </div>
                                            </div>
                                        <br />
                                  </asp:View>


                                   <asp:View ID="View2" runat="server">

                                   </asp:View>



                                    <asp:View ID="View3" runat="server">
                                        <br />
                                        <br />
                                        <p>Manage Step Increments to each salary grades.</p>
                                        <br />
                                        <br />
                                        <asp:GridView ID="GVStepIncrements" AutoGenerateColumns="false" OnRowDataBound="GVStepIncrements_RowDataBound" CssClass="table table-bordered " runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="id" ItemStyle-Font-Bold="true"  ItemStyle-CssClass="hidden " HeaderStyle-CssClass="hidden" ItemStyle-HorizontalAlign="Center" ItemStyle-ForeColor="Blue"   HeaderText="Salary Grade" />
                                                <asp:BoundField DataField="SalaryGrade" ItemStyle-Font-Bold="true"  ItemStyle-HorizontalAlign="Center" ItemStyle-ForeColor="Blue"   HeaderText="Salary Grade" />
                                                <asp:TemplateField HeaderText="Step 1">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="S1" Text='<%#Eval("S1", "{0:N}") %>' onkeyup="javascript:this.value=Mask(this.value);" runat="server" CssClass="form-control " />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField HeaderText="Step 2">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="S2" Text='<%#Eval("S2", "{0:N}") %>' onkeyup="javascript:this.value=Mask(this.value);" runat="server" CssClass="form-control " />
                                                    </ItemTemplate>
                                                </asp:TemplateField >
                                                  <asp:TemplateField HeaderText="Step 3">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="S3" Text='<%#Eval("S3", "{0:N}") %>' onkeyup="javascript:this.value=Mask(this.value);"  runat="server" CssClass="form-control " />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField HeaderText="Step 4">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="S4" Text='<%#Eval("S4", "{0:N}") %>' onkeyup="javascript:this.value=Mask(this.value);" runat="server" CssClass="form-control " />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns> 

                                        </asp:GridView>
                                        <br />
                                        <div style="text-align:center ">
                                            <asp:LinkButton ID="btnSaveStep" CssClass="btn btn-success btn-flat " Width="150" runat="server">Save</asp:LinkButton>
                                        </div>


                                   </asp:View>


                              </asp:MultiView>

                      

                              </div>
                        </div>
                    </div>
                </div>
            </section>





    <asp:HiddenField ID="AccessLevel" runat="server" />
      <div id="notifyModal" class="modal fade" role="dialog">
          <div class="modal-dialog"> 
          
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification</h4>
              </div>
              <div class="modal-body">
               <h3> <asp:Label ID="lblModalMessage" Font-Size="Large"  runat="server" Text="Label"></asp:Label></h3>  
              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-info" data-dismiss="modal">Close</button>
              </div>
            </div>

          </div>
        </div>

    <script>
        function openModal() {
            $('#notifyModal').modal('show');
        } 
    </script>

</asp:Content>

