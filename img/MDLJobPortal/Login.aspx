<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="MDLJobPortal2016_Login" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" type="text/javascript"></script>
    <meta charset="utf-8">
	<meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=0, shrink-to-fit=no">
	<link rel="shortcut icon" href="assets/images/favicon.png">
	<title>Login :: Job Portal :: Mazagon Dock Limited</title>
     <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
<link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>
<%--	<link rel="stylesheet" href="../assets/css/owl.carousel.min.css">--%>
	<%--<link rel="stylesheet" href="../assets/css/font-awesome.min.css">--%>
<%--	<link rel="stylesheet" href="../assets/css/lightgallery.min.css">--%>
<%--	<link rel="stylesheet" href="../assets/css/aos.css">--%>
<%--	<link rel="stylesheet" href="../assets/css/jquery.mCustomScrollbar.min.css">--%>
	<%--<link rel="stylesheet" href="../assets/css/icomoon.css">--%>
<%--	<link rel="stylesheet" href="../assets/css/magnific-popup.css">--%>
	<link rel="stylesheet" href="../assets/css/custom.css">
    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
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
    <script type="text/javascript">

        window.history.forward();
        function noBack() { window.history.forward(); }

    </script>
    <script type="text/javascript">

        function SubmitsEncry() {

            debugger;
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else if (txt_login_verify == "") {
                alert('Please enter Catpcha');
                return false;
            }
            else {
                $.ajax({
                    async: false,
                    type: "POST",
                    url: "Login.aspx/GetKey_data",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        var key = CryptoJS.enc.Utf8.parse(response.d);
                        var iv = CryptoJS.enc.Utf8.parse(response.d);

                        var encryptedlogin = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtUserName), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HDusername.ClientID %>").value = encryptedlogin;
                        document.getElementById("<%=txtUserName.ClientID %>").value = encryptedlogin;

                        var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtpassword), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HDPassword.ClientID %>").value = encryptedpassword;
                        document.getElementById("<%=txtPassword.ClientID %>").value = encryptedpassword;
                    }
                });
            }
}
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });
        Object.keys(jQuery.browser){
            alert("hello");
        }
    </script>

    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
    <script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>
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
    <%--<script type="text/javascript">
        var browserName = (function (agent) {
            debugger;
            switch (true) {
                case agent.indexOf("edge") > -1: return "MS Edge";
                case agent.indexOf("edg/") > -1: return "Edge ( chromium based)";
                case agent.indexOf("opr") > -1 && !!window.opr: return "Opera";
                case agent.indexOf("chrome") > -1 && !!window.chrome: return "Chrome";
                case agent.indexOf("trident") > -1: return "MS IE";
                case agent.indexOf("firefox") > -1: return "Mozilla Firefox";
                case agent.indexOf("safari") > -1: return "Safari";
                default: return "other";
            }
        })(window.navigator.userAgent.toLowerCase());
        $('#lblbrower').text = browserName;
        var a = $('#lblbrower').text();
        alert(a);
        
