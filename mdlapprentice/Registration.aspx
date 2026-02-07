<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="MDLJobPortal2016_Registration" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <title>Registration :: Job Portal :: Mazagon Dock Limited </title>

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
	<script src="../../js/jquery-migrate-1.3.0.js"></script>
   <!-- <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script> -->
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="../assets/css/custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/validation/Validation.js"></script>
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
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
	<script src="../../js/jquery-ui.min-13.2.js"></script>
<!-- <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script> -->





   <!-- <script type="text/javascript">
        $(function () {
            $("#<%=txt_date_of_birth.ClientID %>").datepicker({
                changeMonth: true,
                changeYear: true,
				dateFormat: "mm/dd/yy",
                maxDate: '0',
                yearRange: '1940:<%= DateTime.Now.Year %>'
            });
        });
    </script>-->

    <script type="text/javascript">  
        function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }
    </script>

    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>

    <script>
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
        });
    </script>

    <style>
        .captchabtn {
            height: 35px;
            width: 35px !important;
            margin-top: -27px !important;
        }
    </style>
</head>
<body>
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
        <div id="main-content">
            <div id="main-content-inner">
                <h1 class="title-grid">पंजीकरण / Registration </h1>
                <div class="content-grid accordian-wrapper master-pages">
                    <div id="ShowMsg" runat="server" style="color: green; font-size: large; font-weight: bold; margin-bottom: 10px;"></div>
                    <asp:Label ID="lbl_attempt" runat="server" Font-Size="Large" Font-Bold="true" Style="color: Red; margin-left: 100px;"></asp:Label>
                    <div class="formholder keepmeleft" id="RegForm" runat="server">
                        <span style="font-size: medium;">पंजीकृत यूजर है ? लॉगिन करने के लिए यहाँ <a href="Login.aspx">क्लिक करे.</a>
                            <br />
                            <br />
                            Already registered user? <a href="Login.aspx">Click here to login.</a>
                        </span>
						<br/>
						
                        <br />
                        
                        <span style="font-size: medium;"><b>NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span>
						<p>(<span class="astricks">*</span>) Information Required</p>
                        <br />
                        <br />
                        <div class="fmBlc">
                            <div class="fmCld" >
                                <label for="ddl_salutation"> Salutation <span class="star">*</span></label>
                                <asp:DropDownList name="ddl_salutation" ID="ddl_salutation" aria-describedby="RequiredFieldValidator1" runat="server">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                    <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                    <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                    <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                    <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="reg" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Salutation is a required field</asp:RequiredFieldValidator>
                           </div  >
                            <div class="fmCld" >
                                <label for="txt_first_name">First Name <span class="star">*</span></label>
                                <asp:TextBox ID="txt_first_name" autocomplete="off" runat="server" aria-describedby="txt_first_name1" MaxLength="64" onkeyup="ValidateInput(this);"></asp:TextBox><br />
								
                                <asp:RequiredFieldValidator ID="txt_first_name1" ValidationGroup="reg" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : First name is a required field</asp:RequiredFieldValidator>
								
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                    TargetControlID="txt_first_name" />
                           </div  >
                            <div class="fmCld" >
                                <label for="txt_middle_name">Middle Name <span class="star"></span></label>
                                <asp:TextBox ID="txt_middle_name" autocomplete="off" runat="server" MaxLength="64" onkeyup="ValidateInput(this);"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                    TargetControlID="txt_middle_name" />
                           </div  >
                            <div class="fmCld" >
                                <label for="txt_last_name">Last Name <span class="star">*</span></label>
                                <asp:TextBox ID="txt_last_name" autocomplete="off" runat="server" MaxLength="64" aria-describedby="txt_last_name1" onkeyup="ValidateInput(this);"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="txt_last_name1" ValidationGroup="reg" runat="server" ErrorMessage="Enter Last  Name" ControlToValidate="txt_last_name" Display="Dynamic"  style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Last name is a required field</asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                    TargetControlID="txt_last_name" />
                           </div  >
                            <div class="fmCld" >
                                <label for="txt_date_of_birth">Date of Birth <span class="star">*</span></label>
                                <asp:TextBox ID="txt_date_of_birth" autocomplete="off" aria-describedby="txt_date_of_birth1 RegularExpressionValidator9" aria-label="Choose Date" runat="server" type="date" onkeyup="validCal(this)"></asp:TextBox>
								
                                <asp:RequiredFieldValidator ID="txt_date_of_birth1" ValidationGroup="reg" aria-describedby="RegularExpressionValidator9"  runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"  style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Date of Birth is a required field</asp:RequiredFieldValidator>
								
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth"  role="dialog" aria-modal="true" aria-label="Choose Date" placeholder="mm/dd/yyyy"
                                    ErrorMessage="Date format in MM/DD/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ></asp:RegularExpressionValidator>
                           </div  >
                            <div class="fmCld" >
                                <label for="ddl_gender">Gender <span class="star">*</span></label>
                                <asp:DropDownList ID="ddl_gender" runat="server" aria-describedby="rfv_gender">
                                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                                    <asp:ListItem Value="Male">Male</asp:ListItem>
                                    <asp:ListItem Value="Female">Female</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_gender" ValidationGroup="reg" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="Please select Gender" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Gender is a required field</asp:RequiredFieldValidator>
                           </div  >



                            <div class="fmCld" >
                                <label for="txt_primary_email">Primary Email <span class="star">*</span></label>
                                <asp:TextBox ID="txt_primary_email" autocomplete="off" runat="server" aria-describedby="txt_primary_email1 RegularExpressionValidator1" MaxLength="64"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="txt_primary_email1" ValidationGroup="reg" runat="server" ErrorMessage="Enter Email" ControlToValidate="txt_primary_email" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Primary Email ID is a required field</asp:RequiredFieldValidator>
								
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid Primary Email ID</asp:RegularExpressionValidator>
                           </div  >
                            <div class="fmCld" >
                                <label for="txt_alternate_email">Alternate Email</label>
                                <asp:TextBox ID="txt_alternate_email" aria-describedby="txt_alternate_email1" autocomplete="off" runat="server" MaxLength="64"></asp:TextBox><br />
                                <asp:RegularExpressionValidator ID="txt_alternate_email1" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid alternate Email ID</asp:RegularExpressionValidator>
                                <div id="msg_alt_email" runat="server"></div>
                           </div  >
                            <div class="fmCld" >
                                <label for="txt_mobile_no">Mobile No <span class="star">*</span></label>
                                <asp:TextBox ID="txt_mobile_no" aria-describedby="txt_mobile_no1 revtxt_mobile_no1" autocomplete="off" runat="server" MaxLength="10"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="txt_mobile_no1" ValidationGroup="reg" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Mobile No. is a required field</asp:RequiredFieldValidator>
								
                                <asp:RegularExpressionValidator ID="revtxt_mobile_no1" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                    ValidationExpression="[0-9]{10}" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid Mobile No.</asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                    TargetControlID="txt_mobile_no" />

                           </div  >
                            <div class="fmCld" >
                                <label for="txt_alternate_mobile_no">Alternate Mobile No</label>
                                <asp:TextBox ID="txt_alternate_mobile_no" autocomplete="off"  aria-describedby="txt_alternate_mobile_no1" runat="server" MaxLength="10"></asp:TextBox><br />
                                <asp:RegularExpressionValidator ID="txt_alternate_mobile_no1" runat="server" ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                    ValidationExpression="[0-9]{10}" Display="Dynamic" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Invalid alternate Mobile No</asp:RegularExpressionValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                    TargetControlID="txt_alternate_mobile_no" />
                           </div  >
                            <div id="msg_alt_mob" runat="server"></div>
                            <div class="fmCld">
    <fieldset>
        <legend>Are You Physically disabled ?<span class="star">*</span></legend>
        <asp:RadioButtonList ID="rbtnPhysicalDisable" runat="server" RepeatDirection="Horizontal" aria-describedby="rfvrbtnPhysicalDisable">
            <asp:ListItem Value="Y">Yes</asp:ListItem>
            <asp:ListItem Value="N">No</asp:ListItem>
        </asp:RadioButtonList>
    </fieldset>
    <asp:RequiredFieldValidator ValidationGroup="reg" ID="rfvrbtnPhysicalDisable" runat="server" ControlToValidate="rbtnPhysicalDisable"
        Display="Dynamic" ErrorMessage="Select Physical Disability Status" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Physical Disability Status is a required field</asp:RequiredFieldValidator>
