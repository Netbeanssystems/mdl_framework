<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="OnlinePortal_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width">
    <title>Login :: MDL Retired Executive :: Mazagon Dock Shipbuilders Limited</title>

    <%--Added by akash--%>
    <%--<link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />--%>
   <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/media.css" rel="stylesheet" type="text/css" />

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txtPassword.value);
            var Captcha = sha512(document.forms[0].txt_login_verify.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txtPassword.value = '';
            document.forms[0].txtPassword.value = hash;

            document.forms[0].HDPassword.value = '';
            document.forms[0].HDPassword.value = hash;

            document.forms[0].HiddenField1.value = '';
            document.forms[0].HiddenField1.value = Captcha;
            return true;
        }
    </script>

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
                return false;
            }
            else if (txt_login_verify == "") {
                alert('Please enter Catpcha');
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

<body onload="noBack();" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
    <!--#include file="inc/header.asp" -->

    <form id="form1" runat="server">
        <div class="mid-content" style="padding: 21px 10px 10px 10px;">
            <div class="container">
                <h2 style="text-align: center; margin-top: 10px; padding: 10px; color: #192c64"><b>Online Portal For Retired Employes</b></h2>
                <div class="row">
                    <div class="col-md-6 test46 " style="box-shadow: 0px 0px 8px 3px #00000014; border-radius: 6px; height: 500px; padding: 19px 50px 49px 50px;">
                        <div class="col-md-12 text45" style="">
                            <h3><b>Login</b></h3>
                            <div class="holdlogsin">
                                <ul>
                                    <li>
                                        <asp:TextBox runat="server" ID="lblbrower" Style="display: none"></asp:TextBox>
                                        <asp:Label ID="lbl_message" runat="server" Style="color: Red; margin-left: 100px"></asp:Label>
                                        <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                                    </li>

                                    <div class="form-group">
                                        <label for="txtUserName"><b>यूज़र नेम / User Name</b></label>
                                        <div style="display: flex; align-items: center; gap: 5px;">
                                            <img src="./assets/images/prsn.png" alt="" class="image2">
                                            <asp:TextBox ID="txtUserName" runat="server" MaxLength="32" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" class="form-control" 
                                                placeholder="P.No." TabIndex="1" autocomplete="off" ValidationGroup="login" onpaste="return false"></asp:TextBox>

                                            <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[A-Za-z0-9]*$" ValidationGroup="login" runat="server" ErrorMessage=""></asp:RegularExpressionValidator>

                                            <asp:HiddenField ID="HDusername" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Font-Bold="true" ForeColor="Red" ErrorMessage="P.No." ValidationGroup="login"
                                                ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="form-group">
                                        <label for="txtPassword"><b>पासवर्ड / Password</b></label>
                                        <div style="display: flex; align-items: center; gap: 5px;">
                                            <img src="./assets/images/prsn.png" alt="" class="image2">
                                            <asp:TextBox ID="txtPassword" runat="server" class="form-control" onkeypress="validateKeypressCustom();" TextMode="Password" TabIndex="2" ValidationGroup="login"
                                                onpaste="return false" autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                            <asp:HiddenField ID="HDPassword" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Font-Bold="true" ForeColor="Red" ErrorMessage="Please enter password" ValidationGroup="login"
                                                ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <li>
                                        <label for="txt_login_verify" class="formLabel" >
                                            Verification Code (Case Sensitive) </label>
                                    </li>
                                    <li>
                                      
                                                <table role="presentation">
                                                    <tr>
                                                        <td style="height: 50px; width: 102px;">
                                                            <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                                        </td>
														  <td valign="middle">
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
                                                        <td valign="middle">
                                                            <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; width: 35px; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" tabindex="3" alt="Refresh CAPTCHA image"/>
                                                        </td>
                                                    </tr>
                                                </table>
                                     
                                    </li>

                                    <div class="form-group">
                                        <div style="display: flex; align-items: center; gap: 5px;">
                                            <img src="./assets/images/prsn.png" alt="" class="image2">
                                            <asp:TextBox ID="txt_login_verify" MaxLength="6" runat="server" class="form-control" TabIndex="4"
                                                autocomplete="off" placeholder="Verification Code"></asp:TextBox>
                                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                        </div>
                                    </div>
                                    <div class="form-group mt-3">
                                        <span class="star"></span>
                                        <asp:HiddenField ID="hf_1" runat="server" />
                                        <a class="mr-2" style="float: right;" href="ForgotPassword.aspx" tabindex="6">पासवर्ड भूल गए ? / Forgot Password?</a>
                                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                            ShowSummary="False" />
                                    </div>

                                    <asp:Button ID="btn_login" runat="server" Text="लॉगिन / Login" class="btn btn-primary" Style="width: 100%; border-radius: 20px; background-color: #192c64; margin-top: 20px;" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="5" OnClientClick="return SubmitsEncry();" />
                                </ul>
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-1 ">
                        <p style="background: #cacaca; width: 5px; height: 500px;"></p>
                    </div>

                    <div class="col-md-5">
                        <div class="col-md-12">
                            <div class="tab-content" style="box-shadow: 0 0 10px 0 rgb(0 0 0 / 22%); border-radius: 15px; padding: 10px 29px 10px 29px; margin: 0 10px; margin-top: 25px; height: 250px; overflow: hidden;">
                                <div id="menu4" class="tab-pane active">
                                    <div class="tickerN">
                                        <nav style="border-bottom: 0px;">
                                            <a class="nav-item nav-link active text-dark" data-toggle="tab" href="#menu4" style="color: black;">
                                                <h2 style="color: #41517e; text-align: center;" onclick="fnlink3()">News</h2>
                                            </a>
                                        </nav>
                                        <div class="ticker-2">
                                            <marquee direction="up" scrollamount="1" width="100%" height="200" onmouseover="this.stop();" scrollamount="3" onmouseout="this.start();">

                                                <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" Height="200" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                                                    <ItemTemplate>

                                                        <asp:Label ID="lbl_Notice_Id" Style="color: #41517e" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                                                        <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
                                                        <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/OnlinePortal/images/WhatsNew.gif" Class="whatsnew" ondrag="return false" ondrop="return false" />
                                                        <a id="hrefNoticeFile" runat="server" target="_blank">
                                                            <asp:Label ID="lbl_Title" CssClass="news-title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                                                        <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                                                            Visible="false"></asp:Label>
                                                        <hr style="border-top: 1px solid blue;">
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </marquee>
                                        </div>
                                    </div>
                                </div>

                                <div align="center" id="div_nonews" runat="server" visible="false">
                                    <label style="margin-bottom: 20px;">No News Available </label>
                                </div>
                                <a id="hrefViewAllNews" runat="server" href="View_Notice.aspx" class="views-all">View All News</a>
                            </div>
                        </div>

                        <div class="col-md-12" style="height: 250px;">
                            <div class="tab-content1">
                                <div id="menu4" class="tab-pane active">
                                    <div class="tickerN" style="box-shadow: 0 0 10px 0 rgb(0 0 0 / 22%); border-radius: 15px; padding: 10px 29px 10px 29px; margin: 0 10px; margin-top: 25px; height: 250px; overflow: hidden;">
                                        <nav style="border-bottom: 0px;">
                                            <a class="nav-item nav-link active text-dark" data-toggle="tab" href="#menu4" style="color: black;">
                                                <h2 style="color: #41517e; text-align: center;" *onclick="fnlink3()" >HelpDesk</h2>
                                            </a>
                                        </nav>
                                        <div class="ticker-2">
                                            <marquee direction="up" scrollamount="1" onmouseover="this.stop();" onmouseout="this.start();" style="height: 170px;">
                                                <ul>
                                                    <div class="">
                                                        <a class="font-label" href="writereaddata/Manual/Manual-for-Online-Portal-for-Retired-Employees.pdf" target="_blank">Manual for Online Portal for Retired Employees</a>
                                                        <label class="font-label">सहायता हेतु कृपया HR-Superannuation Benefit Cell में संपर्क करें| </label>
                                                        <hr style="border-top: 1px solid blue;">
                                                        <label class="font-label">For Help Please Contact at HR-Superannuation Benefit Cell. </label>
                                                        <hr style="border-top: 1px solid blue;">
                                                        <label class="font-label">दूरभाष सं. / Ph.No.: 022-23764166 / 23764128 / 23764131</label><br />
                                                        <hr style="border-top: 1px solid blue;">
                                                        <label class="font-label">ईमेल / Email ID: hrsbc[at]mazdock[dot]com </label>
                                                        <hr style="border-top: 1px solid blue;">
                                                    </div>
                                            </marquee>
                                        </div>
                                    </div>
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
</body>
<style>
    .font-label {
        font-family: Arial;
        font-size: 16px;
        margin: 0px 8px 20px 8px;
        font-weight: 100;
    }
</style>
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