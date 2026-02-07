<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="MDLJobPortal2016_Registration" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration :: Job Portal :: Mazagon Dock Limited </title>

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
	 <!-- <script src="../../js/jquery-migrate-1.3.0.js"></script> -->
     <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script> 
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        var message = "";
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
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <%--<script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
	<!-- <script src="../../js/jquery-ui.min-13.2.js"></script> -->
    <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script> 
    <script type="text/javascript">
        /*function pageLoad() {
            var dob = document.getElementById("txt_date_of_birth");
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:2050',
                dateFormat: 'dd/mm/yy',
            });
        }*/
function pageLoad() {
    var $txt = $("#<%=txt_date_of_birth.ClientID%>");

    $txt.datepicker({
        changeMonth: true,
        changeYear: true,
        maxDate: 0,
        yearRange: '1940:2025',
        dateFormat: 'dd/mm/yy',
        // Forces the datepicker to grab keyboard focus when opened
        onSelect: function() {
            this.focus(); 
        }
    });

    // This prevents other scripts from "stealing" the arrow key strokes
    $txt.keydown(function(e) {
        var code = e.keyCode || e.which;
        // If Arrow keys (37-40) are pressed, let the datepicker handle it
        if (code >= 37 && code <= 40) {
            return true; 
        }
    });
}
    </script>
	
	

    <script type="text/javascript">  function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }
    </script>

    <!--<script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>-->

    <script>
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>
    <script type="text/javascript">
        function SubmitsEncry() {
            var chaptcha = '<%= Session["captcha"] %>';
            var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();

            if (txt_login_verify != chaptcha) {
                alert("Invalid Captcha !");
                $("#txt_login_verify").val("");
                location.reload();
                return false;
            }
            else {
            }
        }
    </script>
