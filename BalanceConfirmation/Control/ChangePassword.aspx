<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="BalanceConfirmation_Control_ChangePassword" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

     <script type="text/javascript" src="../js/jquery.min.js"></script>
        <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script> 
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txt_old_pass.value);
            var npswd = sha512(document.forms[0].ContentPlaceHolder1_txt_new_pass.value);
            var cpswd = sha512(document.forms[0].ContentPlaceHolder1_txt_con_pass.value);
            var hash = sha512(seed + pswd);

            document.forms[0].ContentPlaceHolder1_txt_old_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txt_old_pass.value = 'Pa$$w0rd';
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
              else if (txtNewPassword != txtConfirmPassword) {                  alert('New Password and Confirm Password must be same');                  return false;              }              else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {                  alert('Enter a valid New Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');                  return false;              }              else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {                  alert('Enter a valid Confirm Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');                  return false;              }
              else {
                  sha512auth();
              }
          }
      </script>
<%--    <script type="text/javascript" src="js/jquery.min.js"></script>--%>
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div id="main-content-inner" style="padding: 50px 0">
        <div class="batterlogs">
            <h3>
                <asp:Label ID="lbl_message" runat="server" Text="Change Password"></asp:Label></h3>
            <div class="holdlogsin">
                <ul>
                    <li>
                        <label>Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox onkeypress="validateKeypressCustom();" ID="txt_old_pass" autocomplete="off" runat="server" class="input_field" placeholder="Old Password" TextMode="Password"></asp:TextBox>
                         <asp:HiddenField ID="HDOldPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter old password"
                            ControlToValidate="txt_old_pass" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                            InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                        </cc1:FilteredTextBoxExtender>
                    </li>
                    <li>
                        <label>New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox onkeypress="validateKeypressCustom();" ID="txt_new_pass" autocomplete="off" runat="server" class="input_field" placeholder="नया पासवर्ड / New Password" TextMode="Password"></asp:TextBox>
                         <asp:HiddenField ID="HDNewPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please enter new password"
                            ControlToValidate="txt_new_pass" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToValidate="txt_old_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="please enter new password is different than old password" Operator="NotEqual"
                            Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_new_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$"
                            ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true">
                        </asp:RegularExpressionValidator>
                    </li>
                    <li>
                        <label>Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox onkeypress="validateKeypressCustom();" ID="txt_con_pass" autocomplete="off" runat="server" class="input_field" placeholder="Confirm Password" TextMode="Password"></asp:TextBox>
                          <asp:HiddenField ID="HDConfirmPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter confirm password"
                            ControlToValidate="txt_con_pass" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToValidate="txt_con_pass" ControlToCompare="txt_new_pass"
                            ErrorMessage="New Password and Confirm Password must be same" Display="Dynamic" SetFocusOnError="true">*</asp:CompareValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_con_pass"
                            ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$"
                            ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."
                            Display="Dynamic" SetFocusOnError="true"></asp:RegularExpressionValidator>
                    </li>
                    <li class="submtbtn">
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="जमा करे / Submit" OnClientClick="return SubmitsEncry();" OnClick="btn_submit_Click" align="right" />
                        <br />
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" />
                    </li>
                </ul>
            </div>
        </div>
    </div>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
     <script type="text/javascript">
            $(document).ready(function () {
                //Get SHA512 Value from Helper Class - Ankit 16.05.2023
                $("#ContentPlaceHolder1_txt_old_pass").change(function () {
                    var pass = $('#ContentPlaceHolder1_txt_old_pass').val();

                    $.ajax({
                        async: false,
                        type: "POST",
                        url: "ChangePassword.aspx/GetHashedOnly",
                        data: JSON.stringify({ 'p': pass }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            $('#ContentPlaceHolder1_HDOldPassword').val(response.d);
                            //$('#ContentPlaceHolder1_txt_old_Password').val(response.d);
                        }
                    });
                })

                //Get SHA512 Value from Helper Class - Ankit 16.05.2023
                $("#ContentPlaceHolder1_txt_new_pass").change(function () {
                    var pass = $('#ContentPlaceHolder1_txt_new_pass').val();

                    $.ajax({
                        async: false,
                        type: "POST",
                        url: "ChangePassword.aspx/GetHashedOnly",
                        data: JSON.stringify({ 'p': pass }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            $('#ContentPlaceHolder1_HDNewPassword').val(response.d);
                            //$('#ContentPlaceHolder1_txt_new_Password').val(response.d);


                        }
                    });
                })

                //Get SHA512 Value from Helper Class - Ankit 16.05.2023
                $("#ContentPlaceHolder1_txt_con_pass").change(function () {
                    var pass = $('#ContentPlaceHolder1_txt_con_pass').val();

                    $.ajax({
                        async: false,
                        type: "POST",
                        url: "ChangePassword.aspx/GetHashedOnly",
                        data: JSON.stringify({ 'p': pass }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            $('#ContentPlaceHolder1_HDConfirmPassword').val(response.d);
                            //$('#ContentPlaceHolder1_txt_confirm_Password').val(response.d);

                            //if ($('#ContentPlaceHolder1_txt_new_Password').val() == $('#ContentPlaceHolder1_txt_confirm_Password').val()) {

                            //}
                        }
                    });
                })
            });
     </script>
</asp:Content>

