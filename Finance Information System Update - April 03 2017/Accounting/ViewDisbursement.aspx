<%@ Page Title="" Language="VB" MasterPageFile="~/Accounting/Site.master" Debug="True" AutoEventWireup="false" CodeFile="ViewDisbursement.aspx.vb" Inherits="Accounting_ViewDisbursement" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content">
        <section class="content-header">
            <h1>Voucher: <asp:Label ID="lblVoucher" runat="server" Text="Label"></asp:Label>  </h1>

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
        
          <section class="content">
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                                <div class="box-header with-border">

                                       <div class="breadcrumb">
                                        <i class="fa fa-question-circle"></i> Search and Add the obligation / payee. Make sure you click <label style="color:#f00"><i class="fa fa-save"></i> Save</label> to finalize your work. 
                                    </div>

                                          <asp:HiddenField ID="TabName" Value="0" runat="server" /> 
                                <b>Particulars:</b>
                                <p>
                                    &nbsp;  &nbsp;  &nbsp; - <asp:Label ID="lblRemarks" runat="server" Text=""></asp:Label>

                                </p>   
                                    <br />   

                    <div id="dvTab">
                        
                    <ul class="nav nav-tabs">
                                <li class="active"><a data-toggle="tab" aria-controls="Payees" role="tab" href="#First"><b>Payees</b></a></li>
                                <li><a data-toggle="tab" role="tab" aria-controls="Deductions" href="#Second"><b>Deductions</b></a></li> 
                         </ul>
                    <div class="tab-content">
                                <br />
                              
                              <%-- Obligation --%>

                         <div id="First" class="tab-pane fade in active">




                             <div class="pull-left" >
                             <asp:LinkButton ID="btnSearchPayee" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search"></i> Search Payee</asp:LinkButton>

                             </div>



                             <br />
                             <asp:Label ID="lblnet1" Visible="false"  runat="server" Text="Label"></asp:Label>
                             <asp:Label ID="lbldeduct1" Visible="false"  runat="server" Text="Label"></asp:Label>
                             <asp:GridView ID="GVPayee" CssClass="table table-bordered" Width="100%" AutoGenerateColumns="false" OnRowDataBound="GVPayee_RowDataBound" OnRowCommand="GVPayee_RowCommand" DataKeyNames="Guid"    runat="server">
                                 <Columns>
                                     <asp:BoundField DataField="ObligationCN" ItemStyle-Font-Size="Large" ItemStyle-ForeColor="#0000ff"  HeaderText="Obligation Control No." />
                                       <asp:TemplateField HeaderText="Payee">
                                           <ItemTemplate>
                                               <asp:TextBox ID="txtpayee" CssClass="form-control"  runat="server" Text='<%#Eval("Payee") %>' />
                                           </ItemTemplate>
                                       </asp:TemplateField>
                                       <asp:TemplateField HeaderText="Gross Amount" ItemStyle-HorizontalAlign="Right" >
                                           <ItemTemplate>
                                               <asp:TextBox ID="txtnetamount" CssClass="form-control" runat="server" Text='<%#Eval("NetAmount", "{0:N}") %>' />
                                           </ItemTemplate>
                                       </asp:TemplateField> 
                                       <asp:BoundField DataField="Deductions"   DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"   HeaderText="Deduction" />
                                         <asp:BoundField DataField="TotalAmount"  DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"  HeaderText="Net Amount"  />

                                      <asp:BoundField DataField="DateAdded" HeaderText="Date" DataFormatString="{0: MMM dd, yyyy}" />
                                        <asp:BoundField DataField="Guid" ItemStyle-CssClass="hidden"  HeaderStyle-CssClass="hidden"  />
                                        <asp:TemplateField HeaderText="Actions">
                                           <ItemTemplate>
                                               <asp:LinkButton ID="btnManagement" data-toggle="tooltip" CommandName="Select" title="Add Deductions" CssClass="btn btn-success btn-xs" runat="server"><i class="fa fa-minus" ></i></asp:LinkButton>
                                            <asp:LinkButton ID="btnRemove"  OnClientClick="return confirm('Delete this payee?')"  data-toggle="tooltip" title="Remove" CssClass="btn btn-danger btn-xs"    CommandArgument='<%#Eval("id")%>' CommandName="Remove"  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                          
                                                </ItemTemplate>
                                       </asp:TemplateField> 

                                 </Columns>
                                  <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                                               <EmptyDataTemplate>
                                                                   <i class="fa fa-close" ></i> No Record 
                                                              </EmptyDataTemplate>

                             </asp:GridView>
                              
                             <div class="pull-left" >
                                    <table>
                                         <tr>
                                            <td><b>Total Deductions:</b></td>  <td>&nbsp;&nbsp; <asp:Label ID="lblDeductions" ForeColor="Blue" Font-Size="Large"  runat="server" Text=""></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td><b>Total Net Amount:</b></td>  <td>&nbsp;&nbsp; <asp:Label ID="lblNetAmount" ForeColor="Blue" Font-Size="Large"   runat="server" Text=""></asp:Label></td>
                                        </tr>
                                        
                                    </table>
                             </div>
                             <div class="pull-right" >
                                    <asp:LinkButton ID="btnSave"   Width="150" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-save"></i> Save</asp:LinkButton>
                                  <asp:LinkButton ID="btnRemove"   Width="150" OnClientClick="return confirm('Do you want to delete this Disbursement Voucher?')" CssClass="btn btn-danger btn-flat"  runat="server"><i class="fa fa-close"></i> Remove</asp:LinkButton>

                             </div>
                                                        
                              
                           </div>

                         <div id="Second" class="tab-pane">


                                  <div class="pull-left" > 
                                         <asp:DropDownList ID="ddlFilterDeductions" CssClass="form-control"  AutoPostBack="True"  runat="server">
                                             
                                         </asp:DropDownList> 
                                           </div>
                                    <div class="col-lg-12" > 
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                            <ContentTemplate>

                                      <br />
                                     
                                    <div class="col-lg-10" > 
                                  
                                          <asp:GridView ID="GvFilterDeductions" AutoGenerateColumns="false" OnRowDataBound="GvFilterDeductions_RowDataBound"   DataKeyNames="Guid"    CssClass="table table-bordered" width="100%"  runat="server">
                                                  <Columns>
                                                        <asp:TemplateField ItemStyle-Width="50">
                                                                  <ItemTemplate>
                                                                   <%#Container.DataItemIndex +1 %>.
                                                                 </ItemTemplate>
                                                        </asp:TemplateField>
                                                            <asp:BoundField DataField="Payee" ItemStyle-Font-Size="Medium"  HeaderText="Payee" />
                                                            <asp:BoundField DataField="TaxType"  HeaderText="Deduction" DataFormatString="{0:N}" />
                                                            <asp:BoundField DataField="Amount" HeaderText="Amount" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" /> 
                                                     </Columns>
                                                  <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                                          </asp:GridView>
                                         Total Deductions: <br />
                                        <asp:Label ID="lblTotalDeduction" Font-Size="Larger" Font-Bold="true"     runat="server" Text=""></asp:Label>
                                          </div>

                                    






                                                
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                

                                             </div>
                                             
                                       </div>


                              </div> 


                    </div>         


                               </div>
                          </div>
                       </div>
                   </div>
              
          
          

                                                <%-- Modals --%>


    <asp:ModalPopupExtender ID="mpextPayees" PopupControlID="Panel4" BackgroundCssClass="modalBackground" CancelControlID="Button3" TargetControlID="btnSearchPayee" runat="server" />
         <asp:Panel ID="Panel4" CssClass="modalPopupz" Style="display: none" Width="90%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-file"></i>  List of Payee / Obligation </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="Button3" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />  
                    
                     <div class="col-lg-12">
                                  <div class="pull-right" >
                             <asp:LinkButton ID="btnGetPayees" CssClass="btn btn-primary btn-flat" CausesValidation ="false"   runat="server"><i class="fa fa-plus" ></i> Select Payees</asp:LinkButton>
                         </div>
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Search a Payee / Obligation
                      </div> 
                              
                         <table>
                             <tr>
                                 <td>  <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton></td>
                                 <td colspan="20"> <asp:TextBox ID="txtSearchPayee" Width="99%" CssClass="form-control" placeholder="Search Payee"  runat="server"></asp:TextBox></td>
                                    </tr>
                         </table>
                            <hr />
                          <div class="col-lg-12" > 
                      
                        <div style="overflow: auto; overflow-x: hidden; height: 450px">
                         
                            <asp:GridView ID="GVObligtionPayee" CssClass="table table-bordered" DataKeyNames="Guid" OnRowDataBound="GVObligtionPayee_RowDataBound"  Width="100%" AutoGenerateColumns="false" PageSize="100" AllowPaging="true"     runat="server">
                               <Columns>
                                   <asp:TemplateField>
                                   <%-- <HeaderTemplate>
                                      <asp:CheckBox ID="chkAll" AutoPostBack="true"   runat="server" />
                                    </HeaderTemplate>--%>
                                    <ItemTemplate>
                                      <asp:CheckBox ID="chk"   runat="server" />
                                    </ItemTemplate>
                                   </asp:TemplateField>
                                  <asp:TemplateField HeaderText="Obligation No.">
                                     <ItemTemplate>
                                         <asp:LinkButton ID="btnObligationCN" CommandName="Select" runat="server"><%#Eval("ObligationCN")%></asp:LinkButton>
                                     </ItemTemplate>
                                 </asp:TemplateField>
                                   <asp:BoundField DataField="Payee"  HeaderText="Payee" /> 
                                   <asp:BoundField DataField="TotalAmount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"  HeaderText="Obligated Amount" />
                                   <asp:BoundField DataField="DisbursedAmount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"  HeaderText="Remaining" />
                                  <asp:BoundField DataField="guid" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"    />
                                    <asp:BoundField DataField="ObligationCN" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"    />
                                     <asp:BoundField DataField="Type"  ItemStyle-HorizontalAlign="Center"  HeaderText="Type" />
                                   <%--<asp:BoundField DataField="ReleasePayee" ItemStyle-Width="50"  HeaderText="Available"   />--%>

                               </Columns>
                                <EmptyDataTemplate>
                                   <h4>  <i class="fa fa-user"></i> No Payees Found </h4>
                                </EmptyDataTemplate>
                                <HeaderStyle BackColor="#2980b9"  ForeColor="White" />
                            </asp:GridView>
                                         
                          </div>

                          </div>
                                    

                    </div>
                           

                        

                </asp:Panel> 


                  <asp:ModalPopupExtender ID="mpextViewTaxes" PopupControlID="Panel3" BackgroundCssClass="modalBackground" CancelControlID="Button2" TargetControlID="lblpanel" runat="server" />
                <asp:Panel ID="Panel3" CssClass="modalPopupz" Style="display: none" Width="50%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-user" ></i> Payee Info  </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />  
                    
                     <div class="col-lg-12">
                               
                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Check Payee and Decuction Info.
                     </div>
                          <asp:Label ID="lblpayeeguid" CssClass="hidden"  runat="server" Text="Label"></asp:Label>
                          <asp:Label ID="lblpayeeNetAmount" CssClass="hidden" runat="server" Text="Label"></asp:Label>


                     
                            <asp:TextBox ID="txtNetAmount" CssClass="form-control"   Visible="false"      runat="server"></asp:TextBox>
                         
                        
                        <div style="overflow: auto; overflow-x: hidden; height: 450px">
                          
                            <h4>Deductions</h4>
                            <table>
                                <tr>
                                    <td>  <asp:DropDownList ID="ddlDeductions2" CssClass="form-control"  runat="server">
                                         
                                     </asp:DropDownList>   </td>
                                    <td>  <asp:DropDownList ID="ddlPercentage2" CssClass="form-control"  runat="server">
                                         
                                     </asp:DropDownList>   </td>
                                    <td>  <asp:TextBox ID="txtAmount2" CssClass="form-control"    placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);"  runat="server"></asp:TextBox></td>
                                    <td>  <asp:LinkButton ID="btnAddTax" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-plus"></i> Add</asp:LinkButton></td> 
                                </tr>
                            </table>
                             <div style="overflow: auto; overflow-x: hidden; height: 250px">
                            <asp:GridView ID="GvTaxes" CssClass="table table-bordered table-hover" AutoGenerateColumns="false" OnRowDataBound="GvTaxes_RowDataBound" OnRowCommand="GvTaxes_RowCommand"   Width="100%"  runat="server">
                                <Columns>
                                    <asp:BoundField DataField="TaxType" HeaderText="Deductions" />
                                    <asp:BoundField DataField="Amount" ItemStyle-HorizontalAlign="Right"   DataFormatString="{0:N}" HeaderText="Amount" /> 
                                    <asp:TemplateField HeaderText="Delete" ItemStyle-Width="50px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnDelete" CssClass="btn btn-xs btn-danger" CommandArgument='<%#Eval("id")%>' CommandName="Remove" data-toggle="tooltip" title="Remove"  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    <h4><i class="fa fa-close" ></i> No Deductions</h4>
                                </EmptyDataTemplate>
                                <HeaderStyle BackColor="#2980b9" ForeColor="White" />
                            </asp:GridView>
                                 </div> 
                            <br />
                            <div class="pull-left" >
                       <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Visible="false"  Width="150" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton> 

                            </div>
                            <div class="pull-right" >
                                Total Deduction <asp:Label ID="lblDeduct" runat="server" Font-Bold="true" Font-Size="Large"   Text=""></asp:Label>
                       
                            </div>
                           
                        </div>
                            
                         <p>
                         </p>
                       </div>
                            

                </asp:Panel>
                <asp:Label ID="lblpanel" runat="server" Text=""></asp:Label>   



     <asp:ModalPopupExtender ID="mpextObligation" PopupControlID="Panel1" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" TargetControlID="lblObligationCNN" runat="server" />
                <asp:Panel ID="Panel1" CssClass="modalPopupz" Style="display: none" Width="70%" runat="server">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;">&nbsp;<i class="fa fa-file"></i>  View Obligation </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="btnCancel1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <br />  
                    
                     <div class="col-lg-12">
                               
                         <asp:Label ID="lblguid" CssClass="hidden" runat="server" Text="Label"></asp:Label>

                     <div class="breadcrumb">
                         <i class="fa fa-question-circle"></i> Display Obligation Profile.
                                    </div>

                        <div style="overflow: auto; overflow-x: hidden; height: 480px">
                         
                               
                                        <table width="100%" border="1">
                                            <tr >
                                                <td style="text-align: left;  padding:3px "><span>Obligation Date </span> </td> 
                                                <td style="text-align: center; padding:3px  "><asp:Label ID="lblObligationDate" runat="server" ></asp:Label></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: left; padding:3px  ">Obligation CN </td>
                                                <td style="text-align: center; padding:3px  ">   <asp:Label ID="lblControlNumber" runat="server" ></asp:Label></td>
                                            </tr>
                                           <%-- <tr>
                                                  <td style="text-align: left;  padding:3px ">Source of Funds    </td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblFundSource"    runat="server"  > </asp:Label></td>
                                            </tr>--%>
                                             <tr>
                                                 <td style="text-align: left;  padding:3px ">Charge FY    </td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblForYear"    runat="server"  > </asp:Label></td>
                                            </tr>
                                           
                                            <tr>
                                                <td style="text-align: left;  padding:3px ">Payee </td>
                                                <td style="text-align: center; padding:3px  "> <asp:Label ID="lblPayee" Font-Bold="true" runat="server" ></asp:Label></td>
                                             
                                            </tr> 
                                               <tr>
                                                 <td style="text-align: left;  padding:3px ">Responsibility Center</td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblResponsibilityCenter"    runat="server"  > </asp:Label></td>
                                            </tr>
                                            
                                               <tr>
                                                 <td style="text-align: left;  padding:3px ">Address</td>
                                                 <td style="text-align: center; padding:3px  "> <asp:Label ID="lblAddress"    runat="server"  > </asp:Label></td>
                                            </tr>
                                             <tr>
                                                <td  style="text-align: left;   padding:3px">Expense Type  </td>
                                                 <td style="text-align: center; padding:3px  "><asp:Label ID="lblExpenseClass" runat="server"   ></asp:Label></td>
                                            </tr>   
                                                    <tr>

                                                    <td colspan="10" style="padding:3px">      
                                                        <br />                                              
                                                        <b> List of Expenses</b>
                                                          <asp:GridView ID="GVObligations" DataKeyNames="id" Width="100%" CssClass="table-bordered table"   AutoGenerateColumns="false" runat="server">
                                                            <Columns>
                                                                 <asp:BoundField DataField="Payee" HeaderText="Payee" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="FundSource" HeaderText="FundSource" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="RCenter" HeaderText="Responsibility Center" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="Appropriationz" HeaderText="Appropriation" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="ExpenseType" HeaderText="ExpenseType" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" HtmlEncode="false" />  
                                                              </Columns>
                                                                <HeaderStyle BackColor="#66a3ff" HorizontalAlign="Center" ForeColor="White" />
                                                              <EmptyDataTemplate>
                                                                   <i class="fa fa-close" ></i> No Record 
                                                              </EmptyDataTemplate>
                                                    </asp:GridView>
                                                       <b> Source Documents</b>
                                                          <asp:GridView ID="GVPR" DataKeyNames="id" Width="100%" CssClass="table-bordered table-hover table" AutoGenerateColumns="false" runat="server">
                                                            <Columns>
                                                                <asp:BoundField DataField="SourceDocuments" HeaderText="Documents" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="DocumentDate" HeaderText="Date" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="DocumentControlNo" HeaderText="Control" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="abcAmount" HeaderText="ABC Amount" DataFormatString="{0:N}" HtmlEncode="false" />  
                                                              </Columns>
                                                        <HeaderStyle BackColor="#66a3ff" HorizontalAlign="Center" ForeColor="White" />
                                                               <EmptyDataTemplate>
                                                                   <i class="fa fa-close" ></i> No Record 
                                                              </EmptyDataTemplate>
                                                    </asp:GridView>
                                                    </td>
                                                </tr>
                                            <tr>
                                                <td style=" padding:3px">&nbsp;&nbsp;Total Amount: 
                                                    <asp:Label ID="lblTotalAmount" Font-Size="Large" runat="server" ForeColor="Green" Text=""></asp:Label>

                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="10" style=" padding:3px">Particulars 
                                                   
                                            
                                                 <p>
                                                          <asp:Label ID="lblParticular"   runat="server"> </asp:Label>
                                                            </p>
                                                </td>
                                            </tr> 
                                            <tr class="hidden">
                                                <td style=" padding:3px"> &nbsp;</td>
                                                <td style="text-align: center; padding:3px  ">
                                                    <asp:Label ID="lblDocumentType"   runat="server"> </asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                            <hr />
                            <div>
                                <table >
                                    <tr>
                                        <td> <asp:Label ID="lbluser" runat="server" Text="Label"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td> <asp:Label ID="lbldatecreated" runat="server" Text="Label"></asp:Label></td>
                                    </tr>
                                </table>
                            </div>


                                    </div>
                                    

                           </div>
                           

                        

                </asp:Panel>

              <asp:Label ID="lblObligationCNN" runat="server" Text=""></asp:Label>

          </section>


                
            </ContentTemplate>
        </asp:UpdatePanel>

         </section>

     <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <script src="../plugins/moneyMask.js"></script>

    <script src="../Scripts/Float.js"></script>
    <script type="text/javascript">
        $(function () {
            $(".Validators").Float();
        });
    </script>
    <script type="text/javascript">
        function pageLoad() {
            maintainSelectedTab();
        }
        function maintainSelectedTab() {
            var selectedTab = $("#<%=TabName.ClientID%>");
            var tabId = selectedTab.val() != "" ? selectedTab.val() : "First";
            $('#dvTab a[href="#' + tabId + '"]').tab('show');
            $("#dvTab a").click(function () {
                selectedTab.val($(this).attr("href").substring(1));
            });
        }
                    </script>
    <%--<script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=PanelPrint.ClientID%>");
            var printWindow = window.open('', '', 'height=900,width=1000');
            printWindow.document.write('<html><head><title>Disbursement</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
        }
    </script>--%>
      
</asp:Content>

