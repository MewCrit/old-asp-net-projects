<%@ Page Title="Personel Data Sheet" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" MaintainScrollPositionOnPostback="true" EnableEventValidation="false"      CodeFile="PDS.aspx.vb" Inherits="Personnel_PDS" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    
      
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <%-- Hidden Values --%> 
    <asp:Label ID="lblPDSguid" CssClass="hidden " runat="server" Text="Label"></asp:Label> 
    <%-- / Hidden Values --%> 

    <div style="text-align:center ">
          <h3><b>PERSONAL DATA SHEET</b> </h3> 
    </div> 
           <section class="content">
               <div class="pull-left ">
              <b>PDS Version:</b> <asp:Label ID="PDSVersion" ForeColor="Blue" Font-Size="Medium"  runat="server" Text=""></asp:Label>
               </div>

                <div class="pull-right">
                     <asp:LinkButton ID="btnFinalizePDS" CssClass="btn hidden btn-primary btn-flat" Width="150" runat="server"><i class="fa  fa-upload"></i>&nbsp; Upload</asp:LinkButton>
                     <asp:LinkButton ID="btnPrintPDS" CssClass="btn btn-success btn-flat" Width="150" runat="server"><i class="fa fa-print"></i>&nbsp; Print</asp:LinkButton>

              </div> 
            <div class="row">
                
                <div class="col-md-12">
                    <div class="box">
                        

       <div class="box-header with-border ">
            <p><label style="color:red">WARNING</label>: Any misrepresentation made in the Personal Data Sheet and the Work Experience Sheet shall cause the filing of administrative/criminal case/s against the person concerned. READ THE ATTACHED GUIDE TO FILLING OUT THE PERSONAL DATA SHEET (PDS) BEFORE ACCOMPLISHING THE PDS FORM. </p>
        <p>   <label style="color:blue">Notes</label>: If you see a <i class="fa fa-close"></i> meaning it is not required. if you see an <i class="fa fa-exclamation " style="color:red"></i> it means it is required. if you have current EDUCATION, TRAINING ETC.. leave a date blank it will automatically be PRESENT. </p>
         <div class="pull-right ">



             <table>
                 <tr>
                     <td> Go To&nbsp;&nbsp;<i class="fa fa-chevron-circle-right "></i>&nbsp;&nbsp;</td>
                     <td> 
                    <asp:DropDownList ID="ddlMenu" AutoPostBack="true" Width="350px" Font-Size="Medium" ForeColor="Blue"   CssClass="form-control" runat="server">
                             <asp:ListItem >Basic Information</asp:ListItem>
                             <asp:ListItem >Family</asp:ListItem>
                             <asp:ListItem >Education</asp:ListItem>
                             <asp:ListItem >Eligibility</asp:ListItem>
                             <asp:ListItem >Work Experience</asp:ListItem>
                             <asp:ListItem >Trainings</asp:ListItem>
                             <asp:ListItem >Other Information</asp:ListItem>
                             <asp:ListItem >Reference / Government IDs</asp:ListItem>
                             <asp:ListItem >Attachments</asp:ListItem> 
                         </asp:DropDownList>

                     </td>
                 </tr>
             </table>

           
            
             
              </div>
                        <br />  
                        <hr />
                    
          
              <asp:MultiView ID="MultiView1" runat="server">

          <%-- ********************************************* PERSONAL INFORMATION ********************************************* --%>
                
                    <asp:View ID="View1" runat="server">
                             
                            <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; I. PERSONAL INFORMATION 
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1">Surname <asp:RequiredFieldValidator id="r1" runat="server"  ControlToValidate="Surname"  ValidationGroup="Basic"  Display="Dynamic"   ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
                                      </td>
                                    <td colspan="10"> <asp:TextBox ID="Surname" CssClass="form-control"  ValidateRequestMode="Enabled"  runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1">First name <asp:RequiredFieldValidator id="r2" runat="server"  ControlToValidate="Firstname"  ValidationGroup="Basic"   Display="Dynamic"  ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
                                    </td>
                                    <td colspan="4"> <asp:TextBox ID="Firstname" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                    <td colspan="1">Extension Name</td>
                                    <td colspan="4"> <asp:TextBox ID="Extensioname" placeholder="eg: Sr. JR."  CssClass="form-control" runat="server"></asp:TextBox>
                                                                       </td>
                                </tr>
                                <tr>
                                    
                                    <td colspan="1">Middle name <asp:RequiredFieldValidator id="r3" runat="server"  ControlToValidate="Middlename"  ValidationGroup="Basic"   Display="Dynamic"  ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
                                        </td>
                                    <td colspan="4"> <asp:TextBox ID="Middlename" CssClass="form-control" runat="server"></asp:TextBox>
                                    </td>
                                      <td colspan="1"><i class="fa fa-close"></i> Title</td><td colspan="4"> <asp:TextBox ID="Titles" placeholder="eg: Egnr, Atty, Doctor, etc...." CssClass="form-control" runat="server"></asp:TextBox></td>
                                </tr>   
                                <tr>
                                    <td colspan="1">Citizenship</td><td colspan="8" style="font-size:14px"> <asp:CheckBox ID="isFilipino"  class="flat-red"   Text="Filipino" runat="server" />&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="isDual"   Text="Dual Citizenship" runat="server" />&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="isBirth"   Text="by Birth" runat="server" />&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="isNaturralized"   Text="by Naturalization" runat="server" />&nbsp;&nbsp;&nbsp;</td>
                                    <td colspan="1">Indicate Country   <asp:DropDownList ID="Countries" CssClass="form-control "   runat="server"></asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td colspan="1">Date of Birth <asp:RequiredFieldValidator id="r8" runat="server"  ControlToValidate="DateofBirth"  ValidationGroup="Basic"   Display="Dynamic"  ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
                                        </td> <td colspan="4"> <asp:TextBox ID="DateofBirth" AutoComplete="Off" CssClass="form-control" placeholder="Follow Date Format: MM/dd/yyyy" data-date="#date1" runat="server"></asp:TextBox>    
                                                           <asp:CalendarExtender ID="c1" PopupButtonID="DateofBirth"  PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="DateofBirth" Format="MM/dd/yyyy">
                                                            </asp:CalendarExtender> 

                                              </td>

                                    <td colspan="1">Sex / Gender</td>  <td colspan="4">     <asp:RadioButton ID="isMale" GroupName="Gender" ForeColor="#3366ff" Font-Bold="true"  Text="Male" runat="server" /> &nbsp;&nbsp;<asp:RadioButton ID="isFemale"  Font-Bold="true" ForeColor="#ff33cc" GroupName="Gender" Text="Female" runat="server" /> </td>
                                </tr>
                                <tr>
                                     <td colspan="1" >Place of Birth <asp:RequiredFieldValidator id="r9" runat="server"  ControlToValidate="BirthPlace"  ValidationGroup="Basic"   Display="Dynamic"  ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator></td> <td colspan="4" > <asp:TextBox ID="BirthPlace" CssClass="form-control"   runat="server"></asp:TextBox>    
                                                           </td>
                                </tr>
                                <tr>
                                    <td colspan="1">Civil Status</td><td  colspan="10">  
                                        <table width="60%">
                                            <tr>
                                                <td><asp:RadioButton ID="isSingle" GroupName="Status" Text="Single"   runat="server" /></td>
                                                <td><asp:RadioButton ID="isMarried" GroupName="Status" Text="Married"  runat="server" /></td>
                                                <td><asp:RadioButton ID="isWidowed" GroupName="Status" Text="Widowed" runat="server" /></td>
                                                <td><asp:RadioButton ID="isSeparated" GroupName="Status" Text="Separated" runat="server" /></td>
                                                <td><asp:RadioButton ID="isOthers" GroupName="Status" Text="Others" runat="server" /></td>
                                                <td><asp:Label ID="OthersRemark" Enabled="false"   placeholder="If other type here" runat="server"></asp:Label></td>

                                             </tr>
                                        </table>
                                     </td>
                                </tr>
                                <tr>
                                    <td colspan="1"><i class="fa fa-close"></i>  Religion   </td><td colspan="4">
                                        <asp:DropDownList ID="Religions" CssClass="form-control "  runat="server"> 
                                             </asp:DropDownList>
                                                                 </td>
                                      <td colspan="1"><i class="fa fa-close"></i> <%--Political Beliefs / Ideology--%> Ethinicity </td><td colspan="4">
                                         <asp:DropDownList ID="Ethnicity" CssClass="form-control "  runat="server" /> 

                                          <asp:TextBox ID="Political" CssClass="hidden form-control " placeholder="eg: Democratic, Federalism, Communism" runat="server">  </asp:TextBox>
                                                                 </td>

                                </tr>
                                <tr>
                                    <td colspan="12"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="5" style="background-color:#95a5a6; color:#ffffff"> <i class="fa fa-home"></i>  RESIDENTIAL ADDRESS</td>
                                    <td colspan="6" style="background-color:#95a5a6; color:#ffffff"><i class="fa fa-home"></i> PERMANENT ADDRESS</td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                        <table width="100%" style="font-size:13px" >
                                          
                                            <tr>
                                                <td>House/Block/Lot No.</td>  <td> <asp:TextBox ID="ResidentialLotNo" CssClass="form-control " runat="server"></asp:TextBox> </td>
                                            </tr>
                                            <tr>
                                                <td>Street</td>
                                                <td><asp:TextBox ID="ResidentialStreet" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                 <td>Subdivision/Village</td>
                                                <td><asp:TextBox ID="ResidentialSubdivision" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                  <td>Barangay</td>
                                                <td><asp:TextBox ID="ResidentialBarangay" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr> 
                                                 <td>City/Municipality</td>
                                                <td> <asp:DropDownList ID="ResidentialCity" CssClass="form-control " runat="server"></asp:DropDownList></td>
                                                
                                            </tr>
                                              <tr>
                                                  <td>Province</td>
                                                <td><asp:TextBox ID="ResidentialProvince" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                             <tr> 
                                                 <td>ZipCode</td>
                                                <td><asp:TextBox ID="ResidentialZipCode" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr> 
                                                 <td>Latitude</td>
                                                <td><asp:TextBox ID="ResidentialLatitude" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                              <tr> 
                                                 <td>Longitude</td>
                                                <td><asp:TextBox ID="ResidentialLongitude" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>  
                                                </td>
                                                <td>
                                                    <br />
                                                    <div class="pull-right ">
                                                        <asp:LinkButton ID="btnResidentialMap" CssClass="btn btn-sm btn-success" runat="server"><i class="fa fa-map-marker"></i> Residential Map</asp:LinkButton>

                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td colspan="6"> 
                                          <table width="100%" style="font-size:13px" >
                                          
                                            <tr>
                                                <td>House/Block/Lot No.</td>  <td> <asp:TextBox ID="PermanentLotNo" CssClass="form-control " runat="server"></asp:TextBox> </td>
                                            </tr>
                                            <tr>
                                                <td>Street</td>
                                                <td><asp:TextBox ID="PermanentStreet" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                 <td>Subdivision/Village</td>
                                                <td><asp:TextBox ID="PermanentSubdivision" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                  <td>Barangay</td>
                                                <td><asp:TextBox ID="PermanentBarangay" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr> 
                                                 <td>City/Municipality</td>
                                                <td><asp:DropDownList ID="PermanentCity" CssClass="form-control " runat="server"></asp:DropDownList></td>
                                            </tr>
                                               <tr>
                                                  <td>Province</td>
                                                <td><asp:TextBox ID="PermanentProvince" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                                <tr> 
                                                 <td>ZipCode</td>
                                                <td><asp:TextBox ID="PermanentZipCode" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                               <tr> 
                                                 <td>Latitude</td>
                                                <td><asp:TextBox ID="PermanentLatitude" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                              <tr> 
                                                 <td>Longitude</td>
                                                <td><asp:TextBox ID="PermanentLongitude" CssClass="form-control " runat="server"></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td>  
                                                </td>
                                                <td>
                                                    <br />
                                                    <div class="pull-right ">
                                                        <asp:LinkButton ID="btnPermanentMap" CssClass="btn btn-sm btn-success" runat="server"><i class="fa fa-map-marker"></i> Permanent Map</asp:LinkButton>

                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                      
                                </tr>
                                <tr>
                                    <td colspan="12">
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; color:#ffffff">Others</td>
                                </tr>
                                <tr>
                                    <td colspan="1">Height (m) </td>
                                    <td colspan="3">
                                           <div class="input-group">
                                         <asp:TextBox ID="Height" placeholder="in Meters" CssClass="form-control " runat="server"></asp:TextBox>  
                                               <span class="input-group-addon">
                                                     <script type="text/javascript" >
                                                             function ToMeter() {
                                                                 var meter = $("#<%=Height.ClientID%>").val();  
                                                                 var com = (meter /3.2808)
                                                                 $("#<%=Height.ClientID%>").val(com.toFixed(2));  
                                                                return false;
                                                            }
                                                                 </script>
                                                       <button id="btnMeter"  class="btn btn-primary btn-xs" data-toggle="tooltip" title="Compute Feet to Meter" onclick="ToMeter(); return false;"  ><i class="fa fa-calculator"></i></button>
