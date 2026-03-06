<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="OnlinePortal_ForgotPassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width">
    <title>Forgot Password : Online Portal for Retired Employees</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
	<link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
                (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script src="fancyeffect/js/jquery.fancybox.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <%--<script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
     <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script>

    <script>
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
        });
    </script>

        <style type="text/css">
    .otp-overlay {
        display: none;
        position: fixed;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background: rgba(0,0,0,0.6);
        z-index: 99999;
        justify-content: center;
        align-items: center;
    }
    .otp-box {
        background: #fff;
        padding: 25px;
        width: 300px;
        border-radius: 8px;
        text-align: center;
    }
</style>
</head>
<body>
    <form id="form1" runat="server">
        <!--#include file="inc/header.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                <div class="batterlogs">
                    <h2 style="background: #192c64; text-align: center; color: white; padding: 5px;">
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password"></asp:Label></h2>
                    <div class="holdlogsin">
                        <fieldset class="loginForm">
                            <div class="loginmsg">
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="Red"> </asp:Label></div>
                                <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>

                            <div class="loginmsg">
                                <label for="txt_username">P.No.: </label>
                                <i class="fa fa-id-badge" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" MaxLength="8" runat="server" onpaste="return false" class="width200" placeholder="P.No." tabindex="0" aria-describedby="rfv_txt_username"></asp:TextBox>

                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                    ValidationExpression="^[A-Za-z0-9]*$" ValidationGroup="confirm" runat="server" ErrorMessage="Please enter Personnel No."></asp:RegularExpressionValidator>


                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter Personnel No." ValidationGroup="confirm"
                                    ControlToValidate="txt_username"></asp:RequiredFieldValidator>
                            </div>
                            <div class="loginmsg">
                                <label class="formLabel" for="txt_login_verify">
                                    Verification Code </label>
                            </div>
                            <div class="loginmsg">
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                        <table role="presentation">
                                            <tr>
                                                <td style="height: 50px; width: 108px;">
                                                    <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                                </td>
                                                <td valign="middle">
                                                    <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; width: 35px; cursor: pointer; width: 60px; min-width: 30px;" ImageUrl="~/refresh_new.png" tabindex="0" alt="Refresh CAPTCHA image"/>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="loginmsg">
                                <i class="fa fa-key" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" tabindex="0" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" placeholder="Verification Code" aria-describedby="info"></asp:TextBox>
                                 <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <span class="distfrmabove" id="info">(Please type the Verification Code.)</span>
                            </div>
                             <div class="loginmsg submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Confirm" ValidationGroup="confirm"  OnClientClick="return SubmitsEncry();"
                                    OnClick="btn_for_pass_Click" align="right" tabindex="0"/>
                            </div>
                              <div class="loginmsg rtalign">
                                <a href="login.aspx" style="font-size: 18px; font-weight: bold" class="link" tabindex="0">Click to login</a>
                            </div>
                            <div class="loginmsg">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </div>
                        </ul>
                    </div>
                </div>

            </div>
        </div>
                                            <div id="otpPopup" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
          <p>The OTP has been sent to your registered email ID</p>
        <input type="text" id="txtOtp" runat="server" class="form-control"  maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')"  />

        <asp:Button ID="btnVerifyOtp" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp_Click" />

        <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
        <!--#include file="inc/footer.asp" -->
    </form>
    <style type="text/css">
        #header {
            border-bottom: 5px solid #35528e;
        }

        .news-title {
            font-size: 16px;
        }

        #header-inner img {
            max-width: 447px;
            float: left;
        }

        h2.title-M {
            font-size: 30px;
            font-weight: 530;
        }

        label.title-L {
            font-size: 23px;
        }

        .container_16 {
            width: 92%;
            margin-left: -2%;
            margin-right: 4%;
        }
    </style>
</body>

</html>

<script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script> <%--Added by akash--%>
    <script language="JavaScript" type="text/javascript" > <%--Added by akash--%>
        function sha512auth() {
            debugger
            var seed = '<%= Session["rand"] %>';

            var pswd = sha512(document.forms[0].txt_login_verify.value);

            var hash = sha512(pswd);

            document.forms[0].txt_login_verify.value = '';
            document.forms[0].txt_login_verify.value = pswd;
            document.forms[0].HDcaptcha.value = pswd;


            return true;

        }
    </script>

<script type="text/javascript">
    function SubmitsEncry() {
        var chaptcha = '<%= Session["captchahash"] %>';
        var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
        var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);

        if (txtUserName == "") {
            alert('Please enter UserName');
            return false;
        }

        else if (txt_login_verify != chaptcha) {
            alert("invalid chaptcha !");
            $("#txtUserName").val("");
            $("#txt_login_verify").val("");
            $("#txtPassword").val("");
            location.reload();
            return false;
        }
        sha512auth();
    }

    $(function () {
        var getErrorMsgs = $('#lbl_message').html();
        var getErrorMsgs1 = $('#lbl_attempt').html();
        if (getErrorMsgs == '' || getErrorMsgs1 == '') {
            $('.errors').hide();
        }
        $('#dlNewsAdmin > span:odd').addClass('odd');
    });
</script>
