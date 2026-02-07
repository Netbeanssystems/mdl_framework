<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReVerifyRegLink.aspx.cs"
    Inherits="MDLJobPortal2016_ReVerifyRegLink" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Re Sent Verify Link :: Job Portal :: Mazagon Dock Limited </title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        var message = "";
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
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--#include file="inc/header.asp" -->
            <div id="main-content">
                <div id="main-content-inner" style="padding: 50px 0">



                    <div class="login-box">



                        <div class="batterlogs">
                            <h3>
                                <asp:Label ID="lbl_message" runat="server" Text="ReSend Verify Link"></asp:Label></h3>
                            <div class="holdlogsin">
                                <ul>
                                    <li>
                                        <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                                    </li>
                                    <li>
                                        <label>Email Id</label>
                                        <i class="fa fa-user" aria-hidden="true"></i>
                                        <asp:TextBox ID="txt_username" runat="server" class="width200"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter username"
                                            ControlToValidate="txt_username">*</asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                                ID="rev_txt_username" runat="server" ErrorMessage="Please enter valid Email Id"
                                                ControlToValidate="txt_username" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">*</asp:RegularExpressionValidator>
                                    </li>


                                    <li>
                                        <label class="formLabel" for="normal">
                                            Verification Code (Case Sensitive)<span class="star">*</span></label>
                                        <span class="sidebyside">
                                            <asp:TextBox ID="txt_code" runat="server" MaxLength="4" Width="50px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter security code" ControlToValidate="txt_code">*</asp:RequiredFieldValidator><br />

                                        </span>
                                        <span class="sidebyside">
                                            <asp:Image ID="Image1" runat="server" ImageUrl="~/MDLJobPortal2016/control/image_generater.ashx" />
                                        </span>
                                        (Please type the above code.)
                                    
                                    </li>

                                    <li class="submtbtn">
                                        <asp:Button ID="btnReSent" runat="server" class="button" Text="Re Sent" OnClick="btnReSent_Click"
                                            align="right" />
                                        <a href="login.aspx">Click to login</a>

                                    </li>
                                    <li>
                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                            ShowSummary="False" />
                                    </li>



                                </ul>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