</head>
<body>
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
        <div id="main-content">
            <div id="main-content-inner">
                <div class="title-grid">पंजीकरण/Registration</div>
                <div class="content-grid accordian-wrapper master-pages">
                    <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 100px;"></asp:Label>
                    <div id="ShowMsg" runat="server" style="color: green; font-size: 19px; font-weight: bold"></div>
                    <div class="formholder keepmeleft" id="RegForm" runat="server">
                        <span style="font-size: medium;">पंजीकृत यूजर है ? लॉगिन करने के लिए यहाँ क्लिक करे </span>
                        <br />
                        <span style="font-size: medium;">Already registered user? </span><a href="Login.aspx">Click here to login.</a></br></br>
						
						<p><span class="star">*</span> - Denotes Required fields </p>
						
                                 <span style="font-size: medium;"><b>NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span>
                        <br />
                        <br />
                        <br>
                        <br>
                        <table cellpadding="10">
                            <tr>
                                <td>
                                    <label for="ddl_salutation">सम्बोधन / Salutation <span class="star">*</span></label></td>
                                <td>
								
                                    <asp:DropDownList ID="ddl_salutation" runat="server" CssClass="ddlWidth" aria-describedby="RequiredFieldValidator1">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                               
                                        <asp:ListItem Value="Dr">Dr.</asp:ListItem>
                                    </asp:DropDownList><br/>

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Salutation is a required field</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_first_name">पहला नाम / First Name <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_first_name" runat="server" MaxLength="20" CssClass="txtWidth" onkeyup="ValidateInput(this);" aria-describedby="RequiredFieldValidator2"></asp:TextBox><br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic" style="color: red; display: flex;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : First name is a required field </asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txt_first_name" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_middle_name">मध्य नाम / Middle Name <span class="star"></span></label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_middle_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txt_middle_name" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_last_name">उप नाम / Last Name <span class="star"></span></label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_last_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txt_last_name" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_date_of_birth">जन्मतिथि / Date of Birth <span class="star">*</span></label></td>
                                <td>
                                    <%--<asp:TextBox ID="txt_date_of_birth" runat="server" onkeyup="validCal(this)" CssClass="txtWidth" aria-describedby="RequiredFieldValidator5 RegularExpressionValidator9"></asp:TextBox><br/>--%>
									
									  <asp:TextBox ID="txt_date_of_birth" runat="server" CssClass="txtWidth" aria-describedby="RequiredFieldValidator5 RegularExpressionValidator9"></asp:TextBox>
									  
									

									
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Date of Birth is a required field</asp:RequiredFieldValidator>
									
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth"
                                        ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                        Display="Dynamic"></asp:RegularExpressionValidator></td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="ddl_gender">लिंग / Gender <span class="star">*</span></label></td>
                                <td>
                                    <asp:DropDownList ID="ddl_gender" runat="server" CssClass="ddlWidth" aria-describedby="rfv_gender">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="Male">Male</asp:ListItem>
                                        <asp:ListItem Value="Female">Female</asp:ListItem>
                                    </asp:DropDownList><br/>
                                    <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="Please select Gender" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Gender is a required field</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_primary_email">मुख्य ईमेल / Primary Email <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_primary_email" MaxLength="64" runat="server" CssClass="txtWidth" aria-describedby="RequiredFieldValidator6 RegularExpressionValidator1"></asp:TextBox><br />
									
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Primary Email" ControlToValidate="txt_primary_email" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Primary Email ID is a required field</asp:RequiredFieldValidator>
									
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid Email ID</asp:RegularExpressionValidator></td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_alternate_email">वैकल्पिक ईमेल / Alternate Email</label></td>
                                <td>
                                    <asp:TextBox ID="txt_alternate_email" MaxLength="64" runat="server" CssClass="txtWidth" aria-describedby="RegularExpressionValidator2"></asp:TextBox><br />
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid Alternate Email ID</asp:RegularExpressionValidator>
                                    <div id="msg_alt_email" runat="server"></div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_mobile_no">मोबाईल सं / Mobile No <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth" aria-describedby="RequiredFieldValidator8 revtxt_mobile_no"></asp:TextBox><br />
									
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Mobile No. is a required field</asp:RequiredFieldValidator>
									
                                    <asp:RegularExpressionValidator ID="revtxt_mobile_no" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                        ValidationExpression="[0-9]{10}" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid Mobile No.</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_mobile_no" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_alternate_mobile_no">वैकल्पिक मोबाईल सं /Alternate Mobile No</label></td>
                                <td>
                                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" aria-describedby="revtxt_alternate_mobile_no"></asp:TextBox><br />
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                        ValidationExpression="[0-9]{10}" style="color: red;" Display="Dynamic" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid Alternate Mobile No.</asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_alternate_mobile_no" />
                                </td>
                                <asp:Label ID="msg_alt_mob" runat="server" Visible="false"></asp:Label>
                            </tr>

                            <tr>
                                <td>
                                    <label for="rbtnPhysicalDisable">क्या आप शारीरिक रूप से विकलांग है? / Are You Physically Disable?<span class="star">*</span></label></td>
                                <td>
                                    <asp:RadioButtonList ID="rbtnPhysicalDisable" runat="server" RepeatDirection="Horizontal" aria-describedby="rfvrbtnPhysicalDisable">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                    </asp:RadioButtonList><br/>
                                    <asp:RequiredFieldValidator ID="rfvrbtnPhysicalDisable" runat="server" ControlToValidate="rbtnPhysicalDisable"
                                        Display="Dynamic" ErrorMessage="Select Physical Disability Status" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Physical Disability status is a required field</asp:RequiredFieldValidator></td>
                            </tr>
                            <tr>
                                <td>
                                    <label for="txt_login_verify">Verification Code<span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_login_verify" runat="server" class="inputtext" TabIndex="3" onpaste="return false" ondrag="return false" ondrop="return false"
                                        MaxLength="6" placeholder="Verification Code"></asp:TextBox><br/>
										
										  <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter Verification Code" ControlToValidate="txt_login_verify" Display="Dynamic" style="color: red;"><i class="fa fa-exclamation-circle"></i> Error : Please enter Verification Code</asp:RequiredFieldValidator>--%>
										
									
                                    <asp:UpdatePanel ID="UP1" runat="server">
                                        <ContentTemplate>
                                            <p>
                                                <asp:Image ID="Image1" runat="server" alt="verification code image enter the code shown in the image"/>
												
													<!-- Literal to store CAPTCHA text -->
													<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
													<!-- Audio button -->
													<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>

                                                <asp:ImageButton runat="server" ID="imgrefress" alt="Refresh verification code" OnClick="imgrefress_Click" Style="cursor: pointer; width: 35px;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
												
                                            </p>
                                        </ContentTemplate>
										 <%--<Triggers>
											<asp:PostBackTrigger ControlID="imgrefress" />
										</Triggers>--%>
                                    </asp:UpdatePanel>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                                <td>
                                    <asp:Button ID="btn_submit" runat="server" OnClick="btn_Submit_Click" Text="Submit" class="button btn-primary btn-block" /></td>
                            </tr>
                        </table>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <!--#include file="inc/footer.asp" -->

    <style>
        .txtWidth {
            width: 250px;
        }

        .ddlWidth {
            width: 246px;
        }

        .formholder.keepmeleft select {
            width: 246px;
        }
    </style>
</body>
<script type="text/javascript">

    <%--For Refreshing Captcha - By Ankit 15.05.2023--%>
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