<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Welcome.aspx.cs" Inherits="MDLJobPortal2016_Welcome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Job Application Status:: Job Portal :: Mazagon Dock Limited</title>
    <link id="favicon" type="icon shortcut" media="icon" href="/favicon.ico" />
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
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
    <script src="fancyeffect/js/jquery.fancybox.js"></script>
    <script type="text/javascript">        $(document).ready(function (e) {

            $("#btn_Submit").click(function (e) {

                var i = 0;
                $("#form1 input[type=text]").each(function () {

                    var p = $(this).val();
                    if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                        i = i + 1;
                        $(this).val('');
                    }

                });
                if (i > 0) {
                    alert("Html Tags not Allowed");
                    e.preventDefault();
                }

            });

            $(".fancybox").fancybox({});
        });
    </script>
</head>
<body>
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">

        <div id="main-content">
            <div id="main-content-inner">
                <br />
                <!-- <div class="marquee_top">
                        <marquee onmouseout="this.setAttribute('scrollamount', 3, 0);" onmouseover="this.setAttribute('scrollamount', 0, 0);"
                            scrollamount="3">
                    <span style="color:#900; font-weight:bold;"> <label id="lblNews" runat="server"></label> </span>
                    </marquee>
                    </div> -->
                <div class="title-grid">
                    ऑनलाइन भरती / Online Recruitment
                </div>

                <div class="bylateralway">

                    <div class="content-grid" align="center" style="padding: 74px;">
                        <a href="Login.aspx?msg=e" class="link-box"><span class="button lg-button">Executive</span><br />
                            022 - 2376 4108/4174</a>
                         <a href="https://www.ncs.gov.in/Pages/default.aspx" target="_blank" class="link-box">
                             <span class="button lg-button" title="External link that opens in a new window">Non Executive</span><br />
                                022 - 2376 4125/4123</a>

                        <a href="../mdlapprentice/Login.aspx?msg=e" class="link-box"><span class="button lg-button">Apprentice</span><br />
                            022 - 2376 4108/4174</a>
                    </div>
                </div>

            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
