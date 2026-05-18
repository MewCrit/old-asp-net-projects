<%@ Page Title="Receipt Books" Language="VB" MasterPageFile="~/Cashier/Site.master"   AutoEventWireup="false" CodeFile="ReceiptBooks.aspx.vb" Inherits="Cashier_ReceiptBooks" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     
    <section class="content">
        <section class="content-header">
            <h1>Receipt Books </h1> 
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
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

                 <br />
         
                <div class="row">
                    <div class="col-md-12">
                        <div class="box">
                            <div class="box-header with-border">


                                <asp:MultiView ID="MultiView1" runat="server">


                                   <%-- Receipt View --%>

                                   <asp:View ID="View1" runat="server">
                                        
                                    <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i>  Below the list of Check Books. To add a check book, click the 'Add New Receipt' button.
                                    </div>
                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnAddNewReceipt" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-plus" ></i> New Receipt Book</asp:LinkButton>
                                        </div>
                                       <div class="pull-left" >
                                           <table>
                                               <tr>
                                                   <td>
                                                       <asp:LinkButton ID="btnSearchReciept"  CssClass="btn btn-flat btn-primary" runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                                   <td> <asp:TextBox ID="txtSearchReceipt" placeholder="Search for Receipt Book Name" CssClass="form-control"  runat="server"></asp:TextBox></td>
                                                   <td>
                                                   <asp:DropDownList ID="ddlRecieptYear" CssClass="form-control" AutoPostBack="true" Visible="false"    runat="server"></asp:DropDownList></td>
                                               </tr>
                                           </table>
                                       </div>
                                        <asp:GridView ID="GVLoadRecieptBooks" AutoGenerateColumns="false" OnPageIndexChanging="GVLoadRecieptBooks_PageIndexChanging" DataKeyNames="GUID" AllowPaging="True" PageSize="50"   CssClass="table table-bordered" Width="100%"  runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="RecieptBookName" ItemStyle-Font-Size="Medium"   HeaderText="Reciept Book Name" />
                                                <asp:BoundField DataField="SerialNoStart" ItemStyle-Font-Size="Medium" ItemStyle-ForeColor="Blue"  HeaderText="Serial" />
                                                <asp:BoundField DataField="SerialNoEnd" ItemStyle-Font-Size="Medium"  ItemStyle-ForeColor="Blue"  HeaderText="End of Serial" />
                                                <asp:BoundField DataField="QtyAvailable" ItemStyle-Font-Size="Medium"  ItemStyle-HorizontalAlign="Center"    HeaderText="Available" />
                                                <asp:BoundField DataField="DateReceived" DataFormatString="{0:MMM/dd/yyyy}" ItemStyle-Font-Size="Medium"  HeaderText="DateReceived" />
                                                <asp:TemplateField HeaderText="Actions" ItemStyle-Width="100">
                                                     <ItemTemplate>
                                                         <asp:LinkButton ID="btnSelect" CssClass="btn btn-success btn-xs" CommandName="Select" runat="server"><i class="fa fa-search" ></i> Select</asp:LinkButton>
                                                     </ItemTemplate>
                                                 </asp:TemplateField>
                                            </Columns>
                                             <EmptyDataTemplate>
                                                <h4><i class="fa fa-close" ></i> No Receipt Book Found.</h4>
                                            </EmptyDataTemplate>
                                            <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                              <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                        </asp:GridView>




                                    </asp:View>

                                  <%-- / Receipt View --%>


                                    <%--  Receipt Books --%>
                                   
                                   <asp:View ID="View2" runat="server">

                                      <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Please provide below the starting and ending serial no. button.
                                    </div>


                                          <div class="col-lg-7" >
                                                    <table width="100%">
                                                        <tr> 
                                                            <td>Reciept Book Title</td>
                                                            <td> <asp:TextBox ID="txtRecieptBookName" CssClass="form-control" placeholder="Title of Reciept Book"  runat="server"></asp:TextBox></td>
                                                            <td> <asp:RequiredFieldValidator ID="titles" runat="server" ForeColor="Red"    ValidationGroup="reciept" ControlToValidate="txtRecieptBookName"  ErrorMessage="*Title of Receipt Book"></asp:RequiredFieldValidator></td>
                                                             
                                                        </tr>
                                                        <tr>
                                                            <td>Serial Start</td>
                                                            <td><asp:TextBox ID="txtStart" CssClass="form-control" placeholder="Serial Start"  runat="server"></asp:TextBox></td>
                                                            <td> <asp:RequiredFieldValidator ID="start" runat="server" ForeColor="Red"    ValidationGroup="reciept" ControlToValidate="txtStart"  ErrorMessage="*Starting Serial"></asp:RequiredFieldValidator></td>
                                                        </tr>
                                                        <tr>
                                                             <td>Serial End</td>
                                                            <td> <asp:TextBox ID="txtEnd" CssClass="form-control" placeholder="Serial End" runat="server"></asp:TextBox></td>
                                                              <td><asp:RequiredFieldValidator ID="end" runat="server" ForeColor="Red"    ValidationGroup="reciept" ControlToValidate="txtEnd"  ErrorMessage="*Ending Serial"></asp:RequiredFieldValidator></td>
                                                        </tr>
                                                          <tr>
                                                             <td>Receipt Book Code</td>
                                                             <td> 
                                                                 <asp:TextBox ID="txtReceiptCode" CssClass="form-control"  placeholder="Receipt Book Code" runat="server"></asp:TextBox>
                                                             </td>
                                                            <td>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ForeColor="Red"    ValidationGroup="reciept" ControlToValidate="txtReceiptCode"  ErrorMessage="*Receipt Book Code"></asp:RequiredFieldValidator>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                             <td>Date Recieved</td>
                                                             <td> 
                                                                 <asp:TextBox ID="txtDate" CssClass="form-control"  placeholder="Date Received" runat="server"></asp:TextBox>
                                                                 <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtDate"  runat="server" TargetControlID="txtDate" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                            </td>
                                                            <td>
                                                                <asp:RequiredFieldValidator ID="datev" runat="server" ForeColor="Red"    ValidationGroup="reciept" ControlToValidate="txtDate"  ErrorMessage="*Date Recieved"></asp:RequiredFieldValidator>
                                                            </td>
                                                        </tr>
                                                    </table>
                                              <br />
                                              <div style="text-align:center">
                                                            <asp:LinkButton ID="btnPost" CssClass="btn btn-primary btn-flat" Width="120" ValidationGroup="reciept"  runat="server">Post</asp:LinkButton> 
                                                            <asp:LinkButton ID="btnClose" CssClass="btn btn-primary btn-flat" Width="120" runat="server">Close</asp:LinkButton> 
                                              </div>
                                                         
                                                </div>
                                           
                                                             
                                    </asp:View>

                                    <%-- /  Receipt Books --%>

                                    <asp:View ID="View3" runat="server">

                            <asp:Label ID="lblhiddenguid" CssClass="hidden" runat="server" Text=""></asp:Label>

                                        <div class="breadcrumb" >
                                           <i class="fa fa-question-circle"></i>  Provide the keyword from serial no, payor, or status of receipt to locate.	
                                        </div>
                                          <div class="pull-left">
                                                <table>
                                                    <tr>
                                                        <td> <asp:LinkButton ID="btnSearch" CssClass="btn btn-flat btn-primary"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                                        <td>  <asp:TextBox ID="txtSearch" CssClass="form-control" placeholder="Search..."  runat="server"></asp:TextBox></td>
                                                    </tr>
                                                </table> 
                                             </div>  

                                        <div class="pull-right" >
                                            <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat" OnClientClick="return confirm('Do you want to remove all RecieptBooks?')"  runat="server"><i class="fa fa-close" ></i> Remove All</asp:LinkButton>
                                        </div>


                                        <hr />

                                <asp:GridView ID="gvReceiptStatus" Width="100%"  runat="server"  CssClass="table table-bordered" DataKeyNames="GUID" OnRowDataBound="gvReceiptStatus_RowDataBound" AutoGenerateColumns="False"  >
                                        <Columns>
                                                <asp:BoundField DataField="SerialNo" ItemStyle-HorizontalAlign="center" ItemStyle-Font-Size="Medium"   ItemStyle-Width="150px"  HeaderText="Serial No" SortExpression="SerialNo" />
                                                <asp:BoundField DataField="Status"  ItemStyle-HorizontalAlign="center"  ItemStyle-Width="150px"  HeaderText="Status" SortExpression="Status" />
                                                <asp:BoundField DataField="Payor" HeaderText="Payor" SortExpression="Payor" />
                                                <asp:BoundField DataField="AmountNet" DataFormatString="{0:N}" ItemStyle-Width="150px"  ItemStyle-HorizontalAlign="right"   HeaderText="Amount" SortExpression="AmountNet" />
                                                <asp:TemplateField HeaderText="Cancel/Revert"  ItemStyle-Width="80px"   ItemStyle-HorizontalAlign="center" >
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnCancelReceipt" data-toggle="tooltip" title="Cancel this Receipt?" CommandName="Select" CssClass="btn btn-xs btn-warning" Text="Cancel" runat="server" />
                                                    </ItemTemplate> 
                                                </asp:TemplateField> 
                                          </Columns>
                                   
                                    <HeaderStyle ForeColor="White" BackColor="#2980b9" />
                                    </asp:GridView>     
                                      

                                    </asp:View>
                                  


                                </asp:MultiView>



                                </div>
                            </div>
                        </div>
                    </div>

        </section>

                </ContentTemplate>
            </asp:UpdatePanel>
        </section> 
    <asp:Label ID="Name" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false" ></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <script src="../plugins/moneyMask.js"></script> 



</asp:Content>

