<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="MDLJobPortal2016_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=0, shrink-to-fit=no">
    <link rel="shortcut icon" href="assets/images/favicon.png">
    <title>Login :: Job Portal :: Mazagon Dock Limited</title>

    <%--Added by --%>
<%--    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">--%>

     <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <script type="text/javascript" src="../js/Validation/Validation.js"></script>

    <link rel="stylesheet" href="../assets/css/custom.css">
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
    <script type="text/javascript">
        window.history.forward();
        function noBack() { window.history.forward(); }
    </script>

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txtPassword.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txtPassword.value = '';
            document.forms[0].txtPassword.value = hash;

            document.forms[0].HDPassword.value = '';
            document.forms[0].HDPassword.value = hash;
            return true;
        }
    </script>

    <script type="text/javascript">

        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
          //  var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);
            document.forms[0].HDcaptcha.value = txt_login_verify;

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
                $('#HDusername').val($('#txtUserName').val());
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

        h3, .h3 {
            font-size: 20px !important;
        }

        .message-box {
            padding: 0px 0px 23px 408px;
        }

        .floatinleft ul:last-child li a {
            border: 1px solid #5a80d1;
            display: inline-block;
            padding: 5px 15px;
            color: #fff !important;
            background: #5a80d1;
            font-weight: 200;
            border-radius: 4px;
            margin-bottom: 8px;
        }

        .inputform {
            height: 40px;
            width: 77%;
            box-shadow: 0px 0px 8px 3px #00000014;
            font-size: 15px;
			border: 1px solid #192c64;
        }

        .btnn {
            font-size: 16px;
            /*background-color: #35528e;*/
            background-color: #192c64;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            border-radius: 20px;
            cursor: pointer;
            width: 385px !important;
            margin-left: 50px;
        }
       /*changed on 14.07.2023- Sujit for aligning the design with theme */
        .floatinleft ul:last-child li a {
            border: 1px solid #192c64;
    	    padding: 5px 15px;
            color: #fff !important;
            background: #192c64;
            font-weight: 200;
            font-size: 13px;
            border-radius: 4px;
            margin-bottom: 8px;
            height: 31px;
            display: block;
            /*border: 1px solid #5a80d1;
            padding: 5px 15px;
            color: #fff !important;
            background: #5a80d1;
            font-weight: 200;
            border-radius: 4px;
            margin-bottom: 8px;
            height: 31px;
            display: block;*/
        }

        .floatinleft ul:last-child li {
            list-style-type: none;
            margin-left: 0;
        }

        .floatinleft ul:last-child {
            /*border-top: 1px solid #ccc;*/
            margin: 15px 10px;
            /*padding-top: 15px;*/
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
<body onload="noBack();fnBrowserDetect()" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <div class="mid-content contracts" style="padding: 30px">
            <div class="container">
			    <!--<div style="margin-top: 14px;padding-left:120px;padding-right:80px;padding-top: 6px;padding-bottom:10px;background-color: #192c64;color:white;border-radius:6px">
					<p><b><u> <a href="https://www.examresponse.in/mdslcbtexam/" target='_blank'style="color:white">Click here </a> </u></b> to check the responses for written test conducted on 23.02.2025 againt ADV. NO. MDL/HR-TA-MP/NE/PER/99/2024  </p>
				</div>-->
                <div class="row">
                    <div class="col-6">
                        <div style="margin-left: 30px !important; box-shadow: 0px 0px 8px 3px #00000014; margin: 10px; height: 490px; border-radius: 10px">
                            <div class="title">
                                <div class="row ">
                                    <div class="col-lg-12">
                                        <h2>Login</h2>
                                    </div>
                                </div>
                                <asp:TextBox runat="server" ID="lblbrower" Style="display: none"></asp:TextBox>
                                <asp:Label ID="lbl_message" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red;"></asp:Label>
                                <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 30%;"></asp:Label>
                                   <asp:HiddenField ID="HDcaptcha" runat="server" />
                            </div>
                            <div id="divlogin" runat="server" style="margin: -25px 10px 13px 50px">
                                <div class="loginForm">
                                    <div class="form-group">

                                      <label for="txtUserName">  <span style="font-size: 20px; font-weight: 600">User Name</span></label>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                            <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/prsn.png" alt="" />

                                            <asp:TextBox ID="txtUserName" aria-describedby="RegularExpressionValidator1" runat="server" MaxLength="32" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" class="inputform form-control input_field" placeholder="यूजर का नाम / Username" TabIndex="1" autocomplete="off"></asp:TextBox>
                                            <asp:HiddenField ID="HDusername" runat="server" />

                                            <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="login" runat="server" ErrorMessage="Please enter a valid credentials"></asp:RegularExpressionValidator>

                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Font-Bold="true" ForeColor="Red" ErrorMessage="Please enter username" ValidationGroup="login"
                                                ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
                                        </div>

                                    </div>
                                    <div class="form-group">
                                       <label for="txtPassword"> <span style="font-weight: 600; font-size: 20px">Password</span></label>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 15px">
                                            <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/key.png" alt="" />
                                            <asp:TextBox ID="txtPassword" runat="server" onkeypress="validateKeypressCustom();" aria-describedby="RequiredFieldValidator2" class="inputform form-control input_field" TextMode="Password" TabIndex="2"
                                                autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                            <asp:HiddenField ID="HDPassword" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Font-Bold="true" ForeColor="Red" ErrorMessage="Please enter password" ValidationGroup="login"
                                                ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <p style="margin: 5px !important; font-size: 15px; font-weight: 600">Verification code (case sensitive) <span>*</span></p>
                                </div>
                            </div>
                            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                            <asp:UpdatePanel ID="UP1" runat="server">
                                <ContentTemplate>
                                    <div class="row captcha-section" id="captcha" style="margin: -40px 0px 0px 26px; height: 50px">
                                        <p class="d-flex">
                                            <asp:Image ID="Image1" runat="server" />
													 <td valign="middle">
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
                                            <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; width: 35px; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                        </p>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <div class="row" style="margin: -5px 31px 37px; width: 36%">
                                <asp:TextBox ID="txt_login_verify" autocomplete="off" runat="server" ValidationGroup="Submit" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" placeholder="Verification Code" Style="margin-top: 10px; display: inline-block; height: 40px; font-size: 15px; box-shadow: 0px 0px 8px 3px #00000014;"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                            <div class="btn" style="margin-top: -50px;">
                                <div class="forgotPassword" style="float: right; margin-right: 63px; margin-bottom: 10px; font-size: 14px !important">
                                    <a href="ForgotPassword.aspx" tabindex="5">Forgot Password?</a>
                                </div>

                                <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4"
                                    OnClientClick="return SubmitsEncry();" />

                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"
                                    ShowSummary="False" />
                            </div>
                        </div>
                    </div>
                    <div class="col-5">
                        <div class="row" style="margin-top: 0px">
                            <div class="floatinleft" style="box-shadow: 0px 0px 8px 3px #00000014; border: none !important; border-radius: 10px">
                                <h3>Important Links</h3>
                                <ul style="display: block">
                                    <li><a target="_blank" href="Registration.aspx">नया खाता बनाएँ / Create New Account</a></li>
                                    <li><a href="Welcome.aspx">वापस नौकरी की सूची में /Back to Job List</a></li>
                                    <li><a href="ReVerifyRegLink.aspx">सत्यापित लिंक फिर से भेजें / ReSend Verify Link</a></li>
                                </ul>
                            </div>
                            <div class="floatinleft" style="box-shadow: 0px 0px 8px 3px #00000014; border: none; margin-top: 20px; border-radius: 20px">
                                <div class="news-wrapper">
                                    <h3>समाचार / News</h3>
                                    <marquee direction="up" scrollamount="2" onmouseover="this.stop();" onmouseout="this.start();">
                                        <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                                                <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
                                                <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal/images/WhatsNew.gif" Class="whatsnew" />
                                                <a id="hrefNoticeFile" runat="server" target="_blank">
                                                    <asp:Label ID="lbl_Title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                                                <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                                                    Visible="false"></asp:Label>
                                            </ItemTemplate>
                                        </asp:DataList>
                                        <div align="center">
                                            <asp:Label ID="lblNoNews" runat="server"
                                                Visible="false"></asp:Label>
                                        </div>
                                    </marquee>
                                    <a id="hrefViewAllExecutiveNews" runat="server" target="_blank" href="view_notices.aspx?msg=e" visible="false" class="views-all">View All News</a>
                                    <a id="hrefViewAllNews" runat="server" target="_blank" href="view_notices.aspx" visible="false" class="views-all">View All News</a>
                                    <a id="hrefViewAllNonExecutiveNews" runat="server" target="_blank" href="view_notices.aspx?msg=n" visible="false" class="views-all">View All News</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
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
        <!--#include file="inc/footer.asp" -->
    </form>

    <script type="text/javascript">


        <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
        $("#ImgbtnRefresh").click(function () {
            resetCaptchaImage();
        });

        function resetCaptchaImage() {
            var d = new Date();
            $("#Image1").attr("src", "../image_generater.ashx?" + d.getTime());
        }

        var browserName = (function (agent) {
            switch (true) {
                case agent.indexOf("edge") > -1: return "MS Edge";
                case agent.indexOf("edg/") > -1: return "Edge";
                case agent.indexOf("opr") > -1 && !!window.opr: return "Opera";
                case agent.indexOf("chrome") > -1 && !!window.chrome: return "Chrome";
                case agent.indexOf("trident") > -1: return "MS IE";
                case agent.indexOf("firefox") > -1: return "Mozilla Firefox";
                case agent.indexOf("safari") > -1: return "Safari";
                default: return "other";
            }
        })(window.navigator.userAgent.toLowerCase());
        document.querySelector("#lblbrower").value = browserName;
    </script>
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
