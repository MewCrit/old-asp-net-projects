<%@ Page Title="PDS Actions" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="PDSActions.aspx.vb" Inherits="Personnel_PDSActions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

       <section class="content">
            
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info">
                        <div class="box-header with-border"> 
                        <h4> <i class="fa fa-pencil-square-o"></i> PDS Revision of : <asp:Label ID="lblUserName" runat="server" Text="Label"></asp:Label> </h4>
                            </div>

                          <div class="box-body pad table-responsive">
                                 <p>Here you can monitor the revision of <asp:Label ID="lblUserName1" runat="server" Text="Label" /> from Insert, Update and Deleting a Record in his or her PDS.</p>

                              <br />
                              <asp:GridView ID="GVRevision" CssClass="table table-bordered table-hover"   Width="100%" AutoGenerateColumns="false" PageSize="100" AllowPaging="true" OnRowDataBound="GVRevision_RowDataBound" OnPageIndexChanging="GVRevision_PageIndexChanging" runat="server">
                                  <Columns>
                                      <asp:BoundField DataField="Action" HeaderText="Action" SortExpression="Action" />
                                      <asp:BoundField DataField="Page" HeaderText="Page" SortExpression="Page" />
                                      <asp:BoundField DataField="DateAdded" HeaderText="Date" SortExpression="DateAdded" DataFormatString="{0: MMMM dd, yyyy - hh:mm tt}" />
                                      <asp:BoundField DataField="Record" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Record" SortExpression="Page" />
                                      <asp:TemplateField HeaderText="View Activity">
                                          <ItemTemplate>
                                              <asp:LinkButton ID="btnView" CssClass="btn btn-primary btn-flat btn-xs" CommandName="Select" runat="server"><i class="fa fa-search "></i></asp:LinkButton>
                                          </ItemTemplate>
                                      </asp:TemplateField>
                                  </Columns>
                                  <EmptyDataTemplate>
                                      <h4><i class="fa fa-close"></i> No Records Found!</h4>
                                  </EmptyDataTemplate>
                                         <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                              </asp:GridView>

                              </div>
                        </div>
                    </div>
                </div>
           </section>







                     <div id="ViewActivity" class="modal fade" role="dialog">
                                  <div class="modal-dialog   ">

                                    <!-- Modal content-->
                                    <div class="modal-content">
                                      <div class="modal-header bg-blue"  >
                                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                                        <h4 class="modal-title">  Records  </h4>
                                      </div>
                                      <div class="modal-body">
                                           <asp:Label ID="lblTitle" Font-Size="Medium"  runat="server" Text=" "></asp:Label>
                                         <br />   <br />
                                    <div style="text-align: center ">
                             <asp:Label ID="lblRecord"  Font-Size="Medium" runat="server"></asp:Label>

                                    </div>


                                      </div>
                                      <div class="modal-footer">
                                        <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                                      </div>
                                    </div>

                                  </div>
                                </div>



    <asp:HiddenField ID="AccessLevel" runat="server" /> 
    <script>
        function openModal() {
            $('#ViewActivity').modal('show');
        }
    </script>





</asp:Content>

