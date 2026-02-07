<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" ViewStateEncryptionMode="Always" Inherits="control_Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>:: Welcome to Mazagon Dock Shipbuilders Limited::</title>


         <%--Added by akash--%>
	<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous">
<link rel="stylesheet" href="../../assets/css/custom.css">
    <%--   End--%>
    <link href="css/reset.css" rel="stylesheet" />
    <link href="css/fluid_grid-16.css" rel="stylesheet" />
    <link href="css/style.css" rel="stylesheet" />
    <link href="css/media.css" rel="stylesheet" />
      <script type="text/javascript" src="../js/aes.js"></script>

      <script type="text/javascript">

        function SubmitsEncry() {

            debugger;
            var txtUserName = document.getElementById("<%=txtUserName.ClientID %>").value.trim();
            var txtpassword = document.getElementById("<%=txtPassword.ClientID %>").value.trim();

            if (txtUserName == "") {
                alert('Please enter UserName');
                return false;
            }
            else if (txtpassword == "") {
                alert('Please enter Password');
                return false;
            }
            else {
                var key = CryptoJS.enc.Utf8.parse('8080808080808080');
                var iv = CryptoJS.enc.Utf8.parse('8080808080808080');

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
    }
    </script>
  

    <script type="text/javascript">
        $(document).ready(function () {
            $('form[autocomplete="off"] input, input[autocomplete="off"]').each(function () {

                var input = this;
                var name = $(input).attr('name');
                var id = $(input).attr('id');

                $(input).removeAttr('name');
                $(input).removeAttr('id');

                setTimeout(function () {
                    $(input).attr('name', name);
                    $(input).attr('id', id);
                }, 1);
            });
        });;
    </script>
    <style>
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
<body>
    <form id="form1" runat="server" autocomplete="off">
                <header class="site-header header-rti">
		<div class="header-top">
			<div class="logo"><a href="http://www.mazdock.com/">
				<img src="../assets/images/logo.png" alt=""></a></div>
			<%--  <p class="text-white">Heading</p>--%>
			<h2 class="text-white"></h2>
		</div>
	</header>

      <div class="row p-5 ">
         <div class="container bg-white" style="margin:auto; max-width:1160px">
               <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
            <div class="row">
               <div class="col-6">
                  <div style="margin:77px 0px 30px 100px" >
                     <h5 class="keepmeincenter"></h5>
                     <div class="row">
                        <h4 style="font-weight:600;margin-top:20px;">Login</h4>
                     </div>
                       <asp:Label ID="lblUserName" runat="server" Text="User Name"></asp:Label>

                     <div id="divlogin" runat="server">
                        <div class="loginForm">
                           <div class="" >
                              <span style="font-weight:600">P.No</span>
                              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:20px">
                                 <img class="logimg" src="../img/prsn.png" al=""/>
                                     <asp:TextBox ID="txtUserName" runat="server" class="input_field inputform form-control" AutoCompleteType="Disabled" autocomplete="off" TabIndex="1"></asp:TextBox>
                                  <asp:HiddenField ID="HDusername" runat="server" />
                                <asp:RequiredFieldValidator ID="rfd1" ControlToValidate="txtUserName" runat="server"
                                    ErrorMessage="Please Enter User Name" Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="submit"></asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <div class ="form-group">
                              <span style="font-weight:600">Password</span>
                              <div style="display: flex;align-items: center; gap: 5px;margin-bottom:15px">
                                 <img  class="logimg" src="../img/key.png"  alt="" />
                                   <asp:TextBox ID="txtPassword" runat="server" class="input_field inputform form-control"  AutoCompleteType="Disabled" TextMode="Password" autocomplete="off" TabIndex="2" ></asp:TextBox>
                                 <asp:HiddenField ID="HDPassword" runat="server" />
                                <asp:RequiredFieldValidator ID="rfd2" ControlToValidate="txtPassword" runat="server"
                                    ErrorMessage="Please Enter Password" Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="submit"></asp:RequiredFieldValidator>
                              </div>
                           </div>
                           <p style="margin:5px !important;font-size:15px;font-weight:600">Verifiaction code (case sensitive) <span>*</span></p>
                        </div>
                        <asp:ScriptManager ID="ScriptManager2" runat="server"></asp:ScriptManager>
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                           <ContentTemplate>
                              <div class="row captcha-section" id="captcha">
                                 <p>
                                     <asp:TextBox ID="btn_c_code" runat="server" border="none"
                                    Enabled="False" Width="50px"></asp:TextBox>
<%--                                    <asp:Image ID="imgCaptcha" runat="server" />--%>
                                      <asp:TextBox ID="txtcapcode" runat="server" TabIndex="3" MaxLength="4" Class="width70 text" ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator28" runat="server" ControlToValidate="txtcapcode"
                                    Display="Dynamic" Class="ErrorMsg" ErrorMessage='Enter Verification Code.'></asp:RequiredFieldValidator>
                                <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="btn_c_code"
                                    Display="Static" ControlToValidate="txtcapcode" ErrorMessage="Please Enter Valid Code."
                                    CssClass="ErrorMsg">Please Enter Valid Code.</asp:CompareValidator>


<%--                                    <asp:ImageButton ID="ImgbtnRefresh" class="captchabtn" runat="server" ValidationGroup="captcha" ImageUrl="../images/refresh.png" OnClick="ImgbtnRefresh_Click" />--%>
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
                              <a href="Forgot_Password.aspx" tabindex="5" style="font-size:15px">Forgot Password?</a>
                           </div>
                             <asp:Button ID="btnSubmit" runat="server" class="btnn" Text="Submit" OnClientClick="return SubmitsEncry();" OnClick="btnSubmit_Click" TabIndex="4"
                                    ValidationGroup="submit" />

                           

                           <%-- <asp:Button ID="btn_login" runat="server" class="btnn" Text="लॉगिन / Login" OnClick="btn_login_Click" ValidationGroup="login" TabIndex="4"
                                        OnClientClick="return SubmitsEncry();" />--%>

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








       <%-- <header>
            <div class="container_16">
                <div class="grid_16">
                    <div class="logo">
                        <a href="login.aspx" title="Mazagon Dock Shipbuilders Limited">
                            <img src="images/logo.jpg" alt="Mazagon Dock Shipbuilders Limited" /></a>
                    </div>
                </div>
            </div>
    </header>--%>
     <%--End--%>
        <%--<div class="clear">
        </div>
        <div class="aboutSection">
            <div class="container_16">
                <div class="titlePage">
                    <h2>Login
                    </h2>
                    <div class="clear">
                    </div>
                </div>
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
                <div class="container">
                    <div class="fullview loginbox">
                        <ul>
                            <li>
                                <label class="formLabel" for="normal">
                                    <span class="star">*</span>
                                </label>--%>
                             
                         <%--   </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label>
                                    <span class="star">*</span>
                                </label>
                               
                            </li>


                            <li>
                                <label>Verification Code</label>
                                
                               
                            </li>
                            <li class="submit">
                               
                                    
                            </li>
                        </ul>
                        <asp:LinkButton ID="lnkForgotPass" runat="server" Text="Forgot Password" PostBackUrl="~/control/Forgot_Password.aspx" TabIndex="5"></asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
        <div class="clear">
        </div>--%>
         <%--Added by akash--%>
  <footer class="site-footer">
    
    <div class="footer-bottom">
      <div class="container">
        <div class="footer-bottom-main">
          <div class="row">
            <div class="col-lg-12">
              <p class="text-center">Copyright © 2022MDL. All Rights Reserved.</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </footer>
 <script src="https://code.jquery.com/jquery-3.6.1.min.js"></script>
  <script src="assets/js/owl.carousel.min.js"></script>
  <script src="assets/js/jquery.easy-ticker.min.js"></script>
  <script src="assets/js/jquery.magnific-popup.min.js"></script>
  <script src="assets/js/custom.js"></script>
     <%--End--%>
       <%-- <footer>
            <div class="container_16">
                <div class="grid_16">
                    <div class="footerWrap">
                        <span class="copyRight">Copyright &copy;
                        <script type="text/javascript">                            var d = new Date(); document.write(d.getFullYear()); </script>
                            MDL. All Rights Reserved.</span> <span class="designBy">Crafted & Cared by <a href="http://ikf.co.in/" target="_blank">
                                <img src="images/ikf-logo.png" alt="Web Design, SEO, Digital Marketing Company in Pune, India - IKF" title="Web Design, SEO, Digital Marketing Company in Pune, India - IKF"></a></span>
                    </div>
                </div>
            </div>
        </footer>--%>
    </form>
</body>
</html>
