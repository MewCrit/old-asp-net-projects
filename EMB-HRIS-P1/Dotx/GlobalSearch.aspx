<%@ Page Title="Global Search" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="GlobalSearch.aspx.vb" Inherits="Dotx_GlobalSearch" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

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


           <div class="box box-info"  style="height:100%">
              <div class="box-header with-border">
                  <div class="pull-right ">
                      <a href="Search.aspx"><i class="fa fa-search"></i> Simple Search</a>
                  </div>

                <h3 class="box-title"><i class="fa  fa-search-plus"></i> Global Search Document&nbsp;  <small>This page is for viewing of document information and its routing history only.</small></h3>
              </div>

                     <div class="box-body">
                        <div class="input-group">
                             <span class="input-group-addon"><i class="fa fa-search"></i></span>
                              <asp:TextBox ID="txtSearch" AutoPostBack="true" AutoComplete="off" CssClass="form-control " Width="100%" placeholder=" Search Document Tracking Number, Sender and Subject.." runat="server"></asp:TextBox>
                        </div>
                   <br />
                             
                  <asp:Label ID="lblCount"   Font-Size="Medium" ForeColor="#34495e"   runat="server" Text=""></asp:Label>


                         <asp:GridView ID="GVRouteDocument" Width="100%" AutoGenerateColumns="false" DataKeyNames="Guid" OnRowDataBound="GVRouteDocument_RowDataBound" HeaderStyle-CssClass="hidden" CssClass="table table-bordered table-hover" runat="server">
                                <Columns>
                                   <asp:TemplateField>
                                       <ItemTemplate>
                                           <div class="pull-right">
                                               <%#Eval("DocumentDate", "{0:MMM dd, yyyy}") %>
                                           </div>

                                           <asp:LinkButton ID="btnSelect" CommandName="Select" ForeColor="#3333ff"  Font-Bold="true" Font-Size="Medium"   runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                                                    <br />
                                           <b>-</b>&nbsp;&nbsp;<asp:Label ID="lblSubject" runat="server" Text='<%#Eval("Subject")  %>' /> - <asp:Label ID="lblSender" Font-Bold="true"   runat="server" ForeColor="#cc00cc">Sender:&nbsp;&nbsp;<%#Eval("Sender") %></asp:Label>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                                      
                                </Columns>
                                <EmptyDataTemplate>
                                    <h5><i class="fa  fa-exclamation"></i> No Documents found</h5>
                                </EmptyDataTemplate>
                                
                    </asp:GridView>







                         </div>
                  



                  </div>



            <div id="myModal2" class="modal fade " role="dialog">
                              <div class="modal-dialog  "> 
                                <div class="modal-content">
                                  <div class="modal-header"  runat="server" id="nothead">
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                    <h4 class="modal-title" style="color:white "><i class="fa fa-bell-o"></i> System Notification</h4>
                                  </div>
                                  <div class="modal-body"> 
                                    <asp:Label ID="lblMessages" Font-Size="Large"  runat="server" Text="Label"></asp:Label>
 
                                      </div>
                                  <div class="modal-footer">
                                     
                                   </div>
                                </div>

                                  </div>
                             </div>





     <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

            
       <script type="text/javascript">
        function openModal() {
            $('#myModal2').modal('show');
        } 
        
    </script>

       </ContentTemplate>
    </asp:UpdatePanel>
             



</asp:Content>

