<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="OnlinePortal_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: Bill Tracking System:: Mazagon Dock Shipbuilders Limited</title>
    <%--Added by akash--%>
    <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js"></script>

    <%--Added by akash--%>
    <script language="JavaScript" type="text/javascript"> <%--Added by akash--%>
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txtPassword.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txtPassword.value = '';
            document.forms[0].txtPassword.value = hash;
            document.forms[0].HDPassword.value = hash;
            return true;
        }
    </script>

    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
        var message = "";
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
    <script type="text/javascript">
        window.history.forward();
        function noBack() { window.history.forward(); }
    </script>
    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txt_login_verify == "") {
                alert('Please enter Catpcha');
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
            else {
                var USER1 = $('#txtUserName').val();    <%--Added by akash--%>
                $('#HDusername').val(USER1);
                sha512auth();
            }
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
    <script type="text/javascript">
        function Wire_data() {
            alert("");
            var a = document.getElementById("txtUserName").text;
            if (a != "") {
                alert(a);
                document.getElementById("txtUserName").value = Secure_text(a);
            }
            var ab = document.getElementById("txtPassword").value;
            if (ab != "") {
                document.getElementById("txtPassword").value = Secure_text(a);
            }
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_login").click(function (e) {
                var En = $('#txtUserName').val();
                if (En != '') {
                   // $('#txtUserName').val("********").css('color', 'white');
                    $('#hf_1').val(Write_data(En));
                }
                var En_1 = $('#txtPassword').val();
                if (En_1 != '') {
                    $('#txtPassword').val(Write_data(En_1));

                }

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
        });

        $(function () {
            var getErrorMsgs = $('#lbl_message').html();
            var getErrorMsgs1 = $('#lbl_attempt').html();
            if (getErrorMsgs == '' || getErrorMsgs1 == '') {
                $('.errors').hide();
            }
            $('#dlNewsAdmin > span:odd').addClass('odd');
        });

    </script>
    <style type="text/css">
        #header {
            border-bottom: 5px solid #35528e;
        }

        .inputform {
            height: 40px;
            width: 77% !important;
            box-shadow: 0px 0px 8px 3px #00000014;
        }

        .logimg {
            border-radius: 5px;
            height: 40px;
            box-shadow: 0px 0px 8px 3px #00000014;
        }

        .loginfirld {
            height: 35px;
            border-radius: 5px;
            box-shadow: 0px 0px 8px 3px #00000014;
        }


        .toplogo {
            border-bottom: 1px solid #eff3f6;
            padding: 10px 0;
        }

        #captcha input {
            background: src("../img/refress.png");
            // background: url() no-repeat scroll 0 0 transparent;
            margin: -40px 120px 10px;
            padding: 0;
            border: medium none;
            cursor: pointer;
            width: 15px;
        }

        .refbtn {
            height: 35px;
            width: 125px;
            margin-left: 35px;
            margin-top: -30px !important;
            box-shadow: 0px 0px 8px 3px #00000014;
            border: none
        }


        .container .toplogo .logo {
            margin: 0 auto;
            display: block;
        }

        .container.loginwrap {
            /*height: 86vh;*/
            /*overflow-y: scroll;*/
        }

        .loginForm input {
            width: 100%;
            display: block;
            border: 1px solid #192c64;
            padding: 15px;
            border-radius: 5px;
        }

        .container .loginForm p {
            padding: 0;
            margin: 0;
        }

        .loginForm input::placeholder {
            color: #aaa9a9;
        }

        .captcha-section p img#imgCaptcha {
            width: 100%;
        }

        .container .btn .btnn {
            font-size: 16px;
            background-color: #35528e;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            cursor: pointer;
            width: 400px !important;
            margin-left: -8px;
            border-radius: 20px;
        }

        .container .forgotPassword {
            color: #35528e;
            text-align: center;
            margin-top: 0px;
            padding-bottom: 22px;
        }

        .forgotPassword a {
            text-decoration: underline;
            font-size: 12px;
            color: #35528f;
        }

        .captcha-section {
            display: flex;
            align-items: center;
            margin-bottom: 10px;
            padding: 0 10px 20px;
        }

            .captcha-section p {
                max-width: 128px;
                width: 100%;
                border-radius: 5px;
            }

            .captcha-section input {
                max-width: 120px;
                padding: 17px;
                border-radius: 5px;
            }

        .captchabtn {
            height: 20px;
            width: 20px !important;
            margin-top: -27px !important;
        }

        .fillcaptch {
            margin-top: -20px;
            display: inline-block;
            width: 126px;
            margin-left: 16px;
            height: 39px;
            border: 1px solid #192c64;
            box-shadow: 0px 0px 8px 5px #00000014;
        }

        .btnsubmit {
            border: none;
            box-shadow: none !important;
        }


        @media (max-width: 480px) {
            .container.loginwrap {
                padding: 0;
            }
        }
    </style>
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
<body onload="noBack();" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <div class="row p-5">
            <div class="container bg-white" style="margin: auto; max-width: 1200px">
                <div class="row">
                    <div class="col-6">
                        <div style="margin: 77px 0px 30px 100px">
                            <h5 class="keepmeincenter"></h5>
                            <div class="row">
                                <h2 >Login</h2>
								<p> <span  style="color: red;">*</span> - denotes mandatory fields </p>
                            </div>
                            <asp:TextBox runat="server" ID="lblbrower" Style="display: none"></asp:TextBox>
                            <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                            <div id="divlogin" runat="server">
                                <div class="loginForm">
                                    <div class="">
                                        <span style="font-weight: 600">Vendor Code <span class="redap">*</span></span>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                            <img class="logimg" src="../img/prsn.png" al="" />
                                            <asp:TextBox ID="txtUserName" runat="server" MaxLength="8" autocomplete="off" onblur="$(this).val(isNaN(parseFloat($(this).val())) ? '' : parseFloat($(this).val()))"
                                                onpaste="return fasle" class=" input_field inputform form-control" aria-describedby="RegularExpressionValidator1" placeholder="Vendor Code" TabIndex="1"></asp:TextBox>
                                            <asp:HiddenField ID="HDusername" runat="server" />
                                            <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[0-9]*$" ValidationGroup="login" runat="server" ErrorMessage="Please a valid Vendor Code."></asp:RegularExpressionValidator>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ValidationGroup="login"
                                                ControlToValidate="txtUserName"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <span style="font-weight: 600">Password <span class="redap">*</span></span>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 15px">
                                            <img class="logimg" src="../img/key.png" alt="" />
                                            <asp:TextBox ID="txtPassword" onkeypress="validateKeypressCustom();" aria-describedby="RequiredFieldValidator2" runat="server" 
                                                onpaste="return fasle" class="input_field inputform form-control " TextMode="Password" TabIndex="2"
                                              MaxLength="256"   autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                            <asp:HiddenField ID="HDPassword" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password." ValidationGroup="login"
                                                ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <p style="margin: 5px !important; font-size: 15px; font-weight: 600">Verification code (Case Sensitive) <span class="redap">*</span></p>
                                </div>
                                <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <div class="row captcha-section" id="captcha">
                                            <p class="d-flex">
                                                <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
												 <td valign="middle">
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
                                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin: 0%!Important; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" TabIndex="3" alt="Refresh CAPTCHA image"/>
                                            </p>
                                        </div>
                                        <div class=" row">
                                            <asp:TextBox ID="txt_login_verify" runat="server" aria-describedby="RequiredFieldValidator5" autocomplete="off" ValidationGroup="Submit" class="inputtext fillcaptch" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="4"
                                                MaxLength="6" placeholder="Verification Code"></asp:TextBox>
                                        </div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login" CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please Enter Verification Code</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float: right; margin-right: 50px">
                                        <a href="ForgotPassword.aspx" tabindex="5" style="font-size: 15px">Forgot Password?</a>
                                    </div>
                                    <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4"
                                        OnClientClick="return SubmitsEncry();" />
                                </div>
                                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ValidationGroup="login" ShowSummary="False" />
                            </div>
                        </div>
                                    <div id="otpPopup" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
              <p>The OTP has been sent to your registered email ID</p>
        <input type="text" id="txtOtp" runat="server" class="form-control" maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')" />

        <asp:Button ID="btnVerifyOtp" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp_Click" />

        <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
                    </div>
                    <div class="col-6">
                        <img style="margin-top: 95px; margin-left: 70px; height: 370px" src="../img/form.Png" alt="" />
                    </div>
                </div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
<script type="text/javascript">
    function speakCaptcha() {
        const captcha = document.getElementById("captchaText")?.dataset?.captcha;
        if (!captcha) {
            alert("Captcha not loaded.");
            return;
        }

        // Split characters with spaces (e.g., "A 5 G 2 K")
        const spacedCaptcha = captcha.split('').join(' ');

        const msg = new SpeechSynthesisUtterance(spacedCaptcha);
        msg.lang = "en-US";
        msg.rate = 0.3; // Slow down for clarity
        window.speechSynthesis.cancel();
        window.speechSynthesis.speak(msg);
    }
</script>
</html>