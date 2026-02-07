<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true"
    CodeFile="ChangePassword.aspx.cs" Inherits="control_ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txtOldPassword.value);
            var npswd = sha512(document.forms[0].ContentPlaceHolder1_txtNewPassword.value);
            var cpswd = sha512(document.forms[0].ContentPlaceHolder1_txtConfirmPassword.value);
            var hash = sha512(seed + pswd);

            document.forms[0].ContentPlaceHolder1_txtOldPassword.value = '';
            document.forms[0].ContentPlaceHolder1_txtOldPassword.value = pswd;
            document.forms[0].ContentPlaceHolder1_HDOldPassword.value = pswd;

            document.forms[0].ContentPlaceHolder1_txtNewPassword.value = '';
            document.forms[0].ContentPlaceHolder1_txtNewPassword.value = npswd;
            document.forms[0].ContentPlaceHolder1_HDNewPassword.value = npswd;

            document.forms[0].ContentPlaceHolder1_txtConfirmPassword.value = '';
            document.forms[0].ContentPlaceHolder1_txtConfirmPassword.value = cpswd;
            document.forms[0].ContentPlaceHolder1_HDConfirmPassword.value = cpswd;
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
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
            else if (txtNewPassword != txtConfirmPassword) {
                alert('New Password and Confirm Password must be same');
                return false;
            }
            else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                alert('Enter a valid New Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                return false;
            }
            else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                alert('Enter a valid Confirm Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                return false;
            }
            else {
                sha512auth();
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container_16">
        <div class="titlePage">
            <h2>Change Password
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
                        <asp:TextBox ID="txtOldPassword" runat="server" MaxLength="64" autocomplete="off" onkeypress="validateKeypressCustom();" TextMode="Password"></asp:TextBox>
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
                        <asp:TextBox ID="txtNewPassword" MaxLength="64" autocomplete="off" onkeypress="validateKeypressCustom();" runat="server" TextMode="Password"></asp:TextBox><br />
                        <asp:HiddenField ID="HDNewPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNewPassword"
                            ErrorMessage="Please Enter New Password" Display="Dynamic" SetFocusOnError="true"> </asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label class="formLabel hightadjuster" for="normal">
                            <asp:Label ID="lblConfirmPassword" runat="server" Text="Enter Confirm Password" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txtConfirmPassword" MaxLength="64" autocomplete="off" onkeypress="validateKeypressCustom();" runat="server" TextMode="Password"></asp:TextBox><br />
                        <asp:HiddenField ID="HDConfirmPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtConfirmPassword"
                            ErrorMessage="Please Enter Confirm Password" Display="Dynamic" SetFocusOnError="true"> </asp:RequiredFieldValidator>
                    </li>
                    <li class="submit thsubtkppr">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClientClick="return SubmitsEncry();" OnClick="btnSubmit_Click" />
                    </li>
                </ul>
            </div>
        </div>
    </div>
</asp:Content>