<%--                                                   <asp:LinkButton ID="btnMeter" CssClass="btn btn-primary btn-xs"  OnClientClick="javascript:ToMeter(); return false;"  data-toggle="tooltip" title="Compute feet to meters" runat="server"><i class="fa fa-calculator"></i></asp:LinkButton>--%>
                                               </span>
                                               </div>
                                    </td>
                                    <td colspan="1  ">Weight (kg)</td>
                                    <td colspan="3"> 
                                           <div class="input-group">
                                         <asp:TextBox ID="Weight" placeholder="in kilograms" CssClass="form-control " runat="server"></asp:TextBox>  
                                               <span class="input-group-addon">
                                                     <script type="text/javascript" >
                                                             function ToKG() {
                                                                 var kg = $("#<%=Weight.ClientID%>").val();  
                                                                 var com = (kg * 0.45359237)
                                                                 $("#<%=Weight.ClientID%>").val(Math.round(com).toFixed(2));  
                                                                return false;
                                                            }
                                                                 </script>
                                                   <button id="btnKilograms" onclick="ToKG();  return false;" class="btn btn-primary btn-xs" data-toggle="tooltip" title="Compute pounds to kilograms"  ><i class="fa fa-calculator"></i></button>
<%--                                                   <asp:LinkButton ID="btnKilograms" CssClass="btn btn-primary btn-xs hidden" data-toggle="tooltip" OnClientClick="javascript:ToKG(); return false;" title="Compute pounds to kilograms" runat="server"><i class="fa fa-calculator"></i></asp:LinkButton>--%>
                                               </span>
                                               </div>
                                        </td>
                                      <td colspan="1">BloodType</td>
                                    <td colspan="3"> <asp:DropDownList ID="BloodType" CssClass="form-control "  runat="server">
                                                        <asp:ListItem  Value="O">Type  O </asp:ListItem>
                                                        <asp:ListItem Value="O-">Type  O-</asp:ListItem>
                                                        <asp:ListItem Value="A+">Type  A+</asp:ListItem>
                                                        <asp:ListItem Value="A-">Type  A-</asp:ListItem>
                                                        <asp:ListItem Value="B+">Type  B+</asp:ListItem>
                                                        <asp:ListItem Value="B-">Type  B-</asp:ListItem>
                                                        <asp:ListItem Value="AB+">Type  AB+</asp:ListItem>
                                                        <asp:ListItem Value="AB-">Type  AB-</asp:ListItem>
                                             </asp:DropDownList></td>
                                    
                                  
                                     </tr>
                                <tr>
                                      <td colspan="1"><i class="fa fa-close"></i> Shirt Size </td>
                                    <td colspan="3"><asp:DropDownList ID="ShirtSize" CssClass="form-control "  runat="server">
                                                        <asp:ListItem   > </asp:ListItem>
                                                        <asp:ListItem  Value="XXXS">&nbsp;XXXS - Triple Extra Small</asp:ListItem>
                                                        <asp:ListItem Value="XXS">&nbsp;&nbsp;XXS - Double Extra Small</asp:ListItem>
                                                        <asp:ListItem Value="XS">&nbsp;&nbsp;XS - Extra Small</asp:ListItem>
                                                        <asp:ListItem Value="S">&nbsp;&nbsp;S - Small</asp:ListItem>
                                                        <asp:ListItem Value="M">&nbsp;&nbsp;M - Medium</asp:ListItem>
                                                        <asp:ListItem Value="L">&nbsp;&nbsp;L - Large</asp:ListItem>
                                                        <asp:ListItem Value="XL">&nbsp;&nbsp;XL - Extra Large</asp:ListItem>
                                                        <asp:ListItem Value="XXL">&nbsp;&nbsp;XXL - Double Extra Large</asp:ListItem>
                                                        <asp:ListItem Value="XXXL">&nbsp;&nbsp;XXXL - Triple Extra Large</asp:ListItem>
                                             </asp:DropDownList>
                                        </td>
                                        <td colspan="1"><i class="fa fa-close"></i> Shoe Size <small>(US Size)</small></td>
                                    <td colspan="3"><asp:DropDownList ID="ShoeSize" CssClass="form-control "  runat="server">
                                                            <asp:ListItem  Value="0" >0</asp:ListItem>
                                                            <asp:ListItem  Value="4" >&nbsp; 4</asp:ListItem>
                                                            <asp:ListItem   Value="4.5"> &nbsp;4.5</asp:ListItem>
                                                           <asp:ListItem   Value="5"> &nbsp;5</asp:ListItem>
                                                           <asp:ListItem  Value="5.5" >&nbsp;5.5</asp:ListItem>
                                                           <asp:ListItem   Value="6">&nbsp;6</asp:ListItem>
                                                           <asp:ListItem Value="6.5"  >&nbsp;6.5</asp:ListItem>
                                                           <asp:ListItem  Value="7" >&nbsp;7 </asp:ListItem>
                                                           <asp:ListItem Value="7.5"  >&nbsp;7.5  </asp:ListItem>
                                                           <asp:ListItem  Value="8" >&nbsp;8 </asp:ListItem>
                                                           <asp:ListItem  Value="8.5" >&nbsp;8.5 </asp:ListItem>
                                                           <asp:ListItem  Value="9" >&nbsp;9 </asp:ListItem>
                                                           <asp:ListItem  Value="9.5" >&nbsp;9.5</asp:ListItem>
                                                           <asp:ListItem   >&nbsp;10</asp:ListItem>
                                                           <asp:ListItem  Value="10" >&nbsp;10.5</asp:ListItem>
                                                           <asp:ListItem  Value="11" >&nbsp;11</asp:ListItem>
                                                        <asp:ListItem  Value="11.5" >&nbsp;11.5</asp:ListItem>
                                                        <asp:ListItem Value="12"  >&nbsp;12</asp:ListItem>
                                                        <asp:ListItem Value="12.5"  >&nbsp;12.5</asp:ListItem>
                                                        <asp:ListItem Value="13"  >&nbsp;13</asp:ListItem>
                                                       <asp:ListItem Value="13.5"  >&nbsp;13.5</asp:ListItem>
                                                    <asp:ListItem  Value="14" >&nbsp;14</asp:ListItem> 
                                             </asp:DropDownList>
                                        </td>
                                      <td colspan="1" class="hidden"><i class="fa fa-close"></i> Pick a Color </td>
                                     <td colspan="3" class="hidden"><asp:DropDownList ID="Colors" CssClass="form-control "  runat="server">
                                                            <asp:ListItem > </asp:ListItem>
                                                            <asp:ListItem >Red</asp:ListItem> 
                                                            <asp:ListItem >Blue</asp:ListItem>
                                                            <asp:ListItem >Green</asp:ListItem> 
                                                            <asp:ListItem >Yelow</asp:ListItem>
                                                            <asp:ListItem >Violet</asp:ListItem>
                                                            <asp:ListItem >Orange</asp:ListItem> 
                                                            <asp:ListItem >Pink</asp:ListItem> 
                                                            <asp:ListItem >Gray</asp:ListItem> 
                                                            <asp:ListItem >Brown</asp:ListItem> 
                                                            <asp:ListItem >White</asp:ListItem> 
                                                            <asp:ListItem >Black</asp:ListItem> 
                                                        </asp:DropDownList>
                                        </td>

                                </tr>
                                <tr>
                                    <td colspan="12"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; color:#ffffff">
                                        ID's / Identification Numbers
                                    </td>
                                </tr>
                                            
                                <tr>
                                    <td colspan="1">GSIS </td>
                                    <td colspan="3"> <asp:TextBox ID="GSISNo"  CssClass="form-control " runat="server"></asp:TextBox>   </td>
                                    <td colspan="1  ">Pag IBIG</td>
                                    <td colspan="3"> <asp:TextBox ID="PagIBIGNo"   CssClass="form-control "  runat="server"></asp:TextBox> </td>
                                     <td colspan="1">Phil Health</td>
                                    <td colspan="3"> <asp:TextBox ID="PhilhealthNo"   CssClass="form-control " runat="server"></asp:TextBox> </td>
                                    
                                    </tr>
                                <tr>
                                    <td colspan="1"> SSS   </td>
                                    <td colspan="3"> <asp:TextBox ID="SSSNo"  CssClass="form-control " runat="server"></asp:TextBox>   </td>
                                    <td colspan="1  ">Tin  </td>
                                    <td colspan="3"> <asp:TextBox ID="TinNo"  CssClass="form-control "  runat="server"></asp:TextBox> </td>
                                     <td colspan="1">Employee/Agency No.</td>
                                    <td colspan="3"> <asp:TextBox ID="AgencyNo"  CssClass="form-control "   runat="server"></asp:TextBox> </td>
                                    
                                    </tr>
                                   <tr>
                                    <td colspan="11"><br /></td>
                                </tr>
                                    <tr>
                                    <td colspan="12" style="background-color:#95a5a6; color:#ffffff">
                                      <i class="fa  fa-mobile"></i> Contacts
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"> Phone</td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-phone"></i></span>
                                        <asp:TextBox ID="PhoneContact" CssClass="form-control " placeholder="Land Line No." runat="server"></asp:TextBox> 
                                              </div>
                                    </td>
                                     <td  colspan="1"> Mobile</td>
                                    <td  colspan="3">
                                         <div class="input-group">
                                           <span class="input-group-addon"> +63 </span>
                                      <asp:TextBox ID="Mobile" CssClass="form-control " placeholder="9xxxxxxxx" runat="server"></asp:TextBox> 
                                            <asp:RegularExpressionValidator ID="rv1"  Display="Dynamic"  runat="server"  ValidationGroup="Basic"   ControlToValidate="Mobile" ErrorMessage="*Phone Number must have ten digits" ForeColor="Red"  ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator> 
                                              </div>  
                                    </td>
                                     <td colspan="1"> Email</td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                        <asp:TextBox ID="Email" CssClass="form-control " placeholder="sample@gmail.com" runat="server"></asp:TextBox> 
                                            <asp:RegularExpressionValidator ID="rv2"  Display="Dynamic"  runat="server"  ValidationGroup="Basic"   ControlToValidate="Email" ErrorMessage="*Enter a valid Email Address" ForeColor="Red"  ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator> 
    
                                          </div>
                                    </td>
                                </tr>
                               <tr>
                                    <td colspan="11"><br /></td>
                                </tr>
                               
                             
                          </table>
                        <%--<table width="100%" class="table table-bordered">
                             <tr >
                                 <td colspan="12" style="background-color:#95a5a6; font-size:17px; padding:1px;   color:#ffffff;">
                                     &nbsp;&nbsp;<i class="fa fa-black-tie"></i> Provide your current work position.
                                 </td>
                              </tr> 
                                <tr>
                                     <td colspan="12">
                                         
                                         Plantilla <small>(Write Full title not the abbreviation)</small> <asp:RequiredFieldValidator id="r4" runat="server"  ControlToValidate="Plantilla"  ValidationGroup="Basic"   Display="Dynamic"   ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>

                                         <asp:TextBox ID="Plantilla" CssClass="form-control" placeholder="Position" runat="server"></asp:TextBox>  

                                     </td>
                                </tr>
                              <tr>
                                 
                                  <td colspan="3">Item No.  <asp:TextBox ID="ItemNo" CssClass="form-control" placeholder="For Regular Positions" runat="server"></asp:TextBox>
                                      
                                  </td>
                                  <td colspan="3">Salary Grade  <asp:RequiredFieldValidator id="r5" runat="server"  ControlToValidate="SalaryGrade"  ValidationGroup="Basic"   Display="Dynamic"  ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator> <asp:DropDownList ID="SalaryGrade" CssClass="form-control " runat="server">
                                                        <asp:ListItem>0</asp:ListItem>
                                                        <asp:ListItem>1</asp:ListItem>
                                                        <asp:ListItem>2</asp:ListItem>
                                                        <asp:ListItem>3</asp:ListItem>
                                                        <asp:ListItem>4</asp:ListItem>
                                                        <asp:ListItem>5</asp:ListItem>
                                                        <asp:ListItem>6</asp:ListItem>
                                                        <asp:ListItem>7</asp:ListItem>
                                                        <asp:ListItem>8</asp:ListItem>
                                                        <asp:ListItem>9</asp:ListItem>
                                                        <asp:ListItem>10</asp:ListItem>
                                                        <asp:ListItem>11</asp:ListItem>
                                                        <asp:ListItem>12</asp:ListItem>
                                                        <asp:ListItem>13</asp:ListItem>
                                                        <asp:ListItem>14</asp:ListItem>
                                                        <asp:ListItem>15</asp:ListItem>
                                                        <asp:ListItem>16</asp:ListItem>
                                                        <asp:ListItem>17</asp:ListItem>
                                                        <asp:ListItem>18</asp:ListItem>
                                                        <asp:ListItem>19</asp:ListItem>
                                                        <asp:ListItem>20</asp:ListItem>
                                                         <asp:ListItem>21</asp:ListItem>
                                                        <asp:ListItem>22</asp:ListItem>
                                                        <asp:ListItem>23</asp:ListItem>
                                                        <asp:ListItem>24</asp:ListItem>
                                                        <asp:ListItem>25</asp:ListItem>
                                                        <asp:ListItem>26</asp:ListItem>
                                                        <asp:ListItem>27</asp:ListItem>
                                                        <asp:ListItem>28</asp:ListItem>
                                                        <asp:ListItem>29</asp:ListItem>
                                                        <asp:ListItem>30</asp:ListItem>
                                                        <asp:ListItem>31</asp:ListItem>
                                                       <asp:ListItem>32</asp:ListItem>
                                                       <asp:ListItem>33</asp:ListItem>
                                                   </asp:DropDownList>

                                      <small>(Regular & Contractual equivalent salary to Regular Positions)</small> 

                                  </td>
                                  <td colspan="3">Home Unit: <asp:RequiredFieldValidator id="r6" runat="server"  ControlToValidate="Office"  ValidationGroup="Basic"   Display="Dynamic"  ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
 <asp:DropDownList ID="Office" CssClass="form-control " runat="server"></asp:DropDownList>
                                  </td>
                                   <td  colspan="3">
                                      Appointment <asp:RequiredFieldValidator id="r7" runat="server"  ControlToValidate="Appointment"  ValidationGroup="Basic"   Display="Dynamic" ForeColor="red"><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>

                                      <asp:DropDownList ID="Appointment" CssClass="form-control " runat="server">
                                           <asp:ListItem></asp:ListItem>
                                          <asp:ListItem>Regular</asp:ListItem>
                                          <asp:ListItem>Contractual</asp:ListItem>
                                      </asp:DropDownList>
                                  </td>
                                   </tr>
                                
                        </table>--%>
                          
                <br />        
                      
                             <div  style="text-align:center ">
                                        <asp:LinkButton ID="btnSaveBasicInfo" Width="200" CssClass="btn btn-primary btn-flat btn-lg" ValidationGroup="Basic" runat="server"><i class="fa fa-save"></i> Save</asp:LinkButton>

                                        </div>
                  </asp:View>           
          
         <%-- ********************************************* PERSONAL INFORMATION *********************************************--%>
                   
                   
                   
                   

         <%-- ********************************************* Family ********************************************* --%>
                  
                   <asp:View ID="View2" runat="server">

                       <br />
                       <div class="pull-right ">
                           <table>
                               <tr>
                                   <td> <asp:LinkButton ID="btnFamilyView" Width="150" CssClass="btn btn-info btn-flat" runat="server">Parents</asp:LinkButton></td>
                                   <td> <asp:LinkButton ID="btnChildrenView" Width="150" CssClass="btn btn-info btn-flat" runat="server">Children</asp:LinkButton></td>
                               </tr>
                           </table>
                       </div>

                       <asp:MultiView ID="MultiView4" runat="server">

                           <%-- Family --%>
                           <asp:View ID="View12" runat="server">
                                 
                            <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; II. FAMILY BACKGROUND
                                    </td>
                                </tr>

                                <%-- Spouse --%>
                                <tr>
                                    <td colspan="10"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="10" style="background-color:#95a5a6; font-size:17px; padding:1px;   color:#ffffff;">
                                        <b>&nbsp; A. Spouse</b>
                                    </td>
                                </tr>
                                <tr>
                                    <td>  Surname</td> <td colspan="9"><asp:TextBox ID="SpouseSurname" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td> First Name</td><td><asp:TextBox ID="SpouseFirstName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                    <td> Name Extension (JR., SR)</td><td><asp:TextBox ID="SpouseExtension" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                 <tr>
                                    <td> Middle Name</td> <td colspan="9"><asp:TextBox ID="SpouseMiddleName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                  <tr>
                                    <td> Occupation</td> <td colspan="9"><asp:TextBox ID="SpouseOcupation" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                 <tr>
                                    <td> Employer / Business Name</td> <td colspan="9"><asp:TextBox ID="SpouseEmployer" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                 <tr>
                                    <td> Business Address</td> <td colspan="9"><asp:TextBox ID="SpouseBuisinessAddress" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                  <tr>
                                    <td> Telephone No.</td> <td colspan="9"><asp:TextBox ID="SpouseTelephone" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                <%-- Father --%>

                                 <tr>
                                    <td colspan="10"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="10" style="background-color:#95a5a6; font-size:17px; padding:1px;   color:#ffffff;">
                                        <b>&nbsp; B. Father</b>
                                    </td>
                                </tr>
                                <tr>
                                    <td>  Surname</td> <td colspan="9"><asp:TextBox ID="FatherSurname" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td> First Name</td><td><asp:TextBox ID="FatherFirstName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                    <td> Name Extension (JR., SR)</td><td><asp:TextBox ID="FatherExtension" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                 <tr>
                                    <td> Middle Name</td> <td colspan="9"><asp:TextBox ID="FatherMiddleName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>

                                <%-- Mother --%>
                                  <tr>
                                    <td colspan="10"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="10" style="background-color:#95a5a6; font-size:17px; padding:1px;   color:#ffffff;">
                                        <b>&nbsp; C. Mother</b>
                                    </td>
                                </tr>
                                 <tr>
                                    <td>  Maiden Name</td> <td colspan="9"><asp:TextBox ID="MotherMaidenName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>  Surname</td> <td colspan="9"><asp:TextBox ID="MotherSurname" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td> First Name</td><td><asp:TextBox ID="MotherFirstName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                    <td> Name Extension (JR., SR)</td><td><asp:TextBox ID="MotherExtension" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>
                                 <tr>
                                    <td> Middle Name</td> <td colspan="9"><asp:TextBox ID="MotherMiddleName" CssClass="form-control " runat="server"></asp:TextBox></td>
                                </tr>


                                <%-- Children --%>
                                 
                                </table>

                               <hr />

                                <div  style="text-align:center ">
                                        <asp:LinkButton ID="btnSaveFamily" Width="200" CssClass="btn btn-primary btn-flat btn-lg" runat="server"><i class="fa fa-save"></i> Save</asp:LinkButton>

                                        </div>

                             </asp:View>
                            <%-- // Family --%>



                             <%-- Children --%>
                            <asp:View ID="View13" runat="server">
                                  <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; II. FAMILY BACKGROUND
                                    </td>
                                </tr>
                                        <tr>
                                    <td colspan="12"><br /></td>
                                </tr>
                          
                                            <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:17px; padding:1px;   color:#ffffff;">
                                        <b>&nbsp; D. Children</b>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        Name of Children  (Write full name and list all)    <asp:RequiredFieldValidator id="ch1" runat="server"  ControlToValidate="ChildName"  ValidationGroup="Children"  Display="Dynamic"    ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator>
                                            <br />
                                        <asp:TextBox ID="ChildName" CssClass="form-control " runat="server"></asp:TextBox>
                             
                                    </td>
                                     <td colspan="5">
                                        Date of Birth    <asp:RequiredFieldValidator id="ch2" runat="server"  ControlToValidate="ChildBirth"  ValidationGroup="Children"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator><br />
                                        <asp:TextBox ID="ChildBirth" placeholder="MM/dd/yyyy" AutoComplete="Off" CssClass="form-control "   runat="server"></asp:TextBox>
                                    <asp:CalendarExtender ID="c2" PopupButtonID="ChildBirth" runat="server"  CssClass="cal_Theme1"   TargetControlID="ChildBirth" Format="MM/dd/yyyy">
                                                            </asp:CalendarExtender>
                           
                                          </td>
                                    <td colspan="3">
                                        <div class="pull-right ">
                                            <br />
                                     <asp:LinkButton ID="btnAddChild" CssClass="btn btn-primary btn-flat "  ValidationGroup="Children"   data-toggle="tooltip" title="Add your Child" Width="150" runat="server"><i class="fa fa-user-plus"></i> Save</asp:LinkButton>
                                     <asp:LinkButton ID="btnGenerateChild" CssClass="btn btn-success btn-flat "   runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>
                                    
                                        </div>
                                     
                                     </td>
                                </tr>
                                <tr>
                                    <td colspan="10">
                                        <asp:GridView ID="GVChildren" Width="100%"  OnRowCommand="GVChildren_RowCommand"  AutoGenerateColumns="false" CssClass="table table-bordered table-striped" runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Name" HeaderText="Name of Child" />
                                                <asp:BoundField DataField="DateofBirth" DataFormatString="{0: MM/dd/yyyy}" HeaderText="Date of Birth" /> 
                                                <asp:TemplateField  HeaderText="Remove" ItemStyle-Width="70px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnRemove"  CssClass="btn btn-xs btn-danger" OnClientClick="return confirm('Are you sure you want to delete this record?')" data-toggle="tooltip" title="Remove" CommandName="Remove" CommandArgument='<%#Eval("id") %>'  runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                      </table>

                           </asp:View>
                         <%-- //Children --%>



                       </asp:MultiView>


                 
                   </asp:View>
                   
         <%-- ********************************************* Family ********************************************* --%>

                    




          <%-- ********************************************* Education ********************************************* --%>
                  <asp:View ID="View3" runat="server">
                         <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; III. EDUCATION
                                    </td>
                                </tr>
                             <tr>
                                 <td colspan="2">    Level <asp:RequiredFieldValidator id="sh1" runat="server"  ControlToValidate="SchoolLevel"  ValidationGroup="School"  Display="Dynamic"    ForeColor="Red"  ><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>

                                     <asp:DropDownList ID="SchoolLevel" CssClass="form-control " runat="server">
                                      </asp:DropDownList> 

                                 </td>   
                                 <td colspan="2">  Name School <asp:RequiredFieldValidator id="sh2" runat="server"  ControlToValidate="SchoolName"  ValidationGroup="School"  Display="Dynamic"    ForeColor="Red"  ><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
                                      <asp:TextBox ID="SchoolName" CssClass="form-control "  runat="server"></asp:TextBox>
                                 </td>   
                                    <td colspan="2">Period of Attendance <asp:CalendarExtender ID="c3" PopupButtonID="SchoolFrom" runat="server"  CssClass="cal_Theme1"   TargetControlID="SchoolFrom" Format="MM/dd/yyyy"></asp:CalendarExtender>   <asp:CalendarExtender ID="c4" PopupButtonID="SchoolTo" runat="server"   CssClass="cal_Theme1"  TargetControlID="SchoolTo" Format="MM/dd/yyyy"></asp:CalendarExtender>
                                        <table>
                                            <tr>
                                                <td>From&nbsp;&nbsp;</td><td> <asp:TextBox ID="SchoolFrom" CssClass="form-control "  AutoComplete="Off"  placeholder="MM/dd/yyyy" runat="server"></asp:TextBox></td>
                                                <td>&nbsp;To&nbsp;&nbsp;</td> <td> <asp:TextBox ID="SchoolTo" CssClass="form-control "  AutoComplete="Off"  placeholder="MM/dd/yyyy | Leave blank if Present" runat="server"></asp:TextBox></td>
                                            </tr>
                                        </table>
                                       
                                        
                                  </td>
                                 <td colspan="2">
                                     Highest Level  <small>(if not graduated)</small>
                                       <asp:TextBox ID="HighestLevel" CssClass="form-control "  runat="server"></asp:TextBox>
                                 </td>
                                 <td colspan="2">
                                    Year Graduated
                                       <asp:TextBox ID="YearGraduated" CssClass="form-control "  runat="server"></asp:TextBox>
                                 </td>
                             </tr>
                              
                             <tr>
                                  <td colspan="2"> Basic Education/Degree/Course   </td>  <td colspan="2">   <asp:TextBox ID="DegreeCourse" CssClass="form-control " runat="server"></asp:TextBox></td>
                                  <td colspan="2"> Scholarship/ Academics Honors Received</td>  <td colspan="4">   <asp:TextBox ID="Scholarship" CssClass="form-control " runat="server"></asp:TextBox></td>

                             </tr>
                             <tr>
                                 <td colspan="12">
                                     <div class="pull-left ">
                                         <asp:LinkButton ID="btnGenerateAcademics" CssClass="btn btn-success btn-flat"  runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton> &nbsp; <small>Click print incase of extra sheet</small>
                                     </div>

                                     <div class="pull-right ">
                                         <asp:LinkButton ID="btnAddAcademics" CssClass="btn btn-primary btn-flat" ValidationGroup="School" Width="150" runat="server"><i class="fa fa-plus"></i> Save</asp:LinkButton>
                                     </div>
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="12">
                                     <asp:GridView ID="GVEducation" OnRowCommand="GVEducation_RowCommand" Font-Size="14px" OnRowDataBound="GVEducation_RowDataBound" DataKeyNames="Guid"  AutoGenerateColumns="false" Width="100%"   CssClass="table-bordered  table table-striped   table-hover " runat="server">
                                         <Columns>
                                            <asp:BoundField DataField="SchoolLevel"   HeaderText="Level" SortExpression="Level" />
                                            <asp:BoundField DataField="School" HeaderText="School"   SortExpression="School" />
                                            <asp:BoundField DataField="EducationDegree" HeaderText="Degree"   SortExpression="EducationDegree" />
                                            <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0: MMM dd, yyy}" SortExpression="From1" />
                                            <asp:BoundField DataField="To1" HeaderText="To" DataFormatString="{0: MMM dd, yyy}" SortExpression="To1" />
                                            <asp:BoundField DataField="HighestLevel" HeaderText="Highest Level / Units Earned" SortExpression="HighestLevel" />
                                            <asp:BoundField DataField="YearGraduated" HeaderText="Year"   SortExpression="YearGraduated" />
                                            <asp:BoundField DataField="Scholarship" HeaderText="Scholarship"  SortExpression="Scholarship" />
                                          <asp:TemplateField HeaderText="Action"   >
                                             <ItemTemplate>
                                                   <asp:LinkButton ID="btnUpload"  CssClass="badge bg-green "  data-toggle="tooltip" title="Upload" Font-Bold="true" Font-Size="Large"   CommandArgument='<%#Eval("Guid") %>'  CommandName="Upload" runat="server"> <%#Eval("CountFiles") %>  </asp:LinkButton>
                                                   <asp:LinkButton ID="btnEdits" CssClass="btn btn-warning btn-xs" data-toggle="tooltip" title="Edit" CommandName="Select" runat="server"><i class="fa fa-edit"></i></asp:LinkButton>
                                                   <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("Guid") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                                
                                             </ItemTemplate>
                                         </asp:TemplateField>

                                         </Columns>

                                     </asp:GridView>
                                 </td>
                             </tr>


                            </table>
                      <div>

                      </div>


                  </asp:View>

          <%-- ********************************************* Education *********************************************  --%>


                     



            <%-- ********************************************* Eligibilities *********************************************  --%> 
                
                    <asp:View ID="View4" runat="server">
                            <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; IV. CIVIL SERVICE ELIGIBILITY
                                    </td>
                                </tr> 
                                <tr>
                                    <td colspan="12">Career Service/ RA 1080 (Board/ Bar) Under Special Law/ CES/ CSEE Barangay Eligibility / Drivers Liscence <asp:RequiredFieldValidator id="e1" runat="server"  ControlToValidate="Eligibility"  ValidationGroup="Eligiblity"  Display="Dynamic"    ForeColor="Red"  ><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="Eligibility" placeholder="Eligibility goes here" CssClass="form-control " runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                     <td>Rating <%--<asp:RequiredFieldValidator id="e2" runat="server"  ControlToValidate="Ratings"  ValidationGroup="Eligiblity"  Display="Dynamic"    ForeColor="Red"  ><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>--%></td>  <td> <asp:TextBox ID="Ratings" CssClass="form-control " TextMode="Number"  runat="server"></asp:TextBox> </td>
                                     <td>Date of Examination / Conferment<%-- <asp:RequiredFieldValidator id="e7" runat="server"  ControlToValidate="ExaminationDate"  ValidationGroup="Eligiblity"  Display="Dynamic"    ForeColor="Red"  ><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>--%></td>  <td> <asp:TextBox ID="ExaminationDate" CssClass="form-control " runat="server"></asp:TextBox> <asp:CalendarExtender ID="c6" PopupButtonID="ExaminationDate" runat="server"   CssClass="cal_Theme1"  TargetControlID="ExaminationDate" Format="MM/dd/yyyy"></asp:CalendarExtender>  </td>
                                     <td>Place of Examination <%--<asp:RequiredFieldValidator id="e3" runat="server"  ControlToValidate="ExaminationPlace"  ValidationGroup="Eligiblity"  Display="Dynamic"    ForeColor="Red"  ><i class="fa fa-exclamation "></i></asp:RequiredFieldValidator>--%></td>  <td> <asp:TextBox ID="ExaminationPlace" CssClass="form-control " runat="server"></asp:TextBox> </td>
                                </tr>
                                <tr>
                                    <td>LICENSE (if applicable)</td>
                                     <td>Number</td>  <td> <asp:TextBox ID="ExamNumber" CssClass="form-control " runat="server"></asp:TextBox> </td>
                                     <td  >Date of Validity</td>  <td> <asp:TextBox ID="ExamValidDate" CssClass="form-control "  AutoComplete="Off"  runat="server"></asp:TextBox>
                                         <asp:CalendarExtender ID="c7" PopupButtonID="ExamValidDate" runat="server"  CssClass="cal_Theme1"   TargetControlID="ExamValidDate" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                                                  </td>
                                </tr>
                                <tr>
                                    <td colspan="12">
                                         <div class="pull-left ">
                                         <asp:LinkButton ID="btnGenerateEligibility" CssClass="btn btn-success btn-flat"  runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton> &nbsp; <small>Click print incase of extra sheet</small>
                                     </div>
                                        <div class="pull-right ">
                                                <asp:LinkButton ID="btnAddEligibility" CssClass="btn btn-primary btn-flat" Width="150"  ValidationGroup="Eligiblity" runat="server"><i class="fa fa-plus"></i> Save</asp:LinkButton>
                                        </div>
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan="12">
                                    <asp:GridView ID="GVEligibility" DataKeyNames="Guid"  AutoGenerateColumns="false" Width="100%"  Font-Size="14px" OnRowCommand="GVEligibility_RowCommand" OnRowDataBound="GVEligibility_RowDataBound" CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                            <asp:BoundField DataField="Eligibility" HeaderText="Eligibility" />
                                           <asp:TemplateField HeaderText="Rating">
                                               <ItemTemplate>
                                                   <asp:Label ID="Ratings" runat="server" Text='<%#Eval("Rating") %>' />% 
                                               </ItemTemplate>
                                           </asp:TemplateField> 
                                            <asp:BoundField DataField="DateOfExamination" DataFormatString="{0: MMM, dd yyyy}" HeaderText="Date" />
                                            <asp:BoundField DataField="Place" ItemStyle-HorizontalAlign="Center"  HeaderText="Place" />
                                            <asp:BoundField DataField="LiscenceNo" ItemStyle-HorizontalAlign="Center"  HeaderText="Liscence No" />
                                            <asp:BoundField DataField="ValiedDate" DataFormatString="{0:MMM, dd yyyy}" HeaderText="Valid Date"   />
                                            <asp:BoundField DataField="Rating"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"   />
                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                    <asp:LinkButton ID="btnUpload" CssClass="badge bg-green" data-toggle="tooltip" title="Upload" Font-Size="Medium"  CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><%#Eval("CountFiles") %></asp:LinkButton>
                                                    <asp:LinkButton ID="btnEdits" CssClass="btn btn-warning btn-xs" data-toggle="tooltip" title="Edit" CommandName="Select" runat="server"><i class="fa fa-edit"></i></asp:LinkButton>
                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>

                                        </Columns>
                                     </asp:GridView>
                                    </td>
                                </tr>
                                </table>
                  </asp:View> 

           <%--  ********************************************* Eligibilities ********************************************* --%>




                   


          <%-- ********************************************* Work Experience *********************************************  --%> 

                  <asp:View ID="View5" runat="server">
                       

                         <br />
                        <div class="pull-right ">
                            <table>
                                <tr>
                                    <td><asp:LinkButton ID="btnWorkView" CssClass="btn btn-info btn-flat" runat="server">Work Experience</asp:LinkButton></td>
                                    <td><asp:LinkButton ID="btnVoluntaryView" CssClass="btn btn-info btn-flat" runat="server">Voluntary Works</asp:LinkButton></td>
                                </tr>
                            </table>
                          </div>
                      

                      <asp:MultiView ID="MultiView2" runat="server">
                           
                          <%-- Work --%> 
                          <asp:View ID="View6" runat="server"> 

                            <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; V. WORK EXPERIENCE
                                    </td>
                                </tr> 
                                 <tr>
                                <td colspan="1" >Position Title  <asp:RequiredFieldValidator id="w1" runat="server"  ControlToValidate="PotistionTitle"  ValidationGroup="Work"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td> 
                                      <td colspan="11">  <asp:TextBox ID="PotistionTitle" CssClass="form-control " placeholder="Type Here.." runat="server"></asp:TextBox> </td>
                                    
                                 </tr>
                                <tr>
                                        <td colspan="1"> Status of Appoinment</td><td colspan="3">  <asp:DropDownList ID="WorkAppointment" CssClass="form-control" runat="server"></asp:DropDownList></td>
                                        <td colspan="8">
                                            
                                            <table  >
                                                <tr>
                                                    <td> Period of Attendance: &nbsp;</td>
                                                    <td>From &nbsp;&nbsp;</td>
                                                    <td> <asp:TextBox ID="WorkFrom" CssClass="form-control " placeholder="MM/dd/yyyy"  AutoComplete="Off"  runat="server"></asp:TextBox><asp:CalendarExtender ID="c9" PopupButtonID="WorkFrom" runat="server"   CssClass="cal_Theme1"  TargetControlID="WorkFrom" Format="MM/dd/yyyy"></asp:CalendarExtender>  </td>
                                                    <td>To&nbsp;&nbsp;</td>
                                                    <td> <asp:TextBox ID="WorkTo" CssClass="form-control "  AutoComplete="Off"  placeholder="MM/dd/yyyy | Leave blank if Present" runat="server"></asp:TextBox> <asp:CalendarExtender ID="c10" PopupButtonID="WorkTo" runat="server"   CssClass="cal_Theme1"  TargetControlID="WorkTo" Format="MM/dd/yyyy"></asp:CalendarExtender></td>
                                                </tr>
                                            </table>
                                              </td>
                                </tr>
                                <tr>
                                    <td colspan="1" >DEPARTMENT / AGENCY / OFFICE / COMPANY (Write in full/Do not abbreviate)  <asp:RequiredFieldValidator id="w2" runat="server"  ControlToValidate="WorkDepartment"  ValidationGroup="Work"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td><td colspan="6"><asp:TextBox ID="WorkDepartment" placeholder="Type Here.." CssClass="form-control " runat="server"></asp:TextBox></td>
                                    <td colspan="2" >Gov't Service <asp:CheckBox ID="isGov" runat="server" /><small><label style="color:red;">Check if Yes</label></small></td>    
                                    <td colspan="1" >Pay grade (if applicable)& Step (Format "00-0")/ Increment</td>
                                    <td >  <asp:TextBox ID="Paygrade" CssClass="form-control" runat="server"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td>Montly Salary  <asp:RequiredFieldValidator id="w3" runat="server"  ControlToValidate="MonthlySalary"  ValidationGroup="Work"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td>
                                    <td colspan="6">  <asp:TextBox ID="MonthlySalary" CssClass="form-control" placeholder="0.00"    onkeypress="return num(event);" ondrop="return false;" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox></td>
                                   
                                </tr>
                                <tr>
                                    <td colspan="12"> 
                                         <div class="pull-left ">
                                         <asp:LinkButton ID="btnGenerateWorkExperience" CssClass="btn btn-success btn-flat"  runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton> &nbsp; <small>Click print incase of extra sheet</small>
                                     </div>
                                        <div class="pull-right ">
                                            <asp:LinkButton ID="btnAddWorkExperience" CssClass="btn btn-primary btn-flat" Width="150" ValidationGroup="Work" runat="server"><i class="fa fa-plus"></i> Save</asp:LinkButton>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="12"> 
                                         <asp:GridView ID="GVWorkExperience" DataKeyNames="Guid" OnRowCommand="GVWorkExperience_RowCommand" Font-Size="14px" AutoGenerateColumns="false" Width="100%" OnRowDataBound="GVWorkExperience_RowDataBound"  CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="From1" DataFormatString="{0: MMM, dd yyyy}" HeaderText="From" /> 
                                            <asp:BoundField DataField="To1" DataFormatString="{0: MMM, dd yyyy}" HeaderText="To" />
                                            <asp:BoundField DataField="Position" ItemStyle-HorizontalAlign="Center"  HeaderText="Position" />
                                            <asp:BoundField DataField="Agency" ItemStyle-HorizontalAlign="Center"  HeaderText="Agency" />
                                            <asp:BoundField DataField="MonthlySalary" HeaderText="Monthly Salary" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}"  />
                                            <asp:BoundField DataField="PayGrade" ItemStyle-HorizontalAlign="Center" HeaderText="PayGrade" />
                                            <asp:BoundField DataField="AppointmentStatus" HeaderText="Status" />
                                            <asp:BoundField DataField="GovtService" HeaderText="Govt Service" ItemStyle-HorizontalAlign="Center" />

                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                    <asp:LinkButton ID="btnUpload" CssClass="badge bg-green" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" Font-Size="Medium"  runat="server"><%#Eval("CountFiles") %></asp:LinkButton>
                                                    <asp:LinkButton ID="btnEdits" CssClass="btn btn-warning btn-xs" data-toggle="tooltip" title="Edit"   CommandName="Select" runat="server"><i class="fa fa-edit"></i></asp:LinkButton>
                                                    <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                             </asp:GridView>
                                    </td>

                                </tr>


                                </table>


                          </asp:View>

                          <%-- // Work --%>


                          <%-- Voluntary --%>
                            <asp:View ID="View7" runat="server"> 
                                <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; VI. VOLUNTARY WORK OR INVOLVEMENT IN CIVIC / NON-GOVERNMENT / PEOPLE / VOLUNTARY ORGANIZATION/S
                                    </td>
                                </tr> 
                                 
                                <tr>
                                     <td colspan="12">Name & Address of Organization (Write in full)  <asp:RequiredFieldValidator id="v1" runat="server"  ControlToValidate="VoluntaryOrg"  ValidationGroup="Voluntary"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator><br />
                                         <asp:TextBox ID="VoluntaryOrg" placeholder="Voluntary here"  CssClass="form-control " runat="server"></asp:TextBox>
                                     </td>  
                                </tr>
                                    <tr>
                                        <td>From</td><td> <asp:TextBox ID="VoluntaryFrom"  AutoComplete="Off" placeholder="MM/dd/yyyy" CssClass="form-control" runat="server"></asp:TextBox>
                                                 <asp:CalendarExtender ID="c11" PopupButtonID="VoluntaryFrom"  runat="server"  CssClass="cal_Theme1"   TargetControlID="VoluntaryFrom" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                                     </td>
                                        <td>To</td><td> <asp:TextBox ID="VoluntaryTo" placeholder="MM/dd/yyyy | Leave blank if Present"  AutoComplete="Off"  CssClass="form-control" runat="server"></asp:TextBox>
                                                    <asp:CalendarExtender ID="c12" PopupButtonID="VoluntaryTo" runat="server"   CssClass="cal_Theme1"  TargetControlID="VoluntaryTo" Format="MM/dd/yyyy"></asp:CalendarExtender> 

                                                   </td>
                                        <td>Hours</td><td> <asp:TextBox ID="VoluntaryHours" CssClass="form-control" TextMode="Number"  runat="server"></asp:TextBox></td>
                                        <td>POSITION / NATURE OF WORK  <asp:RequiredFieldValidator id="v2" runat="server"  ControlToValidate="VoluntaryPosition"  ValidationGroup="Voluntary"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td><td> <asp:TextBox ID="VoluntaryPosition" CssClass="form-control"   runat="server"></asp:TextBox></td>
                            
                                    </tr>
                                <tr>
                                    <td colspan="12"> 
                                         <div class="pull-left ">
                                         <asp:LinkButton ID="btnGenerateVoluntary" CssClass="btn btn-success btn-flat"  runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton> &nbsp; <small>Click print incase of extra sheet</small>
                                     </div>
                                        <div class="pull-right ">
                                            <asp:LinkButton ID="btnVoluntary" CssClass="btn btn-primary btn-flat" Width="150"  ValidationGroup="Voluntary"  runat="server"><i class="fa fa-plus"></i> Save</asp:LinkButton>
                                        </div>
                                    </td>
                                </tr>
                                    <tr>
                                        <td colspan="12">
                                       <asp:GridView ID="GVVoluntaries" DataKeyNames="Guid"  OnRowCommand="GVVoluntaries_RowCommand" Font-Size="14px"  AutoGenerateColumns="false" Width="100%" OnRowDataBound="GVVoluntaries_RowDataBound"     CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           <asp:BoundField DataField="Organization"   HeaderText="Organization" /> 
                                           <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0:MMM, dd yyyy}" /> 
                                           <asp:BoundField DataField="To1" HeaderText="To"  DataFormatString="{0:MMM, dd yyyy}" /> 
                                           <asp:BoundField DataField="Hours" HeaderText="Hours" /> 
                                           <asp:BoundField DataField="Nature" HeaderText="Nature" /> 
                                         
                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                  <asp:LinkButton ID="btnUpload" CssClass="badge bg-green" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" Font-Size="Medium"  runat="server"><%#Eval("CountFiles") %></asp:LinkButton>
                                                 <asp:LinkButton ID="btnEdits" CssClass="btn btn-warning btn-xs" data-toggle="tooltip" title="Edit"   CommandName="Select" runat="server"><i class="fa fa-edit"></i></asp:LinkButton>
                                                 <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                             </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </asp:View>

                          <%-- // Voluntary --%>



                      </asp:MultiView>

                  </asp:View> 

           <%-- ********************************************* Work Experience *********************************************  --%>


                 
                  
                  
            <%-- *********************************************  Training ********************************************* --%> 

                  <asp:View ID="View8" runat="server">
                        
                      <br />
                      <div class="pull-right ">
                          <table>
                              <tr>
                                  <td> <asp:LinkButton ID="btnTrainingView" Width="150" CssClass="btn btn-info btn-flat" runat="server">Training</asp:LinkButton></td>
                                  <td> <asp:LinkButton ID="btnOtherView" Width="150"  CssClass="btn btn-info btn-flat" runat="server">Others </asp:LinkButton></td>
                              </tr>
                          </table>
                      </div>

                      <asp:MultiView ID="MultiView3" runat="server">

                          <%-- Trainings --%>
                          <asp:View ID="View10" runat="server">
                              <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; VII. LEARNING AND DEVELOPMENT (L&D) INTERVENTIONS/TRAINING PROGRAMS ATTENDED <br />
                                      
                                    </td>
                                </tr> 
                              <tr>
                                  <td colspan="12" style="background-color:#95a5a6; padding:1px;   color:#ffffff;">  &nbsp;<small>(Start from the most recent L&D/training program and include only the relevant L&D/training taken for the last five (5) years for Division Chief/Executive/Managerial positions)</small></td>
                              </tr>
                              <tr>
                                    
                                    <td colspan="12">Title Of Learning Development Interventions / Training Programs (Write in full) <asp:RequiredFieldValidator id="t1" runat="server"  ControlToValidate="TrainingTitle"  ValidationGroup="Training"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="TrainingTitle" CssClass="form-control " placeholder="Title of Training here." runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                      <td colspan="1">From</td>  
                                      <td colspan="2"> <asp:TextBox ID="TrainingFrom" CssClass="form-control " placeholder="MM/dd/yyyy" AutoComplete="Off" runat="server"></asp:TextBox> 
                                            <asp:CalendarExtender ID="c13" PopupButtonID="TrainingFrom" runat="server"  CssClass="cal_Theme1"   TargetControlID="TrainingFrom" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                      </td>
                                      <td colspan="1" >To</td>  
                                      <td colspan="2"> <asp:TextBox ID="TrainingTo" CssClass="form-control "   placeholder="MM/dd/yyyy | Leave blank if Present" AutoComplete="Off" runat="server"></asp:TextBox> 
                                        <asp:CalendarExtender ID="c14" PopupButtonID="TrainingTo" runat="server"   CssClass="cal_Theme1"  TargetControlID="TrainingTo" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                      </td>
                                      <td colspan="1">Hours</td>  
                                      <td colspan="2"> <asp:TextBox ID="TrainingHours" CssClass="form-control " TextMode="Number"  runat="server"></asp:TextBox> </td>
                               
                              </tr>
                              <tr>
                                   <td colspan="1"> Type of LD <asp:RequiredFieldValidator id="t2" runat="server"  ControlToValidate="TrainingLD"  ValidationGroup="Training"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td> 
                                   <td colspan="2">  <asp:TextBox ID="TrainingLD" CssClass="form-control "  placeholder="Managerial/ Supervisory/Technical/etc"  runat="server"></asp:TextBox> </td>
                                   <td colspan="1"> Sponsors   <asp:RequiredFieldValidator id="RequiredFieldValidator1" runat="server"  ControlToValidate="TriningSponsors"  ValidationGroup="Training"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator>  </td> 
                                   <td colspan="4">  <asp:TextBox ID="TriningSponsors" CssClass="form-control "  placeholder="Write in full"  runat="server"></asp:TextBox> </td>
                            
                             </tr>


                                   <tr>
                                     
                                      <td colspan="1">  Indicate Country   </td>
                                      <td colspan="3"> 
                                           <asp:DropDownList ID="TrainingCountry" CssClass="form-control " runat="server" />
                                      </td>
                                  </tr>
                              <tr>
                                  <td colspan="12">
                                       <div class="pull-left ">
                                         <asp:LinkButton ID="btnGenerateTrainings" CssClass="btn btn-success btn-flat"  runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton> &nbsp; <small>Click print incase of extra sheet</small>
                                     </div>
                                      <div class="pull-right ">
                                          <asp:LinkButton ID="btnAddTraings" CssClass="btn btn-primary btn-flat" ValidationGroup="Training" Width="150" runat="server"><i class="fa fa-plus"></i> Save</asp:LinkButton>
                                      </div>
                                  </td>
                              </tr>
                             <tr>
                                 <td colspan="12">
                                       <asp:GridView ID="GVTrainings"  DataKeyNames="Guid"  OnRowCommand="GVTrainings_RowCommand" OnRowDataBound="GVTrainings_RowDataBound" Font-Size="14px"  AutoGenerateColumns="false" Width="100%"     CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                                <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           <asp:BoundField DataField="Title" HeaderText="Organization" /> 
                                           <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0:MMM, dd yyyy}" /> 
                                           <asp:BoundField DataField="To1" HeaderText="To"  DataFormatString="{0:MMM, dd yyyy}" /> 
                                           <asp:BoundField DataField="Hours" HeaderText="Hours" /> 
                                           <asp:BoundField DataField="Supervisory"   HeaderText="Type of LD" /> 
                                           <asp:BoundField DataField="Conducted"   HeaderText="Sponsors" /> 
                                           <asp:BoundField DataField="Country"   HeaderText="Country" /> 
                                         
                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="badge bg-green" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" Font-Size="Medium"  runat="server"><%#Eval("CountFiles") %></asp:LinkButton>
                                                 <asp:LinkButton ID="btnEdits" CssClass="btn btn-warning btn-xs" data-toggle="tooltip" title="Edit"   CommandName="Select" runat="server"><i class="fa fa-edit"></i></asp:LinkButton>
                                                 <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                             </asp:GridView>
                                 </td>
                             </tr>
                              </table>

                          </asp:View>
                           <%-- // Trainings --%>


                            <%-- Skills --%>
                          <asp:View ID="View11" runat="server">

                             

                                 <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp;VIII. OTHER INFORMATION
                                      
                                    </td>
                                </tr> 

                        <%-- Skills --%>
                            <tr>
                                <td colspan="12">
                                      <div class="pull-right">
                                                   <asp:LinkButton ID="btnGenerateSkils" CssClass="btn btn-success btn-flat" runat="server"><i class="fa fa-print"></i> Print</asp:LinkButton>&nbsp;&nbsp; Click print incase of extra sheet
                                             </div>
                                </td>
                            </tr>
                              <tr>
                                  <td colspan="12">Special Skills and Hobbies <asp:RequiredFieldValidator id="RequiredFieldValidator2" runat="server"  ControlToValidate="SkillsHobbies"  ValidationGroup="Skill"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator><br />
                                      <table width="100%">
                                        
                                          
                                            <tr>
                                              <td>
                                      <asp:TextBox ID="SkillsHobbies" CssClass="form-control" runat="server"></asp:TextBox>  
                                              </td>
                                              <td>
                                    <asp:LinkButton ID="btnAddSkills" CssClass="btn btn-primary btn-flat"  ValidationGroup="Skill" runat="server"><i class="fa fa-plus"></i>  </asp:LinkButton>
                                              </td>
                                          </tr>
                                      </table>

                                      <br />
                                          <asp:GridView ID="GVSkills" AutoGenerateColumns="false" Width="100%" Font-Size="14px" OnRowCommand="GVSkills_RowCommand"    CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Others" HeaderText="SPECIAL SKILLS and HOBBIES" />  
                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                                 <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                             </asp:GridView>
                                      <br />    
                                  </td>
                                   </tr>
                                 

                        <%-- Recognitions --%>
                                     <tr>
                                    <td>Non-Academic Distinctions / Recognition (Write in full) <asp:RequiredFieldValidator id="RequiredFieldValidator3" runat="server"  ControlToValidate="NonAcademic"  ValidationGroup="NonAcademic"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator><br />
                                          <table width="100%"> 
                                              <tr>
                                                  <td><asp:TextBox ID="NonAcademic" CssClass="form-control" runat="server"></asp:TextBox></td><td> <asp:LinkButton ID="btnAddRecognition" CssClass="btn btn-primary btn-flat"  ValidationGroup="NonAcademic"  runat="server"><i class="fa fa-plus"></i>  </asp:LinkButton></td>
                                              </tr>
                                              </table>
                                         <br />
                                          <asp:GridView ID="GVRecognition" AutoGenerateColumns="false" Width="100%" Font-Size="14px" OnRowCommand="GVSkills_RowCommand"    CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Others" HeaderText="NON-ACADEMIC DISTINCTIONS / RECOGNITION" />  
                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                                 <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                             </asp:GridView>
                                      <br />    
                                  </td>
                                     </tr>

                                     
                        <%-- Organization --%>
                                <tr>
                                 <td>Membership in Association / Organization (Write in full)  <asp:RequiredFieldValidator id="RequiredFieldValidator4" runat="server"  ControlToValidate="MembershipInAssociation"  ValidationGroup="Organization"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator><br />
                                     <table  width="100%">
                                         <tr>
                                             <td><asp:TextBox ID="MembershipInAssociation" CssClass="form-control" runat="server"></asp:TextBox></td>
                                             <td><asp:LinkButton ID="btnAddAssociation"  ValidationGroup="Organization"  CssClass="btn btn-primary btn-flat" runat="server"><i class="fa fa-plus"></i>  </asp:LinkButton></td>
                                         </tr>
                                     </table>
                                       <br />
                                          <asp:GridView ID="GVMembership" AutoGenerateColumns="false" Width="100%" Font-Size="14px" OnRowCommand="GVSkills_RowCommand"    CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Others" HeaderText="MEMBERSHIP IN ASSOCIATION/ORGANIZATION" />  
                                            <asp:TemplateField HeaderText="Actions" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                                 <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to delete this record?')" CommandArgument='<%#Eval("id") %>' CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                             </asp:GridView>
                                      <br />    
                                      
                                  </td>
                                </tr>
                                 
                                 
                                    
                                     </table>
                          </asp:View>
                           <%-- // Skills --%>

                      </asp:MultiView>
                      
                      
                    
                  </asp:View> 

            <%-- *********************************************  Training *********************************************  --%>





            <%-- ********************************************* Surveys ********************************************* --%> 

                  <asp:View ID="View9" runat="server">
                         <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                                     &nbsp; IX. OTHER INFORMATION  </td>
                                </tr> 
                             <tr>
                                 <td colspan="12">
                                     Are you related by consanguinity or affinity to the appointing or recommending authority, or to the			
                                     chief of bureau or office or to the person who has immediate supervision over you in the Office, 			
                                     Bureau or Department where you will be apppointed,			
			
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="6">  a. within the third degree?  
                                  
                                 </td>
                                 <td  colspan="6">
                                     <asp:RadioButtonList ID="ThirdDegree"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="6">   b. within the fourth degree (for Local Government Unit - Career Employees)?	
                                      <br />
                                      <small> If YES, give details: </small>
                                     <asp:TextBox ID="DegreeRemark" CssClass="form-control " ForeColor="Red"    runat="server"></asp:TextBox>
                                 </td>
                                  <td  colspan="6">
                                      <asp:RadioButtonList ID="FourthDegree"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="12" style="background-color:#95a5a6; font-size:12px; padding:1px;   color:#ffffff;">.</td>
                             </tr>
                             
                               <tr>
                                 <td colspan="6"> a. Have you ever been found guilty of any administrative offense?	
                                       <br />
                                      <small> If YES, give details: </small>
                                     <asp:TextBox ID="OffenseRemarks" CssClass="form-control "  ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                   <td colspan="6">
                                           <asp:RadioButtonList ID="Offense"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                   </td>
                             </tr>
                             <tr>
                                 <td colspan="6">b. Have you been criminally charged before any court?
                                       <br />
                                      <small> If YES, give details: </small>
                                          <asp:TextBox ID="CourtDate" CssClass="form-control " Width="250" placeholder="Date Filed" ForeColor="Red"  runat="server"></asp:TextBox>
                                       <asp:CalendarExtender ID="c20" PopupButtonID="CourtDate" runat="server"  CssClass="cal_Theme1"  TargetControlID="CourtDate" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                     <asp:TextBox ID="CourtRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                 <td colspan="6">
                                        <asp:RadioButtonList ID="Court"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                 </td>
                             </tr>
                              <tr>
                                 <td colspan="12" style="background-color:#95a5a6; font-size:12px; padding:1px;   color:#ffffff;">.</td>
                             </tr>
                             <tr>
                                 <td colspan="6">Have you ever been convicted of any crime or violation of any law, decree, ordinance or regulation by any court or tribunal?
                                        <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="TribunalRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                 <td colspan="6">
                                        <asp:RadioButtonList ID="Tribunal"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="6">Have you ever been separated from the service in any of the following modes: resignation, retirement, dropped from the rolls, dismissal, termination, end of term, finished contract or phased out (abolition) in the public or private sector?
                                      <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="PrivateSectorRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                 <td colspan="6">
                                        <asp:RadioButtonList ID="PrivateSector"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                 </td>
                             </tr>
                               <tr>
                                 <td colspan="12" style="background-color:#95a5a6; font-size:12px; padding:1px;   color:#ffffff;">.</td>
                             </tr>
                             <tr>
                                 <td>a. Have you ever been a candidate in a national or local election held within the last year (except Barangay election)?
                                      <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="BarangayElectionRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                  <td colspan="6">
                                       <asp:RadioButtonList ID="BarangayElection"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                             </tr>
                              <tr>
                                 <td colspan="6">b. Have you resigned from the government service during the three (3)-month period before the last election to promote/actively campaign for a national or local candidate?
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="LocalCandidateRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                   <td colspan="6">
                                              <asp:RadioButtonList ID="LocalCandidate"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                             </tr>
                             <tr>
                                 <td>Have you acquired the status of an immigrant or permanent resident of another country?
                                        <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="AnotherCountryRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                   <td colspan="6">
                                           <asp:RadioButtonList ID="AnotherCountry"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                             </tr>
                              <tr>
                                 <td colspan="12" style="background-color:#95a5a6; font-size:12px; padding:1px;   color:#ffffff;">.</td>
                             </tr>
                              <tr>
                                  <td  colspan="6">
                                     	Pursuant to: (a) Indigenous People's Act (RA 8371); (b) Magna Carta for Disabled Persons (RA 7277); and (c) Solo Parents Welfare Act of 2000 (RA 8972), please answer the following items:	
			                          
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="IndigenousRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                    <td colspan="6">
                                           <asp:RadioButtonList ID="Indigenous"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                              </tr>
                             <tr>
                                 <td colspan="6">Are you a person with disability?
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="DisabilityRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                    <td colspan="6">
                                        <asp:RadioButtonList ID="Disability"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                         </td>
                             </tr>
                             <tr>
                                 <td colspan="6">Are you a solo parent?
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:TextBox ID="SoloParentRemarks" CssClass="form-control " ForeColor="Red"  runat="server"></asp:TextBox>
                                 </td>
                                     <td colspan="6">
                                          <asp:RadioButtonList ID="SoloParent"  RepeatDirection="Horizontal"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                         </td>
                             </tr>
                             
                             </table>
                      
                               <hr />

                                <div  style="text-align:center ">
                                        <asp:LinkButton ID="btnSaveSurvey" Width="200" CssClass="btn btn-primary btn-flat btn-lg" runat="server"><i class="fa fa-save"></i> Save</asp:LinkButton>

                                        </div>
                  </asp:View> 

            <%-- ********************************************* Surveys ********************************************* --%>







            <%-- ********************************************* REFERENCE ********************************************* --%>

                  <asp:View ID="View15" runat="server">
                         <div style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                         &nbsp; X. REFERENCE / Government IDs
                      </div>
                      <label style="color:red; font-size:17px">(Person not related by consanguinity or affinity to applicant /appointee)</label>
                      <br />
                      <table width="100%" class="table table-bordered " style="font-size:14px">
                          <tr>
                              <td>Name <asp:RequiredFieldValidator id="ref1" runat="server"  ControlToValidate="RefName"  ValidationGroup="Ref"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator>
                                  <asp:TextBox ID="RefName" CssClass="form-control " runat="server"></asp:TextBox>
                              </td>
                              <td>Address <asp:RequiredFieldValidator id="ref2" runat="server"  ControlToValidate="RefAddress"  ValidationGroup="Ref"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator>
                                   <asp:TextBox ID="RefAddress" CssClass="form-control " runat="server"></asp:TextBox>
                              </td>
                                <td>Tel No. <asp:RequiredFieldValidator id="ref3" runat="server"  ControlToValidate="RefTelNo"  ValidationGroup="Ref"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator>
                                      <asp:TextBox ID="RefTelNo" CssClass="form-control " runat="server"></asp:TextBox>
                              </td>
                               
                          </tr>
                      </table>  
                      <div class="pull-right ">
                        <asp:LinkButton ID="btnRefAdd" CssClass="btn btn-primary btn-flat"  ValidationGroup="Ref" runat="server"><i class="fa fa-plus"></i> Add Reference</asp:LinkButton>

                      </div>
                      <asp:GridView ID="GVReference" AutoGenerateColumns="false" OnRowCommand="GVReference_RowCommand" Font-Size="14px" CssClass="table table-bordered table-striped" Width="100%" runat="server">
                          <Columns>
                               <asp:BoundField DataField="Name" HeaderText="Name"  ItemStyle-Font-Size="Medium"  SortExpression="Name" />
                               <asp:BoundField DataField="Address" HeaderText="Address" ItemStyle-Font-Size="Medium"  SortExpression="Address" />
                               <asp:BoundField DataField="TelNo" HeaderText="TelNo"  ItemStyle-Font-Size="Medium" ItemStyle-HorizontalAlign="Right"  SortExpression="TelNo" />
                              <asp:TemplateField HeaderText="Remove" ItemStyle-HorizontalAlign="Center" >
                                  <ItemTemplate>
                                      <asp:LinkButton ID="btnRemove" CommandArgument='<%#Eval("id") %>' CommandName="Remove" CssClass="btn btn-xs btn-danger" OnClientClick="return confirm('Are you sure you want Remove this Reference?')" data-toggle="tooltip" title="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                  </ItemTemplate>
                              </asp:TemplateField>
                          </Columns>

                      </asp:GridView>


                      <hr />
                      <table width="100%" class="table table-bordered " style="font-size:17px">
                           <tr>
                                    <td colspan="12" style="background-color:#95a5a6; color:#ffffff">
                                      <i class="fa  fa-picture-o"></i> Government ID <small> (i.e.Passport, GSIS, SSS, PRC, Driver's License, etc.)</small>
                                    </td>
                                </tr>
                            <tr>
                                     <td colspan="1"> Id no. <asp:RequiredFieldValidator id="i1" runat="server"  ControlToValidate="IDno"  ValidationGroup="ID"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td>
                                      <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon">#</span>
                                        <asp:TextBox ID="IDno" CssClass="form-control " placeholder="ID number" runat="server"></asp:TextBox> 
                                              </div>
                                    </td>
                                     <td colspan="1"> Government ID <asp:RequiredFieldValidator id="i2" runat="server"  ControlToValidate="GovID"  ValidationGroup="ID"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-picture-o"></i></span>
                                        <asp:TextBox ID="GovID" CssClass="form-control " placeholder=" Passport, GSIS"   runat="server"></asp:TextBox> 
                                              </div>
                                    </td>
                                    <td colspan="1"> Issuance Date <asp:RequiredFieldValidator id="i3" runat="server"  ControlToValidate="IssuanceDate"  ValidationGroup="ID"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator></td>
                                    <td  colspan="2">
                                        <table>     
                                            <tr>
                                                <td>
                                                        <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:TextBox ID="IssuanceDate" CssClass="form-control " placeholder="MM/dd/yyyy" AutoComplete="Off" runat="server"></asp:TextBox> 
                                              </div>
                                          <asp:CalendarExtender ID="c100" PopupButtonID="IssuanceDate"  CssClass="cal_Theme1"   runat="server" TargetControlID="IssuanceDate" Format="MM/dd/yyyy">
                                                            </asp:CalendarExtender>


                                                </td>
                                                <td> </td>
                                            </tr>
                                        </table>

                                      
                                    </td> 
                                </tr>
                                <tr>
                                    <td colspan="10">

                                        <div class="pull-left">

                                            <p>Set Atleast 1 ID to <span class="badge bg-green ">Active</span> to display it to your PDS.</p>
                                        </div>
                    <div class="pull-right ">
                        <asp:LinkButton ID="btnAddGovId" CssClass="btn btn-primary btn-flat" ValidationGroup="ID" runat="server"><i class="fa fa-plus"></i> Add ID</asp:LinkButton>
                    </div>
                                        <asp:GridView ID="GVGovID" CssClass="table table-bordered table-striped" Width="100%"  DataKeyNames="Guid" OnRowDataBound="GVGovID_RowDataBound" OnRowCommand="GVGovID_RowCommand"  AutoGenerateColumns="false" runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="IDno" HeaderText="ID No." ItemStyle-Font-Size="Medium"  SortExpression="IDNo" />
                                                <asp:BoundField DataField="GovID" HeaderText="Gov ID" SortExpression="GovID" />
                                                <asp:BoundField DataField="IssuanceDate" HeaderText="Date Issuance" DataFormatString="{0:MM/dd/yyyy}" SortExpression="IssuanceDate" />
                                                <asp:BoundField DataField="SetActive" HeaderText="Active"  SortExpression="Active" />
                                                 <asp:BoundField DataField="PDSGuid" HeaderText="Active" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="Active" />

                                                <asp:TemplateField HeaderText="Actions">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnConvert" CssClass="btn btn-success btn-xs" CommandName="Select" CommandArgument='<%# Eval("Guid") %>' data-toggle="tooltip" title="Set Active" runat="server"><i class="fa fa-refresh "></i></asp:LinkButton>
                                                        <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" CommandArgument='<%# Eval("id") %>' OnClientClick="return confirm('Are you sure you want Remove this ID?')" CommandName="Remove" data-toggle="tooltip" title="Remove" runat="server"><i class="fa fa-close "></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                            </Columns>
                                        </asp:GridView>
                                         
                                    </td>
                                </tr>
                      </table>



                  </asp:View>

            <%-- ********************************************* REFERENCE ********************************************* --%>







             <%-- ********************************************* Attachments ********************************************* --%> 

                  <asp:View ID="View14" runat="server">
                      <div style="background-color:#95a5a6; font-size:22px; padding:1px;   color:#ffffff;">
                         &nbsp; ATTACHMENTS
                      </div>
                      <br />
                       <div  >
                      &nbsp;<b>Display list of all attachment. </b>
                        </div>
                       
                 <asp:GridView ID="GVAllAttachments" CssClass="table table-bordered" Width="100%" OnRowCommand="GVAllAttachments_RowCommand" AutoGenerateColumns="false"  runat="server">
                          <Columns>
                              <asp:TemplateField>
                                  <ItemTemplate>
                                      <%# Container.DataItemIndex + 1 %>.
                                  </ItemTemplate>
                              </asp:TemplateField>
                              <asp:TemplateField HeaderText="File">
                                  <ItemTemplate>
                                      <asp:HyperLink ID="HlFileName" NavigateUrl='<%#Eval("FilePath") %>' Font-Size="Medium"  Target="_blank"  runat="server"><%#Eval("Original") %></asp:HyperLink>
                                  </ItemTemplate>
                              </asp:TemplateField> 
                                <asp:BoundField DataField="Type" ItemStyle-HorizontalAlign="Center" SortExpression="DateUploaded" HeaderText="Type" />
                              <asp:BoundField DataField="DateUploaded" DataFormatString="{0:MMM, dd yyyy}" ItemStyle-HorizontalAlign="Right"  ItemStyle-Font-Size="Medium"  SortExpression="DateUploaded" HeaderText="Date" />
                                <asp:TemplateField>
                                 <ItemTemplate>
                                     <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Are you sure you want to remove?')" CommandName="Remove" CommandArgument='<%#Eval("id") %>' runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                 </ItemTemplate>
                             </asp:TemplateField>
                          </Columns>
                       <EmptyDataTemplate>
                           <h5><i class="fa fa-close"></i> No Files.</h5>
                       </EmptyDataTemplate>
                      </asp:GridView>

                  </asp:View>

             <%-- ********************************************* Attachments ********************************************* --%> 



              </asp:MultiView>









 
<!-- ********************************************** Notify Modal ********************************************** -->
           

        <div id="myModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div id="nothead" runat="server"  class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"  style="color:white "><i class="fa fa-bell"></i> System Notification</h4>
              </div>
              <div class="modal-body">
               <h3> <asp:Label ID="lblModalMessage" Font-Size="Large"  runat="server" Text="Label"></asp:Label></h3>  
              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
              </div>
            </div>

          </div>
        </div>
   
<!-- ********************************************** Notify Modal ********************************************** -->

            


    <!--********************************************** Upload Modal ********************************************** -->

           <div id="uploadModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div class="modal-header" style="background-color:#9b59b6">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title" style="color:white "><i class="fa fa-file-o"></i> Attachments</h4>
              </div>
              <div class="modal-body">
                  <asp:Label ID="lbluploadMessage" runat="server" Text="Label"></asp:Label>
               <asp:Label ID="lbluploadType" runat="server" Visible="false"  Text="Label"></asp:Label>
                  <br />   <br />
                    <table>
                        <tr> 
                            <td>  <asp:FileUpload ID="FileUpload1" CssClass="form-control " runat="server" /></td>
                            <td> <asp:LinkButton ID="btnAddFile" CssClass="btn btn-success btn-flat" runat="server"><i class="fa fa-upload"></i> Upload</asp:LinkButton></td>
                             
                        </tr>
                    </table> 
                           <asp:Label ID="lblcategoryguid" CssClass="hidden" runat="server" Text="Label"></asp:Label> 
                          
                   <asp:GridView ID="GVAttachments" CssClass="table table-bordered" Width="100%" OnRowCommand="GVAttachments_RowCommand" AutoGenerateColumns="false"  runat="server">
                          <Columns>
                              <asp:TemplateField HeaderText="File">
                                  <ItemTemplate>
                                      <asp:HyperLink ID="HlFileName" NavigateUrl='<%#Eval("FilePath") %>' Font-Size="Medium"  Target="_blank"  runat="server"><%#Eval("Original") %></asp:HyperLink>
                                  </ItemTemplate>
                              </asp:TemplateField> 
                              <asp:BoundField DataField="DateUploaded" ItemStyle-HorizontalAlign="Right"  ItemStyle-Font-Size="Medium"  SortExpression="DateUploaded" HeaderText="Date" />
                              <asp:TemplateField HeaderText="Remove">
                                  <ItemTemplate>
                                      <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-xs" CommandArgument='<%#Eval("id") %>' OnClientClick="return confirm ('Remove Attachment?')" data-toggle="tooltip" title="Remove" CommandName="Remove" runat="server"><i class="fa fa-close"></i></asp:LinkButton>
                                  </ItemTemplate>
                              </asp:TemplateField>
                          </Columns>
                       <EmptyDataTemplate>
                           <h5><i class="fa fa-close"></i> No Files.</h5>
                       </EmptyDataTemplate>
                      </asp:GridView>
                  

              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
              </div>
            </div>

          </div>
        </div>
  
    <!-- **********************************************  Upload Modal ********************************************** -->




      <!--********************************************** Map Modal ********************************************** -->

          <div id="MapModal" class="modal fade" role="dialog">
             
          <div class="modal-dialog modal-lg">

          
            <div class="modal-content">
              <div class="modal-header" style="background-color:#9b59b6">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title" style="color:white "><i class="fa fa-map-marker "></i> <asp:Label ID="MapIndicator" runat="server" Text=""></asp:Label> </h4>
              </div>
              <div class="modal-body">
                  <asp:Label ID="lblAddress" runat="server" Visible="false" Text="Label"></asp:Label>  
                     <asp:TextBox ID="lblLatitude" runat="server"  CssClass="hidden" Text=""></asp:TextBox> 
                  <asp:TextBox ID="lblLongitude" runat="server" CssClass="hidden" Text=""></asp:TextBox>

            
                  <div id="LoogleMap" style="width:100%;height:400px;"></div>

                    <script>
                        function myMap() {

                            var lat = $('#<%=lblLatitude.ClientID%>').val(); 
                            var long = $('#<%=lblLongitude.ClientID%>').val();


                            var myCenter = new google.maps.LatLng(lat, long);
                            var mapCanvas = document.getElementById("LoogleMap");
                            var mapOptions = { center: myCenter, zoom: 15 };
                            var map = new google.maps.Map(mapCanvas, mapOptions);
                            var marker = new google.maps.Marker({ position: myCenter });
                            marker.setMap(map); 
                        }
                    </script>
                     <script src="https://maps.googleapis.com/maps/api/js?key=AIzaSyDZCfCD6PNXY4YzpzVRL4bX1Mx45hoKneE&callback=myMap"></script>


                 
                  

                  

              </div>
              <div class="modal-footer">
                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
              </div>
            </div>

          </div> 

          </div>
       

     <!--********************************************** Map Modal ********************************************** -->




     <!-- ********************************************** Final Upload PDS Modal ********************************************** -->
            
           <div id="FinalModal" class="modal fade" role="dialog">
          <div class="modal-dialog modal-lg">

          
            <div class="modal-content">
              <div class="modal-header" style="background-color:#3498db; ">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title" style="color:white "><i class="fa fa-upload"></i> Upload Personal Data Sheet</h4>
              </div>
              <div class="modal-body">
                
                  <p style="font-size:17px">This section will send a copy of <asp:Label ID="lblPDSVersion2" ForeColor="BlueViolet"  runat="server" Text="Label"></asp:Label> PDS to HRD section.</p>
                  Upload a PDF Version of your PDS that you have downloaded from the System.
                          <div class="input-group">
                                <span class="input-group-addon"><i class="fa fa-upload"></i> </span>
                                <asp:FileUpload ID="UploadPDS" CssClass="form-control" runat="server" />
                              </div>
                
                  <br /> 
                      <div class="progress active">
                    <div class="progress-bar progress-bar-primary progress-bar-striped" role="progressbar" aria-valuenow="40" aria-valuemin="0" aria-valuemax="100" style="height: 40%">
                      <span class="sr-only">40%</span>
                    </div>
                  </div>
                  <br />
                  <div style ="text-align:center "> 
                      <asp:Button ID="btnSubmit" CssClass="btn btn-primary btn-lg" Width="200" OnClientClick="return confirm('Are you sure you want to Submit this PDS.')" runat="server" Text="Upload" />
                  </div>
                   <br />  
              </div>
              <div class="modal-footer">
               
              </div>
            </div>

          </div>
        </div>
  
      <!-- ********************************************** Final Upload PDS Modal ********************************************** -->





      <!-- ********************************************** Edit Modal ********************************************** -->
   

           <div id="EditModal" class="modal fade" role="dialog">
          <div class="modal-dialog  ">

          
            <div class="modal-content">
              <div class="modal-header" style="background-color:#e67e22; ">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title" style="color:white "><i class="fa fa-edit"></i> Edit - <asp:Label ID="lblAchievement" runat="server" Text="Label"></asp:Label> </h4>
              </div>
              <div class="modal-body">
                
                   <p>Edit your Information below.</p>

                  <asp:Label ID="lblAchievementGuid" runat="server" Visible="false"  Text="Label"></asp:Label>

                  <asp:MultiView ID="MvEdit" runat="server">


                      <%-- Education --%>

                      <asp:View ID="View16" runat="server">
                           <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td>Level</td>
                                    <td>
                                        <asp:DropDownList ID="SchoolLevel1" CssClass="form-control " runat="server">
                                        </asp:DropDownList> 

                                    </td>
                                </tr>
                               <tr>
                                   <td>Name School  </td>
                                   <td> <asp:TextBox ID="SchoolName1" CssClass="form-control "  runat="server"></asp:TextBox></td>
                               </tr>
                                 <tr>
                                   <td> Period of Attendance </td>
                                    
                               </tr>
                                 <tr>
                                   <td>From</td>
                                   <td>
                                        <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="SchoolFrom1" runat="server"  CssClass="cal_Theme1"   TargetControlID="SchoolFrom1" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                       <asp:TextBox ID="SchoolFrom1" CssClass="form-control "  AutoComplete="Off"  placeholder="MM/dd/yyyy" runat="server"></asp:TextBox></td>
                               </tr>
                               <tr>
                                   <td>To</td>
                                   <td> <asp:CalendarExtender ID="CalendarExtender2" PopupButtonID="SchoolTo1" runat="server"   CssClass="cal_Theme1"  TargetControlID="SchoolTo1" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                       <asp:TextBox ID="SchoolTo1" CssClass="form-control "  AutoComplete="Off"  placeholder="MM/dd/yyyy" runat="server"></asp:TextBox></td>
                               </tr>
                               <tr>
                                   <td> Highest Level  <small>(if not graduated) </small></td>
                                   <td> <asp:TextBox ID="HighestLevel1" CssClass="form-control "  runat="server"></asp:TextBox></td>
                               </tr>
                               <tr>
                                   <td> Year Graduated</td>
                                   <td> <asp:TextBox ID="YearGraduated1" CssClass="form-control "  runat="server"></asp:TextBox></td>
                               </tr>
                              <tr>
                                  <td>Basic Education/Degree/Course </td>
                                  <td><asp:TextBox ID="DegreeCourse1" CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td>Scholarship/ Academics Honors Received</td>
                                 <td> <asp:TextBox ID="Scholarship1" CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                             
                               </table>
                      </asp:View>

                     

                        <%-- Eligibility --%>

                      <asp:View ID="View17" runat="server">
                          <table  class="table table-bordered" >
                           
                            <tr>
                               <td colspan="10"> Career Service/ RA 1080 (Board/ Bar) Under Special Law/ CES/ CSEE Barangay Eligibility / Drivers Liscence  </td>

                            </tr>
                              <tr>  
                                  
                                  <td colspan="10"> <asp:TextBox ID="Eligibility1" placeholder="Eligibility goes here" CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td>Rating</td>
                                  <td><asp:TextBox ID="Ratings1" CssClass="form-control "   runat="server"></asp:TextBox></td>
                              </tr>
                              <tr> 
                                  <td>Date of Examination / Conferment</td>
                                   <td> <asp:TextBox ID="ExaminationDate1" CssClass="form-control " runat="server"></asp:TextBox> <asp:CalendarExtender ID="CalendarExtender3" PopupButtonID="ExaminationDate1" runat="server"   CssClass="cal_Theme1"  TargetControlID="ExaminationDate1" Format="MM/dd/yyyy"></asp:CalendarExtender> </td>
                              </tr>
                               <tr> 
                                  <td>Place of Examination</td>
                                   <td><asp:TextBox ID="ExaminationPlace1" CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td> LICENSE (if applicable) </td>
                              </tr>
                               <tr> 
                                  <td>Number</td>
                                   <td><asp:TextBox ID="ExamNumber1" CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td>Date of Validity</td>
                                    <td><asp:TextBox ID="ExamValidDate1" CssClass="form-control "  AutoComplete="Off"  runat="server"></asp:TextBox>
                                        <asp:CalendarExtender ID="CalendarExtender4" PopupButtonID="ExamValidDate1" runat="server"  CssClass="cal_Theme1"   TargetControlID="ExamValidDate1" Format="MM/dd/yyyy"></asp:CalendarExtender> 
                                    </td>
                              </tr>
                                 
                               
                          </table>
                      </asp:View>


                       <%-- Work Experience --%>

                      <asp:View ID="View18" runat="server">
                          <table class="table table-bordered">
                              <tr>
                                  <td>Position Title</td>
                                   <td><asp:TextBox ID="PotistionTitle1" CssClass="form-control " placeholder="Type Here.." runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td> Status of Appoinment</td>
                                   <td> <asp:DropDownList ID="WorkAppointment1" CssClass="form-control" runat="server"></asp:DropDownList></td>
                              </tr>
                              <tr>
                                  <td> Period of Attendance:</td>
                              </tr>
                              <tr>
                                  <td>From</td>
                                   <td> <asp:TextBox ID="WorkFrom1" CssClass="form-control " placeholder="MM/dd/yyyy"  AutoComplete="Off"  runat="server"></asp:TextBox><asp:CalendarExtender ID="CalendarExtender5" PopupButtonID="WorkFrom1" runat="server"   CssClass="cal_Theme1"  TargetControlID="WorkFrom1" Format="MM/dd/yyyy"></asp:CalendarExtender></td>
                              </tr>
                              <tr>
                                  <td>To</td>
                                   <td><asp:TextBox ID="WorkTo1" CssClass="form-control "  AutoComplete="Off"  placeholder="MM/dd/yyyy" runat="server"></asp:TextBox> <asp:CalendarExtender ID="CalendarExtender6" PopupButtonID="WorkTo1" runat="server"   CssClass="cal_Theme1"  TargetControlID="WorkTo1" Format="MM/dd/yyyy"></asp:CalendarExtender></td>
                              </tr>
                              <tr>
                                  <td colspan="10">DEPARTMENT / AGENCY / OFFICE / COMPANY (Write in full/Do not abbreviate)</td>
                              </tr>
                              <tr>
                                  <td colspan="10"><asp:TextBox ID="WorkDepartment1" placeholder="Type Here.." CssClass="form-control " runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                  <td>Gov't Service</td>
                                   <td><asp:CheckBox ID="isGov1" runat="server" /> <small><label style="color:red;">Check if Yes</label></small></td>
                              </tr>
                              <tr>
                                    <td colspan="10">Pay grade (if applicable)& Step (Format "00-0")/ Increment</td>
                              </tr>
                                  <tr>
                                    
                                       <td colspan="10"> <asp:TextBox ID="Paygrade1" CssClass="form-control" runat="server"></asp:TextBox></td>
                                  </tr>
                                
                                <tr>
                                    <td>Montly Salary  </td>
                                    <td  >  <asp:TextBox ID="MonthlySalary1" CssClass="form-control" placeholder="0.00"    onkeypress="return num(event);" ondrop="return false;" onkeyup="javascript:this.value=Mask(this.value);" runat="server"></asp:TextBox></td>
                                   
                                </tr>

                          </table>
                      </asp:View>


                     <%-- Voluntary Experience --%>

                      <asp:View ID="View19" runat="server">
                         <table class="table table-bordered ">
                             
                             <tr>
                                 <td colspan="10">Name & Address of Organization (Write in full) </td>
                             </tr>
                             <tr>
                                 
                                 <td colspan="10"> <asp:RequiredFieldValidator id="RequiredFieldValidator5" runat="server"  ControlToValidate="VoluntaryOrg"  ValidationGroup="Voluntary"  Display="Dynamic"   ForeColor="Red"><i class="fa fa-exclamation"></i></asp:RequiredFieldValidator><asp:TextBox ID="VoluntaryOrg1" placeholder="Voluntary here"  CssClass="form-control " runat="server"></asp:TextBox></td>
                             </tr> 
                                <tr>
                                 <td>From</td>
                                 <td> <asp:TextBox ID="VoluntaryFrom1"  AutoComplete="Off" placeholder="MM/dd/yyyy" CssClass="form-control" runat="server"></asp:TextBox>
                                                 <asp:CalendarExtender ID="CalendarExtender7" PopupButtonID="VoluntaryFrom1"  runat="server"  CssClass="cal_Theme1"   TargetControlID="VoluntaryFrom1" Format="MM/dd/yyyy"></asp:CalendarExtender> </td>
                             </tr> 
                                <tr>
                                 <td>To</td>
                                 <td><asp:TextBox ID="VoluntaryTo1" placeholder="MM/dd/yyyy"  AutoComplete="Off"  CssClass="form-control" runat="server"></asp:TextBox>
                                     <asp:CalendarExtender ID="CalendarExtender8" PopupButtonID="VoluntaryTo1" runat="server"   CssClass="cal_Theme1"  TargetControlID="VoluntaryTo1" Format="MM/dd/yyyy"></asp:CalendarExtender> </td>
                             </tr> 
                                <tr>
                                 <td>Hours</td>
                                 <td> <asp:TextBox ID="VoluntaryHours1" CssClass="form-control"    runat="server"></asp:TextBox></td>
                             </tr> 
                                <tr>
                                 <td>POSITION / NATURE OF WORK</td>
                                 <td><asp:TextBox ID="VoluntaryPosition1" CssClass="form-control"   runat="server"></asp:TextBox></td>
                             </tr> 
                               
                         </table>
                      </asp:View>


                        <%-- Trainings --%>

                      <asp:View ID="View20" runat="server">
                          <table class="table table-bordered "> 
                               <tr>
                                   <td colspan="10">Title Of Learning Development Interventions / Training Programs (Write in full) </td>
                                </tr>
                              <tr>
                                  <td colspan="10"><asp:TextBox ID="TrainingTitle1" CssClass="form-control " placeholder="Title of Training here." runat="server"></asp:TextBox></td>
                              </tr>
                              <tr>
                                   <td>From</td>
                                   <td><asp:TextBox ID="TrainingFrom1" CssClass="form-control " placeholder="MM/dd/yyyy" AutoComplete="Off" runat="server"></asp:TextBox> 
                                            <asp:CalendarExtender ID="CalendarExtender9" PopupButtonID="TrainingFrom1" runat="server"  CssClass="cal_Theme1"   TargetControlID="TrainingFrom1" Format="MM/dd/yyyy"></asp:CalendarExtender> </td>
                               </tr>
                              <tr>
                                   <td>To</td>
                                   <td><asp:TextBox ID="TrainingTo1" CssClass="form-control "   placeholder="MM/dd/yyyy" AutoComplete="Off" runat="server"></asp:TextBox> 
                                                 <asp:CalendarExtender ID="CalendarExtender10" PopupButtonID="TrainingTo1" runat="server"   CssClass="cal_Theme1"  TargetControlID="TrainingTo1" Format="MM/dd/yyyy"></asp:CalendarExtender> </td>
                               </tr>
                              <tr>
                                  <td>Hours</td>
                                  <td><asp:TextBox ID="TrainingHours1" CssClass="form-control " TextMode="Number"  runat="server"></asp:TextBox></td>
                              </tr> 
                                   <tr>
                                  <td>Country</td>
                                  <td> <asp:DropDownList ID="TrainingCountry1" CssClass="form-control " runat="server"></asp:DropDownList></td>
                              </tr> 
                              <tr>
                                   <td >Type of LD  </td>  <td  >  <asp:TextBox ID="TrainingLD1" CssClass="form-control "  placeholder="Managerial/ Supervisory/Technical/etc"  runat="server"></asp:TextBox> </td>
                                
                              </tr>
                              <tr>
                                    <td >   Sponsors     </td>  <td >  <asp:TextBox ID="TriningSponsors1" CssClass="form-control "  placeholder="Write in full"  runat="server"></asp:TextBox> </td>
                            
                              </tr>
                          </table>
                      </asp:View>


                     <%-- Others --%>

                      <asp:View ID="View21" runat="server">

                      </asp:View>



                  </asp:MultiView>
                       
                 
              </div>
              <div class="modal-footer">
                  <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150" runat="server">Save</asp:LinkButton>
              </div>
            </div>

          </div>
        </div>


        <!-- ********************************************** Edit Modal ********************************************** -->
   




                                     
                         </div>


                        </div>
                    </div>
                </div>
            </section>





     <%-- Modal Opener --%>

    
        <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        } 
        function uModal() {
            $('#uploadModal').modal('show');
        }
        function fModal() {
            $('#FinalModal').modal('show');
        } 
        function zModal() {
            $('#MapModal').modal('show');
        }
        function xModal() {
            $('#EditModal').modal('show');
        }
        $(document).ready(function () {
            $('input').iCheck({
                checkboxClass: 'icheckbox_flat-blue',
                radioClass: 'iradio_flat-blue'
            });
        });
    </script>
    
     
   
</asp:Content>


  
