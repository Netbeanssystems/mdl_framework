<%@ Page Language="C#" AutoEventWireup="true" CodeFile="forgot_password.aspx.cs" Inherits="MDLApprentice_control_forgot_password" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Forgot Password :: Job Portal :: MAZAGON DOCK SHIPBUILDERS</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>
  <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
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
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_for_pass").click(function (e) {
                var i = 0;
                $("#Form1 input[type=text]").each(function () {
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
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_code.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("invalid chaptcha !");
                $("#txt_username").val("");
                $("#txt_code").val("");
                location.reload();
                return false;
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
<body>
    <form id="form1" runat="server">
        <div>
            <!--#include file="../inc/login.asp" -->
            <div id="main-content">
                <div id="main-content-inner" style="padding: 30px 0 50px 0;">

                    <div class="batterlogs">
                        <h3>
                            <asp:Label ID="lbl_message" runat="server" Text="Forgot Password"></asp:Label></h3>
                             <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>

                        <asp:HiddenField ID="hdnval" runat="server" />
                        <div class="holdlogsin">
                            <ul>
                                <li>
                                    <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label></li>
                                <li>
                                    <label>Username</label>
                                    <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                    <asp:TextBox ID="txt_username" runat="server" CssClass="widthfull" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" placeholder="Username" AutoCompleteType="Disabled" MaxLength="64" onpaste="return fasle"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter username" ValidationGroup="submit"
                                        ControlToValidate="txt_username"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red" ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="submit" runat="server" ErrorMessage="Please enter a valid username"></asp:RegularExpressionValidator>

                                </li>
                                <li>
                                    <label class="formLabel" for="normal">
                                        Verification Code (Case Sensitive) <span class="star">*</span></label>
                                </li>
                                <li>
                                    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                    <%--  <asp:UpdatePanel ID="UP1" runat="server">
                                        <ContentTemplate>--%>
                                    <table>
                                        <tr>
                                            <td style="height: 50px; width: 108px;">
                                                <asp:Image ID="Image1" runat="server" />
                                            </td>
                                            <td valign="middle">
                                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; cursor: pointer; width: 35px;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                            </td>
                                        </tr>
                                        </tr>
                                    </table>
                                    <%--  </ContentTemplate>
                                    </asp:UpdatePanel>--%>
                                </li>

                                <li>
                                    <i class="fa fa-key" aria-hidden="true"></i>
                                    <asp:TextBox ID="txt_code" autocomplete="off" runat="server" placeholder="Verification code" MaxLength="6" onpaste="return fasle"></asp:TextBox>
                                   <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter security code" ControlToValidate="txt_code" ValidationGroup="submit"></asp:RequiredFieldValidator><br />
                                    <span class="distfrmabove">(Please type the above code.)</span>--%>
                                </li>
                                <li class="submtbtn">
                                    <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Submit" ValidationGroup="submit"
                                        OnClick="btn_for_pass_Click" OnClientClick="SubmitsEncry();"  align="right" />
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
        <!--#include file="../inc/footer.asp" -->
    </form>
</body>
</html>
<script type="text/javascript">

    $(function () {
        var getErrorMsgs = $('#lbl_message').html();
        var getErrorMsgs1 = $('#lbl_attempt').html();
        if (getErrorMsgs == '' || getErrorMsgs1 == '') {
            $('.errors').hide();
        }
        $('#dlNewsAdmin > span:odd').addClass('odd');
    });

    <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
    $("#ImgbtnRefresh").click(function () {
        resetCaptchaImage();
    });

    function resetCaptchaImage() {
        var d = new Date();
        $("#Image1").attr("src", "../../image_generater.ashx?" + d.getTime());
    }
</script>
