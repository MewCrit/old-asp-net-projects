<%@ Page Title="Bulletin Board" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Bulletin.aspx.vb" Inherits="Dotx_Bulletin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
      <div class="box box-default"  style="height:100%">
              <div class="box-header with-border">
                <h3 class="box-title"><i class="fa  fa-clipboard"></i> Bulletin Board</h3>
              </div>
              <div class="box-body">
                
                  <div class="pull-right">
                      <asp:LinkButton ID="btnBulletin" CssClass="btn btn-sm btn-default btn-flat" runat="server"><i class="fa fa-edit"></i> Manage Documents</asp:LinkButton>
                  </div>


          <asp:MultiView ID="MultiView1" runat="server">

              
              <%-- Bulletin --%>

              <asp:View ID="View1" runat="server">


                  </asp:View>



              
        <asp:View ID="View2" runat="server">

                  <p>List of all the documents that you've routed.</p>
             
                 <div class="pull-left">
                     <table>
                         <tr>
                             <td>
                             <asp:LinkButton ID="btnSearch" CssClass="btn btn-sm btn-flat btn-primary" runat="server"><i class="fa fa-search"></i></asp:LinkButton></td>
                             <td>
                                 <asp:TextBox ID="txtSearch" CssClass="form-control " AutoPostBack="true"  placeholder="  Search Documents" runat="server"></asp:TextBox>
                             </td>
                         </tr>
                     </table>
                 </div>
                 <asp:GridView ID="GVDocuments" CssClass="table table-bordered table-striped" Width="100%" PageSize="50" DataKeyNames="Guid" OnRowCommand="GVDocuments_RowCommand"  AllowPaging="true" OnPageIndexChanging="GVDocuments_PageIndexChanging" AutoGenerateColumns="false"  runat="server">
                     <Columns>
                          <asp:TemplateField>
                               <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>.
                         </ItemTemplate>
                         </asp:TemplateField>
                         <asp:TemplateField HeaderText="Control No.">
                               <ItemTemplate>
                                   <asp:LinkButton ID="TrackNumber" CommandName="Selectt" Font-Bold="true"  CommandArgument='<%#Eval("Guid") %>' runat="server" Text='<%#  Eval("TrackNumber") %>'></asp:LinkButton> 
                         </ItemTemplate>
                         </asp:TemplateField>
                         <asp:TemplateField>
                               <ItemTemplate>
                                   <asp:Label ID="lblSubject" runat="server" Text='<%# Left(Eval("Subject").ToString(), 120)%>'></asp:Label>...
                         </ItemTemplate>
                         </asp:TemplateField>
                           <asp:TemplateField>
                               <ItemTemplate>
                                   <asp:LinkButton ID="btnAction" CssClass="btn btn-primary btn-xs" CommandName="Select" data-toggle="tooltip" title="Publish" runat="server"><i class="fa fa-pencil"></i></asp:LinkButton>
                         </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                 </asp:GridView>




              </asp:View>



        </asp:MultiView>



                    <%-- Modals --%>

     <div id="myModal" class="modal fade " role="dialog">
               <div class="modal-dialog  ">
                    <div class="modal-content">
                          <div class="modal-header">
                               <button type="button" class="close" data-dismiss="modal">&times;</button>
                      <h4 class="modal-title"><i class="fa fa-pencil"></i> Publish: <asp:Label ID="DotxNo" ForeColor="Blue"  runat="server" Text="Label"></asp:Label></h4>
                            </div>
                     <div class="modal-body">

                         <asp:Label ID="lblGuid" Visible="false"  runat="server" Text="Label"></asp:Label>
                          <table width="100%">
                              <tr>
                                  <td style="font-size:17px"><i class="fa fa-clock-o "></i> <b>PUBLISH UNTIL</b></td> 
                              </tr>
                              <tr>
                                  
                                  <td> <asp:TextBox ID="txtPublishDate" TextMode="Date" CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                               <tr>
                                 
                                  <td style="font-size:17px">  <br /><i class="fa fa-building "></i> <b>PUBLISH TO</b></td> 
                              </tr>
                              <tr>
                                  <td>
                                    <asp:ListBox ID="lstOffice" runat="server" SelectionMode="Multiple">    </asp:ListBox>
                                  </td>
                              </tr>
                              
                          </table>     
                        
                      </div>
                   <div class="modal-footer">
                        <asp:LinkButton ID="btnPublish" CssClass="btn btn-success btn-flat" Width="150" runat="server">Publish</asp:LinkButton>
                        </div>
                     </div>
                 </div>
              </div>


                  </div>
          </div>
      <link href="../plugins/Multi-Select/bootstrap-multiselect.css" rel="stylesheet" />
    <script src="../plugins/Multi-Select/bootstrap-multiselect.js"></script>
     <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        }
        $(function () {
            $('[id*=lstOffice]').multiselect({
                includeSelectAllOption: true
            });
        });
    </script>

   
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



</asp:Content>

