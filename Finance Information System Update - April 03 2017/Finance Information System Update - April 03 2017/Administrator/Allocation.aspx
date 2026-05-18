<%@ Page Title="" Language="VB"   MasterPageFile="~/Administrator/MasterPage.master"  AutoEventWireup="false" CodeFile="Allocation.aspx.vb" Inherits="Administrator_Allocation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
              <link href="../Styles/Pop.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <asp:Label ID="lbllevel" CssClass="hide" runat="server" Text="Label"></asp:Label>
    <asp:Label ID="lbluserguid" CssClass="hide" runat="server" Text=""></asp:Label>
     
     
            <%-- Header --%> 
            <section class="content">
                <section class="content-header">
                    <h1> Allocation: <small>Fund <asp:Label ID="lblFund" runat="server" Text="Label"></asp:Label>  Year <asp:Label ID="lblYear" runat="server" Text="Label"></asp:Label> </small> </h1>

                    <%-- Body  --%>
                </section> 
  
              <br />
                  
          <asp:Literal ID="Literal1" runat="server"></asp:Literal>
             
             <ul class="nav nav-tabs">
                <li class="active"><a data-toggle="tab" href="#1s"><b>DBM Allocation</b></a></li>
                <li><a data-toggle="tab" href="#2s"><b>EMB Internal Allocation</b></a></li>
            </ul>
             <div class="tab-content">
                 
                <div id="1s" class="tab-pane fade in active">


                      
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                                <div class="box-header with-border">
                                    <div class="breadcrumb">
                                          <i class="fa fa-question-circle"></i> Allocation per Object Class
                                        </div>
                                  <div class=" pull-right">
                                        
                                        <asp:LinkButton ID="btnTemplate" CssClass="btn btn-flat btn-primary  "    runat="server"><i class="fa  fa-file-excel-o" ></i>  Upload Excel</asp:LinkButton>
                                    </div>

                                    <table class="hidden">
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="btnSearch" class="btn btn-primary btn-flat"   CausesValidation="false" runat="server"><i class="fa fa-search"></i></asp:LinkButton></td>
                                            <td>
                                                <asp:TextBox ID="Search" class="form-control"   placeholder="Search UACS code..." runat="server" Width="350px"></asp:TextBox></td>
                                            <td class="auto-style1">&nbsp;</td>
                                         </tr>
                                    </table>

                                   
                                </div>

               
                                <div class="box-body">
                                    
                                    
                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" ShowFooter="true"     CssClass="table table-bordered table-hover" OnRowDataBound="GridView1_RowDataBound"   >
                                            <Columns>
                                                  <asp:TemplateField HeaderText="No." ItemStyle-Width="50">
                                                    <ItemTemplate>
                                                        <%#Container.DataItemIndex +1 %>.
                                                    </ItemTemplate>
                                                 </asp:TemplateField>
                                                <asp:BoundField DataField="Appropriation" HeaderText="PPA" />
                                                  <asp:templateField HeaderText="Object Code">
                                                      <ItemTemplate>
                                                          <asp:Label ID="lblExpenseType" Text='<%#Eval("ExpenseType")%>' runat="server" />
                                                      </ItemTemplate>
                                                      <FooterTemplate>
                                                          <b>TOTAL:</b>
                                                      </FooterTemplate>
                                                  </asp:templateField>
                                                  <asp:templateField HeaderText="Amount" >
                                                      <ItemTemplate>
                                                          <div class="pull-right" >
                                                          <asp:Label ID="lblAmount" Text='<%#Eval("AmountAllocated", "{0:N}")%>' runat="server" />

                                                          </div>
                                                      </ItemTemplate>
                                                      <FooterTemplate>
                                                           <div class="pull-right" >
                                                             <asp:Label ID="lblTotalAmount" Font-Bold="true" Font-Size="Large"   runat="server" />
                                                               </div> 
                                                      </FooterTemplate>
                                                  </asp:templateField>
                                              
                                            </Columns>
                                                      <HeaderStyle BackColor="#2980b9" ForeColor="White"  />

                                        </asp:GridView>

                                     
                                </div>
                                
                                    <div class="pull-right" >
                                   <asp:LinkButton ID="btnExtract" CssClass="btn btn-primary btn-flat btn-lg" Width="200" Visible="false"  runat="server"><i class="fa fa-file-excel-o" ></i> Download Excel</asp:LinkButton>

                                <asp:LinkButton ID="btnDelete" CssClass="btn btn-danger btn-lg  btn-flat" Width="150"    OnClientClick="return confirm('This action will permanently DELETE ALL THE RECORDS IN THE ALLOCATION. Do you want to continue?')"  runat="server"><i class="fa fa-trash" ></i> Delete</asp:LinkButton>

                                </div>
                            </div>

                        </div>
                    </div>
                     

                 </div> 

                <div id="2s" class="tab-pane fade">

                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>

                     

                    <asp:Label ID="lblYears" CssClass="hidden" runat="server" Text="Label"></asp:Label>
                  <div class="row">
                        <div class="col-md-12">
                            <div class="box">
                            
                             <div class="box-header with-border">
                                      <div class="breadcrumb">
                                          <i class="fa fa-question-circle"></i> Internal Allocation per Office.
                                        </div>  
                            </div>

                                <div class="box-body">
                                     <asp:LinkButton ID="btnAddAllocation" CssClass="btn btn-primary btn-flat"   runat="server"><i class="fa fa-plus" ></i> Add Internal Allocation</asp:LinkButton>
                              <br /> <br />
                                <asp:GridView ID="GVEMBAllocation"  OnRowCommand="GridView1_RowCommand" AutoGenerateColumns="false"  CssClass="table table-hover table-bordered" Width="100%" runat="server">
                                        <Columns>
                                              <asp:BoundField DataField="OfficeCode" HeaderText="Office" />
                                                <asp:TemplateField HeaderText="MOOE" >
                                                <ItemTemplate>
                                                    <asp:TextBox ID="MOOE" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" runat="server" Text='<%#Eval("MOOE", "{0:N}")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:BoundField DataField="MOOEObligated" HeaderText="MOOE Obligated" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />
                                         <asp:TemplateField HeaderText="PS">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="PS" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" runat="server" Text='<%#Eval("PS", "{0:N}")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>   
                                              <asp:BoundField DataField="PSObligated" HeaderText="PS Obligated" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />    
                                                    <asp:TemplateField HeaderText="CO">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="CO" CssClass="form-control" onkeyup="javascript:this.value=Mask(this.value);" runat="server" Text='<%#Eval("CO", "{0:N}")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>                                                <asp:BoundField DataField="COObligated" HeaderText="CO Obligated"  ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}" />
                                                <asp:BoundField DataField="Total" HeaderText="Total" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"   ItemStyle-HorizontalAlign="Right"  DataFormatString="{0:N}" />
                                             <%-- <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnRemove" CssClass="btn btn-danger btn-xs" data-toggle="tooltip" title="Remove" OnClientClick="return confirm('Delete this Internal Allocation?')" CommandName="Remove" CommandArgument='<%#Eval("GUID") %>'  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>
                                                         
                                                    </ItemTemplate>
                                                </asp:TemplateField>--%>
                                        </Columns>
                                       <HeaderStyle BackColor="#2980b9" ForeColor="White"  /> 
                                    </asp:GridView>
                               
                                    <br />
                                    <div class="pull-right" >
                                        <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" Width="150"  runat="server"><i class="fa fa-edit" ></i> Save</asp:LinkButton>
                                    </div>

                                </div>

                            </div>  

                        </div>
                    </div>





             <asp:ModalPopupExtender ID="mpAllocation" TargetControlID="btnAddAllocation" BackgroundCssClass="modalBackground" CancelControlID="Button2" PopupControlID="Panel2" runat="server" />
                <asp:Panel ID="Panel2" Style="border: solid; display: none; width: 60%; border-color: #66a3ff;" CssClass="modalPopupz" runat="server">
                    <div style="padding: 0px;">
                        <div class="header">
                            <table class="activity"  >
                                <tr>
                                    <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-plus"></i> Add EMB Internal Allocation</td>
                                    <td style="text-align: right; width: 2.3%;">
                                        <asp:Button ID="Button2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="70%" />
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <br />
                    <div class="col-lg-12"> 
                         <div class="breadcrumb">
                        <i class="fa fa-question-circle"></i> Add EMB Internal Allocation. Add allocated amount per offices. all PS is only available for AFD division.</div>
          
           
                        <div >
                           <table class="table table-bordered" >
                               <tr>
                                   <td>Office</td>  <td> <asp:DropDownList ID="ddloffice" CssClass="form-control" AutoPostBack="true"   runat="server"></asp:DropDownList></td>
                               </tr>
                                 <tr>
                                   <td style="color:#156b9d">Maintenance and Other Operating Expenses</td>  <td> <asp:TextBox ID="txtMOOE" placeholder="In Peso" onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" runat="server"></asp:TextBox></td>
                               </tr>
                                 <tr>
                                   <td style="color:#f00">Capital Outlay</td>  <td><asp:TextBox ID="txtCO"  placeholder="In Peso" onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" runat="server"></asp:TextBox></td>
                               </tr>
                                <asp:Panel ID="PanelPS" runat="server">
                                 <tr>
                                   <td style="color:#12bb10">Personnel Services</td>  <td><asp:TextBox ID="txtPS" placeholder="In Peso" onkeyup="javascript:this.value=Mask(this.value);" CssClass="form-control" runat="server"></asp:TextBox></td>
                                 </tr>
                              </asp:Panel>
                                   <tr class="hidden">
                                   <td>For the Year</td>  <td> <asp:DropDownList ID="ddlYear" CssClass="form-control"  runat="server"></asp:DropDownList></td>
                               </tr>
                           </table>
                    

                         </div>
                        <div style="text-align:center;">
                           <asp:Button ID="btnSaveInternal" CssClass="btn btn-primary btn-flat btn-lg" OnClientClick="return confirm('Make sure you have double Check the Excel you are about to upload to the database..')" Width="150" runat="server" Text="Save" />

                              </div>  
                        </div>



                </asp:Panel>

        

                 </ContentTemplate>
                    </asp:UpdatePanel>
                </div>  
               
            </div>
                             
                 
     <asp:ModalPopupExtender ID="mpDBMAllocation" TargetControlID="btnTemplate" BackgroundCssClass="modalBackground" CancelControlID="Button1" PopupControlID="Panel1" runat="server" />
    <asp:Panel ID="Panel1" Style="border: solid; display: none; width: 90%; border-color: #66a3ff;" CssClass="modalPopupz" runat="server">
        <div style="padding: 0px;">
            <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-table"></i> Upload DBM Allocation </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="Button1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <br />
        <div class="col-lg-12"> 
             <div class="breadcrumb">
            <i class="fa fa-question-circle"></i> Select the excel file and click the upload button and click save.</div>
         
            <div class="pull-right">
                <asp:HyperLink ID="HyperLink1" NavigateUrl="~/Budget/Reportings/2017DBM Allocation Template.xlsx"   Font-Size="Medium"   runat="server"><i class="fa fa-download" ></i> Download Sample Template</asp:HyperLink>
            </div>

            <table >
                <tr>
                    <td> <asp:LinkButton ID="btnUpload" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-upload" ></i> Upload</asp:LinkButton> </td>
                    <td> <asp:FileUpload ID="fu1Uploadings" CssClass="form-control"  runat="server" /></td>
                     <td>  </td>
                </tr>
            </table>
            
             
           
            <div style="overflow:scroll; height:370px; overflow-x:hidden  ">
               
            <asp:GridView ID="GridView2" CssClass="table table-bordered"  Width="100%" runat="server"> 
                 
            </asp:GridView>

             </div>
            <div style="text-align:center;">
               <asp:Button ID="btnSave" CssClass="btn btn-primary btn-flat btn-lg" OnClientClick="return confirm('Make sure you have double Check the Excel you are about to upload to the database..')" Width="150" runat="server" Text="Save" />

                  </div>  
            </div>



    </asp:Panel>

           
                    
         
          </section>

            <%-- / Body  --%>
         



      <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>
     <script src="../plugins/moneyMask.js"></script>

    <%--/ Hidden Values --%> 
  

</asp:Content>

