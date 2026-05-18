    <%@ Page Title="Obligations" Language="VB" MasterPageFile="~/Budget/Site.master"   maintainScrollPositionOnPostback="true"  AutoEventWireup="false" CodeFile="Obligation.aspx.vb" Inherits="Budget_Obligation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../Styles/Pop.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <section class="content">
        <section class="content-header">
            <h1>Obligations</h1>


        </section>

    <%--       <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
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

                            <table>
                                <tr>
                                    <td>
                                        <asp:LinkButton ID="btnSearch" class="btn btn-flat btn-primary" CausesValidation="false" runat="server"><i class="fa fa-search"></i></asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="Search" class="form-control" placeholder="Search obligation infos..." runat="server" Width="350px"></asp:TextBox>
                                    </td>
                                    <td><a id="A1" href="NewObligation.aspx" class="btn  btn-flat btn-primary "  runat="server"><i class="fa fa-plus"></i>&nbsp;&nbsp;New Obligation</a></td>
                                    <td>&nbsp;&nbsp; 
                                        <asp:LinkButton ID="btnSort" CausesValidation="false" CssClass="btn btn-primary btn-sm btn-flat" data-toggle="tooltip" title="Advance Searching and Sorting" runat="server"><i class="fa fa-search-plus"></i></asp:LinkButton>
                                    </td>
                                    <td>
                                        <asp:LinkButton ID="btnStatus" CausesValidation="false" CssClass="btn btn-primary btn-sm btn-flat" data-toggle="tooltip" title="Allocation Status" runat="server"><i class="fa fa-pie-chart" ></i></asp:LinkButton>
                                    </td>
                                </tr>
                            </table>

                            <div class="box-tools pull-right">
                            </div>
                        </div>

                        <div class="box-body">

                            <asp:GridView ID="GVObligations" CssClass="table table-hover table-bordered" OnRowCommand="GVObligations_RowCommand" OnRowDataBound="GVObligations_RowDataBound"  AllowPaging="True" PageSize="100" Width="100%" DataKeyNames="guid" AutoGenerateColumns="false" runat="server">
                                <Columns>
                                    <asp:BoundField DataField="Type" HeaderText="Type" ItemStyle-Width="100" HtmlEncode="false" />
                                    <asp:TemplateField HeaderText="Control Number" ItemStyle-Width="200">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnControlNumber" ForeColor="blue" CommandName="Select" runat="server"><%#Eval("ObligationCN") %></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Payee" ItemStyle-Width="300" ItemStyle-Font-Size="Medium"  HeaderText="Payee" HtmlEncode="false" />
                                    <asp:BoundField DataField="RCenter" HeaderText="Responsibility Center" HtmlEncode="false" />
                                    <asp:BoundField DataField="TotalAmount" ItemStyle-HorizontalAlign="Right"   DataFormatString="{0:N}" HeaderText="Amount" HtmlEncode="false" />
                                     <asp:BoundField DataField="ObligationDate" HeaderText="Obligation Date" DataFormatString="{0: MMM dd, yyyy}" HtmlEncode="false" />
                                     <asp:BoundField DataField="Guid" HeaderText="Obligation Date"  ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" />
                                    <asp:TemplateField  ItemStyle-Width="70">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnViewExpense" CommandName="ViewExpense" CommandArgument='<%#Eval("guid") %>' data-toggle="tooltip" title="Display List of Expenses " CssClass="btn btn-success btn-xs" runat="server"><i class="fa fa-file" ></i></asp:LinkButton>
                                         </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>

                                    <h4><i class="fa fa-close"></i> Sorry No Records found</h4>

                                </EmptyDataTemplate>
                                    <PagerSettings Position="TopAndBottom" />
                        <HeaderStyle BackColor="#2980b9" HorizontalAlign="Center" ForeColor="White" />
                        <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                            </asp:GridView>


                        </div>
                    </div>
                </div>
            </div>
        </section>

  <%-- Modal Menu --%>
    <asp:ModalPopupExtender ID="mpStat" TargetControlID="btnStatus" BackgroundCssClass="modalBackground" CancelControlID="btnCancel1" PopupControlID="Panel6" runat="server" />
    <asp:Panel ID="Panel6" Visible="true" Width="35%" Style="display: none;" CssClass="modalPopupz" runat="server">
        <div style="padding: 0px;">
            <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-pie-chart"></i> Allocated Status  
                        </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="btnCancel1" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <br />
        <div class="col-lg-12" > 
            <div class="breadcrumb" >
                  <i class="fa fa-question-circle"></i>  Allocated Status of Budget per Expense Class as of this year.
            </div>
            <asp:DropDownList ID="ddlAllocationYear" CssClass="form-control" Width="200px" AutoPostBack="true"   runat="server"></asp:DropDownList>
              <asp:GridView ID="GVT" runat="server" Width="100%" HeaderStyle-CssClass="hidden" CssClass="table table-bordered" OnRowDataBound="GVT_RowDataBound" AutoGenerateColumns="False" CellPadding="4" GridLines="None">
                                                 <Columns>
                                                     <asp:TemplateField>
                                                         <ItemTemplate>
                                                             <h4>
                                                                 <asp:Label ID="lblexpclass" runat="server"><%#Eval("Type")%></asp:Label>:
                                                             </h4>
                                                         </ItemTemplate>
                                                     </asp:TemplateField>
                                                     <asp:TemplateField>
                                                         <ItemTemplate>
                                                             <h4>Php&nbsp;<%#Eval("sumer", "{0:N}")%></h4>
                                                         </ItemTemplate>
                                                     </asp:TemplateField>
                                                 </Columns>

                                             </asp:GridView> 

        </div>

    </asp:Panel>

    <asp:ModalPopupExtender ID="mpSort" TargetControlID="btnSort" BackgroundCssClass="modalBackground" CancelControlID="btnCancel2" PopupControlID="Panel5" runat="server" />
    <asp:Panel ID="Panel5" Style="border: solid; display: none; width: 50%; border-color: #66a3ff;" CssClass="modalPopupz" runat="server">
        <div style="padding: 0px;">
            <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-search-plus"></i> Filter Records By </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="btnCancel2" runat="server" CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <br />
        <div class="col-lg-12">

             

            <table width="100%">
                <tr>
                    <td>
                    <div class="form-group">
                        <b>Expense Class  </b>

                        <asp:DropDownList ID="ddlFilter" AutoPostBack="true" CssClass="form-control" runat="server">
                            <asp:ListItem></asp:ListItem>
                            <asp:ListItem Value="MOOE">MOOE - Maintenance and Other Operating Expenses</asp:ListItem>
                            <asp:ListItem Value="CO">CO - Capital Outlay</asp:ListItem>
                            <asp:ListItem Value="PS">PS - Personnel Services</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    </td>
                    <td>
                    <div class="form-group">
                             <b>Sort by Year</b> 
                         <asp:DropDownList ID="ddlyear" AutoPostBack="true" CssClass="form-control" runat="server"> 
                        </asp:DropDownList>
                    </div>
                    </td>
                </tr>
                <tr>
                    <td><b>Get Date Range Only</b> 
                    <asp:TextBox ID="txtDate1"  CssClass="form-control" placeholder="First Date" runat="server"></asp:TextBox>
                          <asp:CalendarExtender ID="date1" PopupButtonID="txtDate1" runat="server" TargetControlID="txtDate1" Format="MMM dd, yyyy"></asp:CalendarExtender>
                    </td> 
                    <td>
                       <br />
                    <asp:TextBox ID="txtDate2"  CssClass="form-control" placeholder="Up to "  runat="server"></asp:TextBox>
                           <asp:CalendarExtender ID="date2" PopupButtonID="txtDate2" runat="server" TargetControlID="txtDate2" Format="MMM dd, yyyy"></asp:CalendarExtender>

                    </td>
                    <td>
                        <br />
                        <asp:LinkButton ID="btnGetDateRange" CssClass="btn btn-flat btn-primary" runat="server">Show Records</asp:LinkButton>
                    </td>
                </tr>
            </table>


            <br />

            

        </div>



    </asp:Panel>


   <asp:ModalPopupExtender ID="mpExpenses" TargetControlID="lblpanel" BackgroundCssClass="modalBackground" CancelControlID="Button1" PopupControlID="Panel1" runat="server" />
    <asp:Panel ID="Panel1" Style="border: solid; display: none; width: 70%; border-color: #66a3ff;" CssClass="modalPopupz" runat="server">
        <div style="padding: 0px;">
            <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-table"></i> List of Expenses </td>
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
            <div class="breadcrumb"> <i class="fa fa-question-circle"></i> List of expenses and Source Documents for this Obligation. </div>
            <div class="pull-right">
                <asp:LinkButton ID="btnGenerate" CssClass="btn btn-primary btn-flat"  runat="server"><i class="fa fa-file" ></i> Generate</asp:LinkButton>
            </div> 
            <asp:Label ID="lblObligationGuid"  Visible="false"  runat="server" Text="Label"></asp:Label>
               <br />
               <br />

            <div style="overflow:scroll; height:400px; overflow-x:hidden  ">
                <div class="nav-tabs-custom">
                <ul class="nav nav-tabs">
                  <li class="active"><a href="#tab_1" data-toggle="tab">Expenses <span class="badge bg-red"> <asp:Label ID="lblexpensecount" runat="server" Text=""></asp:Label></span>  </a></li>
                  <li><a href="#tab_2" data-toggle="tab">Source Documents <span class="badge bg-red"> <asp:Label ID="lblprcount" runat="server" Text=""></asp:Label></span> </a></li>
                </ul>
                <div class="tab-content">
                  <div class="tab-pane active" id="tab_1">
                     <asp:GridView ID="GVExpenses" CssClass="table table-bordered" ShowFooter="true"  AutoGenerateColumns="false"       Width="100%" runat="server"> 
                        <Columns>
                             
                             <asp:BoundField DataField="FundSource" HeaderText="FundSource"  /> 
                             <asp:BoundField DataField="RCenter" HeaderText="Responsibility Center"  /> 
                             <asp:BoundField DataField="Appropriationz" HeaderText="Appropriation" />
                             <asp:BoundField DataField="ExpenseType" HeaderText="Expense Type"  />
                             <asp:BoundField DataField="Amount" DataFormatString="{0:N}" ItemStyle-HorizontalAlign="Right" HeaderText="Amount"  />
                     
                        </Columns>
                    </asp:GridView>
                  </div> 
                  <div class="tab-pane" id="tab_2">
                       <asp:GridView ID="GVDocuments" CssClass="table table-bordered" AutoGenerateColumns="false"  ShowFooter="true"     Width="100%" runat="server"> 
                        <Columns>
                             <asp:BoundField DataField="SourceDocuments" HeaderText="Source Documents"  /> 
                             <asp:BoundField DataField="DocumentDate" HeaderText="Date"  /> 
                             <asp:BoundField DataField="DocumentControlNo" HeaderText="Control Number" />
                              <asp:BoundField DataField="abcAmount" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:N}" HeaderText="abcAmount"  />

                        </Columns>
                    </asp:GridView>
                  </div> 
                   
                </div> 
              </div>
           
          
                 </div>



        </div>



    </asp:Panel>

    <asp:Label ID="lblpanel"  CssClass="hidden"  runat="server" Text=""></asp:Label>
     

    <%-- /Modal Menu --%>


 
                    <%-- </ContentTemplate>  
                   <Triggers>
                       <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                   </Triggers>
          </asp:UpdatePanel>
  --%>
    </section>



  

    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

    <%--/ Hidden Values --%>
    <script src="../plugins/Float.js"></script>



    <script type="text/javascript">
        $(function () {
            $(".Validators").Float();
        });
    </script>



</asp:Content>

