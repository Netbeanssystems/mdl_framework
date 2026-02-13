<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="EmployeePortal_Login" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
    <title>Login :: MDL Employee Portal :: Mazagon Dock Shipbuilders Limited</title>
    <%--Added by akash--%>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">

    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <link rel="stylesheet" type="text/css" href="css/Singup.css">
    <link rel="stylesheet" type="text/css" href="css/style.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=DM+Serif+Display&family=Montserrat:wght@200;300;400&family=Open+Sans:wght@300;400&family=Poppins:wght@200&display=swap" rel="stylesheet">
    
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Poppins:wght@100&display=swap');
    </style>
	
	 <style type="text/css">
        body {
            background: #ececec;
        }

        .loginfirld {
            height: 35px;
            border-radius: 5px;
            box-shadow: 0px 0px 8px 3px #00000014;
        }

        .captchabtn {
            height: 20px;
            width: 20px !important;
            margin-top: -27px !important;
        }
        /*.container {
    max-width: 390px;
    margin: 0 auto;
    box-shadow: 0px 0px 3px #c5c5c5;
    border-radius: 5px;
    color: #787878;*/
        /*position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);*/
        /*padding: 30px;
    width: 96%;
    background: #fff;
}*/

        .toplogo {
            border-bottom: 1px solid #eff3f6;
            padding: 10px 0;
        }

        /*.container .title{
      text-align: center;
      color: #35528e;
}*/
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
            border: 1px solid #192c64;
        }

        .container .loginForm {
            display: flex;
            flex-wrap: wrap;
            padding: 20px 20px 0 20px;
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
            max-width: 303px;
            display: block;
            border: 1px solid #192c64;
            padding: 15px;
            border-radius: 5px;
            margin: 0 auto 0px;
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
            background-color: #192c64;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            border-radius: 10px;
            cursor: pointer;
            width: 400px !important;
            border: none !important;
        }

        .btn:active {
            border: none !important;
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
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
            padding: 0 20px 20px;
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
        /*.container::before,
.container::after {
    z-index: -1;
    position: absolute;
    content: "";
    bottom: 15px;
    left: 10px;
    width: 50%;
    top: 80%;
    max-width:300px;
    background: rgba(0, 0, 0, 0.7);
    box-shadow: 0 15px 10px rgba(0, 0, 0, 0.7);
    transform: rotate(-3deg);
  }

  .container::after {
    transform: rotate(3deg);
    right: 10px;
    left: auto;
  }*/

        @media (max-width: 480px) {
            .container.loginwrap {
                padding: 0;
            }
        }
    </style>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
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
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txtPassword.value);
            var Captcha = sha512(document.forms[0].txt_login_verify.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txtPassword.value = '';
            document.forms[0].txtPassword.value = hash;
            document.forms[0].HDPassword.value = hash;

            document.forms[0].txt_login_verify.value = '';
            document.forms[0].txt_login_verify.value = Captcha;
            document.forms[0].HDcaptcha.value = Captcha;

            return true;
        }
    </script>
	 <script type="text/javascript">
     function SubmitsEncry1() {
         sha512auth();
     }
 </script>
    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);

            if (txtUserName == "") {
                alert('Please Enter UserName');
                $("#txtUserName").val("");
                $("#txtPassword").val("");
                $("#txt_login_verify").val("");
                return false;
            }
            else if (txtpassword == "") {
                alert('Please Enter Password');
                $("#txtUserName").val("");
                $("#txtPassword").val("");
                $("#txt_login_verify").val("");
                return false;
            }
            else if (txt_login_verify == "") {
                alert('Please Enter Captcha');
                $("#txtUserName").val("");
                $("#txtPassword").val("");
                $("#txt_login_verify").val("");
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
                $("#HDusername").val(txtUserName);
                sha512auth();
            }
        }
    </script>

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
                    $('#txtUserName').val("********").css('color', 'white');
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
<%--<body onload="noBack();" onpageshow="if (event.persisted) noBack();" onunload="">--%>
<body onload="noBack();" onpageshow="if (event.persisted) noBack();">

    <form id="form1" runat="server">
        <header class="site-header header-rti">
            <div class="header-top">
                <div class="logo">
                    <a href="/">
                        <img src="/Assets/images/logo.svg" alt=""></a>
                </div>
                <h1 class="text-white">MDL - <i>e</i>Connect</h1>
            </div>
        </header>
        <div class="row p-5">
            <div class="container bg-white" style="margin: auto">
                <div class="row">
                     <p> <span  class="danger">*</span> - denotes mandatory fields </p>
                    <div class="col-6" style="padding: 0px 100px 49px 100px; margin-top: 30px">
                        <div class="title">
                            <h5 class="keepmeincenter"></h5>
                            <div class="row">
                                <h2 style="font-weight: 600; margin-top: 20px; margin-left: 20px">Login</h2>
                            </div>
                            <asp:TextBox runat="server" ID="lblbrower" Style="display: none" MaxLength="8"></asp:TextBox>
                            <asp:Label ID="lbl_message" runat="server" Style="color: Red; margin-left: 100px"></asp:Label>
                            <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                        </div>
                        <div id="divlogin" runat="server">
                            <div class="loginForm">
                                <div class="form-group">
                                  <label for="txtUserName">  <span style="font-weight: 600">P.No</span></label>
                                    <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                        <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/prsn.png" />
                                        <asp:TextBox ID="txtUserName" onkeypress="validateKeypressCustom();" runat="server" Width="418px" Height="40px" MaxLength="8" onblur="$(this).val(isNaN(parseFloat($(this).val())) ? '' : parseFloat($(this).val()))" class="form-control loginfirld" placeholder="P.No." TabIndex="1" autocomplete="off" ValidationGroup="login" aria-describedby="RequiredFieldValidator1 RegularExpressionValidator1"></asp:TextBox>
                                        <asp:HiddenField ID="HDusername" runat="server" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Enter your P.No." ValidationGroup="login"
                                            ControlToValidate="txtUserName"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red" ValidationExpression="^[0-9]*$" ValidationGroup="submit" runat="server" ErrorMessage="Please enter a valid P No."></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="form-group">
                                  <label for="txtPassword">  <span style="font-weight: 600">Password</span></label>
                                    <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 15px">
                                        <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/key.png" />
                                        <asp:TextBox ID="txtPassword" runat="server" Width="400px" Height="40px" class="form-control loginfirld" TextMode="Password" onkeypress="validateKeypressCustom();" TabIndex="2" ValidationGroup="login"
                                            autocomplete="off" placeholder="Password" aria-describedby="RequiredFieldValidator2" onpaste="return false;"></asp:TextBox>
                                        <asp:HiddenField ID="HDPassword" runat="server" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Enter Password" ValidationGroup="login"
                                            ControlToValidate="txtPassword"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <p style="margin: 5px !important; font-size: 15px; font-weight: 600">Verification code (Case Sensitive) <span>*</span></p>
                            </div>
                            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                            <asp:UpdatePanel ID="UP1" runat="server">
                                <ContentTemplate>
                                    <div class="row captcha-section" id="captcha">
                                        <p class="d-flex">
                                            <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
       

                                            <asp:ImageButton runat="server" OnClientClick="return SubmitsEncry1();" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-bottom: 21px; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" TabIndex="3" alt="Refresh CAPTCHA image"/>
                                        </p>
                                    </div>
                                    <div class=" row">
                                        <asp:TextBox ID="txt_login_verify" runat="server" autocomplete="off" placeholder="Captcha" ValidationGroup="login" class="inputtext refbtn" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="4" MaxLength="6" Style="margin-top: 10px; display: inline-block; box-shadow: 0px 0px 8px 5px #00000014;" aria-describedby="RequiredFieldValidator136"></asp:TextBox>
                                           <asp:HiddenField ID="HDcaptcha" runat="server"/>
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login" CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please Enter Verification Code</asp:RequiredFieldValidator>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <div class="btn">
                                <div class="forgotPassword" style="float: right;">
                                    <a href="ForgotPassword.aspx" tabindex="6" style="font-size: 15px">Forgot Password?</a>
                                </div>
                                <asp:Button ID="btn_login" runat="server" class="btnn " Text="Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="5" OnClientClick="return SubmitsEncry();" Style="border-radius: 20px; height: 40px" />
                            </div>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login" ShowSummary="False" />
                        </div>
                     <%--   <div id="divOTP" runat="server" visible="false">
                            <div class="loginForm">
                                <label style="padding-bottom: 30px; font-size: 12px; font-style: italic;">Note: OTP is sent to the registered mobile number. OTP is valid for 30 minutes only.</label>
                                <br />
                                <br />
                                <asp:Label ID="lblOTP" runat="server" Text="Enter OTP"></asp:Label>
                                <asp:TextBox ID="txtOTP" runat="server" class="input_field" TextMode="Password" TabIndex="2" ValidationGroup="Submit" autocomplete="off" placeholder="OTP"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please enter OTP" ValidationGroup="Submit" ControlToValidate="txtOTP">*</asp:RequiredFieldValidator>
                                <div>
                                    <asp:LinkButton ID="btn_resend" OnClick="btn_resend_Click" runat="server" Text="Resend OTP" />
                                </div>
                            </div>
                            <div class="btn">

                                <asp:Button ID="btn_submit" runat="server" class="btnn" Text="Validate" OnClick="btn_login_Click" ValidationGroup="Submit" TabIndex="4" />
                            </div>
                        </div>--%>
                    </div>
                    <div class="col-6">
                        <img style="margin-top: 95px; margin-left: 70px; height: 370px" src="../img/loginimage.png" />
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
        </div>
    </form>
    <footer class="site-footer">
        <div class="footer-bottom">
            <div class="">
                <div class="footer-bottom-main">
                    <div class="row">
                        <div class="col-lg-12">
                            <p class="text-center text-white">Copyright © 2025 MDL. All Rights Reserved.</p>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </footer>

    <script src="assets/js/owl.carousel.min.js"></script>
    <script src="assets/js/jquery.easy-ticker.min.js"></script>
    <script src="assets/js/jquery.magnific-popup.min.js"></script>
    <!-- <script src="assets/js/custom.js"></script> -->
   
    <%--  <script type="text/javascript">
         $(document).ready(function () {


             //Get SHA512 Value from Helper Class - Ankit 16.05.2023
             $("#txtPassword").change(function () {
                 var USER1 = $('#txtUserName').val();
                 var pass = $('#txtPassword').val();

                 $.ajax({
                     async: false,
                     type: "POST",
                     url: "Login.aspx/GetHashedFromHelper",
                     data: JSON.stringify({ 'p': pass }),
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (response) {
                         $('#HDPassword').val(response.d);
                         $('#txtPassword').val(response.d);
                         $('#HDusername').val(USER1);
                     }
                 });
             })



             document.getElementById('imgCaptcha').ondragstart = function () { return false; };
             $("input").attr("autocomplete", "off");


         });
     </script>--%>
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
</script>t>
   <script>
document.addEventListener("DOMContentLoaded", function () {
    var pwd = document.getElementById("<%= txtPassword.ClientID %>");

    pwd.addEventListener("paste", function(e) { e.preventDefault(); });
    pwd.addEventListener("copy", function(e) { e.preventDefault(); });
    pwd.addEventListener("cut", function(e) { e.preventDefault(); });
});
    </script>

</html>


