<%@ Page Title="Memorandum Receipt" Language="VB" MasterPageFile="~/Users/Site.master" Debug="true"  AutoEventWireup="false" CodeFile="MemorandumReciept.aspx.vb" Inherits="Users_MemorandumReciept" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <section class="content">
        <section class="content-header">
                <h1> Memorandum Receipt</h1>
            </section>


           <section class="content">

            <div class="row">
                <div class="col-lg-12">
                    <div class="box">
                        <div class="box-header with-border">
                            
                            <table class="hidden">
                                <tr>
                                    <td><asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-flat" runat="server" ><i class="fa fa-search" ></i></asp:LinkButton> </td>
                                    <td><asp:TextBox ID="txtSearch" CssClass="form-control" runat="server" ></asp:TextBox> </td>
                                    <td>  <asp:DropDownList ID="ddlMRYear" CssClass="form-control" runat="server">  </asp:DropDownList></td>
                                </tr>
                            </table>
                             <hr />
                            <h1>COMINGSOON</h1>
                            </div>
                        </div>
                    </div>
                </div>



               </section>

         </section>
     
    

</asp:Content>

