<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Default.aspx.vb" Debug="true"  Inherits="Cashier_Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <style type="text/css" >
        
        #batch {
            background: url('Video.mp4') no-repeat top left transparent;
            width: 400px;  
            height: 300px;  
            position: relative;
        }
        #batch video {
         position: absolute;
         height:200px;
         width:200px
        }
        video.fullscreen { 
              position: fixed;
              top: 50%;
              left: 50%;
              min-width: 100%;
              min-height: 100%;
              width: auto;
              height: auto;
              z-index: -100;
              transform: translate(-50%, -50%);
            }
        </style>
    
    
</head>
 
<body>
    <form id="form1" runat="server">
    <div>
    
       <video poster="https://www.youtube.com/watch?v=8YQIaOldDU8&t=59s" id="bgvid" playsinline autoplay muted loop>
               <source src="https://www.youtube.com/watch?v=8YQIaOldDU8&t=59s" type="video/mp4"/>
            </video>
             
        <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    
    </div>
    </form>
</body>
</html>
