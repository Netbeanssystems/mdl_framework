<%@ Page Language="C#" AutoEventWireup="true" CodeFile="index.aspx.cs" Inherits="index" ValidateRequest="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Welcome To Mazagon Dock Limited</title>
     <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
<link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>


    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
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


    <script type="text/javascript">
        function SubmitsEncry() {
            var txt_Password = document.getElementById("<%=txt_Password.ClientID %>").value.trim();
            var txt_Confirm_Password = document.getElementById("<%=txt_Confirm_Password.ClientID %>").value.trim();
            $.ajax({
                async: false,
                type: "POST",
                url: "index.aspx/GetKey_data",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var key = CryptoJS.enc.Utf8.parse(response.d);
                    var iv = CryptoJS.enc.Utf8.parse(response.d);
                    var encryptedtxt_Password = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txt_Password), key,
                    {
                        keySize: 128 / 8,
                        iv: iv,
                        mode: CryptoJS.mode.CBC,
                        padding: CryptoJS.pad.Pkcs7
                    });

                    document.getElementById("<%=HD_encryptedtxt_Password.ClientID %>").value = encryptedtxt_Password;
                    document.getElementById("<%=txt_Password.ClientID %>").value = encryptedtxt_Password;
                    var encryptedptxt_Confirm_Password = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txt_Confirm_Password), key,
                    {
                        keySize: 128 / 8,
                        iv: iv,
                        mode: CryptoJS.mode.CBC,
                        padding: CryptoJS.pad.Pkcs7
                    });
                    document.getElementById("<%=HD_encryptedptxt_Confirm_Password.ClientID %>").value = encryptedptxt_Confirm_Password;
                    document.getElementById("<%=txt_Confirm_Password.ClientID %>").value = encryptedptxt_Confirm_Password;
                }
            });
        }
    </script>
    <script type="text/javascript">
        function RenewEncry() {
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
            else {
                //
                $.ajax({
                    async: false,
                    type: "POST",
                    url: "index.aspx/GetKey_data",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        var key = CryptoJS.enc.Utf8.parse(response.d);
                        var iv = CryptoJS.enc.Utf8.parse(response.d);

                        var encryptedtxt_re_username = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txt_re_username), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HD_encryptedtxt_re_username.ClientID %>").value = encryptedtxt_re_username;
                        document.getElementById("<%=txt_re_username.ClientID %>").value = encryptedtxt_re_username;

                        var encryptedtxt_re_password = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txt_re_password), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HD_encryptedtxt_re_password.ClientID %>").value = encryptedtxt_re_password;
                        document.getElementById("<%=txt_re_password.ClientID %>").value = encryptedtxt_re_password;
                    }
                });
            }
}
    </script>
    <script type="text/javascript">
        function SubmitsEncryLogin() {
            debugger;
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

                $.ajax({
                    async: false,
                    type: "POST",
                    url: "index.aspx/GetKey_data",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {

                        var key = CryptoJS.enc.Utf8.parse(response.d);
                        var iv = CryptoJS.enc.Utf8.parse(response.d);

                        var encryptedtxt_username = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txt_username), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HD_encryptedtxt_username.ClientID %>").value = encryptedtxt_username;
                        document.getElementById("<%=txt_username.ClientID %>").value = encryptedtxt_username;

                        var encryptedtxt_log_password = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txt_log_password), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HD_encryptedtxt_log_password.ClientID %>").value = encryptedtxt_log_password;
                        document.getElementById("<%=txt_log_password.ClientID %>").value = encryptedtxt_log_password;
                    }
                });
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
                 .message-box {padding: 0px 0px 23px 408px;}

           #header {
            border-bottom: 5px solid #35528e;
        }
        .inputform{
         height: 40px;
         width: 142% !important;
         box-shadow: 0px 0px 8px 3px #00000014;
         color:#000000 !important;
        }
        .logimg{
                border-radius: 5px;
                height: 40px !important;
                box-shadow: 0px 0px 8px 3px #00000014;
        }

        .loginfirld{
            height:35px;
            border-radius:5px; 
            box-shadow:0px 0px 8px 3px #00000014;
          }


