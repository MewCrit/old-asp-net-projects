<%@ Page Title="" Language="VB" MasterPageFile="~/Budget/Site.master" AutoEventWireup="false" CodeFile="ViewPR.aspx.vb" Inherits="Budget_ViewPR" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      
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

