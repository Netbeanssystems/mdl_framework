<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="OnlinePortal_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: Balance Confirmation System :: Mazagon Dock Shipbuilders Limited</title>
         <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
<link rel="stylesheet" href="../assets/css/custom.css">
    <%--   End--%>

    <script type="text/javascript" src="../js/aes.js"></script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/functions.js"></script>
    <script src="js/jquery-1.5.1.min.js" type="text/javascript"></script>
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
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();
            if (txtUserName == "") {
                alert('Please enter Vendor Code');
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
    </script>

   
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
        });
    </script>
    <style type="text/css">
        #header {
            border-bottom: 5px solid #35528e;
        }
                #header {
            border-bottom: 5px solid #35528e;
        }
        .inputform{
         height: 40px;
         width: 77% !important;
         box-shadow: 0px 0px 8px 3px #00000014;
        }
        .logimg{
                border-radius: 5px;
                height: 40px;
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
    margin-bottom: 10px;
    padding: 0 10px 20px;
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
    margin-left: 16px;
    height: 39px;
    border:none;
    box-shadow:0px 0px 8px 5px #00000014;
}
.btnsubmit{
    border: none;
    box-shadow: none !important;
}


@media (max-width: 480px) {
    .container.loginwrap{padding: 0;}
  }
    </style>
</head>
<body onload="noBack();" onpageshow="if (event.persisted) noBack();" style="background-color: #ececec;" onunload="">
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
              <div class="row p-5">
         <div class="container bg-white" style="margin:auto; max-width:1200px">
            <div class="row">
               <div class="col-6">
                  <div style="margin:77px 0px 30px 100px" >
                     <h5 class="keepmeincenter"></h5>
                     <div class="row">
                        <h4 style="font-weight:600;margin-top:20px;">Login</h4>
                     </div>
                    <asp:Label ID="lbl_attempt" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label>
                     <div id="divlogin" runat="server">
                        <div class="loginForm">
                           <div class="" >
                              <span style="font-weight:600">P.No</span>
                              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                                 <img class="logimg" src="../img/prsn.png" al=""/>
                                     <asp:TextBox ID="txtUserName" runat="server" MaxLength="50" class="input_field inputform form-control" placeholder="Vendor Code" TabIndex="1"></asp:TextBox>
                                    <asp:HiddenField ID="HDusername" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter vendor code" ValidationGroup="login"
                                        ControlToValidate="txtUserName">*</asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class ="form-group">
                              <span style="font-weight:600">Password</span>
                              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                                 <img  class="logimg" src="../img/key.png"  alt="" />
                                  <asp:TextBox ID="txtPassword" runat="server" class="input_field inputform form-control" TextMode="Password" TabIndex="2"
                                        autocomplete="off" placeholder="पासवर्ड /Password"></asp:TextBox>
                                    <asp:HiddenField ID="HDPassword" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password" ValidationGroup="login"
                                        ControlToValidate="txtPassword">*</asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <p style="margin:5px !important;font-size:15px;font-weight:600">Verifiaction code (case sensitive) <span>*</span></p>
                        </div>
                        <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                           <ContentTemplate>
                              <div class="row captcha-section" id="captcha">
                                 <p>
                                    <asp:Image ID="imgCaptcha" runat="server" />
                                    <asp:ImageButton ID="ImgbtnRefresh" class="captchabtn" runat="server" ValidationGroup="captcha" ImageUrl="../images/refresh.png" OnClick="ImgbtnRefresh_Click" />
                                 </p>
                              </div>
                              <div class=" row">
                                     <asp:TextBox ID="txt_login_verify" runat="server" placeholder="Verification Code"  ValidationGroup="Submit" class="inputtext fillcaptch" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="3"
                                        MaxLength="6" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                              </div>
 <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                        CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                                          </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="btn btnsubmit">
                           <div class="forgotPassword" style="float:right;margin-right:50px">
                              <a href="ForgotPassword.aspx" tabindex="5" style="font-size:15px">Forgot Password?</a>
                           </div>
                           

                            <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4"
                                        OnClientClick="return SubmitsEncry();" />

                        </div>
                        <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ValidationGroup="login"                                          ShowSummary="False" />
                     </div>
                  </div>
               </div>
               <div class="col-6" >
                  <img style="margin-top:95px;margin-left:70px; height:370px" src="../img/form.Png"  alt=""/>
               </div>
            </div>
         </div>
      </div>

        <!--#include file="inc/footer.asp" -->
    </form>
</body>
</html>
