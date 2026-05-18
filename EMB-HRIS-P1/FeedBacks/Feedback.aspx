<%@ Page Title="FeedBacks" Language="VB" MasterPageFile="~/FeedBacks/site.master" AutoEventWireup="false" CodeFile="Feedback.aspx.vb" Inherits="FeedBacks_Feedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

       <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
        <ProgressTemplate>
            <div class="xx">
                <div class="cx">
                    <img src="../img/loading.gif" alt="" />
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

       

    <section class="content">
           
          <!-- Default box -->
          <div class="box  box-info">
                       
                        <div class="box-body">
                           
                            <div class="pull-right">
                                <button type="button" data-toggle="modal" data-target="#myModal" class="btn btn-info btn-flat  "><i class="fa fa-edit"></i> Write your Feedback </button>
                            </div> 

                            <h4>FEEDBACKS FROM CLIENTS - Give us a feedback from the system it will help us alot. </h4> 
               
                        </div><!-- /.box-body -->
             

                      </div>
            <!-- /.box -->
     
        <asp:GridView ID="GvFeedback" Width="100%" PageSize="20" OnRowDataBound="GvFeedback_RowDataBound" OnPageIndexChanging="GvFeedback_PageIndexChanging"  AllowPaging="true"  CssClass="table table-bordered " AutoGenerateColumns="false" runat="server">
            <Columns> 
                  <asp:TemplateField>
                    <ItemTemplate>

                        <div class="box  box-success">
                       
                        <div class="box-body">
                            <div class="row">
                            <asp:Label ID="lblUserId" runat="server" CssClass="hidden" Text='<%#Eval("UserId") %>' />
                                <div class="col-md-3">
                                    <div style="text-align:center ">
                                        <asp:Image ID="Image1" Height="120" Width="120" AlternateText="Image" CssClass="img-bordered img-circle " runat="server" />
                                    <br /> <br />
                                    <asp:Label ID="lblName" runat="server" Font-Size="Large" />
                                    <br /> <br />
                                     <asp:Label ID="lblFeedBack" runat="server" Text='<%#Eval("Category") %>' />
                                    </div>
                                </div>

                                 <div class="col-md-9">
                                     <div class="pull-right ">
                                         <asp:Label ID="lblDate" runat="server" Font-Size="Medium"  > <%#Eval("CreatedDate") %></asp:Label>
                                     </div>

                                     <br /> <br />
                                       <p>
                                           <asp:Label ID="Label1" runat="server"  Font-Size="Medium"   > <%#Eval("Remarks") %></asp:Label>
                                       </p>
                                </div>

                            </div>
               
                        </div><!-- /.box-body -->
            
                      </div>
                      <br />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
                <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
        </asp:GridView>


        </section>

    
    <div id="myModal" class="modal fade" role="dialog">
          <div class="modal-dialog  ">
               
            <div class="modal-content">
              <div class="modal-header bg-purple">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-edit"></i> Write your FeedBack</h4>
              </div>
              <div class="modal-body">
               
                    <table class="table">
                        <tr>
                             <td>
                                  <i class="fa fa-thumbs-up fa-3x" style="color:forestgreen"></i> <br /> <br />
                                 <asp:RadioButton ID="isLIKE" GroupName="Category" Text="&nbsp;&nbsp;&nbsp;LIKE" ForeColor="ForestGreen"  runat="server" /></td>
                             <td>
                                   <i class="fa fa-lightbulb-o  fa-3x" style="color:yellow "></i> <br /> <br />
                                 <asp:RadioButton ID="isSUGGESTION" GroupName="Category" ForeColor="Yellow" Text="&nbsp;&nbsp;&nbsp;SUGGESTION" runat="server" /></td>

                             <td>
                                  <i class="fa fa-meh-o fa-3x" style="color:orange "></i> <br /> <br />
                                 <asp:RadioButton ID="isCONCERN" GroupName="Category" ForeColor="Orange" Text="&nbsp;&nbsp;&nbsp;CONCERN"  runat="server" /></td>
                            <td>
                                  <i class="fa fa-frown-o fa-3x" style="color:#e74c3c "></i> <br /> <br />
                                <asp:RadioButton ID="isBAD" GroupName="Category" ForeColor="#e74c3c" Text="&nbsp;&nbsp;&nbsp;BAD" runat="server" /></td>
 
                        </tr>
                    </table>
                    <br />
                  <b>Remarks Here</b>&nbsp;<asp:RequiredFieldValidator ID="rf1" ValidationGroup="FB" runat="server" ErrorMessage="* Remarks is Required" ForeColor="Red"  ControlToValidate="txtRemarks" Display="Dynamic"></asp:RequiredFieldValidator>
                  <asp:TextBox ID="txtRemarks" CssClass="form-control " TextMode="MultiLine"  style="height:150px" runat="server"></asp:TextBox>

              </div>
              <div class="modal-footer">
                  <asp:LinkButton ID="btnSave"  class="btn btn-flat btn-primary" Width="150" ValidationGroup="FB" runat="server">Save</asp:LinkButton>
               </div>
            </div>
        </div>
            </div>



    <div id="myModal1" class="modal fade" role="dialog">
          <div class="modal-dialog  ">
               
            <div class="modal-content">
              <div class="modal-header bg-green">
                <button type="button" class="close" data-dismiss="modal">&times;</button>
                <h4 class="modal-title"><i class="fa fa-bell-o"></i> Write your FeedBack</h4>
              </div>
              <div class="modal-body">
                  <asp:Label ID="lblMessage" Font-Size="Medium" runat="server" ForeColor="Green" Text="Label"></asp:Label>
              </div>
              <div class="modal-footer">
                </div>
            </div>
        </div>
      </div>


    <script>
        function xModal() {
            $('#myModal1').modal('show');
        }
        $(document).ready(function () {
            $('input').iCheck({
                checkboxClass: 'icheckbox_flat-blue',
                radioClass: 'iradio_flat-blue'
            });
        });
    </script>

     </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnSave" />
        </Triggers>
        </asp:UpdatePanel>
</asp:Content>

