<%@ Page Language="C#" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Online Vendor Registration - Mazagon Dock Limited</title>
    
    <%--Added by akash--%>
	<link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />
    <link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>
    <style type="text/css">
        table#rbtn_DPSU_Vendor {
            width: 550px;
            display: inline-block;
            vertical-align: bottom;
        }

            table#rbtn_DPSU_Vendor tr td input {
                margin-right: 5px;
            }

            table#rbtn_DPSU_Vendor tr td label {
                min-width: 50px;
            }

        .batterlogs {
            width: 414px;
        }

        .GB_Window .close {
            opacity: 1 !important;
        }

        .div-Captcha {
            display: flex;
        }

        .cap-code-txt {
            margin-top: 10px;
        }

        input#ImageButton1 {
            margin: 0px 0px -12px 13px;
        }

        #ImageButton2 {
            margin: 0px 0px -13px 5px;
        }

        input#ImgbtnRefresh {
            margin: 0px 27px -11px 5px;
        }
    </style>

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_log_password.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txt_log_password.value = '';
            document.forms[0].txt_log_password.value = hash;

            document.forms[0].HD_encryptedtxt_log_password.value = '';
            document.forms[0].HD_encryptedtxt_log_password.value = hash;

            return true;
        }

        function sha512auth_Reg() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_Password.value);
            var hash = sha512(pswd);

            document.forms[0].txt_Password.value = '';
            document.forms[0].txt_Password.value = 'Pa$$w0rd';

            document.forms[0].HD_encryptedtxt_Password.value = '';
            document.forms[0].HD_encryptedtxt_Password.value = pswd;

            document.forms[0].txt_Confirm_Password.value = '';
            document.forms[0].txt_Confirm_Password.value = 'Pa$$w0rd';

            document.forms[0].HD_encryptedptxt_Confirm_Password.value = '';
            document.forms[0].HD_encryptedptxt_Confirm_Password.value = pswd;
            return true;
        }

        function sha512auth_ReNEW() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_re_password.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txt_re_password.value = '';
            document.forms[0].txt_re_password.value = hash;

            document.forms[0].HD_encryptedtxt_re_password.value = '';
            document.forms[0].HD_encryptedtxt_re_password.value = hash;
            return true;
        }
    </script>

    <script type="text/javascript">
        function SubmitsEncry() {
            var txt_Password = document.getElementById("<%=txt_Password.ClientID %>").value.trim();
            var txt_Confirm_Password = document.getElementById("<%=txt_Confirm_Password.ClientID %>").value.trim();

            if (txt_Password == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txt_Confirm_Password == "") {
                alert('Please enter Confrim Password');
                return false;
            }
            else if (txt_Password != txt_Confirm_Password) {
                alert('Password and Confirm password should be same');
                return false;
            }

            else {
                sha512auth_Reg();
            }
        }
    </script>
    <script type="text/javascript">
        function RenewEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txt_vendor_code = document.getElementById("<%=txt_vendor_code.ClientID %>").value.trim();
            var txt_re_username = document.getElementById("<%=txt_re_username.ClientID %>").value.trim();
            var txt_re_password = document.getElementById("<%=txt_re_password.ClientID %>").value.trim();
            var txtRenewalVerificationCode = document.getElementById("<%=txtRenewalVerificationCode.ClientID %>").value.trim();
            //
            if (txt_vendor_code == "") {
                alert('Please enter Vendor Code');
                return false;
            }
            else if (txt_re_username == "") {
                alert('Please enter Email ID');
                return false;
            }
            else if (txt_re_password == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txtRenewalVerificationCode == "") {
                alert('Please enter Verification Code');
                return false;
            }
            else if (txtRenewalVerificationCode != chaptcha) {
                alert("invalid chaptcha !");
                $("#txtUserName").val("");
                $("#txt_login_verify").val("");
                $("#txtPassword").val("");
                location.reload();
                return false;
            }
            else {
                var USER1 = $('#txt_re_username').val();
                $('#HD_encryptedtxt_re_username').val(USER1);
                sha512auth_ReNEW();
            }
        }
    </script>
    <script type="text/javascript">
        function SubmitsEncryLogin() {
            var txt_username = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txt_log_password = document.getElementById("<%=txt_log_password.ClientID %>").value.trim();
            var txtloginVerification = document.getElementById("<%=txtloginVerification.ClientID %>").value.trim();

            if (txt_username == "") {
                alert('Please enter Email ID');
                return false;
            }
            else if (txt_log_password == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txtloginVerification == "") {
                alert('Please enter Verification Code');
                return false;
            }
            else {
                var USER1 = $('#txt_username').val();
                $('#HD_encryptedtxt_username').val(USER1);
                sha512auth();
            }
        }
    </script>
    <script type="text/javascript">
        var GB_ROOT_DIR = "./greybox/";
    </script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_submit").click(function (e) {
                var i = 0;
                $("#form1 input[type=text]").each(function () {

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
    <script type="text/javascript">
        $(document).ready(function () {
            $("#txt_log_password").keydown(function (event) {
                // Allow only backspace and delete and tab              
                if (event.keyCode == 13) {
                    $("#btn_login").click();
                    $("#txt_log_password").focus();
                    event.preventDefault();
                }
            });
        });
    </script>
    <style type="text/css">
        .indextable label {
            display: block;
            margin-bottom: 5px;
        }

        .keepmeatthecent {
            text-align: center;
        }

        .indextable .notes_1 {
            padding: 4px 5px;
            line-height: 18px;
        }
    </style>
       <style>
           .message-box {
               padding: 0px 0px 23px 408px;
           }

           #header {
               border-bottom: 5px solid #35528e;
           }

           .inputform {
               height: 40px;
               max-width:300px!important;
               width: 100%;
               box-shadow: 0px 0px 8px 3px #00000014;
               color: #000000 !important;
           }

           .logimg {
               border-radius: 5px;
               height: 40px !important;
               box-shadow: 0px 0px 8px 3px #00000014;
           }

           .loginfirld {
               height: 35px;
               border-radius: 5px;
               box-shadow: 0px 0px 8px 3px #00000014;
           }


           .toplogo {
               border-bottom: 1px solid #eff3f6;
               padding: 10px 0;
           }

           #captcha input {
               background: src("../img/refress.png");
               
               margin: -40px 120px 10px;
               padding: 0;
               border: medium none;
               cursor: pointer;
               width: 15px;
           }

           .refbtn {
               height: 35px;
               width: 125px;
               margin-left: 35px;
               margin-top: -30px !important;
               box-shadow: 0px 0px 8px 3px #00000014;
               border: none
           }


           .container .toplogo .logo {
               margin: 0 auto;
               display: block;
           }
 
           .loginForm input {
               width: 100%;
               display: block;
               border: 1px solid #ddd;
               padding: 15px;
               border-radius: 5px;
           }

           .container .loginForm p {
               padding: 0;
               margin: 0;
           }

           .loginForm input::placeholder {
               color: #aaa9a9;
           }

           .captcha-section p img#imgCaptcha {
               width: 100%;
           }

           .container .btn .btnn {
               font-size: 16px;
               background-color: #35528e;
               color: #ffffff;
               margin: 0 auto;
               display: block;
               border: none;
               padding: 10px 40px;
               cursor: pointer;
               width: 100%;
               max-width: 400px !important;
               margin-left: -8px;
               border-radius: 20px;
           }

           .container .forgotPassword {
               color: #35528e;
               text-align: center;
               margin-top: 0px;
               padding-bottom: 22px;
           }

           .forgotPassword a {
               text-decoration: none;
               font-size: 12px;
               color: #35528f;
           }

           .captcha-section {
               display: flex;
               align-items: center; 
           }

               .captcha-section p {
                   max-width: 128px;
                   width: 100%;
                   border-radius: 5px;
               }

               .captcha-section input {
                   max-width: 120px;
                   padding: 17px;
                   border-radius: 5px;
               }

           .captchabtn {
               height: 20px;
               width: 20px !important;
               margin-top: -27px !important;
           }

           .fillcaptch {
               margin-top: -20px;
               display: inline-block;
               width: 126px;
               margin-left: 0px;
               height: 39px;
               border: none;
               box-shadow: 0px 0px 8px 5px #00000014;
               margin-top: 10px;
           }

           .btnsubmit {
               border: none;
               box-shadow: none !important;
           }


           @media (max-width: 480px) {
               .container.loginwrap {
                   padding: 0;
               }
           }
       </style>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="greybox/AJS.js"></script>
    <script type="text/javascript" src="greybox/AJS_fx.js"></script>
    <script type="text/javascript" src="greybox/gb_scripts.js"></script>
    <link href="greybox/gb_styles.css" rel="stylesheet" type="text/css" media="all" />
            <style type="text/css">
    .otp-overlay {
        display: none;
        position: fixed;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background: rgba(0,0,0,0.6);
        z-index: 99999;
        justify-content: center;
        align-items: center;
    }
    .otp-box {
        background: #fff;
        padding: 25px;
        width: 300px;
        border-radius: 8px;
        text-align: center;
    }
