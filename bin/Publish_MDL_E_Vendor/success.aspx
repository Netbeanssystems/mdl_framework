<%@ Page Language="C#" AutoEventWireup="true" CodeFile="success.aspx.cs" Title="Success" Inherits="Publish_MDL_E_Vendor_success" %>


<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Legal Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->

     <!-- Session Code -->

    <script type="text/javascript">
        function SessionExpireAlert(timeout) {
            var seconds = timeout / 1000;

            document.getElementsByName("seconds").innerHTML = seconds;
            setInterval(function () {
                seconds--;
                document.getElementById("seconds").innerHTML = seconds;

            }, 1000);
            setTimeout(function () {
                //Show Popup before 20 seconds of timeout.
                $find("mpeTimeout").show();
            }, timeout - 20 * 1000);
            setTimeout(function () {
                window.location = "Index.aspx?s=0";
            }, timeout);
        };
    </script>

    <!--Session Code Ends here -->
</head>
<body>
    <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
        <!--#include file="inc/menu.asp" -->
    </div>

    <div id="Renew_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_Renew_menu.asp" -->
    </div>
    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>
    <form id="form1" runat="server">
        <div id="main-content">
            <br />
            <div style="float: right; color: black;">
                Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
            </div>
            <br />


            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div id="main-content-inner" class="finalinfo">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>

                <div class="clear">
                </div>

            </div>
        </div>
    </form>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
