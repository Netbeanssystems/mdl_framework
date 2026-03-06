<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="Publish_MDL_E_Vendor_ForgotPassword" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Forgot Password : Online Vendor Registration</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
	<link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" lang="javascript">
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
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <script>
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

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
        <!--#include file="inc/header-normal.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                  <!--<label style="font-size:large;margin:0% 0% 2% 33%">ऑनलाइन वेंडर पंजीकरण / Online Vendor Registration</label>-->
                <div class="batterlogs">
                    <h2>
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password"></asp:Label></h2>
                    <div class="holdlogsin">
                      
                        <ul>
                            <li>
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                            </li>
                            <li>
                                <label for="txt_username">Email Id <span class="star">*</span></label>
                                <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" autocomplete="off" runat="server" onpaste="return false" MaxLength="64" onblur="if (!/^[A-Za-z0-9@.- _]*$/.test(this.value)) { this.value = ''; }" class="width200" placeholder="Email Id" TabIndex="1" aria-describedby="rev_txt_username"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter username" ValidationGroup="submit" ControlToValidate="txt_username">*</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_txt_username" runat="server" ErrorMessage="Please enter valid Email Id" ValidationGroup="submit" ControlToValidate="txt_username" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator> 
                            </li>
                            <li>
                                <label for="txt_login_verify">Verification code <span class="star">*</span></label>
                            </li>
                            <li>
                                 <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                        <table role="presentation">
                                            <tr>
                                                <td style="height: 50px; width: 100px;">
                                                   <%--  <asp:Image ID="Image1" runat="server" ImageUrl="~/image_generater.ashx" />--%>
                                                    <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
                                                </td>
                                                <td valign="middle">
                                                       <%-- <img id="ImgbtnRefresh" class="captchabtn" style="height: 30px; width: 30px; cursor: pointer;" src="../refresh_new.png" />--%>
												<asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="cursor: pointer;" Width="15%" CssClass="captchabtn" ImageUrl="~/refresh_new.png" TabIndex="2" alt="Refresh CAPTCHA image"/>	
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <i class="fa fa-key" aria-hidden="true"></i>
                                 <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" autocomplete="off" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code" aria-describedby="info"></asp:TextBox>

                              <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>--%>
                                <br />
                                <span class="distfrmabove" id="info">(Please type the above code.)</span>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Submit" OnClientClick="return SubmitsEncry();" OnClick="btn_for_pass_Click" align="right" ValidationGroup="submit" TabIndex="4"/>
                            </li>
                            <li class="rtalign">
                                <a href="welcome.aspx" style="font-size: 18px; font: bold" TabIndex="5">Click to login</a>
                            </li>
                            <li>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="submit"
                                    ShowSummary="False" />
                            </li>
                        </ul>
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
            </div>
        </div>
        <!--#include file="inc/footer.asp" -->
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
