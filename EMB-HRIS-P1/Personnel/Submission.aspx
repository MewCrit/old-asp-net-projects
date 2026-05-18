<%@ Page Title="PDS Submissions" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Submission.aspx.vb" Inherits="Personnel_Submission" %>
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
                    <div class="box box-info">
                        

                   <div class="box-header with-border">
                       
                      <div class="pull-right">
                        <asp:LinkButton ID="LinkButton1" CssClass="btn btn-info  btn-flat" runat="server"><i class="fa fa-calendar "></i> Submission for Today</asp:LinkButton>

                          <asp:LinkButton ID="btnOffice" CssClass="btn btn-info  btn-flat" runat="server"><i class="fa fa-building "></i> Check per Office</asp:LinkButton>
                      </div>

                       <div class="pull-left">
                         <h4> <i class="fa  fa-file-o"></i> SUBMISSIONS </h4>

                       </div>
                          </div>

                       <div class="box-body pad table-responsive">

                   <p> This page will let you monitor who submitted their Personal Data Sheet.</p>
                   <hr />

                       <asp:MultiView ID="MultiView1" runat="server">


                           <%-- Today --%>
                           <asp:View ID="View1" runat="server">

                               <h5>Todays Submission: <asp:Label ID="lblTodaySubmssionCount" Font-Bold="true" ForeColor="Red"  runat="server" Text="0"></asp:Label></h5>

                               <div class="pull-right">
                                   <asp:DropDownList ID="ddlRegionalOffice" AutoPostBack="true" CssClass="form-control" runat="server"></asp:DropDownList>
                               </div>

                               <asp:GridView ID="GVToday" AutoGenerateColumns="false" DataKeyNames="UserId" OnRowCommand="GVToday_RowCommand"  CssClass="table table-bordered table-striped" Width="100%"  runat="server">

                                   <Columns>
                                       <asp:TemplateField >
                                           <ItemTemplate>
                                               <%#Container.DataItemIndex + 1  %>.
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                          <asp:TemplateField  HeaderText="Employee">
                                           <ItemTemplate>
                                               <asp:LinkButton ID="btnName" Font-Size="Medium" CommandName="Select"  runat="server"><%#Eval("FullName") %></asp:LinkButton>
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                       <asp:BoundField DataField="Office" HeaderText="Office"  />
                                          <asp:TemplateField HeaderText="File">
                                           <ItemTemplate>
                                               <asp:HyperLink ID="HyperLink1" NavigateUrl='<%#Eval("ExcelPath") %>' runat="server"><%#Eval("FileName") %></asp:HyperLink>
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                          <asp:BoundField DataField="PDSVersion" HeaderText="PDS Version" /> 
                                        <asp:BoundField DataField="SubmissionDate" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" />
                                         <asp:BoundField DataField="FullName" HeaderText="Date" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden" />
                                           <asp:BoundField DataField="UserId" HeaderText="Date" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden" />

                                       <asp:TemplateField>
                                           <ItemTemplate>
                                               <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-xs" CommandName="Remove" data-toggle="tooltip" title="Remove" CommandArgument="<%# Container.DataItemIndex %>" OnClientClick="return confirm('Are you sure you want to Remove this? Removing this submission will notify the user through thier E-mail to re submit their PDS.')"  runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                           </ItemTemplate>
                                       </asp:TemplateField>

                                   </Columns>
                                   <EmptyDataTemplate>
                                       <h5><i class="fa fa-calendar "></i> NO SUBMISSION FOR TODAY</h5>
                                   </EmptyDataTemplate>

                               </asp:GridView>


                           </asp:View>


                             <%-- Filter --%>
                           <asp:View ID="View2" runat="server">


                                <div class="pull-left ">
    <table>
        <tr>
            <td><b>Filter Office</b>
                 <asp:DropDownList ID="ddlOffice" AutoPostBack="true"  CssClass="form-control " runat="server"></asp:DropDownList></td>
            <td><b>Filter PDS Versions</b>
                 <asp:DropDownList ID="ddlVesion"  AutoPostBack="true" CssClass="form-control " runat="server"></asp:DropDownList></td>
            <td> 
               
            </td>
        </tr>
    </table>
   <br />
     <asp:Label ID="lblCounting" runat="server" Font-Size="Medium" ForeColor="Blue"    Text="Label"></asp:Label>
     
</div>
 
                                 <asp:GridView ID="GVSubmisions" AutoGenerateColumns="false" DataKeyNames="UserId" OnRowCommand="GVSubmisions_RowCommand"  CssClass="table table-bordered table-striped" Width="100%"  runat="server">

                                   <Columns>
                                          <asp:TemplateField >
                                           <ItemTemplate>
                                               <%#Container.DataItemIndex + 1  %>.
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                          <asp:TemplateField  HeaderText="Employee">
                                           <ItemTemplate>
                                               <asp:LinkButton ID="btnName" Font-Size="Medium" CommandName="Select"  runat="server"><%#Eval("FullName") %></asp:LinkButton>
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                          <asp:BoundField DataField="Office" HeaderText="Office"  />
                                          <asp:TemplateField HeaderText="File">
                                           <ItemTemplate>
                                               <asp:HyperLink ID="HyperLink1" NavigateUrl='<%#Eval("ExcelPath") %>' runat="server"><%#Eval("FileName") %></asp:HyperLink>
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                          <asp:BoundField DataField="PDSVersion" HeaderText="PDS Version" /> 
                                          <asp:BoundField DataField="SubmissionDate" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" />
                                          <asp:BoundField DataField="FullName" HeaderText="Date" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden" />
                                          <asp:BoundField DataField="UserId" HeaderText="Date" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden" />

                                       <asp:TemplateField >
                                           <ItemTemplate>
                                               <asp:LinkButton ID="btnRemove" CommandName="Remove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" tilte="Remove" CommandArgument="<%#Container.DataItemIndex%>" runat="server"><i class="fa fa-danger"></i></asp:LinkButton>
                                           </ItemTemplate>

                                       </asp:TemplateField>
                                       

                                   </Columns>
                                   <EmptyDataTemplate>
                                       <h5><i class="fa fa-close "></i> NO ONE HAS SUBMITTED THEIR PDS.</h5>
                                   </EmptyDataTemplate>

                               </asp:GridView>
                           </asp:View>

                       </asp:MultiView>
                   
                </div>

                        </div>
                    </div>
                </div>
            </section>

          
    <asp:HiddenField ID="AccessLevel" runat="server" />


                </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>

