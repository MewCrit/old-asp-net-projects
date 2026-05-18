<%@ Page Title="FeedBacks" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="FeedBacks.aspx.vb" Inherits="Admin_FeedBacks" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <link href="../plugins/morris/morris.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <section class="content-header"> 
        <h1>FEEDBACKS </h1>
    </section>

      <section class="content">


        <div class="row">
              

            <div class="col-md-12" style="background-color: #ecf0f1">
                <div class="row">

                    <div class="col-lg-12">
                        <div class="box box-solid box-default ">
                            <div class="box-header with-border bg-aqua">
                                <h3 class="box-title"><i class="fa fa-pie-chart  "></i> Feedbacks </h3>
                                 
                            </div>
                            <div class="box-body chart-responsive">
                                 
                                <div style="text-align:center "> 
                                     <div class="chart" id="bar-chart" style="height: 300px;"></div>
                                </div> 
                                <hr />

                                <div>
                                    <asp:GridView ID="GvFeedBack" CssClass="table table-bordered table-hover" AutoGenerateColumns="false"  runat="server">
                                        <Columns>
                                             <asp:BoundField DataField="Category" HeaderText="Category" SortExpression="Category" />
                                             <asp:BoundField DataField="Modules" HeaderText="Modules" SortExpression="Modules" />
                                             <asp:BoundField DataField="Remarks" HeaderText="Remarks" SortExpression="Remarks" />
                                             <asp:BoundField DataField="CreatedBy" HeaderText="CreatedBy" SortExpression="CreatedBy" /> 
                                        </Columns>
                                    </asp:GridView>
                                     
                                </div>
                                


                            </div>
                            <!-- /.box-body -->
                        </div>
                    </div>




                    </div>
                </div>
            </div>
          </section>
    
    <script src="../plugins/morris/Raphael-min.js"></script>
    <script src="../plugins/morris/morris.min.js"></script>


     
    <asp:HiddenField ID="AccessLevel" runat="server" />
    <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
    <script>
      $(function () {
       
        //BAR CHART
        var bar = new Morris.Bar({
          element: 'bar-chart',
          resize: true,
          data: [
            
          ],
          barColors: ['#00a65a' ],
          xkey: 'y',
          ykeys: ['a' ],
          labels: ['CPU' ],
          hideHover: 'auto'
        });
      });
    </script>

</asp:Content>

