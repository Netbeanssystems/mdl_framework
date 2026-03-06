<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="BalanceConfirmation_ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <title>Forgot Password : Vendor Online Balance Confirmation System</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
	<link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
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
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script> <%--Added by akash--%>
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





 <%--   <script type="text/javascript" src="js/jquery-1.5.1.min.js"/>--%>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
<script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script>

    <script>
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
    </script>
    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txt_username = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);

            if (txt_username == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("invalid chaptcha !");
                $("#txt_username").val("");
                $("#txt_login_verify").val("");
                location.reload();
                //resetCaptchaImage();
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
        <!--#include file="inc/header.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                     <p> <span  class="danger">*</span> - denotes mandatory fields </p>
                <div class="batterlogs">
                    <h2 style="background: #192c64; text-align: center; color: white; padding: 5px;">
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password"></asp:Label></h2>
                    <div class="holdlogsin">
                        <ul>
                            <li>
                                <asp:label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="Red"></asp:label></li>
                            <li>
                                <label for="txt_username">Vendor Code </label>
                                <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" autocomplete="off" onblur="$(this).val(isNaN(parseFloat($(this).val())) ? '' : parseFloat($(this).val()))" placeholder="Vendor Code" 
                                    onpaste="return fasle" runat="server" class="width200" MaxLength="8" TabIndex="1"  aria-describedby="rfv_txt_username"></asp:TextBox>
                                 <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[0-9]*$" ValidationGroup="submit" runat="server" ErrorMessage="Please enter a valid vendor code"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter a valid vendor code" ValidationGroup="submit"
                                    ControlToValidate="txt_username"></asp:RequiredFieldValidator>
                            </li>
                            <li>
                                <label class="formLabel" for="txt_login_verify">
                                    Verification Code (Case Sensitive) </label>
                            </li>
                            <li>
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                             <%-- <div class="row captcha-section" id="captcha" style="margin: -30px 0px 0px -25px; height: 50px">
                                                <p>
                                                    <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                                    <asp:ImageButton runat="server" ID="ImageButton1" OnClick="ImageButton1_Click"  CssClasHeight="30px" Width="30px" CssClass="captchabtn" Style="margin-left: 88%; cursor: pointer;" ImageUrl="~/refresh_new.png" alt="Refresh CAPTCHA image"/>
                                                </p>
                                            </div> --%>
											<table role="presentation">
                                            <tr>
                                                <td style="height: 50px; width: 108px;">


                                                    <%--<asp:Image ID="Image1" ImageUrl="~/image_generater.ashx" runat="server" Style="border: 1px solid red; font-weight: bold; padding: 5px 20px 5px 20px; margin-right: 15px;display: inline;"></asp:Image>--%>
                                                    <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                                </td>
                                                <td valign="middle">
                                                    <asp:ImageButton runat="server" ID="ImageButton1" OnClick="ImageButton1_Click" Style=" cursor: pointer;" Width="15%" CssClass="captchabtn" ImageUrl="~/refresh_new.png" TabIndex="2" alt="Refresh CAPTCHA image"/>
                                                    <%--<img id="ImgbtnRefresh" class="captchabtn"  style="margin-left: 88%;cursor:pointer; height:30px; width:30px" src="../../refresh_new.png" />--%>
                                                    <%--      <asp:ImageButton ID="ImgbtnRefresh" Height="30px" Width="30px" runat="server" ValidationGroup="captcha" ImageUrl="/images/refresh.png" OnClick="ImgbtnRefresh_Click" />--%>
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <i class="fa fa-key" aria-hidden="true"></i>
                                	<asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" autocomplete="off" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code"  aria-describedby="info" ></asp:TextBox>
                                

                               
<br />
                                  <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <span class="distfrmabove" id="info">(Please type the above code.)</span>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Submit" ValidationGroup="submit"  OnClick="btn_for_pass_Click" OnClientClick="return SubmitsEncry();" align="right" TabIndex="4" />
                            </li>
                            <li class="rtalign">
                                <a href="login.aspx" style="font-size:18px;font-weight:bold" TabIndex="5">Click to login</a>
                            </li>
                            <li>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </li>
                        </ul>
                    </div>
                </div>
                                <div id="otpPopup" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
          <p>The OTP has been sent to your registered email ID</p>
        <input type="text" id="txtOtp" runat="server" class="form-control" maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')"/>

        <asp:Button ID="btnVerifyOtp" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp_Click" />

        <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>

</html>


