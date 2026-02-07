<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="OnlinePortal_ChangePassword" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txt_old_Password.value);
            var npswd = sha512(document.forms[0].ContentPlaceHolder1_txt_new_Password.value);
            var cpswd = sha512(document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value);
            var hash = sha512(seed + pswd);

            document.forms[0].ContentPlaceHolder1_txt_old_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_old_Password.value = 'Pa$$w0rdOld';
            document.forms[0].ContentPlaceHolder1_HDOldPassword.value = pswd;

            document.forms[0].ContentPlaceHolder1_txt_new_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_new_Password.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_HDNewPassword.value = npswd;

            document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_HDConfirmPassword.value = cpswd;
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var txtOldPassword = document.getElementById("<%=txt_old_Password.ClientID %>").value.trim();
            var txtNewPassword = document.getElementById("<%=txt_new_Password.ClientID %>").value.trim();
            var txtConfirmPassword = document.getElementById("<%=txt_confirm_Password.ClientID %>").value.trim();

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

    <div id="main-content-inner" style="padding: 0px 0">
        <div class="title-grid">
            Change Password
        </div>
        <div>
            <label style="font-weight: bold; font-size: medium;">Note: Clear the browser history, in case you are not able to enter the text.</label>
            <br />
            <br />
        </div>
        <div class="batterlogs">
            <div class="holdlogsin">
                <ul>
                    <li>
                        <div id="msgError" runat="server">
                            <asp:Label ID="lbl_message" runat="server" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </div>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_old_Password" >पुराना पासवर्ड / Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_old_Password" TextMode="Password" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator1" onkeypress="validateKeypressCustom();" MaxLength="10" runat="server" autocomplete="off"></asp:TextBox>
                        <asp:HiddenField ID="HDOldPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1"  runat="server" ControlToValidate="txt_old_Password" class="errorSpan" ErrorMessage="Enter Old Password" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_new_Password">नया पासवर्ड / New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_new_Password" TextMode="Password" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator1 ContentPlaceHolder1_RegularExpressionValidator2" onkeypress="validateKeypressCustom();" MaxLength="10" runat="server" autocomplete="off"></asp:TextBox>
                        <asp:HiddenField ID="HDNewPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_new_Password" Display="Dynamic" class="errorSpan" ErrorMessage="Enter New Password" ValidationGroup="submit"></asp:RequiredFieldValidator>
                        
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Display="Dynamic"
                            ControlToValidate="txt_new_Password" class="errorSpan" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_confirm_Password">पासवर्ड की पृष्टि करे  / Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_confirm_Password" TextMode="Password" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator3 ContentPlaceHolder1_CompareValidator1 ContentPlaceHolder1_RequiredFieldValidator3" onkeypress="validateKeypressCustom();" MaxLength="10" runat="server" autocomplete="off"></asp:TextBox>
                        <asp:HiddenField ID="HDConfirmPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txt_confirm_Password" class="errorSpan" ErrorMessage="Enter Confirm Paasword" ValidationGroup="submit"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_Password" ControlToValidate="txt_confirm_Password" class="errorSpan" ErrorMessage="Confirm Password must be same" Display="Dynamic"></asp:CompareValidator>
                        
                         <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic"
                            ControlToValidate="txt_confirm_Password" class="errorSpan" ErrorMessage="Confirm Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character."
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,20}$"></asp:RegularExpressionValidator>
                    </li>

                    <li class="submtbtn">
                        <asp:Button ID="btn_ChangePassword" OnClientClick="return SubmitsEncry();" OnClick="btn_ChangePassword_Click" runat="server" Text="Submit" ValidationGroup="submit" />
                    </li>
                    <li>
                        <label>Note : Password Length must be 8-20 characters and must be alphanumeric and atleast 1 special character.</label>
                    </li>
                </ul>
            </div>
        </div>
        <br>
        <br>
        <br>
        <br>
        <br>
</asp:Content>