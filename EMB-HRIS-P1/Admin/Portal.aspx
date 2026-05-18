<%@ Page Title="Application Portal" Language="VB" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="false" CodeFile="Portal.aspx.vb" Inherits="Admin_Portal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">


    <section class="content">



        <div class="row">
            <div class="col-md-12">
                <div class="box box-info">
                    <div class="box-header with-border">
                        <h4><i class="fa  fa-globe"></i>Application Portal</h4>

                    </div>
                    <div class="box-body pad table-responsive">

                        <table width="80%">
                            <tr>
                                <td><a href="../Personnel/EmbPersonnels.aspx"> <img src="../img/PDSTile.png" /></a> &nbsp;</td>
                                <td><a href="../Dotx/Search.aspx">  <img src="../img/DotxTile.png" /></a> &nbsp;</td>
                                <td><a href="../Inventory/Home.aspx">  <img src="../img/PropertyTile.png" /></a>&nbsp;</td>
                                <td><a href="#">  <img src="../img/EventTile.png" /></a>&nbsp;</td>
                            </tr>
                        </table>
                        <br />
                    </div>


                </div>
            </div>
        </div>
    </section>

</asp:Content>

