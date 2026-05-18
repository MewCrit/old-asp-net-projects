<%@ Page Title="PDS Accomplishments" Language="VB" MaintainScrollPositionOnPostback="true" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Submitted.aspx.vb" Inherits="Personnel_Submitted" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  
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
                    <div class="box box-info ">
                        <div class="box-header with-border">
                           <h4><i class="fa fa-check"></i> Submission </h4> 
                         </div>

                           <div class="box-body pad table-responsive">
                             <asp:Panel ID="Panel1" runat="server" DefaultButton="Button1">
                                <div class="pull-right">
                                    <table>
                                        <tr>
                                             
                                            <td>  <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder="Search Name" runat="server"></asp:TextBox></td>
                                            <td>  <asp:LinkButton ID="btnSearch" CssClass="btn btn-info " runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                        </tr>
                                    </table>
                                </div>
                                    <asp:Button ID="Button1" runat="server"  class="hidden"  Text="Button" />
                           </asp:Panel>

                                <div class="pull-left ">
                                    <table>
                                       <tr>
                                           <td> <asp:DropDownList ID="ddlRegionalOffice" AutoPostBack="true" CssClass="form-control"  runat="server"></asp:DropDownList> </td>
                                           <td> <asp:DropDownList ID="ddlVesion" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList> </td>
                                           <td> <asp:Label ID="lblTotalization" runat="server" Text=" "></asp:Label> </td>
                                       </tr>
                                    </table>
                                 
                                </div>

                                <div class="col-md-12"> 

                                    <div>
                                     
                                    </div>
                                    <br />
                                <asp:GridView ID="GVAccomplished" CssClass="table table-bordered table-striped" OnPageIndexChanging="GVAccomplished_PageIndexChanging"   Width="100%" DataKeyNames="UserId" AutoGenerateColumns="false"  runat="server">
                                    <Columns>
                                     <asp:TemplateField>
                                         <ItemTemplate>
                                             <span class="badge bg-green"><i class="fa fa-check "></i></span>
                                         </ItemTemplate>
                                     </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Full Name">
                                         <ItemTemplate>
                                             <asp:LinkButton ID="btnName"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                         </ItemTemplate>
                                     </asp:TemplateField >
                                       <asp:BoundField DataField="DateAccomplished" HeaderText="Date Accomplished" DataFormatString="{0: MMMM dd, yyyy - hh:mm tt}" SortExpression ="DateAccomplished" />
                                    </Columns>
                                      <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                </asp:GridView>
                                       
                                       </div>

                             </div>

                        </div>
                    </div>
                </div>
            </section>



            </ContentTemplate>
        </asp:UpdatePanel>

    <asp:HiddenField ID="AccessLevel" runat="server" />

</asp:Content>

