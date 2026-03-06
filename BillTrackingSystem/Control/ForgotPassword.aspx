<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="BillTrackingSystem_Control_ForgotPassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="../fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="../js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/css" />
    <script src="../js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III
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
    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_code.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter username');
                return false;
            } else if (txt_login_verify == "") {
                alert('Please enter chaptcha');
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
                            <li>
                                <label>Username</label>
                                <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                <asp:TextBox ID="txt_username" placeholder="Username" autocomplete="off" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" runat="server"
                                    onpaste="return fasle" MaxLength="32" class="width200"></asp:TextBox>
                                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                    ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="submit" runat="server" ErrorMessage="Please enter a valid username"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rfv_txt_username" ValidationGroup="Submit" runat="server" ErrorMessage="Please enter username"
                                    ControlToValidate="txt_username">*</asp:RequiredFieldValidator>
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
                                                <td style="height: 50px; width: 108px;">


                                                    <%--<asp:Image ID="Image1" ImageUrl="~/image_generater.ashx" runat="server" Style="border: 1px solid red; font-weight: bold; padding: 5px 20px 5px 20px; margin-right: 15px;display: inline;"></asp:Image>--%>
                                                    <asp:Image ID="Image1" runat="server" />
                                                </td>
                                                <td valign="middle">
                                                    <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; cursor: pointer;" Width="15%" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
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
                                <asp:TextBox ID="txt_code" autocomplete="off" runat="server" placeholder="Verification code" MaxLength="6"></asp:TextBox>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter security code" ControlToValidate="txt_code">*</asp:RequiredFieldValidator>--%>

                                <br />
                                <span class="distfrmabove">(Please type the above code.)</span>
                            </li>
                            <li class="submtbtn">
                                <asp:Button ID="btn_for_pass" OnClientClick="return SubmitsEncry();" ValidationGroup="Submit" runat="server" class="button" Text="Submit" OnClick="btn_for_pass_Click" align="right" />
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
        <input type="text" id="txtOtp" runat="server" class="form-control" maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')"  />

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