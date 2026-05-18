<%@ Page Title="" Language="VB" MasterPageFile="~/Misc/site.master" AutoEventWireup="false" CodeFile="landbank.aspx.vb" Inherits="Misc_landbank" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
       <script type = "text/javascript">
            function PrintPanel() {
            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head><title>Mobile land bank Loan</title>');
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
     
      <div class="box box-success"  style="height:100%"> 
              <div class="box-header with-border">  
                <h3 class="box-title"><i class="fa  fa-credit-card"></i> Land bank mobile loan application</h3>
              </div>
          
              <div class="box-body">
               
                  <div class="pull-right ">
                      <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-flat" OnClientClick="return PrintPanel();" Width="150" runat="server"><i class="fa fa-print "></i> Print</asp:LinkButton>
                 <a href="Home.aspx"  class="btn btn-primary btn-flat"  runat="server"><i class="fa fa-chevron-circle-left  "></i> Back</a>

                  </div>
                  <p>This Informations are from your PDS only for Regular Employees.</p>
                  
                  <br />
              
                    <br />
                  <div class="col-md-12 ">
                      <asp:Panel ID="Panel1"  runat="server">
                           <br />

                          <div style="font-family:Arial; font-size:21px;"">

                         <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>


                              <h2>Land bank mobile loan</h2>
                           <br />
                          <table style="font-family:Arial; font-size:21px; padding:10px; border-spacing: 10px; border-collapse: separate;  " width="900px" >
                      <tr>
                          <td>Employee No.</td>
                         <td> <asp:Label ID="lblEmployeeNo" runat="server" Text=" "></asp:Label></td>
                      </tr>
                      <tr>
                          <td>First Name</td>
                         <td> <asp:Label ID="lblFirst" runat="server" Text=" "></asp:Label></td>
                      </tr>
                      <tr>
                          <td>Middle Name</td>
                         <td> <asp:Label ID="lblMiddle" runat="server" Text=" "></asp:Label></td>
                      </tr>
                      <tr>
                          <td>Last Name</td>
                         <td> <asp:Label ID="lbllast" runat="server" Text=" "></asp:Label></td>
                      </tr>
                      <tr>
                          <td>Mobile</td>
                         <td> <asp:Label ID="lblMobile" runat="server" Text=" "></asp:Label></td>
                      </tr>
                        <tr>
                          <td>Tin</td>
                         <td> <asp:Label ID="lbltin" runat="server" Text=" "></asp:Label></td>
                      </tr>
                        <tr>
                          <td>GSIS</td>
                         <td> <asp:Label ID="lblGsis" runat="server" Text=" "></asp:Label></td>
                      </tr>
                       <tr>
                          <td>Position</td>
                         <td> <asp:Label ID="lblPosition" runat="server" Text=" "></asp:Label></td>
                      </tr>
                       <tr>
                          <td>Date of Birth</td>
                         <td> <asp:Label ID="lblBirth" runat="server" Text=" "></asp:Label></td>
                      </tr>
                        <tr>
                          <td>Civil Status</td>
                         <td> <asp:Label ID="lblCivil" runat="server" Text=" "></asp:Label></td>
                      </tr>
                        <tr>
                          <td>Email</td>
                         <td> <asp:Label ID="lblEmail" runat="server" Text=" "></asp:Label></td>
                      </tr>
                       <tr>
                          <td>Present Address</td>
                         <td> <asp:Label ID="lblAddress" runat="server" Text=" "></asp:Label></td>
                      </tr>
                      <tr>
                          <td>Zip Code</td>
                         <td> <asp:Label ID="lblZip" runat="server" Text=" "></asp:Label></td>
                      </tr>
                      <tr>
                          <td>Years of Service</td>
                         <td> <asp:Label ID="lblYears" runat="server" Text=" "></asp:Label></td>
                      </tr>
                  </table>
                               </div>

                  </asp:Panel>
                  </div>
                  
           </div>

          </div>

        <asp:HiddenField ID="hfGuid" runat="server" />

</asp:Content>

