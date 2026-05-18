<%@ Page Title="Log Book" Language="VB" MasterPageFile="~/Dotx/Site.master" AutoEventWireup="false" CodeFile="Logbook.aspx.vb" Inherits="Dotx_Logbook" %>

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


    <div class="box box-info"  style="height:100%">
              <div class="box-header with-border">
                <h3 class="box-title">  <i class="fa fa-book"></i>  Log Book</h3>
              </div>
      <div class="box-body">
              

                <div class="pull-right ">
                    <table>
                        <tr>
                            <td> <asp:LinkButton ID="btnDocLog" CssClass="btn btn-info btn-flat" runat="server">Document Log</asp:LinkButton></td>
                            <td><asp:LinkButton ID="btnPacLog" CssClass="btn btn-info btn-flat" runat="server">Package Log</asp:LinkButton></td>
                            <td><asp:LinkButton ID="btnMyLog" CssClass="btn btn-info btn-flat" runat="server">Office Log Book</asp:LinkButton></td>
                        </tr>
                    </table>

                    </div>
                 <br />
                <asp:MultiView ID="MultiView2" runat="server">


                    <asp:View ID="View4"  runat="server">
                         
                        <p>Documents that you haved acknowledged.</p>
                        <br />  
                         <div class="pull-left">
                           
                             <table>
                                 <tr>
                                     <td><asp:TextBox ID="txtDocSearch" CssClass="form-control " placeholder="Search here." runat="server"></asp:TextBox></td>
                                     <td> <asp:LinkButton ID="btnSearch" CssClass="btn btn-info"  runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                 </tr>
                             </table>
                             
                        </div>

                     

                        <asp:GridView ID="GVActivityLog" CssClass="table table-bordered table-striped table-hover" AutoGenerateColumns="false" AllowPaging="true" PageSize="100" OnPageIndexChanging="GVActivityLog_PageIndexChanging" runat="server">
                            <Columns>
                                 <asp:BoundField DataField="TrackNumber" HeaderText="Tracking Number" ItemStyle-Width="130" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="Medium"      />
                                 <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-HorizontalAlign="Center"   />
                                 <asp:BoundField DataField="FromOffice" HeaderText="From" ItemStyle-HorizontalAlign="Center"   />
                                 <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" DataFormatString="{0: MMM dd, yyyy}" ItemStyle-Width="110" ItemStyle-HorizontalAlign="Center"     />
                                 <asp:BoundField DataField="RoutedBy" HeaderText="Routed By" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="130"  />
                                 <asp:BoundField DataField="AcknowledgeBy" HeaderText="Acknowledge By" ItemStyle-HorizontalAlign="Center"   ItemStyle-Width="110" />
                                 <asp:BoundField DataField="AcknowledgeDate" HeaderText="AcknowledgeDate" DataFormatString="{0: MMM dd, yyyy}" ItemStyle-Width="110" ItemStyle-HorizontalAlign="Center"   />
                            </Columns> 
                            <EmptyDataTemplate>
                                <h5><i class="fa fa-close"></i> Nothing Found</h5>
                            </EmptyDataTemplate>
                           
                            <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                        </asp:GridView>

                    </asp:View>


                    <asp:View ID="View5" runat="server">
                           <p>Packages that you haved acknowledged.</p>
                         <br />  
                         <div class="pull-left">
                           
                             <table>
                                 <tr>
                                     <td><asp:TextBox ID="txtPacSearch" CssClass="form-control " placeholder="Search here." runat="server"></asp:TextBox></td>
                                     <td> <asp:LinkButton ID="btnPacSearch" CssClass="btn btn-info"  runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                 </tr>
                             </table>
                             
                        </div>
                          

                    <asp:GridView ID="GVAcknowledgePacDoc" CssClass="table table-bordered table-striped table-hover  " PageSize="100" OnPageIndexChanging="GVAcknowledgePacDoc_PageIndexChanging" AllowPaging="true" OnRowDataBound="GVAcknowledgePacDoc_RowDataBound"       DataKeyNames="Guid" AutoGenerateColumns="false"  Width="100%" runat="server">
                       <Columns>
                           <asp:TemplateField ItemStyle-Width="200"  HeaderStyle-Width="200"  ><HeaderTemplate><i class="fa fa-archive "></i>Package Number</HeaderTemplate><ItemTemplate><asp:LinkButton ID="btnPackageNumber"  Font-Size="Medium"  CommandName="Select"  runat="server"><%#Eval("PackageNumber") %></asp:LinkButton></ItemTemplate></asp:TemplateField> 
                           <asp:BoundField DataField="DocumentCount" HeaderText="No. of Documents" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="Tomato"  ItemStyle-Width="150" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="Medium"    />
                           <asp:BoundField DataField="Sender" HeaderText="RoutedBy"  />
                           <asp:BoundField DataField="Reciever" HeaderText="Reciever"  />  
                           <asp:BoundField DataField="OTPConfirm" ItemStyle-HorizontalAlign="Center" HeaderText="Acknowledged"  /> 
                           <asp:BoundField DataField="CreatedDate" HeaderText="Date" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="140"   DataFormatString="{0: MMM dd, yyyy}"  />
                           <asp:BoundField DataField="AcknowledgeDate" HeaderText="Acknowledge Date" ItemStyle-Width="140" ItemStyle-HorizontalAlign="Right"  DataFormatString="{0: MMM dd, yyyy}"  />
                            
                       </Columns>
                          <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                                 <EmptyDataTemplate>
                                <h5><i class="fa fa-close"></i> Nothing Found</h5>
                            </EmptyDataTemplate>
                           
                      
                   </asp:GridView>

                    </asp:View>

                     

                    <asp:View ID="View1" runat="server">
                          <p>Documents that you've routed that have been acknowledged.</p>
                           <br />  
                         <div class="pull-left">
                           
                             <table>
                                 <tr>
                                     <td><asp:TextBox ID="txtMyLogSearch" CssClass="form-control " placeholder="Search here." runat="server"></asp:TextBox></td>
                                     <td> <asp:LinkButton ID="btnMylogSearch" CssClass="btn btn-info"  runat="server"><i class="fa fa-search "></i></asp:LinkButton></td>
                                 </tr>
                             </table>
                             
                        </div>
                        <asp:GridView ID="GVMyLog" CssClass="table table-bordered table-striped" Width="100%" AllowPaging="true" OnPageIndexChanging="GVMyLog_PageIndexChanging" PageSize="100" AutoGenerateColumns="false" runat="server">
                            <Columns> 
                                 <asp:BoundField DataField="TrackNumber" HeaderText="Tracking Number" ItemStyle-Width="130" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="Medium"      />
                                 <asp:BoundField DataField="Subject" HeaderText="Subject" ItemStyle-HorizontalAlign="Center"   />
                                  <asp:BoundField DataField="RoutedDate" HeaderText="Routed Date" DataFormatString="{0: MMM dd, yyyy}" ItemStyle-Width="110" ItemStyle-HorizontalAlign="Center"     />
                                 <asp:BoundField DataField="RoutedBy" HeaderText="Routed By" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="130"  />
                                 <asp:BoundField DataField="AcknowledgeBy" HeaderText="Acknowledge By" ItemStyle-HorizontalAlign="Center"   ItemStyle-Width="110" />
                                 <asp:BoundField DataField="AcknowledgeDate" HeaderText="AcknowledgeDate" DataFormatString="{0: MMM dd, yyyy}" ItemStyle-Width="110" ItemStyle-HorizontalAlign="Center"   />

                            </Columns> 
                                  <EmptyDataTemplate>
                                <h5><i class="fa fa-close"></i> Nothing Found</h5>
                            </EmptyDataTemplate>
                           
                               <PagerStyle HorizontalAlign="Right" CssClass="pagination-ys" />
                        </asp:GridView>



                    </asp:View>


                </asp:MultiView>
                
                        

                               
                 


          </div>
        </div>

     
    
    <asp:HiddenField ID="hfGuid" runat="server" />
    <asp:HiddenField ID="hfOffice" runat="server" />
    <asp:HiddenField ID="hfName" runat="server" />
    <asp:HiddenField ID="hfRole" runat="server" />

            
        </ContentTemplate>
    </asp:UpdatePanel>


</asp:Content>

