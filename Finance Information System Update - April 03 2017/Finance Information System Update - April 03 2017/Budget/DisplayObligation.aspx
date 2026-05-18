<%@ Page Title="Display Obligation" Language="VB" MasterPageFile="~/Budget/Site.master"  MaintainScrollPositionOnPostback="false"   AutoEventWireup="false"  EnableEventValidation="false"     CodeFile="DisplayObligation.aspx.vb" Inherits="Budget_DisplayObligation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="../plugins/ckeditor/ckeditor.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <section class="content">
        <section class="content-header">
            <h1><i class="fa fa-edit"></i>Obligation - View & Editing  </h1>

            <ol class="breadcrumb">
                <li><a href="Obligations.aspx"><i class="fa fa-clone"></i>Obligations</a></li>
                <li class="active">Obligation - View & Editing</li>
            </ol>
        </section>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate> 

        <asp:Literal ID="lt1" runat="server"></asp:Literal>
        <section class="content">

            <div class="row">
                <div class="col-md-12">

                    <div class="box">
                        <div class="box-header with-border">

                            <div class="breadcrumb">
                                <div class="pull-right"><a href="AddUacs.aspx" target="_blank"><i class="fa fa-info"></i>Click to View UACS code</a> </div>
                                <i class="fa fa-question-circle"></i> Review the Obligation you are allowed to edit the obligation
                            </div>
                            <asp:Label ID="lblpanel2" runat="server" Text=""></asp:Label>


                            <div class="col-lg-12">

                                <div>

                                     <div class="pull-right">
                                        <asp:Label ID="lblExpenseClass" Font-Size="Large" CssClass="hidden"   runat="server" Text="Label"></asp:Label>
                                    </div>
                                    <div class="Aimy">
                                        <table cellspacing="0" width="100%" class="activity">
                                            <tr>
                                                 <td  style="  padding: 5px;">Control Number<br />
                                                    <asp:TextBox ID="txtControlNumber" runat="server" CssClass="form-control" placeholder="Control number here" Style=" " Width="99%"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators" Display="Dynamic" ControlToValidate="txtControlNumber" runat="server" ForeColor="Red" ErrorMessage="Control number *."></asp:RequiredFieldValidator>
                                                </td>
                                                     <td   style="  padding: 5px;">Charge FY
                                                         <asp:DropDownList ID="ddlAllocationYear" runat="server"  Width="99%"  CssClass="form-control"> 
                                                         </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" CssClass="Validators"  Display="Dynamic" ControlToValidate="ddlAllocationYear" runat="server" ForeColor="Red" ErrorMessage="Select Allocation Year*."></asp:RequiredFieldValidator>
                                                        </td>
                                                <td  style="  padding: 5px;" colspan="2"><span>Obligation Date </span>&nbsp;
               
                                                    <asp:TextBox ID="txtObligationDate" runat="server" placeholder="Click to open calendar" CssClass="form-control" Style=" " Width="99%"></asp:TextBox>
                                                    <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtObligationDate" runat="server" TargetControlID="txtObligationDate" Format="MMM dd, yyyy">
                                                    </asp:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="Validators" Display="Dynamic" ControlToValidate="txtObligationDate" ForeColor="Red" runat="server" ErrorMessage="Specify the date."></asp:RequiredFieldValidator>
                                                </td>
                                                
                                              
                                            </tr>
                                            <tr>
                                                <td colspan="2" style="  padding: 5px;">Payee<asp:TextBox ID="txtPayee" runat="server" CssClass="form-control" placeholder="Example: John Doe, Jane Doe" Style=" "></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="Validators" Display="Dynamic"   ControlToValidate="txtPayee" runat="server" ForeColor="Red" ErrorMessage="Name of Payee is required."></asp:RequiredFieldValidator>
                                                    </td>
                                                <td style="  padding: 5px;" colspan="2">Expense Class
                                                    <br />
                                                    <asp:DropDownList ID="ddlExpenseType"   AutoPostBack="true" CssClass="form-control" runat="server" Height="31px">
                                                        <asp:ListItem> </asp:ListItem>
                                                        <asp:ListItem Value="MOOE">MOOE - Maintenance Other Operating Expenses</asp:ListItem>
                                                        <asp:ListItem Value="CO">CO - Capital Outlay</asp:ListItem>
                                                        <asp:ListItem Value="PS">PS - Personnel Service</asp:ListItem>
                                                        <asp:ListItem Value="NCE">NCE - Non Cash Expense</asp:ListItem>
                                                        <asp:ListItem Value="DC">DC - Direct Cost</asp:ListItem>
                                                        <asp:ListItem Value="FE">FE - Financial Expense</asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlExpenseType" ForeColor="Red" runat="server" ErrorMessage="**Expense Class."></asp:RequiredFieldValidator>
                                                    <asp:Label ID="lblget" ForeColor="Green" CssClass="hide" runat="server" Text="Label"></asp:Label>
                                                </td>
                                               
                                            </tr> 
                                             <tr>
                                                        <td style=" padding: 5px;" colspan="3">
                                                            Address<br />
                                                             <asp:TextBox ID="txtAddress" runat="server"   CssClass="form-control"    placeholder="Address" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic" ControlToValidate="txtAddress" ValidationGroup="obligation" runat="server" ForeColor="Red" ErrorMessage="Address Required*"></asp:RequiredFieldValidator>

                                                        </td>
                                                           <td style=" padding: 5px;" colspan="2">
                                                                 Office<br />
                                                                 <asp:TextBox ID="txtOffice" runat="server"   CssClass="form-control"    placeholder="Office" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" CssClass="Validators" Display="Dynamic" ControlToValidate="txtOffice" ValidationGroup="obligation" runat="server" ForeColor="Red" ErrorMessage="Office Required*"></asp:RequiredFieldValidator>

                                                               </td> 
                                                    </tr>

                                            <tr>
                                                <td colspan="4">
                                                    <hr />
                                                    <asp:LinkButton ID="btnOpenObligationPanel" CssClass="btn btn-primary btn-flat" CausesValidation="false"   runat="server"><i class="fa fa-plus" ></i> Add More Expense</asp:LinkButton>
                                                </td>
                                            </tr> 



                                            <%-- Add Expenses --%>
                                            <asp:Panel ID="AddObligationPanel" Width="100%" runat="server">
                                                <tr>
                                                   <td colspan="3">
                                                            Responsibility Center
                                                            <asp:DropDownList ID="ddlOfficeInCharge" CssClass="form-control"   AutoPostBack="true"   runat="server"></asp:DropDownList>   
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" CssClass="Validators" ValidationGroup="obligation" Display="Dynamic" ControlToValidate="ddlOfficeInCharge" ForeColor="Red" runat="server" ErrorMessage="**Responsibility Center."></asp:RequiredFieldValidator>
                                                        </td>
                                                    <td colspan="7" style="  padding: 5px;">Source of Funds
                                                         <asp:DropDownList ID="ddlFundSource" runat="server" CssClass="form-control">
                                                         </asp:DropDownList>
