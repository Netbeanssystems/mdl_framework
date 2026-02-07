<%@ Page Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="editProfile.aspx.cs" Inherits="MDLJobPortal2016_editProfile" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
 <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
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
    <script src="js/jquery.fancybox.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
	     <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha512-4spG6fNEgZq+Xkasyk7JzL1BDfNsrUpleb/Ei4EsZ5FEMo+v4zogi1s8tgKkeGTeBQldhTR4pHt0db8QCFc6wA==" crossorigin="anonymous" type="text/javascript"></script> 
	<!-- <script src="../js/jquery-ui.min-13.2.js"></script> -->
       <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script> 

    <script type="text/javascript">
        function pageLoad() {
            var dob = document.getElementById("ctl00_ContentPlaceHolder1_txt_date_of_birth");
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:2050',
                dateFormat: 'dd/mm/yy'
            });
        }
    </script>

    <script type="text/javascript">
        function pageLoad() {
            var dob = $('#<%= txt_date_of_birth.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050',
                dateFormat: 'dd/mm/yy'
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

    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div id="">
        <div id="main-content-inner">
            <div class="title-grid">Edit Profile</div>
            <div class="content-grid accordian-wrapper master-pages">
            
                <div id="ShowMsg" runat="server" style="color: green"></div>
                <div class="formholder keepmeleft" id="RegForm" runat="server">
                    <div class="formrow">
                        <p><span class="text-danger">* </span>denotes mandatory fields</p>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_ddl_salutation">सम्बोधन / Salutation <span class="star"></span></label>
                            <asp:DropDownList ID="ddl_salutation" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator1" runat="server">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                <asp:ListItem Value="Dr.">Dr.</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_first_name">पहला नाम / First Name <span class="star">*</span></label>
                            <asp:TextBox ID="txt_first_name" MaxLength="40" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator2" onkeypress="validateKeypressAlpha();" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" CssClass="spanvalid" Display="Dynamic"></asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_first_name" />
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_middle_name">मध्य नाम / Middle Name <span class="star"></span></label>
                            <asp:TextBox ID="txt_middle_name" MaxLength="40" onkeypress="validateKeypressAlpha();" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator4" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_middle_name" CssClass="spanvalid"
                                ValidationExpression="[a-zA-Z ]*$" ErrorMessage="*Allow Only Valid characters: Alphabets and space." Display="Dynamic" />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_middle_name" />
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_last_name">उप नाम / Last Name <span class="star">*</span></label>
                            <asp:TextBox ID="txt_last_name" MaxLength="40" onkeypress="validateKeypressAlpha();" runat="server" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator5" onkeyup="ValidateInput(this);"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_last_name" CssClass="spanvalid"
                                ValidationExpression="[a-zA-Z ]*$" ErrorMessage="*Allow Only Valid characters: Alphabets and space." Display="Dynamic" />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_last_name" />
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_date_of_birth">जन्मतिथि / Date of Birth <span class="star">*</span></label>
                            <asp:TextBox ID="txt_date_of_birth" onkeypress="return false;" runat="server" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator9 ContentPlaceHolder1_RequiredFieldValidator5" onkeyup="validCal(this)"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" CssClass="spanvalid" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth" CssClass="spanvalid"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_ddl_gender">लिंग / Gender <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_gender" runat="server" aria-describedby="ContentPlaceHolder1_rfv_gender">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" CssClass="spanvalid" ErrorMessage="Please select Gender"></asp:RequiredFieldValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_primary_email">मुख्य ईमेल / Primary Email <span class="star">*</span></label>
                            <asp:TextBox ID="txt_primary_email" MaxLength="64" onkeypress="validateKeypressemail();" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator1 ContentPlaceHolder1_RequiredFieldValidator6" runat="server"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_alternate_email">वैकल्पिक ईमेल / Alternate Email</label>
                            <asp:TextBox ID="txt_alternate_email" MaxLength="64" onkeypress="validateKeypressemail();" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator2" runat="server"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" CssClass="spanvalid"></asp:RegularExpressionValidator>
                            <div id="msg_alt_email" runat="server"></div>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_primary_email"> मोबाईल सं / Mobile No <span class="star">*</span></label>
                            <asp:TextBox ID="txt_mobile_no" onkeypress="validateKeypressAllNumber();" runat="server" aria-describedby="ContentPlaceHolder1_revtxt_mobile_no ContentPlaceHolder1_RequiredFieldValidator8" MaxLength="10"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic" CssClass="spanvalid"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revtxt_mobile_no" runat="server" Display="Dynamic" CssClass="spanvalid"
                                ControlToValidate="txt_mobile_no" ErrorMessage="Enter Valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>

                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                TargetControlID="txt_mobile_no" />

                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_mobile_no">वैकल्पिक मोबाईल सं / Alternate Mobile No</label>
                            <asp:TextBox ID="txt_alternate_mobile_no" onkeypress="validateKeypressAllNumber();" aria-describedby="ContentPlaceHolder1_txt_alternate_mobile_no" runat="server" MaxLength="10"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" Display="Dynamic" CssClass="spanvalid"
                                ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter Valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>

                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                TargetControlID="txt_alternate_mobile_no" />
                        </div>
                        <div id="msg_alt_mob" runat="server"></div>

                     <div class="inDiv">
    <fieldset>
        <legend>
            क्या आप शारीरिक रूप से विकलांग है ?<br />
            Are You Physically Disabled?
        </legend>
        <asp:RadioButtonList ID="rbtnPhysicalDisable" runat="server" aria-describedby="ContentPlaceHolder1_rfvrbtnPhysicalDisable" Enabled="false" RepeatDirection="Horizontal">
            <asp:ListItem Value="Y">Yes</asp:ListItem>
            <asp:ListItem Value="N">No</asp:ListItem>
        </asp:RadioButtonList>
        <br />
        <asp:RequiredFieldValidator ID="rfvrbtnPhysicalDisable" runat="server" ControlToValidate="rbtnPhysicalDisable"
            Display="Dynamic" ErrorMessage="Select Physical Disability"></asp:RequiredFieldValidator>
    </fieldset>
</div>

                        <div class="inDiv">
                            <span style="font-size: medium;"><b>NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span>
                            <br />
                            <br />
                        </div>
                        <div class="submitme">
                            <div class="formrow">
                                <div class="inDiv">
                                    <asp:Button ID="btn_update" runat="server" class="button btn-primary" OnClick="btn_Update_Click" Text="Update" />
                                </div>
                            </div>
                        </div>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <style>
    
            
    </style>
</asp:Content>