</style>
</head>
<body style="background-color: #ececec;">
   <!--#include file="inc/header.asp" -->
 <form id="form1" runat="server">
   <asp:ScriptManager ID="scp1" runat="server"></asp:ScriptManager>  
   <div class="mid-content contracts">
   <div id="main-content">
      <div id="main-content-inner">
         <div class="content-grid">
            <div class="note">
               <p>सहायता हेतु कृपया आपूर्तिकर्ता संबंध एवं पंजीकरण अनुभाग में संपर्क करें, दूरभाष सं: 022-23763057, 022-23763253/23740665</p>
               <p>For Help Please Contact at Supplier Relations & Registration Section, Ph.No.: 022-23763057 / 23763253 / 23740665</p>
               </div>
               <h1 class="title-grid">
               ऑनलाइन वेंडर पंजीकरण / Online Vendor Registration
               </h1>
               <br
            <div id="div_new" runat="server">
               <div class="sideform">
                 <div class="sidDiv" >
                     <strong>सभी स्थानों को भरना अनिवार्य है। / All fields are mandatory.</strong>
                  </div>
                  <div class="sidDiv" >
                     <strong> <b> NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</strong>
                  </div>
                 <div class="sidDiv" >
                     <h2 class="indextitle">
                        पंजीकरण /  Registration
                     </h2>
                  </div>
                 <div class="sidDiv" >
                     <div class="valid_box" runat="server" id="success" visible="false">
                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                     </div>
                     <div class="error_box" runat="server" id="error" visible="false">
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                     </div>
                  </div>
                 <div class="sidDiv" >
                     <div class="notes_1">
                        दस्तावेजी प्रमाण के अनुसार कंपनी का नाम / Company name as per the documentory proof.
                     </div>
                  </div>
                  <div class="sidDiv">
                     <label for="txt_company_name">कंपनी का नाम / Company Name</label>
                     <asp:TextBox ID="txt_company_name" runat="server" aria-describedby="rfv_txt_company_name" placeholder="Enter Company Name"  MaxLength="80"
                        tabindex="0"></asp:TextBox>

                       <asp:RegularExpressionValidator aria-label="Enter Company Name" Display="Dynamic"  ControlToValidate="txt_company_name" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[A-Za-z ]+$" style="font-size: 13px;" ValidationGroup="valid1" runat="server" ErrorMessage="Please enter a valid Credentials"></asp:RegularExpressionValidator>

                     <asp:RequiredFieldValidator ID="rfv_txt_company_name" style="font-size: 13px;"   Font-Bold="true" ForeColor="Red" runat="server" ValidationGroup="valid1"
                        ControlToValidate="txt_company_name" ErrorMessage="Enter Company Name"  aria-label="Enter Company Name">Enter Company Name</asp:RequiredFieldValidator>
                  </div>
                 <div class="sidDiv" >
                     <label for="ddl_Vendor_Type ">वेंडर का प्रकार / Vendor Type</label>
                     <asp:DropDownList ID="ddl_Vendor_Type" runat="server" aria-describedby="Req_ddl_Vendor_Type" CssClass="width326" AutoPostBack="True"    
                        OnSelectedIndexChanged="ddl_Vendor_Type_SelectedIndexChanged" tabindex="0"  aria-label="Enter Vendor Type">
                     </asp:DropDownList>
                     <asp:RequiredFieldValidator ID="Req_ddl_Vendor_Type" style="font-size: 13px;" Font-Bold="true" ForeColor="Red" runat="server" ValidationGroup="valid1"
                        ErrorMessage="Select Vendor Type"   InitialValue="0" ControlToValidate="ddl_Vendor_Type">Select Vendor Type</asp:RequiredFieldValidator>
                  </div>
                 <div class="sidDiv" >
                     <asp:UpdatePanel ID="updatepanel3" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                           <div id="div_Dpsu" runat="server" visible="false">
                              <label for="rbtn_DPSU_Vendor">New / DPSU / Renew Registered Vendor</label>
                              <asp:DropDownList ID="rbtn_DPSU_Vendor" runat="server" aria-describedby="rfv_rbtn_DPSU_Vendor"  aria-label="Enter New / DPSU / Renew Registered Vendor" >
                                 <asp:ListItem Value="Select" aria-selected="false" >Please Select</asp:ListItem>
                                 <asp:ListItem Value="New" aria-selected="false" >New</asp:ListItem>
                                 <asp:ListItem Value="DPSU" aria-selected="false">DPSU</asp:ListItem>
                                 <asp:ListItem Value="Renew Registered Vendor" aria-selected="false">Renew Registered Vendor</asp:ListItem>
                              </asp:DropDownList>
                              <asp:RequiredFieldValidator ID="rfv_rbtn_DPSU_Vendor" runat="server" ControlToValidate="rbtn_DPSU_Vendor" ValidationGroup="valid1"
                                 ErrorMessage="Select DPSU  Registered Vendor" >*</asp:RequiredFieldValidator>
                           </div>
                        </ContentTemplate>
                        <Triggers>
                           <asp:AsyncPostBackTrigger ControlID="ddl_Vendor_Type" EventName="SelectedIndexChanged" />
                        </Triggers>
                     </asp:UpdatePanel>
                  </div>
                 <div class="sidDiv" >
                     <label for="ddl_nature_of_Business">चुने / Nature of Business</label>
                     <asp:DropDownList ID="ddl_nature_of_Business" CssClass="width326" runat="server" aria-describedby="rfv_ddl_nature_of_Business"  aria-label="Enter Nature of Business" tabindex="0"></asp:DropDownList>
                     <asp:RequiredFieldValidator ID="rfv_ddl_nature_of_Business"  style="font-size: 13px;" aria-label=" Enter Nature of Business" Font-Bold="true" ForeColor="Red" runat="server" ValidationGroup="valid1"
                        ErrorMessage="Select Nature of Business" InitialValue="0" ControlToValidate="ddl_nature_of_Business">Select Nature of Business</asp:RequiredFieldValidator>
                  </div>
                 <div class="sidDiv" >
                     <asp:UpdatePanel ID="updatepanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                           <div id="tr_Industry_Type" runat="server" visible="false">
                              <label for="ddl_Industry_type">Type of Company</label>
                              <asp:DropDownList ID="ddl_Industry_type" runat="server" aria-describedby="Requiredddl_Industry_type" CssClass="width326" tabindex="0" aria-label="Enter Type of Company">
                              </asp:DropDownList>
                              <asp:RequiredFieldValidator ID="Requiredddl_Industry_type"   runat="server" ValidationGroup="valid1"
                                 ErrorMessage="Select Industry Type" InitialValue="0" ControlToValidate="ddl_Industry_type">*</asp:RequiredFieldValidator>
                           </div>
                        </ContentTemplate>
                        <Triggers>
                           <asp:AsyncPostBackTrigger ControlID="ddl_Vendor_Type" EventName="SelectedIndexChanged" />
                        </Triggers>
                     </asp:UpdatePanel>
                  </div>
                 <div class="sidDiv" >
                     <div class="notes_1">
                        लॉगइन आईडी के लिए ईमेल पता दें। उदाहरण: xyz[AT]company[DOT]in
                        <br />
                        (वैध ईमेल आईडी लिखने में ध्यान दें। यह सूचना गोपनीय रखी जाएगी। पंजीकरण के पश्चात लॉगइन आईडी में परिवर्तन नहीं किया जाएगा।) 
                        <br />
                        Enter email address for login id. eg:xyz[AT]company[DOT]in
                        <br />
                        (Care may be taken to enter valid e-mail ID. This information will be kept confidential.
                        The login ID cannot be modified once registered.)
                     </div>
                  </div>
                 <div class="sidDiv" >
                     <label for="txt_emailid">ईमेल आईडी / Email Id</label>
                     <asp:TextBox ID="txt_emailid" runat="server" MaxLength="64" tabindex="0" aria-describedby="Req_txt_emailid" aria-label="Enter Email Id" onpaste="return false"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="Req_txt_emailid" runat="server" ValidationGroup="valid1"
                        ControlToValidate="txt_emailid" style="font-size: 13px;" Font-Bold="true" ForeColor="Red" aria-label="Enter Email Id" ErrorMessage="Enter Email Id">Please enter a valid credentials</asp:RequiredFieldValidator>
                     <asp:RegularExpressionValidator ID="RegularExpressiontxt_emailid" runat="server" aria-label="Enter valid Email "
                        ControlToValidate="txt_emailid" ValidationGroup="valid1" ErrorMessage="Enter valid Email ID e.g. abc[AT]xyz[DOT]com"  Font-Bold="true" ForeColor="Red"
                        ValidationExpression="[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]{2,}@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z])?\.)+[a-zA-Z](?:[a-zA-Z]*[a-zA-Z])?">Please enter a valid Email ID</asp:RegularExpressionValidator>
                  </div>
                 <div class="sidDiv" >
                     <div class="notes_1">
                         <b>पासवर्ड निर्माण निर्देश:</b><br />
                       पासवर्ड कम से कम 8-15 अक्षरों की लंबाई का होना चाहिए और <br />
                       कम से कम एक अपरकेस और लोअरकेस अक्षरों का संयोजन होना चाहिए, और <br />
                       कम से कम एक संख्या (0-9) और कम से कम एक विशेष वर्ण ($, @, #, &) होना चाहिए |<br /><br />
                     
                         <b>Password Creation Instruction:</b><br />
                        Password should be of minimum 8-15 characters length and having combinations <br />
                        of atleast one Upper and lower case alphabet each, at least one number (0-9) and  <br />
                         atleast one special characters ($, @, #, &).
                        
                     </div>
                  </div>
                 <div class="sidDiv" >
                     <label for="txt_Password">पासवर्ड / Password</label>
                     <asp:TextBox ID="txt_Password" aria-label="Enter Password" onpaste="return false" onkeypress="validateKeypressCustom();" runat="server" CssClass="width200"
                        TextMode="Password" tabindex="0"></asp:TextBox>

                      <asp:RegularExpressionValidator ID="RegularExpressionValidator2"  style="font-size: 13px;" Font-Bold="true" ForeColor="Red"  runat="server" Display="Dynamic"
                                                                    ControlToValidate="txt_Password" aria-label="New Password Length must be 8-15 characters and must be alphanumeric." ErrorMessage="New Password Length must be 8-15 characters and must be alphanumeric."
                                                                     ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,15}$">Password is not matching the complexity. Kindly follow  password creation instruction</asp:RegularExpressionValidator>

                     <asp:HiddenField ID="HD_encryptedtxt_Password" runat="server" />
                   <asp:RequiredFieldValidator ID="Requiredtxt_Password" runat="server"  style="font-size: 13px;" Font-Bold="true" ForeColor="Red"  ValidationGroup="valid1"
                        ControlToValidate="txt_Password" aria-label="Enter Password" ErrorMessage="Enter Password">Enter Password</asp:RequiredFieldValidator>

                  </div>
                 <div class="sidDiv" >
                     <label for="txt_Confirm_Password">पासवर्ड की पुष्टि करें / Confirm Password</label>
                     <asp:TextBox ID="txt_Confirm_Password"  onkeypress="validateKeypressCustom();"  aria-label="Enter Confirm Password"  runat="server" CssClass="width200" onpaste="return false"
                        TextMode="Password" tabindex="0"></asp:TextBox>

                       <asp:RegularExpressionValidator ID="RegularExpressionValidator3"  style="font-size: 13px;" Font-Bold="true" ForeColor="Red"  runat="server" Display="Dynamic"
                                                                    ControlToValidate="txt_Confirm_Password"  ErrorMessage="New Password Length must be 8-15 characters and must be alphanumeric."
                                                                    ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,15}$">Password is not matching the complexity and Confirm password must be same as  password</asp:RegularExpressionValidator>

                     <asp:HiddenField ID="HD_encryptedptxt_Confirm_Password" runat="server" />
                     <asp:RequiredFieldValidator ID="Requiredtxt_Confirm_Password" runat="server"  style="font-size: 13px;" Font-Bold="true" ForeColor="Red"  ValidationGroup="valid1"
                        ControlToValidate="txt_Confirm_Password" ErrorMessage="Enter Confirm Password">Enter Confirm Password</asp:RequiredFieldValidator>
                     <asp:CompareValidator ID="CompareValidator2"  aria-label="Password & Confirm Password must be same" style="font-size: 13px;" Font-Bold="true" ForeColor="Red"  runat="server" ErrorMessage="Password & Confirm Password must be same"
                        ControlToCompare="txt_Password" ControlToValidate="txt_Confirm_Password" ValidationGroup="valid1">Password & Confirm Password must be same</asp:CompareValidator>
                  </div>
                 <div class="sidDiv" >
                     <div class="div-Captcha">
                       <%-- <asp:UpdatePanel ID="UP1" runat="server">
                           <ContentTemplate>--%>
                              <label for="txtcapcode">वेरीफिकेशन कोड / Verification Code :</label>
                              <span class="notes">(केस सेंसिटिव / Case Sensitive)</span>
                              <span style="margin-left: 10px;">
                                           <asp:Image ID="Image2N" runat="server" alt="Description of the image"  />
                              </span>
							  <span >
                                           <!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
                              </span>
                              <span>
                                    <asp:ImageButton runat="server" ID="imgrefressN" OnClick="imgrefressN_Click" aria-label="Captcha Refresh" alt="Captcha Refresh" Style=" margin:0px!important  cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" tabindex="0"/>
                              </span>
                         <br />
                              <asp:TextBox ID="txtcapcode" runat="server" tabindex="0" aria-label="Enter Captcha" autocomplete="off" MaxLength="6" Width="200px"></asp:TextBox>
                       <%--       <asp:RequiredFieldValidator  ID="RequiredFieldValidator17" runat="server" aria-label="Enter Vlid Captcha" ErrorMessage="Enter Verification Code"
                                 ControlToValidate="txtcapcode" ValidationGroup="valid1">*</asp:RequiredFieldValidator>--%>
                          <%-- </ContentTemplate>
                        </asp:UpdatePanel>--%>
                     </div>
                  </div>
                  <div class="somemove">
                     <asp:Button ID="btn_submit" runat="server" Text="मुझे पंजीकृत करें / Register Me" OnClientClick="return SubmitsEncry();" aria-label="Register me" CssClass="button" ValidationGroup="valid1"
                        type="button width200" OnClick="btn_submit_Click" tabindex="0" />
                  </div>
                 <%--<div class="sidDiv" >
                     <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="valid1"
                        ShowMessageBox="True" ShowSummary="False" />
                  </div>--%>
               </div>
            </div>
            <div id="div_renew" runat="server">
               <div class="row  " style="background:#ececec">
                  <div class="container bg-white" >
                     <div class="row">
                        <div class="col-lg-6">
                    
                              <h5 class="keepmeincenter"></h5> 
                              <!--<div class=""> 
                                 <h2 style="font-weight:600;margin-top:20px;">नवीनीकरण/RENEWAL</h2>
                              </div> -->
							  <h2 style="font-weight:600;margin-top:20px;">नवीनीकरण/RENEWAL</h2>
                              <div class="valid_box" runat="server" id="Div3" visible="false">
                              </div>
                              <div class="error_box" runat="server" id="Div4" visible="false">
                              </div>
                              <div class="valid_box" runat="server" id="Div1" visible="false" style="width: 200px; text-align: left;">
                                 <asp:Label ID="Label1" runat="server"></asp:Label>
                              </div>
                              <div class="error_box" runat="server" id="Div2" visible="false" style="width: 200px; text-align: left;">
                                 <asp:Label ID="Label2" runat="server"></asp:Label>
                              </div>
                              <br/>
                              <p>
                                 निश्चित कर लें कि आपकी ब्राउज़र हिस्ट्री इरेज्ड और रिफ़्रेशेड किया गया है| / Kindly make sure that your Browser History has been erased and refreshed.
                              </p>
							  <p> <span class="redap">*</span>  - denotes mandatory fields
                              <br/>
                              <div id="divlogin" runat="server">
                                 <div class="loginForm">
                                    <div class="" >
                                       <span style="font-weight:600;font-size:15px;">वेंडर कोड / Vendor Code</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px; flex-wrap: wrap;" >
                                          <img class="logimg" src="../img/prsn.png" al=""/>
                                          <asp:TextBox ID="txt_vendor_code" onkeypress="validateKeypressAllSymbol();" runat="server" MaxLength="8" onpaste="return false" class="input_field inputform form-control" tabindex="0"></asp:TextBox>

                                           <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_vendor_code" ID="RegularExpressionValidator6" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[A-Za-z0-9]*$" ValidationGroup="renew" runat="server" ErrorMessage="Please enter a valid credentials"></asp:RegularExpressionValidator>
                                            

                                          <asp:RequiredFieldValidator ID="rfv_txt_vendor_code" runat="server" ValidationGroup="renew"
                                             ControlToValidate="txt_vendor_code" ErrorMessage="Enter Vendor Code">*</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <div class="" >
                                       <span style="font-weight:600;font-size:15px;">ईमेल आईडी / Email Id <span class="redap">*</span></span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px;flex-wrap: wrap; ">
                                          <img class="logimg" src="../img/prsn.png" al=""/>
                                          <asp:TextBox ID="txt_re_username" onkeypress="validateKeypressemail();" 
										  onblur="if (!/^[A-Za-z0-9@.-]*$/.test(this.value)) { this.value = ''; }" runat="server" MaxLength="80" class="input_field inputform form-control" tabindex="0" onpaste="return fasle"></asp:TextBox>
                                         
                                           <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_re_username" ID="RegularExpressionValidator5" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ValidationGroup="renew" runat="server" ErrorMessage="Please enter a valid credentials"></asp:RegularExpressionValidator>
                                           
                                           <asp:HiddenField ID="HD_encryptedtxt_re_username" runat="server" />
                                          <asp:RequiredFieldValidator ID="rfv_txt_re_username" runat="server" Font-Bold="true" ForeColor="Red" ValidationGroup="renew"
                                             ControlToValidate="txt_re_username" ErrorMessage="Enter Email Id">Enter Email Id</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <div class ="form-group">
                                       <span style="font-weight:600;font-size:15px;">Password <span class="redap">*</span></span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px ; flex-wrap:wrap;">
                                          <img  class="logimg" src="../img/key.png"  alt="" />
                                          <asp:TextBox ID="txt_re_password" onkeypress="validateKeypressCustom();" runat="server" class="input_field inputform form-control" TextMode="Password" tabindex="0" onpaste="return false"></asp:TextBox>
                                          <asp:HiddenField ID="HD_encryptedtxt_re_password" runat="server" />
                                          <asp:RequiredFieldValidator ID="rfv_txt_re_password" runat="server" Font-Bold="true" ForeColor="Red" ValidationGroup="renew"
                                             ControlToValidate="txt_re_password" ErrorMessage="Enter Password">Enter Password</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <p style="margin:5px !important;font-size:15px;font-weight:600">Verification Code (Case Sensitive) <span class="redap">*</span></p>
                                 </div>
                                 <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                       <div class=" captcha-section" id="captcha">
                                          <p class="d-flex">
                                               <asp:Image ID="ImageR" runat="server" alt="verification code enter the code shown in the image"/>
											    <td valign="middle">
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText1" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
                                               <asp:ImageButton runat="server" ID="imgrefressR" OnClick="imgrefressR_Click" Style="margin: 0%!important; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" tabindex="0" alt="Refresh verification code"/>
                                          </p>
                                       </div>
                                       <div class=" ">
                                          <asp:TextBox ID="txtRenewalVerificationCode" runat="server" class="inputtext fillcaptch" autocomplete="off" onpaste="return false" tabindex="0" MaxLength="6"
                                             ></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Verification Code"
                                             ControlToValidate="txtRenewalVerificationCode" ValidationGroup="renew">Please Enter Verification Code</asp:RequiredFieldValidator>
                                       </div>
                                    </ContentTemplate>
                                 </asp:UpdatePanel>
                                 <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float:right;margin-right:50px">
                                       <%--<a class="link" href="forgot_password.aspx" tabindex="0" onclick="return GB_showCenter('', this.href,300,550)">Forgot Password?</a>--%>
                                       <a class="link" href="forgotpassword.aspx" tabindex="0">Forgot Password?</a>
                                    </div>
                                    <asp:Button ID="btn_renew" runat="server" class="btnn" ValidationGroup="renew" OnClientClick="return RenewEncry();"
                                       Text="नवीकरण / Renew" OnClick="btn_renew_Click" Style="margin-right: 0px;"
                                       tabindex="0" />
                                    <asp:HiddenField ID="HiddenField4" runat="server" Value="0" />
                                 </div>
                                 <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="renew" runat="server"
                                    ShowMessageBox="True" ShowSummary="False" />
                            
                           </div>
                        </div>
                        <div class="col-lg-6" >
                           <img class="img-fluid" src="../img/form.Png"  alt=""/>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
            <div id="div_existing" runat="server">
               <div class="row  " style="background:#ececec">
                  <div class="container bg-white" style="margin:auto; max-width:1200px">
                     <div class="row">
                        <div class="col-lg-6">
                           <div style="margin:20px 0px 30px 74px" >
                              <h5 class="keepmeincenter"></h5>
                              <div class="">
                                 <h4 style="font-weight:600;margin-top:20px;">लॉगिन / Login</h4>
                              </div>
                              <div class="valid_box" runat="server" id="success_log" visible="false" style="width: 200px; text-align: left;">

                       <asp:TextBox runat="server" ID="lblbrower" style="display:none" ></asp:TextBox>

                                 <asp:Label ID="lbl_success_log" runat="server"></asp:Label>
                              </div>
                              <div class="error_box" runat="server" id="error_log" visible="false" style="width: 200px; text-align: left;">
                              </div>
                              <asp:Label ID="lbl_error_log" runat="server"></asp:Label>
                              <br/>
                              <p>
                                 निश्चित कर लें कि आपकी ब्राउज़र हिस्ट्री इरेज्ड और रिफ़्रेशेड किया गया है| / Kindly make sure that your Browser History has been erased and refreshed.
                              </p>
                              <br/>
                              <div id="div9" runat="server">
                                 <div class="loginForm">
                                    <div class="" >
                                       <span style="font-weight:600;font-size:15px;">ईमेल आईडी / Email Id</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px; flex-wrap: wrap;">
                                          <img class="logimg" src="../img/prsn.png" al=""/>
                                          <asp:TextBox ID="txt_username" runat="server" MaxLength="64" onpaste="return false" onblur="if (!/^[A-Za-z0-9@._ -]*$/.test(this.value)) { this.value = ''; }" class="input_field inputform form-control" tabindex="0"></asp:TextBox>
                                          
                                           <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txt_username" ID="RegularExpressionValidator4" Font-Bold="true" ForeColor="Red"
                                                ValidationExpression="^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$" ValidationGroup="login" runat="server" ErrorMessage="Please enter a valid Credential"></asp:RegularExpressionValidator>
                                           
                                           <asp:HiddenField ID="HD_encryptedtxt_username" runat="server" />
                                          <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" Font-Bold="true" ForeColor="Red" ValidationGroup="login"
                                             ControlToValidate="txt_username" ErrorMessage="Enter Email Id">Enter Email Id</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <div class ="form-group">
                                       <span style="font-weight:600;font-size:15px;">Password</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px ; flex-wrap:wrap;">
                                          <img  class="logimg" src="../img/key.png"  alt="" />
                                          <asp:TextBox ID="txt_log_password"  onkeypress="validateKeypressCustom();" runat="server" class="input_field inputform form-control" onpaste="return false"
                                             TextMode="Password" tabindex="0"></asp:TextBox>
                                          <asp:HiddenField ID="HD_encryptedtxt_log_password" runat="server" />
                                          <asp:RequiredFieldValidator ID="Req_txt_password" runat="server" Font-Bold="true" ForeColor="Red" ValidationGroup="login"
                                             ControlToValidate="txt_log_password" ErrorMessage="Enter password">Enter password</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <p style="margin:5px !important;font-size:15px;font-weight:600">Verification code (case sensitive) <span>*</span></p>
                                 </div>
                                <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>--%>
                                       <div class=" captcha-section" id="captcha">
                                          <p class="d-flex">
                                            <%--<asp:Image ID="Image1" runat="server" ImageUrl="../image_generater.ashx" />
                                            <img id="ImgbtnRefreshE" src="../img/refress.png" style="height: 30px; width: 30px;cursor:pointer;" />--%>
                                              <asp:Image ID="ImageE" runat="server" />
											  <td valign="middle">
