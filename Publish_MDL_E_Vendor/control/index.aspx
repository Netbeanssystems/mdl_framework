<%@ Page Language="C#" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="control_index"
    ValidateRequest="false" Title="Welcome To Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Welcome To Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
<script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>
    <!-- according menu -->
    <script type="text/javascript" src="../js/according.js"></script>
    <script type="text/javascript" src="../js/datepicker.js"></script>
    <!-- according menu -->
    <script type="text/javascript">
        var GB_ROOT_DIR = "./greybox/";
    </script>
    <script type="text/javascript" src="greybox/AJS.js"></script>
    <script type="text/javascript" src="greybox/AJS_fx.js"></script>
    <script type="text/javascript" src="greybox/gb_scripts.js"></script>
    <link href="greybox/gb_styles.css" rel="stylesheet" type="text/css" media="all" />
    <%--Added by rohit--%>
<%--    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous" />--%>
     <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />

    <link rel="stylesheet" href="../../assets/css/custom.css" />
    <%--   End--%>

    <script type="text/javascript">
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript" src="../../js/aes.js"></script>

    <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script>
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_password.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txt_password.value = '';
            document.forms[0].txt_password.value = hash;

            document.forms[0].HDPassword.value = '';
            document.forms[0].HDPassword.value = hash;
            return true;
        }
    </script>

    <script type="text/javascript">

        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txt_password.ClientID %>").value.trim();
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
                $("#txt_username").val("");
                $("#txt_login_verify").val("");
                $("#txt_password").val("");
                location.reload();
                return false;
            }
            else {
                var USER1 = $('#txt_username').val();
                $('#HDusername').val(USER1);
                sha512auth();
            }
        }
    </script>
    <style>
        .message-box {
            padding: 0px 0px 23px 408px;
        }

        #header {
            border-bottom: 5px solid #35528e;
        }

        .inputform {
            height: 40px;
            width: 142% !important;
            box-shadow: 0px 0px 8px 3px #00000014;
            color: #000000 !important;
            font-size: 15px;
        }

        .logimg {
            border-radius: 5px;
            height: 40px !important;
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
            border: 1px solid #ddd;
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
    <form id="form1" runat="server">

        <!--#include file="../inc/header.asp" -->
        <div class="row p-5" style="background: #ececec">
            <div class="container bg-white" style="margin: auto; max-width: 1200px">
                <div class="row">
                    <div class="col-6">
                        <div style="margin: 77px 0px 30px 100px">
                            <h5 class="keepmeincenter"></h5>
                            <div class="row">
                                <h4 style="font-weight: 600; margin-top: 20px;">Login</h4>
                            </div>
                            <div class="valid_box" runat="server" id="success_log" visible="false">
                            </div>
                            <div class="error_box" runat="server" id="error_log" visible="false">
                            </div>
                            <asp:TextBox runat="server" ID="lblbrower" Style="display: none"></asp:TextBox>
                            <asp:Label ID="lbl_success_log" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red;"></asp:Label>
                            <asp:Label ID="lbl_error_log" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red;"></asp:Label>
                            <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>

                            <div id="divlogin" runat="server">
                                <div class="loginForm">
                                    <div class="">
                                        <span style="font-weight: 600; font-size: 15px;">User Name</span>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                            <img class="logimg" src="../../img/prsn.png" al="" />
                                            <asp:TextBox ID="txt_username" runat="server" autocomplete="off" onpaste="return false" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" MaxLength="32" class="input_field inputform form-control" Style="width: 70% !important;" TabIndex="1"></asp:TextBox>

                                            <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="Login" runat="server" ErrorMessage="Please enter a valid credentials"></asp:RegularExpressionValidator>

                                            <asp:HiddenField ID="HDusername" runat="server" />
                                            <cc1:FilteredTextBoxExtender ID="Filteredtxt_search_by" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<,>" TargetControlID="txt_username" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator ID="Req_txt_username" Font-Bold="true" ForeColor="Red" runat="server" ValidationGroup="Login"
                                                ControlToValidate="txt_username" ErrorMessage="Enter user name">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                        <span style="font-weight: 600; font-size: 15px;">Password</span>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 15px">
                                            <img class="logimg" src="../../img/key.png" alt="" />
                                            <asp:TextBox ID="txt_password" onkeypress="validateKeypressCustom();" runat="server" class="input_field inputform form-control" onpaste="return false"
                                                TextMode="Password" TabIndex="2" Style="width: 70% !important;"></asp:TextBox>
                                            <asp:HiddenField ID="HDPassword" runat="server" />
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                InvalidChars="<,>" TargetControlID="txt_password" FilterMode="InvalidChars">
                                            </cc1:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator ID="Req_txt_password" Font-Bold="true" ForeColor="Red" runat="server" ValidationGroup="Login"
                                                ControlToValidate="txt_password" ErrorMessage="Enter password">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <p style="margin: 5px !important; font-size: 15px; font-weight: 600">Verification code (case sensitive) <span>*</span></p>
                                </div>
                                <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                             <%--   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>--%>
                                        <div class="row captcha-section" id="captcha">
                                            <p>
                                               <%-- <asp:Image ID="Image1" runat="server" ImageUrl="../../image_generater.ashx" />
                                                <img id="ImgbtnRefresh" class="captchabtn" style="margin-left: 88%; cursor: pointer;" src="../../refresh_new.png" />--%>
                                                 <asp:Image ID="Image1" runat="server" />
                                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                            </p>
                                        </div>
                                        <div class=" row">
                                            <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" autocomplete="off" class="inputtext fillcaptch" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                                MaxLength="6" placeholder="Verification Code" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                                CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                        </div>
                                   <%-- </ContentTemplate>
                                </asp:UpdatePanel>--%>
                                <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float: right; margin-right: 80px">
                                        <%--<a class="link" href="forgot_password.aspx" tabindex="5" onclick="return GB_showCenter('', this.href,300,550)">Forgot Password?</a>--%>
                                        <a class="link" href="forgot_password.aspx" tabindex="5">Forgot Password?</a>
                                    </div>
                                    <asp:Button ID="btn_login" runat="server" class="btnn width88" ValidationGroup="Login"
                                        OnClientClick="return SubmitsEncry();" Text="Login" OnClick="btn_login_Click" TabIndex="4" />
                                    <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
                                </div>
                                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ValidationGroup="login" ShowSummary="False" />
                            </div>
                        </div>
                    </div>
                    <div class="col-6">
                        <img style="margin-top: 95px; margin-left: 70px; height: 370px" src="../../img/form.Png" alt="" />
                    </div>
                </div>
            </div>
        </div>
                <div id="otpPopup"   class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
        <p>The OTP has been sent to your registered email ID</p>

        <input type="text" id="txtOtp" runat="server"   class="form-control"  maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')" />

        <asp:Button ID="btnVerifyOtp" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp_Click" />

        <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
        <!--#include file="inc/footer.asp" -->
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
        $("#Image1").attr("src", "../../image_generater.ashx?" + d.getTime());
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
