<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="change_password.aspx.cs"
    Inherits="control_change_password" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script>
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txt_old_pass.value);
            var npswd = sha512(document.forms[0].ContentPlaceHolder1_txt_new_pass.value);
            var cpswd = sha512(document.forms[0].ContentPlaceHolder1_txt_con_pass.value);
            var hash = sha512(seed + pswd);

            document.forms[0].ContentPlaceHolder1_txt_old_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txt_old_pass.value = 'Pa$$w0rdOld';
            document.forms[0].ContentPlaceHolder1_HDOldPassword.value = pswd;

            document.forms[0].ContentPlaceHolder1_txt_new_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txt_new_pass.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_HDNewPassword.value = npswd;

            document.forms[0].ContentPlaceHolder1_txt_con_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txt_con_pass.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_HDConfirmPassword.value = cpswd;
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
            else if (txtNewPassword != txtConfirmPassword) {
                alert('New Password and Confirm Password must be same');
                return false;
            }
            else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                alert('Enter a valid New Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                return false;
            }
            else if (!txtConfirmPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                alert('Enter a valid Confirm Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                return false;
            }
            else {
                sha512auth();
                return true;
            }
        }
    </script>

    <div id="main-content-inner" style="padding: 50px 0">
        <div class="errors" align="center" id="diverror" runat="server" visible="false">
            <div class="errors_inner" style="background-position: 10px center;">
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td style="color: #f00;" align="left">Password is Case Sensitive.<br />
                            Password must be between 8 to 10 characters.<br />
                            Password must be a combination of alphabets and numbers.<br />
                            Password must not contain any special characters.<br />
                        </td>
                    </tr>
                </table>
            </div>
        </div>

        <div class="batterlogs">
            <h3>
                <asp:Label ID="lbl_message" runat="server" Text="पासवर्ड परिवर्तन / Change Password"></asp:Label></h3>
            <div class="holdlogsin">
                <ul>
                    <li>
                        <label>पुराना पासवर्ड / Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_old_pass" runat="server" ValidationGroup="submit"  onkeypress="validateKeypressCustom();" class="input_field" placeholder="पुराना पासवर्ड / Old Password" TextMode="Password"></asp:TextBox>
                        <asp:HiddenField ID="HDOldPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="submit" runat="server" Display="Dynamic" ErrorMessage="Please enter old password"
                            ControlToValidate="txt_old_pass">*</asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label>नया पासवर्ड / New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_new_pass"  ValidationGroup="submit" runat="server" onkeypress="validateKeypressCustom();" class="input_field" placeholder="नया पासवर्ड / New Password" TextMode="Password"></asp:TextBox>
                        <asp:HiddenField ID="HDNewPassword" runat="server" />

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="submit" runat="server" Display="Dynamic" ErrorMessage="Please enter new password"
                            ControlToValidate="txt_new_pass">*</asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator EnableClientScript="true" ID="RegularExpressionValidator2" runat="server" Display="Dynamic"
                            ControlToValidate="txt_new_pass" ValidationGroup="submit" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>

                        <asp:CompareValidator ID="CompareValidator1" ValidationGroup="submit" runat="server" ControlToCompare="txt_new_pass" Display="Dynamic"
                            ControlToValidate="txt_old_pass"
                            ErrorMessage="please enter new password is different than old password"
                            Operator="NotEqual">*</asp:CompareValidator>
                    </li>
                    <li>
                        <label>पासवर्ड की पृष्टि करे  / Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_con_pass" runat="server"  ValidationGroup="submit" onkeypress="validateKeypressCustom();" class="input_field" placeholder="पासवर्ड की पृष्टि करे / Confirm Password" TextMode="Password"></asp:TextBox>
                        <asp:HiddenField ID="HDConfirmPassword" runat="server" />

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="submit" runat="server" Display="Dynamic" ErrorMessage="Please enter confirm password"
                            ControlToValidate="txt_con_pass">*</asp:RequiredFieldValidator>

                        <asp:RegularExpressionValidator EnableClientScript="true" ValidationGroup="submit" ID="RegularExpressionValidator1" runat="server" Display="Dynamic"
                            ControlToValidate="txt_con_pass" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>

                        <asp:CompareValidator ID="CompareValidator2" runat="server" ValidationGroup="submit" ControlToCompare="txt_new_pass" Display="Dynamic"
                            ControlToValidate="txt_con_pass" ErrorMessage="New Password and Confirm Password must be same" >*</asp:CompareValidator>

                    </li>

                    <li class="submtbtn">
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="जमा करे / Submit" ValidationGroup="submit" OnClientClick="return SubmitsEncry();" OnClick="btn_submit_Click" align="right" />
                        <br />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />
                    </li>

                </ul>
            </div>
        </div>
    </div>
</asp:Content>
