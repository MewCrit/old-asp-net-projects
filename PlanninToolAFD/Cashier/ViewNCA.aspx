<%@ Page Title="Deposits" Language="VB" Debug="true"  MasterPageFile="~/Cashier/Site.master" AutoEventWireup="false" CodeFile="ViewNCA.aspx.vb"  Inherits="Cashier_ViewNCA" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">
        <section class="content-header">
            <h1>  Deposits</h1>

        </section>
        <br />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate> 
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

        <div class="row">
            <div class="col-md-12">
                <div class="box">
                    <div class="box-header with-border">

                        <div class="breadcrumb">
                            <i class="fa fa-question-circle"></i> Please provide below the schedule of disbursement for this NCA. Carried Over is the amount carried from previous allocation. Amount Forwarded is the amount debitted from this allocation to next allocation.

                        </div>

                        <div class="nav-tabs-custom">
                            <ul class="nav nav-tabs">
                                  <li class="active"><a href="#tab_1" data-toggle="tab"><i class="fa fa-calendar"></i> List of Schedules </a></li>

                                <li ><a href="#tab_2" data-toggle="tab"><i class="fa fa-edit"></i> Edit Deposit </a></li>
                              
                            </ul>
                            <div class="tab-content">


                                <%-- List of Check --%>

                                <div class="tab-pane active" id="tab_1">

                                    <asp:LinkButton ID="btnAddSchedule" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-plus" ></i> Add Amount / Schedule</asp:LinkButton>

                                    <asp:GridView ID="gvSchedule" HeaderStyle-HorizontalAlign="Center" CssClass="table table-bordered" OnRowCommand="gvSchedule_RowCommand" DataKeyNames="TransactionGUID" Width="100%" runat="server" AutoGenerateColumns="False">
                                        <Columns>
                                            <asp:BoundField DataField="GUID" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  />
                                            <asp:BoundField DataField="TransactionGUID" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" ControlStyle-Font-Underline="false" />
                                            <asp:BoundField DataField="EffectiveDate" ItemStyle-HorizontalAlign="right" DataFormatString="{0:MM/dd/yyyy}" HeaderStyle-HorizontalAlign="Center" HeaderText="Effective Date" SortExpression="EffectiveDate" ControlStyle-Font-Underline="false" />
                                            <asp:BoundField DataField="ExpirationDate" DataFormatString="{0:MM/dd/yyyy}" HtmlEncode="false" ItemStyle-HorizontalAlign="center" HeaderText="Expiration Date" SortExpression="ExpirationDate" />
                                            <asp:BoundField DataField="AmountCarriedOver" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Carried-Over" SortExpression="AmountCarriedOver" />
                                            <asp:BoundField DataField="AmountAllocated" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="New Allocation" SortExpression="AmountAllocated" />
                                            <asp:BoundField DataField="AmountForwarded" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Forwarded" SortExpression="AmountForwarded" />
                                            <asp:BoundField DataField="AmountCheckDisbursed" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Disbursed" SortExpression="AmountCheckDisbursed" />
                                            <asp:BoundField DataField="AmountFundTransfer" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Transferred" SortExpression="AmountFundTransfer" />
                                            <asp:BoundField DataField="AmountReturnedToDBM" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Returned to DBM" SortExpression="AmountReturnedToDBM" />
                                            <asp:BoundField DataField="Balance" ItemStyle-HorizontalAlign="right" DataFormatString="{0:N}" HtmlEncode="false" HeaderText="Balance" SortExpression="Balance" />
                                            <asp:BoundField DataField="AccountName" HtmlEncode="false" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden" />

                                            <asp:TemplateField HeaderText="Actions">
                                                <ItemTemplate>

                                                    <asp:LinkButton ID="btnEdit" Data-toggle="tooltip" title="Edit" CommandName="Select" CssClass="btn btn-xs btn-success" runat="server"><i class="fa fa-edit" ></i></asp:LinkButton>
                                                    <asp:LinkButton ID="btnForward" Data-toggle="tooltip" title="Forward Amount" CommandName="Forward"  CssClass="btn btn-xs btn-primary" runat="server"><i class="fa fa-mail-forward " ></i></asp:LinkButton>
                                                    <asp:LinkButton ID="btnDelete" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" Data-toggle="tooltip" title="Delete" CommandName="Remove" CommandArgument='<%#Eval("id")%>' CssClass="btn btn-xs btn-danger" runat="server"><i class="fa fa-close" ></i></asp:LinkButton>

                                               </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                        <HeaderStyle BackColor="#2980b9" ForeColor="White" />

                                    </asp:GridView>


                                </div> 

                                
                                <%-- Edit CheckBooks --%>

                                <div class="tab-pane " id="tab_2">
                                  
                                    <div style="overflow: scroll; overflow-x: hidden; overflow-y: hidden; height: 100%">
                                         
                                        <div class="col-lg-12">
                                            <br />
                                           
                                            <table   width="100%">
                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Account</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:DropDownList ID="ddlAccount" CssClass="form-control" runat="server"></asp:DropDownList>

                                                    </td>
                                                    <td>
                                                        <asp:RequiredFieldValidator ID="r1" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="ddlAccount" ErrorMessage="*Select Account from Bank Accounts"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Control Number</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtNCAControlNumber" CssClass="form-control" placeholder="eg: NCA-BMB-G-xx-xxxxxxx" runat="server"></asp:TextBox>

                                                    </td>
                                                    <td>
                                                        <asp:RequiredFieldValidator ID="r2" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtNCAControlNumber" ErrorMessage="*NCA Control NUmber"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Transaction Date	</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtTransactionDate" CssClass="form-control" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                                        <asp:CalendarExtender ID="Calendar1" PopupButtonID="txtTransactionDate" runat="server" PopupPosition="Right" TargetControlID="txtTransactionDate" Format="MMM dd, yyyy"></asp:CalendarExtender>

                                                    </td>
                                                    <td>
                                                        <asp:RequiredFieldValidator ID="f5" runat="server" ForeColor="Red" ValidationGroup="bank" ControlToValidate="txtTransactionDate" ErrorMessage="*Transaction Date"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Remarks</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtRemarks" CssClass="form-control" TextMode="MultiLine" runat="server"></asp:TextBox>

                                                    </td>
                                                    <td></td>
                                                </tr>
                                            </table>


                                            <hr />
                                            <div style="text-align: right">
                                                <asp:LinkButton ID="btnSave" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="bank" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>
                                                <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-flat" Width="150" OnClientClick="return confirm('This action will permanently delete the selected item. Do you want to continue?')" ValidationGroup="bank" runat="server"><i class="fa fa-close" ></i> Remove</asp:LinkButton>

                                            </div>

                                        </div>

                                    </div>

                                </div>



                            </div>

                        </div> 

                    </div>
                </div>
            </div>
        </div>



















        <%-- Modals --%>

          <asp:ModalPopupExtender ID="mp1" TargetControlID="btnAddSchedule" BackgroundCssClass="modalBackground" CancelControlID="Button1" PopupControlID="Panel2" runat="server" />
        <asp:Panel ID="Panel2" Style="display: none;" CssClass="modalPopupz" Width="50%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"> <i class="fa fa-calendar"></i> Add Deposit Schedule   </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
                <hr />
                 <div class="col-lg-12">
                         <table class="table-bordered" width="100%">
                                    <tr>
                                        <td>
                                            <div class="col-lg-12">
                                            <b>Starting Date</b>
                                            </div>
                                         </td>
                                         <td>
                                            <asp:TextBox ID="txtDateIssued" AutoComplete="Off" CssClass="form-control" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                             <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="txtDateIssued" PopupPosition="Right" runat="server" TargetControlID="txtDateIssued" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                          </td>
                                          <td>
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ForeColor="Red" ValidationGroup="bank1" ControlToValidate="txtDateIssued" ErrorMessage="*Effective Date"></asp:RequiredFieldValidator>
                                          </td>
                                          </tr>
                                           <tr>
                                           <td>
                                            <div class="col-lg-12">
                                            <b>Ending Date</b>
                                            </div>
                                            </td>
                                            <td>
                                            <asp:TextBox ID="txtExpirationDate" AutoComplete="Off" CssClass="form-control" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                            <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="txtExpirationDate" runat="server" PopupPosition="Right" TargetControlID="txtExpirationDate" Format="MMM dd, yyyy"></asp:CalendarExtender>
                                            </td>
                                            <td>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ForeColor="Red" ValidationGroup="bank1" ControlToValidate="txtExpirationDate" ErrorMessage="*Expiration Date"></asp:RequiredFieldValidator>
                                            </td>
                                            </tr>
                                            <tr>
                                            <td>
                                            <div class="col-lg-12">
                                            <b>Carried Over Amount</b>
                                            </div>
                                            </td>
                                            <td>
                                            <asp:TextBox ID="txtCarriedAmount" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ForeColor="Red" ValidationGroup="bank1" ControlToValidate="txtCarriedAmount" ErrorMessage="*Carried Over Amount"></asp:RequiredFieldValidator>
                                            </td>
                                            </tr>
                                             <tr>
                                             <td>
                                             <div class="col-lg-12">
                                              <b>Amount Allocated	</b>
                                              </div>
                                              </td>
                                              <td>
                                              <asp:TextBox ID="txtAmountAllocated" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>
                                              </td>
                                               <td>
                                               <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ForeColor="Red" ValidationGroup="bank1" ControlToValidate="txtAmountAllocated" ErrorMessage="*Amount Allocated"></asp:RequiredFieldValidator>
                                               </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Amount Forwarded	</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtAmountForwarded" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                                                    </td>
                                                    <td>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ForeColor="Red" ValidationGroup="bank1" ControlToValidate="txtAmountForwarded" ErrorMessage="*Amount Allocated"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <div class="col-lg-12">
                                                            <b>Returned to DBM	</b>
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtDBM" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" runat="server"></asp:TextBox>

                                                    </td>
                                                    <td>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ForeColor="Red" ValidationGroup="bank1" ControlToValidate="txtDBM" ErrorMessage="*Return DBM"></asp:RequiredFieldValidator>
                                                    </td>
                                                </tr>
                                            </table>
                       <br />
                   <div style="text-align: center">
                        <asp:LinkButton ID="btnSave01" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="bank1" runat="server"><i class="fa fa-save" ></i> Save</asp:LinkButton>
                      </div>
                          <br />
                     </div>
                  </div>


        </asp:Panel>
     


        <asp:ModalPopupExtender ID="mp3" TargetControlID="lblpanel" BackgroundCssClass="modalBackground" CancelControlID="Button2" PopupControlID="Panel1" runat="server" />
        <asp:Panel ID="Panel1" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-edit"></i> Edit Schedule  </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
                <hr />
                <div class="form-group">
                    <asp:Label ID="lblguids" runat="server" Text="" CssClass="hidden"></asp:Label>
                     <asp:Label ID="lblDisbursementScheduleGuid" runat="server" Text="" CssClass="hidden"></asp:Label>
                    <table class="table-bordered" width="100%">
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    <b>Starting Date</b>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtStart" CssClass="form-control" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtStart" PopupPosition="Right" runat="server" TargetControlID="txtStart" Format="MMM dd, yyyy"></asp:CalendarExtender>

                            </td>
                             
                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    <b>Ending Date</b>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtEnd" CssClass="form-control" placeholder="MMM dd, yyyy" runat="server"></asp:TextBox>
                                <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="txtEnd" runat="server" PopupPosition="Right" TargetControlID="txtEnd" Format="MMM dd, yyyy"></asp:CalendarExtender>

                            </td>
                         
                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    <b>Carried Over Amount</b>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCarriedAmount01" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                            </td>
                           
                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    <b>Amount Allocated	</b>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtAmountAllocated01" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                            </td>
                            
                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    <b>Amount Forwarded	</b>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtAmountForwarded01" CssClass="form-control" placeholder="0.00" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox>

                            </td>
                           
                        </tr>
                        <tr>
                            <td>
                                <div class="col-lg-12">
                                    <b>Returned to DBM	</b>
                                </div>
                            </td>
                            <td>
                                <asp:TextBox ID="txtReturnDBM01" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" placeholder="0.00" runat="server"></asp:TextBox>

                            </td>
                            
                        </tr>
                    </table>

                    <hr />
                    <div style="text-align: center">
                        <asp:LinkButton ID="btnEdit" CssClass="btn btn-flat btn-primary" Width="150" runat="server"><i class="fa fa-edit" ></i> Edit</asp:LinkButton>

                    </div>
                </div>
            </div>


        </asp:Panel>
        <asp:Label ID="lblpanel" runat="server" Text=""></asp:Label>



        
        <asp:ModalPopupExtender ID="mp4" TargetControlID="lblforwardpanel" BackgroundCssClass="modalBackground" CancelControlID="Button3" PopupControlID="Panel3" runat="server" />
        <asp:Panel ID="Panel3" Style="display: none;" CssClass="modalPopupz" Width="40%" runat="server">
            <div style="padding: 3px; width: 100%; background-color: #fff; z-index: 9999;">
                <table class="activity">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-mail-forward "></i> Forward Amount </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button3" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
                <hr />
                <div class="form-group">
                    <asp:Label ID="Label1" runat="server" Text="" CssClass="hidden"></asp:Label>
                     <asp:Label ID="Label2" runat="server" Text="" CssClass="hidden"></asp:Label>
                    <table class="table-bordered" width="100%">
                        <tr>
                            <td>
                            <asp:RequiredFieldValidator ID="rqDateForward" runat="server" ForeColor="Red" ValidationGroup="forward" ControlToValidate="txtDateForward" ErrorMessage="*Date to be Forwarded is required."></asp:RequiredFieldValidator>

                               <asp:TextBox ID="txtDateForward" CssClass="form-control" placeholder="Set the date of forwarded"  runat="server"></asp:TextBox></td>
                               <asp:CalendarExtender ID="CalendarExtender5" PopupButtonID="txtDateForward" runat="server"   TargetControlID="txtDateForward" Format="MMM dd, yyyy"></asp:CalendarExtender>

                            </tr>
                        <tr>
                            <td>
                                 <br />
                                <div style="text-align:center ">
                                     <p>Amount to be forwarded.</p>  
                                    <asp:Label ID="lblForwardAmount" Font-Size="XX-Large"   runat="server" Text=""></asp:Label>
                                </div>
                               </td>
                        </tr>
                    </table>
                     <br />

                    <asp:Label ID="lblhiddendisburseScheduleGuid" runat="server" CssClass="hidden"   Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenTransactioGuid" runat="server"  CssClass="hidden" Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenNewAllocation" runat="server" CssClass="hidden"  Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenDisbursed" runat="server" CssClass="hidden"  Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenTransferred" runat="server" CssClass="hidden"   Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenReturnToDBM" runat="server" CssClass="hidden"  Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenBalance" runat="server" CssClass="hidden"  Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenStart" runat="server" CssClass="hidden"  Text="Label"></asp:Label>
                    <asp:Label ID="lblhiddenEnd" runat="server" CssClass="hidden"  Text="Label"></asp:Label>
    

                    <div style="text-align: center">
                        
                        <asp:LinkButton ID="btnForward" CssClass="btn btn-flat btn-primary" ValidationGroup="forward" OnClientClick="return confirm('Would you like to forward this Amount?')"  Width="150" runat="server"><i class="fa fa-mail-forward " ></i> Forward Amount</asp:LinkButton>

                    </div>
                </div>
            </div>


        </asp:Panel>
        <asp:Label ID="lblforwardpanel" runat="server" Text=""></asp:Label>



        <%-- /Modals --%>

                   </ContentTemplate>
        </asp:UpdatePanel>

    </section>




    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblGUID" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="lblpanel2" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <script src="../plugins/moneyMask.js"></script>




</asp:Content>