<!-- Literal to store CAPTCHA text -->
<asp:Literal ID="litCaptchaText2" runat="server" EnableViewState="false" />
<!-- Audio button -->
<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
</td>
                                              <asp:ImageButton runat="server" ID="imgrefressE" OnClick="imgrefressE_Click" Style="margin: 0%!important; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                          </p>
                                       </div>
                                      
                                  <%--  </ContentTemplate>
                                 </asp:UpdatePanel>--%>
                                   <div class=" ">
                                          <asp:TextBox ID="txtloginVerification" class="inputtext fillcaptch" runat="server" autocomplete="off" tabindex="0" MaxLength="6" onpaste="return false"
                                             ></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Verification Code"
                                             ControlToValidate="txtloginVerification" ValidationGroup="login"><span class="redap">*</span></asp:RequiredFieldValidator>
                                       </div>
                                 <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float:right;margin-right:50px">
                                       <a class="link" href="ForgotPassword.aspx" tabindex="0">पासवर्ड भूल गए / Forgot Password?</a>
                                       <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
                                    </div>
                                    <asp:Button ID="btn_login" runat="server" OnClientClick="return SubmitsEncryLogin();" class="btnn" ValidationGroup="login"
                                       Text="लॉगइन / Login" OnClick="btn_login_Click" Style="margin-right: 0px;"
                                       tabindex="0" />
                                    <asp:HiddenField ID="HiddenField5" runat="server" Value="0" />
                                 </div>
                                 <asp:ValidationSummary ID="ValidationSummary4" ValidationGroup="renew" runat="server"
                                    ShowMessageBox="True" ShowSummary="False" />
                              </div>
                           </div>
                        </div>
                        <div class="col-lg-6" >
                           <img style="margin-top:95px;margin-left:70px; height:370px" src="../img/form.Png"  alt=""/>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>
              <div id="otpPopup" runat="server" visible="false" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
        <p>The OTP has been sent to your registered email ID</p>

        <input type="text" id="txtOtp" runat="server"   class="form-control"  maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')" />

        <asp:Button ID="btnVerifyOtp" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp_Click" />

        <asp:Label ID="lblOtpError" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
       
                <div id="otpPopup1" runat="server" visible="false" class="otp-overlay">
    <div class="otp-box">
        <h3>Enter OTP</h3>
        <p>The OTP has been sent to your registered email ID</p>

        <input type="text" id="txtOtp1" runat="server"   class="form-control"  maxlength="6" oninput="this.value = this.value.replace(/[^0-9]/g, '')" />

        <asp:Button ID="btnVerifyOtp1" runat="server"
            Text="Verify"
            CssClass="btn btn-primary mt-2"
            OnClick="btnVerifyOtp1_Click" />

        <asp:Label ID="Label3" runat="server" CssClass="text-danger mt-2" Visible="false"></asp:Label>
    </div>
