<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="OnlinePortal_Registration" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration :: Job Portal :: Mazagon Dock Limited </title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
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
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function pageLoad() {
            var dob = document.getElementById("txt_date_of_birth");
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:2050'
            });

            var DateOfRetirement = document.getElementById("txtDateOfRetirement");
            $(DateOfRetirement).datepicker(
                {
                    changeMonth: true,
                    changeYear: true,
                    maxDate: '0',
                    yearRange: '1940:2050'
                });
        }
    </script>

    <script type="text/javascript">  function ValidateInput(obj) {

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


</head>
<body>
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
        <div id="main-content">
            <div id="main-content-inner">
                <div class="title-grid">पंजीकरण/Registration</div>
                <div class="content-grid accordian-wrapper master-pages">
                    <div id="ShowMsg" runat="server" style="color: green"></div>
                    <div class="formholder keepmeleft" id="RegForm" runat="server">
                        पंजीकृत यूजर है ? लॉगिन करने के लिए यहाँ क्लिक करे
                        <br />
                        Already registered user? <a href="Welcome.aspx">Click here to login.</a>
                        <br>
                        <table cellpadding="10">
                            <tr>
                                <td>
                                    <label>सम्बोधन / Salutation <span class="star">*</span></label></td>
                                <td>
                                    <asp:DropDownList ID="ddl_salutation" runat="server" CssClass="ddlWidth">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                        <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                        <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                        <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                        <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                                    </asp:DropDownList>

                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="<br/>Please select Salutation" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>पहला नाम / First Name <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_first_name" runat="server" MaxLength="20" CssClass="txtWidth" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txt_first_name" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>मध्य नाम / Middle Name </label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_middle_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txt_middle_name" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>उप नाम / Last Name <span class="star">*</span></label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_last_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox><br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter Last Name" ControlToValidate="txt_last_name" Display="Dynamic"></asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txt_last_name" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>Permanent Address <span class="star">*</span></label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPAddress" runat="server" MaxLength="500" CssClass="txtWidth"></asp:TextBox><br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="<br/>Enter Permanent Address" ControlToValidate="txtPAddress" Display="Dynamic"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>Correspondence Address </label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtCAddress" runat="server" MaxLength="500" CssClass="txtWidth"></asp:TextBox>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <label>Landline No.</label></td>
                                <td>
                                    <asp:TextBox ID="txtLandlineNo" runat="server" MaxLength="15" CssClass="txtWidth"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>मोबाईल सं / Mobile No <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="revtxt_mobile_no" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                        ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_mobile_no" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>वैकल्पिक मोबाईल सं /Alternate Mobile No</label></td>
                                <td>
                                    <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                                    <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                        ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                        TargetControlID="txt_alternate_mobile_no" />
                                </td>
                                <asp:Label ID="msg_alt_mob" runat="server" Visible="false"></asp:Label>
                            </tr>

                            <tr>
                                <td>
                                    <label>मुख्य ईमेल / Primary Email <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_primary_email" runat="server" CssClass="txtWidth"></asp:TextBox><br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Primary Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="<br/>Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator></td>
                            </tr>
                            <tr>
                                <td>
                                    <label>वैकल्पिक ईमेल / Alternate Email</label></td>
                                <td>
                                    <asp:TextBox ID="txt_alternate_email" runat="server" CssClass="txtWidth"></asp:TextBox><br />
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                                    <div id="msg_alt_email" runat="server"></div>
                                </td>
                            </tr>


                            <tr>
                                <td>
                                    <label>जन्मतिथि / Date of Birth <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txt_date_of_birth" runat="server" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="<br/>Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth"
                                        ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                        Display="Dynamic"></asp:RegularExpressionValidator></td>
                            </tr>
                            <tr>
                                <td>
                                    <label>लिंग / Gender <span class="star">*</span></label></td>
                                <td>
                                    <asp:DropDownList ID="ddl_gender" runat="server" CssClass="ddlWidth">
                                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                                        <asp:ListItem Value="Male">Male</asp:ListItem>
                                        <asp:ListItem Value="Female">Female</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="<br/>Please select Gender"></asp:RequiredFieldValidator></td>
                            </tr>

                            <tr>
                                <td>
                                    <label>क्या आप शारीरिक रूप से विकलांग है / Are You Phisical Disable<span class="star">*</span></label></td>
                                <td>
                                    <asp:RadioButtonList ID="rbtnPhysicalDisable" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                                        <asp:ListItem Value="N">No</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="rfvrbtnPhysicalDisable" runat="server" ControlToValidate="rbtnPhysicalDisable"
                                        Display="Dynamic" ErrorMessage="Select Phisical Disable"></asp:RequiredFieldValidator></td>
                            </tr>


                            <tr>
                                <td>
                                    <label>Category<span class="star">*</span></label></td>
                                <td>
                                    <asp:RadioButtonList ID="rbtnCategory" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Value="Executive">Executive</asp:ListItem>
                                        <asp:ListItem Value="Non-Executive">Non-Executive</asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="rbtnCategory"
                                        Display="Dynamic" ErrorMessage="Select Category"></asp:RequiredFieldValidator></td>
                            </tr>


                            <tr>
                                <td>
                                    <label>Date of Retirement <span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txtDateOfRetirement" runat="server" onkeyup="validCal(this)" CssClass="txtWidth"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="<br/>Enter Date of Retirement" ControlToValidate="txtDateOfRetirement" Display="Dynamic"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txtDateOfRetirement"
                                        ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                        Display="Dynamic"></asp:RegularExpressionValidator></td>
                            </tr>

                            <tr>
                                <td>
                                    <label>Family Members</label></td>
                                <td>
                                    <asp:TextBox ID="txtFamillyMembers" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <label>Pension ID<span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txtPensionID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="<br/>Enter Pension ID" ControlToValidate="txtPensionID" Display="Dynamic"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>Corpus Amount</label></td>
                                <td>
                                    <asp:TextBox ID="txtCorpusAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers"
                                        TargetControlID="txtCorpusAmount" />
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <label>Annuity Amount</label></td>
                                <td>
                                    <asp:TextBox ID="txtAnnuityAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers"
                                        TargetControlID="txtAnnuityAmount" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <label>Current Rate of Interest<span class="star">*</span></label></td>
                                <td>
                                    <asp:TextBox ID="txtCurrentRateOfInterest" runat="server" MaxLength="20" CssClass="txtWidth"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers"
                                        TargetControlID="txtCurrentRateOfInterest" />
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <label>PRMS ID </label>
                                </td>
                                <td><a href="a_PRMS">Click here to view link</a></td>
                            </tr>

                            <tr>
                                <td>
                                    <label>list of hospitals </label>
                                </td>
                                <td><a href="a_PRMS">Click here to view link</a></td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Image ID="Image1" runat="server" />
                                    <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%;width:35px; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_login_verify" runat="server" class="form-control" TabIndex="2" ValidationGroup="login"
                                        autocomplete="off" placeholder="Answer"></asp:TextBox></td>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Enter Verification Code" ValidationGroup="login"
                                    ControlToValidate="txt_login_verify" Display="Dynamic">*</asp:RequiredFieldValidator>
                            </tr>


                            <tr>
                                <td></td>
                                <td>
                                    <asp:Button ID="btn_submit" runat="server" OnClick="btn_Submit_Click" Text="Submit" /></td>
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
</html>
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
    function SubmitsEncry() {
        var chaptcha = '<%= Session["captcha"] %>';
        var txt_login_verify = document.getElementById("<%=txt_login_verify.ClientID %>").value.trim();
        if (txt_login_verify != chaptcha) {
            alert("invalid chaptcha !");
            $("#txt_login_verify").val("");
            location.reload();
            //resetCaptchaImage();
            return false;
        }

    }
</script>
