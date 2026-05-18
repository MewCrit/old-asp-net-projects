<%@ Page Title="Cash On Hand" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" CodeFile="CashOnHand.aspx.vb" Inherits="Cashier_CashOnHand" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


       <section class="content">
        <section class="content-header">
            <h1>Cash On Hand</h1>

        </section>
           <br />
              <div class="row">
                <div class="col-md-12">
                 <div class="box">
                   <div class="box-header with-border">

                       <div class="breadcrumb" >
                         <i class="fa fa-question-circle" ></i>  Listed below the collection per account pending for deposit.

                       </div>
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

                       <asp:GridView ID="gvCashOnHand" runat="server" CssClass="table table-bordered" PageSize="100" AllowPaging="true"  OnPageIndexChanging="gvCashOnHand_PageIndexChanging"  AutoGenerateColumns="False" Width ="100%" DataKeyNames="AccountName"  >
                            <Columns>
                                <asp:BoundField DataField="AccountName" HeaderText="Account" ReadOnly="True"
                                    SortExpression="AccountName" />
                                <asp:BoundField DataField="AccountNo" HeaderText="Account No." ItemStyle-Font-Size="Medium"  SortExpression="AccountNo"  ItemStyle-HorizontalAlign="center" />
                                <asp:BoundField DataField="ForDeposit" DataFormatString="{0:N}"  ItemStyle-Font-Size="Medium"  HtmlEncode="false" ItemStyle-HorizontalAlign="right"    HeaderText="For Deposit" ReadOnly="True" SortExpression="ForDeposit" />
                                <asp:BoundField DataField="LastCollectionDate"  HeaderText="Lastt Collection Date" ItemStyle-Font-Size="Medium"  ItemStyle-HorizontalAlign="right"    DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false" ReadOnly="True" SortExpression="LastCollectionDate" />
                                <asp:BoundField DataField="LatestTransactionDate" HeaderText="Last Deposit Date"  ItemStyle-Font-Size="Medium"  ItemStyle-HorizontalAlign="right"   DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false"  ReadOnly="True" SortExpression="LatestTransactionDate" />
                            </Columns>
                           <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                            <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                        </asp:GridView>

                </ContentTemplate> 
            </asp:UpdatePanel> 


                   </div>
                  </div>
                 </div>
                </div>



           </section> 



   <asp:Label ID="Name" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>

</asp:Content>

