<%@ Page Title="Employee Filtering" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="AdvanceSearching.aspx.vb" Inherits="Personnel_AdvanceSearching" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <section class="content">
     
            <div class="row">
                <div class="col-md-12">
                    <div class="box box-info">
                        <div class="box-header with-border">
                              <h4><i class="fa fa-search-plus"></i> Employee Filtering Search by Category</h4>

                            </div>
                            
                        
                        <div class="box-body pad table-responsive">

                       <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                        <ProgressTemplate>
                            <div class="xx">
                                <div class="cx">
                                    <img src="../img/loading.gif" alt="" />
                                  </div>
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>
                         <asp:UpdatePanel ID="UpdatePanel1"  runat="server">
                             <ContentTemplate>

                                 
                          
                                 <p>Select a Category from the dropdownlist and type a specific title from that category. After clicking search employees will appear below who owns that title. </p>
                            <div class="pull-right">
                                   <table width="100%">
                              <tr>
                                  <td>
                                      <asp:DropDownList ID="ddlSearching"  CssClass="form-control" runat="server">
                                         <asp:ListItem>Trainings</asp:ListItem>
                                         <asp:ListItem>Education</asp:ListItem>
                                         <asp:ListItem>Skills</asp:ListItem>
                                         <asp:ListItem>Work Experience</asp:ListItem>
                                         <asp:ListItem>Eligibility</asp:ListItem>
                                         <asp:ListItem>Voluntary Works</asp:ListItem>
                             </asp:DropDownList>
                                  </td>
                                  <td>
                                    <asp:LinkButton ID="btnAvanceSearch" CssClass="btn btn-info btn-flat" data-toggle="tooltip" title="Advance Search" Width="150"  runat="server"><i class="fa fa-search"></i> Search</asp:LinkButton>

                                  </td>
                              </tr>
                          </table>
                                
                            </div> 

                                 
                     <asp:Panel ID="Panel1" DefaultButton="btnSearcher" runat="server">
                          <div class="input-group">
                                   <span class="input-group-addon"><i class="fa fa-search"></i></span>
                                    <asp:TextBox ID="txtSearch" CssClass="form-control " placeholder="Search eg: University of the Philippines with Education selected from dropdownlist " runat="server"></asp:TextBox>
                                <asp:Button ID="btnSearcher" runat="server"   Style="display: none" />
                                </div>
                      </asp:Panel>
                 <div class=" col-md-12">
                 
                             <asp:MultiView ID="MultiView2" runat="server">


                                 <%-- Main View --%>

                                 <asp:View ID="View4" runat="server">
                                      

                                     <%-- Training --%>
                                           
                                   <asp:GridView ID="GVTraining" DataKeyNames="Guid" AutoGenerateColumns="false"    Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                       <Columns>
                                           <asp:TemplateField HeaderText="Name">
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnName1" Font-Size="Medium"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                           <asp:BoundField DataField="Title" HeaderText="Title of Training" ItemStyle-Width="750" ItemStyle-Font-Size="Medium"  />
                                            <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " HeaderText="Title of Training" ItemStyle-Font-Size="Medium"  />

                                       </Columns>
                                       

                                   </asp:GridView>

                                     <%-- Education --%>

                                   <asp:GridView ID="GVEducation" DataKeyNames="Guid" AutoGenerateColumns="false"    Width="100%" CssClass="table  table-striped table-bordered" runat="server">
                                       <Columns>
                                           <asp:TemplateField HeaderText="Name" ItemStyle-Width="250">
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnName1" Font-Size="Medium"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                           <asp:BoundField DataField="SchoolLevel" HeaderText="Level" ItemStyle-Width="220" ItemStyle-Font-Size="Medium"  HtmlEncode="false" />
                                           <asp:BoundField DataField="School" HeaderText="School" ItemStyle-Width="250" ItemStyle-Font-Size="Medium"  HtmlEncode="false" />
                                           <asp:BoundField DataField="EducationDegree" HeaderText="Degree" ItemStyle-Width="250" ItemStyle-Font-Size="Medium"  HtmlEncode="false" />
                                         
                                            <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " HeaderText="Title of Training" ItemStyle-Font-Size="Medium"  />

                                       </Columns>


                                       

                                   </asp:GridView>

                                     <%-- Skill --%>

                         
                                    <asp:GridView ID="GVSkills" DataKeyNames="Guid" AutoGenerateColumns="false"    Width="100%" CssClass="table  table-striped table-bordered" runat="server">
                                       <Columns>
                                           <asp:TemplateField HeaderText="Name">
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnName1" Font-Size="Medium"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                           <asp:BoundField DataField="Others" HeaderText="Special Skills" ItemStyle-Font-Size="Medium"  />
                                           <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " HeaderText="Title of Training" ItemStyle-Font-Size="Medium"  />

                                       </Columns>
                                          
                                   </asp:GridView>
                                    
                                     
                                     <%-- Work Experience --%>
                                      

                                     <asp:GridView ID="GVWorkExperience" DataKeyNames="Guid" AutoGenerateColumns="false"    Width="100%" CssClass="table  table-striped table-bordered" runat="server">
                                       <Columns>
                                           <asp:TemplateField HeaderText="Name">
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnName1" Font-Size="Medium"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                           <asp:BoundField DataField="Position" HeaderText="Work Experience Position" ItemStyle-Font-Size="Medium"  />
                                           <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " HeaderText="Title of Training" ItemStyle-Font-Size="Medium"  />

                                       </Columns>
                                          

                                   </asp:GridView>
                                           
                                     <%-- Eligibility --%>

                                     <asp:GridView ID="GVEligibility" DataKeyNames="Guid" AutoGenerateColumns="false"    Width="100%" CssClass="table  table-striped table-bordered" runat="server">
                                       <Columns>
                                           <asp:TemplateField HeaderText="Name">
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnName1" Font-Size="Medium"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                           <asp:BoundField DataField="Eligibility" HeaderText="Eligibility" ItemStyle-Font-Size="Medium"  />
                                           <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " HeaderText="Title of Training" ItemStyle-Font-Size="Medium"  />

                                       </Columns>


                                       

                                   </asp:GridView>


                                      <%-- Voluntary --%>

                                     <asp:GridView ID="GVVoluntary" DataKeyNames="Guid" AutoGenerateColumns="false"    Width="100%" CssClass="table  table-striped table-bordered" runat="server">
                                       <Columns>
                                           <asp:TemplateField HeaderText="Name">
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnName1" Font-Size="Medium"  CommandName="Select" runat="server"><%#Eval("Name") %></asp:LinkButton>
                                               </ItemTemplate>
                                           </asp:TemplateField>
                                           <asp:BoundField DataField="Organization" HeaderText="Organization" ItemStyle-Width="750"  ItemStyle-Font-Size="Medium"  />
                                           <asp:BoundField DataField="Guid" HeaderStyle-CssClass="hidden" ItemStyle-CssClass="hidden " HeaderText="Title of Training" ItemStyle-Font-Size="Medium"  />

                                       </Columns>


                                       

                                   </asp:GridView>





                                 </asp:View>




                                 <%-- Employee Records --%>

                                 <asp:View ID="View5" runat="server">
                                          <br />
                                          <asp:Label ID="lblGuid" Visible="false"  runat="server" Text="Label"></asp:Label>

                                            <div class="pull-right ">
                                                <table>
                                                    <tr>
                                                        <td>
                                                            <asp:LinkButton ID="btnGoback" CssClass="btn btn-info btn-flat"   runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton></td>
                                                    </tr>
                                                </table>

                                                </div>

                                          <div class="pull-left ">
                                                <table>
                                              <tr>
                                                  <td>  <asp:Image ID="Image1" Height="80" Width="90" Cssclass="img-circle" runat="server" /></td>
                                                            <td> &nbsp;&nbsp;&nbsp;  <asp:Label ID="lblName" runat="server" Font-Size="Large"  Text="Label"></asp:Label></td>
                                              </tr>
                                              </table>
                                          </div>
                                          
                                          <br /><br /><br /> 
                                           <hr />
                                      <div class="col-lg-12 ">

                                        <h4>Trainings</h4>
                                         <asp:GridView ID="GVTrainings1" AutoGenerateColumns="false" Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                 <asp:BoundField DataField="Title" HeaderText="Title" />
                                                  <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0: MM/dd/yyyy}" />
                                                   <asp:BoundField DataField="To1" HeaderText="To"  DataFormatString="{0: MM/dd/yyyy}"/>
                                                  <asp:BoundField DataField="Hours" HeaderText="Hours"   />
                                                 <asp:BoundField DataField="Supervisory" HeaderText="Supervisory"   />
                                                 <asp:BoundField DataField="Conducted" HeaderText="Conducted"   />
                                                 <asp:BoundField DataField="DateAdded" HeaderText="Date Added" DataFormatString="{0: MMM, dd yyyy}"  />

                                             </Columns>
                                             <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                        
                                          <hr />
                                        <h4>Education</h4>
                                           <asp:GridView ID="GVEducation1" AutoGenerateColumns="false" Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                 <asp:BoundField DataField="SchoolLevel" HeaderText="Level" />
                                                  <asp:BoundField DataField="School" HeaderText="School"   />
                                                   <asp:BoundField DataField="EducationDegree" HeaderText="Degree"   />
                                                  <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0: MM/dd/yyyy}"  />
                                                 <asp:BoundField DataField="To1" HeaderText="To"  DataFormatString="{0: MM/dd/yyyy}"    />
                                                 <asp:BoundField DataField="HighestLevel" HeaderText="Highest Level"   />
                                                 <asp:BoundField DataField="YearGraduated" HeaderText="Year Graduated"   />
                                                   <asp:BoundField DataField="Scholarship" HeaderText="Scholarship"   />
                                                  <asp:BoundField DataField="Scholarship" HeaderText="Scholarship"   />
                                                  <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MM/dd/yyyy}"  />

                                             </Columns>
                                                 <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                          </div> 
                                          <hr />

                                     <div class="col-lg-4 "> 
                                          <h4>Skills</h4>
                                             <asp:GridView ID="GVSkills1" AutoGenerateColumns="false" Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                 <asp:BoundField DataField="Others" HeaderText="Special Skills" /> 
                                                  <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MM/dd/yyyy}"   />

                                             </Columns>
                                                   <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                          </div>
                                        <div class="col-lg-4 "> 
                                          <h4>Recognition</h4>
                                             <asp:GridView ID="GVRecognition1" AutoGenerateColumns="false" Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                 <asp:BoundField DataField="Others" HeaderText="Special Skills" /> 
                                                  <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MM/dd/yyyy}"   />

                                             </Columns>
                                                   <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                            </div>
                                     <div class="col-lg-4 "> 
                                          <h4>Membership</h4>
                                             <asp:GridView ID="GVMempership1" AutoGenerateColumns="false" Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                 <asp:BoundField DataField="Others" HeaderText="Special Skills" /> 
                                                  <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MM/dd/yyyy}"  />

                                             </Columns>
                                                   <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                          </div>
                                   <div class="col-lg-12 ">

                               
                                          <hr />
                                          <h4>Work Experience</h4>
                                             <asp:GridView ID="GVWork" AutoGenerateColumns="false" OnRowDataBound="GVWork_RowDataBound" Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                   <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0: MM/dd/yyyy}"   />
                                                   <asp:BoundField DataField="To1" HeaderText="To" DataFormatString="{0: MM/dd/yyyy}"   />
                                                   <asp:BoundField DataField="Position" HeaderText="Position"   />
                                                   <asp:BoundField DataField="Agency" HeaderText="Agency"   />
                                                   <asp:BoundField DataField="MonthlySalary" HeaderText="MonthlySalary" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right"    />
                                                   <asp:BoundField DataField="PayGrade" HeaderText="Pay Grade"   ItemStyle-HorizontalAlign="Center"    />
                                                   <asp:BoundField DataField="AppointmentStatus" HeaderText="Appointment Status"   ItemStyle-HorizontalAlign="Center"    />
                                                   <asp:BoundField DataField="GovtService" HeaderText="Govt. Service"   ItemStyle-HorizontalAlign="Center"    />
                                                   <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MM/dd/yyyy}"   />
                                             </Columns>
                                                 <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>

                                             <hr />
                                          <h4>Eligibility</h4>
                                             <asp:GridView ID="GVEligibility1" AutoGenerateColumns="false"   Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                   <asp:BoundField DataField="Eligibility" HeaderText="Eligibility"   />
                                                   <asp:BoundField DataField="Rating" HeaderText="Rating"   />
                                                   <asp:BoundField DataField="DateOfExamination" HeaderText="Date Of Examination" DataFormatString="{0: MM/dd/yyyy}"   />
                                                   <asp:BoundField DataField="Place" HeaderText="Place"   />
                                                   <asp:BoundField DataField="LiscenceNo" HeaderText="LiscenceNo"     />
                                                   <asp:BoundField DataField="ValiedDate" HeaderText="Valid Date" DataFormatString="{0: MM/dd/yyyy}"    /> 
                                                   <asp:BoundField DataField="DateAdded" HeaderText="Date Added"  DataFormatString="{0: MM/dd/yyyy}"   />
                                             </Columns>
                                                 <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                              <hr />
                                          <h4>Voluntary Works</h4>
                                             <asp:GridView ID="GVVoluntary1" AutoGenerateColumns="false"   Width="100%" CssClass="table table-striped table-bordered" runat="server">
                                             <Columns>
                                                   <asp:BoundField DataField="Organization" HeaderText="Organization"   />
                                                    <asp:BoundField DataField="From1" HeaderText="From" DataFormatString="{0: MM/dd/yyyy}"   />
                                                    <asp:BoundField DataField="To1" HeaderText="To" DataFormatString="{0: MM/dd/yyyy}"   />
                                                   <asp:BoundField DataField="Hours" HeaderText="Hours"   />
                                                   <asp:BoundField DataField="Nature" HeaderText="Nature"     />
                                                    <asp:BoundField DataField="DateAdded" HeaderText="Date Added" DataFormatString="{0: MM/dd/yyyy}"   />
                                             </Columns>
                                                 <EmptyDataTemplate>
                                                 <h5><i class="fa fa-close"></i> No Records</h5>
                                             </EmptyDataTemplate>
                                         </asp:GridView>
                                          </div>
                                 </asp:View>



                             </asp:MultiView>

                       
                     </div>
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
               </div>
            </div>

          </div>
        </div>
   


                                       </ContentTemplate>
                         </asp:UpdatePanel>

                               
                        </div>
                    </div>
                </div>

                </div>
           </section>


    
        <asp:HiddenField ID="AccessLevel" runat="server" />
    
    <script type="text/javascript">
        function openModal() {
            $('#myModal').modal('show');
            } 
    </script> 
   
</asp:Content>

