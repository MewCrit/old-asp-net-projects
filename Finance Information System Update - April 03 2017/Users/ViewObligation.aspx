<%@ Page Title="Obligation"  Language="VB" MasterPageFile="~/Users/Site.master" AutoEventWireup="false" CodeFile="ViewObligation.aspx.vb"  Debug="true" Inherits="Users_ViewObligation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
           <link href="../Styles/Pop.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content">
        <section class="content-header">
            <h1>Obligation  </h1>

            <ol class="breadcrumb">
                <li><a href="Obligations.aspx"><i class="fa fa-clone"></i>Obligations</a></li>
                <li class="active">View Obligation</li>
            </ol>
        </section>

        <%-- Body  --%>

        <asp:Literal ID="lt1" runat="server"></asp:Literal>
        <section class="content">

            <div class="row">
                <div class="col-lg-12">
                    <div class="box">
                        <div class="box-header with-border">
                            <div class="breadcrumb">
                                 <i class="fa fa-question-circle"></i> Display obligation profile
                            </div>
                           
                            <div class="tab-content">

                                <%-- Obligation --%>

                                <div id="First" class="tab-pane fade in active">



                                    <asp:Label ID="Label2" runat="server" CssClass="hide" Text=""></asp:Label>
                                    <asp:HiddenField ID="ET" runat="server" />
                                    <%-- New Guid --%>
                               


                                              
                                            <div class="Aimy">
                                                <table cellspacing="0" width="100%" class="activity">
                                                    <tr >
                                                         <td colspan="5" style="padding: 5px;">Control Number<br />
                                                            <asp:Label ID="lblControlNumber" runat="server" CssClass="form-control" placeholder="Control number here" Style=" " Width="99%"></asp:Label>
                                                         </td>  
                                                       
                                                        <td colspan="3" style=" padding: 5px;">Charge  FY
                                                        <asp:Label ID="lblChargeYear" CssClass="form-control"  runat="server" Text="Label"></asp:Label>   

                                                         </td>
                                                         <td colspan="2" style=" padding: 5px;"><span>Obligation Date </span>&nbsp;
               
                                                             <asp:Label ID="lblObligationDate" runat="server"   AutoComplete="off" CssClass="form-control" Style=" " Width="99%"></asp:Label>
 
                                                         </td>
                                                    </tr>
                                                    <tr>
                                                        
                                                        <td colspan="3" style="  padding: 5px;">
                                                             Expense Class <br />
                                                        <asp:Label ID="lblExpenseClass" CssClass="form-control"  runat="server" Text="Label"></asp:Label>   

                                                              <asp:Label ID="lblget" ForeColor="Green" CssClass="hide" runat="server" Text="Label"></asp:Label>
                                                        </td> 
                                                        <td colspan="7">
                                                            Payee
                                                                <asp:Label ID="lblPayee" CssClass="form-control"  runat="server" Text="Label"></asp:Label>   
                                                         </td>
                                                    </tr>

                                                         <tr>
                                                        
                                                        <td colspan="3" style="  padding: 5px;">
                                                            Address  <br />
                                                        <asp:Label ID="lblAddress" CssClass="form-control"  runat="server" Text="Label"></asp:Label>   

                                                              <asp:Label ID="Label3" ForeColor="Green" CssClass="hide" runat="server" Text="Label"></asp:Label>
                                                        </td> 
                                                        <td colspan="7">
                                                            Office
                                                                <asp:Label ID="lblMainOffice" CssClass="form-control"  runat="server" Text="Label"></asp:Label>   
                                                         </td>
                                                    </tr> 
                                                   
                                                        
                                                        <tr>
                                                        <td colspan="10">

                                                            <hr />

                                                        <div class="nav-tabs-custom">
                                                                <ul class="nav nav-tabs">
                                                                    <li class="active"><a href="#tab_1" data-toggle="tab"><asp:Label ID="lblCheckExpense"   runat="server" Text=""></asp:Label>&nbsp; Expense      </a></li>
                                                                    <li><a href="#tab_2" data-toggle="tab"><asp:Label ID="lblCheckPR" runat="server" Text="Label"></asp:Label>&nbsp;  Source Documents    </a></li>
                                                                    <li><a href="#tab_3" data-toggle="tab"> <asp:Label ID="lblCheckDisbursement" runat="server" Text="Label"></asp:Label>&nbsp; Disbursement Vouchers   </a></li>
 
                                                                    </ul>
                                                            <div class="tab-content">
                                                                   <div class="tab-pane active" id="tab_1">
                                                                   <div style="overflow:scroll; height:300px; overflow-x:hidden ">
                                                                   <asp:GridView ID="GVObligations" Width="100%" AutoGenerateColumns="false" CssClass="table table-bordered"  runat="server">
                                                                 <Columns>
                                                                    <asp:BoundField DataField="RCenter" HeaderText="Responsibility Center" />
                                                                    <asp:BoundField DataField="FundSource"  HeaderText="Fund Source"  />
                                                                    <asp:BoundField DataField="Appropriationz"  HeaderText="Appropriation"  />
                                                                    <asp:BoundField DataField="ExpenseType"  HeaderText="Object Code"  />
                                                                    <asp:BoundField DataField="Amount"  HeaderText="Amount" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}"  />

                                                                 </Columns>
                                                                <EmptyDataTemplate >
                                                                    <h4><i class="fa fa-close" ></i> No Obligations</h4>
                                                                </EmptyDataTemplate>
                                                                 <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                                            </asp:GridView> 
                                                            &nbsp;&nbsp;Total Amount:  <asp:Label ID="lblTotalAmount" Font-Size="Large" CssClass="hidden" runat="server" ForeColor="Green" Text=""></asp:Label>
                                                            <asp:Label ID="lblTotalAmount1" Font-Size="Large" runat="server" ForeColor="Green" Text=""></asp:Label>
                                               
                                                                          </div>
             
                                                                     </div> 
                                                                          <div class="tab-pane" id="tab_2">
                                                                              <div style="overflow:scroll; height:300px; overflow-x:hidden ">
                                                            <asp:GridView ID="GVPurchaseRequest" Width="100%" AutoGenerateColumns="false" CssClass="table table-bordered"  runat="server">
                                                                 <Columns>
                                                                   
                                                                 <asp:BoundField DataField="SourceDocuments" HeaderText="Documents" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="DocumentDate" HeaderText="Date" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="DocumentControlNo" HeaderText="Control" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="abcAmount" HeaderText="ABC Amount" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" HtmlEncode="false" />  
                                                                 </Columns>
                                                              
                                                                 <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                                            </asp:GridView>
                                                                                  </div>
                                                                              </div>

                                                                   <div class="tab-pane" id="tab_3">
                                                                              <div style="overflow:scroll; height:300px; overflow-x:hidden ">
                                                                                  <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                                                      <ContentTemplate>

                                                                      <asp:GridView ID="GVDisbursements" GridViewFooter="true" AllowPaging="True" runat="server" Width="100%"  AutoGenerateColumns="False" CellPadding="4" ForeColor="Black" DataKeyNames="Guid"  GridLines="Horizontal" CssClass="table-bordered table-hover table"   BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px">
                                                                        <Columns>               
                                                                        <asp:BoundField DataField="id" SortExpression="GUIDs" ItemStyle-CssClass="hide" HeaderStyle-CssClass="hide"><HeaderStyle CssClass="hide"></HeaderStyle><ItemStyle CssClass="hide"></ItemStyle></asp:BoundField>
                                                                        <asp:BoundField DataField="DisburseDate" DataFormatString="{0: MMM dd, yyyy}" HeaderText="Date"/>
                                                                        <asp:BoundField DataField="DisburseCN" HeaderText="Voucher No." ItemStyle-HorizontalAlign="Right" />
                                                                        <asp:BoundField DataField="Payee" HeaderText="Payee" ItemStyle-HorizontalAlign="Center" />
                                                                        <asp:BoundField DataField="DisAmount" ItemStyle-HorizontalAlign="Right"  HeaderText="Credit Amount" DataFormatString="{0:N}" ItemStyle-Width="150"   />
                                                                        <asp:BoundField DataField="DisLessAmount"  ItemStyle-HorizontalAlign="Right"  ItemStyle-Width="250"  HeaderText="Deductions"  /> 
                                                                        <asp:BoundField DataField="DisAmountTotal"  HeaderText="Total" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"   ItemStyle-Width="50"/> 
