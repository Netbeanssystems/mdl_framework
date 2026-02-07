<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true" CodeFile="Change_Password.aspx.cs" Inherits="EmployeePortal_Change_Password" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>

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
            document.forms[0].ContentPlaceHolder1_hdtxt_confirm_Password.value = cpswd;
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
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <div id="main-content-inner" style="padding: 50px 0">

        <div class="batterlogs">
            <h2>
                <asp:HiddenField ID="hdtxt_confirm_Password" runat="server" />
                <asp:HiddenField ID="hdtxt_old_Password" runat="server" />
                <asp:HiddenField ID="hdtxt_new_Password" runat="server" />
                <asp:Label ID="lbl_password" runat="server" Text="Change Password"></asp:Label></h2>
            <div align="center">
                <asp:Label ID="lbl_message" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <div>
                <div style="padding-bottom: 30px; font-size: 12px; font-style: italic; text-align: justify"><strong>Note:</strong> Password should be Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required.</div>
                <ul>
                    <li>
                        <label for="ContentPlaceHolder1_txt_old_pass"><b>Old Password </b><span> *</span></label>
                        <asp:TextBox ID="txt_old_pass" runat="server" onkeypress="validateKeypressCustom();" placeholder="Old Password" TextMode="Password" autocomplete="off" aria-describedby="RequiredFieldValidator1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please Enter old password"
                            ControlToValidate="txt_old_pass" Display="Dynamic" SetFocusOnError="true" aria-live="polite"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                            InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                        </cc1:FilteredTextBoxExtender>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_new_pass"><b>New Password</b> <span> *</span></label>
                        <asp:TextBox ID="txt_new_pass" runat="server" onkeypress="validateKeypressCustom();" placeholder="New Password" TextMode="Password" AutoCompleteType="Disabled" aria-describedby="RequiredFieldValidator3 CompareValidator1 RegularExpressionValidator3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter new password"
                            ControlToValidate="txt_new_pass" Display="Dynamic" SetFocusOnError="true" aria-live="polite"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txt_old_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="please enter new password is different than old password" Operator="NotEqual"
                            Display="Dynamic" SetFocusOnError="true" aria-live="polite">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_new_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"
                            ErrorMessage="Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true" aria-live="polite">
                        </asp:RegularExpressionValidator>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_con_pass"><b>Confirm Password </b><span> *</span></label>
                        <asp:TextBox ID="txt_con_pass" runat="server" onkeypress="validateKeypressCustom();" placeholder="Confirm Password" TextMode="Password" AutoCompleteType="Disabled" aria-describedby="RequiredFieldValidator2 CompareValidator2 RegularExpressionValidator1"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter confirm password"
                            ControlToValidate="txt_con_pass" Display="Dynamic" SetFocusOnError="true" aria-live="polite"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txt_con_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="New Password and Confirm Password must be same" Display="Dynamic" SetFocusOnError="true" aria-live="polite">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_con_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"
                            ErrorMessage="Minimum 8 and maximum 20 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true" aria-live="polite"></asp:RegularExpressionValidator>
                    </li>
                    <li class="submtbtn">
                        <asp:Button ID="btn_change" runat="server" Text="Submit" align="right" OnClientClick="return SubmitsEncry(); " OnClick="btn_change_Click" />
                        <br />
                    </li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>