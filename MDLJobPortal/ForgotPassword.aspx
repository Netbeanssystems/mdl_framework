<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="MDLJobPortal2016_ForgotPassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script>
    <script type="text/javascript" lang="javascript">
        var message = "";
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
    <script>
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
    </script>
       <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);
            document.forms[0].HDcaptcha.value = txt_login_verify;


            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("invalid chaptcha !");
                $("#txt_username").val("");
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
<body>
    <form id="form1" runat="server">
        <!--#include file="inc/header.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                <div class="batterlogs">
                    <h3>
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password"></asp:Label></h3>
                    <div class="holdlogsin">
                        <ul>
                            <li>
                                <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                            </li>
                            <li>
                                <label>Email Id</label>
                                <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" autocomplete="off" runat="server" MaxLength="32" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }"
                                    onpaste="return fasle" class="width200" placeholder="Email Id"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter username" ValidationGroup="submit" ControlToValidate="txt_username">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_txt_username" runat="server" ErrorMessage="Please enter valid Email Id" ValidationGroup="submit" ControlToValidate="txt_username" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">Please enter valid Email Id</asp:RegularExpressionValidator>
                            </li>
                            <li>
                                <label>Verification code</label>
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
                                                    <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; cursor: pointer; width: 35px;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <i class="fa fa-key" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_login_verify"  autocomplete="off" runat="server" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" placeholder="Verification Code"></asp:TextBox>
                                <br />
                                <span class="distfrmabove">(Please type the answer.)</span>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Submit" OnClientClick="return SubmitsEncry();" OnClick="btn_for_pass_Click" align="right" ValidationGroup="submit" />
                            </li>
                            <li class="rtalign">
                                <a href="login.aspx">Click to login</a>
                            </li>
                            <li>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="submit"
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
        <input type="text" id="txtOtp" runat="server" class="form-control"  maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')"/>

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