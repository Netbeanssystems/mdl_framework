<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReVerifyRegLink.aspx.cs"
    Inherits="MDLJobPortal2016_ReVerifyRegLink" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Re Sent Verify Link :: Job Portal :: Mazagon Dock Limited </title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/validation/Validation.js"></script>
    <script type="text/javascript" language="javascript">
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
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
<%--    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
 

    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });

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
    <style>
        .captchabtn {
            height: 20px;
            width: 20px !important;
            margin-top: -27px !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--#include file="inc/header.asp" -->
            <div id="main-content">
                <div id="main-content-inner" style="padding: 50px 0">

                    <div class="login-box">

                        <div class="batterlogs">
                            <h2 style="    background: #192c64;
    text-align: center;
    color: white;
    padding: 5px;">
                                <asp:Label ID="lbl_message" runat="server" Text="ReSend Verify Link"></asp:Label></h2>
								<p> <span class="star">*</span> - Denotes Mandatory fields </p>
                            <div class="holdlogsin">
                                <ul>
                                    <li>
                                        <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                                    </li>
                                    <li>
                                        <label>Email Id <span class="star">*</span></label>
                                        <i class="fa fa-user" aria-hidden="true"></i>
                                        <asp:TextBox ID="txt_username" onkeypress="validateKeypressemail();" autocomplete="off" runat="server" MaxLength="64" onblur="if (!/^[A-Za-z0-9@._]*$/.test(this.value)) { this.value = ''; }" class="width200" aria-describedby="rfv_txt_username rev_txt_username"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_txt_username" ValidationGroup="submit" runat="server" ErrorMessage="Please enter username"
                                            ControlToValidate="txt_username" Display="Dynamic" Font-Bold="true" ForeColor="Red"><i class="fa fa-exclamation-triangle"aria-hidden="true"></i>Please enter Email ID</asp:RequiredFieldValidator>
											
											
											<asp:RegularExpressionValidator
                                                ID="rev_txt_username" runat="server" ErrorMessage="Please enter valid Email Id"
                                                ControlToValidate="txt_username" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Font-Bold="true" ForeColor="Red" Display="Dynamic"><i class="fa fa-exclamation-triangle"aria-hidden="true"  ></i> Please enter a valid Email ID</asp:RegularExpressionValidator>
                                    </li>


                                    <li>
                                        <label class="formLabel" for="normal">
										
                                            Verification Code (Case Sensitive)<span class="star">*</span></label>
											
                                        <span class="sidebyside"><i class="fa fa-key" aria-hidden="true"></i>
                                            <asp:TextBox ID="txt_code" runat="server" MaxLength="6" Width="63px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="submit" runat="server" ErrorMessage="Please enter security code" ControlToValidate="txt_code" Font-Bold="true" ForeColor="Red" ><i class="fa fa-exclamation-triangle"aria-hidden="true"  ></i> Please enter Verification Code</asp:RequiredFieldValidator><br />

                                        </span>
                                        <asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
                                        <asp:UpdatePanel ID="UP1" runat="server">
                                            <ContentTemplate>
                                                <p>
                                                    <asp:Image ID="Image1" runat="server" />
													
											
 <td valign="middle">
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
                                                    <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" CssClass="captchabtn" Style="cursor: pointer;" ImageUrl="~/refresh_new.png" />
                                                </p>
                                            </ContentTemplate>
                                            <%--<Triggers>
                                                <asp:PostBackTrigger ControlID="imgrefress" />
                                            </Triggers>--%>
                                        </asp:UpdatePanel>
                                        (Please type the above code.) 
																				
                                    </li>
									

                                    <li class="submtbtn">
                                        <asp:Button ID="btnReSent"  OnClientClick="return SubmitsEncry();" ValidationGroup="submit" runat="server" class="button" Text="Re Sent" OnClick="btnReSent_Click"
                                            align="right" />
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
        </div>
        <!--#include file="inc/footer.asp" -->
    </form>
</body>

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
<script type="text/javascript">
    function speakCaptcha() {
        const captcha = document.getElementById("captchaText")?.dataset?.captcha;
        if (!captcha) {
            alert("Captcha not loaded.");
            return;
        }

        // Split characters with spaces (e.g., "A 5 G 2 K")
        const spacedCaptcha = captcha.split('').join(' ');

        const msg = new SpeechSynthesisUtterance(spacedCaptcha);
        msg.lang = "en-US";
        msg.rate = 0.3; // Slow down for clarity
        window.speechSynthesis.cancel();
        window.speechSynthesis.speak(msg);
    }
</script>
 <script type="text/javascript">
 function SetFocusBack() {
        $("#<%= imgrefress.ClientID %>").focus();

        // Example: change attributes
        $("#<%= imgrefress.ClientID %>").attr("UseSubmitBehavior", "False");
        $("#<%= imgrefress.ClientID %>").attr("CausesValidation", "False");
    }

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        SetFocusBack();
    });
</script>
</html>
