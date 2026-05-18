<%@ Page Title="Geo Locations" Language="VB" MasterPageFile="~/Personnel/site.master" AutoEventWireup="false" CodeFile="Geolocation.aspx.vb" Inherits="Personnel_Geolocation" %>
<%@ OutputCache Duration = "10" VaryByParam = "*" VaryByCustom = "Browser" %>  
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
   
  

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   
       <div class="box box-info">
        <div class="box box-header ">


            <div class="pull-right">
                <table>
                    <tr>
                        <td class="bg-blue ">&nbsp;&nbsp;Filter Addresses&nbsp;&nbsp;</td>
                         <td>  <asp:DropDownList ID="ddlAddress" AutoPostBack="true" CssClass="form-control" runat="server">
                                    <asp:ListItem>Residential Address</asp:ListItem>
                                    <asp:ListItem>Permanent Address</asp:ListItem>
                               </asp:DropDownList> 
                         </td>
                        <td>
                             <asp:DropDownList ID="ddlRegionalOffice" AutoPostBack="true" CssClass="form-control" runat="server">
                             </asp:DropDownList> 
                        </td>
                    </tr>
                </table>
            </div>

            <h4><b><i class="fa fa-map-marker "></i> Geo location </b>- Monitors Employees Location: </h4> <small><label style="color:red"><i class="fa fa-exclamation-circle"></i> Please do not leak this informations.</label></small>
        </div> 
    </div>
   
    
      <asp:TextBox ID="lblLatitude" runat="server"  CssClass="hidden" Text="14.734408"></asp:TextBox> 
                  <asp:TextBox ID="lblLongitude" runat="server" CssClass="hidden" Text="121.058870"></asp:TextBox>

        <div id="LoogleMap" style=" width: 100%; height:900px" ></div>

                    <script type="text/javascript">
                        var markers = [
                        <asp:Repeater ID="LoogleMaps" runat="server">
                        <ItemTemplate>
                                    {
                                    "title": '<%# Eval("Name") %>',
                                    "lat": '<%# Eval("Latitude") %>',
                                    "lng": '<%# Eval("Longitude") %>' , 
                                    "description": '<%# Eval("Address") %>'
                                }
                        </ItemTemplate>
                        <SeparatorTemplate> 
                        ,
                        </SeparatorTemplate>
                        </asp:Repeater>
                        ];
            </script>
                <script type="text/javascript">
                    window.onload = function () {
                        var mapOptions = {
                            center: new google.maps.LatLng(markers[0].lat, markers[0].lng), zoom: 12, mapTypeId: google.maps.MapTypeId.ROADMAP
                        };
                        var infoWindow = new google.maps.InfoWindow();
                        var map = new google.maps.Map(document.getElementById("LoogleMap"), mapOptions);
                        for (i = 0; i < markers.length; i++) {
                            var data = markers[i]
                            var myLatlng = new google.maps.LatLng(data.lat, data.lng);
                            var marker = new google.maps.Marker({
                                position: myLatlng,
                                map: map,
                                title: data.title
                            });
                            (function (marker, data) {
                                google.maps.event.addListener(marker, "click", function (e) {
                                    infoWindow.setContent(data.description);
                                    infoWindow.open(map, marker);
                                });
                            })(marker, data);
                        }
                    }
                </script>
                     <script src="https://maps.googleapis.com/maps/api/js?key=AIzaSyDZCfCD6PNXY4YzpzVRL4bX1Mx45hoKneE&callback=myMap"></script>


    <asp:HiddenField ID="AccessLevel" runat="server" />


</asp:Content>