<%--                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlFundSource" runat="server" ForeColor="Red" ErrorMessage="Select a fund*."></asp:RequiredFieldValidator>--%>
                                                </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="3" style="  padding: 5px;">Expenditure &nbsp;<asp:DropDownList ID="ddlExpenditure" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                    <td colspan="7" style="  padding: 5px;"><strong><asp:Label ID="lblet" runat="server" Text=""></asp:Label></strong> Expense Type<asp:DropDownList ID="ddlAmountType" runat="server" CssClass="form-control"></asp:DropDownList></td>
                                                </tr>
                                                 
                                            <tr>
                                              <%--  <td colspan="3" style="  padding: 5px;">Guest Office (for Travels, Seminars etc..) optional 
                                                                 <asp:DropDownList ID="ddlResponsibilityCenter" runat="server" class="form-control">
                                                                     <asp:ListItem></asp:ListItem>
                                                                 </asp:DropDownList>
 
                                                </td>--%>
                                                <td colspan="3">Amount
                                                            <br />
                                                    <asp:TextBox ID="txtAmount" runat="server" onkeypress="return num(event);" ondrop="return false;" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" Style=" " Width="99%"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" CssClass="Validators" Display="Dynamic" ControlToValidate="txtAmount" ValidationGroup="obligation" runat="server" ForeColor="Red" ErrorMessage="Amount Required*"></asp:RequiredFieldValidator>

                                                </td>

                                                <td colspan="4">
                                                    <br />
                                                    <asp:Button ID="btnAddObligation" CssClass="btn btn-primary btn-flat"  ValidationGroup="obligation" runat="server" Text="+ Add Expense" />
                                              
                                                    <asp:LinkButton ID="btnCancelAddObligation" CssClass="btn btn-primary btn-flat" CausesValidation="false"    runat="server"><i class="fa fa-close" ></i> Cancel</asp:LinkButton>
                                                </td>
                                                <td>
                                                    <br />
                                                </td>

                                            </tr>

                                            </asp:Panel>
                                                    <tr>
                                            
                                            <%-- / Add Expenses --%>
                                                    <td colspan="4">                                                    
                                                        <hr />
                                                          <asp:GridView ID="GVObligations" DataKeyNames="id" Width="99%" CssClass="table-bordered table-hover table" OnRowDataBound="GVObligation_RowDataBound"  OnRowCommand="GVObligations_RowCommand" AutoGenerateColumns="false" runat="server">
                                                            <Columns>
                                                                 <asp:BoundField DataField="RCenter" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Responsibility Center" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="FundSource" HeaderText="FundSource" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="RCenter" HeaderText="Responsibility Center" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="Appropriationz" HeaderText="Appropriation" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="ExpenseType" HeaderText="ExpenseType" HtmlEncode="false" />
                                                                 <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N}" HtmlEncode="false" /> 
                                                              
                                                                  <asp:TemplateField HeaderText="Delete">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="btnDelete" CommandName="Remove" CausesValidation="false" data-toggle="tooltip" title="Delete" CssClass="btn   btn-danger btn-xs" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')"   CommandArgument='<%#Eval("id")%>' runat="server">X</asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                              </Columns>
                                                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                                    </asp:GridView>


                                                    </td>
                                                </tr>
                                            <tr>
                                                <td colspan="4">&nbsp;&nbsp;Total Amount: 
                                                    <asp:Label ID="lblTotalAmount" Font-Size="Large" CssClass="hidden"  runat="server" ForeColor="Green" Text=""></asp:Label>
                                                        <asp:Label ID="lblTotalAmount1" Font-Size="Larger"  runat="server" ForeColor="Green" Text=""></asp:Label>
                                                   <br />     <br />   
                                                     <div class="breadcrumb" >
                                                          <i class="fa fa-question-circle"></i> Don't forget to Click Update for the Amount.
                                                    </div>
                                                    <hr />
                                                    <h4>Particulars / Other Infos</h4>
                                                </td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" style="  padding: 5px;"> 
                                                        <CKEditor:CKEditorControl ID="txtParticular" BasePath="/ckeditor/" runat="server" Width="100%" Height="90" Toolbar="Basic" ToolbarBasic="|Bold|Italic|Underline|Strike|-|NumberedList|BulletedList|Outdent|Indent|-|JustifyLeft|JustifyCenter|JustifyRight|JustifyBlock||Link|Unlink|-|TextColor|-|Undo|Redo|Cut|Copy|Paste|PasteText|PasteFromWord|/|Find|Replace|SelectAll|-|Image|Table|HorizontalRule|SpecialChar|-|Format|"></CKEditor:CKEditorControl>

                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" CssClass="Validators" Display="Dynamic" ControlToValidate="txtParticular" runat="server" ForeColor="Red" ErrorMessage="Particulars is required."></asp:RequiredFieldValidator>

                                                </td>
                                            </tr>
                                        </table>
                                         

                                         <hr />
                                                 
                                        <h4> Source Documents</h4>
                                                      
                                                    <table width="100%">
                                                        <tr style=" ">
                                                             <td >Source Document
                                                    <asp:DropDownList ID="ddlDocumentType"   CssClass="form-control" runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem>Expense</asp:ListItem>
                                                        <asp:ListItem>Contract</asp:ListItem>
                                                        <asp:ListItem>Memorandum of Agreement</asp:ListItem>
                                                        <asp:ListItem>Voucher</asp:ListItem>
                                                        <asp:ListItem>Payroll</asp:ListItem>
                                                        <asp:ListItem>Purchase Request</asp:ListItem>
                                                        <asp:ListItem>Others</asp:ListItem>
                                                    </asp:DropDownList>
                                                            </td>
                                                            <td style="  padding: 5px;">  Date&nbsp;&nbsp;&nbsp;  <br />
                                                                <asp:TextBox ID="txtDocumentDate" runat="server" CssClass="form-control" Style=" " Width="99%"  ></asp:TextBox>
                                                             <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="txtDocumentDate" runat="server" TargetControlID="txtDocumentDate" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                                                            </td>
                                                            <td style="  padding: 5px;"><span>  Control Number&nbsp;&nbsp;&nbsp </span>&nbsp;<asp:TextBox ID="txtPRControlNumber" runat="server" CssClass="form-control" placeholder="Control Number" Style=" " Width="99%"></asp:TextBox>
                                                            </td>
                                                            <td style="  padding: 5px;">ABCAmount&nbsp;&nbsp;&nbsp; 
                                                                <br />
                                                                <asp:TextBox ID="txtabcAmount" runat="server" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" Style=" " Width="99%"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <br />
                                                                <asp:Button ID="btnSavePR"  CssClass="btn btn-primary btn-flat" CausesValidation="false"   runat="server" Text="+ Add Document" />
                                                             </td>
                                                            <td> <br />
                                                                <asp:LinkButton ID="btnSearchPR" CssClass="btn btn-primary btn-flat" CausesValidation="false" data-toggle="tooltip" title="Search for PR" Visible="false"  runat="server"><i class="fa fa-search" ></i> Search PR</asp:LinkButton>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <asp:GridView ID="GVDocuments" AutoGenerateColumns="false" OnRowCommand="GVPurchaseRequest_RowCommand"  CssClass="table table-bordered" Width="100%"   runat="server">
                                                        <Columns>
                                                            <asp:BoundField DataField="SourceDocuments" HeaderText="Source Documents" />
                                                            <asp:BoundField DataField="DocumentDate" HeaderText="Date" />
                                                            <asp:BoundField DataField="DocumentControlNo" HeaderText="Control No" />
                                                            <asp:BoundField DataField="abcAmount" DataFormatString="{0:N}" HeaderText="ABC Amount" />
                                                             <asp:TemplateField HeaderText="Delete">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="btnDelete" CommandName="Remove" CausesValidation="false" data-toggle="tooltip" title="Delete" CssClass="btn btn-danger btn-xs" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')"   CommandArgument='<%#Eval("id")%>' runat="server">X</asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                        </Columns>
                                                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" /> 
                                                        <EmptyDataTemplate>
                                                            <h4><i class="fa fa-close" ></i> No Source Documents</h4>
                                                        </EmptyDataTemplate>
                                                    </asp:GridView>

                                                     
                                                    <%-- PR Modal --%>

             <asp:ModalPopupExtender ID="mpStat" TargetControlID="btnSearchPR" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" PopupControlID="Panel6" runat="server" />
            <asp:Panel ID="Panel6" Visible="true" Width="70%" Style="display: none;" CssClass="modalPopupz" runat="server">
                <div style="padding: 0px;">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align:left;  font-size: 16pt;"><i class="fa fa-file"></i> Purchase Request
                                </td>
                                <td style="text-align: right; width: 2.3%;">
                                    <asp:Button ID="btnCancel1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <br />
                <div class="col-lg-12" > 
                    <div class="breadcrumb" >
                          <i class="fa fa-question-circle"></i>  Search for PR that has a number only. PRs with a PR number will only appear.
                    </div> 
                                    <asp:Label ID="lblPRcenter" runat="server" Text=""></asp:Label>
                                     <div style="overflow:scroll; overflow-x:hidden; height:400px ">

                   
                                    <asp:GridView ID="GVgetPRs" CssClass="table table-bordered" Width="100%" DataKeyNames="guid"  AutoGenerateColumns="false"   runat="server">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Get">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnCheck" CssClass="btn btn-success btn-xs" CommandName="Select" CausesValidation="false"   runat="server"><i class="fa fa-hand-o-right" ></i></asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="PRNo" HeaderText="Control Number" HtmlEncode="false"  />
                                            <asp:BoundField DataField="Total" DataFormatString="{0:N}" HeaderText="abc Amount" HtmlEncode="false"  />
                                            <asp:BoundField DataField="CreatedDate" HeaderText="PRDate" DataFormatString="{0:MMM dd, yyyy }" HtmlEncode="false"  />

                                        </Columns>
                                        <EmptyDataTemplate>
                                            <h4><i class="fa fa-close" ></i> No records found please select a Responsibility Center</h4>
                                        </EmptyDataTemplate>
                                        <HeaderStyle BackColor="#2980b9" ForeColor="White" /> 
                                    </asp:GridView>
                                          </div>
                                            </div>

                                        </asp:Panel>

                                              

                                    </div>



                                    <div id="home" class="tab-pane fade in active">

                                        <br />
                                        <div>
                                        </div>

                                    </div>





                                    <hr />
                                    <div style="padding: 10px; text-align: center;">
                                        <asp:Button ID="btnEdit" runat="server" OnClientClick="return confirm('This action will permanently update the selected item. Do you want to continue?');" Width="150px" CausesValidation="false" class="btn btn-flat btn-warning " Text="Update" />
                                        <asp:LinkButton ID="btnRemove" runat="server" OnClientClick="return confirm('This action will permanently remove the selected item. Do you want to continue?');" Width="150px" CausesValidation="false" CssClass="btn btn-flat btn-danger" ForeColor="White">Remove</asp:LinkButton>
                                    </div>
                                </div>

                            </div>



                        </div>



                    </div>
                </div>
            </div>
        </section>


         </ContentTemplate>
       </asp:UpdatePanel>

    </section>

    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

    <%--/ Hidden Values --%>
    <script src="../plugins/moneyMask.js"></script>


</asp:Content>

