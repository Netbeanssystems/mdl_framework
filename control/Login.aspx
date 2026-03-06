<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" ViewStateEncryptionMode="Always" Inherits="control_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title> Welcome to Mazagon Dock Shipbuilders Limited</title>

    <%--Added by akash--%>
      <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" /> 
     <link rel="stylesheet" href="../../assets/css/custom.css"> 
    <%--   End--%>

    <script type="text/javascript" src="js/jquery.min.js"></script>
   
    <link href="css/reset.css" rel="stylesheet" />
    <link href="css/fluid_grid-16.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
    <link href="css/media.css" rel="stylesheet" />
    <script type="text/javascript" src="../js/aes.js"></script>

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
     <script type="text/javascript" src="../js/Validation/Validation.js"></script>
      <!-- <script type="text/javascript" src="../js/Validation/jquery-migrate-1.3.0.js"></script> -->
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txtPassword.value);
            var Captcha = sha512(document.forms[0].txt_login_verify.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txtPassword.value = '';
            document.forms[0].txtPassword.value = hash;

            document.forms[0].txt_login_verify.value = '';
            document.forms[0].txt_login_verify.value = Captcha;
            document.forms[0].HDcaptcha.value = Captcha;
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("invalid chaptcha !");
                $("#txtUserName").val("");
                $("#txt_login_verify").val("");
                $("#txtPassword").val("");
                location.reload();
                //resetCaptchaImage();
                return false;
            }
            else {
                var USER1 = $('#txtUserName').val();
                $('#HDusername').val(USER1);
                sha512auth();
            }
        }
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('form[autocomplete="off"] input, input[autocomplete="off"]').each(function () {
                var input = this;
                var name = $(input).attr('name');
                var id = $(input).attr('id');

                $(input).removeAttr('name');
                $(input).removeAttr('id');

                setTimeout(function () {
                    $(input).attr('name', name);
                    $(input).attr('id', id);
                }, 1);
            });
        });;
    </script>

    <style type="text/css">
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
            border: 1px solid #ddd;
            padding: 15px;
            border-radius: 5px;
            padding: 0px !important;
            height: 40px;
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
            text-decoration: none;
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
            border: none;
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
<body>
    <form id="form1" runat="server" autocomplete="off">
        <header class="site-header header-rti">
            <div class="header-top">
                <div class="logo">
                    <a href="/">
                        <img src="/Assets/images/logo.svg" alt=""></a>
                </div>
                <h2 class="text-white"></h2>
            </div>
        </header>

        <div class="row p-5 ">
            <div class="container bg-white" style="margin: auto; max-width: 1160px">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>

                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:TextBox runat="server" ID="lblbrower" Style="display: none"></asp:TextBox>
                    <asp:Label ID="lbl_error" runat="server" style="color: red;"></asp:Label>
                       <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                </div>

                <div class="row">
                    <div class="col-6">
                        <div style="margin: 77px 0px 30px 100px">
                            <h5 class="keepmeincenter"></h5>
                            <div class="row">
                                <h4 style="font-weight: 600; margin-top: 20px;">Login</h4>
                            </div>
                            <%--<asp:Label ID="lblUserName" runat="server" Text="User Name"></asp:Label> --%>

                            <div id="divlogin" runat="server">
                                <div class="loginForm">
                                    <div class="">
                                        <span style="font-weight: 600">User Name</span>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                            <img class="logimg" src="../img/prsn.png" al="" />
                                            <asp:TextBox ID="txtUserName" runat="server" class="input_field inputform form-control" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }"
                                                onpaste="return fasle" MaxLength="32" AutoCompleteType="Disabled" autocomplete="off" TabIndex="1"></asp:TextBox>
                                            <asp:HiddenField ID="HDusername" runat="server" />
                                            <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="submit" runat="server" ErrorMessage="Please enter a valid username"></asp:RegularExpressionValidator>

                                            <asp:RequiredFieldValidator ID="rfd1" ControlToValidate="txtUserName" runat="server"
                                                ErrorMessage="Please Enter User Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="submit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <span style="font-weight: 600">Password</span>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 15px">
                                            <img class="logimg" src="../img/key.png" alt="" />
                                            <asp:TextBox ID="txtPassword" onkeypress="validateKeypressCustom();" runat="server" class="input_field inputform form-control" AutoCompleteType="Disabled"
                                                onpaste="return fasle" TextMode="Password" autocomplete="off" TabIndex="2"></asp:TextBox>
                                            <asp:HiddenField ID="HDPassword" runat="server" />
                                            <asp:RequiredFieldValidator ID="rfd2" ControlToValidate="txtPassword" runat="server"
                                                ErrorMessage="Please Enter Password" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="submit"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <p style="margin: 5px !important; font-size: 15px; font-weight: 600">Verification code <span>*</span></p>
                                </div>
                                <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                              <%--  <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>--%>
                                        <div class="row captcha-section" id="captcha">
                                            <p>
                                                <%--<asp:Image ID="Image1" runat="server" ImageUrl="../image_generater.ashx" />

                                                <img id="ImgbtnRefresh" class="captchabtn" style="margin-left: 88%; cursor: pointer;" src="../refresh_new.png" />--%>
                                                 <asp:Image ID="Image1" runat="server" />
                                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 116%; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                            </p>
                                        </div>
                                        <div class=" row">
                                            <asp:TextBox ID="txt_login_verify" runat="server" placeholder="Verification Code" ValidationGroup="Submit" class="inputtext fillcaptch" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="3"
                                                MaxLength="6" autocomplete="off" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                            <asp:HiddenField ID="HDcaptcha" runat="server" />
                                        </div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                            CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                    <%--</ContentTemplate>
                                </asp:UpdatePanel>--%>
                                <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float: right; margin-right: 50px">
                                        <a href="Forgot_Password.aspx" tabindex="5" style="font-size: 15px">Forgot Password?</a>
                                    </div>
                                    <asp:Button ID="btnSubmit" runat="server" class="btnn" Text="Submit" OnClientClick="return SubmitsEncry();" OnClick="btnSubmit_Click" TabIndex="4"
                                        ValidationGroup="submit" />
                                </div>
                                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ValidationGroup="login" ShowSummary="False" />
                            </div>
                        </div>
                                                    <div id="otpPopup" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
                <p>The OTP has been sent to your registered email ID</p>
        <input type="text" id="txtOtp" runat="server" class="form-control" maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')"/>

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

        <%--Added by akash--%>
        <footer class="site-footer">

            <div class="footer-bottom">
                <div class="container">
                    <div class="footer-bottom-main">
                        <div class="row">
                            <div class="col-lg-12">
                                <p class="text-center">Copyright © 2025 MDL. All Rights Reserved.</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
       <%-- <script type="text/javascript" src="https://code.jquery.com/jquery-3.6.1.min.js"></script>--%>
        <script type="text/javascript" src="../../assets/js/owl.carousel.min.js"></script>
        <script type="text/javascript" src="../../assets/js/jquery.easy-ticker.min.js"></script>
        <script type="text/javascript" src="../../assets/js/jquery.magnific-popup.min.js"></script>
        <script type="text/javascript" src="../../assets/js/custom.js"></script>
    </form>
</body>
</html>

<script type="text/javascript">

    <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
    $("#ImgbtnRefresh").click(function () {
        resetCaptchaImage();
    });

    function resetCaptchaImage() {
        var d = new Date();
        $("#Image1").attr("src", "../image_generater.ashx?" + d.getTime());
    }
</script>
