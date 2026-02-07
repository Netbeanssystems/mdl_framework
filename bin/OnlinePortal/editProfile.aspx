<%@ Page Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="editProfile.aspx.cs" Inherits="MDLJobPortal2016_editProfile" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link rel="stylesheet" href="css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>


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
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script src="js/jquery.fancybox.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        function pageLoad() {
            //  var dob = document.getElementById("txt_date_of_birth");
            var dob = $('#<%= txt_date_of_birth.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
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

    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div id="div_Profile" runat="server">
        <div id="main-content-inner">
            <div class="title-grid">Edit Profile</div>
    <h3> <div id="ShowMsg" runat="server" style="color: green"></div></h3>
            <div class="content-grid accordian-wrapper master-pages">
                <div class="formholder keepmeleft" id="RegForm" runat="server">
                    <ul>
                        <li>
                            <label>सम्बोधन / Salutation <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_salutation" runat="server" Enabled="false">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>पहला नाम / First Name <span class="star">*</span></label>
                            <asp:TextBox ID="txt_first_name" runat="server" onkeyup="ValidateInput(this);" Enabled="false"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" CssClass="spanvalid" Display="Dynamic"></asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_first_name" />
                        </li>
                        <li>
                            <label>मध्य नाम / Middle Name <span class="star"></span></label>
                            <asp:TextBox ID="txt_middle_name" runat="server" onkeyup="ValidateInput(this);" Enabled="false"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_middle_name" CssClass="spanvalid"
                                ValidationExpression="[a-zA-Z ]*$" ErrorMessage="*Allow Only Valid characters: Alphabets and space." Display="Dynamic" />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_middle_name" />
                        </li>
                        <li>
                            <label>उप नाम / Last Name <span class="star"></span>*</label>
                            <asp:TextBox ID="txt_last_name" runat="server" onkeyup="ValidateInput(this);" Enabled="false"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter Last Name" ControlToValidate="txt_last_name" CssClass="spanvalid" Display="Dynamic">
                            </asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_last_name" />
                        </li>
                        <li>
                            <label>Permanent Address <span class="star">*</span></label>
                            <asp:TextBox ID="txtPAddress" runat="server" MaxLength="500" CssClass="txtWidth" Enabled="false"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Enter Permanent Address" ControlToValidate="txtPAddress" CssClass="spanvalid" Display="Dynamic">
                            </asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Correspondence Address</label>
                            <asp:TextBox ID="txtCAddress" runat="server" MaxLength="500" CssClass="txtWidth" Enabled="false"></asp:TextBox>
                        </li>
                        <li>
                            <label>Landline No.<span class="star">*</span></label>
                            <asp:TextBox ID="txtLandlineNo" runat="server" MaxLength="15" CssClass="txtWidth" Enabled="false"></asp:TextBox>
                        </li>
                        <li>
                            <label>मोबाईल सं / Mobile No <span class="star">*</span></label>
                            <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" Enabled="false"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic" CssClass="spanvalid"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revtxt_mobile_no" runat="server" Display="Dynamic" CssClass="spanvalid"
                                ControlToValidate="txt_mobile_no" ErrorMessage="Enter Valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                TargetControlID="txt_mobile_no" />
                        </li>
                        <li>
                            <label>वैकल्पिक मोबाईल सं / Alternate Mobile No</label>
                            <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" Enabled="false"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" Display="Dynamic" CssClass="spanvalid"
                                ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter Valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                TargetControlID="txt_alternate_mobile_no" />
                        </li>
                        <li>
                            <label>जन्मतिथि / Date of Birth <span class="star">*</span></label>
                            <asp:TextBox ID="txt_date_of_birth" runat="server" Enabled="false" onkeyup="validCal(this)"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" CssClass="spanvalid" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth" CssClass="spanvalid"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
                        <li>
                            <label>लिंग / Gender <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_gender" Enabled="false" runat="server">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" CssClass="spanvalid" ErrorMessage="Please select Gender"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>मुख्य ईमेल / Primary Email <span class="star">*</span></label>
                            <asp:TextBox ID="txt_primary_email" runat="server" Enabled="false"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
                        <li>
                            <label>वैकल्पिक ईमेल / Alternate Email</label>
                            <asp:TextBox ID="txt_alternate_email" runat="server" Enabled="false"></asp:TextBox><br />
                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" CssClass="spanvalid"></asp:RegularExpressionValidator>--%>
                            <div id="msg_alt_email" runat="server"></div>
                        </li>
                        <li>
                            <label>Are you physically disabled <br /> / क्या आप शारीरिक रूप से विकलांग है<span class="star">*</span></label>
                            <asp:DropDownList ID="rbtnPhysicalDisable" runat="server" RepeatDirection="Horizontal" Enabled="false">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                <asp:ListItem Value="N">No</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" InitialValue="0" ControlToValidate="rbtnPhysicalDisable"
                                Display="Dynamic" ErrorMessage="Select Above Option"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Category<span class="star">*</span></label>
                            <asp:DropDownList ID="rbtnCategory" runat="server" RepeatDirection="Horizontal"  Enabled="false">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                                <asp:ListItem Value="Executive">Executive</asp:ListItem>
                                <asp:ListItem Value="Non-Executive">Non-Executive</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" InitialValue="0" ControlToValidate="rbtnCategory"
                                Display="Dynamic" ErrorMessage="Select Category"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Date of Retirement <span class="star">*</span></label>
                            <asp:TextBox ID="txtDateOfRetirement" runat="server" Enabled="false" onkeyup="validCal(this)"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Date of Retirement" ControlToValidate="txtDateOfRetirement" CssClass="spanvalid" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txtDateOfRetirement" CssClass="spanvalid"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
                        <li>
                            <label>Family Members</label>
                            <asp:TextBox ID="txtFamillyMembers" runat="server" MaxLength="100" CssClass="txtWidth" Enabled="false" ></asp:TextBox><br />
                        </li>
                        <li>
                            <label>Pension ID<span class="star">*</span></label>
                            <asp:TextBox ID="txtPensionID" runat="server" MaxLength="20" CssClass="txtWidth" Enabled="false" ></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="<br/>Enter Pension ID" ControlToValidate="txtPensionID" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Corpus Amount<span class="star">*</span></label>
                            <asp:TextBox ID="txtCorpusAmount" runat="server" MaxLength="20" CssClass="txtWidth" Enabled="false" ></asp:TextBox>
                            <br />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers"
                                TargetControlID="txtCorpusAmount" />
                        </li>

                        <li>
                            <label>Annuity Amount<span class="star">*</span></label>
                            <asp:TextBox ID="txtAnnuityAmount" runat="server" MaxLength="20" CssClass="txtWidth" Enabled="false"></asp:TextBox>
                            <br />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers"
                                TargetControlID="txtAnnuityAmount" />
                        </li>

                        <li>
                            <label>Current Rate of Interest<span class="star">*</span></label>
                            <asp:TextBox ID="txtCurrentRateOfInterest" runat="server" MaxLength="20" CssClass="txtWidth" Enabled="false"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="<br/>Enter Pension ID" ControlToValidate="txtPensionID" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>

                        <li class="submitme">
                            <ul>
                                <li>
                                    <asp:Button ID="btn_update" runat="server" OnClick="btn_Update_Click" OnClientClick="return confirm('Are you sure?')" Text="Update Details" />
                                    <asp:HiddenField ID="hf_UpdateContactRequest" runat="server" />
                                </li>
                            </ul>
                        </li>
                    </ul>
                </div>
            </div>
        </div>
    </div>

</asp:Content>


