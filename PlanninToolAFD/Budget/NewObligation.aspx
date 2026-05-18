<%@ Page Title="New Obligation" Language="VB"    MasterPageFile="~/Budget/Site.master" AutoEventWireup="false" EnableEventValidation="false"    CodeFile="NewObligation.aspx.vb" Inherits="Budget_NewObligation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
       <link href="../Styles/Pop.css" rel="stylesheet" />
    <script src="../plugins/ckeditor/ckeditor.js"></script>
     

 </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <%-- Contents--%>
    <section class="content">
        <section class="content-header">
            <h1> New obligation  </h1>

            <ol class="breadcrumb">
                <li><a href="Obligations.aspx"><i class="fa fa-clone"></i>Obligations</a></li>
                <li class="active">New obligation</li>
            </ol>
        </section>

        <%-- Body  --%>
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

        <asp:Literal ID="lt1" runat="server"></asp:Literal>
        <section class="content">

            <div class="row">
                <div class="col-lg-12">
                    <div class="box">
                        <div class="box-header with-border">
                            <div class="breadcrumb">
                                <div class="pull-right"><a href="AddUacs.aspx" target="_blank"><i class="fa fa-info"></i> Click to View UACS code</a> </div>
                                <i class="fa fa-question-circle"></i> Add New Obligation page, when you're about to add obligations with multiple accounts proceed to next tab.
                            </div>
                           
                            <div class="tab-content">

                                <%-- Obligation --%>

                                <div id="First" class="tab-pane fade in active">
                                     
                                    <asp:Label ID="Label2" runat="server" CssClass="hide" Text=""></asp:Label>
                                    <asp:HiddenField ID="ET" runat="server" />
                                    <%-- New Guid --%>
                                    <asp:Label ID="lblShowFinancial" CssClass="hide" runat="server" Text=""></asp:Label>
                             

                                            <div class="col-lg-12">
                                                 
                                            </div> 
                                            <div class="Aimy">
                                                <table cellspacing="0" width="100%" class="activity">
                                                    <tr >
                                                         <td colspan="5" style="padding: 5px;">Control Number<br />
                                                            <asp:TextBox ID="txtControlNumber" runat="server" CssClass="form-control" placeholder="Control number here" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators" Display="Dynamic" ControlToValidate="txtControlNumber" runat="server" ForeColor="Red" ErrorMessage="Control number *."></asp:RequiredFieldValidator>
                                                        </td>  
                                                       
                                                        <td colspan="3" style=" padding: 5px;">Charge  FY
                                                         <asp:DropDownList ID="ddlAllocationYear" Width="99%"   runat="server" CssClass="form-control">
                                                             
                                                         </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" CssClass="Validators"  Display="Dynamic" ControlToValidate="ddlAllocationYear" Width="99%" runat="server" ForeColor="Red" ErrorMessage="Select Allocation Year*."></asp:RequiredFieldValidator>
                                                        </td>
                                                         <td colspan="2" style=" padding: 5px;"><span>Obligation Date </span>&nbsp;
               
                                                             <asp:TextBox ID="txtObligationDate" runat="server"   AutoComplete="off" CssClass="form-control" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtObligationDate" runat="server" TargetControlID="txtObligationDate" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="Validators" Display="Dynamic" ControlToValidate="txtObligationDate" ForeColor="Red" runat="server" ErrorMessage="Specify the date."></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                      
                                                    <tr>
                                                        <td colspan="7" style="  padding: 5px;">Payee<asp:TextBox ID="txtPayee" runat="server" CssClass="form-control" placeholder="Example: John Doe" Style=" "  ></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="Validators" Display="Dynamic" ControlToValidate="txtPayee"   runat="server" ForeColor="Red" ErrorMessage="Name of Payee is required."></asp:RequiredFieldValidator>
                                                         </td>
                                                        <td colspan="3" style="  padding: 5px;">
                                                             Expense Class <br />
                                                                <asp:DropDownList ID="ddlExpenseType"   AutoPostBack="true" CssClass="form-control" runat="server" Height="31px">
                                                                    <asp:ListItem> </asp:ListItem>
                                                                    <asp:ListItem Value="MOOE">MOOE - Maintenance Other Operating Expenses</asp:ListItem>
                                                                    <asp:ListItem Value="CO">CO - Capital Outlay</asp:ListItem>
                                                                    <asp:ListItem Value="PS">PS - Personnel Services</asp:ListItem>
                                                                    <asp:ListItem Value="NCE">NCE - Non Cash Expense</asp:ListItem>
                                                                    <asp:ListItem Value="DC">DC - Direct Cost</asp:ListItem>
                                                                    <asp:ListItem Value="FE">FE - Financial Expense</asp:ListItem>
                                                                </asp:DropDownList> 
                                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator6" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlExpenseType" ForeColor="Red" runat="server" ErrorMessage="**Expense Class."></asp:RequiredFieldValidator>
                                                             <asp:Label ID="lblget" ForeColor="Green" CssClass="hide" runat="server" Text="Label"></asp:Label>
                                                        </td> 
                                                       
                                                    </tr>
                                                     <tr>
                                                        <td style=" padding: 5px;" colspan="5">
                                                            Address<br />
                                                             <asp:TextBox ID="txtAddress" runat="server"   CssClass="form-control"    placeholder="Address" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic" ControlToValidate="txtAddress"   runat="server" ForeColor="Red" ErrorMessage="Address Required*"></asp:RequiredFieldValidator>

                                                        </td>
                                                           <td style=" padding: 5px;" colspan="7">
                                                                 Office<br />
                                                                 <asp:TextBox ID="txtOffice" runat="server"   CssClass="form-control"    placeholder="Office" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" CssClass="Validators" Display="Dynamic" ControlToValidate="txtOffice"   runat="server" ForeColor="Red" ErrorMessage="Office Required*"></asp:RequiredFieldValidator>

                                                               </td> 
                                                    </tr>

                                                    <%-- Add Expense --%>

                                                    <tr>
                                                        <td colspan="10">
                                                                <hr />
                                                   
                                                       <h4>Add the expenses</h4>
                                                   <div class="breadcrumb"  >
                                                        <i class="fa fa-question-circle"></i> You can add as many expense as you like. PS expenses is only allocated to Admin and Finance Division.
                                                    </div>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="6">
                                                            Responsibility Center
                                                            <asp:DropDownList ID="ddlOfficeInCharge" CssClass="form-control"   runat="server"></asp:DropDownList>   
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" CssClass="Validators" Display="Dynamic" ValidationGroup="obligation"  ControlToValidate="ddlOfficeInCharge" ForeColor="Red" runat="server" ErrorMessage="**Responsibility Center."></asp:RequiredFieldValidator>
                                                        </td>
                                                         <td  colspan="4" style="  padding: 5px;">Source of Funds
                                                         <asp:DropDownList ID="ddlFundSource" runat="server" CssClass="form-control">
                                                         </asp:DropDownList>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="Validators"  Display="Dynamic" ValidationGroup="obligation" ControlToValidate="ddlFundSource" runat="server" ForeColor="Red" ErrorMessage="Select a fund*."></asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr> 
                                                        <tr>
                                                         <td colspan="6" style="  padding: 5px;">Expenditure &nbsp;<asp:DropDownList ID="ddlExpenditure" runat="server" CssClass="form-control"></asp:DropDownList>
                                                                                                                </td>
                                                          <td colspan="4" style="  padding: 5px;">
                                                            <strong>
                                                                <asp:Label ID="lblet" runat="server" Text=""></asp:Label></strong> Expense Type<asp:DropDownList ID="ddlAmountType" CssClass="form-control"  runat="server"    >  </asp:DropDownList>
                                                        </td>
                                                    </tr>

                                                    <tr> 
                                                     <%--   <td style="  padding: 5px;">Guest Office (for Travels, Seminars etc..) optional 
                                                                 <asp:DropDownList ID="ddlResponsibilityCenter" runat="server" class="form-control">
                                                                     <asp:ListItem></asp:ListItem>
                                                                 </asp:DropDownList>
                                                          
                                                        </td>--%>
                                                        <td>
                                                            Amount
                                                            <br />
                                                            <asp:TextBox ID="txtAmount" runat="server" onkeypress="return num(event);" ondrop="return false;" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" Style=" " Width="99%"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" CssClass="Validators" Display="Dynamic" ControlToValidate="txtAmount" ValidationGroup="obligation" runat="server" ForeColor="Red" ErrorMessage="Amount Required*"></asp:RequiredFieldValidator>

                                                        </td>
                                                        
                                                          <td>
                                                              <br />

                                                              <asp:Button ID="btnAddObligation" CssClass="btn btn-primary btn-flat" ValidationGroup="obligation" Text="+ Add Expense"  runat="server"   />

                                                             </td>
                                                            
                                                    </tr>
                                                    
                                                    
                                                    <tr>
                                                        <td colspan="10">
                                                            <br />
                                                            <asp:GridView ID="GVObligations" OnRowDeleting="GVObligations_RowDeleting" OnRowDataBound="GVObligation_RowDataBound"   Width="100%" AutoGenerateColumns="false" CssClass="table table-bordered"  runat="server">
                                                                 <Columns>
                                                                        <asp:BoundField DataField="Payee1" HeaderText="Payee" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden"  ItemStyle-Width="100" />
                                                                        <asp:BoundField DataField="FundSource1" HeaderText="FundSource" ItemStyle-Width="10" />
                                                                        <asp:BoundField DataField="Expenditure1" HeaderText="Expenditure" ItemStyle-Width="150" />
                                                                        <asp:BoundField DataField="AmountType1" HeaderText="Object Code" ItemStyle-Width="150" />
                                                                        <asp:BoundField DataField="Expenditure" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  HeaderText="Expenditure" ItemStyle-Width="450" />
                                                                        <asp:BoundField DataField="AmountType" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Object Code" ItemStyle-Width="370" />
                                                                        <asp:BoundField DataField="ResponsiblityCenter" HtmlEncode="false"  HeaderText="Responsibility Center" ItemStyle-Width="10" HeaderStyle-Width="100" />
                                                                        <asp:BoundField DataField="Amount" HeaderText="Amount" ItemStyle-Width="50" /> 
                                                                        <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" DeleteText='X' ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                                                                 </Columns>
                                                                <EmptyDataTemplate >
                                                                    <h4><i class="fa fa-close" ></i> No Obligations</h4>
                                                                </EmptyDataTemplate>
                                                                 <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                                                            </asp:GridView> 
                                                            &nbsp;&nbsp;Total Amount:  <asp:Label ID="lblTotalAmount" Font-Size="Large" CssClass="hidden" runat="server" ForeColor="Green" Text=""></asp:Label>
                                                            <asp:Label ID="lblTotalAmount1" Font-Size="Large" runat="server" ForeColor="Green" Text=""></asp:Label>
                                                            <hr />
                                                             <h4>Particulars / Other Infos</h4>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="10" style="  padding: 5px;">  
                                                            <CKEditor:CKEditorControl ID="txtParticular" BasePath="/ckeditor/" runat="server" Width="100%" Height="90" Toolbar="Basic" ToolbarBasic="|Bold|Italic|Underline|Strike|-|NumberedList|BulletedList|Outdent|Indent|-|JustifyLeft|JustifyCenter|JustifyRight|JustifyBlock||Link|Unlink|-|TextColor|-|Undo|Redo|Cut|Copy|Paste|PasteText|PasteFromWord|/|Find|Replace|SelectAll|-|Image|Table|HorizontalRule|SpecialChar|-|Format|"></CKEditor:CKEditorControl>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" CssClass="Validators" Display="Dynamic" ControlToValidate="txtParticular" runat="server" ForeColor="Red" ErrorMessage="Particulars is required."></asp:RequiredFieldValidator>

                                                        </td>
                                                    </tr>
                                                </table>
                                                    <br />    <div class="pull-right" >
                                                  <asp:LinkButton ID="btnSearchPR" CssClass="btn btn-primary btn-flat" CausesValidation="false" data-toggle="tooltip" Visible="false"  title="Search for PR" runat="server"><i class="fa fa-search" ></i> Search PR</asp:LinkButton>
    
                                                                </div>
                                                        <table width="50%">
                                                        <tr>
                                                            <td> <h4>Source Document</h4> 
                                                            

                                                            </td>
                                                           
                                                            <td colspan="5">
                                                                </td>
                                                        </tr>
                                                    </table>
                                            
                                                      <asp:HiddenField ID="prguid" runat="server" />
                                                    
                                                    <table width="100%"> 
                                                        <tr style=" ">
                                                             <td colspan="5"> Source Document 
                                                                  <asp:RequiredFieldValidator ID="valSourceDocument" CssClass="Validators" Display="Dynamic" ControlToValidate="ddlDocumentType" ValidationGroup="Document" runat="server" ForeColor="Red" ErrorMessage="*Source Document"></asp:RequiredFieldValidator><br />
                                                                 <asp:DropDownList ID="ddlDocumentType"   CssClass="form-control"  runat="server">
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
                                                             <td style="  padding: 5px;">  Date&nbsp;&nbsp;&nbsp; <asp:RequiredFieldValidator ID="ValDate" CssClass="Validators" Display="Dynamic" ControlToValidate="txtDocumentDate" ValidationGroup="Document" runat="server" ForeColor="Red" ErrorMessage="*Date"></asp:RequiredFieldValidator>
                                                                 <br />
                                                             <asp:TextBox ID="txtDocumentDate" runat="server" CssClass="form-control" Style=" " Width="99%"  ></asp:TextBox>
                                                             <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="txtDocumentDate" runat="server" TargetControlID="txtDocumentDate" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                                            </td>
                                                            <td style="  padding: 5px;"><span> Control Number&nbsp;&nbsp;&nbsp </span>&nbsp;<asp:RequiredFieldValidator ID="valControlNumber" CssClass="Validators" Display="Dynamic" ControlToValidate="txtDocumentControlNumber" ValidationGroup="Document" runat="server" ForeColor="Red" ErrorMessage="*Control Number"></asp:RequiredFieldValidator>
                                                                <asp:TextBox ID="txtDocumentControlNumber" runat="server" CssClass="form-control" placeholder="Document Control Number" Style=" " Width="99%"></asp:TextBox>
                                                            </td>
                                                            <td style="  padding: 5px;">ABCAmount&nbsp;&nbsp;&nbsp; 
                                                                <br />
                                                                <asp:TextBox ID="txtabcAmount" runat="server" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" Style=" " Width="99%"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <br />
                                                                <asp:Button ID="btnSavePR"  CssClass="btn btn-primary btn-flat" ValidationGroup="Document" Text="+ Add Document"   CausesValidation="false"  runat="server"   />

                                                             </td>
                                                            <td> <br />
                                                            </td>
                                                        </tr>
                                                    </table>




                                                    <asp:GridView ID="GVSourceDocuments" AutoGenerateColumns="false" OnRowDeleting="GVPurchaseRequest_RowDeleting" CssClass="table table-bordered" Width="100%"   runat="server">
                                                        <Columns>
                                                              <asp:BoundField DataField="SourceDocument" HeaderText="Source Document" />
                                                            <asp:BoundField DataField="DocumentDate" HeaderText="Date" />
                                                            <asp:BoundField DataField="DocumentControlNumber" HeaderText="Control Number" />
                                                            <asp:BoundField DataField="abcAmount" DataFormatString="{0:N}" HeaderText="ABC Amount" />
                                                            <asp:CommandField ShowDeleteButton="True"   ButtonType="Button" DeleteText='X' ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />

                                                        </Columns>
                                                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />

                                                        <EmptyDataTemplate>
                                                            <h4><i class="fa fa-close" ></i>  No Documents</h4>
                                                        </EmptyDataTemplate>
                                                    </asp:GridView>



                                                    <%-- PR Modal --%>

             <asp:ModalPopupExtender ID="mpStat" TargetControlID="btnSearchPR" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" PopupControlID="Panel6" runat="server" />
            <asp:Panel ID="Panel6" Visible="true" Width="70%" Style="display: none;" CssClass="modalPopupz" runat="server">
                <div style="padding: 0px;">
                    <div class="header">
                        <table class="activity" width="100%">
                            <tr>
                                <td style="font-weight: bold; border: none; text-align:left;   font-size: 16pt;"><i class="fa fa-file"></i> Purchase Request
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
                    
                     <asp:DropDownList ID="ddlResponsibilityCenter" runat="server" class="form-control">
                                                                     <asp:ListItem></asp:ListItem>
                                                                 </asp:DropDownList>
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


                                 
                                                <hr />
                                                <div style="padding: 10px; text-align: center;">
                                                    <asp:Button ID="btnSave" runat="server" Width="150px" CausesValidation="true" class="btn btn-flat btn-primary " Text="Save" />
                                                    &nbsp;<asp:Button ID="btnClear" runat="server" CausesValidation="false" class="btn btn-flat btn-primary " Text="Clear" Width="150px" />
                                                    &nbsp;
                                                </div>
                                            </div>

                                    
                                </div>
                                </div>
                            </div>
                        </div> 
                                <%-- / Obligation --%>





                                <%-- Multiple Expense --%>

                                 
                                         


                                <%-- / Multiple Expense --%>
                            </div>

                        </div>
                   
        </section>
               </ContentTemplate>
                </asp:UpdatePanel> 
    </section>

    <%--/ Contents--%>


    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

    <%--/ Hidden Values --%>
    <script src="../plugins/moneyMask.js"></script>

</asp:Content>

