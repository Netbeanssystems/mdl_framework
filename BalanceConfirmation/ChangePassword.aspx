<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/User.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="BalanceConfirmation_ChangePassword" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script> 
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_old_Password.value);
            var npswd = sha512(document.forms[0].txt_new_Password.value);
            var cpswd = sha512(document.forms[0].txt_confirm_Password.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txt_old_Password.value = '';
            document.forms[0].txt_old_Password.value = 'Pa$$w0rd';
            document.forms[0].HDOldPassword.value = pswd;

            document.forms[0].txt_new_Password.value = '';
            document.forms[0].txt_new_Password.value = 'Pa$$w0rd';
            document.forms[0].HDNewPassword.value = npswd;

            document.forms[0].txt_confirm_Password.value = '';
            document.forms[0].txt_confirm_Password.value = 'Pa$$w0rd';
            document.forms[0].HDConfirmPassword.value = cpswd;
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
             else if (txtNewPassword != txtConfirmPassword) {                 alert('New Password and Confirm Password must be same');                 return false;             }             else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {                 alert('Enter a valid New Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');                 return false;             }             else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {                 alert('Enter a valid Confirm Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');                 return false;             }
             else {
                 sha512auth();
             }
         }
     </script>
<div id="main-content-inner" style="padding: 0px 0">
<%--<div class="title-grid">
</div>--%>
<br />    
<br />    

<div class="batterlogs">
     <h3><asp:Label ID="Label1" runat="server" Text="Change Password"></asp:Label></h3>
    <div class="holdlogsin">
                    <ul>
                    <li>
                        <div id="msgError" runat="server"><asp:Label ID="lbl_message" runat="server"></asp:Label></div>
                    </li>
                        <li>
                            <label>पुराना पासवर्ड / Old Password</label>
                            <i class="fa fa-key" aria-hidden="true"></i>
                            <asp:TextBox ID="txt_old_Password" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_old_Password" ErrorMessage="Enter Old Password"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>नया पासवर्ड / New Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_new_Password" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_new_Password" Display="Dynamic" ErrorMessage="Enter New Password"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_new_Password" ID="RegularExpressionValidator3" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>

                        </li>
                        <li>
                            <label>पासवर्ड की पृष्टि करे  / Confirm Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_confirm_Password" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>

                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic" ControlToValidate="txt_confirm_Password" ErrorMessage="Enter Confirm Paasword"></asp:RequiredFieldValidator>
                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_Password" ControlToValidate="txt_confirm_Password" ErrorMessage="Confirm Password must be same" Display="Dynamic"></asp:CompareValidator>
                <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_confirm_Password" ID="RegularExpressionValidator1" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>

                        </li>
                       
                        <li class="submtbtn">
                            <asp:Button ID="btn_ChangePassword" OnClick="btn_ChangePassword_Click" OnClientClick="return SubmitsEncry();" runat="server" Text="Submit" />
                        </li>
                        
                    </ul>
                </div>
                </div>
                <br><br><br><br><br>


</asp:Content>


