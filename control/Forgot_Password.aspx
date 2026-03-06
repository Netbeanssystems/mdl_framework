<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Forgot_Password.aspx.cs"
    Inherits="control_Forgot_Password" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/reset.css" rel="stylesheet" />
    <link href="css/fluid_grid-16.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
    <link href="css/media.css" rel="stylesheet" />

    <script type="text/javascript" src="js/jquery.min.js"></script>
<script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>


      <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script> <%--Added by akash--%>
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
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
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
        <header>
            <div class="container_16">
                <div class="grid_16">
                    <div class="logo">
                        <a href="login.aspx" title="Mazagon Dock Shipbuilders Limited">
                            <img src="images/logo.jpg" alt="Mazagon Dock Shipbuilders Limited" /></a>
                    </div>
                </div>
            </div>
        </header>
        <div class="clear">
        </div>
        <div class="aboutSection">
            <div class="container_16">
                <div class="titlePage">
                    <h2>Forgot Password
                    </h2>
                    <div class="clear">
                    </div>
                </div>
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
                <div class="container">
                    <div class="fullview loginbox">
                     <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>

                        <ul>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblUserName" runat="server" Text="User Name"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txtUserName" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" MaxLength="32" autocomplete="off" runat="server" onpaste="return fasle"></asp:TextBox>

                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                    ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="submit" runat="server" ErrorMessage="Please enter a valid username"></asp:RegularExpressionValidator>

                                <asp:RequiredFieldValidator ID="rfd1" ControlToValidate="txtUserName" runat="server"
                                    ErrorMessage="Please Enter User Name" Font-Bold="true" ForeColor="Red" Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>
                            <li style="margin-top: 8px;">
                                <%-- <asp:Image ID="Image1" runat="server" ImageUrl="../image_generater.ashx" />
                                <img id="ImgbtnRefresh" class="captchabtn" style="cursor: pointer; height: 40px;" src="../refresh_new.png" />--%>
                                <asp:Image ID="Image1" runat="server" />
                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 48%; cursor: pointer; width: 28px;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                <br />
                                <label class="formLabel" for="normal" style="margin-top: 8px;">
                                    <asp:Label ID="Label1" runat="server" Text="Captcha"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                                <asp:TextBox ID="txt_login_verify" MaxLength="32" autocomplete="off" runat="server"></asp:TextBox>
                                <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txt_login_verify" runat="server"
                                    ErrorMessage="Please Enter Captcha" Font-Bold="true" ForeColor="Red" Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="submit"></asp:RequiredFieldValidator>
                            </li>
                            <li class="submit">
                                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click"
                                    ValidationGroup="submit" OnClientClick="return SubmitsEncry();" />
                            </li>
                        </ul>
                        <asp:LinkButton ID="lnkLogin" runat="server" Text="Back to Login Page" PostBackUrl="~/control/Login.aspx"></asp:LinkButton>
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
        </div>
        <div class="clear">
        </div>
        <footer>
            <div class="container_16">
                <div class="grid_16">
                    <div class="footerWrap">
                        <span class="copyRight">Copyright &copy;
                        <script type="text/javascript">                            var d = new Date(); document.write(d.getFullYear()); </script>
                            MDL. All Rights Reserved.</span> 
                    </div>
                </div>
            </div>
        </footer>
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

    $(function () {
        var getErrorMsgs = $('#lbl_message').html();
        var getErrorMsgs1 = $('#lbl_attempt').html();
        if (getErrorMsgs == '' || getErrorMsgs1 == '') {
            $('.errors').hide();
        }
        $('#dlNewsAdmin > span:odd').addClass('odd');
    });
</script>
