<%@ Page Title="" Language="VB" MasterPageFile="~/PropertyPurchase/MasterPage.master" AutoEventWireup="false" CodeFile="EditProfile.aspx.vb" Inherits="PropertyPurchase_EditProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
     <section class="content">
           <section class="content-header">
                    <h1><i class="glyphicon glyphicon-user"></i>   Profile  
                     </h1>

                 
                </section>
           <section class="content">

                    <div class="row">
                        <div class="col-md-12">

                            <div class="box">
                                <div class="box-header with-border">

                    <div class="col-lg-3" >
                        <br />   <br /> <br />
             <asp:Image ID="Image1"  class="profile-user-img img-responsive img-circle" alt="Image" Height="190" Width="180" runat="server" /> 
                     
                       
                </div> 
                   <div class="col-lg-6" >
                       <asp:MultiView ID="MultiView1" runat="server">

                           <asp:View ID="View1" runat="server">
                               <h4>ABOUT</h4>
                               <br />
                               <table class="table table-bordered" >
                                   <tr>
                                       <td> <asp:Label ID="Name" Font-Size="X-Large"   runat="server" ></asp:Label><br /><br />
                                            <asp:Label ID="lblID" Font-Size="Medium" runat="server"></asp:Label>
                                       </td>
                                      
                                   </tr>
                                   <tr>
                                       <td>  <asp:Label ID="Office" Font-Size="Medium" runat="server"></asp:Label></td>
                                   </tr>
                                    <tr>
                                       <td> <asp:Label ID="Email" Font-Size="Medium" runat="server"></asp:Label></td>
                                   </tr>
                                    <tr>
                                       <td><asp:Label ID="Unit" Font-Size="Medium" runat="server"></asp:Label></td>
                                   </tr>
                                    <tr>
                                       <td><asp:Label ID="Division" Font-Size="Medium" runat="server"></asp:Label></td>
                                   </tr>
                                    <tr>
                                       <td> <asp:Label ID="Date" Font-Size="Medium" runat="server"></asp:Label></td>
                                   </tr>
                               </table>

                                   
                           </asp:View>
                      <asp:View ID="View2" runat="server">
                          
                                     <div class="breadcrumb">
                                          <i class="fa fa-question-circle"></i>    Edit your profile Note: Changing your name will reset all your obligation accomplishments.
                                        </div>
                         <table>
                           <tr>
                               <td> <asp:FileUpload ID="FileUpload1"   runat="server" /></td>
                               <td> <asp:LinkButton ID="btnUpload" CssClass="btn btn-primary btn-sm"  runat="server"><i class="fa fa-upload" ></i></asp:LinkButton>
                                </td>
                               <td>&nbsp;&nbsp;&nbsp;- Upload Photo</td>
                           </tr>
                       </table>
                      <table class="table table-bordered" >
                          <tr>
                              <td>Name</td> <td><asp:TextBox ID="txtName" CssClass="form-control"  runat="server"></asp:TextBox></td> 
                          </tr>
                             <tr>
                                <td>Email</td><td><asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox></td> 
                           </tr>
                             <tr>
                                <td>ID NO</td><td> <asp:TextBox ID="txtIDNo" CssClass="form-control" MaxLength="8"  runat="server"></asp:TextBox></td> 
                          </tr>
                      </table> 
                   <asp:LinkButton ID="btnCancel" CssClass="btn btn-flat btn-primary"  runat="server">Cancel</asp:LinkButton>  

                       <asp:LinkButton ID="btnEditProfile" CssClass="btn btn-flat btn-primary"   runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton> &nbsp;&nbsp;&nbsp;- Editing your name will log you out.
                           </asp:View>

                       </asp:MultiView>
                 
                 </div>

    <div class="col-lg-3" >
                  <h4>Other Menu</h4>
                  <hr />
                   <ul class="treeview-menu">
               
                <li><a href="Help.aspx">  Help</a></li>
                <li><a href="Members.aspx">  View other Members</a></li>
                 <li>    <asp:LinkButton ID="btnEdit" CssClass="hidden"    runat="server"> Edit Profile </asp:LinkButton>
</li>
              </ul>
                 
                  </div>
                        </div> 
                                </div>
                            </div>
                        </div>

         </section>


    </section> 

   <%-- </ContentTemplate> 
    </asp:UpdatePanel>--%>
    
    
    <%-- Hidden Values --%>
      <asp:Label ID="guid" runat="server" Visible="false"></asp:Label>
      <asp:Label ID="Unit1" runat="server" Visible="false"></asp:Label>
   <asp:Label ID="Office1" runat="server" Visible="false"></asp:Label>
 

    <%--/ Hidden Values --%> 
</asp:Content>

