<%@ Page Language="C#" AutoEventWireup="true" CodeFile="forgot_password.aspx.cs" Inherits="MDLApprentice_control_forgot_password" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Forgot Password :: Job Portal :: MAZAGON DOCK SHIPBUILDERS</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
    <script src="../js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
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
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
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
        //
       

    </script>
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
                        <div class="holdlogsin">
                            <ul>
                                <li>
                                    <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label></li>
                                <li>
                                    <label>Username</label>
                                    <i class="fa fa-envelope-o" aria-hidden="true"></i>
                                    <asp:TextBox ID="txt_username" runat="server" CssClass="widthfull" placeholder="Username" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter username" ValidationGroup="submit"
                                        ControlToValidate="txt_username"></asp:RequiredFieldValidator>
 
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
                                                    <td style="height: 50px; width: 100px;">
                                                        <asp:Image ID="imgCaptcha" runat="server" />
                                                    </td>
                                                    <td valign="middle">
                                                        <asp:ImageButton ID="ImgbtnRefresh" Height="30px" Width="30px" runat="server" ValidationGroup="captcha" ImageUrl="../../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </li>

                                <li>
                                    <i class="fa fa-key" aria-hidden="true"></i>
                                    <asp:TextBox ID="txt_code" runat="server" placeholder="Verification code" MaxLength="6"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter security code" ControlToValidate="txt_code" ValidationGroup="submit"></asp:RequiredFieldValidator><br />
                                    <span class="distfrmabove">(Please type the above code.)</span>
                                </li>
                                <li class="submtbtn">
                                    <asp:Button ID="btn_for_pass" runat="server" class="button" Text="Submit" ValidationGroup="submit"
                                        OnClick="btn_for_pass_Click" align="right" />
                                </li>
                                 <li class="rtalign">
                                    <a href="login.aspx"> Click to login</a>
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
        <!--#include file="../inc/footer.asp" -->
    </form>
</body>
</html>
