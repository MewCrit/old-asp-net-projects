<%@ Page Title="Outgoing Documents" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Outgoing.aspx.vb" Inherits="Dotx_Outgoing" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    
      <div class="box box-info"  style="height:100%">
      <div class="box-body  ">
          <h4>
              <i class="fa fa-reply "></i> Outgoing Documents
          </h4>
             <p>List of outgoing documents</p>

                <hr />
        <asp:MultiView ID="MultiView1" runat="server">

            <%-- List of Outgoing Documents --%>
            <asp:View ID="View1" runat="server">
             

                <div class="pull-right">
                    <table>
                        <tr>
                            <td><asp:LinkButton ID="btnSearch" CssClass="btn btn-info btn-flat" runat="server"><i class="fa fa-search"></i></asp:LinkButton></td>
                            <td>
                                <asp:Panel ID="Panel1" DefaultButton="Button1"  runat="server">
                                <asp:TextBox ID="txtSearch" CssClass="form-control " runat="server"></asp:TextBox>
                                    <asp:Button ID="Button1" runat="server" Visible="false"  Text="Button" />
                                </asp:Panel>

                            </td>
                        </tr>
                    </table>
                    
                    
                </div>

                <div class="pull-left ">
                    <asp:LinkButton ID="btnAdd" CssClass="btn btn-flat btn-info " runat="server"><i class="fa fa-plus"></i> New </asp:LinkButton>
                </div>


                <asp:GridView ID="GVOutgoing" CssClass="table table-bordered table-hover table-striped" Width="100%" DataKeyNames="Guid" AllowPaging="true" PageSize="100" OnPageIndexChanging="GVOutgoing_PageIndexChanging" AutoGenerateColumns="false" runat="server">
                    <Columns>
                        <asp:TemplateField HeaderText="Track Number">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnSelect" CommandName="Select" runat="server"><%#Eval("TrackNumber") %></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="TrackNumber" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Out Going" SortExpression="Outgoing" />
                        <asp:BoundField DataField="Outgoing" HeaderText="Out Going" SortExpression="Outgoing" />
                        <asp:BoundField DataField="Address" HeaderText="Address" SortExpression="Address" />
                        <asp:BoundField DataField="Subject" HeaderText="Subject" SortExpression="Subject" />
                        <asp:BoundField DataField="Office" HeaderText="Office" SortExpression="Office" />
                        <asp:BoundField DataField="DateRecieved" HeaderText="DateRecieved" DataFormatString="{0: MMM dd, yyyy}" SortExpression="Remarks" />
                        <asp:BoundField DataField="Remarks" ItemStyle-CssClass="hidden" HeaderStyle-CssClass="hidden" HeaderText="Out Going" SortExpression="Outgoing" />
 
                         </Columns>
                </asp:GridView>


            </asp:View>


         <%-- New Outgoing Documents --%>
              <asp:View ID="View2" runat="server">
                   
                  <div class="pull-right ">
                      <asp:LinkButton ID="btnBack" CssClass="btn btn-flat btn-info" runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton>
                  </div>

                  <div class="col-lg-7 ">
                       
                  <table class="table">
                      <tr>
                          <td>Track Number <asp:RequiredFieldValidator id="r1" runat="server"  ControlToValidate="txtTrackNumber" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td>
                              <asp:TextBox ID="txtTrackNumber" CssClass="form-control " runat="server"></asp:TextBox>
                          </td>
                      </tr>
                        <tr>
                          <td>Outgoing <asp:RequiredFieldValidator id="RequiredFieldValidator1" runat="server"  ControlToValidate="txtOutgoing" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td> <asp:TextBox ID="txtOutgoing" CssClass="form-control " runat="server"></asp:TextBox>
                          </td>
                      </tr>
                        <tr>
                          <td>Date Recieved <asp:RequiredFieldValidator id="RequiredFieldValidator2" runat="server"  ControlToValidate="txtDateRecieved" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td> <asp:TextBox ID="txtDateRecieved" CssClass="form-control " runat="server"></asp:TextBox>
                               <asp:CalendarExtender ID="c1" PopupButtonID="txtDateRecieved" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="txtDateRecieved" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>

                          </td>
                      </tr>
                        <tr>
                          <td>Address <asp:RequiredFieldValidator id="RequiredFieldValidator3" runat="server"  ControlToValidate="txtAddress" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td><asp:TextBox ID="txtAddress" CssClass="form-control " runat="server"></asp:TextBox>

                          </td>
                      </tr>
                        <tr>
                          <td>Subject <asp:RequiredFieldValidator id="RequiredFieldValidator4" runat="server"  ControlToValidate="txtSubject" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                         <td><asp:TextBox ID="txtSubject" CssClass="form-control " runat="server"></asp:TextBox>

                         </td> 
                            
                      </tr>
                        <tr>
                          <td>Office <asp:RequiredFieldValidator id="RequiredFieldValidator5" runat="server"  ControlToValidate="txtOffice" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td><asp:TextBox ID="txtOffice" CssClass="form-control " runat="server"></asp:TextBox>
                         </td>
                      </tr>
                        <tr>
                          <td>Remarks <asp:RequiredFieldValidator id="RequiredFieldValidator6" runat="server"  ControlToValidate="txtRemarks" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td>
                              <asp:TextBox ID="txtRemarks" CssClass="form-control "  TextMode="MultiLine" runat="server"></asp:TextBox>

                          </td>
                      </tr>
                      <tr>
                         <td> </td>
                         <td>
                               <asp:LinkButton ID="btnSave" CssClass="btn btn-success pull-right btn-flat" Width="150" ValidationGroup="dotx" runat="server">Save</asp:LinkButton>
                         </td>
                      </tr>
                  </table>
                     </div>

            </asp:View>



         <%-- Edit Outgoing Documents --%>
            <asp:View ID="View3" runat="server">


                <div class="pull-right ">
                            <asp:LinkButton ID="btnBack1" CssClass="btn btn-flat btn-info" runat="server"><i class="fa fa-chevron-circle-left "></i> Back</asp:LinkButton>

                </div>
                <asp:HiddenField ID="OutgoingGuid" runat="server" />
                  <asp:HiddenField ID="OutgoingID" runat="server" />
                <div class="col-md-7">

               
                <table class="table">
                      <tr>
                          <td>Track Number <asp:RequiredFieldValidator id="RequiredFieldValidator7" runat="server"  ControlToValidate="txtTrackNumber" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td>
                              <asp:TextBox ID="txtTrackNumber1" CssClass="form-control " runat="server"></asp:TextBox>
                          </td>
                      </tr>
                        <tr>
                          <td>Outgoing <asp:RequiredFieldValidator id="RequiredFieldValidator8" runat="server"  ControlToValidate="txtOutgoing" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td> <asp:TextBox ID="txtOutgoing1" CssClass="form-control " runat="server"></asp:TextBox>
                          </td>
                      </tr>
                        <tr>
                          <td>Date Recieved <asp:RequiredFieldValidator id="RequiredFieldValidator9" runat="server"  ControlToValidate="txtDateRecieved" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td> <asp:TextBox ID="txtDateRecieved1" CssClass="form-control " runat="server"></asp:TextBox>
                               <asp:CalendarExtender ID="CalendarExtender1" PopupButtonID="txtDateRecieved1" PopupPosition="TopRight" CssClass="cal_Theme1 "   runat="server" TargetControlID="txtDateRecieved1" Format="MMM dd, yyyy">
                                                            </asp:CalendarExtender>

                          </td>
                      </tr>
                        <tr>
                          <td>Address <asp:RequiredFieldValidator id="RequiredFieldValidator10" runat="server"  ControlToValidate="txtAddress" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td><asp:TextBox ID="txtAddress1" CssClass="form-control " runat="server"></asp:TextBox>

                          </td>
                      </tr>
                        <tr>
                          <td>Subject <asp:RequiredFieldValidator id="RequiredFieldValidator11" runat="server"  ControlToValidate="txtSubject" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                         <td><asp:TextBox ID="txtSubject1" CssClass="form-control " runat="server"></asp:TextBox>

                         </td> 
                            
                      </tr>
                        <tr>
                          <td>Office <asp:RequiredFieldValidator id="RequiredFieldValidator12" runat="server"  ControlToValidate="txtOffice" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td><asp:TextBox ID="txtOffice1" CssClass="form-control " runat="server"></asp:TextBox>
                         </td>
                      </tr>
                        <tr>
                          <td>Remarks <asp:RequiredFieldValidator id="RequiredFieldValidator13" runat="server"  ControlToValidate="txtRemarks" Font-Size="Medium"   ValidationGroup="dotx"  Display="Dynamic"  ForeColor="Red" ><i class="fa fa-exclamation-circle"></i></asp:RequiredFieldValidator></td>
                          <td>
                              <asp:TextBox ID="txtRemarks1" CssClass="form-control "  TextMode="MultiLine" runat="server"></asp:TextBox>

                          </td>
                      </tr>
                      <tr>
                         <td> </td>
                         <td>  
                             
                              <asp:LinkButton ID="btnRemove" OnClientClick="return confirm('Are you sure you want to Remove this Record?')" CssClass="btn btn-danger pull-right btn-flat" Width="150"   runat="server">Remove</asp:LinkButton>
                              <asp:LinkButton ID="btnUpdate" CssClass="btn btn-success pull-right btn-flat" Width="150" ValidationGroup="dotx" runat="server">Save</asp:LinkButton>
                            
                         </td>
                      </tr>
                  </table>
                 </div>
            </asp:View>

        </asp:MultiView>
          </div>
          
          </div>









  <div id="Success" class="modal fade" role="dialog">
  <div class="modal-dialog">

    <!-- Modal content-->
    <div class="modal-content">
      <div class="modal-header " style="background-color:#2ecc71">
        <button type="button" class="close" data-dismiss="modal">&times;</button>
            <h4 class="modal-title" style="color:white "><i class="fa fa-bell-o"></i> System Notification</h4>

      </div>
      <div class="modal-body">
          <asp:Label ID="Label1" runat="server" Font-Size="Large"  ForeColor="Green"   ><i class='fa fa-check'></i> Successfully Saved</asp:Label>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
      </div>
    </div>

  </div>
</div>






       
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />


    <script>
        function openModal() {
            $('#Success').modal('show');
        }
    </script>


</asp:Content>

