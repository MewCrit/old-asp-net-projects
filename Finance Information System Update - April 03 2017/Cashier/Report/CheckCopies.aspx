<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CheckCopies.aspx.vb" Inherits="Cashier_Report_CheckCopies" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

      <script type="text/javascript"   language="javascript">


          window.print();

          window.onfocus = function () {

              window.close();
              window.resizeTo(screen.availWidth + (2 * offset), screen.availHeight + (2 * offset));

          }
</script>

</head>
<body>
    <<form id="form1" runat="server">
    <div>
   
        
      <asp:Label ID="lblreportedby"  Visible="false"  Font-Bold="true"  runat="server" Text="Label"></asp:Label>
          
           <div style="margin-left:110px; margin-right:45px; font-size:10pt; font-family:Trebuchet MS. Tahoma, Arial, Verdana;  " class="Rotate"   >

        <asp:Repeater ID="Repeater1"   OnItemDataBound="Repeater1_ItemDataBound" runat="server">
            <ItemTemplate>
                <br />

                    <div style=" page-break-after:always; margin-top:28px;   " >

            <%-- Copy 1 --%>
                 
            <div   style=" page-break-after:always; margin-top:28px;   " >
                   <div style="margin-top:28px;   " >
             
                         <table width="100%">
                           <tr>
                               <td colspan="5">
                          <div style=" text-align:left; margin-right:60px;    " >
                            <%--  Account No.  <%#Eval("AccountNo")%> --%>
                                <table>
                                    <tr>
                                        <td>Pay to the Order of</td>
                                        <td>*** <%#UCase(Eval("Payee".ToUpper ))%> ***</td>
                                    </tr>
                                     <tr>
                                        <td>PESOS</td>
                                        <td>*** <asp:Label ID="lblAmount" runat="server" Text=' <%#Eval("RelAmount")%>' /> ***(<%#Eval("RelAmount","{0:N}")%>)</td>
                                    </tr>
                                </table>
                          </div>
                               </td>
                               <td colspan="5"> 
                                 <div style=" text-align:right; margin-right:60px;" dir="rtl" >
                                    <table >
                                        <tr>
                                            <td>Check No:</td><td><%#Eval("CheckNo")%></td>
                                        </tr>
                                        <tr>
                                            <td>Check Date:</td><td><%#Eval("RelesDate", "{0:MM/dd/yyyy}")%></td>
                                        </tr>

                                    </table>
                                </div>
                                 <div style="height:30px; margin-top:28px; text-align:right;    "  dir="rtl" >
                                        <table width="370px" border="1" cellspacing="0" cellpadding="0"      >
                                            <tr>
                                        <td style="width:100px; " >FundCode</td>                            
                                        <td style="width:100px; " >Agency</td>                            
                                        <td style="width:100px; " >Area</td>
                                        <td style="width:100px; " >Allotment</td>
                                            </tr>
                            
                                            <tr>
                                        <td style="width:100px; " >
                                            <asp:Label ID="lblFundCode" runat="server" Text=' <%#Eval("FundCode")%>'></asp:Label>
                                           </td>                            
                                        <td style="width:100px; " ><%#Eval("AgencyCode")%></td>                            
                                        <td style="width:100px; " ><%#Eval("AreaCode")%></td>
                                        <td style="width:100px; " > <%#Eval("obj")%></td>
                                            </tr>
                                        </table>

                        </div>
                                    
                              </td>
                           </tr>
                              
                       </table> 
                     </div> 
                 
                     <div style="margin-top:40px; border-bottom:Dashed 1px Black;   " class="pull-right" >
                        <table>
                            <tr>
                                <td   style="text-align:right; width:470px;  " ><asp:Label ID="lblLeft" runat="server" Text="Label"></asp:Label></td>
                                 <td style="text-align:right; width:350px;  " > <asp:Label ID="lblRight" runat="server" Text="Label"></asp:Label></td>

                            </tr>
                            <tr>
                                <td  style="text-align:right; " ><asp:Label ID="lblDesignationLeft" runat="server" Text="Label"></asp:Label></td>
                                <td  style="text-align:right; " ><asp:Label ID="lblDesignationRight" runat="server" Text="Label"></asp:Label></td>

                            </tr>

                        </table>
                        
            </div>
                    <br />
              </div>

           <%-- Copy 2 --%>

             <div   style=" page-break-after:always; margin-top:28px;   " >
                   <div style="margin-top:28px;   " >
             
                         <table width="100%">
                           <tr>
                               <td colspan="5">
                          <div style=" text-align:left; margin-right:60px;    " >
                           <%--   Account No.  <%#Eval("AccountNo")%> --%>
                                <table>
                                    <tr>
                                        <td>Pay to the Order of</td>
                                        <td>*** <%#UCase(Eval("Payee".ToUpper ))%> ***</td>
                                    </tr>
                                     <tr>
                                        <td>PESOS</td>
                                        <td>*** <asp:Label ID="lblAmount2" runat="server" Text=' <%#Eval("RelAmount")%>' /> ***(<%#Eval("RelAmount","{0:N}")%>)</td>
                                    </tr>
                                </table>
                          </div>
                               </td>
                               <td colspan="5"> 
                                 <div style=" text-align:right; margin-right:60px;" dir="rtl" >
                                    <table >
                                        <tr>
                                            <td>Check No:</td><td><%#Eval("CheckNo")%></td>
                                        </tr>
                                        <tr>
                                            <td>Check Date:</td><td><%#Eval("RelesDate", "{0:MM/dd/yyyy}")%></td>
                                        </tr>

                                    </table>
                                </div>
                                 <div style="height:30px; margin-top:28px; text-align:right;    "  dir="rtl" >
                                        <table width="370px" border="1" cellspacing="0" cellpadding="0"      >
                                            <tr>
                                        <td style="width:100px; " >FundCode</td>                            
                                        <td style="width:100px; " >Agency</td>                            
                                        <td style="width:100px; " >Area</td>
                                        <td style="width:100px; " >Allotment</td>
                                            </tr>
                            
                                            <tr>
                                        <td style="width:100px; " >
                                            <asp:Label ID="lblFundCode2" runat="server" Text=' <%#Eval("FundCode")%>'></asp:Label>
                                           </td>                            
                                        <td style="width:100px; " ><%#Eval("AgencyCode")%></td>                            
                                        <td style="width:100px; " ><%#Eval("AreaCode")%></td>
                                        <td style="width:100px; " > <%#Eval("obj")%></td>
                                            </tr>
                                        </table>

                        </div>
                                    
                              </td>
                           </tr>
                              
                       </table> 
                     </div> 
                 
                     <div style="margin-top:40px; border-bottom:Dashed 1px Black;   " class="pull-right" >
                        <table>
                            <tr>
                                <td   style="text-align:right; width:470px;  " ><asp:Label ID="lbleft2" runat="server" Text="Label"></asp:Label></td>
                                 <td style="text-align:right; width:350px;  " > <asp:Label ID="lblRight2" runat="server" Text="Label"></asp:Label></td>

                            </tr>
                            <tr>
                                <td  style="text-align:right; " ><asp:Label ID="lblDesignationLeft2" runat="server" Text="Label"></asp:Label></td>
                                <td  style="text-align:right; " ><asp:Label ID="lblDesignationRight2" runat="server" Text="Label"></asp:Label></td>

                            </tr>

                        </table>
                        
            </div>
                    <br />
              </div>


            <%-- Copy 3 --%>
             <div   style=" page-break-after:always; margin-top:28px;   " >
                   <div style="margin-top:28px;   " >
             
                         <table width="100%">
                           <tr>
                               <td colspan="5">
                          <div style=" text-align:left; margin-right:60px;    " >
                             <%-- Account No.  <%#Eval("AccountNo")%> --%>
                                <table>
                                    <tr>
                                        <td>Pay to the Order of</td>
                                        <td>*** <%#UCase(Eval("Payee".ToUpper ))%> ***</td>
                                    </tr>
                                     <tr>
                                        <td>PESOS</td>
                                        <td>*** <asp:Label ID="lblAmount3" runat="server" Text=' <%#Eval("RelAmount")%>' /> ***(<%#Eval("RelAmount","{0:N}")%>)</td>
                                    </tr>
                                </table>
                          </div>
                               </td>
                               <td colspan="5"> 
                                 <div style=" text-align:right; margin-right:60px;" dir="rtl" >
                                    <table >
                                        <tr>
                                            <td>Check No:</td><td><%#Eval("CheckNo")%></td>
                                        </tr>
                                        <tr>
                                            <td>Check Date:</td><td><%#Eval("RelesDate", "{0:MM/dd/yyyy}")%></td>
                                        </tr>

                                    </table>
                                </div>
                                 <div style="height:30px; margin-top:28px; text-align:right;    "  dir="rtl" >
                                        <table width="370px" border="1" cellspacing="0" cellpadding="0"      >
                                            <tr>
                                        <td style="width:100px; " >FundCode</td>                            
                                        <td style="width:100px; " >Agency</td>                            
                                        <td style="width:100px; " >Area</td>
                                        <td style="width:100px; " >Allotment</td>
                                            </tr>
                            
                                            <tr>
                                        <td style="width:100px; " >
                                            <asp:Label ID="lblFundCode3" runat="server" Text=' <%#Eval("FundCode")%>'></asp:Label>
                                           </td>                            
                                        <td style="width:100px; " ><%#Eval("AgencyCode")%></td>                            
                                        <td style="width:100px; " ><%#Eval("AreaCode")%></td>
                                         <td style="width:100px; " > <%#Eval("obj")%></td>
                                            </tr>
                                        </table>

                        </div>
                                    
                              </td>
                           </tr>
                              
                       </table> 
                     </div> 
                 
                     <div style="margin-top:40px; border-bottom:Dashed 1px Black;    " class="pull-right" >
                        <table>
                            <tr>
                                <td   style="text-align:right; width:470px;  " ><asp:Label ID="lbleft3" runat="server" Text="Label"></asp:Label></td>
                                 <td style="text-align:right; width:350px;  " > <asp:Label ID="lblRight3" runat="server" Text="Label"></asp:Label></td>

                            </tr>
                            <tr>
                                <td  style="text-align:right; " ><asp:Label ID="lblDesignationLeft3" runat="server" Text="Label"></asp:Label></td>
                                <td  style="text-align:right; " ><asp:Label ID="lblDesignationRight3" runat="server" Text="Label"></asp:Label></td>

                            </tr>

                        </table>
                        
            </div>
                    <br />
              </div>
                         
                        
                         </div> 
            </ItemTemplate>
             
        </asp:Repeater>
    </div>
    </div> 
        <%-- Hidden Values --%>

     <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" style="display:none"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Modulz" runat="server" Visible="false"></asp:Label>


    </form>
</body>
</html>
