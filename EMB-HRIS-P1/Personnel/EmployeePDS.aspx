<%@ Page Title="" Language="VB" MasterPageFile="~/Personnel/site.master" MaintainScrollPositionOnPostback="true" AutoEventWireup="false" CodeFile="EmployeePDS.aspx.vb" Inherits="Personnel_EmployeePDS" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <br />

     
    <%-- Hidden Values --%> 
    <asp:Label ID="lblPDSguid" CssClass="hidden " runat="server" Text="Label"></asp:Label> 
    <%-- / Hidden Values --%>
 
     
    

    
   
           <section class="content">

           <div class="box box-primary"> 
                 <div class="box-header with-border" >
      
               <div class="row  " >
                      <div class="col-md-2 ">
                         
                                 <asp:Image ID="UserImage"  CssClass="profile-user-img img-responsive img-circle"  Width="110" Height="110" runat="server" />  
                             
                      </div>
                          <div class="col-md-4">
                                  <asp:Label ID="lblName" Font-Size="X-Large"     runat="server" Text="Label"></asp:Label>  <br />
                                 <asp:Label ID="lblPosition" runat="server" Text="Label"></asp:Label> <br />
                                   <asp:Label ID="lblOffice" runat="server" Text="Label"></asp:Label>
                               
                          </div>
                    
    
                </div>
                     </div> 
           </div>

              
            <div class="row">
                
                <div class="col-md-12">
                    <div class="box box-success ">
                        

       <div class="box-header with-border" >
            
         <div class="pull-right ">

             <table>
                 <tr>
                     <td> Go To&nbsp;&nbsp;<i class="fa fa-chevron-circle-right "></i>&nbsp;&nbsp;</td>
                     <td>

        <asp:Dropdownlist ID="ddlMenu" AutoPostBack="true" Width="350px" CssClass="form-control " Font-Size="Medium"      runat="server">
                 <asp:ListItem >Basic Information</asp:ListItem>
                 <asp:ListItem >Family</asp:ListItem>
                 <asp:ListItem >Education</asp:ListItem>
                 <asp:ListItem >Eligibility</asp:ListItem>
                 <asp:ListItem >Work Experience</asp:ListItem>
                 <asp:ListItem >Trainings</asp:ListItem>
                 <asp:ListItem >Other Information</asp:ListItem>
                 <asp:ListItem >Reference / Government IDs</asp:ListItem>
                 <asp:ListItem >Attachments</asp:ListItem> 
             </asp:Dropdownlist>

                     </td>
                 </tr>
             </table>

           
            
             
              </div>

           <div class="pull-left">
         
               <table>
                   <tr>
                       <td>      <asp:LinkButton ID="btnTags" CssClass="btn btn-success btn-flat" data-toggle="modal" data-target="#tagModal" runat="server">Tags</asp:LinkButton></td>
                       <td>  <asp:LinkButton ID="btnPdsActions" CssClass="btn btn-success btn-flat"  runat="server">Revision</asp:LinkButton></td>
                   </tr>
               </table>


           </div>


           
        <div id="tagModal" class="modal fade" role="dialog">
          <div class="modal-dialog "> 
            <div class="modal-content">
              <div class="modal-header bg-green">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-tag"></i> Tag User </h4>
              </div>
              <div class="modal-body">
                  <p>Tag this Employee from one of the following items if applicable.</p>
               <table class="table">
                   <tr>
                       <td> <asp:CheckBox ID="ckKeyPersonnel" Text="&nbsp;&nbsp;Key Personnel" runat="server" /></td> 
                       <td>Division Chief / Director</td>
                   </tr>
                   <tr>
                       <td> <asp:CheckBox ID="ckSubKeyPersonnel" Text="&nbsp;&nbsp;Sub Key Personnel" runat="server" /></td>
                       <td>Section Chief</td>
                   </tr>
                   <tr>
                       <td><asp:CheckBox ID="ckDetailed" Text="&nbsp;&nbsp;Detailed" runat="server" />       </td>
                       <td> <asp:DropDownList ID="DetailedOffice" CssClass="form-control" runat="server"></asp:DropDownList>   </td>
                   </tr>
                    <tr>
                       <td> <asp:CheckBox ID="ckRetired" Text="&nbsp;&nbsp;Retired" runat="server" /></td>
                       <td> <asp:TextBox ID="txtRetired" CssClass="form-control" placeholder="Date Retired"  runat="server"></asp:TextBox>
                             <asp:CalendarExtender ID="c1" PopupButtonID="txtRetired"  PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="txtRetired" Format="MM/dd/yyyy"></asp:CalendarExtender>
                       </td>
                   </tr>
                    <tr>
                       <td> <asp:CheckBox ID="ckResigned" Text="&nbsp;&nbsp;Resigned" runat="server" /></td>
                       <td> <asp:TextBox ID="txtResigned" CssClass="form-control"  placeholder="Date Resigned" runat="server"></asp:TextBox>
                              <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtResigned"  PopupPosition="TopLeft"   CssClass="cal_Theme1"   runat="server" TargetControlID="txtResigned" Format="MM/dd/yyyy"></asp:CalendarExtender>
                       </td>
                   </tr>
                    <tr>
                       <td> <asp:CheckBox ID="ckPreviousKeyPersonnel" Text="&nbsp;&nbsp;Previous Key Personnel" runat="server" /></td> 
                       <td>Previous Division Chief / Director</td>
                   </tr>
                   <tr>
                       <td> <asp:CheckBox ID="ckPreviousSubKeyPersonnel" Text="&nbsp;&nbsp;Previous Sub Key Personnel" runat="server" /></td>
                       <td>Previous Section Chief</td>
                   </tr>	
               </table>
              </div>
              <div class="modal-footer">
                  <asp:LinkButton ID="btnSaveTags" CssClass="btn btn-primary btn-flat" Width="150" runat="server">Save</asp:LinkButton>
              </div>
            </div>

          </div>
        </div>


                <br />  
                  
          
              <asp:MultiView ID="MultiView1" runat="server">

          <%-- PERSONAL INFORMATION --%>
                  <asp:View ID="View1" runat="server">
                             
                            <table width="100%"  class="table table-bordered" style="font-size:14px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white"  >
                                      <h4>I. PERSONAL INFORMATION </h4>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1">Surname</td><td colspan="10"> <asp:Label ID="Surname" ForeColor="Green"   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td colspan="1">First name</td><td colspan="4"> <asp:Label ID="Firstname" ForeColor="Green"    runat="server"></asp:Label></td>
                                    <td colspan="1">Extension Name</td><td colspan="4"> <asp:Label ID="Extensioname" ForeColor="Green"  placeholder="eg: Sr. JR."    runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    
                                    <td colspan="1">Middle name</td><td colspan="4"> <asp:Label ID="Middlename" ForeColor="Green"   runat="server"></asp:Label></td>
                                      <td colspan="1"><i class="fa fa-close"></i> Title</td><td colspan="4"> <asp:Label ID="Titles" ForeColor="Green"  placeholder="eg: Egnr, Atty, Doctor, etc...."   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td colspan="1">Citizenship</td><td colspan="8" style="font-size:14px"> <asp:CheckBox ID="isFilipino"   Enabled="false" Text="Filipino" runat="server" />&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="isDual"   Enabled="false"  Text="Dual Citizenship" runat="server" />&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="isBirth"   Enabled="false"  Text="by Birth" runat="server" />&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="isNaturralized"   Enabled="false"  Text="by Naturalization" runat="server" />&nbsp;&nbsp;&nbsp;</td>
                                    <td colspan="1">Indicate Country   <asp:Label ID="Countries" ForeColor="Green"   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td colspan="1">Date of Birth</td> <td colspan="4"> <asp:Label ID="DateofBirth" ForeColor="Green"   placeholder="Click to Open Calendar" runat="server"></asp:Label>    
                                                    
                                    </td>
                                     
                                    <td colspan="1">Sex / Gender</td>  <td colspan="4">     <asp:RadioButton ID="isMale" GroupName="Gender" Text="Male" Enabled="false" runat="server" /> <asp:RadioButton ID="isFemale" Enabled="false" GroupName="Gender" Text="Female" runat="server" /> </td>
                                </tr>
                                <tr>
                                     <td colspan="1" >Place of Birth</td> <td colspan="4" > <asp:Label ID="BirthPlace" ForeColor="Green"     runat="server"></asp:Label>    
                                                           </td>
                                </tr>
                                <tr>
                                    <td colspan="1">Civil Status</td><td  colspan="10">  
                                        <table width="60%">
                                            <tr>
                                                <td><asp:RadioButton ID="isSingle" Enabled="false"  GroupName="Status" Text="Single" runat="server" /></td>
                                                <td><asp:RadioButton ID="isMarried" Enabled="false"  GroupName="Status" Text="Married" runat="server" /></td>
                                                <td><asp:RadioButton ID="isWidowed" Enabled="false" GroupName="Status" Text="Widowed" runat="server" /></td>
                                                <td><asp:RadioButton ID="isSeparated" Enabled="false"  GroupName="Status" Text="Separated" runat="server" /></td>
                                                <td><asp:RadioButton ID="isOthers" Enabled="false"  GroupName="Status" Text="Others" runat="server" /></td>
                                                <td><asp:Label ID="OthersRemark" Enabled="false"   placeholder="If other type here" runat="server"></asp:Label></td>
                                            </tr>
                                        </table>
                                     </td>
                                </tr>
                                <tr>
                                    <td colspan="1"><i class="fa fa-close"></i>  Religion   </td><td colspan="4">
                                        <asp:Label ID="Religions"  ForeColor="Green"   runat="server">
                                                     
                                             </asp:Label>
                                                                 </td>
                                      <td colspan="1"><i class="fa fa-close"></i> Political Beliefs / Ideology  </td><td colspan="4">
                                        <asp:Label ID="Political"   ForeColor="Green"  runat="server">
                                                     
                                             </asp:Label>
                                                                 </td>

                                </tr>
                                <tr>
                                    <td colspan="12"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="5" style="background-color:#34495e; color:white" >  <h5> <i class="fa fa-home"></i> RESIDENTIAL ADDRESS</h5></td>
                                    <td colspan="6" style="background-color:#34495e; color:white" > <h5><i class="fa fa-home"></i> PERMANENT ADDRESS</h5></td>
                                </tr>
                                <tr>
                                    <td colspan="5">
                                        <table width="100%" style="font-size:13px" >
                                          
                                            <tr>
                                                <td>House/Block/Lot No.</td>  <td> <asp:Label ID="ResidentialLotNo"  ForeColor="Green"  runat="server"></asp:Label> </td>
                                            </tr>
                                            <tr>
                                                <td>Street</td>
                                                <td><asp:Label ID="ResidentialStreet" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                 <td>Subdivision/Village</td>
                                                <td><asp:Label ID="ResidentialSubdivision" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                  <td>Barangay</td>
                                                <td><asp:Label ID="ResidentialBarangay" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                            <tr> 
                                                 <td>City/Municipality</td>
                                                <td> <asp:Label ID="ResidentialCity" ForeColor="Green"   runat="server"></asp:Label></td>
                                                
                                            </tr>
                                              <tr>
                                                  <td>Province</td>
                                                <td><asp:Label ID="ResidentialProvince" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                             <tr> 
                                                 <td>ZipCode</td>
                                                <td><asp:Label ID="ResidentialZipCode" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                             <tr> 
                                                 <td>Latitude</td>
                                                <td><asp:Label ID="ResidentialLatitude" ForeColor="Green"  runat="server"></asp:Label></td>
                                            </tr>
                                              <tr> 
                                                 <td>Longitude</td>
                                                <td><asp:Label ID="ResidentialLongitude" ForeColor="Green"  runat="server"></asp:Label></td>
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
                                                <td>House/Block/Lot No.</td>  <td> <asp:Label ID="PermanentLotNo" ForeColor="Green"   runat="server"></asp:Label> </td>
                                            </tr>
                                            <tr>
                                                <td>Street</td>
                                                <td><asp:Label ID="PermanentStreet"  ForeColor="Green"  runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                 <td>Subdivision/Village</td>
                                                <td><asp:Label ID="PermanentSubdivision" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                            <tr>
                                                  <td>Barangay</td>
                                                <td><asp:Label ID="PermanentBarangay"  ForeColor="Green"  runat="server"></asp:Label></td>
                                            </tr>
                                            <tr> 
                                                 <td>City/Municipality</td>
                                                <td><asp:Label ID="PermanentCity" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                               <tr>
                                                  <td>Province</td>
                                                <td><asp:Label ID="PermanentProvince" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                                <tr> 
                                                 <td>ZipCode</td>
                                                <td><asp:Label ID="PermanentZipCode" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                                  <tr> 
                                                 <td>Latitude</td>
                                                <td><asp:Label ID="PermanentLatitude" ForeColor="Green"   runat="server"></asp:Label></td>
                                            </tr>
                                              <tr> 
                                                 <td>Longitude</td>
                                                <td><asp:Label ID="PermanentLongitude" ForeColor="Green"  runat="server"></asp:Label></td>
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
                                    <td colspan="12" style="background-color:#34495e; color:white" ><h5>Others</h5></td>
                                </tr>
                                <tr>
                                    <td colspan="1">Height (m) </td>
                                    <td colspan="3">
                                           <div class="input-group">
                                         <asp:Label ID="Height" placeholder="in Meters" ForeColor="Green"   runat="server"></asp:Label>  
                                               
                                               </div>
                                    </td>
                                    <td colspan="1  ">Weight (kg)</td>
                                    <td colspan="3"> 
                                           <div class="input-group">
                                         <asp:Label ID="Weight" placeholder="in kilograms" ForeColor="Green"   runat="server"></asp:Label>  
                                              
                                               </div>
                                        </td>
                                      <td colspan="1">BloodType</td>
                                    <td colspan="3"> <asp:Label ID="BloodType"  ForeColor="Green"   runat="server">
                                                        </asp:Label></td>
                                    
                                  
                                     </tr>
                                <tr>
                                      <td colspan="1"><i class="fa fa-close"></i> Shirt Size </td>
                                    <td colspan="3"><asp:Label ID="ShirtSize"  ForeColor="Green"   runat="server">
                                                        </asp:Label>
                                        </td>
                                        <td colspan="1"><i class="fa fa-close"></i> Shoe Size <small>(US Size)</small></td>
                                    <td colspan="3"><asp:Label ID="ShoeSize"  ForeColor="Green"   runat="server">
                                                            </asp:Label>
                                        </td>
                                         <td class="hidden" colspan="1"><i class="fa fa-close"></i> Color </td>
                                    <td class="hidden" colspan="3"><asp:Label ID="Colors"       runat="server">
                                                           </asp:Label>
                                        </td>

                                </tr>
                                <tr>
                                    <td colspan="12"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white" >
                                        <h5>ID's / Identification Numbers</h5>
                                    </td>
                                </tr>
                                            
                                <tr>
                                    <td colspan="1">GSIS </td>
                                    <td colspan="3"> <asp:Label ID="GSISNo" ForeColor="Green"    runat="server"></asp:Label>   </td>
                                    <td colspan="1  ">Pag IBIG</td>
                                    <td colspan="3"> <asp:Label ID="PagIBIGNo"  ForeColor="Green"     runat="server"></asp:Label> </td>
                                     <td colspan="1">Phil Health</td>
                                    <td colspan="3"> <asp:Label ID="PhilhealthNo" ForeColor="Green"     runat="server"></asp:Label> </td>
                                    
                                    </tr>
                                <tr>
                                    <td colspan="1"> SSS   </td>
                                    <td colspan="3"> <asp:Label ID="SSSNo"  ForeColor="Green"   runat="server"></asp:Label>   </td>
                                    <td colspan="1  ">Tin  </td>
                                    <td colspan="3"> <asp:Label ID="TinNo"   ForeColor="Green"   runat="server"></asp:Label> </td>
                                     <td colspan="1">Employee/Agency No.</td>
                                    <td colspan="3"> <asp:Label ID="AgencyNo"  ForeColor="Green"     runat="server"></asp:Label> </td>
                                    
                                    </tr>
                                   <tr>
                                    <td colspan="11"><br /></td>
                                </tr>
                                    <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white"  >
                                      <i class="fa  fa-mobile"></i> Contacts
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="1"> Phone</td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-phone"></i></span>
                                        <asp:Label ID="PhoneContact"  ForeColor="Green"  runat="server"></asp:Label> 
                                              </div>
                                    </td>
                                     <td  colspan="1"> Mobile</td>
                                    <td  colspan="3">
                                         <div class="input-group">
                                           <span class="input-group-addon"> +63 </span>
                                      <asp:Label ID="Mobile"  ForeColor="Green"  runat="server"></asp:Label> 
                                             </div>  
                                    </td>
                                     <td colspan="1"> Email</td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-envelope"></i></span>
                                        <asp:Label ID="Email" ForeColor="Green"   runat="server"></asp:Label> 
                                              </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="11"><br /></td>
                                </tr>
                                  <tr class="hidden">
                                    <td colspan="12" >
                                     <h5> <i class="fa  fa-picture-o"></i> Government ID <small> (i.e.Passport, GSIS, SSS, PRC, Driver's License, etc.)</small></h5>
                                    </td>
                                </tr>
                                <tr  class="hidden">
                                     <td colspan="1"> Id no.</td>
                                      <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-picture-o"></i></span>
                                        <asp:Label ID="IDno"  ForeColor="Green"  placeholder="ID no." runat="server"></asp:Label> 
                                              </div>
                                    </td>
                                     <td colspan="1"> Government ID</td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-picture-o"></i></span>
                                        <asp:Label ID="GovID" ForeColor="Green"   runat="server"></asp:Label> 
                                              </div>
                                    </td>
                                    <td colspan="1"> Issuance Date</td>
                                    <td  colspan="3">
                                          <div class="input-group">
                                           <span class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                        <asp:Label ID="IssuanceDate" ForeColor="Green"    placeholder="MMM dd, yyyy" runat="server"></asp:Label> 
                                              </div>
                                       
                                    </td>
                                    </tr>
                            </table> 
                      <hr />
                             
                  </asp:View>           
          <%-- // PERSONAL INFORMATION --%>

                   


            <%-- Family --%>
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
                                 
                            <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white" >
                                     <h4> II. FAMILY BACKGROUND</h4>
                                    </td>
                                </tr>

                                <%-- Spouse --%>
                                <tr>
                                    <td colspan="10"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="10"  >
                                        <b>&nbsp; A. Spouse</b>
                                    </td>
                                </tr>
                                <tr>
                                    <td>  Surname</td> <td colspan="9"><asp:Label ID="SpouseSurname"   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td> First Name</td><td><asp:Label ID="SpouseFirstName"   runat="server"></asp:Label></td>
                                    <td> Name Extension (JR., SR)</td><td><asp:Label ID="SpouseExtension"   runat="server"></asp:Label></td>
                                </tr>
                                 <tr>
                                    <td> Middle Name</td> <td colspan="9"><asp:Label ID="SpouseMiddleName"   runat="server"></asp:Label></td>
                                </tr>
                                  <tr>
                                    <td> Occupation</td> <td colspan="9"><asp:Label ID="SpouseOcupation"   runat="server"></asp:Label></td>
                                </tr>
                                 <tr>
                                    <td> Employer / Business Name</td> <td colspan="9"><asp:Label ID="SpouseEmployer"   runat="server"></asp:Label></td>
                                </tr>
                                 <tr>
                                    <td> Business Address</td> <td colspan="9"><asp:Label ID="SpouseBuisinessAddress"   runat="server"></asp:Label></td>
                                </tr>
                                  <tr>
                                    <td> Telephone No.</td> <td colspan="9"><asp:Label ID="SpouseTelephone"   runat="server"></asp:Label></td>
                                </tr>
                                <%-- Father --%>

                                 <tr>
                                    <td colspan="10"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="10"  >
                                        <b>&nbsp; B. Father</b>
                                    </td>
                                </tr>
                                <tr>
                                    <td>  Surname</td> <td colspan="9"><asp:Label ID="FatherSurname"   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td> First Name</td><td><asp:Label ID="FatherFirstName"   runat="server"></asp:Label></td>
                                    <td> Name Extension (JR., SR)</td><td><asp:Label ID="FatherExtension"   runat="server"></asp:Label></td>
                                </tr>
                                 <tr>
                                    <td> Middle Name</td> <td colspan="9"><asp:Label ID="FatherMiddleName"   runat="server"></asp:Label></td>
                                </tr>

                                <%-- Mother --%>
                                  <tr>
                                    <td colspan="10"><br /></td>
                                </tr>
                                <tr>
                                    <td colspan="10"  >
                                        <b>&nbsp; C. Mother</b>
                                    </td>
                                </tr>
                                 <tr>
                                    <td>  Maiden Name</td> <td colspan="9"><asp:Label ID="MotherMaidenName"   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td>  Surname</td> <td colspan="9"><asp:Label ID="MotherSurname"   runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td> First Name</td><td><asp:Label ID="MotherFirstName"   runat="server"></asp:Label></td>
                                    <td> Name Extension (JR., SR)</td><td><asp:Label ID="MotherExtension"   runat="server"></asp:Label></td>
                                </tr>
                                 <tr>
                                    <td> Middle Name</td> <td colspan="9"><asp:Label ID="MotherMiddleName"   runat="server"></asp:Label></td>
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
                                  <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white"  >
                                     <h4> II. FAMILY BACKGROUND - CHILDRENS</h4>
                                    </td>
                                </tr>
                                        <tr>
                                    <td colspan="12"><br /></td>
                                </tr>
                           
                                <tr>
                                    <td colspan="10">
                                        <asp:GridView ID="GVChildren" Width="100%" Font-Size="12" OnRowCommand="GVChildren_RowCommand"  AutoGenerateColumns="false" CssClass="table table-bordered table-striped" runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="Name" HeaderText="Name of Child" />
                                                <asp:BoundField DataField="DateofBirth" DataFormatString="{0: MMM dd, yyyy}" HeaderText="Date of Birth" /> 
                                                 
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Children</h5>
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                      </table>

                           </asp:View>
                         <%-- //Children --%>



                       </asp:MultiView>


                 
                   </asp:View>
            <%-- // Family --%>

                   

           <%-- Education  --%>
                  <asp:View ID="View3" runat="server">
                         <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white"  >
                                      <h4>III. EDUCATION</h4>
                                    </td>
                                </tr>
                          
                             <tr>
                                 <td colspan="12">
                                     <asp:GridView ID="GVEducation" OnRowCommand="GVEducation_RowCommand" Font-Size="12px"  OnRowDataBound="GVEducation_RowDataBound" DataKeyNames="Guid"  AutoGenerateColumns="false" Width="100%" CssClass="table table-bordered table-striped " runat="server">
                                         <Columns>
                                            <asp:BoundField DataField="SchoolLevel" HeaderText="Level" SortExpression="Level" />
                                            <asp:BoundField DataField="School" HeaderText="School" SortExpression="School" />
                                            <asp:BoundField DataField="EducationDegree" HeaderText="Degree" SortExpression="EducationDegree" />
                                            <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0: MMM dd, yyy}" SortExpression="From1" />
                                            <asp:BoundField DataField="To1" HeaderText="To" DataFormatString="{0: MMM dd, yyy}" SortExpression="To1" />
                                            <asp:BoundField DataField="HighestLevel" HeaderText="Highest Level / Units Earned" SortExpression="HighestLevel" />
                                            <asp:BoundField DataField="YearGraduated" HeaderText="Year" SortExpression="YearGraduated" />
                                            <asp:BoundField DataField="Scholarship" HeaderText="Scholarship" SortExpression="Scholarship" />
                                          <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                   <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload"  CommandArgument='<%#Eval("Guid") %>'  CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                                 
                                             </ItemTemplate>
                                         </asp:TemplateField>

                                         </Columns>
                                           <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Education</h5>
                                            </EmptyDataTemplate>
                                     </asp:GridView>
                                 </td>
                             </tr>


                            </table>
                      <div>

                      </div>


                  </asp:View>
           <%-- // Education  --%>


                    

            <%-- Eligibilities  --%> 
                  <asp:View ID="View4" runat="server">
                            <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white" >
                                      <h4>IV. CIVIL SERVICE ELIGIBILITY</h4>
                                    </td>
                                </tr> 
                          
                                <tr>
                                    <td colspan="12">
                                    <asp:GridView ID="GVEligibility"  AutoGenerateColumns="false" Width="100%" Font-Size="12px" OnRowCommand="GVEligibility_RowCommand" OnRowDataBound="GVEligibility_RowDataBound" CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                            <asp:BoundField DataField="Eligibility" HeaderText="Eligibility" />
                                           <asp:TemplateField HeaderText="Rating">
                                               <ItemTemplate>
                                                   <asp:Label ID="Ratings" runat="server" >  <%#Eval("Rating") %> </asp:Label>% 
                                               </ItemTemplate>
                                           </asp:TemplateField>

                                            <asp:BoundField DataField="DateOfExamination" DataFormatString="{0: MMM, dd yyyy}" HeaderText="Date" />
                                            <asp:BoundField DataField="Place" ItemStyle-HorizontalAlign="Center"  HeaderText="Place" />
                                            <asp:BoundField DataField="LiscenceNo" ItemStyle-HorizontalAlign="Center"  HeaderText="Liscence No" />
                                            <asp:BoundField DataField="ValiedDate" DataFormatString="{0:MMM, dd yyyy}" HeaderText="Valid Date"   />
                                            <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                    <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                            </ItemTemplate>
                                         </asp:TemplateField>

                                        </Columns>
                                          <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Eligibility</h5>
                                            </EmptyDataTemplate>
                                     </asp:GridView>
                                    </td>
                                </tr>
                                </table>
                  </asp:View> 
           <%-- // Eligibilities --%>





          <%-- Work Experience  --%> 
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

                            <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white"  >
                                     <h4>V. WORK EXPERIENCE</h4>
                                    </td>
                                </tr> 
                                  
                                <tr>
                                    <td colspan="12"> 
                                         <asp:GridView ID="GVWorkExperience" OnRowCommand="GVWorkExperience_RowCommand" Font-Size="12px"  AutoGenerateColumns="false" Width="100%" OnRowDataBound="GVWorkExperience_RowDataBound"  CssClass="table table-bordered table-striped " runat="server">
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
                                                    <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                               
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                                  <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Work Experience</h5>
                                            </EmptyDataTemplate>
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
                                    <td colspan="12" style="background-color:#34495e; color:white" >
                                     <h4>VI. VOLUNTARY WORK OR INVOLVEMENT IN CIVIC / NON-GOVERNMENT / PEOPLE / VOLUNTARY ORGANIZATION/S</h4>
                                    </td>
                                </tr> 
                           
                                    <tr>
                                        <td colspan="12">
                                       <asp:GridView ID="GVVoluntaries"  OnRowCommand="GVVoluntaries_RowCommand" Font-Size="12px"  AutoGenerateColumns="false" Width="100%"     CssClass="table table-bordered table-striped " runat="server">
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
                                         
                                            <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                               <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Voluntary Works</h5>
                                            </EmptyDataTemplate>
                                             </asp:GridView>
                                        </td>
                                    </tr>
                                </table>
                            </asp:View>

                          <%-- // Voluntary --%>



                      </asp:MultiView>

                  </asp:View> 
           <%-- //  Work Experience  --%>


                 
                  
                  
            <%--   Training  --%> 
                  <asp:View ID="View8" runat="server">
                        
                      <br />
                      <div class="pull-right ">
                          <table>
                              <tr>
                                  <td>   <asp:LinkButton ID="btnTrainingView" Width="150" CssClass="btn btn-info btn-flat" runat="server">Training</asp:LinkButton></td>
                                  <td>   <asp:LinkButton ID="btnOtherView" Width="150"  CssClass="btn btn-info btn-flat" runat="server">Others </asp:LinkButton></td>
                              </tr>
                          </table>
                      </div>

                      <asp:MultiView ID="MultiView3" runat="server">

                          <%-- Trainings --%>
                          <asp:View ID="View10" runat="server">
                              <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12"  style="background-color:#34495e; color:white">
                                    <h4>VII. LEARNING AND DEVELOPMENT (L&D) INTERVENTIONS/TRAINING PROGRAMS ATTENDED</h4>  
                                    </td>
                                </tr> 
                         
                             <tr>
                                 <td colspan="12">
                                       <asp:GridView ID="GVTrainings"   OnRowCommand="GVTrainings_RowCommand"  Font-Size="12px"  AutoGenerateColumns="false" Width="100%"     CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                                <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Title"   HeaderText="Organization" /> 
                                           <asp:BoundField DataField="From1"   HeaderText="From" DataFormatString="{0:MMM, dd yyyy}" /> 
                                           <asp:BoundField DataField="To1"   HeaderText="To"  DataFormatString="{0:MMM, dd yyyy}" /> 
                                           <asp:BoundField DataField="Hours"   HeaderText="Hours" /> 
                                           <asp:BoundField DataField="Supervisory"   HeaderText="Type of LD" /> 
                                           <asp:BoundField DataField="Conducted"   HeaderText="Sponsors" /> 
                                         
                                            <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                                              </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                               <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Trainings</h5>
                                            </EmptyDataTemplate>
                                             </asp:GridView>
                                 </td>
                             </tr>
                              </table>

                          </asp:View>
                           <%-- // Trainings --%>


                            <%-- Skills --%>
                          <asp:View ID="View11" runat="server">

                             

                                 <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white" >
                                     <h4>VIII. OTHER INFORMATION</h4>
                                      
                                    </td>
                                </tr> 

                        <%-- Skills --%>
                             
                              <tr>
                                  <td colspan="12">Special Skills and Hobbies<br />
                                       
                                          <asp:GridView ID="GVSkills" AutoGenerateColumns="false" Width="100%" Font-Size="12px" OnRowCommand="GVSkills_RowCommand"    CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Others" HeaderText="SPECIAL SKILLS and HOBBIES" />  
                                            <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                              </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                                  <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Skills</h5>
                                            </EmptyDataTemplate>
                                             </asp:GridView>
                                      <br />    
                                  </td>
                                   </tr>
                                 

                        <%-- Recognitions --%>
                                     <tr>
                                    <td>Non-Academic Distinctions / Recognition (Write in full)<br />
                                         
                                          <asp:GridView ID="GVRecognition" AutoGenerateColumns="false" Width="100%" Font-Size="12px" OnRowCommand="GVSkills_RowCommand"    CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Others" HeaderText="NON-ACADEMIC DISTINCTIONS / RECOGNITION" />  
                                            <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                              </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                                <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Recognition</h5>
                                            </EmptyDataTemplate>
                                             </asp:GridView>
                                      <br />    
                                  </td>
                                     </tr>

                                     
                        <%-- Organization --%>
                                <tr>
                                 <td>Membership in Association / Organization (Write in full)<br />
                                      
                                       <br />
                                          <asp:GridView ID="GVMembership" AutoGenerateColumns="false" Width="100%" Font-Size="12px" OnRowCommand="GVSkills_RowCommand"    CssClass="table table-bordered table-striped " runat="server">
                                        <Columns>
                                             <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1 %>.
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Others" HeaderText="MEMBERSHIP IN ASSOCIATION/ORGANIZATION" />  
                                            <asp:TemplateField HeaderText="Attachments" >
                                             <ItemTemplate>
                                                 <asp:LinkButton ID="btnUpload" CssClass="btn btn-success btn-xs" data-toggle="tooltip" title="Upload" CommandArgument='<%#Eval("Guid") %>' CommandName="Upload" runat="server"><i class="fa fa-upload"></i></asp:LinkButton>
                                              </ItemTemplate>
                                         </asp:TemplateField>
                                            </Columns>
                                                <EmptyDataTemplate>
                                                <h5><i class="fa fa-close"> </i>No Membership</h5>
                                            </EmptyDataTemplate>
                                             </asp:GridView>
                                      <br />    
                                      
                                  </td>
                                </tr>
                                 
                                 
                                    
                                     </table>
                          </asp:View>
                           <%-- // Skills --%>

                      </asp:MultiView>
                      
                      
                    
                  </asp:View> 
             <%-- //  Training  --%>





            <%-- Surveys --%> 
                  <asp:View ID="View9" runat="server">
                         <table width="100%"  class="table table-bordered" style="font-size:17px">
                                <tr>
                                    <td colspan="12" style="background-color:#34495e; color:white" >
                                 <h4> IX. EVALUATION</h4>  </td>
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
                                     <asp:RadioButtonList ID="ThirdDegree"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="6">   b. within the fourth degree (for Local Government Unit - Career Employees)?	
                                      <br />
                                      <small> If YES, give details: </small>
                                     <asp:Label ID="DegreeRemark"   ForeColor="Red"    runat="server"></asp:Label>
                                 </td>
                                  <td  colspan="6">
                                      <asp:RadioButtonList ID="FourthDegree"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="12"  >.</td>
                             </tr>
                             
                               <tr>
                                 <td colspan="6"> a. Have you ever been found guilty of any administrative offense?	
                                       <br />
                                      <small> If YES, give details: </small>
                                     <asp:Label ID="OffenseRemarks"    ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                   <td colspan="6">
                                           <asp:RadioButtonList ID="Offense"  RepeatDirection="Horizontal"   Enabled="false"  runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                   </td>
                             </tr>
                             <tr>
                                 <td colspan="6">b. Have you been criminally charged before any court?
                                       <br />
                                      <small> If YES, give details: </small>
                                          <asp:Label ID="CourtDate"   Width="250" placeholder="Date Filed" ForeColor="Red"  runat="server"></asp:Label>
                                      <asp:Label ID="CourtRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                 <td colspan="6">
                                        <asp:RadioButtonList ID="Court"  RepeatDirection="Horizontal"   Enabled="false"  runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                 </td>
                             </tr>
                              <tr>
                                 <td colspan="12"  >.</td>
                             </tr>
                             <tr>
                                 <td colspan="6">Have you ever been convicted of any crime or violation of any law, decree, ordinance or regulation by any court or tribunal?
                                        <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="TribunalRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                 <td colspan="6">
                                        <asp:RadioButtonList ID="Tribunal"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                 </td>
                             </tr>
                             <tr>
                                 <td colspan="6">Have you ever been separated from the service in any of the following modes: resignation, retirement, dropped from the rolls, dismissal, termination, end of term, finished contract or phased out (abolition) in the public or private sector?
                                      <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="PrivateSectorRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                 <td colspan="6">
                                        <asp:RadioButtonList ID="PrivateSector"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList>  
                                 </td>
                             </tr>
                               <tr>
                                 <td colspan="12"  >.</td>
                             </tr>
                             <tr>
                                 <td>a. Have you ever been a candidate in a national or local election held within the last year (except Barangay election)?
                                      <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="BarangayElectionRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                  <td colspan="6">
                                       <asp:RadioButtonList ID="BarangayElection"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                             </tr>
                              <tr>
                                 <td colspan="6">b. Have you resigned from the government service during the three (3)-month period before the last election to promote/actively campaign for a national or local candidate?
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="LocalCandidateRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                   <td colspan="6">
                                              <asp:RadioButtonList ID="LocalCandidate"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                             </tr>
                             <tr>
                                 <td>Have you acquired the status of an immigrant or permanent resident of another country?
                                        <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="AnotherCountryRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                   <td colspan="6">
                                           <asp:RadioButtonList ID="AnotherCountry"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                             </tr>
                              <tr>
                                 <td colspan="12"  >.</td>
                             </tr>
                              <tr>
                                  <td  colspan="6">
                                     	Pursuant to: (a) Indigenous People's Act (RA 8371); (b) Magna Carta for Disabled Persons (RA 7277); and (c) Solo Parents Welfare Act of 2000 (RA 8972), please answer the following items:	
			                          
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="IndigenousRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                    <td colspan="6">
                                           <asp:RadioButtonList ID="Indigenous"  RepeatDirection="Horizontal"    Enabled="false" runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                 </td>
                              </tr>
                             <tr>
                                 <td colspan="6">Are you a person with disability?
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="DisabilityRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                    <td colspan="6">
                                        <asp:RadioButtonList ID="Disability"  RepeatDirection="Horizontal"   Enabled="false"  runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                         </td>
                             </tr>
                             <tr>
                                 <td colspan="6">Are you a solo parent?
                                       <br />
                                            <small> If YES, give details: </small>
                                     <asp:Label ID="SoloParentRemarks"   ForeColor="Red"  runat="server"></asp:Label>
                                 </td>
                                     <td colspan="6">
                                          <asp:RadioButtonList ID="SoloParent"  RepeatDirection="Horizontal"  Enabled="false"   runat="server">
                                         <asp:ListItem Value="True">YES</asp:ListItem>
                                         <asp:ListItem Value="False">NO</asp:ListItem>
                                     </asp:RadioButtonList> 
                                         </td>
                             </tr>
                             
                             </table>
                      
                               <hr />
                       
                  </asp:View> 
            <%-- // Surveys --%>



                  <%-- REFERENCE --%>
                  <asp:View ID="View15" runat="server">
                      <br />
                         <div style="background-color:#34495e; color:white; padding:2px;">
                          <h4> X. REFERENCE </h4>
                      </div>
                      <label style="color:red;">(Person not related by consanguinity or affinity to applicant /appointee)</label>
                      <br />
                         
                   
                      <asp:GridView ID="GVReference" AutoGenerateColumns="false" OnRowCommand="GVReference_RowCommand"  Font-Size="12px" CssClass="table table-bordered table-striped" Width="100%" runat="server">
                          <Columns>
                              <asp:BoundField DataField="Name" HeaderText="Name"  ItemStyle-Font-Size="Medium"  SortExpression="Name" />
                               <asp:BoundField DataField="Address" HeaderText="Address" ItemStyle-Font-Size="Medium"  SortExpression="Address" />
                               <asp:BoundField DataField="TelNo" HeaderText="TelNo"  ItemStyle-Font-Size="Medium" ItemStyle-HorizontalAlign="Right"  SortExpression="TelNo" />
                             
                          </Columns>
                          <EmptyDataTemplate>
                              <i class="fa fa-close"></i> NO Reference
                          </EmptyDataTemplate>

                      </asp:GridView>



                      <hr />
                       <div style="background-color:#34495e; color:white; padding:2px;">
                          <h4>   GOVERNMENT IDs </h4>
                      </div>
                      <asp:GridView ID="GVGovID" CssClass="table table-bordered table-striped" Width="100%"  DataKeyNames="Guid"   AutoGenerateColumns="false" runat="server">
                                            <Columns>
                                                <asp:BoundField DataField="IDno" HeaderText="ID No." ItemStyle-Font-Size="Medium"  SortExpression="IDNo" />
                                                <asp:BoundField DataField="GovID" HeaderText="Gov ID" SortExpression="GovID" />
                                                <asp:BoundField DataField="IssuanceDate" HeaderText="Date Issuance" DataFormatString="{0:MMM dd, yyyy}" SortExpression="IssuanceDate" />
                                                  <asp:BoundField DataField="PDSGuid" HeaderText="Active" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="Active" />
                                                 
                                            </Columns>
                            <EmptyDataTemplate>
                              <i class="fa fa-close"></i> NO IDs
                          </EmptyDataTemplate>

                                        </asp:GridView>


                  </asp:View>
                   <%-- // REFERENCE --%>




             <%-- Attachments --%> 
                  <asp:View ID="View14" runat="server">
                      <br />
                      <div style="background-color:#34495e; color:white; padding:2px;">
                         <h4>ATTACHMENTS</h4>
                      </div>
                      <br />
                       <div  >
                      &nbsp;<b>Display list of all attachment. </b>
                        </div>
                       
                 <asp:GridView ID="GVAllAttachments" CssClass="table table-bordered" Width="100%" OnRowCommand="GVAttachments_RowCommand" AutoGenerateColumns="false"  runat="server">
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
                             
                          </Columns>
                       <EmptyDataTemplate>
                           <h5><i class="fa fa-close"></i> No Files.</h5>
                       </EmptyDataTemplate>
                      </asp:GridView>

                  </asp:View>
             <%-- // Attachments --%> 



              </asp:MultiView>



 
