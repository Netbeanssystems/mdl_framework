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

    <script type="../text/javascript" src="js/jquery.min.js"></script>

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
                            <tr id="msg" runat="server">
                                <td colspan="2" align="left" valign="top">Enter your Email Id below to receive an email with your password.
                                </td>
                            </tr>
                            <tr id="Email" runat="server">
                                <td align="left" width="16%" valign="top">Email : <span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_email" runat="server" class="width200"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="Req_txt_txt_email" runat="server" ControlToValidate="txt_email"
                                        ErrorMessage="Enter Email Id"></asp:RequiredFieldValidator><br />
                                    <asp:RegularExpressionValidator ID="Regular_txt_txt_email" runat="server" ControlToValidate="txt_email"
                                        ErrorMessage="Enter valid Email ID e.g. abc@xyz.com" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="btn" runat="server">
                                <td></td>
                                <td align="left" width="84%" valign="top">
                                    <asp:Button ID="btn_submit" runat="server" Text="Send" class="button width200" OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </form>
            </fieldset>
        </div>
    </form>
</body>
</html>
