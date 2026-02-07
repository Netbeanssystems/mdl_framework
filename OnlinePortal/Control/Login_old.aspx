<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="OnlinePortal_Control_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login: Online Portal- Retired Executives:: Mazagon Dock Shipbuilders Limited</title>
         <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
<link rel="stylesheet" href="../../assets/css/custom.css">
    <%--   End--%>

    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../../js/aes.js"></script>
    <script type="text/javascript">
        function SubmitsEncry() {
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
            else {
                $.ajax({
                    async: false,
                    type: "POST",
                    url: "Login.aspx/GetKey_data",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var key = CryptoJS.enc.Utf8.parse(response.d);
                        var iv = CryptoJS.enc.Utf8.parse(response.d);


                        var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserName), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HDusername.ClientID %>").value = encryptedlogin;
                document.getElementById("<%=txt_username.ClientID %>").value = encryptedlogin;

                        var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtpassword), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HDPassword.ClientID %>").value = encryptedpassword;
                document.getElementById("<%=txt_password.ClientID %>").value = encryptedpassword;
                    }
                });
            }
}
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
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
    <script type="text/javascript">
        window.history.forward();
        function noBack() { window.history.forward(); }
    </script>
    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="../js/functions.js"></script>
    <script src="../js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_login").click(function (e) {
                var En = $('#txt_username').val();
                if (En != '') {
                    $('#txt_username').val("********").css('color', 'white');
                    $('#hf_1').val(Write_data(En));
                }
                var En_1 = $('#txt_password').val();
                if (En_1 != '') {
                    $('#txt_password').val(Write_data(En_1));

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
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            var getErrorMsgs = $('#lbl_message').html();
            var getErrorMsgs1 = $('#lbl_attempt').html();
            if (getErrorMsgs == '' || getErrorMsgs1 == '') {
                $('.errors').hide();
            }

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
    <form id="form1" runat="server">
        <!--#include file="../inc/login.asp" -->
         <div class="mid-content contracts">
			<div class="container">
        <div id="main-content">
            <h3 class="keepmeincenter">Mazagon Dock Shipbuilders Limited</h3>
            <h5 class="keepmeincenter">Online Portal- Retired Executives</h5>
            <div id="main-content-inner" style="padding: 30px 0 50px 0">
                <%-- <asp:Label ID="lbl_message" runat="server" Style="color: Red; margin-left: 300px"></asp:Label>
                <asp:Label ID="lbl_attempt" runat="server" Style="color: Red; margin-left: 300px"></asp:Label>--%>
                <div class="batterlogs">
                    <h3>लॉगिन / Login</h3>
                    <div class="holdlogsin">
                        <ul>
                            <li>
                                <asp:Label ID="lbl_message" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                                <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                            </li>
                            <li>
                                <label>यूजर का नाम / Username</label>
                                <i class="fa fa-user" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" runat="server" class="input_field" placeholder="यूजर का नाम / Username" TabIndex="1"></asp:TextBox>
                                <asp:HiddenField ID="HDusername" runat="server" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter username" ValidationGroup="login"
                                    ControlToValidate="txt_username">Please enter Username</asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label>पासवर्ड / Password</label>
                                <i class="fa fa-key" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_password" runat="server" class="input_field" TextMode="Password" autocomplete="off" placeholder="पासवर्ड / Password" TabIndex="2"></asp:TextBox>
                                <asp:HiddenField ID="HDPassword" runat="server" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
                                    ControlToValidate="txt_password">Please enter Password</asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    Verification Code (Case Sensitive) <span class="star">*</span></label>
                            </li>
                            <li>
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                        <table>
                                            <tr>
                                                <td style="height: 50px; width: 100px;">
                                                    <asp:Image ID="imgCaptcha" runat="server" />
                                                </td>
                                                <td valign="middle">
                                                    <asp:ImageButton ID="ImgbtnRefresh" Height="30px" Width="30px" runat="server" ValidationGroup="captcha" ImageUrl="../../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <asp:TextBox ID="txt_login_verify" runat="server" placeholder="Catpcha" ValidationGroup="Submit" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" Width="90px" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                <div class="clear">
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_login" runat="server" class="button" Text="लॉगिन / Login" OnClick="btn_login_Click" OnClientClick="return SubmitsEncry();" ValidationGroup="login" TabIndex="4" />
                                <span class="star"></span>
                                <asp:HiddenField ID="hf_1" runat="server" />
                                <a href="../control/ForgotPassword.aspx" tabindex="5">पासवर्ड भूल गए ? / Forgot Password?</a>
                            </li>
                            <li>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </li>
                        </ul>
                    </div>
                                    <div id="otpPopup" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>

        <input type="text" id="txtOtp" runat="server" class="form-control" />

        <asp:Button ID="btnVerifyOtp" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp_Click" />

        <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
                </div>
            </div>
        </div>
                </div>
                </div>
        <!--#include file="../inc/footer.asp" -->
    </form>
</body>
</html>
