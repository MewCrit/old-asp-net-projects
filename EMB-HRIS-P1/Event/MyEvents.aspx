<%@ Page Title="" Language="VB" MasterPageFile="~/Event/site.master" AutoEventWireup="false" CodeFile="MyEvents.aspx.vb" Inherits="Event_MyEvents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


      <section class="content">
        <div class="row">
          <div class="col-md-12">
             
            <div class="box box-info">
              <div class="box-header with-border"> 
                   
                <h4>  <i class="fa fa-bell-o "></i>  List of <asp:Label ID="lblOffice" runat="server" Text="Label"></asp:Label> Held Events </h4> 
                </div>
                 <div class="box-body">
                    <asp:MultiView ID="MultiView1" runat="server">

                    <asp:View ID="View1" runat="server">


                        <div class="pull-right ">
                              <asp:Panel ID="Panel1" DefaultButton="btnS" runat="server">
                                <table>
                                    <tr>
                                        <td> <asp:TextBox ID="txtSearch" CssClass="form-control " runat="server"></asp:TextBox></td>
                                         <td>
                                         <asp:LinkButton ID="btnSearch" CssClass="btn btn-info" runat="server"><i class="fa fa-search "></i></asp:LinkButton>
                                          <asp:Button ID="btnS"  style="display:none"  runat="server" Text="Button" />
                                         </td>
                                    </tr>
                                </table>
                             </asp:Panel>
                        </div>
                        <asp:GridView ID="GVEvents" CssClass="table table-bordered table-hover table-striped" AutoGenerateColumns="false" OnRowDataBound="GVEvents_RowDataBound" PageSize="50" DataKeyNames="Guid" AllowPaging="true" Width="100%" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Event">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnEvent" CommandName="Select" runat="server"><%#Eval("EventName") %></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="EventReferenceNo" HeaderText="Event Reference No" SortExpression="EventReferenceNo" />
                               <asp:BoundField DataField="EventCategory" HeaderText="Event Category" SortExpression="EventCategory" />
                                <asp:BoundField DataField="Venue" HeaderText="Venue" SortExpression="Venue" />
                                <asp:BoundField DataField="StartingDate" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" SortExpression="StartingDate" />

                            </Columns> 
                            <PagerStyle CssClass="pagination-ys" />
                        </asp:GridView>


                    </asp:View>


                    <asp:View ID="View2" runat="server">

                    </asp:View>



                </asp:MultiView>
                     </div>

                


               </div>
              </div>
            </div>
          </section>

    


    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />




</asp:Content>

