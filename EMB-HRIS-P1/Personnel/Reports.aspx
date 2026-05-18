<%@ Page Title="Reporting" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Reports.aspx.vb" Inherits="Personnel_Reports" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     
   
      <section class="content">
           
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info">
                        <div class="box-header with-border"> 
                                <h4> <i class="fa  fa-file-o"></i> REPORTING </h4>
                           </div>

                            <div class="box-body pad table-responsive">
                            <p>Select a Type of Report and generate or print</p>
                            <br />
                            <asp:MultiView ID="MultiView1" runat="server">
                              
                                <%-- Report View --%>
                                <asp:View ID="View1" runat="server">

                                    <table width="100%" class="table table-bordered table-striped table-hover">
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="btnReportSize" Font-Size="Large"  runat="server">Employee Outfit Sizes</asp:LinkButton>
                                            </td>
                                             <td>
                                                 Get all Employees Outfit Sizes such as T-Shirts and Shoe Size.
                                             </td>
                                            </tr>
                                            <tr>
                                            <td>
                                                <asp:LinkButton ID="btnPermanentEmployees" Font-Size="Large"  runat="server">ALPHALIST OF PERMANENT EMPLOYEES</asp:LinkButton>
                                            </td>
                                             <td>
                                                 Get all Permanent Employees
                                             </td>

                                        </tr>
                                         
                                         
                                    </table>


                                </asp:View>


                                <%-- Employee Outfit --%>
                                   <asp:View ID="View2" runat="server">

                                       <div class="pull-right ">
                                           <table>
                                               <tr>
                                                   <td>
                                                       <asp:TextBox ID="txtSearch" CssClass="form-control"  placeholder="Search for Employee" runat="server"></asp:TextBox>
                                                   </td>
                                                   <td>
                                                       <asp:DropDownList ID="ddlOffice" CssClass="form-control"   runat="server"></asp:DropDownList>
                                                   </td>
                                                   <td><asp:LinkButton ID="btnPreview" data-toggle="tooltip" title="Click to See Preview" CssClass="btn btn-info  btn-flat"   runat="server"><i class="fa fa-eye"></i> Preview</asp:LinkButton></td>
                                                </tr>
                                           </table>
                                       </div>

                                       <asp:Label ID="lblReportType" Font-Size="Large"  runat="server" Text=""> </asp:Label>

                                      <br /><br />
                                       
                                     <asp:LinkButton ID="btnPrint" OnClientClick="return PrintPanel();" CssClass="btn btn-success  btn-flat" runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>

                                       <script type = "text/javascript">
                                            function PrintPanel() {
                                                var panel = document.getElementById("<%=PanelPrint.ClientID %>");
                                                var printWindow = window.open('', '', 'height=400,width=800');
                                                printWindow.document.write('<html><head><title>Employee Outfit size</title>');
                                                printWindow.document.write('</head><body>');
                                                printWindow.document.write(panel.innerHTML);
                                                printWindow.document.write('</body></html>');
                                                printWindow.document.close();
                                                setTimeout(function () {
                                                printWindow.print();
                                                }, 500);
                                                return false;
                                            }
                                        </script>

                                   <asp:Panel ID="PanelPrint" runat="server"> 
                                     
                                       <asp:GridView ID="GVPreview" CssClass="table table-bordered table-striped table-hover" Width="100%" runat="server">
                                       </asp:GridView>
                                          
                                           
                                     </asp:Panel>





                                       </asp:View>



                                    <asp:View ID="View3" runat="server">






                                    </asp:View>


                            </asp:MultiView>

                                </div>
                           
                        </div>
                    </div>
                </div>
            </section>
       

     <asp:HiddenField ID="AccessLevel" runat="server" />



</asp:Content>

