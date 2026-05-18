<%@ Page Title="" Language="VB" MasterPageFile="~/PropertyPurchase/MasterPage.master" AutoEventWireup="false" CodeFile="Members.aspx.vb" Inherits="PropertyPurchase_Members" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <section class="content">
           <section class="content-header">
                    <h1><i class="fa fa-users"></i> Members <small>Members of the system</small> 
                     </h1>

                 
                </section>
           <section class="content">

                    <div class="row">
                        <div class="col-md-12">

                            <div class="box">
                                <div class="box-header with-border">
                                 
                                    <table>
                                        <tr>
                                            <td> <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                            <td colspan="10">   <asp:TextBox ID="txtSearch" CssClass="form-control" Width="300" placeholder="Search Employee"  runat="server"></asp:TextBox></td>
                                             
                                        </tr>
                                        
                                    </table>
                                    <hr /> 
                          <asp:DataList ID="DVMembers" runat="server"   RepeatDirection="Horizontal" CssClass="table table-bordered bs-glyphicons" RepeatColumns="2" Width="100%"    >
                            <FooterStyle />
                            <HeaderStyle    />
                            <ItemStyle  ForeColor="#000000" />
                            <ItemTemplate>
                            <div class="col-lg-5" >
                         <asp:Image  ID="Image1"  CssClass="img-circle"      Height="85" Width="95" runat="server" ImageUrl='<%#Eval("Avatar")%>'/>
                            </div>
                             <div class="col-lg-5">
                                 <b><%# Eval("Name") %> </b>  <br />
                                  <%# Eval("office")%>  <br />
                                  <%# Eval("Idno")%>  <br />
                                  <%# Eval("department")%>  <br />
                                  <%# Eval("Email")%>  
                              </div>
                                  
                            </ItemTemplate>
                      
                    </asp:DataList>


                                    </div>
                                </div>
                            </div>
                        </div>
               </section>
        </section>


</asp:Content>

