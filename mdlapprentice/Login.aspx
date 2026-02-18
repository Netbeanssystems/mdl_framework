<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="MDLJobPortal2016_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: MDL Aprentice :: Mazagon Dock Shipbuilders Limited</title>

    <%--Added by akash--%>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
   
    <%--   End--%>
    <script type="text/javascript" src="js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
	 <link rel="stylesheet" href="../assets/css/custom.css">
	<style type="text/css">
	
        .inputform {
            height: 40px;
            width: 77%;
            box-shadow: 0px 0px 8px 3px #00000014
        }

        .login-wrap {
            display: flex;
            justify-content: space-evenly;
        }

        .floatinleft {
            background: #fff;
            width: 400px;
            float: left;
            padding: 0 10px;
            box-shadow: 0 0 3px #35528e;
        }

            .floatinleft h3 {
                text-align: center;
                border-bottom: 1px solid #ccc;
                margin: 0 0 10px 0;
                padding: 10px 0;
            }

            .floatinleft ul li a {
                display: block;
                padding: 5px 0;
            }

        .btnn {
            font-size: 16px;
            background-color: #192c64;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            border-radius: 20px;
            cursor: pointer;
            width: 380px !important;
            margin-left: -5px
        }

        .floatinleft:after {
            display: block;
            clear: both;
            content: "";
        }



        .floatinleft ul {
            list-style-type: none;
            padding-left: 0;
        }

            .floatinleft ul li {
                margin-bottom: 10px;
                list-style-type: circle;
                margin-left: 20px;
            }

                .floatinleft ul li a {
                    text-decoration: none;
                }

            .floatinleft ul:last-child { 
                margin-top: 15px;
                padding-top: 15px;
            }

        .news-wrapper {
            position: static;
            top: 80px;
            right: 72px;
            border: 1px solid #ccc;
            padding: 0 10px;
            width: 250px;
            background: #fff;
        }

            .news-wrapper h3 {
                text-align: center;
                border-bottom: 1px solid #ccc;
                margin: 0 0 10px 0;
                padding: 10px 0;
            }

        .floatinleft ul:last-child li a {
            border: 1px solid #192c64;
            padding: 5px 15px;
            color: #fff !important;
            background: #192c64;
            font-weight: 200;
            border-radius: 4px;
            margin-bottom: 8px;
        }

        .floatinleft ul:last-child li {
            list-style-type: none;
            margin-left: 0;
        }

        .news-wrapper marquee {
            max-height: 297px;
        }

        .captchabtn {
            height: 25px;
            width: 25px !important;
            margin-top: -27px !important;
        }
    </style>

    <script type="text/javascript" language="javascript">
        //Disable right click script III
        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
                (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">
        window.history.forward();
        function noBack() { window.history.forward(); }
    </script>

    <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script type="text/javascript" src="../js/Validation/Validation.js"></script>

  <%--  <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';

            var pswd = sha512(document.forms[0].txtPassword.value);

            var hash = sha512(seed + pswd);

            document.forms[0].txtPassword.value = '';

            document.forms[0].txtPassword.value = hash;
            document.forms[0].HDPassword.value = hash;


            return true;

        }
    </script>--%>

    <script type="text/javascript">
        function sha512auth() {

            var seed = '<%= Session["rand"] %>';

        var pwdCtrl = document.getElementById('<%= txtPassword.ClientID %>');
        var hdPwdCtrl = document.getElementById('<%= HDPassword.ClientID %>');

            if (!pwdCtrl || pwdCtrl.value.trim() === '') {
                return false;
            }

            var pswd = sha512(pwdCtrl.value);
            var hash = sha512(seed + pswd);

            hdPwdCtrl.value = hash;   // ✅ SETS VALUE CORRECTLY
            pwdCtrl.value = '';       // optional clear

            return true;              // ✅ allows postback
        }
    </script>

 <script type="text/javascript">
     function SubmitsEncry1() {
         sha512auth();
     }
 </script>
  <%--  <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
         //   var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_login_verify.value);
            document.forms[0].HDcaptcha.value = txt_login_verify;

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("Invalid Captcha !");
                $("#txtUserName").val("");
                $("#txt_login_verify").val("");
                $("#txtPassword").val("");
                location.reload();
                //resetCaptchaImage();
                return false;
            }
            else {
                var USER1 = $('#txtUserName').val();
                $('#HDusername').val(USER1);
                sha512auth();
            }
        }
    </script>--%>

    <script type="text/javascript">
        function SubmitsEncry() {

            var txtUserName = document.getElementById('<%= txtUserName.ClientID %>').value.trim();
        var txtPassword = document.getElementById('<%= txtPassword.ClientID %>').value.trim();
        var txtCaptcha = document.getElementById('<%= txt_login_verify.ClientID %>').value.trim();

        if (txtUserName === "") {
            alert('Please enter UserName');
            return false;
        }
        if (txtPassword === "") {
            alert('Please enter Password');
            return false;
        }
        if (txtCaptcha === "") {
            alert('Please enter Captcha');
            return false;
        }

        document.getElementById('<%= HDusername.ClientID %>').value = txtUserName;

            return sha512auth(); // IMPORTANT
        }
    </script>


    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
    <script type="text/javascript">
        function Wire_data() {
            alert("");
            var a = document.getElementById("txtUserName").text;
            if (a != "") {
                alert(a);
                document.getElementById("txtUserName").value = Secure_text(a);
            }
            var ab = document.getElementById("txtPassword").value;
            if (ab != "") {
                document.getElementById("txtPassword").value = Secure_text(a);
            }
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_login").click(function (e) {
                var En = $('#txtUserName').val();
                if (En != '') {
                    $('#hf_1').val(Write_data(En));
                }
                var En_1 = $('#txtPassword').val();
                if (En_1 != '') {
                    $('#txtPassword').val(Write_data(En_1));

                }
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
        $(function () {
            var getErrorMsgs = $('#lbl_message').html();
            var getErrorMsgs1 = $('#lbl_attempt').html();
            if (getErrorMsgs == '' || getErrorMsgs1 == '') {
                $('.errors').hide();
            }
            $('#dlNewsAdmin > span:odd').addClass('odd');
        });
    </script>
    <style type="text/css">
        #header {
            border-bottom: 5px solid #35528e;
        }

        .message-box {
            padding: 0px 0px 23px 0px;
        }
    </style>
    <style type="text/css">
        .blink {
            animation: blink 1s steps(1, end) infinite;
        }

        @keyframes blink {
            0% {
                opacity: 1;
            }

            50% {
                opacity: 0;
            }

            100% {
                opacity: 1;
            }
        }
    </style>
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
<body onload="noBack();" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
    <!--#include file="inc/header.asp" -->
	 
    <form id="form1" runat="server">
        <div class="mid-content contracts" style="padding: 30px">
            <div class="container">
                   
			<!--<div style="margin-top: 14px;padding-left:27px;padding-right:80px;padding-top: 6px;padding-bottom:10px;background-color: #192c64;color:white;border-radius:6px">
					<p><b><u> <a href="https://www.examresponse.in/mdsl-grievance/" target='_blank'style="color:white">Click here </a> </u></b> to check the responses for written test conducted on 02.08.2025 againt ADV. NO. MDLATS/01/2025. It can be viewed untill 09.08.2025 23:59 Hrs  </p>
				</div>-->
			
			<!--<div style="padding-left:200px;padding-right:80px;">
             <marquee direction="left" scrollamount="6" onmouseover="this.stop();" onmouseout="this.start();">
            <label style="color:crimson; font-size:large"><strong>Merit List of Selected candidates for Document Verification in Group A, B & C will be released on MDL website by 26th August 2025</strong></label>
            </marquee><br>
             

            </div>-->
            <div style="padding-left:200px;padding-right:80px;">
                <strong>In case any issue related to application, contact us at email : mdlats[at]mazdock[dot]com or call : 022-2376-4151/4155.</strong>
             </div>
			
                <div class="row" id="">
                     <p> <span  class="danger">*</span> - denotes mandatory fields </p>
                    <div class="col-6">
                        <div style="margin-left: 30px !important; box-shadow: 0px 0px 8px 3px #00000014; border-radius: 10px; margin: 10px; height: 490px;">
                            <div class="title">
                                <div class="row">
                                    <h2 style="font-weight: 600; margin-top: -10px; margin-left: 20px">Login</h2>
                                </div>
                                <div style="margin-top: -20px; margin-bottom: 20px;">
                                    <asp:TextBox runat="server" ID="lblbrower" Style="display: none"></asp:TextBox>
                                    <%--  <asp:HiddenField ID="HDcaptcha" runat="server" />--%>
                                    <asp:Label ID="lbl_message" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red;"></asp:Label>
                                    <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 50px;" aria-live="polite" Visible="false"></asp:Label>
                                </div>

                            </div>
                            <div id="divlogin" runat="server" style="margin: -25px 10px 13px 50px">
                                <div class="loginForm">
                                    <div class="form-group">
                                     <label for="txtUserName"><span style="font-weight: 600">User Name</span></label>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 20px">
                                            <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/prsn.png" alt="" />
                                            <asp:TextBox ID="txtUserName" onkeypress="validateKeypressAllSymbol();" autocomplete="off"  runat="server" MaxLength="64" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }" class="input_field inputform form-control" placeholder="यूजर का नाम / Username" TabIndex="2" aria-describedby="RequiredFieldValidator1 RegularExpressionValidator1"></asp:TextBox>
                                            <asp:HiddenField ID="HDusername" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter username" ValidationGroup="login"
                                                ControlToValidate="txtUserName" aria-live="polite">Please Enter User Name</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator Display="Dynamic" ControlToValidate="txtUserName" ID="RegularExpressionValidator1" Font-Bold="true" ForeColor="Red" ValidationExpression="^[A-Za-z0-9@.]*$" ValidationGroup="login" runat="server" ErrorMessage="Please enter a valid username" aria-live="polite"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="form-group">
                                      <label for="txtPassword">  <span style="font-weight: 600">Password</span></label>
                                        <div style="display: flex; align-items: center; gap: 5px; margin-bottom: 15px">
                                            <img style="border-radius: 5px; height: 40px; box-shadow: 0px 0px 8px 3px #00000014;" src="../img/key.png" alt="" />
                                            <asp:TextBox ID="txtPassword" runat="server" onkeypress="validateKeypressCustom();" class="input_field inputform form-control" TextMode="Password" TabIndex="3"
                                                autocomplete="off" MaxLength="256" placeholder="पासवर्ड /Password" aria-describedby="RequiredFieldValidator2"></asp:TextBox>
                                            <asp:HiddenField ID="HDPassword" runat="server" />
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
                                                ControlToValidate="txtPassword" aria-live="polite">Please Enter Password</asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                  <label for="txt_login_verify">  <p style="margin: 5px !important; font-size: 15px; font-weight: 600">Verification code (Case Sensitive) </p></label>
                                </div>
                               <%-- <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>--%>
                                        <div class="row captcha-section" id="captcha" style="margin: -30px 0px 0px -25px; height: 50px">
                                            <p class="d-flex">
                                                <asp:Image ID="Image1" runat="server" alt="verification code enter the code shown in the image" />
                                                <!-- Literal to store CAPTCHA text -->
                                                <%--<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />--%>
                                                <!-- Audio button -->
                                                <button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
                                              <%-- </td>--%>
                                                <%-- <img id="ImgbtnRefresh" class="captchabtn" style="cursor: pointer;" src="../refresh_new.png" />--%>

                                                <asp:ImageButton runat="server" OnClientClick="return SubmitsEncry1();" ID="imgrefress" OnClick="imgrefress_Click" Style="cursor: pointer; margin:0px!important" CssClass="captchabtn" ImageUrl="~/refresh_new.png" TabIndex="4" alt="Refresh verification code"/>
                                            </p>
                                        </div>  
                                  <%--  </ContentTemplate>
                                </asp:UpdatePanel>--%>
                                <div class="row" style="margin: 18px -17px 37px; width: 172px">
                                    <asp:TextBox ID="txt_login_verify" autocomplete="off" runat="server" ValidationGroup="Submit" class="inputtext" TabIndex="4" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code" Style="margin-top: 10px; display: inline-block; box-shadow: 0px 0px 8px 3px #00000014"></asp:TextBox>
                                </div>
                                <%--     <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                        CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>--%>
						        <div class="btn" style="margin-top: -50px; border: 0px; box-shadow: none;">
                                    <div class="forgotPassword" style="float: right; margin-right: 55px; margin-bottom: 10px">
                                        <a href="ForgotPassword.aspx" tabindex="6">पासवर्ड भूल गए ? / Forgot Password?</a>
                                </div>
                               
                                    <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="5"
                                        OnClientClick="return SubmitsEncry();" />
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"
                                        ShowSummary="False" />
                                </div>
                                
									<span class="star"></span>
                                <asp:HiddenField ID="hf_1" runat="server" />
								
                            </div>
							
                        </div>
                    </div>
                    <%--</div>--%>
                    <div class="col-5">
                        <div style="margin-top: 25px">
                            <div class="floatinleft" style="box-shadow: 0px 0px 8px 3px #00000014; border-radius: 20px; border: none">
                                <h3>Important Links</h3>
                                <ul style="display: block">
                                    <li><a target="_blank" href="Registration.aspx">नया खाता बनाएँ / Create New Account</a></li>
                                    <li><a href="../mdljobportal/Welcome.aspx">वापस नौकरी की सूची में /Back to Job List</a></li>
                                    <li><a href="ReVerifyRegLink.aspx">सत्यापित लिंक फिर से भेजें / ReSend Verify Link</a></li>
                                </ul>
                            </div>
                        </div>
                        <div style="width: 400px; margin-top: 260px;">
                            <div class="news-wrapper newsheight" style="width: 100%; border-radius: 20px; box-shadow: 0px 0px 8px 3px #00000014; border: none">
                                <h3 class="blink" style="color: blue"><strong>News</strong></h3>


								<a href="https://mazagondock.in/app/writereaddata/career/Group_A_3rd_waiting_Schedule_of_DV,_Intake_2025_106202545927PM.pdf" target="_blank"><strong>Advt. No. - MDLATS/01/2025 – Group “A” (Class 10th Passed) - Declaration of 3rd Waiting List along with Schedule of Document Verification & Trade Allotment, Selection of Trade Apprentices Batch 2025 </strong></a>
                                <br><br>
								
								<a href="https://mazagondock.in/app/writereaddata/career/Group_B_3rd_List_for_DV,_Intake_2025_106202550316PM.pdf" target="_blank"><strong>Advt. No. - MDLATS/01/2025 – Group “B” (ITI Passed) - Declaration of 3rd Waiting List along with Schedule of Document Verification & Trade Allotment, Selection of Trade Apprentices Batch 2025 </strong></a>
                                <br><br>
								
                              



                                <!-- <a href="/app/writereaddata/career/Declaration_of_Result_with_Joining_Schedule_Batch_2023-24_29022024.pdf" target="_blank"><strong>MMDLATS/03/2023 – Selection of Diploma, Engineering Graduate & General Graduate Apprentices, Batch 2023-24: List of Selected candidates for Engineering Diploma, Engineering Graduate & General Stream Graduate Apprentice & Joining Information, Batch 2023-24 <img src="/images/AnimatedGifNew.gif" alt="new"></strong></a> -->
                                <br />
                                <br />
                                <%--<a href="writereaddata/UploadNotice/MDL_ATS_Rules_Regulation_Intake 04072023.pdf" target="_blank"><strong>MDLATS/02/2023-Selection of Trade Apprentices, Batch 2023 NOTIFICATION RELATED TO RULES REGULATION, APPLICATION PROCESS, SELECTION PROCESS & OTHER INFORMATION<img src="/images/AnimatedGifNew.gif" alt="new"></strong></a>
                                <br />
                                <br />
                                <a href="writereaddata/UploadNotice/MDLATS 022023 Selection of Trade App Batch 04072023.pdf" target="_blank"><strong>MDLATS/02/2023-Selection of Trade Apprentices, Batch 2023 ADVERTISEMENT FOR SELECTION OF TRADE APPRENTICES, BATCH 2023 IN MDL-APPRENTICE TRAINING SCHOOL<img src="/images/AnimatedGifNew.gif" alt="new"></strong></a>
                                <br />
                                <br />--%>
                                <marquee direction="up" scrollamount="2" onmouseover="this.stop();" onmouseout="this.start();">
                                    <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                                            <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>' />
                                            <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal/images/WhatsNew.gif" Class="whatsnew" />
                                            <a id="hrefNoticeFile" runat="server" target="_blank">
                                                <asp:Label ID="lbl_Title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label>
                                            </a>
                                            <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                                                Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:DataList>
                                    <div align="center">
                                        <asp:Label ID="lblNoNews" runat="server"
                                            Visible="false"></asp:Label>
                                    </div>
                                </marquee>
                                <a id="hrefViewAllExecutiveNews" runat="server" target="_blank" href="view_notices.aspx?msg=e" visible="false" class="views-all">View All News</a>
                                <a id="hrefViewAllNews" runat="server" target="_blank" href="view_notices.aspx" visible="false" class="views-all">View All News</a>
                                <a id="hrefViewAllNonExecutiveNews" runat="server" target="_blank" href="view_notices.aspx?msg=n" visible="false" class="views-all">View All News</a>
                            </div>
                        </div>
                        <%--  <div id="main-content-inner" style="padding: 80px 0 25px;">
                  <div class="">
                  </div>
                  <div class="clear"></div>
               </div>--%>
                    </div>
                </div>
                <%--<div style="padding-left:200px;padding-right:80px;">
            <marquee direction="left" scrollamount="6" onmouseover="this.stop();" onmouseout="this.start();">
            <label style="color:crimson; font-size:large"><strong>Applications for the Apprenticeship will be released soon... </strong></label>
                </marquee>
            </div>--%>
                <div class="clear"></div>
            </div>
        </div>
        <div id="otpPopup" class="otp-overlay">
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
        <!--#include file="inc/footer.asp" -->
    </form>


    
</body>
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
</html>

