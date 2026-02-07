<%@ Page Language="C#" AutoEventWireup="true" CodeFile="change_password.aspx.cs" ValidateRequest="false"
    Title="Change Password :: Vendor Registration :: Mazagon Dock Limited" Inherits="control_change_password" %>

<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Change Password :: Vendor Registration :: Mazagon Dock Limited</title>
    <%--Added by akash--%>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
      <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_old_pass.value);
            var npswd = sha512(document.forms[0].txt_new_pass.value);
            var cpswd = sha512(document.forms[0].txt_con_pass.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txt_old_pass.value = '';
            document.forms[0].txt_old_pass.value = pswd;
            document.forms[0].HDOldPassword.value = pswd;

            document.forms[0].txt_new_pass.value = '';
            document.forms[0].txt_new_pass.value = npswd;
            document.forms[0].HDNewPassword.value = npswd;

            document.forms[0].txt_con_pass.value = '';
            document.forms[0].txt_con_pass.value = cpswd;
            document.forms[0].HDConfirmPassword.value = cpswd;
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var txtOldPassword = document.getElementById("<%=txt_old_pass.ClientID %>").value.trim();
            var txtNewPassword = document.getElementById("<%=txt_new_pass.ClientID %>").value.trim();
            var txtConfirmPassword = document.getElementById("<%=txt_con_pass.ClientID %>").value.trim();

            if (txtOldPassword == "") {
                alert('Please enter old password');
                return false;
            }
            else if (txtNewPassword == "") {
                alert('Please enter new Password');
                return false;
            }
            else if (txtConfirmPassword == "") {
                alert('Please confirm Password');
                return false;
            }
            else {
                sha512auth();
            }
        }
    </script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_submit").click(function (e) {

                var i = 0;
                $("#form1 input[type=text]").each(function () {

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
        });

    </script>

    <!-- according menu -->
    <!-- Session Code -->

    <script type="text/javascript">
        function SessionExpireAlert(timeout) {
            var seconds = timeout / 1000;

            document.getElementsByName("seconds").innerHTML = seconds;
            setInterval(function () {
                seconds--;
                document.getElementById("seconds").innerHTML = seconds;

            }, 1000);
            setTimeout(function () {
                //Show Popup before 20 seconds of timeout.
                $find("mpeTimeout").show();
            }, timeout - 20 * 1000);
            setTimeout(function () {
                window.location = "Index.aspx?s=0";
            }, timeout);
        };
    </script>

    <!--Session Code Ends here -->

</head>
<body>
    <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
        <!--#include file="inc/menu.asp" -->
    </div>
    <div id="Renew_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_Renew_menu.asp" -->
    </div>

    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>
    <form id="form1" runat="server">
        <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>
        <div>
            <div id="main-content">
                <br />
                <div style="float: right; color: black;">
                    Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
                </div>
                <br />
                <div>

                    <table border="0" cellpadding="0" cellspacing="0" width="100%" style="padding: 40px 0">
                        <tr align="center" style="padding: 40px 0">
                            <td width="35%" style="padding-left: 100px;" align="center"></td>
                            <td align="center" style="padding-right: 100px;">
                                <div class="valid_box" runat="server" id="success" visible="false" style="width: 80%;">
                                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                                </div>
                                <div class="error_box" runat="server" id="error" visible="false" style="width: 80%;">
                                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                                </div>
                            </td>
                        </tr>
                        <tr align="center" style="padding: 40px 0">
                            <td width="35%" style="padding-left: 100px;" align="center"></td>
                           <%-- <td style="color: #006DA6;" align="left">Password is Case Sensitive.<br />
                                Password must be between 8 to 20 characters.<br />
                                Password must contain 1 special characters.<br />
                                Password must be combination of characters and numbers.<br />
                            </td>--%>
                        </tr>
                    </table>
                </div>
                <div id="main-content-inner" style="padding: 40px 0">
                    <table width="450" border="0" align="center" cellpadding="5" cellspacing="0">
                        <tr>
                            <th height="30" align="center" valign="middle" bgcolor="#5C85D6" class="txt-white">
                                <asp:Label ID="lbl_message" runat="server" Text="Change Password" ForeColor="#ffffff"></asp:Label>
                            </th>
                        </tr>
                        <tr>
                            <td align="left" valign="top" bgcolor="#f4f3f3">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td align="left" valign="top">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                <tr>
                                                    <td align="left" valign="top">
                                                        <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                                            <tr>
                                                                <td align="center" valign="top" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="top" width="50%">
                                                                    <label for="txt_old_pass"> Old Password</label>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txt_old_pass" onkeypress="validateKeypressCustom();"  runat="server" class="width150" TextMode="Password"
                                                                        MaxLength="20"></asp:TextBox>
                                                                     <asp:HiddenField ID="HDOldPassword" runat="server" />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic"
                                                                        ErrorMessage="Please enter old password" ControlToValidate="txt_old_pass">*</asp:RequiredFieldValidator>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                        InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="top" width="50%"><label for="txt_new_pass">New Password</label>
                                                                </td>
                                                                <td align="left" valign="top" width="50%">
                                                                    <asp:TextBox ID="txt_new_pass" aria-describedby="RegularExpressionValidator1" onkeypress="validateKeypressCustom();"  runat="server" class="width150" TextMode="Password"
                                                                        MaxLength="20"></asp:TextBox>
                                                                    <asp:HiddenField ID="HDNewPassword" runat="server" />
                                                                    <br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic"
                                                                        ErrorMessage="Please enter new password" ControlToValidate="txt_new_pass">*</asp:RequiredFieldValidator>
                                                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_pass"
                                                                        Display="Dynamic" ControlToValidate="txt_old_pass" ErrorMessage="Old Password and new password must be different."
                                                                        Operator="NotEqual">*</asp:CompareValidator>
                                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic"
                                                                        ControlToValidate="txt_new_pass" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                                                                        ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                        InvalidChars="<,>" TargetControlID="txt_new_pass" FilterMode="InvalidChars">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="top" width="50%"><label for="txt_con_pass">Confirm Password
</label>                                                                 </td>
                                                                <td>
                                                                    <asp:TextBox ID="txt_con_pass" aria-describedby="CompareValidator2" onkeypress="validateKeypressCustom();"  runat="server" class="width150" TextMode="Password"
                                                                        MaxLength="20"></asp:TextBox>
                                                                    <asp:HiddenField ID="HDConfirmPassword" runat="server" />
                                                                    <br />
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic"
                                                                        ErrorMessage="Please enter confirm password" ControlToValidate="txt_con_pass">*</asp:RequiredFieldValidator>
                                                                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_new_pass"
                                                                        Display="Dynamic" ControlToValidate="txt_con_pass" ErrorMessage="New Password and Confirm Password must be same"></asp:CompareValidator>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                        InvalidChars="<,>" TargetControlID="txt_con_pass" FilterMode="InvalidChars">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" valign="top" height="10" colspan="2"></td>
                                                            </tr>
                                                            <tr>
                                                                <td></td>
                                                                <td>
                                                                    <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit"
                                                                   OnClick="btn_submit_Click" OnClientClick="return SubmitsEncry();" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                            <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <!--#include file="inc/footer.asp" -->
        </div>
    </form>
</body>
</html>
