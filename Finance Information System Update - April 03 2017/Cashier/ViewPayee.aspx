<%@ Page Title="" Language="VB" MasterPageFile="~/Cashier/Site.master"  AutoEventWireup="false" CodeFile="ViewPayee.aspx.vb" Inherits="Cashier_ViewPayee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    
    <section class="content">
        <section class="content-header">
            <h1> 
        <asp:Label ID="lblPayee" runat="server" Text="Label"></asp:Label></h1> 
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
                                  <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Payee Profile. Upload an image files like jpeg, jpg and png.
                                    </div>


                          

                                <div class="nav-tabs-custom">
                                        <ul class="nav nav-tabs">
                                            <li class="active"><a href="#Div1" data-toggle="tab"><i class="fa fa-user"></i> Payee Info </a></li>
                                            <li><a href="#Div2" data-toggle="tab"><i class="fa fa-money"></i> Transactions </a></li>
                                        </ul>
                                        <div class="tab-content">


                                            <%-- Edit Bank Account --%>

                                            <div class="tab-pane active" id="Div1">
                                                <br />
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
                                <asp:LinkButton ID="bnEdit" CssClass="btn btn-primary btn-flat" width="150"  runat="server">Edit</asp:LinkButton>
                                     <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat" width="150" OnClientClick="return confirm('Delete this Payee?')"  runat="server">Remove</asp:LinkButton>

                                </div>
                                            </div>



                                            <%-- List of Transactions --%>

                                            <div class="tab-pane " id="Div2">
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
                                        <asp:GridView ID="GVTransaction" AutoGenerateColumns="false" DataKeyNames="GuId" OnRowDataBound="GVTransaction_RowDataBound" AllowPaging="true" OnPageIndexChanging="GVTransaction_PageIndexChanging" PageSize="20" Width="100%" CssClass="table table-bordered"  runat="server">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Control Number">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnControlNumber" runat="server"><%#Eval("ReleasesCN") %></asp:LinkButton>
                                                    </ItemTemplate>
                                                
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="Amount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"  HeaderText="Amount" />

                                                    <asp:BoundField DataField="ModeofPayment" HeaderText="Mode of Payment" />
                                                 <asp:BoundField DataField="Status" HeaderText="Status" />
                                                 <asp:BoundField DataField="RelesDate" DataFormatString="{0:MMM dd, yyyy}" HeaderText="Date" />

                                            </Columns>
                                             <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                                        <PagerSettings Position="TopAndBottom" />
                                                        <HeaderStyle BackColor="#2980b9" ForeColor="White" HorizontalAlign="Center" />
                                        </asp:GridView>
                                                </ContentTemplate> 
                                                </asp:UpdatePanel>
                                            </div>



                                        </div>

                                    </div>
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

