<%@ Page Language="VB" AutoEventWireup="false" CodeFile="PrintDisposition.aspx.vb" Inherits="Dotx_PrintDisposition" %>
 
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <script type="text/javascript" language="javascript">  
        window.print(); 
        window.onfocus = function() { window.close(); 
        window.resizeTo(screen.availWidth + (2 * offset), screen.availHeight + (2 * offset)); 
        }
      </script>
</head>
<body>
    <form id="form1" runat="server">
    <div  >

          <div style="   font-size:10pt; font-family:Trebuchet MS. Tahoma, Arial, Verdana;  " class="Rotate"   >
        <asp:Repeater ID="Repeater1"  OnItemDataBound="Repeater1_ItemDataBound"    runat="server">
            <ItemTemplate>
    <br />
 
               <div style=" page-break-after:always;  " >

                    <div style="font-family:Times New Roman, Verdana, Tahoma, Arial; font-weight:bold; text-align:center; font-size:12pt;     " >
                            ENVIRONMENTAL MANAGEMENT BUREAU 
                            <div style="padding:5px;">
                            DISPOSITION FORM
                                </div>
                            </div>
                     <br />

                   
                   <div style="text-align:right "  >
                       <asp:Panel ID="Panel1" runat="server"></asp:Panel>
                       <asp:Label ID="Label1" runat="server" Style="font-family:IDAutomationHC39M" Text='<%# Eval("TrackNumber")%>'></asp:Label>
                   </div>
                  <table width="100%" style="vertical-align:top; border:Solid 1px Black;   font-size:10pt; " cellpadding="3" cellspacing="0"  border="1">
                          <tr>
                             <td style=" border-right:Solid 1px Black; height:30px; vertical-align:top; ">Subject:</td>
                               <td style="vertical-align:top; "  colspan="3"  >
                                  <asp:Label ID="Subject" Font-Bold="true"   runat="server" Text='<%#Eval("Subject") %>'></asp:Label></td>
                           </tr>
                             <tr>
                                <td style="width:10%;" >Document Date:</td>
                                    <td style="width:25%;"  >
                                        <asp:Label ID="DocumentDate" Font-Bold="true"  runat="server" Text='<%# Eval("DocumentDate", "{0: MMM dd, yyyy}")%>'></asp:Label>
                                    </td>

                                    <td style="width:25%;" >
                                    Document No:  
                                    </td>
                                    <td style="width:25%;" >
                                        <asp:Label ID="DocumentNo"  Font-Bold="true"  runat="server" Text='<%# Eval("TrackNumber")%>'></asp:Label>
                                        </td>
                                </tr>


                                    <tr>
                                        <td style="width:15%;">To/For</td>
                                        <td >Remarks</td>
                                        <td style="width:10%;">From</td>
                                        <td style="width:10%;">Date</td>

                                    </tr>
                                <tr>
                                    <td colspan="4" style="height:6.5in; vertical-align :top;">
                                        <br />
                                        <table width="100%">
                                            <tr>
                                                <td><%#Eval("Office") %></td>
                                                <td><%#Eval("Remarks") %> - <%#Eval("FromOffice") %>  </td>
                                                 <td><%#Eval("RoutedDate") %></td>
                                            </tr>
                                        </table>  
                                    </td>
                                    
                                </tr>

                                    <tr>
                                        <td  style="vertical-align:top;  " colspan="4" >
                    
                        <table width="50%" cellspacing="0" cellpadding="0" >
                            <tr>
                                <td style=" font-weight:bold; " colspan="2" >Action Taken/Status</td>
                            </tr>
 
                            <tr>
                                <td>  A.  For approval/signature			  </td>
                                 <td>F.  For Compliance</td>
                            </tr>

                            <tr>
                                <td>    B.  For appropriate action			  
                        </td>
                                 <td>G. Please prepare reply</td>
                            </tr>

                            <tr>
                                <td>C.  For notation/comments			  </td>
                                <td>H. Please note and return</td>
                            </tr>
                            <tr>
                                <td>D.  For recommendation			  </td>
                                <td>I. Please file</td>
                            </tr>
                            <tr>
                                <td>  E.  For information			  
                        </td>
                                <td>J. RUSH/URGENT</td>
                            </tr>
                            <tr>
                                <td>
                                &nbsp;
                                </td>
                            </tr>

</table> 
    

                </td>
              
            </tr>
    </table>


                   </div>

           </ItemTemplate>
        </asp:Repeater>

              </div>

    
    </div>
    </form>
</body>
</html>
