<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="MDLJobPortal2016_ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <title>Forgot Password : Online Portal for Apprentice School</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/validation/Validation.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III-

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
  <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script>




        <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script>
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });

        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
         //   var txt_login_verify = document.getElementById("<%=txt_code.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_code.value);
            document.forms[0].HDcaptcha.value = txt_login_verify;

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
        }
    </script>


    <style>
        .captchabtn {
            height: 35px;
            width: 35px !important;
            margin-top: -27px !important;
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

            /*.captcha-section input {
                max-width: 115px;*/
                /*   border: 1px solid #ddd;*/
                /*padding: 17px;
                border-radius: 5px;
            }*/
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
        <!--#include file="inc/header.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                <div class="batterlogs">
                    <h2 style="background: #192c64;
    text-align: center; color: white;padding: 5px;">
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password" ></asp:Label></h2>
                    <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite"></asp:Label>
                    <div class="holdlogsin">
                        <ul>
                            <li>
                                  <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label></li>
                            <li>
                                <label for="txt_username">Email Id </label>
                                <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" runat="server"  onkeypress="" class="width200" placeholder="Primary Email ID" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" 
                                    onpaste="return fasle" autocomplete="off" MaxLength="64" aria-describedby="rev_txt_username"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ValidationGroup="test" ErrorMessage="Please enter username"
                                    ControlToValidate="txt_username"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator
                                    ID="rev_txt_username" runat="server" ErrorMessage="Please enter valid Email Id"
                                    ControlToValidate="txt_username"
                                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </li>
                            <li>
                                <label class="formLabel" for="txt-code">
                                    Verification Code (Case Sensitive) </label>
                            <!--</li>
                            <li>-->
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server" UpdateMode="Always">
                                    <ContentTemplate>
                                        <div class="row captcha-section" id="captcha" style="margin: -7px 0px 0px 0px; height: 50px">
                                            <p>
                                                <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" CssClass="captchabtn" Style="margin-bottom:-10px; cursor: pointer;" ImageUrl="~/refresh_new.png"  alt="Refresh CAPTCHA image"/>
                                            </p>
                                        </div>
                                    </ContentTemplate>
                                     <Triggers >
                                        <asp:PostBackTrigger ControlID="imgrefress" />
                                    </Triggers>
                                    
                                </asp:UpdatePanel>
                            <!--</li>
                            <li>-->
                                <i class="fa fa-key" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_code" autocomplete="off" runat="server" MaxLength="6" placeholder="Verification Code" aria-describedby="info" onpaste="return fasle"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="test" ErrorMessage="Please enter security code" ControlToValidate="txt_code">*</asp:RequiredFieldValidator>
                                <br />
                                <span class="distfrmabove" id="info">(Please type the Verification Code)</span>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Confirm"
                                    OnClick="btn_for_pass_Click" OnClientClick="return SubmitsEncry();" ValidationGroup="test" align="right" />
                            </li>
                            <li class="rtalign">
                                <a href="login.aspx" style="font-size: 18px; font-weight: bold">Click to login</a>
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
        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
<script type="text/javascript">
    //OTP Rate Limit

    $(function () {
        var getErrorMsgs = $('#lbl_message').html();
        var getErrorMsgs1 = $('#lbl_attempt').html();
        if (getErrorMsgs == '' || getErrorMsgs1 == '') {
            $('.errors').hide();
        }
        $('#dlNewsAdmin > span:odd').addClass('odd');
    });

    $("#ImgbtnRefresh").click(function () {
        resetCaptchaImage();
    });

    function resetCaptchaImage() {
        var d = new Date();
        $("#Image1").attr("src", "../image_generater.ashx?" + d.getTime());
    }
</script>

