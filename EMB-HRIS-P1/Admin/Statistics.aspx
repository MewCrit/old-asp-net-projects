<%@ Page Title="Statistics" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Statistics.aspx.vb" Inherits="Admin_Statistics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <section class="content-header">

        <div class="pull-right ">
            <asp:DropDownList ID="ddlRegionalOffice" AutoPostBack="true" CssClass="form-control " runat="server"></asp:DropDownList>
        </div>

        <h1>STATISTICS  </h1>
    </section>


    <section class="content">


        <div class="row">
            <div class="col-lg-3 col-xs-6">
                <!-- small box -->
                <div class="small-box bg-blue">
                    <div class="inner">
                        <h3>
                            <asp:Label ID="lblkey" runat="server" Text="0"></asp:Label></h3>
                        <p>
                            <asp:LinkButton ID="btnKey" ForeColor="White" data-toggle="modal" data-target="#KeyPersonnel" runat="server" Text="Key Personnel"></asp:LinkButton>
                        </p>
                    </div>
                    <div class="icon">
                        <i class="fa fa-black-tie"></i>
                    </div>
                </div>


                <div id="KeyPersonnel" class="modal fade" role="dialog">
                    <div class="modal-dialog  ">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header bg-blue">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Key Personnel</h4>
                            </div>
                            <div class="modal-body">
                                <asp:GridView ID="GvKeyPersonnels" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Full Name" />
                                        <asp:BoundField DataField="Position" HeaderText="Position" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            </div>
                        </div>

                    </div>
                </div>

            </div>
             
            <div class="col-lg-3 col-xs-6">
                <!-- small box -->
                <div class="small-box bg-green">
                    <div class="inner">
                        <h3>
                            <asp:Label ID="lblkeySub" runat="server" Text="0"></asp:Label></h3>
                        <p>
                            <asp:LinkButton ID="btnSubKey" ForeColor="White" data-toggle="modal" data-target="#KeySubPersonnel" runat="server" Text="Sub Key Personnel"></asp:LinkButton>
                        </p>
                    </div>
                    <div class="icon">
                        <i class="fa fa-male"></i>
                    </div>
                </div> 

                <div id="KeySubPersonnel" class="modal fade" role="dialog">
                    <div class="modal-dialog  ">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header bg-green">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Sub Key Personnel</h4>
                            </div>
                            <div class="modal-body">
                                <asp:GridView ID="GVSubKey" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Full Name" />
                                        <asp:BoundField DataField="Position" HeaderText="Position" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            </div>
                        </div>

                    </div>
                </div>


            </div>

            <div class="col-lg-3 col-xs-6">
                <!-- small box -->
                <div class="small-box bg-aqua">
                    <div class="inner">
                        <h3>
                            <asp:Label ID="lbldetailed" runat="server" Text="0"></asp:Label></h3>
                        <p>
                            <asp:LinkButton ID="btnDetailed" ForeColor="White" data-toggle="modal" data-target="#DetailedPersonnel" runat="server" Text="Detailed Personnel"></asp:LinkButton>
                        </p>
                    </div>
                    <div class="icon">
                        <i class="fa  fa-undo"></i>
                    </div>
                </div>


                <div id="DetailedPersonnel" class="modal fade" role="dialog">
                    <div class="modal-dialog  ">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header bg-aqua">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Detailed Personnel</h4>
                            </div>
                            <div class="modal-body">
                                <asp:GridView ID="GvDetailed" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Full Name" />
                                        <asp:BoundField DataField="Position" HeaderText="Position" />
                                        <asp:BoundField DataField="DetailedOffice" HeaderText="Regional Office" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            </div>
                        </div>

                    </div>
                </div>


            </div>

            <div class="col-lg-3 col-xs-6">
                <!-- small box -->
                <div class="small-box bg-yellow">
                    <div class="inner">
                        <h3>
                            <asp:Label ID="lblRetired" runat="server" Text="0"></asp:Label></h3>
                        <p>
                            <asp:LinkButton ID="btnRetired" ForeColor="White" data-toggle="modal" data-target="#Retired" runat="server" Text="Retired"></asp:LinkButton>
                        </p>
                    </div>
                    <div class="icon">
                        <i class="fa fa-wheelchair"></i>
                    </div>
                </div>


                <div id="Retired" class="modal fade" role="dialog">
                    <div class="modal-dialog  ">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header bg-yellow">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Retired</h4>
                            </div>
                            <div class="modal-body">
                                  <asp:GridView ID="GVRetired" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Name" /> 
                                        <asp:BoundField DataField="DateRetired" DataFormatString="{0: MMMM dd, yyyy}" HeaderText="Date Retired" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            </div>
                        </div>

                    </div>
                </div>


            </div>
             
        </div>

         <div class="row">
            <div class="col-lg-3 col-xs-6">
                <!-- small box -->
                <div class="small-box bg-red">
                    <div class="inner">
                        <h3>
                            <asp:Label ID="lblResigned" runat="server" Text="0"></asp:Label></h3>
                        <p>
                            <asp:LinkButton ID="btnResigned" ForeColor="White" data-toggle="modal" data-target="#Resigned" runat="server" Text="Resigned"></asp:LinkButton>
                        </p>
                    </div>
                    <div class="icon">
                        <i class="fa fa-sign-out"></i>
                    </div>
                </div>


                <div id="Resigned" class="modal fade" role="dialog">
                    <div class="modal-dialog  ">
                        <!-- Modal content-->
                        <div class="modal-content">
                            <div class="modal-header bg-red">
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                                <h4 class="modal-title">Resigned</h4>
                            </div>
                            <div class="modal-body">
                                <asp:GridView ID="GVResigned" CssClass="table table-bordered table-striped" AutoGenerateColumns="false" runat="server">
                                    <Columns>
                                        <asp:BoundField DataField="FullName" ItemStyle-Font-Size="Medium" HeaderText="Full Name" />
                                        <asp:BoundField DataField="DateResigned" DataFormatString="{0: MMMM dd, yyyy}" HeaderText="Date Resigned" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="modal-footer">
                                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            </div>
                        </div>

                    </div>
                </div>

            </div>
             
          
        </div>

    </section>

    <asp:HiddenField ID="AccessLevel" runat="server" />

</asp:Content>

