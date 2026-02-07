<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="EmployeePortal_ForgotPassword" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Forgot Password : MDL eConnect</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
    <link rel="stylesheet" href="../assets/css/custom.css">
    <link rel="stylesheet" type="text/css" href="css/Singup.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <style>
        @import url('https://fonts.googleapis.com/css2?family=Poppins:wght@100&display=swap');
    </style>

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
        $(document).ready(function () {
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
<body onload="noBack();" onpageshow="if (event.persisted) noBack();" onunload="">
    <form id="form1" runat="server">
        <header class="site-header header-rti">
            <div class="header-top">
                <div class="logo">
                    <a href="http://mazagondock.in/">
                        <img src="../assets/images/logo.png" alt="Mazagon Dock Shipbuilders Ltd. logo"></a>
                </div>
                <h1 class="text-white">MDL - <i>e</i>Connect</h1>
            </div>
        </header>
        <div class="row" style="padding: 30px">
            <div class="container bg-white " style="margin: 30px 85px; margin: auto;">
                <div class="row">
                    <div class="col-6" style="padding: 0px 100px 49px 100px; margin-top: 30px">
                        <div class="title">
                            <h5 class="keepmeincenter"></h5>
                            <div class="row">
                                <h2 style="font-weight: 400; margin-top: 20px; margin-left: -87px">Forgot Password</h2>
                            </div>

                            <div>
                                <asp:Label ID="lbl_message" runat="server" Style="color: Red;" Visible="false"></asp:Label>
                                <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                            </div>
                        </div>
                        <div class="loginForm">
                            <span style="font-weight: 600; margin-top: 20px">P.No</span>
                            <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/prsn.png" />

                                <asp:TextBox ID="txt_username" runat="server" MaxLength="8" onblur="$(this).val(isNaN(parseFloat($(this).val())) ? '' : parseFloat($(this).val()))" class="width200 form-control" placeholder="P.No." aria-describedby="rfv_txt_username RegularExpressionValidator1" style="border: 1px solid #192c64;"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please Enter P No." ValidationGroup="confirm"
                                    ControlToValidate="txt_username" aria-live="polite"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red" ValidationExpression="^[0-9]*$" ValidationGroup="confirm" runat="server" ErrorMessage="Please enter a valid P No." aria-live="polite"></asp:RegularExpressionValidator>
                            </div>
                               <span style="font-weight: 600; margin-top: 20px">Verification Code (Case Sensitive)</span>

                            <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <ContentTemplate>
                                    <div class="captcha-section">
                                        <p>
                                            <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                            <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-bottom: -7px; height: 62px; cursor: pointer;" ImageUrl="~/refresh_new.png" alt="Refresh CAPTCHA image"/>
                                        </p>
                                        <asp:TextBox ID="txt_code" runat="server" MaxLength="6" class="inputtext refbtn" placeholder="Verification code" Style="margin: 0px 0px; height: 44px;" aria-describedby="RequiredFieldValidator2"></asp:TextBox>
                                         <asp:HiddenField ID="HDcaptcha" runat="server" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter Verification code" ControlToValidate="txt_code" ValidationGroup="confirm" aria-live="polite"></asp:RequiredFieldValidator><br />
                                    </div>

                                    <div class="btn">
                                       
                                        <asp:Button ID="btn_for_pass" runat="server" class="button btnn" Style="background-color: #192c64;" OnClientClick="SubmitsEncry()" Text="Confirm" ValidationGroup="confirm"
                                            OnClick="btn_for_pass_Click" align="right" />
										 <div class="" style="float: right;">
                                            <a href="login.aspx" style="font-size: 18px; font-weight: bold">Click to login</a>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btn_for_pass" />
                                </Triggers>
                            </asp:UpdatePanel>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"
                                ShowSummary="False" />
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
                    <div class="col-6">
                        <img style="margin-top: 75px; margin-left: 70px; height: 370px" src="../img/form.Png" />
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
    <style type="text/css">
        body {
            background: #eff3f6;
        }

        /* div#UpdatePanel1 .captcha-section p img {
            width: 100px;
        }*/
        div#UpdatePanel1 .captcha-section {
            padding-bottom: 0;
        }

        div#UpdatePanel1 .btn {
            margin: 0 auto;
            display: inline-block;
            width: 100%;
        }

        .captchabtn {
            height: 20px;
            width: 20px !important;
            margin-top: -27px !important;
        }


        div#UpdatePanel1 span.distfrmabove {
            display: block;
            text-align: center;
        }

        div#UpdatePanel1 .btn input {
            margin: 0 auto;
            display: block;
            background: #7a818d;
            border: 0;
            color: #FFF;
            font-size: 16px;
            width: 200px;
            padding: 10px;
            margin-bottom: 20px;
            margin-top: 20px;
        }

        .width200 {
            width: 400px !important;
        }

        div#UpdatePanel1 .btn input:hover {
            background: #1daad8;
        }
        /*   .container {
            max-width: 390px;
            margin: 0 auto;
            box-shadow: 0px 0px 3px #c5c5c5;
            border-radius: 5px;
            color: #787878;
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            padding: 30px;
            width: 96%;
            background: #fff;*/
        }

        .toplogo {
            border-bottom: 1px solid #eff3f6;
            padding: 10px 0;
        }

        .container .title {
            text-align: center;
            color: #35528e;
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


        /*   .loginForm input {
            width: 100%;
            max-width: 303px;
            display: block;
            border: 1px solid #ddd;
            padding: 15px;
            border-radius: 5px;
            margin: 0 auto 25px;*/
        }

        .container .loginForm p {
            padding: 0;
            margin: 0;
        }

        .loginForm input::placeholder {
            color: #aaa9a9;
        }

        /* .captcha-section p img#imgCaptcha {
            width: 100%;
        }*/

        .container .btn .btnn {
            font-size: 16px;
            background-color: #35528e;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            border-radius: 5px;
            cursor: pointer;
            width: 400px !important;
            border-radius: 20px;
            height: 40px;
        }


        .container .forgotPassword {
            color: #35528e;
            text-align: center;
            margin-top: 25px;
            padding-bottom: 22px;
        }

        .forgotPassword a {
            text-decoration: none;
            font-size: 12px;
            color: #35528f;
        }

        .captcha-section {
            display: flex;
            flex-wrap: wrap;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
            padding: 0 20px 20px;
        }

            .captcha-section p {
                /* max-width: 100px;
                border: 1px solid #ddd;
                padding: 15px;*/
                width: 100%;
                border-radius: 5px;
                margin-left: -32px
            }

            .captcha-section input {
                <!--max-width: 115px;
                /*   border: 1px solid #ddd;*/
                padding: 17px; -->
                border-radius: 5px;
				
            }
			<!--div#UP1 p .captchabtn {
               margin-left: 0px !important;
               margin-top: 0px !important;
               width: auto !important;
               height: 35px !important;
			}-->
    </style>

</body>
</html>

  <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script> <%--Added by akash--%>
    <script language="JavaScript" type="text/javascript" > <%--Added by akash--%>
        function sha512auth() {
            debugger
            var seed = '<%= Session["rand"] %>';

            var pswd = sha512(document.forms[0].txt_code.value);

            var hash = sha512(pswd);

            document.forms[0].txt_code.value = '';
            document.forms[0].txt_code.value = pswd;
            document.forms[0].HDcaptcha.value = pswd;


            return true;

        }
    </script>

<script type="text/javascript">
    function SubmitsEncry() {
        var chaptcha = '<%= Session["captchahash"] %>';
        var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
        var txt_login_verify = sha512(document.forms[0].txt_code.value);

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
</script>