<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" ValidateRequest="false"
    CodeFile="change_password.aspx.cs" Inherits="control_change_password" Title="Change Password :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Change Password :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>



        <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script> 
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" type="text/javascript"></script>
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



    <script type="text/javascript">
        $(document).ready(function(e) {
            $("#btn_submit").click(function(e) {

                var i = 0;
                $("#form1 input[type=text]").each(function() {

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

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

    <!-- according menu -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div>
        <div id="main-content">
<br><br><br><br>
            <div class="batterlogs">
             <div class="holdlogsin">
                    <ul>
                    <li>
                        <div class="valid_box" runat="server" id="success" visible="false" style="width: 80%;">
                                <asp:Label ID="lbl_success" runat="server"></asp:Label>
                        </div>
                        <div class="error_box" runat="server" id="error" visible="false" style="width: 80%;">
                            <asp:Label ID="lbl_error" runat="server"></asp:Label>
                        </div>
                    </li>
                 
                    <li>
                        <asp:Label ID="lbl_message" runat="server" Text="Change Password" ForeColor="#ffffff"></asp:Label>
                    </li>
                        <li>
                            <label> Old Password</label>
                            <i class="fa fa-key" aria-hidden="true"></i>
                            <asp:TextBox ID="txt_old_pass" onkeypress="validateKeypressCustom();" runat="server" class="width150" TextMode="Password"
                                                                    MaxLength="20"></asp:TextBox>
                              <asp:HiddenField ID="HDOldPassword" runat="server" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic"
                                                                    ErrorMessage="Please enter old password" ControlToValidate="txt_old_pass">*</asp:RequiredFieldValidator>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                    InvalidChars="<,>" TargetControlID="txt_old_pass" FilterMode="InvalidChars">
                                                                </cc1:FilteredTextBoxExtender>
                        </li>
                        <li>
                            <label> New Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i><asp:TextBox ID="txt_new_pass" onkeypress="validateKeypressCustom();" runat="server" class="width150" TextMode="Password"
                                                                    MaxLength="20"></asp:TextBox>
                             <asp:HiddenField ID="HDNewPassword" runat="server" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" Display="Dynamic"
                                                                    ErrorMessage="Please enter new password" ControlToValidate="txt_new_pass">*</asp:RequiredFieldValidator>
                                                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_new_pass"
                                                                    Display="Dynamic" ControlToValidate="txt_old_pass" ErrorMessage="Old Password and new password must be different."
                                                                    Operator="NotEqual"></asp:CompareValidator>
                                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic"
                                                                    ControlToValidate="txt_new_pass" ErrorMessage="New Password Length must be 8-20 characters and must be alphanumeric."
                                                                    ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,15}$"></asp:RegularExpressionValidator>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                    InvalidChars="<,>" TargetControlID="txt_new_pass" FilterMode="InvalidChars">
                                                                </cc1:FilteredTextBoxExtender>

                      

                        </li>
                        <li>
                            <label> Confirm Password</label>
                             <i class="fa fa-key" aria-hidden="true"></i>
                            <asp:TextBox ID="txt_con_pass" onkeypress="validateKeypressCustom();" runat="server" class="width150" TextMode="Password"
                                                                    MaxLength="20"></asp:TextBox>
                             <asp:HiddenField ID="HDConfirmPassword" runat="server" />
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic"
                                                                    ErrorMessage="Please enter confirm password" ControlToValidate="txt_con_pass">*</asp:RequiredFieldValidator>
                                                                <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_new_pass"
                                                                    Display="Dynamic" ControlToValidate="txt_con_pass" ErrorMessage="New Password and Confirm Password must be same">*</asp:CompareValidator>
                                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                                    InvalidChars="<,>" TargetControlID="txt_con_pass" FilterMode="InvalidChars">
                                                                </cc1:FilteredTextBoxExtender>
                                                    <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_con_pass" ID="RegularExpressionValidator2"  ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,15}$" runat="server" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>

                        </li>
                       
                        <li class="submtbtn">
                            <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" align="right"
                                                                    OnClick="btn_submit_Click" OnClientClick="return SubmitsEncry();"/>
                        </li>
                        <li>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ShowSummary="False" />
                        </li>
                    </ul>
                </div>
                </div>
                <br><br><br><br>
        </div>
    </div>
</asp:Content>
