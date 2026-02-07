<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="MDLJobPortal2016_ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <title>Forgot Password : Online Portal for Apprentice School</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/validation/Validation.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III-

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
    <script src="fancyeffect/js/jquery.fancybox.js"></script>

    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <%--<script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
  <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script>




        <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
    <script>
        $(document).ready(function () {
            document.getElementById('imgCaptcha').ondragstart = function () { return false; };
            $("input").attr("autocomplete", "off");
        });

        function SubmitsEncry() {
            var chaptcha = '<%= Session["captchahash"] %>';
            var txtUserName = document.getElementById("<%=txt_username.ClientID %>").value.trim();
         //   var txt_login_verify = document.getElementById("<%=txt_code.ClientID %>").value.trim();
            var txt_login_verify = sha512(document.forms[0].txt_code.value);
            document.forms[0].HDcaptcha.value = txt_login_verify;

            if (txtUserName == "") {
                alert('Please enter Email ID');
				txtUserName.focus();
                return false;
            }
            else if (txt_login_verify != chaptcha) {
                alert("Invalid Captcha !");
				(txt_login_verify.focus();
                $("#txtUserName").val("");
                $("#txt_login_verify").val("");
                $("#txtPassword").val("");
                location.reload();
                return false;
            }
        }
    </script>


    <style>
        .captchabtn {
            height: 35px;
            width: 35px !important;
            margin-top: -27px !important;
        }

        .captcha-section {
            display: flex;
            flex-wrap: wrap;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 10px;
            padding: 0 20px 20px;
        }

            .captcha-section p {
                /* max-width: 100px;
                border: 1px solid #ddd;
                padding: 15px;*/
                width: 100%;
                border-radius: 5px;
                margin-left: -32px
            }

            /*.captcha-section input {
                max-width: 115px;*/
                /*   border: 1px solid #ddd;*/
                /*padding: 17px;
                border-radius: 5px;
            }*/
			
			#txt_username, #txt_code{
		 width:100% !important;
		 }
		 .input-group{
		 display:block;
		 }
		
		  @media (max-width: 480px) { 
          .batterlogs {
            width: auto; 
			margin: 0px 10px;
          }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!--#include file="inc/header.asp" -->
        <div id="main-content">
            <div id="main-content-inner" style="padding: 30px 0 50px 0;">
                <div class="batterlogs">
                    <h2 style="background: #192c64;
    text-align: center; color: white;padding: 5px;">
                        <asp:Label ID="lbl_message" runat="server" Text="Forgot Password" ></asp:Label></h2>
						<p> <span class="star">*</span> - Denotes Mandatory fields </p>
                    <div id="divlogin">
						  <div class="loginForm">                      
                           
                                  <asp:HiddenField ID="HDcaptcha" runat="server" />
                                <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="15px" ForeColor="red"></asp:Label>
								
							<div class="form-group">
                            
                                <label for="txt_username"> <i class="fa fa-envelope-o" aria-hidden="true"></i> Email Id <span class="star">*</span> </label>
								
								<div class="input-group">
                             
									<asp:TextBox ID="txt_username" runat="server"  onkeypress="" class="width200" placeholder="Primary Email ID" onblur="if (!/^[A-Za-z0-9@.]*$/.test(this.value)) { this.value = ''; }"  autocomplete="off" MaxLength="64" aria-describedby="rfv_txt_username rev_txt_username"></asp:TextBox>
									<asp:RequiredFieldValidator ID="rfv_txt_username" runat="server" ErrorMessage="Please enter Email ID"
										ControlToValidate="txt_username" Display="Dynamic" style="color:red;" SetFocusOnError="True" Font-Bold="true"><i class="fa fa-exclamation-circle"aria-hidden="true" ></i> Error : Email ID is a required field</asp:RequiredFieldValidator>
										
									<asp:RegularExpressionValidator
										ID="rev_txt_username" runat="server" ErrorMessage="Please enter valid Email Id" style="color:red;"
										ControlToValidate="txt_username"
										ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" SetFocusOnError="True" Font-Bold="true"><i class="fa fa-exclamation-circle" aria-hidden="true" ></i> Error : Invalid Email ID</asp:RegularExpressionValidator>
								</div>
							</div>
							<div class="form-group">
                           
                                <label class="formLabel" for="txt-code">
                                     <i class="fa fa-key" aria-hidden="true"></i> Verification Code <span class="star">*</span> (Case Sensitive) </label>
                          
                                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                <asp:UpdatePanel ID="UP1" runat="server" UpdateMode="Always">
                                    <ContentTemplate>
                                       
                                                <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
											
												<!-- Literal to store CAPTCHA text -->
												<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
												<!-- Audio button -->
												<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;" tabindex="0">🔊 </button>
												
                                                <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" CssClass="captchabtn" Style="margin-bottom:-10px; cursor: pointer;" ImageUrl="~/refresh_new.png"  alt="Refresh CAPTCHA image"/>
                                           
                                     
								
                                    </ContentTemplate>
                                     <%--<Triggers >
                                        <asp:PostBackTrigger ControlID="imgrefress" />
                                    </Triggers>--%>
                                    
                                </asp:UpdatePanel>                       
						                              
								
								 <div class="input-group">
									<asp:TextBox ID="txt_code" autocomplete="off" runat="server" MaxLength="6" placeholder="Verification Code" aria-describedby="info RequiredFieldValidator2"></asp:TextBox>
									<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="test" ErrorMessage="Please enter security code" ControlToValidate="txt_code" Font-Bold="true" ForeColor="Red" setfocusonerror="true"><i class="fa fa-exclamation-circle"aria-hidden="true" Display="Dynamic" ></i>Error: Verification Code is a required field</asp:RequiredFieldValidator>								
									<span class="distfrmabove" id="info">(Please type the Verification Code)</span>
								
								</div>
							 </div>
							 
                          <div class="form-group">
                            <div class="submtbtn">
                                <asp:Button ID="btn_for_pass" runat="server" class="button btn-primary btn-block bt-lg" Text="Confirm"
                                    OnClick="btn_for_pass_Click" OnClientClick="return SubmitsEncry();" ValidationGroup="test" align="right" />
                            </div>
                            <div class="rtalign">
                                <a href="login.aspx" style="font-size: 18px; font-weight: bold">Click to login</a>
                          
                            
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    ShowSummary="False" />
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

<script type="text/javascript">


    $("#ImgbtnRefresh").click(function () {
        resetCaptchaImage();
    });

    function resetCaptchaImage() {
        var d = new Date();
        $("#Image1").attr("src", "../image_generater.ashx?" + d.getTime());
    }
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

 <script type="text/javascript">
 function SetFocusBack() {
        $("#<%= imgrefress.ClientID %>").focus();

        // Example: change attributes
        $("#<%= imgrefress.ClientID %>").attr("UseSubmitBehavior", "False");
        $("#<%= imgrefress.ClientID %>").attr("CausesValidation", "False");
    }

    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
        SetFocusBack();
    });
</script>

</html>
