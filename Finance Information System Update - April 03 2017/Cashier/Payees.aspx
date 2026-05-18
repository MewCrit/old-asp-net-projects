<%@ Page Title="Payee" Language="VB" MasterPageFile="~/Cashier/Site.master"  EnableEventValidation="false" AutoEventWireup="false" CodeFile="Payees.aspx.vb" Inherits="Cashier_Payees" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <section class="content">
        <section class="content-header">
            <h1>Payee Registry</h1> 
        </section>

      <%--  <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
            <ProgressTemplate>
                <div class="modal1">
                    <div class="center1">
                        <img src="../Images/Loadings.gif" />
                    </div>
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>--%>
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

                 <br />
         

                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">
                                 
                                 
                                
                <asp:MultiView ID="MultiView1" runat="server">
                  
                    
                      <asp:View ID="View1" runat="server">
                            <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Registry of Payees.
                                    </div>
                           
                          <div class="pull-left" >
                              <table>
                                  <tr>
                                      <td>
                                          <asp:LinkButton ID="btnSearch" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                       <td>
                                           <asp:TextBox ID="txtSearch" CssClass="form-control"  runat="server"></asp:TextBox>
                                       </td>
                                      <td>
                                          <asp:LinkButton ID="btnAdd"  CssClass="btn btn-flat btn-primary"   runat="server">New Payee</asp:LinkButton>
                                      </td>
                                  </tr>
                              </table>
                          </div>
                          <br /><br /><br />
                          <asp:GridView ID="GvPayees" Width="100%" CssClass="table table-bordered" DataKeyNames="guid" AutoGenerateColumns="false" PageSize="100" OnPageIndexChanging="GvPayees_PageIndexChanging" AllowPaging="true"   runat="server">
                              <Columns>
                                  <asp:TemplateField HeaderText="Payee">
                                      <ItemTemplate>
                                          <asp:LinkButton ID="btnPayee" CommandName="Select"  runat="server"><%#Eval("Payee") %></asp:LinkButton>
                                      </ItemTemplate>
                                  </asp:TemplateField>
                                   <asp:BoundField DataField="IDNumber" HeaderText="ID" />
                                  <asp:BoundField DataField="AccountNumber" HeaderText="Account No." />
                                  <asp:BoundField DataField="AccountType" HeaderText="Account Type" />
                                  <asp:BoundField DataField="BankBranch" HeaderText="Branch" /> 
                                   <asp:BoundField DataField="CreatedDate" HeaderText="Date" />

                              </Columns>
                                <HeaderStyle BackColor="#2980b9"  ForeColor="White" />
                                  <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                    <PagerSettings Position="TopAndBottom" />
                          </asp:GridView>


                    </asp:View>


                      <asp:View ID="View2" runat="server">
                              <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Add Payee section. Upload an ID image files like jpeg, jpg and png.
                                    </div>

                       <div class="col-lg-12" >

                  
                          <div class="col-lg-6" > 
                      
                          <table class="table table-bordered" >
                              <tr>
                                  <td>Payee</td><td> <asp:TextBox ID="txtPayee" CssClass="form-control"  runat="server"></asp:TextBox></td>
                              </tr>
                                 <tr>
                                  <td>AccountNumber</td><td> <asp:TextBox ID="txtAccountNumber" CssClass="form-control"  runat="server"></asp:TextBox></td>
                              </tr>
                                <tr>
                                  <td>AccountType</td><td> <asp:TextBox ID="txtAccountType" CssClass="form-control"  runat="server"></asp:TextBox></td>
                              </tr>
                                <tr>
                                  <td>BankBranch</td><td> <asp:TextBox ID="txtBankBranch" CssClass="form-control"  runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td>ID No</td><td> <asp:TextBox ID="txtID" CssClass="form-control"  runat="server"></asp:TextBox></td>
                              </tr>
                          </table>


                                  </div>


                            <div class="col-lg-6" > 
                                <div class="pull-left" >
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="btnUpload" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-upload" ></i></asp:LinkButton></td>
                                            <td> <asp:FileUpload ID="fu1" CssClass="form-control"  runat="server" /></td>
                                        </tr>
                                    </table>
                                </div>
                                <asp:Image ID="Image1" Width="450" Height="220" runat="server" />
                                <asp:HyperLink ID="HyperLink1" Visible="false"  runat="server">HyperLink</asp:HyperLink>
                                <asp:HyperLink ID="HyperLink2" Visible="false"  runat="server">HyperLink</asp:HyperLink>
                                </div> 

                               </div>
                          <br />
                              <div style="text-align:center ">
                                  <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150"   runat="server">Save</asp:LinkButton>
                              </div>

                    </asp:View>

                </asp:MultiView>


                                </div>
                            </div>
                        </div>
                    </div>

<%--                </ContentTemplate>
            </asp:UpdatePanel>--%>

        </section>

      <asp:Label ID="Name" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <script src="../plugins/moneyMask.js"></script> 



</asp:Content>