</div>
   <!--#include file="inc/footer.asp" -->
</form>
</body>
</html>
<script type="text/javascript">
   //  <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
    $("#ImgbtnRefreshN").click(function () {
        resetCaptchaImageN();
    });

    function resetCaptchaImageN() {
        var d = new Date();
        $("#Image2N").attr("src", "../image_generater.ashx?" + d.getTime());
    }


   //  <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
    $("#ImgbtnRefreshE").click(function () {
        resetCaptchaImage();
    });

    function resetCaptchaImage() {
        var d = new Date();
        $("#Image1").attr("src", "../image_generater.ashx?" + d.getTime());
    }

   //   <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
    $("#ImgbtnRefreshR").click(function () {
        resetCaptchaImageR();
    });

    function resetCaptchaImageR() {
        var d = new Date();
        $("#ImageR").attr("src", "../image_generater.ashx?" + d.getTime());
    }

document.querySelectorAll('.col-lg-6').forEach(el => {
el.classList.remove('col-lg-6');
el.classList.add('col-lg-6');
}); 
document.querySelectorAll('.col-4').forEach(el => {
el.classList.remove('col-4');
el.classList.add('col-lg-4');
}); 



// Update on every dropdown change
document.getElementById("ddl_Industry_type").addEventListener("change", function () {
  const options = this.options;
  for (let i = 0; i < options.length; i++) {
    options[i].setAttribute("aria-selected", i === this.selectedIndex ? "true" : "false");
  }
});
</script>
<script type="text/javascript">
    function speakCaptcha() {
        const captcha = document.getElementById("captchaText")?.dataset?.captcha;
        if (!captcha) {
            alert("Captcha not loaded.");
            return;
        }

        // Split characters with spaces (e.g., "A 5 G 2 K")
        const spacedCaptcha = captcha.split('').join(' ');

        const msg = new SpeechSynthesisUtterance(spacedCaptcha);
        msg.lang = "en-US";
        msg.rate = 0.3; // Slow down for clarity
        window.speechSynthesis.cancel();
        window.speechSynthesis.speak(msg);
    }
</script>