<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="EmployeePortal_Login" %>

<!DOCTYPE html>
<html>
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
	<title>Login :: MDL Employee Portal :: Mazagon Dock Shipbuilders Limited</title>
    	<%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
	<link rel="stylesheet" href="../assets/css/custom.css">
	<%--   End--%>


	<link rel="stylesheet" type="text/css" href="css/Singup.css">
    <link rel="stylesheet" type="text/css" href="css/style.css">
    <script type="text/javascript" src="../js/aes.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
<%--    <script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>--%>
	<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=DM+Serif+Display&family=Montserrat:wght@200;300;400&family=Open+Sans:wght@300;400&family=Poppins:wght@200&display=swap" rel="stylesheet">
<style>
@import url('https://fonts.googleapis.com/css2?family=Poppins:wght@100&display=swap');
</style>
    <script type="text/javascript" language="javascript">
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
        function SubmitsEncry() {
            debugger;
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please Enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please Enter Password');
                return false;
            }
            else if (txt_login_verify == "") {
                alert('Please Enter Captcha');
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

                        console.log("Encryption");
                        console.log(encryptedlogin);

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
            $("input").attr("autocomplete", "off");
        });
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
                    $('#txtUserName').val("********").css('color', 'white');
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
            
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
           
        });
    </script>

</head>
<%--<body onload="noBack();" onpageshow="if (event.persisted) noBack();" onunload="">--%>
<body onload="noBack();" onpageshow="if (event.persisted) noBack();">
    	
 <form id="form1" runat="server">
   <header class="site-header header-rti">
		<div class="header-top">
			<div class="logo"><a href="http://www.mazdock.com/">
				<img src="../assets/images/logo.png" alt=""></a></div>
			<h2 class="text-white">MDL - <i>e</i>Connect</h2>
		</div>
	</header>
     <div class="row p-5">
         <div class="container bg-white" style="margin:auto">
             <div class="row">
             <div class="col-6" style="padding: 0px 100px 49px 100px; margin-top:30px">
                 <div class="title">
	           	<h5 class="keepmeincenter"></h5>
                     <div class="row"><h4 style="font-weight:600;margin-top:20px;margin-left:20px">Login</h4></div>
                      <asp:Label ID="lbl_message" runat="server" Style="color: Red; margin-left: 100px"></asp:Label>
                      <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
	         </div>
    <div id="divlogin" runat="server">
	<div class="loginForm">
        <div class="form-group" >
             <span style="font-weight:600">P.No</span>
            <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
            <img style="border-radius:5px;height:40px; box-shadow:0px 0px 8px 3px #00000014;" src="../img/prsn.png"/>
             <asp:TextBox ID="txtUserName"  runat="server" Width="400px" Height="40px" MaxLength="50" class="form-control loginfirld" placeholder="P.No." TabIndex="1" autocomplete="off" ValidationGroup="login"></asp:TextBox>
                                                <asp:HiddenField ID="HDusername" runat="server"  />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="P.No." ValidationGroup="login"
                                                    ControlToValidate="txtUserName"></asp:RequiredFieldValidator>
            </div>
        </div>
          <div class ="form-group">
              <span style="font-weight:600">Password</span>
              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                  <img style="border-radius:5px;height:40px; box-shadow:0px 0px 8px 3px #00000014;" src="../img/key.png" />
                  <asp:TextBox ID="txtPassword" runat="server" Width="450px" Height="40px" class="form-control loginfirld" TextMode="Password" TabIndex="2" ValidationGroup="login"
                                                    autocomplete="off" placeholder="Password"></asp:TextBox>
                                                <asp:HiddenField ID="HDPassword" runat="server" />
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Enter Password" ValidationGroup="login"
                                                    ControlToValidate="txtPassword"></asp:RequiredFieldValidator>
              </div>
          </div>
		<p style="margin:5px !important;font-size:15px;font-weight:600">Verifiaction code (case sensitive) <span>*</span></p>
	</div>
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
        <div class="row captcha-section" id="captcha">
            <p>
                <asp:Image ID="imgCaptcha" runat="server"/>
                <asp:ImageButton ID="ImgbtnRefresh" runat="server" ValidationGroup="captcha"  OnClick="ImgbtnRefresh_Click" ImageUrl="~/img/refress.png" style="margin: -16px 120px 30px;"/>
            </p>
        </div>
        <div class=" row">
            <asp:TextBox ID="txt_login_verify" runat="server" autocomplete="off" placeholder="Captcha" ValidationGroup="login" class="inputtext refbtn" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="3" MaxLength="6"  Style="margin-top: 10px; display: inline-block;box-shadow:0px 0px 8px 5px #00000014;"></asp:TextBox>
        </div>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login" CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please Enter Verification Code</asp:RequiredFieldValidator>
                                         </ContentTemplate>
                                </asp:UpdatePanel>
	<div class="btn">
        	<div class="forgotPassword" style="float:right;">
		<a href="ForgotPassword.aspx" tabindex="5" style="font-size:15px">Forgot Password?</a>
	</div>
	<asp:Button ID="btn_login" runat="server" class="btnn " Text="Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4" OnClientClick="return SubmitsEncry();" style="border-radius:20px;height:40px"/>
	</div>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="login"                                          ShowSummary="False" />