//document.querySelector("#lblbrower").test = "You are using " + browserName + " browser";
        // $("#lblbrower").innerText = browserName;
       // var sdtr = $("#lblbrower").value;
    </script>--%>
    <script type="text/javascript">
        $(document).ready(function (e) {

            $("#btn_login").click(function (e) {
                var En = $('#txtUserName').val();
                if (En != '') {
                    //$('#txtUserName').val("********").css('color', 'white');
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

        h3, .h3 {
            font-size: 20px !important;
        }

        .message-box {
            padding: 0px 0px 23px 408px;
        }
              .floatinleft ul:last-child li a {
            border: 1px solid #5a80d1;
            display: inline-block;
            padding: 5px 15px;
            color: #fff !important;
            background: #5a80d1;
            font-weight: 200;
            border-radius: 4px;
            margin-bottom: 8px;
        }
        .inputform{
              height: 40px;
              width: 77%;
              box-shadow:0px 0px 8px 3px #00000014;
        }
        .btnn {
            font-size: 16px;
            background-color: #35528e;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            border-radius: 20px;
            cursor: pointer;
            width: 385px !important;
            margin-left: 50px;
        }
           .floatinleft ul:last-child li a {
            border: 1px solid #5a80d1;
           
            padding: 5px 15px;
            color: #fff !important;
            background: #5a80d1;
            font-weight: 200;
            border-radius: 4px;
            margin-bottom: 8px;
            height: 31px;
             display: block;
            
        }
            .floatinleft ul:last-child li {
            list-style-type: none;
            margin-left: 0;
        }
              .floatinleft ul:last-child {
                    border-top: 1px solid #ccc;
                    margin-top: 15px;
                    padding-top: 15px;
                }
    </style>
</head> 
<body onload="noBack();fnBrowserDetect()" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server"> 
        <div class="mid-content contracts" style="padding:30px">
			<div class="container">
				<div class ="row">
                  <div class="col-6" >
               <div style="margin-left: 30px !important;box-shadow:0px 0px 8px 3px #00000014; margin:10px;height:490px;border-radius:10px">
                  <div class="title">
                     <div class="row">
                        <h2 style="font-weight:600;margin-top:-10px;margin-left:20px">Login</h2>
                     </div>
                      <asp:TextBox runat="server" ID="lblbrower" style="display:none" ></asp:TextBox>

<%--                      <asp:Label runat="server" ID="lblbrower"></asp:Label>--%>
                    <asp:Label ID="lbl_message" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red;"></asp:Label>
                        <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red;margin-left:100px;"></asp:Label>
                  </div>
                  <div id="divlogin" runat="server" style="margin:-25px 10px 13px 50px">
                     <div class="loginForm">
                        <div class="form-group" >
                            
                           <span style="font-size:20px;font-weight:600">P.No</span>
                           <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                              <img style="border-radius:5px;height:40px; box-shadow:0px 0px 8px 3px #00000014;" src="../img/prsn.png" alt=""/>
			                	
                                    <asp:TextBox ID="txtUserName" runat="server" MaxLength="50" class="inputform form-control input_field" placeholder="यूजर का नाम / Username" TabIndex="1" autocomplete="off"></asp:TextBox>
                                    <asp:HiddenField ID="HDusername" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter username" ValidationGroup="login"
                                        ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
                              </div>
                           
                        </div>
                        <div class ="form-group">
                           <span style="font-weight:600;font-size:20px">Password</span>
                           <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                              <img style="border-radius:5px;height:40px; box-shadow:0px 0px 8px 3px #00000014;" src="../img/key.png" alt="" />
                                    <asp:TextBox ID="txtPassword" runat="server" class="inputform form-control input_field" TextMode="Password" TabIndex="2"
                                        autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                    <asp:HiddenField ID="HDPassword" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
                                        ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                                   </div>
                        </div>
                        <p style="margin:5px !important;font-size:15px;font-weight:600">Verifiaction code (case sensitive) <span>*</span></p>
                     </div>
                   </div>
                                    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                    <asp:UpdatePanel ID="UP1" runat="server">
                                        <ContentTemplate>
                                             <div class="row captcha-section" id="captcha" style="margin:-40px 0px 0px 26px;height:50px ">
                                  <p>
<%--                                            <table>
                                                <tr>
                                                    <td style="height: 50px; width: 100px;">--%>

                                                             <asp:Label ID="lblcaptcha" runat="server" style="border: 1px solid red;font-weight: bold;padding: 5px 20px 5px 20px;margin-right: 15px;" ></asp:Label>
<%--<asp:Image ID="imgCaptcha" runat="server"  style="margin-top: -22px;"/>--%>
                                                       <asp:ImageButton ID="ImgbtnRefresh" Height="30px" Width="30px" runat="server" ValidationGroup="captcha" ImageUrl="~/img/refress.png" OnClick="ImgbtnRefresh_Click" />
                                         </p>
                           </div>    
                                                  <%--  </td>
                                                    <td valign="middle">
                                                    </td>--%>
                                           <%--     </tr>
                                            </table>--%>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                <%--</li>
                                <li>--%>
                                 <div class ="row" style="margin:-5px 31px 37px;width:172px">
                                    <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code" Style="margin-top: 10px; display: inline-block;height: 40px;box-shadow:0px 0px 8px 3px #00000014;"></asp:TextBox>
                                    </div>
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                        CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                  <div class="btn" style="margin-top: -50px;">
                        <div class="forgotPassword" style="float:right;margin-right:63px;margin-bottom:10px;font-size:14px !important">
                           <a href="ForgotPassword.aspx" tabindex="5"> Forgot Password?</a>
                        </div>
                   
                   
                   
                  <%-- <div class="btn" style="margin-top: -50px;">
                        <div class="forgotPassword" style="float:right;margin-right: 55px;margin-bottom:10px">
                           <a href="ForgotPassword.aspx" tabindex="5">पासवर्ड भूल गए ? / Forgot Password?</a>
                        </div>
                   
                   --%>
                  <%-- </li>--%>

                             <%--   <li class="submtbtn">--%>
                                    <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4"
                                        OnClientClick="return SubmitsEncry();" />
                                   <%-- <span class="star"></span>
                                    <asp:HiddenField ID="hf_1" runat="server" />
                                    <a href="ForgotPassword.aspx" tabindex="5">पासवर्ड भूल गए ? / Forgot Password?</a>
                                </li>
                                <li>--%>
                                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"
                                        ShowSummary="False" />
                             </div>
                             <%--       </li>

                            </ul>--%>
                        </div>
                    </div>
                    <div class="col-5">
                  <div class="row" style=" margin-top:0px">
                  <div class="floatinleft" style="box-shadow:0px 0px 8px 3px #00000014;border:none !important;border-radius:10px">
                     <h3>Important Links</h3>
                     <ul style="display:block">
                        <li><a href="Registration.aspx">नया खाता बनाएँ / Create New Account</a></li>
                        <li><a href="Welcome.aspx">वापस नौकरी की सूची में /Back to Job List</a></li>
                        <li><a href="ReVerifyRegLink.aspx">सत्यापित लिंक फिर से भेजें / ReSend Verify Link</a></li>
                     </ul>
                  </div>
                        <div class="floatinleft" style="box-shadow:0px 0px 8px 3px #00000014; border:none; margin-top:20px;border-radius:20px">
                   <div class="news-wrapper">
                    <h3>समाचार / News</h3>
                    <marquee direction="up" scrollamount="2" onmouseover="this.stop();" onmouseout="this.start();">
                    <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                            <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>'/>
                            <asp:ImageButton ID="imgbtnNew" runat="server" ImageUrl="~/MDLJobPortal/images/WhatsNew.gif" Class="whatsnew" />
                            <a id="hrefNoticeFile" runat="server" target="_blank">
                                <asp:Label ID="lbl_Title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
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
                 </div>

                </div>
            
            </div>
        </div>
          </div>    

        <!--#include file="inc/footer.asp" -->


    </form>
        <script type="text/javascript">
            var browserName = (function (agent) {
                debugger;
                switch (true) {
                    case agent.indexOf("edge") > -1: return "MS Edge";
                    case agent.indexOf("edg/") > -1: return "Edge";
                    case agent.indexOf("opr") > -1 && !!window.opr: return "Opera";
                    case agent.indexOf("chrome") > -1 && !!window.chrome: return "Chrome";
                    case agent.indexOf("trident") > -1: return "MS IE";
                    case agent.indexOf("firefox") > -1: return "Mozilla Firefox";
                    case agent.indexOf("safari") > -1: return "Safari";
                    default: return "other";
                }
            })(window.navigator.userAgent.toLowerCase());
            document.querySelector("#lblbrower").value = browserName;
           // $("#lblbrower").innerText = browserName;

        </script>

</body>
</html>
