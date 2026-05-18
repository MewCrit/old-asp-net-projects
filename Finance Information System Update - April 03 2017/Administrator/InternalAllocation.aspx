<%@ Page Title="" Language="VB"    MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="InternalAllocation.aspx.vb" Inherits="Administrator_InternalAllocation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
              <link href="../Styles/Pop.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <section class="content">
                <section class="content-header">
                    <h1> Allocations  </h1>
             </section>


           <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                                   <ProgressTemplate>
                                        <div class="modal1">
                                            <div class="center1">
                                                <img src="../Images/Loadings.gif" />
                                            </div>
                                        </div>
                                    </ProgressTemplate>
                               </asp:UpdateProgress>
                        
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>

     <asp:Literal ID="lt1" runat="server"></asp:Literal>
     <section class="content">
          <div class="row">
            <div class="col-md-12">
                  <div class="box">
                       <div class="box-header with-border">
                   <div class="breadcrumb">
                  <i class="fa fa-question-circle"></i>  Check all Allocations issued by Department of Budget Management for Environment Management Bureau
                </div> 
                          
                       <div class="pull-right" >

                    
                    <table width="100%">
                        <tr><td>Select FundSource and year &nbsp;&nbsp;</td>
                             <td>  <asp:DropDownList ID="ddlFundCode" CssClass="form-control"  Font-Size="Medium"  runat="server"></asp:DropDownList> </td>
                            <td>  <asp:DropDownList ID="ddlYearnow" CssClass="form-control"  Font-Size="Medium"  runat="server"></asp:DropDownList> </td>
                            <td>  <asp:Button ID="btnSelect" runat="server"  CssClass="btn btn-flat btn-primary"   Text="New Allocation" /></td>
                        </tr>
                    </table>
                      </div>       
                           <br />  <br />  <br /> 
  
                    <asp:GridView ID="GridView1" DataKeyNames="guid" AutoGenerateColumns="false"  OnRowCommand="GridView1_RowCommand"  CssClass="table table-hover table-bordered"   Width="99%" runat="server">
                        <Columns>
                               
                            <asp:TemplateField HeaderText="Year">
                                <ItemTemplate >
                                    <asp:LinkButton ID="LinkButton" runat="server" CommandName="Select" ForeColor="#6699ff" Font-Size="Large"  Text=""> <%#Eval("InternalYear")%>  </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField  HeaderText="Office Description">
                                <ItemTemplate >
                                    <asp:Label ID="Label2" runat="server"    Text=""><%#Eval("Office")%></asp:Label>
                                     </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:BoundField DataField="FundCode" HeaderText="Fund Code" />
                              <asp:BoundField DataField="FundSource" HeaderText="Fund Source" />
                            <asp:TemplateField ItemStyle-Width="50">
                                <ItemTemplate >
                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-xs btn-danger" data-toggle="tooltip" title="Remove Allocation" OnClientClick="return confirm ('Are you sure you want to delete this Allocation Year? Deleting it will remove all DBM Allocation from the the database with in this year.');" CommandName="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                               
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                           <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White"  />
                    </asp:GridView>
         
                   
                                   
                        </div>
                     </div>
                
                </div>
              </div>
       </section>
</ContentTemplate>
                                    </asp:UpdatePanel>

         </section>

                                        

  <%-- Hidden Values --%>
    <asp:Label ID="Name" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false" ></asp:Label>

</asp:Content>

