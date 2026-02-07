<%@ Page Language="C#" AutoEventWireup="true" CodeFile="forgot_password.aspx.cs" ValidateRequest="false"
    Inherits="forgot_password" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Mazagon Dock Limited :: Forgot Password</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
     <link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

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
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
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
</head>
<body style="background: none;">
    <form id="form1" runat="server">
        <!--#include file="inc/header.asp" -->
        <div class="content-grid" style="padding: 8px">
            <fieldset>
                <legend>Forgot Password </legend>
                <form id="form2" name="form1" method="post" action="">
                    <table width="100%" cellspacing="0" cellpadding="5" border="0">
                        <tbody>
                            <tr>
                                <td colspan="2" align="left" valign="top">
                                    <div class="valid_box" runat="server" id="success" visible="false">
                                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                                    </div>
                                    <div class="error_box" runat="server" id="error" visible="false">
                                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                                    </div>
                                </td>
                            </tr>
                            <tr id="msg" runat="server">
                                <td colspan="2" align="left" valign="top">Enter your Email Id below to receive an email with your password.
                                </td>
                            </tr>
                            <tr id="Email" runat="server">
                                <td align="left" width="16%" valign="top"><label for="txt_email">Email : </label><span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_email" aria-describedby=" Email ID"  runat="server" onblur="if (!/^[A-Za-z0-9@.- _]*$/.test(this.value)) { this.value = ''; }" MaxLength="64" class="width200"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Req_txt_txt_email" runat="server" ControlToValidate="txt_email" aria-describedby="Req_txt_txt_email" ValidationGroup="submit" aria-label=" Email Id"
                                        ErrorMessage="Enter Email Id"></asp:RequiredFieldValidator><br />
                                    <asp:RegularExpressionValidator ID="Regular_txt_txt_email" Font-Bold="true" aria-label=" Email Id" ForeColor="Red" runat="server" ControlToValidate="txt_email"
                                        ErrorMessage="Enter valid Email ID e.g. abc@xyz.com"  ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </td>
                            </tr>


                            <tr id="trVerification" runat="server">
                                <td align="left" width="16%" valign="top"><label for="txt_login_verify">Verification Code : </label><span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
								<asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
                                   <%-- <asp:UpdatePanel ID="UP1" runat="server">
                                    <contenttemplate>--%>
                                        <p>
                                           <%-- <asp:Image ID="Image1" runat="server"  tabindex="0"  alt="verification code image enter the code shown in the image" ImageUrl="../image_generater.ashx" />
                                            <img id="ImgbtnRefresh" class="captchabtn"  tabindex="0"  alt="verification code image enter the code shown in the image" name="imgrefress" style="height: 30px; cursor: pointer;" src="../refresh_new.png" />--%>
                                            <asp:Image ID="Image1" alt="verification code image enter the code shown in the image"  runat="server" />
                                            <asp:ImageButton runat="server" ID="imgrefress" alt="Refresh CAPTCHA image" OnClick="imgrefress_Click"  tabindex="0"  CssClass="captchabtn" Style="margin-left: 4%; cursor: pointer;" ImageUrl="~/refresh_new.png" />
                                        </p>
                                 <%--   </contenttemplate>
                                </asp:UpdatePanel>--%>
								
									 <asp:TextBox ID="txt_login_verify" runat="server" class="inputtext" aria-describedby="RequiredFieldValidator136" tabindex="0" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code"></asp:TextBox>

                              <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>

                            <tr id="btn" runat="server">
                                <td></td>
                                <td align="left" width="84%" valign="top">
                                    <asp:Button ID="btn_submit" runat="server" ValidationGroup="submit" Text="Send" class="button width200" OnClientClick="return SubmitsEncry();" OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </form>
            </fieldset>
        </div>
          <!--#include file="inc/footer.asp" -->
    </form>
    
 <script type="text/javascript" src="../assets/js/custom.js"></script>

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
const table = document.querySelector("table");
if (table) {
  table.setAttribute("role", "presentation");
}
</script>
