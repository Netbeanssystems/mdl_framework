<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master" ValidateRequest="true" CodeFile="Terms_and_conditions.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript">
        function check() {
            var chk = document.getElementById("chk_accept").checked;

            if (chk) {

            }
            else {
                alert("Accept Terms and conditions!!");
                window.focus();
            }

        }
        function Closewin() {
            //alert("Please accept Terms and Conditions to continue!!");
            //window.opener.focus();
            //window.close()
            window.open("Dashboard.aspx");
            window.close();
        }
    </script>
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
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">ऑनलाइन आवेदन के लिए निर्देश / Instructions for Online Application</div>
            <div class="instructholds">
                <div id="jobInstruction" runat="server"></div>
                <label for="chk_accept">
                    <asp:CheckBox ID="chk_accept" runat="server"/>
                    मैंने उपरोक्त निर्देश पढ़े है / I have read above instructions</label>
                <ul class="btnhold">
                    <li>
                        <asp:HiddenField ID="hf_idvalue" runat="server" />
                        <asp:Button ID="btn_accept" runat="server" OnClick="btn_accept_click" CssClass="button-sub" OnClientClick="check();" Text="स्वीकार करना / Accept" />
                    </li>
                    <li>
                        <asp:Button ID="btn_decline" runat="server" CssClass="button-sub" OnClientClick="Closewin();" Text="इन्कार करना / Decline" />
                    </li>
                </ul>
            </div>
        </div>
    </div>
    <style>
        .instructholds {
            width: 589px;
        }
        label {
            margin-left: 135px;
        }
    </style>
</asp:Content>

