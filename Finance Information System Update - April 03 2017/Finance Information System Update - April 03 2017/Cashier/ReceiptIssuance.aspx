<%@ Page Title="Receipt Issuance" Language="VB" MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" debug="true" CodeFile="ReceiptIssuance.aspx.vb" Inherits="Cashier_ReceiptIssuance" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <section class="content">
        <section class="content-header">
            <h1>Receipt Issuances </h1>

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
                                <asp:Label ID="lblGUID" CssClass="hidden" runat="server" Text="Label"></asp:Label>

                                <asp:MultiView ID="MultiView1" runat="server">


                                    <%-- Display Receipt --%>

                                    <asp:View ID="View1" runat="server">
                                         

                                    <div class="breadcrumb">
                                          <i class="fa fa-question-circle"></i>    Click the add button for new deposit or provide a keyword to locate. 
                                    </div>

                                    <div class="pull-right" >
                                    <table>
                                        <tr>
                                            <td> <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                            <td> <asp:TextBox ID="txtSearch" CssClass ="form-control"  runat="server"></asp:TextBox></td>
                                            <td> <asp:LinkButton ID="btnNewReceipt" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-plus" ></i> New Receipt</asp:LinkButton> </td>
                                        </tr>
                                     </table> 
                                    </div>

                                        <hr />
                                       
                                    <asp:GridView ID="gvReceiptIssuance" Width="100%" OnPageIndexChanging="gvReceiptIssuance_PageIndexChanging" DataKeyNames="GUID" AllowPaging="true" PageSize="100" runat="server" AutoGenerateColumns="False" CssClass="table-bordered table">
                                        <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                       <%#Container.DataItemIndex +1 %>.
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            <asp:ButtonField CommandName="Select" ItemStyle-HorizontalAlign="center"   ControlStyle-ForeColor="Blue" ControlStyle-Font-Underline="false"   DataTextField="SerialNo" HeaderText="SerialNo" SortExpression="SerialNo" />
                                            <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
                                            <asp:BoundField DataField="Payor" HeaderText="Payor" SortExpression="Payor" />
                                             <asp:BoundField DataField="AmountNet" DataFormatString="{0:N}" HtmlEncode="false"  HeaderText="Amount" ItemStyle-HorizontalAlign="right"   ReadOnly="True" SortExpression="AmountNet" />
                                            <asp:BoundField DataField="CheckInfo" HeaderText="CheckInfo" SortExpression="CheckInfo" />
                                             <asp:BoundField DataField="UpdatedBy" HeaderText="UpdatedBy" SortExpression="UpdatedBy" />
                                            <asp:BoundField DataField="UpdatedDate" HeaderText="UpdatedDate" SortExpression="UpdatedDate" />
                                         </Columns>
                                       <EmptyDataTemplate>
                                           <h4><i class="fa fa-close" ></i> No Records Found.</h4>
                                       </EmptyDataTemplate>
                                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                        <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                    </asp:GridView>
                                        

                                     </asp:View>
                                     
                                    <%-- / Display Receipt --%>



                                     <asp:View ID="View2" runat="server">
                                          
                                            <div class="breadcrumb">
                                                  <i class="fa fa-question-circle"></i> Please provide below the receipt information and its breakdown.
                                            </div>
                                         <div class="col-md-2" >
                                             </div>

                                           <div class="col-md-8" >


                                               <table>
                                                   <tr>
                                                       <td></td>
                                                   </tr>
                                               </table>


                                               <table width="100%" class="table table-bordered" >
                                                   <tr>
                                                       <td>Select a Reciept Book</td>   <td>  <asp:DropDownList ID="ddlRecieptBooks" AutoPostBack="true"  CssClass="form-control"  runat="server"></asp:DropDownList></td>
                                                   </tr>
                                                   <tr>
                                                    <td>Account Name</td>
                                                   <td><asp:DropDownList ID="ddlAccountName" CssClass="form-control"  runat="server"></asp:DropDownList></td>
                                                  
                                                   </tr>
                                                    <tr>
                                                   <td>Reciept No</td>
                                                   <td> <asp:DropDownList ID="ddlReceiptNo" Enabled="false"   CssClass="form-control" runat="server"></asp:DropDownList></td>
                                               </tr>  
                                                   <tr>
                                                   <td> Issue to</td>
                                                   <td><asp:TextBox ID="txtIssue"  CssClass="form-control"  placeholder="Payor"   runat="server"></asp:TextBox> </td>
                                                   
                                               </tr>
                                                   <tr>
                                                       <td>Date</td>
                                                   <td><asp:TextBox ID="txtDate"  CssClass="form-control" placeholder="MMM dd, yyyy" AutoComplete="Off" runat="server"></asp:TextBox> 
                                                  <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtDate" runat="server" TargetControlID="txtDate" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                   </td>
                                                   </tr>

                                                     <tr>
                                                   <td>Payment in Cash</td>
                                                   <td> <asp:TextBox ID="txtPaymentinCash"   onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" placeholder="0.00"  runat="server"></asp:TextBox></td>
                                                 
                                               </tr>
                                                   <tr>
                                                         <td>Payment in Check</td>
                                                   <td><asp:TextBox ID="txtPaymentinCheck"   onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" placeholder="0.00"  runat="server"></asp:TextBox> </td>
                                                   </tr>
                                              
                                          
 <tr>
                                                   <td> Reference Check</td>
                                                   <td> <asp:TextBox ID="txtReferenceCheck"  CssClass="form-control"  runat="server"></asp:TextBox></td>
                                                  
                                                 </tr>
                                                    <tr>
                                                    <td>Check Info</td>
                                                   <td><asp:TextBox ID="txtCheckInfo"  CssClass="form-control"   runat="server"></asp:TextBox> </td>
                                               </tr>
                                                   <tr>
                                                        <td> Check Date</td>
                                                   <td><asp:TextBox ID="txtCheckDate"  CssClass="form-control" placeholder="MMM dd, yyyy" AutoComplete="Off"  runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="Calendar2" PopupButtonID="txtCheckDate" runat="server" TargetControlID="txtCheckDate" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                   </td> 
                                                   </tr>
                                                <tr>
                                                   <td>	Payment in Money Order</td>
                                                   <td> <asp:TextBox ID="txtMoneyOrder" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox></td>
                                                </tr>  
                                                        <tr>
                                                   <td>Money Order Info</td>
                                                   <td><asp:TextBox ID="txtMoneyOrderInfo" CssClass="form-control"   runat="server"></asp:TextBox> </td>
                                                   </tr>
                                                   <tr>
                                                          <td>	Collecting Officer</td>
                                                   <td><asp:TextBox ID="txtOfficer"  CssClass="form-control"   runat="server"></asp:TextBox> </td>
                                                  
                                                   </tr>
                                               </table>
                                           </div>
                                          <div class="col-md-2" >
                                             </div>
                                            <br />
                                          
                                           
                                           <div class="col-md-12" >
                                             
                                           <div style="text-align:center ">
                                           <asp:LinkButton ID="btnAdd" CssClass="btn btn-primary btn-flat" Width="150" runat="server">Save New Receipt</asp:LinkButton>
                                           <asp:LinkButton ID="btnClear" CssClass="btn btn-primary btn-flat"  Width="150" runat="server">Clear</asp:LinkButton>
                                            </div>
                                           </div>

                                     </asp:View>



                                     <asp:View ID="View3" runat="server">

                                         <div class="breadcrumb">
                                             <i class="fa fa-question-circle"  ></i> Please provide below the receipt information and its breakdown.
                                         </div>
                                          
                                        
                                         
                                         <div class="col-lg-12" > 
   <asp:Label ID="lblguidhidden" CssClass="hidden"  runat="server" Text="Label"></asp:Label>
                                       
                                      <h4>Receipt Issuance</h4>

                                             <table width="100%">
                                                 <tr>
                                                     <td>Account Name
                                                         <asp:DropDownList ID="ddlAccountName1" CssClass="form-control"  runat="server"></asp:DropDownList>
                                                     </td>
                                                     <td>Reciept No
                                                         <asp:TextBox ID="ddlReceiptNo1" Enabled="false" CssClass="form-control"  runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>
                                                         Issue to
                                                         <asp:TextBox ID="txtPayor1"  CssClass="form-control"  placeholder="Payor"   runat="server"></asp:TextBox>  
                                                     </td>
                                                     <td>
                                                         Date
                                                         <asp:TextBox ID="txtDate1"  CssClass="form-control" placeholder="MMM dd, yyyy" AutoComplete="Off" runat="server"></asp:TextBox> 
                                                  <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtDate" runat="server" TargetControlID="txtDate1" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                     </td>
                                                     <td>
                                                         Reference Check
                                                         <asp:TextBox ID="txtReferenceCheck1"  CssClass="form-control"  runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>
                                                         Check Date
                                                         <asp:TextBox ID="txtCheckDate1"  CssClass="form-control" placeholder="MMM dd, yyyy" AutoComplete="Off"  runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="txtCheckDate" runat="server" TargetControlID="txtCheckDate1" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                     </td>
                                                 </tr>
                                                 <tr>
                                                     <td>
                                                         Payment in Cash
                                                         <asp:TextBox ID="txtPaymentInCash1"   onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" placeholder="0.00"  runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>Payment in Check
                                                         <asp:TextBox ID="txtPaymentInCheck1"   onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" placeholder="0.00"  runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>
                                                         Check Info
                                                         <asp:TextBox ID="txtCheckInfo1"  CssClass="form-control"   runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>
                                                         Payment in Money Order
                                                         <asp:TextBox ID="txtPaymentInMoneyOrder1" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>Money Order Info
                                                         <asp:TextBox ID="txtMoneyOrderInfo1" CssClass="form-control"   runat="server"></asp:TextBox>
                                                     </td>
                                                     <td>
                                                         Collecting Officer
                                                         <asp:TextBox ID="txtCollectingOfficer1"  CssClass="form-control"   runat="server"></asp:TextBox> 
                                                     </td>
                                                 </tr>
                                             </table>


                                             <div class="pull-right" >
                                         <asp:LinkButton ID="btnEditissuance" CssClass="btn btn-primary btn-flat" Width="150"  runat="server"><i class="fa fa-edit" ></i> Edit  </asp:LinkButton>
                                         <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-flat" Width="150" OnClientClick="return confirm('Deleting this Reciept will also delete all the Reciept Breakdown. Continue Action?')" runat="server"><i class="fa fa-close" ></i> Remove  </asp:LinkButton>
                                  
                                             </div>
      
                                         
                                            </div>
                                          
                                        
                                       
                                          
                                       
                                         <div class="col-lg-12" > 
                                             <br />

                                              <div class="breadcrumb">
                                             <i class="fa fa-question-circle"  ></i> Please provide the below the breakdown of particulars for the above receipt.

                                         </div>

                                        <h4>Registry Breakdown</h4>

                                             <div class="pull-right" >
                                                 <a href="AddUacs.aspx" target="_blank" ><i class="fa fa-info" ></i> Click here to Check Account Codes</a>
                                             <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>

                                                  </div>
                                         <br />
                                           <table width="100%">
                                             <tr>
                                                 <td> Account Code</td> 
                                                 <td> Particular </td> 
                                                 <td> Amount </td> 
                                                 <td> Fund </td> 
                                             </tr>
                                             <tr>
                                                 <td>   <asp:TextBox ID="txtAccountCode"  CssClass ="form-control"  runat="server"></asp:TextBox></td>
                                                 <td>   <asp:TextBox ID="txtParticle"  CssClass ="form-control"  runat="server"></asp:TextBox> </td>
                                                 <td>   <asp:TextBox ID="txtBreakDownAmount"  CssClass ="form-control"  onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox> </td>
                                                 <td>   <asp:DropDownList ID="ddlFundSource" CssClass ="form-control" runat="server">
                                                            <asp:ListItem Text="101" Value="101" />
                                                            <asp:ListItem Text="155" Value="155" />
                                                            <asp:ListItem Text="ERF" Value="ERF" />
                                                            <asp:ListItem Text="R.A. 9275" Value="R.A. 9275" />
                                                            <asp:ListItem Text="DST" Value="DST" /> 
                                                        </asp:DropDownList>  </td>
                                                 <td>   <asp:LinkButton ID="btnAdds" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-plus" ></i></asp:LinkButton></td>
                                                
                                             </tr>
                                         </table>
                                         
                                         <div style="overflow:scroll; overflow-x:hidden; height:400px;">
                                        <br />
                                         <asp:GridView ID="gvbreakDown" CssClass="table table-bordered" OnRowCommand="gvbreakDown_RowCommand" AutoGenerateColumns="false"  Width="100%"  runat="server">
                                             <Columns>
                                                 <asp:BoundField DataField="AccountCode"  HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="center"   HeaderText="Account Code" SortExpression="AccountCode" />
                                                 <asp:BoundField DataField="Particular" HeaderText="Particular" SortExpression="Particular" />
                                                 <asp:BoundField DataField="Amount" DataFormatString="{0:N}" HtmlEncode="false" ItemStyle-HorizontalAlign="right"    HeaderText="Amount" SortExpression="Amount" />
                                                 <asp:TemplateField HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"   >
                                                        <ItemTemplate>
                                                            <asp:Button ID="btnCancel" CommandName="Remove"  Text="Remove" CommandArgument='<%#Eval("id") %>'    CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove"   BorderStyle="None"  OnClientClick = "return confirm('Remove the selected breadkdown?');" ToolTip="Click to remove this breakdown." runat="server" />
                                                        </ItemTemplate> 
                                                    </asp:TemplateField> 
                                             </Columns>
                                             <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                         </asp:GridView>
                                            </div>




                                                   </div>
                                         

                                       </asp:View>




                                </asp:MultiView>


                                


                                </div>
                            </div>
                        </div>
                    </div>
        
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