<%--                                                                    <asp:BoundField DataField="Remarks"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  /> --%>
                                                                           <asp:TemplateField HeaderText="View Release">
                                                                                  <ItemTemplate>
                                                                                    <asp:LinkButton ID="btnView" CommandName="Select" data-toggle="tooltip" class="btn btn-xs btn-success" CausesValidation="false"  title="Select" runat="server"><i class="fa fa-search" ></i></asp:LinkButton>
                                                                                   </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                        </Columns>
                                                                          <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                                                          <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" /> 
                                                             </asp:GridView>

        <asp:ModalPopupExtender ID="mp2" runat="server" PopupControlID="Panel1" TargetControlID="lblpanel" CancelControlID="Button2" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
                            <asp:Panel ID="Panel1" runat="server" Style="display: none" CssClass="modal-dialog " Width="60%">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: #3498db; color: white">
                                        <asp:Button ID="Button2" class="close" runat="server" Text="x" />
                                        <h4 class="modal-title"><i class="fa fa-file"></i> Disbursement Voucher</h4>
                                    </div>
                                    <div class="modal-body" style="font-family: Tahoma">
                                        <asp:Label ID="lbldisbursepayeeguid" CssClass="hidden" runat="server" Text="Label"></asp:Label>
                                                                  <div style="overflow:scroll; height:300px; overflow-x:hidden "> 

                                                                   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                                          <ContentTemplate>
                                                                                
                                                                      <asp:GridView ID="GVR" AutoGenerateColumns="false" runat="server" DataKeyNames="GuId"   Width="99%" ForeColor="Black" GridLines="Horizontal" BackColor="White" BorderColor="#CCCCCC" CssClass="table table-bordered table-hover" BorderStyle="None" BorderWidth="1px">
                                                                        <Columns>
                                                                        <asp:BoundField DataField="Guid" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                                                        <asp:BoundField DataField="RelesDate"  HeaderText="Date of Release" DataFormatString="{0: MMM dd, yyyy}" />
                                                                         <asp:BoundField DataField="Amount"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  />
                                                                        <asp:BoundField DataField="ModeofPayment" HeaderText="Mode of Payment" SortExpression="Payment Mode" HtmlEncode="false" />
                                                                        <asp:BoundField DataField="CheckNo" HeaderText="CheckNo" SortExpression="Check No" HtmlEncode="false" />
                                                                                   <asp:BoundField DataField="Payee" HeaderText="Payee" SortExpression="Check No" HtmlEncode="false" />
                                                                        <asp:TemplateField HeaderText="Control Number">
                                                                            <ItemStyle CssClass="hidden" />
                                                                            <HeaderStyle CssClass="hidden" />
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblr2" runat="server" Text=""><%#Eval("ReleasesCN")%></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:BoundField DataField="RelAmount" HeaderText="Amount Release" DataFormatString="{0:N}" SortExpression="Check No" HtmlEncode="false" />
                                                                            <asp:BoundField DataField="ORnumber" HeaderText="OR number" SortExpression="Check No" HtmlEncode="false" />
                                         
                                                                             </Columns>
                                                                            <FooterStyle BackColor="#CCCC99" ForeColor="Black" />
                                                                             <PagerStyle BackColor="White" ForeColor="Black" HorizontalAlign="Right" />
                                                                                                            <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" /> 

                                                                        </asp:GridView>
                                                                               </ContentTemplate>
                                                                      </asp:UpdatePanel> 

                                                                      </div>
                                                           
                                                            </div>
                                                              
                                    
                                         
                                         
                                    </div>
                                </div>
                            </asp:Panel>

                    <asp:Label ID="lblpanel" runat="server" Text=""></asp:Label>



                                                                                      </ContentTemplate>
                                                                                  </asp:UpdatePanel>
                                                                                  </div>
                                                                       </div> 
                                                                
                                                                            </div>
                                                             </div>
                                                           

                                                            
                                                         </td>
                                                    </tr>

                                                      

                                                </table>
                                                        <table width="100%">
                                                            <tr>
                                                             
                                                            <td colspan="10">
                                                                <b>Particulars</b><br />
                                                                    <asp:Label ID="lblParticulars" CssClass="form-control" TextMode="MultiLine" Height="150" Enabled="false" htmlEncode="false" Width="100%"  runat="server" Text="Label"></asp:Label> 
                                                                </td>
                                                            </tr>
                                                        <tr class="hidden">
                                                            <td>Source Document</td>
                                                            <td colspan="5">
                                                                <asp:Label ID="lblSourceDocuments" CssClass="form-control"  runat="server" Text="Label"></asp:Label>   
                                                            </td>
                                                            <td colspan="5">
 
                                                            </td>
                                                        </tr>
                                                    </table>
                                                     <hr />
                                               Created By: <asp:Label ID="btncreator" Font-Bold="true"  runat="server"></asp:Label><br /> 
                                                <asp:Label ID="lbldate" runat="server" Text="Label"></asp:Label> 
                                             
                                            </div>
 
                                </div>
                                </div>
                            </div>
                        </div> 
                                <%-- / Obligation --%>



              
                     
<%--                            <asp:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panel2" TargetControlID="btncreator" CancelControlID="Button1" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
                            <asp:Panel ID="Panel2" runat="server" Style="display: none" CssClass="modal-dialog " Width="50%">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: #3498db; color: white">
                                        <asp:Button ID="Button1" class="close" runat="server" Text="x" />
                                        <h4 class="modal-title"><i class="fa fa-user"></i> Profile </h4>
                                    </div>
                                    <div class="modal-body" style="font-family: Tahoma">


                                    
                                         
                                         
                                    </div>
                                </div>
                            </asp:Panel>--%>





                            </div>

                        </div>
                   
        </section>

    </section>

    <%--/ Contents--%>

     <asp:HiddenField ID="lblOffice" runat="server" />


</asp:Content>