<!-- Modal -->
           

        <div id="myModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-bell"></i> System Notification</h4>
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
   
<!--//  Modal -->


    <!-- Upload Modal -->

           <div id="uploadModal" class="modal fade" role="dialog">
          <div class="modal-dialog">

          
            <div class="modal-content">
              <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-file-o"></i> Attachments</h4>
              </div>
              <div class="modal-body">
                  <asp:Label ID="lbluploadMessage" runat="server" Text="Label"></asp:Label>
               <asp:Label ID="lbluploadType" runat="server" Visible="false"  Text="Label"></asp:Label>
                  <br />   <br />
                      
                           <asp:Label ID="lblcategoryguid" CssClass="hidden" runat="server" Text="Label"></asp:Label> 
                          
                   <asp:GridView ID="GVAttachments" CssClass="table table-bordered" Width="100%" OnRowCommand="GVAttachments_RowCommand" AutoGenerateColumns="false"  runat="server">
                          <Columns>
                              <asp:TemplateField HeaderText="File">
                                  <ItemTemplate>
                                      <asp:HyperLink ID="HlFileName" NavigateUrl='<%#Eval("FilePath") %>' Font-Size="Medium"  Target="_blank"  runat="server"><%#Eval("Original") %></asp:HyperLink>
                                  </ItemTemplate>
                              </asp:TemplateField> 
                              <asp:BoundField DataField="DateUploaded" ItemStyle-HorizontalAlign="Right"  ItemStyle-Font-Size="Medium"  SortExpression="DateUploaded" HeaderText="Date" />
                            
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
  
    <!-- //  Upload Modal -->





       <!-- Map Modal -->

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
    <!-- // Map Modal -->


                                     
                         </div>


                        </div>
                    </div>
                </div>
            </section>

    <asp:HiddenField ID="AccessLevel" runat="server" />
    <%-- Modal Opener --%>

    <script src="../plugins/moneyMask.js"></script>
        <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
        } 
        function uModal() {
            $('#uploadModal').modal('show');
        }
        function zModal() {
            $('#MapModal').modal('show');
        }
        $(document).ready(function () {
            $('input').iCheck({
                checkboxClass: 'icheckbox_flat-blue',
                radioClass: 'iradio_flat-blue'
            });
        });
    </script>
      

</asp:Content>

