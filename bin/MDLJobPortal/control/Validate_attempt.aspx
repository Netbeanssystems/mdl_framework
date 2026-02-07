<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="Validate_attempt.aspx.cs"
    Inherits="control_Validate_attempt" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Application submitted :: Job Portal :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>
    
<link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
<script src="../js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>

    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>

    <script type="text/javascript">

        function preventBack() { window.history.forward(); }

        setTimeout("preventBack()", 0);

        window.onunload = function () { null };

    </script>

</head>
<body>
    <form id="form1" runat="server">
    <!--#include file="../inc/login.asp" -->
    <div id="main-content">
        <div id="main-content-inner" style="padding: 80px 0">
            <asp:Label ID="lbl_message" runat="server" Font-Bold="True"></asp:Label>
        </div>
    </div>
    <!--#include file="../inc/footer.asp" -->
    </form>
</body>
</html>
