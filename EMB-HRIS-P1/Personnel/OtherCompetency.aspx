<%@ Page Title="Other Competency" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="OtherCompetency.aspx.vb" Inherits="Personnel_OtherCompetency" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


      <section class="content"> 
        <div class="row">

            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">
                        <h4><i class=" fa fa-wrench"></i>
                           Other Competency
                        </h4>
                       
                        <asp:MultiView ID="MultiView1" runat="server">

                            <asp:View ID="View1" runat="server">
                              
                                 <div class="pull-right">
                                  <asp:LinkButton ID="btnAddCompetency" CssClass="btn btn-primary btn-flat" Width="150" runat="server">Add</asp:LinkButton>
                                  </div>
                              <div class="col-md-12 ">
                                      <br />  
                                <p>Monitor other comptencies for jop profile.</p>

                              
                                  <div style="padding:3px; background-color:#e5a7f1; color:white">
                                    <h4>&nbsp;&nbsp;CROSS-CUTTING</h4>

                                  </div>
                                  <asp:GridView ID="GVCROSS" AutoGenerateColumns="false" HeaderStyle-CssClass="hidden" OnRowCommand="GVCROSS_RowCommand"  OnRowDataBound="GVCROSS_RowDataBound" CssClass="table table-bordered " runat="server">
                                      <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label ID="lblCode" Font-Size="Medium" runat="server" Text=""><%#Eval("Code") %> - <%#Eval("Description") %></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Remove this record?')" CommandArgument='<%#Eval("Guid") %>' CommandName="Remove"  runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      </Columns>
                                   </asp:GridView>
                                 <hr />
                                   <div style="padding:3px; background-color:#b6ff00; color:white">
                                         <h4>  &nbsp;&nbsp;CORE/ORGANIZATIONAL</h4>
                                       </div>
                              
                                   <asp:GridView ID="GVCore" AutoGenerateColumns="false" HeaderStyle-CssClass="hidden" OnRowCommand="GVCROSS_RowCommand"  OnRowDataBound="GVCROSS_RowDataBound" CssClass="table table-bordered " runat="server">
                                      <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label ID="lblCore" Font-Size="Medium" runat="server" Text=" "><%#Eval("Code") %> - <%#Eval("Description") %></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField>
                                            <ItemTemplate>
                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Remove this record?')" CommandArgument='<%#Eval("Guid") %>' CommandName="Remove"  runat="server"><i class="fa fa-close"></i></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      </Columns>
                                   </asp:GridView>

                                <hr />
                                     <div style="padding:3px; background-color:#54b8ca; color:white">
                                        <h4>  &nbsp;&nbsp;LEADERSHIP</h4>
                                         </div>
                                 <asp:GridView ID="GVLeader" AutoGenerateColumns="false" HeaderStyle-CssClass="hidden" OnRowCommand="GVCROSS_RowCommand"  OnRowDataBound="GVCROSS_RowDataBound" CssClass="table table-bordered " runat="server">
                                      <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Label ID="lblLeader" Font-Size="Medium" runat="server" Text=" "> <%#Eval("Code") %> - <%#Eval("Description") %></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Remove this record?')" CommandArgument='<%#Eval("Guid") %>' CommandName="Remove"  runat="server"><i class="fa fa-close"></i></asp:LinkButton>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                      </Columns>
                                   </asp:GridView>
                              </div>

                            </asp:View>
                             
                            <asp:View ID="View2" runat="server">
                                <br />
                                <p>Create New other Competency Indicator for Position profile.</p><br/>

                                <div class="col-lg-12 ">
                                     <div class="form-group">
                                        <b>Type</b>
                                        <asp:DropDownList ID="Types" CssClass="form-control " runat="server">
                                            <asp:ListItem></asp:ListItem>
                                             <asp:ListItem>CROSS-CUTTING</asp:ListItem>
                                             <asp:ListItem>CORE/ORGANIZATIONAL</asp:ListItem>
                                                <asp:ListItem>LEADERSHIP</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="form-group">
                                        <b>Code</b>
                                        <asp:TextBox ID="Code" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>
                                    
                                    <div class="form-group">
                                        <b>Description</b>
                                        <asp:TextBox ID="Description" CssClass="form-control " runat="server"></asp:TextBox>
                                    </div>
                                    
                                    <div style="text-align:center ">
                                        <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-flat btn-lg" Width="150"  runat="server">Save</asp:LinkButton>
                                        <asp:LinkButton ID="btnCancel" CssClass="btn btn-danger btn-flat btn-lg" Width="150"  runat="server">Cancel</asp:LinkButton>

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
                    <h4 class="modal-title"><i class="fa fa-bell"></i>System Notification  </h4>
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

