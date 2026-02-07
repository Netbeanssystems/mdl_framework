<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="MDLApprentice_control_Login" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: Job Portal :: Mazagon Dock Limited</title>
        <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
<link rel="stylesheet" href="../../assets/css/custom.css">
    <%--   End--%>

    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../../js/aes.js"></script>
    <script type="text/javascript">
        function SubmitsEncry() {
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txt_password.ClientID %>").value.trim();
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
                document.getElementById("<%=txt_username.ClientID %>").value = encryptedlogin;

                        var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtpassword), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                        document.getElementById("<%=HDPassword.ClientID %>").value = encryptedpassword;
                document.getElementById("<%=txt_password.ClientID %>").value = encryptedpassword;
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
    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="../js/functions.js"></script>
    <script src="../js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_login").click(function (e) {
                var En = $('#txt_username').val();
                if (En != '') {
                    $('#txt_username').val("********").css('color', 'white');
                    $('#hf_1').val(Write_data(En));
                }
                var En_1 = $('#txt_password').val();
                if (En_1 != '') {
                    $('#txt_password').val(Write_data(En_1));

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
         width: 142% !important;
         box-shadow: 0px 0px 8px 3px #00000014;
         color:#000000 !important;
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
    <form id="form1" runat="server">
        <!--#include file="../inc/login.asp" -->
        <div class="row p-5">
         <div class="container bg-white" style="margin:auto; max-width:1200px">
            <div class="row">
               <div class="col-6">
                  <div style="margin:77px 0px 30px 100px" >
                     <h5 class="keepmeincenter"></h5>
                     <div class="row">
                        <h4 style="font-weight:600;margin-top:20px;">Login</h4>
                     </div>
                         <div style="margin-bottom: 20px;">
                       <asp:Label ID="lbl_message" runat="server" Style="color: Red;"></asp:Label>
                        <asp:Label ID="lbl_attempt" runat="server" Style="color: Red;margin-left:50px;"></asp:Label>
                    </div>
                             <div id="divlogin" runat="server">
                        <div class="loginForm">
                           <div class="" >
                              <span style="font-weight:600">P.No</span>
                              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                                 <img class="logimg" src="../../img/prsn.png" al=""/>
                                    <asp:TextBox ID="txt_username" runat="server" class="input_field inputform form-control" placeholder="यूजर का नाम / Username" TabIndex="1" ValidationGroup="login"></asp:TextBox>
                                <asp:HiddenField ID="HDusername" runat="server" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter username"
                                    ControlToValidate="txt_username">Please enter Username</asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class ="form-group">
                              <span style="font-weight:600">Password</span>
                              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                                 <img  class="logimg" src="../../img/key.png"  alt="" />
                                      <asp:TextBox ID="txt_password" runat="server" class="input_field inputform form-control" TextMode="Password" autocomplete="off" placeholder="पासवर्ड / Password" TabIndex="2" ValidationGroup="login"></asp:TextBox>
                                <asp:HiddenField ID="HDPassword" runat="server" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please enter password"
                                    ControlToValidate="txt_password">Please enter Password</asp:RequiredFieldValidator>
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
                                 <asp:ImageButton ID="ImgbtnRefresh"  class="captchabtn" runat="server" ValidationGroup="captcha" ImageUrl="~/img/refress.png" OnClick="ImgbtnRefresh_Click" />
                                 </p>
                              </div>
                              <div class=" row">
                                  <asp:TextBox ID="txt_login_verify" runat="server" ValidationGroup="Submit" class="inputtext fillcaptch" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" placeholder="Verification Code"  Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                              </div>
 <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                        CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                                          </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="btn btnsubmit">
                           <div class="forgotPassword" style="float:right;margin-right:50px">
                              <a href="forgot_Password.aspx" tabindex="5" style="font-size:15px">Forgot Password?</a>
                           </div>
                              <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" OnClientClick="return SubmitsEncry();" TabIndex="4" ValidationGroup="login" />
                                <span class="star"></span>
                           

                        </div>
                        <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ValidationGroup="login"                                          ShowSummary="False" />
                     </div>
                  </div>
               </div>
               <div class="col-6" >
                  <img style="margin-top:95px;margin-left:70px; height:370px" src="../../img/form.Png"  alt=""/>
               </div>
            </div>
         </div>
      </div>











     <%--    <div class="mid-content contracts">
			<div class="container">
        <div id="main-content">
            <h3 class="keepmeincenter">Mazagon Dock Shipbuilders Limited</h3>
            <div id="main-content-inner" style="padding: 30px 0 50px 0">
                <div class="batterlogs">
                    <h3>लॉगिन / Login</h3>
                    <div class="holdlogsin">
                        <ul>
                            <li>
                               
                            </li>
                            <li>
                                <label>यूजर का नाम / Username</label>
                                <i class="fa fa-user" aria-hidden="true"></i>
                              
                            </li>
                            <li>
                                <label>पासवर्ड / Password</label>
                                <i class="fa fa-key" aria-hidden="true"></i>
                            
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    Verification Code (Case Sensitive) <span class="star">*</span></label>
                            </li>
                            <li>
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                        <table>
                                            <tr>
                                                <td style="height: 50px; width: 100px;">
                                                </td>
                                                <td valign="middle">
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                            </li>
                            <li class="submtbtn">
                              
                                <asp:HiddenField ID="hf_1" runat="server" />
                                <a href="../control/forgot_password.aspx" tabindex="5">पासवर्ड भूल गए ? / Forgot Password?</a>
                            </li>
                            <li>
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
                </div>
                </div>--%>
        <!--#include file="../inc/footer.asp" -->
    </form>
</body>
</html>
