<%@ Page Title="Purchase Requests" Language="VB" Debug="true"  MasterPageFile="~/Users/Site.master" AutoEventWireup="false" CodeFile="PurchaseRequest.aspx.vb" Inherits="Users_PurchaseRequest" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
        <link href="../dist/Pop.css" rel="stylesheet" />
    <script src="../plugins/ckeditor/ckeditor.js"></script>
    <link href="../dist/Slider.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <section class="content-header">
          <h1>
            Purchase Request
            </h1>

         </section>

<%--     <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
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
             
        <section class="content">

            <div class="row">
                <div class="col-md-12">

                    <div class="box">
                        <div class="box-header with-border">
                              <asp:Literal ID="Literal1" runat="server"></asp:Literal>


            <div class="col-md-12">
               
                    

                        <asp:MultiView ID="MultiView1" runat="server">

                            <%-- Display PR --%>

                            <asp:View ID="View1" runat="server">
                                <div class="pull-left">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-search" ></i></asp:LinkButton>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSearch" placeholder="Search..." Width="300" CssClass="form-control" runat="server"></asp:TextBox>

                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlYear" AutoPostBack="true"  CssClass="form-control" runat="server"></asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="pull-right">
                                    <asp:Button ID="btnAddNew" CssClass="btn btn-primary btn-flat" runat="server" Text="New Purchase Request" />
                                    <asp:Button ID="btnSignatories" CssClass="btn btn-primary btn-flat" runat="server" Text="PR Signatories" />

                                </div>
                                <br />
                                <br />
                                 <asp:GridView ID="GVPurchaseRequest" AutoGenerateColumns="false" DataKeyNames="guid" CssClass="table table-bordered" Width="100%" OnRowDataBound="GVPurchaseRequest_RowDataBound" runat="server">
                                    <Columns>
                                        <asp:TemplateField HeaderText="PR Number" ItemStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="lblPRno" runat="server" Font-Bold="true" ForeColor="#c0392b" Text='<%#Eval("PRNo")%>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="Payee" HtmlEncode="false" ItemStyle-Width="300"  SortExpression="Payee" HeaderText="Prepared By" />

                                        <asp:BoundField DataField="ReferenceNo" SortExpression="ReferenceNo" HeaderText="Reference No." ItemStyle-Width="120px" />
                                        <asp:BoundField DataField="Total" HtmlEncode="false" DataFormatString="{0:N}" SortExpression="Total" HeaderText="Total Amount" />
                                        <asp:BoundField DataField="Status" HtmlEncode="false" SortExpression="Status" HeaderText="Status" />
                                       <asp:BoundField DataField="CreatedDate" HtmlEncode="false" SortExpression="CreatedDate" HeaderText="Date" />

                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="50px">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-xs" CommandName="Select" data-toggle="tooltip" title="View Purchase Request" runat="server"><i class="fa fa-eye"></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                     <EmptyDataTemplate>
                                         <h4><i class="fa fa-close" ></i> No Records Found!</h4>
                                     </EmptyDataTemplate>
                                    <HeaderStyle BackColor="#3498db" ForeColor="White" />
                                </asp:GridView>



                                
        <asp:ModalPopupExtender ID="mp9" runat="server" PopupControlID="Panel9" TargetControlID="btnInfos" CancelControlID="Button9" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel9" runat="server" Style="display: none" CssClass="modal-dialog " Width="70%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3498db; color: white">
                    <asp:Button ID="Button9" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-file"></i> Details / Remarks </h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <div class="pull-left">
                        <asp:Label ID="Label3"  runat="server" Text=""></asp:Label>
                    </div>
 
                    <div style="overflow: scroll; height: 200px; overflow-x: hidden;">
                        <asp:Label ID="Label4" runat="server" Text=""></asp:Label>

                        <asp:Panel ID="Panel10" runat="server">

                            <div class="modal-body">
                                <asp:Label ID="Label5" Visible="false" runat="server" Text="Label"></asp:Label>
                                   
                                <asp:GridView ID="GVRemark" AutoGenerateColumns="false" Width="90%" HeaderStyle-CssClass="hidden"  CssClass="table table-bordered"     runat="server">
                                    <Columns>
                                        <asp:TemplateField ItemStyle-Width="150">
                                            <ItemTemplate>

                                                <table width="90%">
                                                    <tr>
                                                        <td> <b><%#Eval("CommentedBy")%></b>  </td>
                                                        <td class="pull-right" style="color:#95a5a6" ><i class="fa fa-clock-o" ></i> <%#Eval("Datepublished", "{0: MMM dd, yyyy}")%></td>
                                           
                                                    </tr>
                                                </table>
                                              <br />
                                               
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

                        </asp:Panel>
                    </div>

                </div>
            </div>
        </asp:Panel>


                                   <%--Modal View PR --%>

        <asp:ModalPopupExtender ID="mp3" runat="server" PopupControlID="Panel1" TargetControlID="lblpanel" CancelControlID="Button2" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel1" runat="server" Style="display: none" CssClass="modal-dialog " Width="60%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3498db; color: white">
                    <asp:Button ID="Button2" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-file"></i> Purchase Request </h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <div class="pull-left">
                        <asp:Label ID="lblReference1"  runat="server" Text=""></asp:Label>
                    </div>

                    <div class="pull-right">
                            <asp:LinkButton ID="btnInfos" CssClass="btn btn-primary btn-flat btn-sm" runat="server" Text="Details / Remarks" />

                        <asp:LinkButton ID="btnPrint"   CssClass="btn btn-primary btn-flat btn-sm" runat="server"><i class="fa fa-print" ></i> Print</asp:LinkButton><asp:LinkButton ID="btnDeletePR" CssClass="btn btn-danger btn-flat btn-sm" runat="server"><i class="fa fa-trash" ></i> Delete</asp:LinkButton>
                    </div>
                    <br />
                    <br />
                    <div style="overflow: scroll; height: 460px; overflow-x: hidden;">
                        <asp:Label ID="lblid" runat="server" Text=""></asp:Label>

                        <asp:Panel ID="PanelPrint" runat="server">

                            <div class="modal-body">
                                <asp:Label ID="lblGUID" Visible="false" runat="server" Text="Label"></asp:Label>
                                    <asp:Image ID="Image1" Height="90" Width="90" Visible="false"  runat="server" />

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
                                                PR No. :<asp:Label ID="lblpr1" runat="server" Text="Label"></asp:Label><br />
                                                SAI No. :<asp:Label ID="lblsai1" runat="server" Text="Label"></asp:Label><br />
                                                ALOBS No. :<asp:Label ID="lblalobs1" runat="server" Text="Label"></asp:Label>
                                            </div>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="10">
                                            <div style="height: 100%">


                                                <asp:GridView ID="gvMultipleItems" Width="100%" Font-Size="Medium" AutoGenerateColumns="false" runat="server">
                                                    <Columns>
                                                        <asp:BoundField DataField="Quantity" HeaderText="Qty" HeaderStyle-HorizontalAlign="Center"  ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="50" />
                                                        <asp:BoundField DataField="unit" HeaderText="Unit"  HeaderStyle-HorizontalAlign="Center"  ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="70" />
                                                        <asp:BoundField DataField="Item" HtmlEncode="false"  HeaderStyle-HorizontalAlign="Center"   HeaderText="Description" ItemStyle-Width="350" />
                                                        <asp:BoundField DataField="Stock" HeaderText="StockNo"  HeaderStyle-HorizontalAlign="Center"  ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="50" />
                                                        <asp:BoundField DataField="UnitCost" HeaderText="Cost"  HeaderStyle-HorizontalAlign="Center"  ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}"  ItemStyle-Width="70" />
                                                        <asp:BoundField DataField="TotalCost" HeaderText="Total Cost"  HeaderStyle-HorizontalAlign="Center"  ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}" ItemStyle-Width="70" />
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
                            
                            </div>

                        </asp:Panel>
                    </div>

                </div>
            </div>
        </asp:Panel>

        <asp:Label ID="lblpanel" runat="server" Text=""></asp:Label>


                            </asp:View>

                           <%-- / Display PR --%>


                             
                            <%-- Add New PR --%>

                            <asp:View ID="View2" runat="server">
                                <div class="pull-right">
                                    <asp:Button ID="btnGoBack" CssClass="btn  btn-flat btn-primary" runat="server" Text="< Go Back" />

                                </div>
                                <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Add your purchase request entries here.
                                </div>
                                <br />

                                <table width="100%">
                                    <tr>
                                        <td>Payee</td>
                                        <td>
                                            <asp:Label ID="lblPayee" runat="server" Text=""></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td>Section/Unit</td>
                                        <td>
                                            <asp:Label ID="lblRCenter" runat="server" Text=""></asp:Label></td>
                                        <td colspan="10">
                                            <div class="pull-right" >
                                            <asp:LinkButton ID="btnNewPR" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-plus" ></i> Add Item</asp:LinkButton>
                                            <asp:LinkButton ID="btnExtra" CssClass="btn btn-primary btn-flat "  Visible="false"   runat="server"><i class="fa fa-upload" ></i> Upload Extra Details</asp:LinkButton>

                                            </div>
                                            </td>
                                    </tr>
                                </table>
                                

                                <hr />
                                <asp:GridView ID="GridView1" CssClass="table table-bordered" OnRowDataBound="GridView1_RowDataBound" OnRowDeleting="GridView1_RowDeleting" AutoGenerateColumns="false" Width="100%" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="Qty" HeaderText="Qty" ItemStyle-Width="50" />
                                        <asp:BoundField DataField="Unit" HeaderText="Unit" ItemStyle-Width="70" />
                                        <asp:BoundField DataField="Description" HtmlEncode="false"  HeaderText="Description" ItemStyle-Width="350" />
                                        <asp:BoundField DataField="StockNo" HeaderText="StockNo" ItemStyle-Width="50" />
                                        <asp:BoundField DataField="Cost" DataFormatString="{0:N}" HeaderText="Cost" ItemStyle-Width="70" />
                                        <asp:BoundField DataField="TotalCost" DataFormatString="{0:N}" HeaderText="Total Cost" ItemStyle-Width="70" />
                                        <asp:CommandField ShowDeleteButton="True" ButtonType="Button" ControlStyle-CssClass="btn btn-danger btn-xs" ItemStyle-Width="40" />
                                    </Columns>
                                    <HeaderStyle BackColor="#2980b9" ForeColor="White" />

                                </asp:GridView>

                                Total Quantity:  
                                <asp:Label ID="lblTotalQTY" Font-Size="Medium" ForeColor="Blue" runat="server" Text=""></asp:Label>
                                <br />
                                Total Pricing of all Items:
                                <asp:Label ID="lblTotalEsitmated" Font-Size="Medium" ForeColor="Blue" runat="server" Text=""></asp:Label>
                                <hr />
                                <h4>Particulars</h4>
                                <asp:TextBox ID="txtParticulars" CssClass="form-control" TextMode="MultiLine" runat="server"></asp:TextBox>

                                <hr />
                                <div class="pull-right">
                                    <asp:LinkButton ID="btnSave" CssClass="btn btn-primary  btn-flat" Width="150" runat="server"> Save</asp:LinkButton>

                                </div>

                                 
                         
                                
        <asp:ModalPopupExtender ID="mp7" runat="server" PopupControlID="Panel7" TargetControlID="btnNewPR" CancelControlID="Button7" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel7" runat="server" Style="display: none; height: 100%;" CssClass="modal-dialog "  Width="90%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3498db;    color: white">
                    <asp:Button ID="Button7" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-plus"></i> Add New Item </h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <div class="pull-left">
                        <asp:Label ID="Label1"  runat="server" Text=""></asp:Label>
                    </div>

                  
                    <div style="overflow: scroll; height: 200%; overflow-x: hidden; overflow-y:hidden">
                       <table width="100%">
                                    <tr>
                                        <td>Quantity</td>
                                        <td>Unit</td> 
                                        <td>Stock No (..optional..)</td>
                                        <td>Amount</td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtQuantity" placeholder="Number of items" TextMode="Number" CssClass="form-control" runat="server"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="txtUnit" CssClass="form-control" runat="server"></asp:TextBox></td>
                                        
                                         <td>
                                            <asp:TextBox ID="txtStockNo" CssClass="form-control" runat="server"></asp:TextBox></td>
                                        <td>
                                            <asp:TextBox ID="txtCost" placeholder="0.00" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);"  runat="server"></asp:TextBox></td>
                                        
                                    </tr>
                                </table>
                        <hr />

                         
                         <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Add description for the item.
                                </div>
                            <CKEditor:CKEditorControl ID="txtDescription"   BasePath="/ckeditor/" runat="server" Width="100%" Height="100%" Toolbar="Basic"  ></CKEditor:CKEditorControl>
                        
                             </div>

                     

                            </div>
                 
                              <div style="text-align:center ">
                                 <asp:LinkButton ID="btnSubmit" CssClass="btn btn-flat btn-primary btn-lg" Width="150" runat="server"><i class="fa fa-plus" ></i> Add Item</asp:LinkButton> 
                                   
                </div>
                 <br />
            </div>
        </asp:Panel>

          <asp:ModalPopupExtender ID="mp8" runat="server" PopupControlID="Panel8" TargetControlID="btnExtra" CancelControlID="Button8" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel8" runat="server" Style="display: none; " CssClass="modal-dialog "  Width="50%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #3498db;    color: white">
                    <asp:Button ID="Button8" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-upload"></i> Upload Extra Info about your Purchase Request</h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <div class="pull-left">
                        <asp:Label ID="Label2"  runat="server" Text=""></asp:Label>
                    </div>

                  
                      
                        <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Upload file here. File formats available (PDF, doc, xls, docx, xlsx)
                                </div>
                               <hr />
                              <asp:FileUpload ID="fu1" CssClass="form-control" runat="server" />
                            <asp:LinkButton ID="btnUploads" CssClass="btn btn-primary"  runat="server"><i class="fa fa-upload" ></i> Upload</asp:LinkButton>
                        
                    <asp:HyperLink ID="HyperLink1" CssClass="hidden" runat="server"> </asp:HyperLink>
                    <asp:Label ID="filename" runat="server"  CssClass="hidden" Text="Label"></asp:Label>
                                        <asp:Label ID="filesize"  CssClass="hidden" runat="server" Text="Label"></asp:Label>

                         </div> 
                            </div>
                  
                    
                </asp:Panel>


                            </asp:View>

                            <%-- / Add New PR --%>


                             

                            <%-- Signatories --%>

                            <asp:View ID="View3" runat="server">
                                <div class="pull-right">
                                    <asp:Button ID="btnGoBack2" CssClass="btn btn-flat btn-primary" runat="server" Text="Go Back" />
                                </div>
                                <div class="breadcrumb">
                                    <i class="fa fa-question-circle"></i> Your PR Signatory Manangement add your OIC. Their should be atleast two Active Signatories from LEFT to RIGHT. 
                                </div>
                                <asp:LinkButton ID="btnAdd" CssClass="btn btn-flat btn-primary" runat="server">Add Signatory</asp:LinkButton>
                                <br />
                                <asp:GridView ID="gvSignatoryList" AutoGenerateColumns="false" OnRowDataBound="OnRowDataBound" DataKeyNames="id" CssClass="table table-bordered" Width="100%" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="Name" HtmlEncode="false" SortExpression="Name" HeaderText="Name" />
                                        <asp:BoundField DataField="Designation" HtmlEncode="false" SortExpression="Designation" HeaderText="Desgination" />
                                        <asp:BoundField DataField="Direction" HtmlEncode="false" SortExpression="Direction" HeaderText="Direction" />
                                        <asp:BoundField DataField="Active" HtmlEncode="false" SortExpression="Active" HeaderText="Active" />
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnSelect" CssClass="btn btn-primary btn-xs" data-toggle="tooltip" title="Display Signatory" CommandName="Select" runat="server"><i class="fa fa-eye" ></i></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>


                            <%--Modal View Signatory --%>

                            <asp:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panel2" TargetControlID="btnAdd" CancelControlID="Button1" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
                            <asp:Panel ID="Panel2" runat="server" Style="display: none" CssClass="modal-dialog " Width="40%">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: #3498db; color: white">
                                        <asp:Button ID="Button1" class="close" runat="server" Text="x" />
                                        <h4 class="modal-title"><i class="fa fa-pencil"></i> Add Signatory </h4>
                                    </div>
                                    <div class="modal-body" style="font-family: Tahoma">


                                        <asp:Label ID="lbloffice" Visible="false" runat="server" Text="Label"></asp:Label>

                                        <table width="100%" border="1">
                                            <tr>
                                                <td>Name</td>
                                                <td>
                                                    <asp:TextBox ID="txtName" placeholder="Juan Dela Cruz" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>Designation</td>
                                                <td>
                                                    <asp:TextBox ID="txtDesignation" placeholder="eg: OIC, Section Chief, Division Chief" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>Direction 
                                                    <asp:LinkButton ID="btnGuide" CssClass="btn btn-primary btn-xs" data-toggle="tooltip" title="Click here for guide." runat="server"><i class="fa fa-question" ></i></asp:LinkButton>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDirection" CssClass="form-control" runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem>Left</asp:ListItem>
                                                        <asp:ListItem>Right</asp:ListItem>
                                                    </asp:DropDownList></td>
                                            </tr>
                                        </table>
                                        <hr />
                                        <div style="text-align: right">
                                            <asp:LinkButton ID="btnSave1" CssClass="btn btn-primary" Width="150" runat="server">  Save</asp:LinkButton>

                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>


                            <%-- Modal View Guide --%>

                            <asp:ModalPopupExtender ID="mp2" runat="server" PopupControlID="Panel3" TargetControlID="btnGuide" CancelControlID="Button3" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
                            <asp:Panel ID="Panel3" runat="server" Style="display: none" CssClass="modal-dialog " Width="40%">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: #3498db; color: white">
                                        <asp:Button ID="Button3" class="close" runat="server" Text="x" />
                                        <h4 class="modal-title"><i class="fa  fa-question"></i>Signatory Direction </h4>
                                    </div>
                                    <div class="modal-body" style="font-family: Tahoma">

                                        <img src="../Images/signs.PNG" width="530" height="200" />


                                    </div>
                                </div>
                            </asp:Panel>


                            <%-- Modal View Signatory --%>

                            <asp:ModalPopupExtender ID="mp5" runat="server" PopupControlID="Panel4" TargetControlID="lblpanel2" CancelControlID="Button4" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
                            <asp:Panel ID="Panel4" runat="server" Style="display: none" CssClass="modal-dialog " Width="40%">
                                <div class="modal-content">
                                    <div class="modal-header" style="background-color: #3498db; color: white">
                                        <asp:Button ID="Button4" class="close" runat="server" Text="x" />
                                        <h4 class="modal-title"><i class="fa  fa-edit"></i> Edit Signatory </h4>
                                    </div>
                                    <div class="modal-body" style="font-family: Tahoma">

                                        <asp:Label ID="lblid1" runat="server" CssClass="hidden" Text=""></asp:Label>

                                        <table class="table">
                                            <tr>
                                                <td>Name</td>
                                                <td>
                                                    <asp:TextBox ID="txtName1" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>Designation</td>
                                                <td>
                                                    <asp:TextBox ID="txtDesignation1" CssClass="form-control" runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>Direction</td>
                                                <td>
                                                    <asp:DropDownList ID="ddlDirection1" CssClass="form-control" runat="server">
                                                        <asp:ListItem></asp:ListItem>
                                                        <asp:ListItem>Left</asp:ListItem>
                                                        <asp:ListItem>Right</asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>Active</td>
                                                <td>

                                                    <asp:CheckBox ID="CheckBox1" runat="server" />

                                                </td>
                                            </tr>
                                        </table>


                                        <div class="pull-right">
                                            <asp:LinkButton ID="btnEdit" CssClass="btn btn-flat btn-primary" Width="150" runat="server">Edit </asp:LinkButton>
                                           <asp:LinkButton ID="btnRemove"  CssClass="btn btn-flat btn-primary" Width="150" runat="server">Remove</asp:LinkButton>
                                             </div>
                                        <br />
                                        <br />
                
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Label ID="lblpanel2" runat="server" Text=" "></asp:Label>


                            </asp:View>

                            <%-- / Signatories --%>


                        </asp:MultiView>

                    
             </div>
                        </div> 
                            </div>
                        </div>
                    </div>
                </section>

                      
        <%-- Delete Message --%>

        <asp:ModalPopupExtender ID="mp6" runat="server" PopupControlID="Panel5" TargetControlID="btnDeletePR" CancelControlID="Button5" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel5" runat="server" Style="display: none" CssClass="modal-dialog " Width="40%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #c0392b; color: white">
                    <asp:Button ID="Button5" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-exclamation-circle"></i> Message  </h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <h4>Are you sure you want to delete this Purchase Request<br />
                        Note: PRs with a PR Number will not be deleted.

                    </h4>

                    <div class="pull-right">
                        <asp:LinkButton ID="bnDelete2" CssClass="btn btn-danger btn-flat" Width="150" runat="server">Delete </asp:LinkButton>
                    </div>
                    <br />
                    <br />
                </div>
            </div>
        </asp:Panel>


       <asp:ModalPopupExtender ID="m7" runat="server" PopupControlID="Panel6" TargetControlID="btnRemove" CancelControlID="Button6" BackgroundCssClass="modalBackground"></asp:ModalPopupExtender>
        <asp:Panel ID="Panel6" runat="server" Style="display: none" CssClass="modal-dialog " Width="40%">
            <div class="modal-content">
                <div class="modal-header" style="background-color: #c0392b; color: white">
                    <asp:Button ID="Button6" class="close" runat="server" Text="x" />
                    <h4 class="modal-title"><i class="fa fa-exclamation-circle"></i>Message  </h4>
                </div>
                <div class="modal-body" style="font-family: Tahoma">

                    <h4>You're about to Delete this Signatory continue? 
                    </h4>

                    <div class="pull-right">
                        <asp:LinkButton ID="btnRemove1" CssClass="btn btn-primary" Width="150" runat="server">Delete </asp:LinkButton>
                    </div>
                    <br />
                    <br />
                </div>
            </div>
        </asp:Panel>


                     <%-- </ContentTemplate>
                   </asp:UpdatePanel>--%>
    
    <asp:HiddenField ID="EMBOffice" runat="server" />
<asp:HiddenField ID="lblOfficeCode" runat="server" />
      <script src="../plugins/moneyMask.js"></script> 
    <script type="text/javascript">
        $(function () {
            $(".Validators").Float();
        });
    </script>
    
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
</asp:Content>

