<%@ Page Language="C#" AutoEventWireup="true" CodeFile="forgot_password.aspx.cs"
    ValidateRequest="false" Inherits="forgot_password" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Mazagon Dock Limited :: Forgot Password</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="../text/javascript" src="js/according.js"></script>

    <script type="../text/javascript" src="js/datepicker.js"></script>

    <!-- according menu -->

    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txt_email.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter Email');
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("invalid chaptcha !");
                $("#txt_email").val("");
                $("#txt_login_verify").val("");
                location.reload();
                return false;
            }
            else {
            }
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
<body style="background: none;">
    <form id="form1" runat="server">
        <div class="content-grid" style="padding: 8px">
            <fieldset>
                <legend>Forgot Password </legend>
                <form id="form2" name="form1" method="post" action="">
                    <table width="100%" cellspacing="0" cellpadding="5" border="0">
                        <tbody>
                            <tr>
                                <td colspan="2" align="left" valign="top">
                                    <div class="valid_box" runat="server" id="success" visible="false">
                                        <asp:Label ID="lbl_success" runat="server" Text="Label"></asp:Label>
                                    </div>
                                    <div class="error_box" runat="server" id="error" visible="false">
                                        <asp:Label ID="lbl_error" runat="server" Text="Label"></asp:Label>
                                    </div>
                                </td>
                            </tr>
                            <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>

                            <tr id="msg" runat="server">
                                <td colspan="2" align="left" valign="top">Enter your Email Id below to receive an email with your password.
                                </td>
                            </tr>
                            <tr id="Email" runat="server">
                                <td align="left" width="16%" valign="top">Email : <span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_email" MaxLength="64" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" runat="server" class="width200" onpaste="return false"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Req_txt_txt_email" ValidationGroup="submit" runat="server" ControlToValidate="txt_email"
                                        ErrorMessage="Enter Email Id"></asp:RequiredFieldValidator><br />
                                    <asp:RegularExpressionValidator ID="Regular_txt_txt_email" runat="server" ControlToValidate="txt_email"
                                        ErrorMessage="Enter valid Email ID e.g. abc@xyz.com" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="trVerification" runat="server">
                                <td align="left" width="16%" valign="top">Verification Code : <span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
								<asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
                                 <%--   <asp:UpdatePanel ID="UP1" runat="server">
                                    <contenttemplate>--%>
                                        <p>
                                            <%--<asp:Image ID="Image1" runat="server" ImageUrl="../../image_generater.ashx" />
                                            <img id="ImgbtnRefresh" class="captchabtn" style="height: 30px; cursor: pointer;" src="../../refresh_new.png" />--%>
                                            <asp:Image ID="Image1" runat="server" />
                                            <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 8%; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                        </p>
                                 <%--   </contenttemplate>
                                </asp:UpdatePanel>
								--%>
									 <asp:TextBox ID="txt_login_verify" runat="server" autocomplete="off" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code"></asp:TextBox>

                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>--%>

                                </td>
                            </tr>
                            <tr id="btn" runat="server">
                                <td></td>
                                <td align="left" width="84%" valign="top">
                                    <asp:Button ID="btn_submit" runat="server" Text="Send"  ValidationGroup="submit" class="button width200" OnClientClick="return SubmitsEncry();" OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </form>
            </fieldset>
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