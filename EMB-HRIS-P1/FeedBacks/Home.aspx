<%@ Page Title="" Language="VB" MasterPageFile="~/FeedBacks/site.master" AutoEventWireup="false" CodeFile="Home.aspx.vb" Inherits="FeedBacks_Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <section class="content">
           
          <!-- Default box -->
          <div class="box  box-info">
            <div class="box-header with-border">
              <h3 class="box-title">Feedbacks</h3>
             
            </div>
            <div class="box-body">

                
              <asp:Repeater ID="Repeater1"  OnItemCommand="Repeater1_ItemCommand" runat="server">
                  <ItemTemplate>
                      <div>
                    <div class="pull-right">
                       <%#Eval("CreatedDate") %>
                    </div>
              
                <h2>  <asp:LinkButton ID="btnSelect" CommandName="SelectMe" CommandArgument='<%#Eval("Guid") %>' runat="server"><%#Eval("Modules") %></asp:LinkButton></h2>
                          
                <p>
                    <%#Eval("Remarks") %>
                </p>
 
                      <div class="pull-right">
                       <h4><i class="fa fa-edit"></i> Feedbacks (<label style="color:lawngreen"><%#Eval("FeedBacks") %></label>)</h4>
                    </div>

                     <div class="pull-left">
                         <table>
                             <tr>
                                  <td style="color:forestgreen; font-weight:bold"><i class="fa fa-thumbs-up" ></i> (<%#Eval("Likes") %>)&nbsp;</td>
                                  <td style="color:#dec70c; font-weight:bold"><i class="fa fa-lightbulb-o" ></i> (<%#Eval("Suggestion") %>)&nbsp;</td> 
                                  <td style="color:orange; font-weight:bold"><i class="fa fa-meh-o" ></i> (<%#Eval("Concern") %>)&nbsp;</td>
                                  <td style="color:red; font-weight:bold"><i class="fa fa-frown-o" ></i> (<%#Eval("Bad") %>)&nbsp;</td>
                             </tr>
                         </table>
                    </div>
                    <br />
                  </div>
                      <br />
                      <hr />
                  </ItemTemplate> 
              </asp:Repeater>
            </div><!-- /.box-body -->
            
          </div><!-- /.box -->
        </section>


</asp:Content>

