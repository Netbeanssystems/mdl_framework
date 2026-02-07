<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration_Confirmation.aspx.cs" ValidateRequest="false"
    Inherits="Registration_Confirmation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Welcome To Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script type="text/javascript" src="js/jquery.tools.min.js"></script>

    <script type="text/javascript">
        var GB_ROOT_DIR = "./greybox/";
    </script>

    <script type="text/javascript" src="greybox/AJS.js"></script>

    <script type="text/javascript" src="greybox/AJS_fx.js"></script>

    <script type="text/javascript" src="greybox/gb_scripts.js"></script>

    <link href="greybox/gb_styles.css" rel="stylesheet" type="text/css" media="all" />

    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function() { null };
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div id="header">
        <div id="header-inner">
            <div class="header-left">
                <img src="images/logo.jpg"  alt="" />
            </div>
            <div class="header-right">
            </div>
        </div>
    </div>
    <p style="height: 60px;">
    </p>
    <div class="valid_box" runat="server" id="success" visible="false" style="width: 400px;
        text-align: left; margin-left:40px;">
        <asp:Label ID="lbl_message" runat="server"></asp:Label>
    </div>
    <p style="height: 220px;">
    </p>
    <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
