<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="OnlinePortal_Control_ForgotPassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="../fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="../js/jqueryslidemainmenu.js" type="text/javascript"></script>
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
    <script src="fancyeffect/js/jquery.fancybox.js"></script>
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
   <%-- <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
     <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script>

    <script>
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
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
<body>
    <form id="form1" runat="server">
        <!--#include file="../inc/header-control.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                <div class="batterlogs">
                    <h3>
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password"></asp:Label></h3>

                    <div class="holdlogsin">
                        <ul>
                            <li>
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label></li>
                             <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>
                            <li>
                                <label>Username</label>
                                <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" autocomplete="off"  onpaste="return false"
onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" placeholder="Username" runat="server" class="width200"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server"  Font-Bold="true" ForeColor="Red" ErrorMessage="Please enter username" ValidationGroup="submit"
                                    ControlToValidate="txt_username"></asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    Verification Code <span class="star">*</span></label>
                            </li>
                            <li>
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                        <table>
                                            <tr>
                                                <td style="height: 50px; width: 108px;">
                                                    <asp:Image ID="Image1" runat="server" />
                                                </td>
                                                <td valign="middle">
                                                    <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; width:35px; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <i class="fa fa-key" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_code" autocomplete="off"  runat="server" placeholder="Verification code" MaxLength="6" onpaste="return false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"  Font-Bold="true" ForeColor="Red" ErrorMessage="Please enter security code" ControlToValidate="txt_code" ValidationGroup="submit"></asp:RequiredFieldValidator><br />
                                 <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <span class="distfrmabove">(Please type the answer.)</span>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Submit" OnClick="btn_for_pass_Click" OnClientClick="SubmitsEncry()" align="right" ValidationGroup="submit" />
                            </li>
                            <li class="rtalign">
                                <a href="login.aspx">Click to login</a>
                            </li>
                            <li>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </li>
                        </ul>
                    </div>
                </div>

            </div>
        </div>
        <div id="otpPopup" class="otp-overlay">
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
        <!--#include file="../inc/footer.asp" -->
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

 <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script> <%--Added by akash--%>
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
             //resetCaptchaImage();
             return false;
         }
         sha512auth();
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