</div>

                            <div class="fmCld" >
                                <label for="txt_login_verify">Verification Code<span class="star">*</span>(Case Sensitive)</label>
                                <asp:TextBox ID="txt_login_verify" autocomplete="off" runat="server" class="inputtext"  tabindex="0" onpaste="return false" ondrag="return false" ondrop="return false"
                                    MaxLength="6" placeholder="Verification Code"></asp:TextBox>

                                <%-- <asp:RequiredFieldValidator  ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic"
                                    CssClass="ErrorMsg" ControlToValidate="txt_login_verify" style="color: red;" setfocusonerror="true"><i class="fa fa-exclamation-circle"></i> Error : Please enter Verification Code</asp:RequiredFieldValidator>--%>

                                <asp:UpdatePanel ID="UP1" runat="server">
                                    <ContentTemplate>
                                        <p>
                                            <%--  <asp:Image ID="Image1" alt="verification code image enter the code shown in the image" runat="server" ImageUrl="../image_generater.ashx" />
                                            <img id="ImgbtnRefresh" class="captchabtn" style="margin-left: 88%; cursor: pointer;" src="../refresh_new.png" alt="verification code image enter the code shown in the image" />--%>
                                            <asp:Image ID="Image1" runat="server" alt="verification code enter the code shown in the image"/>
											 <td valign="middle">
												<!-- Literal to store CAPTCHA text -->
												<asp:Literal ID="litCaptchaText" runat="server" EnableViewState="false" />
												<!-- Audio button -->
												<button type="button" onclick="speakCaptcha()" style="height: 33px; width: 33px;">🔊 </button>
											</td>
                                            <asp:ImageButton runat="server" ID="imgrefress" alt="Refresh verification code" OnClick="imgrefress_Click" CssClass="captchabtn" Style="margin-left: 88%; cursor: pointer;" ImageUrl="~/refresh_new.png" />
                                        </p>
                                    </ContentTemplate>
                                    
                                </asp:UpdatePanel>


                           </div  >
                            <div class="submitme">
                                <div class="fmBlc">
                                    <div class="fmCld" >
                                        <asp:Button ID="btn_submit" runat="server" ValidationGroup="reg" OnClick="btn_Submit_Click" Text="Submit" />
                                   </div  >
                                </div >
                           </div  >
                        </div >
                    </div>
                </div>
            </div>
        </div>


    </form>
    <!--#include file="inc/footer.asp" -->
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
