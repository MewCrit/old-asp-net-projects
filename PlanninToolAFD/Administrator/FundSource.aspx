<%@ Page Title="Fund Source" Language="VB" MasterPageFile="~/Administrator/MasterPage.master" AutoEventWireup="false" CodeFile="FundSource.aspx.vb" Inherits="Administrator_FundSource" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
      
  <section class="content">
                <section class="content-header">

                    <h1>Fund Source 
                     </h1>

                    <%-- Body  --%>
                </section>

            <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                                   <ProgressTemplate>
                                        <div class="modal1">
                                            <div class="center1">
                                                <img src="../Images/Loadings.gif" />
                                            </div>
                                        </div>
                                    </ProgressTemplate>
                               </asp:UpdateProgress>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                 
        <asp:Literal ID="lt1" runat="server"></asp:Literal>
          <section class="content">

                    <div class="row">
                        <div class="col-md-12">

                            <div class="box">
                                <div class="box-header with-border">
               <div class="breadcrumb">
                  <i class="fa fa-question-circle"></i>  Add Fund Source you can edit and delete them to add it from the dropdownlist everytime you create a new Obligation.
                </div> 
                                    <table>
                                        <tr>
                                            <td colspan="10"><b>Add Section</b>&nbsp;&nbsp;</td>
                                            <td>  <asp:TextBox ID="txtFund" placeholder="Fund Source eg: 101" CssClass="form-control" Width="300"   runat="server"></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="Validators" Display="Dynamic" ControlToValidate="txtFund" ForeColor="Red" runat="server" ErrorMessage="Please add a Fund Source*"></asp:RequiredFieldValidator>

                                            </td>
                                            <td> <asp:TextBox ID="txtCoders" placeholder="Fund Code" CssClass="form-control" Width="300"  runat="server"></asp:TextBox>
                                                  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="Validators" Display="Dynamic" ControlToValidate="txtCoders" ForeColor="Red" runat="server" ErrorMessage="Please add FundSource Code*"></asp:RequiredFieldValidator>
                                            </td>
                                            <td> <asp:TextBox ID="txtDescription" placeholder="Description" CssClass="form-control" Width="300"  runat="server"></asp:TextBox>
                                                  <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="Validators" Display="Dynamic" ControlToValidate="txtDescription" ForeColor="Red" runat="server" ErrorMessage="Please add a Description*"></asp:RequiredFieldValidator>
                                            </td>
                                            <td><asp:LinkButton ID="btnAddNew" CssClass="btn btn-primary btn-flat" data-toggle="tooltip" title="Add New FundSource"  runat="server"><i class="fa fa-plus" ></i> </asp:LinkButton></td>
                                        </tr>
                                    </table>
                                    <hr />
                                 
                                       <asp:GridView ID="GVFundSource" OnRowCommand="GVFundSource_RowCommand" AutoGenerateColumns="false"  Width="100%" DataKeyNames="id"  CssClass="table table-bordered table-hover table-condensed"   runat="server">
                                        <Columns>
                                            <asp:BoundField DataField="FundSource" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="FundSource" />
                                            <asp:BoundField DataField="Code" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="FundSource" />

                                            <asp:BoundField DataField="Description" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden"  SortExpression="FundSource" />

                                              <asp:TemplateField HeaderText="Fund Source">
                                               <ItemTemplate>
                                                    <%#Eval("FundSource") %>
                                               </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Fund Code"><ItemStyle   />
                                               <ItemTemplate>
                                                    <%#Eval("Code") %>
                                               </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Description"><ItemStyle Width="550px" />
                                               <ItemTemplate>
                                                    <%#Eval("Description") %>
                                               </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Actions" >
                                               <ItemTemplate>
                                                   <asp:LinkButton ID="btnEdit" CommandName="Select" CausesValidation="false" data-toggle="tooltip" title="Edit" CommandArgument='<%#Eval("id")%>' CssClass="btn  btn-primary btn-xs"  runat="server"><i class="fa fa-edit" ></i></asp:LinkButton>
                                                   <asp:LinkButton ID="btnDelete" CommandName="Remove" CausesValidation="false" data-toggle="tooltip" title="Delete"  CommandArgument='<%#Eval("id")%>' CssClass="btn btn-danger btn-xs"  runat="server"><i class="fa fa-close" ></i></asp:LinkButton>

                                               </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                           <HeaderStyle BackColor="#2980b9" ForeColor="White"  />
                                    </asp:GridView>


                                    </div>
                                </div>
                            </div>
                        </div>

        </section>




    <%-- Modals --%>

      <asp:ModalPopupExtender ID="mfor" TargetControlID="Label1"  BackgroundCssClass="modalBackground" CancelControlID="btnCancel1"  PopupControlID="Panel6" runat="server" />
    <asp:Panel ID="Panel6" Visible="true" Width="35%"  Style="display:none;" CssClass="modalPopupz" runat="server">
       <div style="padding: 0px;"> 
             <div class="header">
                <table class="activity" width="100%">
                    <tr>
                        <td style="font-weight: bold; border: none; text-align: left; font-size: 16pt;"><i class="fa fa-edit" ></i> Edit Fund Source  </td>
                        <td style="text-align: right; width: 2.3%;">
                            <asp:Button ID="btnCancel1" runat="server"   CausesValidation="false" CssClass="btn btn-flat btn-danger" Text="X" Width="100%" />
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
        </div>
          <br />
      <div class="col-lg-12" >
             <b>Fund</b> <asp:TextBox ID="txtFunders" CssClass="form-control"  runat="server"></asp:TextBox> 
             <b>Description</b> 
             <asp:TextBox ID="txtDescriptions"  CssClass="form-control" runat="server"></asp:TextBox> 
            <b>Code</b>
              <asp:TextBox ID="txtCode"  CssClass="form-control" runat="server"></asp:TextBox><br />
          <div style="text-align:center">
        <asp:LinkButton ID="btnEdit" CssClass="btn btn-primary btn-flat" CausesValidation="false"  Width="150"  runat="server"><i class="fa fa-edit" ></i> Save</asp:LinkButton>
            </div>
      </div>
    </asp:Panel>

    <asp:Label ID="Label1" runat="server" Text=""></asp:Label>

    <%--/ Modals --%>






            </ContentTemplate>
        </asp:UpdatePanel>


        </section>

    
    <%-- Hidden Values --%>

    <asp:Label ID="Name" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Office" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Email" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Unit" runat="server" Visible="false"></asp:Label>
    <asp:Label ID="Date" runat="server" Visible="false"></asp:Label>

    <%--/ Hidden Values --%> 


</asp:Content>

