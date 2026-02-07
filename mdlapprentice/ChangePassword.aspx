<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" MasterPageFile="~/MDLApprentice/User.master" Inherits="MDLJobPortal2016_ChangePassword" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
        //For full source code, visit http://www.dynamicdrive.com
        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script src="js/jquery.fancybox.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
   <!-- <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script> -->
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
     <script language="JavaScript" type="text/javascript" src="/js/sha512.min.js">  </script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txt_old_Password.value);
            var npswd = sha512(document.forms[0].ContentPlaceHolder1_txt_new_Password.value);
            var cpswd = sha512(document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value);
            var hash = sha512(seed + pswd);

            document.forms[0].ContentPlaceHolder1_txt_old_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_old_Password.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_hdtxt_old_Password.value = pswd;

            document.forms[0].ContentPlaceHolder1_txt_new_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_new_Password.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_hdtxt_new_Password.value = npswd;

            document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value = '';
            document.forms[0].ContentPlaceHolder1_txt_confirm_Password.value = 'Pa$$w0rd';
            document.forms[0].ContentPlaceHolder1_hdtxt_confirm_Password.value = cpswd;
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
             else if (!txtNewPassword.match(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$/)) {
                 alert('Enter a valid Confirm Password. Password must be 8-20 characters and must be alphanumeric and atleast 1 special character.');
                 return false;
             }
             else {
                 sha512auth();
             }
         }
     </script>

    <title>Edit Profile::Job Application Status:: Job Portal :: Mazagon Dock Limited</title>
    <div id="main-content-inner">
        <div class="title-grid">
            Change Password
        </div>
        <div class="batterlogs">
            <div class="holdlogsin">
                <ul>
                    <li>
                        <div id="msgError" runat="server">
                            <asp:Label ID="lbl_message" runat="server"></asp:Label>
                        </div>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_old_Password">पुराना पासवर्ड / Old Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_old_Password" onkeypress="validateKeypressCustom();" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator1" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                        <asp:HiddenField  ID="hdtxt_old_Password" runat="server"/>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_old_Password" class="errorSpan" ErrorMessage="Enter Old Password"></asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_new_Password">नया पासवर्ड / New Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_new_Password" onkeypress="validateKeypressCustom();" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator2  ContentPlaceHolder1_RegularExpressionValidator3" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                        <asp:HiddenField ID="hdtxt_new_Password"  runat="server"/>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" EnableClientScript="true" ControlToValidate="txt_new_Password" Display="Dynamic" class="errorSpan" ErrorMessage="Enter New Password"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator Display="Dynamic" EnableClientScript="true" ControlToValidate="txt_new_Password" ID="RegularExpressionValidator3" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" class="errorSpan" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>
                    </li>
                    <li>
                        <label for="ContentPlaceHolder1_txt_confirm_Password">पासवर्ड की पृष्टि करे  / Confirm Password</label>
                        <i class="fa fa-key" aria-hidden="true"></i>
                        <asp:TextBox ID="txt_confirm_Password" onkeypress="validateKeypressCustom();" aria-describedby="ContentPlaceHolder1_txt_confirm_Password ContentPlaceHolder1_RegularExpressionValidator1 ContentPlaceHolder1_RequiredFieldValidator3 ContentPlaceHolder1_RegularExpressionValidator1" TextMode="Password" MaxLength="10" runat="server"></asp:TextBox>
                        <asp:HiddenField  ID="hdtxt_confirm_Password" runat="server"/>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" EnableClientScript="true" runat="server" Display="Dynamic" ControlToValidate="txt_confirm_Password" class="errorSpan" ErrorMessage="Enter Confirm Paasword"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" EnableClientScript="true" ControlToCompare="txt_new_Password" ControlToValidate="txt_confirm_Password" class="errorSpan" ErrorMessage="Confirm Password must be same" Display="Dynamic"></asp:CompareValidator>
                        <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_confirm_Password" ID="RegularExpressionValidator1" ValidationExpression="^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{6,10}$" runat="server" class="errorSpan" ErrorMessage="Minimum 6 and maximum 10 characters Atleast 1 Alphabet,1 special character and 1 Number required."></asp:RegularExpressionValidator>
                    </li>
                    <li class="submtbtn" style="text-align: center;">
                        <br />
                        <asp:Button ID="btn_ChangePassword" OnClick="btn_ChangePassword_Click" runat="server" Text="Submit" OnClientClick="return SubmitsEncry();" />
                    </li>
                </ul>
            </div>
        </div>
        <br />
        <br />
        <br />
        <br />
        <br />
    </div>
    <%--  <script type="text/javascript">
          $(document).ready(function () {
              $("#ContentPlaceHolder1_txt_old_Password").change(function () {
                  var pass = $('#ContentPlaceHolder1_txt_old_Password').val();
                  
                  $.ajax({
                      async: false,
                      type: "POST",
                      url: "ChangePassword.aspx/GetHashedOnly",
                      data: JSON.stringify({ 'p': pass }),
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (response) {
                          $('#ContentPlaceHolder1_hdtxt_old_Password').val(response.d);
                          //$('#ContentPlaceHolder1_txt_old_Password').val(response.d);
                      }
                  });
              })

              //Get SHA512 Value from Helper Class - Ankit 16.05.2023
              $("#ContentPlaceHolder1_txt_new_Password").change(function () {
                  var pass = $('#ContentPlaceHolder1_txt_new_Password').val();

                  $.ajax({
                      async: false,
                      type: "POST",
                      url: "ChangePassword.aspx/GetHashedOnly",
                      data: JSON.stringify({ 'p': pass }),
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (response) {
                          $('#ContentPlaceHolder1_hdtxt_new_Password').val(response.d);
                         // $('#ContentPlaceHolder1_txt_new_Password').val(response.d);


                      }
                  });
              })

              //Get SHA512 Value from Helper Class - Ankit 16.05.2023
              $("#ContentPlaceHolder1_txt_confirm_Password").change(function () {
                  var pass = $('#ContentPlaceHolder1_txt_confirm_Password').val();

                  $.ajax({
                      async: false,
                      type: "POST",
                      url: "ChangePassword.aspx/GetHashedOnly",
                      data: JSON.stringify({ 'p': pass }),
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (response) {
                          $('#ContentPlaceHolder1_hdtxt_confirm_Password').val(response.d);
                         // $('#ContentPlaceHolder1_txt_confirm_Password').val(response.d);

                          //if ($('#ContentPlaceHolder1_txt_new_Password').val() == $('#ContentPlaceHolder1_txt_confirm_Password').val()) {

                          //}
                      }
                  });
              })
          });
      </script>--%>
</asp:Content>