.toplogo{
      border-bottom: 1px solid #eff3f6;
    padding: 10px 0;
}

   #captcha input {
       background:src("../img/refress.png");
       // background: url() no-repeat scroll 0 0 transparent;
        margin: -40px 120px 10px;
        padding: 0;
        border: medium none;
        cursor: pointer;
        width: 15px;
    }

.refbtn{
    height:35px;
    width:125px;
    margin-left:35px;
    margin-top:-30px !important;
    box-shadow:0px 0px 8px 3px #00000014;
    border:none
}


.container .toplogo .logo{
    margin: 0 auto;
    display: block;

}
.container.loginwrap {
    /*height: 86vh;*/
    /*overflow-y: scroll;*/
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
.loginForm input::placeholder{
	color: #aaa9a9;
}
.captcha-section p img#imgCaptcha {
    width: 100%;
}
.container .btn .btnn{  
    font-size: 16px;
    background-color: #35528e;
    color: #ffffff;
    margin: 0 auto;
    display: block;
    border: none;
    padding: 10px 40px;
    cursor: pointer; 
    width: 400px !important;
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
  /*  margin-bottom: 10px;
    padding: 0 10px 20px;*/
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
.captchabtn{
    height: 20px;
    width: 20px !important;
    margin-top: -27px !important;
}
.fillcaptch{
    margin-top: -20px;
    display: inline-block;
    width: 126px;
    margin-left: 0px;
    height: 39px;
    border:none;
    box-shadow:0px 0px 8px 5px #00000014;
    margin-top: 10px;
}
.btnsubmit{
    border: none;
    box-shadow: none !important;
}


@media (max-width: 480px) {
    .container.loginwrap{padding: 0;}
  }
    </style>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="greybox/AJS.js"></script>
    <script type="text/javascript" src="greybox/AJS_fx.js"></script>
    <script type="text/javascript" src="greybox/gb_scripts.js"></script>
    <link href="greybox/gb_styles.css" rel="stylesheet" type="text/css" media="all" />

</head>
<body style="background-color: #ececec;">
 <form id="form1" runat="server">
   <asp:ScriptManager ID="scp1" runat="server"></asp:ScriptManager>
   <!--#include file="inc/header-normal.asp" -->
   <!--<div id="nav">
      <div id="nav-inner" style="height:34px;">
        <div class="clear"></div>
      </div>
      </div>-->
   <div class="mid-content contracts">
   <%--<div class="container">--%>
   <div id="main-content">
      <div id="main-content-inner">
         <div class="content-grid">
            <%--<div class="note">
               <p>सहायता हेतु कृपया आपूर्तिकर्ता संबंध एवं पंजीकरण अनुभाग में संपर्क करें, दूरभाष सं: 022-23763057, 022-23763253/23740665</p>
               <p>For Help Please Contact at Supplier Relations & Registration Section, Ph.No.: 022-23763057 / 23763253 / 23740665</p>
               </div>
               <div class="title-grid">
               ऑनलाइन वेंडर पंजीकरण / Online Vendor Registration
               </div>
               <br--%>
            <%--  <form method="post" action="#" id="form">--%>
            <div id="div_new" runat="server">
               <ul class="sideform">
                  <li>
                     <strong>सभी स्थानों को भरना अनिवार्य है। / All fields are mandatory.</strong>
                  </li>
                  <li>
                     <div class="indextitle">
                        पंजीकरण /  Registration
                     </div>
                  </li>
                  <li>
                     <div class="valid_box" runat="server" id="success" visible="false">
                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                     </div>
                     <div class="error_box" runat="server" id="error" visible="false">
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                     </div>
                  </li>
                  <li>
                     <div class="notes_1">
                        दस्तावेजी प्रमाण के अनुसार कंपनी का नाम / Company name as per the documentory proof.
                     </div>
                  </li>
                  <li>
                     <label>कंपनी का नाम / Company Name</label>
                     <asp:TextBox ID="txt_company_name" runat="server" MaxLength="80"
                        TabIndex="1"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="rfv_txt_company_name" runat="server" ValidationGroup="valid1"
                        ControlToValidate="txt_company_name" ErrorMessage="Enter Company Name">*</asp:RequiredFieldValidator>
                  </li>
                  <li>
                     <label>वेंडर का प्रकार / Vendor Type</label>
                     <asp:DropDownList ID="ddl_Vendor_Type" runat="server" CssClass="width326" AutoPostBack="True"
                        OnSelectedIndexChanged="ddl_Vendor_Type_SelectedIndexChanged" TabIndex="2">
                     </asp:DropDownList>
                     <asp:RequiredFieldValidator ID="Req_ddl_Vendor_Type" runat="server" ValidationGroup="valid1"
                        ErrorMessage="Select Vendor Type" InitialValue="0" ControlToValidate="ddl_Vendor_Type">*</asp:RequiredFieldValidator>
                  </li>
                  <li>
                     <asp:UpdatePanel ID="updatepanel3" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                           <div id="div_Dpsu" runat="server" visible="false">
                              <label>New / DPSU / Renew Registered Vendor</label>
                              <%--        <asp:RadioButtonList ID="rbtn_DPSU_Vendor" runat="server" RepeatDirection="Horizontal" TabIndex="3">
                                 <asp:ListItem Value="Y">Yes</asp:ListItem>
                                 <asp:ListItem Value="N">No</asp:ListItem>
                                 </asp:RadioButtonList>--%>
                              <asp:DropDownList ID="rbtn_DPSU_Vendor" runat="server" >
                                 <asp:ListItem Value="Select">Please Select</asp:ListItem>
                                 <asp:ListItem Value="New" >New</asp:ListItem>
                                 <asp:ListItem Value="DPSU">DPSU</asp:ListItem>
                                 <asp:ListItem Value="Renew Registered Vendor">Renew Registered Vendor</asp:ListItem>
                              </asp:DropDownList>
                              <asp:RequiredFieldValidator ID="rfv_rbtn_DPSU_Vendor" runat="server" ControlToValidate="rbtn_DPSU_Vendor" ValidationGroup="valid1"
                                 ErrorMessage="Select DPSU  Registered Vendor">*</asp:RequiredFieldValidator>
                           </div>
                        </ContentTemplate>
                        <Triggers>
                           <asp:AsyncPostBackTrigger ControlID="ddl_Vendor_Type" EventName="SelectedIndexChanged" />
                        </Triggers>
                     </asp:UpdatePanel>
                  </li>
                  <li>
                     <label>चुने / Nature of Business</label>
                     <asp:DropDownList ID="ddl_nature_of_Business" CssClass="width326" runat="server" TabIndex="4"></asp:DropDownList>
                     <asp:RequiredFieldValidator ID="rfv_ddl_nature_of_Business" runat="server" ValidationGroup="valid1"
                        ErrorMessage="Select Nature of Business" InitialValue="0" ControlToValidate="ddl_nature_of_Business">*</asp:RequiredFieldValidator>
                  </li>
                  <li>
                     <asp:UpdatePanel ID="updatepanel2" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                           <div id="tr_Industry_Type" runat="server" visible="false">
                              <label>Type of Company</label>
                              <asp:DropDownList ID="ddl_Industry_type" runat="server" CssClass="width326" TabIndex="5">
                              </asp:DropDownList>
                              <asp:RequiredFieldValidator ID="Requiredddl_Industry_type" runat="server" ValidationGroup="valid1"
                                 ErrorMessage="Select Industry Type" InitialValue="0" ControlToValidate="ddl_Industry_type">*</asp:RequiredFieldValidator>
                           </div>
                        </ContentTemplate>
                        <Triggers>
                           <asp:AsyncPostBackTrigger ControlID="ddl_Vendor_Type" EventName="SelectedIndexChanged" />
                        </Triggers>
                     </asp:UpdatePanel>
                  </li>
                  <li>
                     <div class="notes_1">
                        लॉगइन आईडी के लिए ईमेल पता दें। उदाहरण: xyz@company.in
                        <br />
                        (वैध ईमेल आईडी लिखने में ध्यान दें। यह सूचना गोपनीय रखी जाएगी। पंजीकरण के पश्चात लॉगइन आईडी में परिवर्तन नहीं किया जाएगा।) 
                        <br />
                        Enter email address for login id. eg:xyz@company.in
                        <br />
                        (Care may be taken to enter valid e-mail ID. This information will be kept confidential.
                        The login ID cannot be modified once registered.)
                     </div>
                  </li>
                  <li>
                     <label>ईमेल आईडी / Email Id</label>
                     <asp:TextBox ID="txt_emailid" runat="server" MaxLength="80" TabIndex="6"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="Req_txt_emailid" runat="server" ValidationGroup="valid1"
                        ControlToValidate="txt_emailid" ErrorMessage="Enter Email Id">*</asp:RequiredFieldValidator>
                     <asp:RegularExpressionValidator ID="RegularExpressiontxt_emailid" runat="server"
                        ControlToValidate="txt_emailid" ValidationGroup="valid1" ErrorMessage="Enter valid Email ID e.g. abc@xyz.com."
                        ValidationExpression="[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]{2,}@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z])?\.)+[a-zA-Z](?:[a-zA-Z]*[a-zA-Z])?">*</asp:RegularExpressionValidator>
                  </li>
                  <li>
                     <div class="notes_1">
                        पासवर्ड 8 से 20 कैरेक्टर के बीच में हो।<br />
                        पासवर्ड में कैरेक्टर और नंबरों का मिश्रण होना चाहिए।<br />
                        पासवर्ड में कोई स्पेशल कैरेक्टर न हो।<br />
                        <!--Password must contain Alphabets, Numbers &amp; Symbols<br />-->
                        Password must be between 8 to 20 characters.<br />
                        Password must be combination of characters and numbers.<br />
                        Password must not contain any special characters.<br />
                     </div>
                  </li>
                  <li>
                     <label>पासवर्ड / Password</label>
                     <asp:TextBox ID="txt_Password" runat="server" CssClass="width200"
                        TextMode="Password" TabIndex="7"></asp:TextBox>
                     <asp:HiddenField ID="HD_encryptedtxt_Password" runat="server" />
                     <asp:RequiredFieldValidator ID="Requiredtxt_Password" runat="server" ValidationGroup="valid1"
                        ControlToValidate="txt_Password" ErrorMessage="Enter Password">*</asp:RequiredFieldValidator>
                  </li>
                  <li>
                     <label>पासवर्डकी पुष्टि करें / Confirm Password</label>
                     <asp:TextBox ID="txt_Confirm_Password" runat="server" CssClass="width200"
                        TextMode="Password" TabIndex="8"></asp:TextBox>
                     <asp:HiddenField ID="HD_encryptedptxt_Confirm_Password" runat="server" />
                     <asp:RequiredFieldValidator ID="Requiredtxt_Confirm_Password" runat="server" ValidationGroup="valid1"
                        ControlToValidate="txt_Confirm_Password" ErrorMessage="Enter Confirm Password">*</asp:RequiredFieldValidator>
                     <asp:CompareValidator ID="CompareValidator2" runat="server" ErrorMessage="Password & Confirm Password must be same"
                        ControlToCompare="txt_Password" ControlToValidate="txt_Confirm_Password" ValidationGroup="valid1">*</asp:CompareValidator>
                  </li>
                  <li>
                     <div class="div-Captcha">
                        <asp:UpdatePanel ID="UP1" runat="server">
                           <ContentTemplate>
                              <label>वेरीफिकेशन कोड / Verification Code :</label>
                              <span class="notes">(केस सेंसिटिव / Case Sensitive)</span>
                              <span style="margin-left: 10px;">
                                     <asp:Label ID="lblcaptcha" runat="server" style="border: 1px solid red;font-weight: bold;padding: 5px 20px 5px 20px;margin-right: 15px;" ></asp:Label>
                                 <%-- <asp:Image ID="imgCaptcha" runat="server" Height="28px" />--%>
                              </span>
                              <span>
                                 <asp:ImageButton ID="ImgbtnRefresh" Height="35px" Width="35px" runat="server" ImageUrl="../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
                              </span>
                              <asp:TextBox ID="txtcapcode" runat="server" TabIndex="9" MaxLength="6" Width="200px"></asp:TextBox>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ErrorMessage="Enter Verification Code"
                                 ControlToValidate="txtcapcode" ValidationGroup="valid1">*</asp:RequiredFieldValidator>
                           </ContentTemplate>
                        </asp:UpdatePanel>
                     </div>
                  </li>
                  <li class="somemove">
                     <asp:Button ID="btn_submit" runat="server" Text="मुझे पंजीकृत करें / Register Me" OnClientClick="return SubmitsEncry();" CssClass="button" ValidationGroup="valid1"
                        type="button width200" OnClick="btn_submit_Click" TabIndex="10" />
                  </li>
                  <li>
                     <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="valid1"
                        ShowMessageBox="True" ShowSummary="False" />
                  </li>
               </ul>
            </div>
            <div id="div_renew" runat="server">
               <div class="row p-5" style="background:#ececec">
                  <div class="container bg-white" style="margin:auto; max-width:1200px">
                     <div class="row">
                        <div class="col-6">
                           <div style="margin:20px 0px 30px 74px" >
                              <h5 class="keepmeincenter"></h5>
                              <div class="">
                                 <h4 style="font-weight:600;margin-top:20px;">नवीनीकरण/RENEWAL</h4>
                              </div>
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
                              <br/>
                              <div id="divlogin" runat="server">
                                 <div class="loginForm">
                                    <div class="" >
                                       <span style="font-weight:600;font-size:15px;">वेंडर कोड / Vendor Code</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                                          <img class="logimg" src="../../img/prsn.png" al=""/>
                                          <asp:TextBox ID="txt_vendor_code" runat="server" MaxLength="80" class="input_field inputform form-control" TabIndex="11"></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="rfv_txt_vendor_code" runat="server" ValidationGroup="renew"
                                             ControlToValidate="txt_vendor_code" ErrorMessage="Enter Vendor Code">*</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <div class="" >
                                       <span style="font-weight:600;font-size:15px;">ईमेल आईडी / Email Id</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                                          <img class="logimg" src="../../img/prsn.png" al=""/>
                                          <asp:TextBox ID="txt_re_username" runat="server" MaxLength="80" class="input_field inputform form-control" TabIndex="12"></asp:TextBox>
                                          <asp:HiddenField ID="HD_encryptedtxt_re_username" runat="server" />
                                          <asp:RequiredFieldValidator ID="rfv_txt_re_username" runat="server" ValidationGroup="renew"
                                             ControlToValidate="txt_re_username" ErrorMessage="Enter Email Id">*</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <div class ="form-group">
                                       <span style="font-weight:600;font-size:15px;">Password</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                                          <img  class="logimg" src="../../img/key.png"  alt="" />
                                          <asp:TextBox ID="txt_re_password" runat="server" class="input_field inputform form-control" TextMode="Password" TabIndex="13"></asp:TextBox>
                                          <asp:HiddenField ID="HD_encryptedtxt_re_password" runat="server" />
                                          <asp:RequiredFieldValidator ID="rfv_txt_re_password" runat="server" ValidationGroup="renew"
                                             ControlToValidate="txt_re_password" ErrorMessage="Enter Password">*</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <p style="margin:5px !important;font-size:15px;font-weight:600">Verifiaction code (case sensitive) <span>*</span></p>
                                 </div>
                                 <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                       <div class=" captcha-section" id="captcha">
                                          <p>
                                  <asp:Label ID="lblcaptcha1" runat="server" style="border: 1px solid red;font-weight: bold;padding: 5px 20px 5px 20px;margin-right: 15px;" ></asp:Label>
                                 <%-- <asp:Image ID="imgCaptcha" runat="server" Height="28px" />--%>                                             <asp:ImageButton ID="ImageButton2" class="captchabtn" runat="server" ImageUrl="~/img/refress.png" OnClick="ImgbtnRefresh_Click" />
                                          </p>
                                       </div>
                                       <div class=" ">
                                          <asp:TextBox ID="txtRenewalVerificationCode" runat="server" class="inputtext fillcaptch" TabIndex="14" MaxLength="6"
                                             ></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Verification Code"
                                             ControlToValidate="txtRenewalVerificationCode" ValidationGroup="renew">Please Enter Verification Code</asp:RequiredFieldValidator>
                                       </div>
                                    </ContentTemplate>
                                 </asp:UpdatePanel>
                                 <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float:right;margin-right:50px">
                                       <a class="link" href="forgot_password.aspx" tabindex="5" onclick="return GB_showCenter('', this.href,300,550)">Forgot Password?</a>
                                    </div>
                                    <asp:Button ID="btn_renew" runat="server" class="btnn" ValidationGroup="renew" OnClientClick="return RenewEncry();"
                                       Text="नवीकरण / Renew" OnClick="btn_renew_Click" Style="margin-right: 0px;"
                                       TabIndex="15" />
                                    <asp:HiddenField ID="HiddenField4" runat="server" Value="0" />
                                 </div>
                                 <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="renew" runat="server"
                                    ShowMessageBox="True" ShowSummary="False" />
                              </div>
                           </div>
                        </div>
                        <div class="col-6" >
                           <img style="margin-top:95px;margin-left:70px; height:370px" src="../../img/form.Png"  alt=""/>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
            <div id="div_existing" runat="server">
               <div class="row p-5" style="background:#ececec">
                  <div class="container bg-white" style="margin:auto; max-width:1200px">
                     <div class="row">
                        <div class="col-6">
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
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                                          <img class="logimg" src="../../img/prsn.png" al=""/>
                                          <asp:TextBox ID="txt_username" runat="server" MaxLength="80" class="input_field inputform form-control" TabIndex="17"></asp:TextBox>
                                          <asp:HiddenField ID="HD_encryptedtxt_username" runat="server" />
                                          <asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ValidationGroup="login"
                                             ControlToValidate="txt_username" ErrorMessage="Enter Email Id">*</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <div class ="form-group">
                                       <span style="font-weight:600;font-size:15px;">Password</span>
                                       <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                                          <img  class="logimg" src="../../img/key.png"  alt="" />
                                          <asp:TextBox ID="txt_log_password" runat="server" class="input_field inputform form-control"
                                             TextMode="Password" TabIndex="18"></asp:TextBox>
                                          <asp:HiddenField ID="HD_encryptedtxt_log_password" runat="server" />
                                          <asp:RequiredFieldValidator ID="Req_txt_password" runat="server" ValidationGroup="login"
                                             ControlToValidate="txt_log_password" ErrorMessage="Enter password">*</asp:RequiredFieldValidator>
                                       </div>
                                    </div>
                                    <p style="margin:5px !important;font-size:15px;font-weight:600">Verifiaction code (case sensitive) <span>*</span></p>
                                 </div>
                                 <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                       <div class=" captcha-section" id="captcha">
                                          <p>
                                               <asp:Label ID="lblcaptcha2" runat="server" style="border: 1px solid red;font-weight: bold;padding: 5px 20px 5px 20px;margin-right: 15px;" ></asp:Label>
                                 <%-- <asp:Image ID="imgCaptcha" runat="server" Height="28px" />--%>
                                             <asp:ImageButton ID="ImageButton1" class="captchabtn" runat="server" ImageUrl="../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
                                          </p>
                                       </div>
                                       <div class=" ">
                                          <asp:TextBox ID="txtloginVerification" class="inputtext fillcaptch" runat="server" TabIndex="19" MaxLength="6"
                                             ></asp:TextBox>
                                          <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Verification Code"
                                             ControlToValidate="txtloginVerification" ValidationGroup="login">*</asp:RequiredFieldValidator>
                                       </div>
                                    </ContentTemplate>
                                 </asp:UpdatePanel>
                                 <div class="btn btnsubmit">
                                    <div class="forgotPassword" style="float:right;margin-right:50px">
                                       <a class="link" href="ForgotPassword.aspx" tabindex="21">पासवर्ड भूल गए / Forgot Password?</a>
                                       <asp:HiddenField ID="HiddenField1" runat="server" Value="0" />
                                    </div>
                                    <asp:Button ID="btn_login" runat="server" OnClientClick="return SubmitsEncryLogin();" class="btnn" ValidationGroup="login"
                                       Text="लॉगइन / Login" OnClick="btn_login_Click" Style="margin-right: 0px;"
                                       TabIndex="20" />
                                    <asp:HiddenField ID="HiddenField5" runat="server" Value="0" />
                                 </div>
                                 <asp:ValidationSummary ID="ValidationSummary4" ValidationGroup="renew" runat="server"
                                    ShowMessageBox="True" ShowSummary="False" />
                              </div>
                           </div>
                        </div>
                        <div class="col-6" >
                           <img style="margin-top:95px;margin-left:70px; height:370px" src="../../img/form.Png"  alt=""/>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>
   <!--#include file="inc/footer.asp" -->
</form>
</body>
</html>
