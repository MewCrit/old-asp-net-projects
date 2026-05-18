<%@ Page Title="Competency" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Competency.aspx.vb" Inherits="Personnel_Competency" %>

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
                            <h4> <i class="  fa fa-wrench"></i> Career Competency </h4> 
                             
                            <br /> 

                  
                    <asp:MultiView ID="MultiView1" runat="server">

                          <asp:View ID="View1" runat="server">
                           <div class="pull-right"> 
                                <table> 
                                    <tr>
                                        <td><asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                        <td><asp:TextBox ID="txtSearch" CssClass="form-control " placeholder="Search.." runat="server"></asp:TextBox></td>
                                    </tr>
                                </table>
                            </div>
                                 <p>List of Functional Competency for each departments and sections.</p>
                                  
                                    <br />
                                    <asp:LinkButton ID="btnManage" CssClass="btn btn-primary btn-flat" runat="server">Create Competency</asp:LinkButton>
                                    <asp:GridView ID="GvCompetency" AutoGenerateColumns="false" DataKeyNames="Guid" Width="100%" CssClass="table table-bordered table-hover" runat="server">
                                        <Columns>
                                              <asp:TemplateField HeaderText="Code">
                                                  <ItemTemplate>
                                                      <asp:LinkButton ID="btnCode" CommandName="Select" data-toggle="tooltip" title="Click to View" Font-Bold="true" runat="server"><%#Eval("Code") %> - <%#Eval("Competency") %></asp:LinkButton>
                                                  </ItemTemplate>
                                              </asp:TemplateField>
                                              <asp:BoundField DataField="Definition" HeaderText="Definition" ItemStyle-Width="700px" SortExpression="Definition" />
                                              <asp:BoundField DataField="Office" HeaderText="Office" SortExpression="Office" /> 
                                        </Columns>
                                    </asp:GridView>
                                   


                                </asp:View>


                                <asp:View ID="View2" runat="server">
                                 
                                      <p>Create a new competency.</p>
                                  <br />  
                                    <div class="col-md-12">
                                        <h4>Functional Competency </h4>
                                         <div class="form-group">
                                           <b>Code</b>
                                            <asp:RequiredFieldValidator ID="rq1" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Code"  Display="Static" runat="server" ErrorMessage="*Code is Required"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="Code" CssClass="form-control " placeholder="eg: EO1" runat="server"></asp:TextBox>
                                        </div>
                                           <div class="form-group">
                                           <b>Competency</b>
                                            <asp:RequiredFieldValidator ID="rq2" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Competency" Display="Static" runat="server" ErrorMessage="*Competency is Required"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="Competency" CssClass="form-control " runat="server"></asp:TextBox>
                                        </div>
                                           <div class="form-group">
                                           <b>Definition</b>
                                            <asp:RequiredFieldValidator ID="rq3" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Definition"  runat="server" Display="Static" ErrorMessage="*Definition is Required"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="Definition" CssClass="form-control " TextMode="MultiLine" Height="150px"  runat="server"></asp:TextBox>
                                        </div>
                                           <div class="form-group">
                                                <b>Office</b> <asp:RequiredFieldValidator ID="rq4" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Office"  runat="server" Display="Static" ErrorMessage="*Office is Required"></asp:RequiredFieldValidator>
                                                <asp:DropDownList ID="Office" CssClass="form-control " runat="server" />
                                        </div>
                                        <h4>Levels</h4>
                                            <div class="form-group">
                                                <b>Basic</b> <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Basic"  runat="server" Display="Static" ErrorMessage="*Basic is Required"></asp:RequiredFieldValidator>
                                             <asp:TextBox ID="Basic" CssClass="form-control "    runat="server"></asp:TextBox>
                                           </div>
                                          <div class="form-group">
                                                <b>Intermediate</b> <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Intermediate"  runat="server" Display="Static" ErrorMessage="*Intermediate is Required"></asp:RequiredFieldValidator>
                                             <asp:TextBox ID="Intermediate" CssClass="form-control "    runat="server"></asp:TextBox>
                                           </div>
                                          <div class="form-group">
                                                <b>Advance</b> <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Advance"  runat="server" Display="Static" ErrorMessage="*Advance is Required"></asp:RequiredFieldValidator>
                                             <asp:TextBox ID="Advance" CssClass="form-control "    runat="server"></asp:TextBox>
                                           </div>
                                          <div class="form-group">
                                                <b>Superior</b> <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ForeColor="Red" ValidationGroup="Competency" ControlToValidate="Superior"  runat="server" Display="Static" ErrorMessage="*Superior is Required"></asp:RequiredFieldValidator>
                                             <asp:TextBox ID="Superior" CssClass="form-control "    runat="server"></asp:TextBox>
                                           </div>
                                      
                                        <br />
                                        <div style="text-align:center">
                                            <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat btn-lg"  ValidationGroup="Competency"  Width="150" runat="server">Save</asp:LinkButton>
                                            <asp:LinkButton ID="btnCancel" CssClass="btn btn-danger btn-flat btn-lg" Width="150" runat="server">Cancel</asp:LinkButton>
                                        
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


    <script>
        function openModal() {
            $('#notificationModal').modal('show');
        }
    </script>
</asp:Content>

