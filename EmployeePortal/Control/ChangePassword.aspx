<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="EmployeePortal_Control_ChangePassword" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
            document.forms[0].ContentPlaceHolder1_hdtxt_old_Password.value = pswd;

            document.forms[0].ContentPlaceHolder1_txt_new_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txt_new_pass.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_hdtxt_new_Password.value = npswd;

            document.forms[0].ContentPlaceHolder1_txt_con_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txt_con_pass.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value = cpswd; txt_con_pass
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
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
        <div align="center">
            <asp:Label ID="lbl_message" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            <br />
            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
        </div>
        <div class="batterlogs">
            <h3>
                <asp:Label ID="lbl_password" runat="server" Text="पासवर्ड परिवर्तन / Change Password"></asp:Label></h3>
            <div class="holdlogsin">
                <ul>
                    <li>
                        <label>Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_old_pass" runat="server" onkeypress="validateKeypressCustom();" class="input_field" placeholder="Old Password" onpaste="return fasle" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter old password"
                            ControlToValidate="txt_old_pass" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                            InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                        </cc1:FilteredTextBoxExtender>
                        <asp:HiddenField runat="server" ID="hdtxt_old_Password" />
                    </li>
                    <li>
                        <label>New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_new_pass" runat="server" onkeypress="validateKeypressCustom();" class="input_field" placeholder="New Password" TextMode="Password" onpaste="return fasle"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter new password"
                            ControlToValidate="txt_new_pass" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txt_old_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="please enter new password is different than old password" Operator="NotEqual"
                            Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_new_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"
                            ErrorMessage="Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true">
                        </asp:RegularExpressionValidator>
                        <asp:HiddenField runat="server" ID="hdtxt_new_Password" />
                    </li>
                    <li>
                        <label>Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_con_pass" runat="server" onkeypress="validateKeypressCustom();" class="input_field" placeholder="Confirm Password" TextMode="Password" onpaste="return fasle"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter confirm password"
                            ControlToValidate="txt_con_pass" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txt_con_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="New Password and Confirm Password must be same" Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_con_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"
                            ErrorMessage="Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true"></asp:RegularExpressionValidator>
                        <asp:HiddenField runat="server" ID="txt_confirm_Password" />
                    </li>
                    <li class="submtbtn">
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click" align="right" OnClientClick="return SubmitsEncry();" />
                        <br />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />
                    </li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>