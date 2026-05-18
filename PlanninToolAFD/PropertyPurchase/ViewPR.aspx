<%@ Page Title="Purchase Request" Language="VB" MasterPageFile="~/PropertyPurchase/MasterPage.master" Debug="true"  AutoEventWireup="false" CodeFile="ViewPR.aspx.vb" Inherits="PropertyPurchase_ViewPR" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     
    <section class="content">
        <section class="content-header">
            <h1>Purchase Request </h1>

            <ol class="breadcrumb">
                <li><a href="PurchaseRequest.aspx"><i class="fa fa-opencart"></i>Purchase Request</a></li>
                <li><a href="#">View Purchase Request</a></li>
            </ol>


        </section>
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>

        <section class="content">
            <div class="row">
                <div class="col-md-12">
                    <div class="box">
                        <div class="box-header with-border">
                            <div class="breadcrumb">
                                <i class="fa fa-question-circle"></i> Purchase Request details

                                <div class="pull-right" >
                                    <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
                                </div>
                            </div>
                            <div class="modal-body">

                                <div class="pull-right">
                                    <asp:LinkButton ID="btnRemarks" CssClass="btn btn-primary btn-flat"   runat="server"><i class="fa fa-file" ></i> Remarks</asp:LinkButton>
                                    <asp:LinkButton ID="btnOtherDetails" CssClass="btn btn-primary btn-flat"  Visible="false" runat="server"><i class="fa fa-upload" ></i> Attachments</asp:LinkButton>
                                    <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-flat"  OnClientClick="return PrintPanel();" runat="server"><i class="fa fa-print" ></i> Print </asp:LinkButton>
                                    <asp:LinkButton ID="btnAdd" CssClass="btn btn-primary btn-flat" runat="server"><i class="fa  fa-plus-square-o" ></i> PR Number </asp:LinkButton>
                                </div>

                                <asp:Panel ID="PanelPrint" runat="server">
                                    <div class="pull-left">
                                        <asp:Label ID="lblReference1" Font-Bold="true" Font-Size="Large" runat="server" Text=""></asp:Label>

                                    </div>
                                    <asp:Label ID="lblGUID" Visible="false" runat="server" Text="Label"></asp:Label>

                                    <table style="width: 100%" border="1">
                                        <tr>
                                            <td colspan="10">
                                                <div class="col-lg-12" style="text-align: center;">
                                                    <h3>PURCHASE REQUEST
                                                <br />
                                                        Environmental Management Bureau-DENR Agency

                                                    </h3>

                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="5">
                                                <div class="col-lg-12">
                                                    Department/ Division:<b>Environmental Mgt. Bureau</b>
                                                    <br />
                                                    <asp:Label ID="lblRcenter1" runat="server" Text="Label"></asp:Label>
                                                </div>

                                            </td>
                                            <td colspan="5">
                                                <div class="col-lg-12">
                                                    PR No. :
                                                    <asp:Label ID="lblpr1" Font-Bold="true" runat="server" Text="Label"></asp:Label><br />
                                                    SAI No. :
                                                    <asp:Label ID="lblsai1" runat="server" Text="Label"></asp:Label><br />
                                                    ALOBS No. :
                                                    <asp:Label ID="lblalobs1" runat="server" Text="Label"></asp:Label>
                                                </div>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="10">
                                                <div style="height: 100%">


                                                    <asp:GridView ID="gvMultipleItems" Width="100%" Font-Size="Medium"  AutoGenerateColumns="false" runat="server">
                                                        <Columns>
                                                            <asp:BoundField DataField="Quantity" HeaderText="Qty" ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center"  />
                                                            <asp:BoundField DataField="unit" HeaderText="Unit" ItemStyle-Width="70" ItemStyle-HorizontalAlign="Center"  />
                                                            <asp:BoundField DataField="Item" HeaderText="Description" HtmlEncode="false" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="350" />
                                                            <asp:BoundField DataField="Stock" HeaderText="StockNo" ItemStyle-Width="50" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="UnitCost" HeaderText="Cost" ItemStyle-Width="70" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Center" />
                                                            <asp:BoundField DataField="TotalCost" HeaderText="Total Cost" ItemStyle-Width="70" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Center" />
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                        <td colspan="5">
                                            <div class="col-md-12" >
                                            <asp:Label ID="lbltotalqty1" runat="server" Text=""></asp:Label>

                                            </div>
                                          </td>
                                           <td colspan="5">
                                                 <div class="col-md-12" >
                                              <asp:Label ID="lbltotalcost1" runat="server" Text=""></asp:Label>
                                                     </div> 
                                            </td>
                                          </tr>
                                        <tr>
                                            <td colspan="10">
                                                <div class="col-lg-12">

                                                    <h4>Purpose</h4>

                                                    <p>
                                                        <asp:Label ID="lblParticulars1" runat="server" Text=""></asp:Label>
                                                    </p>
                                                </div>

                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="1"></td>
                                            <td colspan="5">Requested by:
                                            </td>
                                            <td colspan="3">Approved by:
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="1">Signature
                                            </td>
                                            <td colspan="5"></td>
                                            <td colspan="3"></td>
                                        </tr>
                                        <tr>
                                            <td colspan="1">Printed Name:
                                            </td>
                                            <td colspan="5">
                                                <asp:Label ID="lblleftName" runat="server" Text="None"></asp:Label></td>
                                            <td colspan="3">
                                                <asp:Label ID="lblrightName" runat="server" Text="None"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td colspan="1">Designation:
                                            </td>
                                            <td colspan="5">
                                                <asp:Label ID="lblleftdesignation" runat="server" Text="None"></asp:Label></td>
                                            <td colspan="3">
                                                <asp:Label ID="lblrightdesignation" runat="server" Text="None"></asp:Label></td>
                                        </tr>
                                    </table>
                             
                                      </asp:Panel>
                                <hr />
                                <div class="col-lg-10" >

                              



                                <h4>Remarks</h4>
                                    <hr />
                                <asp:GridView ID="GVRemark" AutoGenerateColumns="false" Width="90%" HeaderStyle-CssClass="hidden"  CssClass="table table-bordered" OnRowCommand="GVRemark_RowCommand"    runat="server">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="150">
                                            <ItemTemplate>

                                                <table width="90%">
                                                    <tr>
                                                        <td> <b><%#Eval("CommentedBy")%></b>  </td>
                                                        <td class="pull-right" style="color:#95a5a6" ><i class="fa fa-clock-o" ></i> <%#Eval("Datepublished", "{0: MMM dd, yyyy}")%></td>
                                                        <td>&nbsp;&nbsp;<asp:LinkButton ID="btnDelete" CssClass="btn btn-xs btn-danger" data-toggle="tooltip" title="Remove" CommandArgument='<%#Eval("id")%>' CommandName="Remove"  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>       </td>

                                                    </tr>
                                                </table>
                                              
                                               
                                                <table width="90%">
                                                    <tr>
                                                        <td> <p><%#Eval("Comments")%></p>   </td>
                                                    </tr>
                                                </table>
                                                 
                                                
 
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h4>No Remarks for this PR</h4>
                                    </EmptyDataTemplate>
                                </asp:GridView> 

                                </div>
                                  <div class="col-lg-4" >
                                      <asp:Image ID="Image1" Height="150" Width="150" Visible="false"  runat="server" />
                              
                                      </div> 

                           
                            </div>
                        </div>
                    </div>
                </div>
            </div>


            <%-- Modal --%>

            <asp:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panel2" TargetControlID="btnAdd" CancelControlID="Button1" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
            <asp:Panel ID="Panel2" runat="server" Style="display: none" CssClass="modal-dialog " Width="60%">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: #3498db; color: white">
                        <asp:Button ID="Button1" class="close" runat="server" Text="x" />
                        <h4 class="modal-title"><i class="fa fa-plus-square-o"></i> Add new PR Number </h4>
                    </div>
                    <div class="modal-body" style="font-family: Tahoma">

                        <div class="breadcrumb">
                            <i class="fa fa-question-circle"></i> Add new Purchase Request Number. if you add a PR number it will be automatically APPROVED. Removing it will change the status to RETURNED.
                        </div>
                        <asp:TextBox ID="txtPRNumber" Height="50px" CssClass="form-control" runat="server"></asp:TextBox>


                        <hr />
                        <div style="text-align: right">
                                <asp:LinkButton ID="btnSave1" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-save" ></i>  Save</asp:LinkButton>

                            <asp:LinkButton ID="btnRevertPRNumber" CssClass="btn btn-flat btn-danger" Width="150" runat="server"><i class="fa fa-trash" ></i>  Remove  </asp:LinkButton>
                        
                        </div>
                    </div>
                </div>
            </asp:Panel>

           <asp:ModalPopupExtender ID="mp2" runat="server" PopupControlID="Panel1" TargetControlID="btnRemarks" CancelControlID="Button2" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
            <asp:Panel ID="Panel1" runat="server" Style="display: none" CssClass="modal-dialog " Width="50%">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: #3498db; color: white">
                        <asp:Button ID="Button2" class="close" runat="server" Text="x" />
                        <h4 class="modal-title"><i class="fa fa-file"></i> Remarks </h4>
                    </div>
                    <div class="modal-body" style="font-family: Tahoma">

                        <div class="breadcrumb">
                            <i class="fa fa-question-circle"></i> Add your Remarks here and Status here.
                        </div>

                        <div class="pull-left" > 
                            <table>
                                <tr>
                                    <td>Date</td>
                                    <td>Status</td>
                                </tr>
                                <tr>
                                    <td>
                                           <asp:TextBox ID="txtDate" CssClass="form-control" AutoComplete="Off"  runat="server"></asp:TextBox>
                                          <asp:CalendarExtender ID="cd1" PopupButtonID="txtDate" runat="server" TargetControlID="txtDate" Format="MMM dd, yyyy">
                                          </asp:CalendarExtender>
                                    </td>
                                    <td><asp:DropDownList ID="ddlStatus"  CssClass="form-control"   runat="server">
                                             <asp:ListItem></asp:ListItem>
                                             <asp:ListItem>Approved</asp:ListItem>
                                             <asp:ListItem>Bidding</asp:ListItem>
                                             <asp:ListItem>Cancel</asp:ListItem>
                                             <asp:ListItem>Return</asp:ListItem>
                                         </asp:DropDownList></td>
                                </tr>
                            </table>
                        

                            </div> 
                        <asp:TextBox ID="txtRemarks" CssClass="form-control"  TextMode="MultiLine" Height="200px"  runat="server"></asp:TextBox>
                        
                        <hr />
                        <div style="text-align: right">
                             <asp:LinkButton ID="btnSave2" CssClass="btn btn-primary btn-flat" Width="150" runat="server"><i class="fa fa-save" ></i>  Save</asp:LinkButton>

                        </div>
                    </div>
                </div>
            </asp:Panel>

           <asp:ModalPopupExtender ID="mp3" runat="server" PopupControlID="Panel3" TargetControlID="btnOtherDetails" CancelControlID="Button3" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
            <asp:Panel ID="Panel3" runat="server" Style="display: none" CssClass="modal-dialog " Width="50%">
                <div class="modal-content">
                    <div class="modal-header" style="background-color: #3498db; color: white">
                        <asp:Button ID="Button3" class="close" runat="server" Text="x" />
                        <h4 class="modal-title"><i class="fa fa-upload"></i> Attachments </h4>
                    </div>
                    <div class="modal-body" style="font-family: Tahoma">

                         
                        <asp:GridView ID="GVAttachments" AutoGenerateColumns="false" CssClass="table table-bordered"   runat="server">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:HyperLink ID="HyperLink2" NavigateUrl='<%#Eval("FilePath")%>' runat="server"><%#Eval("FileName")%></asp:HyperLink>
                                                
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                         <asp:BoundField DataField="FileSize" HeaderText="FileSize"  />
                                        <asp:BoundField DataField="DateUploaded" HeaderText="DateUploaded"   />
    
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <h4><i class="fa fa-close" ></i> no Attachments</h4>
                                    </EmptyDataTemplate>
                                </asp:GridView>

                        <hr />
                        
                    </div>
                </div>
            </asp:Panel>


        </section>
    </section>


    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=PanelPrint.ClientID%>");
            var printWindow = window.open('', '', 'height=900,width=1000');
            printWindow.document.write('<html><head><title>Purchase_Request_Draft</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
        }
    </script>


    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office1" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
</asp:Content>