</div>
              <div id="divOTP" runat="server" visible="false">
                <div class="loginForm">
                    <label style="padding-bottom:30px; font-size:12px;font-style:italic;">Note: OTP is sent to the registered mobile number. OTP is valid for 30 minutes only.</label>
                    <br />
                    <br />
                    <asp:Label ID="lblOTP"  runat="server" Text="Enter OTP"></asp:Label>
                    <asp:TextBox ID="txtOTP" runat="server" class="input_field" TextMode="Password" TabIndex="2" ValidationGroup="Submit" autocomplete="off" placeholder="OTP"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please enter OTP" ValidationGroup="Submit"  ControlToValidate="txtOTP">*</asp:RequiredFieldValidator>
                    <div>
                    <asp:LinkButton ID="btn_resend" OnClick="btn_resend_Click" runat="server" Text="Resend OTP"/>
                </div>
                </div>
                <div class="btn">
<%--                    <asp:Button ID="btn_submit" runat="server" class="btnn" Text="Validate" OnClick="btn_submit_Click" ValidationGroup="Submit" TabIndex="4"/>--%>
                    <asp:Button ID="btn_submit" runat="server" class="btnn" Text="Validate" OnClick="btn_login_Click" ValidationGroup="Submit" TabIndex="4"/>
                </div>
            </div>
             </div>
              <div class="col-6" >
                  <img style="margin-top:95px;margin-left:70px; height:370px" src="../img/form.Png" />
             </div>
                  </div>
         </div>    
     </div>
     </form>
       <footer class="site-footer">
    <div class="footer-bottom">
      <div class="">
        <div class="footer-bottom-main">
          <div class="row">
            <div class="col-lg-12">
              <p class="text-center text-white">Copyright © 2022MDL. All Rights Reserved.</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </footer>

  <script src="assets/js/owl.carousel.min.js"></script>
  <script src="assets/js/jquery.easy-ticker.min.js"></script>
  <script src="assets/js/jquery.magnific-popup.min.js"></script>
  <script src="assets/js/custom.js"></script>
<style type="text/css">
	body{
	background: #eff3f6;
}
.loginfirld{
    height:35px;
    border-radius:5px; 
    box-shadow:0px 0px 8px 3px #00000014;
}
/*.container {
    max-width: 390px;
    margin: 0 auto;
    box-shadow: 0px 0px 3px #c5c5c5;
    border-radius: 5px;
    color: #787878;*/
    /*position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);*/
    /*padding: 30px;
    width: 96%;
    background: #fff;
}*/

.toplogo{
      border-bottom: 1px solid #eff3f6;
    padding: 10px 0;
}

/*.container .title{
      text-align: center;
      color: #35528e;
}*/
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
.container .loginForm{
    display: flex;
    flex-wrap: wrap;
    padding: 20px 20px 0 20px;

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
    max-width: 303px;
    display: block;
    border: 1px solid #ddd;
    padding: 15px;
    border-radius: 5px;
    margin: 0 auto 0px;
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
    border-radius: 10px;
    cursor: pointer; 
    width: 400px !important;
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
    justify-content: space-between;
    align-items: center;
    margin-bottom: 10px;
    padding: 0 20px 20px;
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
/*.container::before,
.container::after {
    z-index: -1;
    position: absolute;
    content: "";
    bottom: 15px;
    left: 10px;
    width: 50%;
    top: 80%;
    max-width:300px;
    background: rgba(0, 0, 0, 0.7);
    box-shadow: 0 15px 10px rgba(0, 0, 0, 0.7);
    transform: rotate(-3deg);
  }

  .container::after {
    transform: rotate(3deg);
    right: 10px;
    left: auto;
  }*/

@media (max-width: 480px) {
    .container.loginwrap{padding: 0;}
  }
</style>
</body>
</html>

