<%@ Page Title="" Language="VB" MasterPageFile="~/Administrator/MasterPage.master"  AutoEventWireup="false" CodeFile="ViewMember.aspx.vb" Inherits="Administrator_ViewMember" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">
        <section class="content-header">
        </section>
        <section class="content">

            <div class="row">
                <div class="col-md-12">

                    <div class="box">
                        <div class="box-header with-border">

                            <div class="col-lg-3">
                                <br />
                                <br />
                                <br />
                                <asp:Image ID="Image1" class="profile-user-img img-responsive img-circle" alt="Image" Height="190" Width="180" runat="server" />


                            </div>
                            <div class="col-lg-6">
                                <asp:MultiView ID="MultiView1" runat="server">

                                    <asp:View ID="View1" runat="server">
                                        <h4>ABOUT</h4>
                                        <br />
                                        <table class="table table-bordered">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Name1" Font-Size="X-Large" runat="server"></asp:Label><br />
                                                    <br />
                                                    <asp:Label ID="lblID" Font-Size="Medium" runat="server"></asp:Label>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Office" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Email" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                              <tr>
                                                <td>
                                                    <asp:Label ID="Mobile" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Unit" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                             <tr>
                                                <td>
                                                    <asp:Label ID="lbldepartment" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                             <tr>
                                                <td>
                                                    <asp:Label ID="lblPrevilege" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Date" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                             <tr>
                                                <td>
                                                    <asp:Label ID="lblStatus" Font-Size="Medium" runat="server"></asp:Label></td>
                                            </tr>
                                        </table>


                                    </asp:View>
                                    <asp:View ID="View2" runat="server">

                                        <div class="breadcrumb">
                                            <i class="fa fa-question-circle"></i> Edit your profile Note: Changing your name will reset all your encoded disbursement accomplishments.
                                        </div>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:FileUpload ID="FileUpload1" runat="server" /></td>
                                                <td>
                                                    <asp:LinkButton ID="btnUpload" CssClass="btn btn-primary btn-sm" runat="server"><i class="fa fa-upload" ></i></asp:LinkButton>
                                                </td>
                                                <td>&nbsp;&nbsp;&nbsp;- Upload Photo</td>
                                            </tr>
                                        </table>
                                        <table class="table table-bordered">
                                            <tr>
                                                <td>Unit</td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDivision" CssClass="form-control" runat="server">
                                                        
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                             <tr>
                                                <td>ID NO</td>
                                                <td>
                                                    <asp:TextBox ID="txtIDNo" CssClass="form-control" MaxLength="8" runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>Name</td>
                                                <td>
                                                    <asp:TextBox ID="txtName" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                             <tr>
                                                <td>Mobile</td>
                                                <td>
                                                    <asp:TextBox ID="txtMobile" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>Email</td>
                                                <td>
                                                    <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                            
                                            <tr class="hidden">
                                                <td>Office</td>
                                                <td>
                                                    <asp:DropDownList ID="ddlOffice" CssClass="form-control" runat="server">
                                                            <asp:ListItem Value="R01">R01 - Region 01</asp:ListItem>
                                                            <asp:ListItem Value="R02">R02 - Region 02</asp:ListItem>
                                                            <asp:ListItem Value="R03">R03 - Region 03</asp:ListItem>
                                                                                      <asp:ListItem Value="R4A">R4A - Region 4A</asp:ListItem>
                                                                                      <asp:ListItem Value="R4B">R4B - Region 4B</asp:ListItem>
                                                                                      <asp:ListItem Value="R05">R05 - Region 05</asp:ListItem>
                                                                                      <asp:ListItem Value="R06">R06 - Region 06</asp:ListItem>
                                                                                      <asp:ListItem Value="R07">R07 - Region 07</asp:ListItem>
                                                                                      <asp:ListItem Value="R08">R08 - Region 08</asp:ListItem>
                                                                                      <asp:ListItem Value="R09">R09 - Region 09</asp:ListItem>
                                                                                      <asp:ListItem Value="R10">R10 - Region 10</asp:ListItem>
                                                                                      <asp:ListItem Value="R11">R11 - Region 11</asp:ListItem>
                                                                                      <asp:ListItem Value="R12">R12 - Region 12</asp:ListItem>
                                                                                      <asp:ListItem Value="R13">R13 - Region 13</asp:ListItem>
                                                                                      <asp:ListItem Value="NCR">NCR - Nation Capital Region</asp:ListItem>
                                                                                      <asp:ListItem Value="CAR">CAR - Cordillera Administrative Region</asp:ListItem>
                                                                                      <asp:ListItem Value="NIR">NIR - Negros Island Regions</asp:ListItem>
                                                                                      <asp:ListItem Value="CO">CO - EMB Central Office</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>

                                           
                                            <tr>
                                                <td>Module</td>
                                                <td>
                                                    <asp:DropDownList ID="ddlModules" CssClass="form-control" runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem Value="Budget">Budget</asp:ListItem>
                                                        <asp:ListItem Value="Accounting">Accounting</asp:ListItem>
                                                        <asp:ListItem Value="Cashier">Cashier</asp:ListItem>
                                                        <asp:ListItem Value="Property">Property</asp:ListItem>
                                                           <asp:ListItem Value="Others">Others</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                             
                                             <tr>
                                                <td>Previlege</td>
                                                <td>
                                                    <asp:DropDownList ID="ddlPrevilege" CssClass="form-control" runat="server">
                                                        <asp:ListItem>User</asp:ListItem>
                                                         <asp:ListItem>Executive</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                             <tr>
                                                <td>Status</td>
                                                <td>
                                                    <asp:CheckBox ID="ckActive" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:LinkButton ID="btnEditProfile" CssClass="btn btn-flat btn-primary" Width="150" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>

                                        <asp:LinkButton ID="btnCancel" CssClass="btn btn-flat btn-danger" Width="150" runat="server"><i class="fa fa-close" ></i> Cancel</asp:LinkButton>

                                        &nbsp;&nbsp;&nbsp;  
                                    </asp:View>

                                </asp:MultiView>

                            </div>
                    
                            <div class="col-lg-3">
                                <h4>Other Menu</h4>
                                <hr />
                                <div class="hidden">
                                    Data Encoded
                                    <asp:Label ID="NumberActivities" ForeColor="Blue" Font-Bold="True" Font-Size="Large" runat="server" Text="Label"></asp:Label>
                                </div>
                                <br />
                                <ul>

                                    <li>
                                        <asp:LinkButton ID="btnEdit" CssClass="btn btn-success btn-flat"  runat="server"><i class="fa fa-edit" ></i> Edit Profile </asp:LinkButton></li>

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
    <asp:Label ID="Name" Font-Size="X-Large" Visible="false" runat="server"></asp:Label>

    <%--/ Hidden Values --%>
</asp:Content>

