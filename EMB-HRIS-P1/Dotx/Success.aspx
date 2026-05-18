<%@ Page Title="" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Success.aspx.vb" Inherits="Dotx_Success" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 
              
    <div class="box box-default" style="height: 100%">
        <div class="box-body">
            <br />
            <br /> 

            <div style="text-align: center">

               
                <div style="background: url(../img/icon--freelance.png); background-position: center; background-size: 150px 150px; background-repeat: no-repeat; height: 160px">
                </div>
                <h1>SUCCESSFULLY ROUTED <i class="fa fa-exclamation "></i></h1>
                <br />
                <div class="col-md-1">
                </div>
                <div class="col-md-10">
                    <asp:GridView ID="GVDocs" CssClass="table table-bordered" OnRowCommand="GVDocs_RowCommand" AutoGenerateColumns="false" DataKeyNames="Guid" runat="server">
                        <Columns>
                         
                              <asp:TemplateField HeaderText="TrackNumber">
                                 <ItemTemplate>
                                     <asp:LinkButton ID="btnTrackNumber" CommandName="Document" Font-Bold="true" CommandArgument='<%#Eval("docGuid") %>' runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                                 </ItemTemplate>
                             </asp:TemplateField>   
                            <asp:BoundField DataField="Office" HeaderText="Destination" />
                            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                            <asp:TemplateField HeaderText="Print Acknowledge/Disposition Form">
                                <ItemTemplate>
                                      <asp:HyperLink ID="hlAcknowledgement" Target="_blank"  CssClass="badge bg-green  "  data-toggle="tooltip" title="Print Acknowlwedgement Form" NavigateUrl='<%# Eval("docGuid", "~/Dotx/AcknowledgementPrint.aspx?dotx={0}") %>'  Font-Size="Medium" CommandName="Select" runat="server"> <i class="fa fa-print"></i></asp:HyperLink>
                                        <asp:HyperLink ID="hlPrint" Target="_blank"  CssClass="badge bg-maroon  "  data-toggle="tooltip" title="Print Disposition Form" NavigateUrl='<%# Eval("GUID", "~/Dotx/SelectPrint.aspx?dotx={0}") %>'  Font-Size="Medium" CommandName="Select" runat="server"> <i class="fa fa-print"></i></asp:HyperLink>
                                        <asp:LinkButton ID="btnPrint" CssClass="badge bg-maroon  " Visible="false" Target="_blank"  data-toggle="tooltip" CommandName="Select" title="Pint Disposition Form" Font-Size="Medium" CommandArgument='<%#Eval("Guid") %>' runat="server"> <i class="fa fa-print"></i></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>


                </div>
                <div class="col-md-1">
                </div>

                <br />
                <div class="col-md-12">
                    <h5><a href="NewRoute.aspx">ROUTE NEW DOCUMENT</a>&nbsp;||&nbsp;  <a href="Route.aspx">ROUTE EXISTING DOCUMENT</a></h5>
                </div>
            </div>

            <br />
            <br />

        </div>
    </div>



     


    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />



</asp:Content>

