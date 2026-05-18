<%@ Page Title="Info Graphics" Language="VB" MasterPageFile="~/Admin/MasterPage.master" MaintainScrollPositionOnPostback="true" AutoEventWireup="false" CodeFile="InfoGraph.aspx.vb" Inherits="Admin_InfoGraph" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../plugins/morris/morris.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">
        <div class="pull-right ">
            <asp:DropDownList ID="ddlRegionalOffice"  AutoPostBack="true"  CssClass="form-control " runat="server"></asp:DropDownList>
        </div>

        <h1>DASHBOARD - <small>Info Graphic display of data from database.</small>  </h1>
    </section>
     
    <section class="content">
         
        <div class="row">
               
            <div class="col-md-12" style="background-color: #ecf0f1">
                <div class="row">
                    
                    <div class="col-md-3">
                        <!-- Appointment Charts --> 

                        <div class="box box-solid box-primary">
                            <div class="box-header with-border bg-blue">
                                <h3 class="box-title"><i class="fa fa-pie-chart "></i> Appointments</h3>
                                 
                            </div>
                            <div class="box-body chart-responsive">
                                  <div class="chart" id="Appointment-Chart" style="height: 250px; position: relative;"></div>

                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->


                    </div>
                    <div class="col-md-3">
                        <!-- Gender Charts -->
                        <div class="box box-solid box-info">
                            <div class="box-header with-border bg-aqua">
                                <h3 class="box-title"><i class="fa fa-pie-chart "></i> Genders</h3>
                                
                            </div>
                            <div class="box-body chart-responsive">
                                <div class="chart" id="Gender-Chart" style="height: 250px; position: relative;"></div>
                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->
                         
                    </div> 
                    <div class="col-md-3">
                        <!-- Blood Charts -->
                        <div class="box box-solid box-danger">
                            <div class="box-header with-border bg-red">
                                <h3 class="box-title"><i class="fa fa-pie-chart "></i> Blood Types</h3>
                                 
                            </div>
                            <div class="box-body chart-responsive">
                                  <div class="chart" id="Blood-Chart" style="height: 250px; position: relative;"></div>

                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->


                    </div>
                    <div class="col-md-3">
                        <!-- Religion Charts -->
                        <div class="box box-solid box-warning">
                            <div class="box-header with-border bg-yellow">
                                <h3 class="box-title"><i class="fa fa-pie-chart "></i> Religions</h3>
                                
                            </div>
                            <div class="box-body chart-responsive">
                                <div class="chart" id="Religion-Chart" style="height: 250px; position: relative;"></div>
                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->


                    </div>

                     
                    <div class="col-md-12">
                        <!-- Recrutiment Charts -->
                        <div class="box box-solid box-success">
                            <div class="box-header with-border bg-green">
                               

                                <h3 class="box-title"><i class="fa fa-line-chart "></i> Yearly Recruitments</h3>
                                
                            </div>
                            <div class="box-body chart-responsive">
                                 <div class="pull-right">
                                    <asp:DropDownList ID="ddlApointments" CssClass="form-control " AutoPostBack="true" runat="server">
                                        <asp:ListItem>Regular</asp:ListItem>
                                         <asp:ListItem>Contractual</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="pull-left">
                                    <asp:Label ID="lblAppointment" Font-Size="Larger"  runat="server" Text="Label"></asp:Label>
                                </div>

                                <div class="chart" id="Recruitment-Chart" style="height: 300px; position: relative;"></div>
                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->


                    </div>

                    
                    <div class="col-md-6">
                           <!-- Ethnicity Charts -->
                        <div class="box box-solid ">
                            <div class="box-header with-border bg-fuchsia ">
                                <h3 class="box-title"><i class="fa fa-bar-chart "></i> Ethnicity</h3> 
                            </div>
                            <div class="box-body chart-responsive">
                                <div class="chart" id="Ethnicity-Chart" style="height: 300px; position: relative;"></div>
                            </div>
                            <!-- /.box-body -->

                            <br />
                                        <!-- Ethnicity Charts -->
                        <div class="box box-solid ">
                            <div class="box-header with-border bg-lime ">
                                <h3 class="box-title"><i class="fa fa-bar-chart "></i> Trainings in Foreign Country</h3>
                                
                            </div>
                            <div class="box-body chart-responsive">
                                <div class="chart" id="Country-Chart" style="height: 300px; position: relative;"></div>
                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->


                        </div>
                        <!-- /.box -->
                         </div>
                    <div class="col-md-6">
                     
                     </div>


                    <div class="col-md-6">
                       <!-- Most Loyal Charts -->
                        <div class="box box-solid ">
                            <div class="box-header with-border bg-purple">
                                <h3 class="box-title"><i class="fa fa-table "></i> Top 10 Years in Service </h3>
                                
                            </div>


                            <div class="box-body chart-responsive">
                            
                                <div class="pull-right">
                                    <asp:DropDownList ID="Appointment" AutoPostBack="true" CssClass="form-control" runat="server">
                                        <asp:ListItem>Regular</asp:ListItem>
                                        <asp:ListItem>Contractual</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                
                                    <asp:GridView ID="GVTopusers" CssClass="table table-bordered" AutoGenerateColumns="false" OnRowDataBound="GVTopusers_RowDataBound" PageSize="10" runat="server">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Image ID="imgUser" CssClass="img-bordered img-circle " ImageUrl='<%#Eval("PhotoPath") %>' Height="50px" Width="50px" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FullName" HeaderText="Name"  ItemStyle-Font-Size="Medium"  />
                                        <asp:BoundField DataField="Appointment" HeaderText="Appointment"   /> 
                                        <asp:BoundField DataField="DateRegular" HeaderText="Years in Service" ItemStyle-Font-Size="Medium"   />

                                    </Columns>
                                </asp:GridView>

                                   <asp:GridView ID="GVTopusersContract" Visible="false"  CssClass="table table-bordered" AutoGenerateColumns="false" OnRowDataBound="GVTopusers_RowDataBound" PageSize="10" runat="server">
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Image ID="imgUser" CssClass="img-bordered img-circle " ImageUrl='<%#Eval("PhotoPath") %>' Height="50px" Width="50px" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FullName" HeaderText="Name"  ItemStyle-Font-Size="Medium"  />
                                        <asp:BoundField DataField="Appointment" HeaderText="Appointment"   /> 
                                        <asp:BoundField DataField="DateHired" HeaderText="Years in Service" ItemStyle-Font-Size="Medium"   />

                                    </Columns>
                                </asp:GridView>
                            </div>
                            <!-- /.box-body -->
                        </div>
                        <!-- /.box -->
                     </div>
            

                </div>
                 
                <br />

             

 
            </div>


        </div>

    </section>











    <asp:HiddenField ID="AccessLevel" runat="server" />


     
    <script src="../plugins/morris/Raphael-min.js"></script>
    <script src="../plugins/morris/morris.min.js"></script>
    
    <script>
        $(function () { 

             var donut = new Morris.Donut({
                element: 'Appointment-Chart',
                resize: true,
                colors: [ "#2980b9", "#27ae60", "#c0392b" ],
                data: [
                    <asp:PlaceHolder ID="PlaceHolder2" runat="server"></asp:PlaceHolder>
                ],
                hideHover: 'auto'
            });
           
        });
    </script>

    <script>
        $(function () { 

             var donut = new Morris.Donut({
                element: 'Gender-Chart',
                resize: true,
                colors: [  "#F1A9A0", "#81CFE0" ],
                data: [
                  <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder> 
                ],
                 hideHover: 'auto',
                 
            });
           
        });
    </script>

    <script>
      $(function () {
         

        // LINE CHART
        var line = new Morris.Line({
            element: 'Recruitment-Chart',
          resize: true,
          data: [
            <asp:PlaceHolder ID="PlaceHolder3" runat="server"></asp:PlaceHolder>
            
          ],
          xkey: 'y',
          ykeys: ['item1' ], 
          labels: ['Recruits'],
          lineColors: ['#3c8dbc'],
          hideHover: 'auto'
        });

        //DONUT CHART
       
      });
    </script>
     
    <script>
        $(function () { 

             var donut = new Morris.Donut({
                element: 'Blood-Chart',
                resize: true,
                colors: [  "#e74c3c", "#e67e22", "#f1c40f", "#8e44ad", "#2980b9", "#27ae60", "#16a085", "#34495e", "#E08283", "#D35400", "#03C9A9", "#C8F7C5" ],
                data: [
                  <asp:PlaceHolder ID="PlaceHolder4" runat="server"></asp:PlaceHolder>
                ],
                 hideHover: 'auto',
                 
            });
           
        });
    </script>

    <script>
        $(function () { 

             var donut = new Morris.Donut({
                element: 'Religion-Chart',
                resize: true,
                colors: [  "#e74c3c", "#e67e22", "#f1c40f", "#8e44ad", "#2980b9", "#27ae60", "#16a085", "#34495e", "#E08283", "#D35400", "#03C9A9", "#C8F7C5" ],
                data: [
                      <asp:PlaceHolder ID="PlaceHolder5" runat="server"></asp:PlaceHolder> 
                ],
                 hideHover: 'auto',
                 
            });
           
        });
    </script>
       <script>
        $(function(){
            //BAR CHART
            var bar = new Morris.Bar({
                element: 'Ethnicity-Chart',
                resize: true,
                data: [
                  <asp:PlaceHolder  ID="PlaceHolder7" runat="server"/>
                ],
                barColors: ['#5D8CAE' ],
                xkey: 'y',
                ykeys: ['a'  ],
                labels: ['Ethnicity' ],
                hideHover: 'auto'
            });
        });
    </script>
    <script>
        $(function(){
            //BAR CHART
            var bar = new Morris.Bar({
                element: 'Country-Chart',
                resize: true,
                data: [
                  <asp:PlaceHolder  ID="PlaceHolder8" runat="server"/>
                ],
                barColors: ['#00a65a' ],
                xkey: 'y',
                ykeys: ['a' ],
                labels: ['Country' ],
                hideHover: 'auto'
            });
        });
    </script>

      <asp:PlaceHolder ID="PlaceHolder6" runat="server"></asp:PlaceHolder>

</asp:Content>

