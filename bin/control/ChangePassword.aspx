<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true"
    CodeFile="ChangePassword.aspx.cs" Inherits="control_ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
      <script type="text/javascript" src="../js/aes.js"></script>
      <script type="text/javascript">

        function SubmitsEncry() {

            debugger;
            var txtOldPassword = document.getElementById("<%=txtOldPassword.ClientID %>").value.trim();
            var txtNewPassword = document.getElementById("<%=txtNewPassword.ClientID %>").value.trim();
            var txtConfirmPassword = document.getElementById("<%=txtConfirmPassword.ClientID %>").value.trim();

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
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');

                var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtOldPassword), key,
                {
                    keySize: 128 / 8,
                    iv: iv,
                    mode: CryptoJS.mode.CBC,
                    padding: CryptoJS.pad.Pkcs7
                });

                document.getElementById("<%=HDOldPassword.ClientID %>").value = encryptedlogin;

                var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtNewPassword), key,
                {
                    keySize: 128 / 8,
                    iv: iv,
                    mode: CryptoJS.mode.CBC,
                    padding: CryptoJS.pad.Pkcs7
                });

                document.getElementById("<%=HDNewPassword.ClientID %>").value = encryptedpassword;


                var encryptedconfirmpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtConfirmPassword), key,
                {
                    keySize: 128 / 8,
                    iv: iv,
                    mode: CryptoJS.mode.CBC,
                    padding: CryptoJS.pad.Pkcs7
                });

                document.getElementById("<%=HDConfirmPassword.ClientID %>").value = encryptedconfirmpassword;


                document.getElementById("<%=txtOldPassword.ClientID %>").value = encryptedlogin;
                document.getElementById("<%=txtNewPassword.ClientID %>").value = encryptedpassword;
                document.getElementById("<%=txtConfirmPassword.ClientID %>").value = encryptedconfirmpassword;


                alert('encrypted old password :' + encryptedlogin);
                alert('encrypted new password :' + encryptedpassword);
                alert('encrypted confirm password :' + encryptedconfirmpassword);




            }
    }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container_16">
        <div class="titlePage">
            <h2>
                Change Password
            </h2>
            <div class="clear">
            </div>
        </div>
        <div id="divSuccess" runat="server" visible="false" class="notification msgsuccess">
        </div>
        <div id="divError" runat="server" visible="false" class="notification msgerror">
        </div>
        <div class="valid_box" runat="server" id="success" visible="false">
            <asp:Label ID="lbl_success" runat="server"></asp:Label>
        </div>
        <div class="error_box" runat="server" id="error" visible="false">
            <asp:Label ID="lbl_error" runat="server"></asp:Label>
        </div>
        <div class="container formholder therootkeeper">
            <div class="fullview">
                <ul>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblOldPassword" runat="server" Text="Enter Old Password" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txtOldPassword" runat="server" TextMode="Password"></asp:TextBox>
                         <asp:HiddenField ID="HDOldPassword" runat="server" />
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtOldPassword"
                            ErrorMessage="Please Enter Old Password" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblNewPassword" runat="server" Text="Enter New Password" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"></asp:TextBox><br />
                        <asp:HiddenField ID="HDNewPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNewPassword"
                            ErrorMessage="Please Enter New Password" Display="Dynamic" SetFocusOnError="true"> </asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label class="formLabel hightadjuster" for="normal">
                            <asp:Label ID="lblConfirmPassword" runat="server" Text="Enter Confirm Password" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox><br />
                          <asp:HiddenField ID="HDConfirmPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtConfirmPassword"
                            ErrorMessage="Please Enter Confirm Password" Display="Dynamic" SetFocusOnError="true"> </asp:RequiredFieldValidator>
                    </li>
                    <li class="submit thsubtkppr">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit"  OnClientClick="return SubmitsEncry();" OnClick="btnSubmit_Click" />
                    </li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>
