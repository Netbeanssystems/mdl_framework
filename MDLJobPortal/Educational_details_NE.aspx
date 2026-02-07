<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/User.master"
    CodeFile="Educational_details_NE.aspx.cs" Inherits="MDLJobPortal2016_Educational_details_NE" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/JavaScript">
        function valid(f) {
            var value = f.value;
            var re = /^[0-9]*$/;
            if (!re.test(f.value)) {
                alert("Only numbers allowed!");
                f.value = f.value.replace(/[^0-9]/g, "");
            }
        }
    </script>
    <script type="text/JavaScript">
        function validwithDot(f) {
            var value = f.value;

            var re = /^[0-9.,]+$/;
            if (!re.test(f.value)) {
                alert("Only numbers and dot allowed!");
                f.value = f.value.replace(/[^0-9]/g, "");
            }
        }
    </script>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function pageLoad() {
            $('.gvdate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var ssc = $('#<%= txtSSCYearPassing.ClientID %>');
            $(ssc).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var hsc = $('#<%= txtHSCYearPassing.ClientID %>');
            $(hsc).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var ITI = $('#<%= txtITIYearPassing.ClientID %>');
            $(ITI).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var Apprentice = $('#<%= txtApprenticeYearPassing.ClientID %>');
            $(Apprentice).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var Other = $('#<%= txtOtherYearPassing.ClientID %>');
            $(Other).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var Diploma = $('#<%= txt_Diploma_YOP.ClientID %>');
            $(Diploma).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
            var Degree = $('#<%= txt_Degree_YOP.ClientID %>');
            $(Degree).datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                maxDate: '0',
                yearRange: '1960:2050'
            });
        }
    </script>
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
    </script>
    <script type="text/javascript">
        function CheckOtherIsCheckedByGVID(spanChk) {
            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = '#EAEAEA';
                spanChk.parentElement.parentElement.style.color = 'green';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=GvExperienceDetails.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "checkbox") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'grey'
                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
        }
    </script>
    <style type="text/css">
        body {
            font-family: Arial;
            font-size: 10pt;
        }

        .ErrorControl {
            background-color: #ffffff;
            border: solid 1px Red;
        }
    </style>
    <script type="text/javascript">
        function WebForm_OnSubmit() {
            if (typeof (ValidatorOnSubmit) == "function" && ValidatorOnSubmit() == false) {
                for (var i in Page_Validators) {
                    try {
                        var control = document.getElementById(Page_Validators[i].controltovalidate);
                        if (!Page_Validators[i].isvalid) {
                            control.className = "ErrorControl";
                        } else {
                            control.className = "";
                        }
                    } catch (e) { }
                }
                return false;
            }
            return true;
        }
    </script>
    <div id="main-content">
        <div id="main-content-inner">
            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div class="title-grid">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <div class="tab-content">
                <asp:UpdatePanel ID="updatepanel4" runat="server">
                    <ContentTemplate>
                        <ul class="tab-list">
                            <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                            <li class="active" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational
                        Qualification</a></li>

                            <li id="liWE" runat="server"><a id="ancWE" runat="server">Work Experience</a></li>
                            <li id="liancDUP" runat="server"><a id="ancDUP" runat="server">Document Upload</a></li>
                            <li id="liParentI" runat="server"><a id="ancParentI" runat="server">Parent Information</a></li>
                        </ul>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <div class="content-grid accordian-wrapper master-pages" style="padding: 0;">
                    <div id="divEducationExperience" runat="server">
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <div>
                                <table width="100%" border="1" bordercolor="#CCCCCC" cellpadding="10" cellspacing="0"
                                    bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                                    <tr>
                                        <th colspan="8" align="left">Educational Qualification
                                        </th>
                                    </tr>
                                    <tr>
                                        <td width="20%" valign="top">
                                            <strong>Exam Passed</strong>
                                        </td>
                                        <td valign="top" width="12%">
                                            <strong>Course</strong>
                                        </td>
                                        <td valign="top" width="12%">
                                            <strong>Name of Institute</strong>
                                        </td>
                                        <td valign="top" width="13%">
                                            <strong>Year of Passing</strong>
                                        </td>
                                        <td width="12%" valign="top">
                                            <strong>Subject</strong><br />
                                            (Enter NA if not applicable)
                                        </td>
                                        <td width="12%" valign="top">
                                            <strong>% of marks</strong>
                                        </td>
                                        <td width="12%" valign="top">
                                            <strong>Medium of passing</strong>
                                        </td>
                                        <td valign="top" width="7%">
                                            <strong>Class/Div</strong>
                                        </td>
                                    </tr>
                                    <tr id="tr_ssc" runat="server" visible="false">
                                        <td align="left" valign="top" bgcolor="#FFFFFF">VIII/ SSC/Army Class I or equivalent
                                        <asp:Label runat="server" ForeColor="Red" ID="lbl_ssc_star" Text="*" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtSSC" runat="server" class="width85" Text="SSC"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtSSC" runat="server" ControlToValidate="txtSSC"
                                                ErrorMessage="Please Enter SSC Course" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtSSCNameInstitute" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtSSCNameInstitute" runat="server" ControlToValidate="txtSSCNameInstitute"
                                                ErrorMessage="Please Enter SSC Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtSSCYearPassing" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtSSCYearPassing" runat="server" ControlToValidate="txtSSCYearPassing"
                                                ErrorMessage="Please Enter SSC Year of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="rev_txtSSCYearPassing" runat="server" ControlToValidate="txtSSCYearPassing"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtSSCSubject" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtSSCSubject" runat="server" ControlToValidate="txtSSCSubject"
                                                ErrorMessage="Please Enter SSC Subject" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                            <asp:TextBox ID="txtSSCPercentage" runat="server" class="width85" MaxLength="6" OnTextChanged="txtSSCPercentage_TextChanged"></asp:TextBox>
                                            <asp:RangeValidator ID="percentageRangeValidator" runat="server" ControlToValidate="txtSSCPercentage"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txtSSCPercentage" />
                                            <asp:RequiredFieldValidator ID="rfv_txtSSCPercentage" runat="server" ControlToValidate="txtSSCPercentage"
                                                ErrorMessage="Please Enter SSC Percentage" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                            <asp:Label ID="lbl_SSC_eligible_msg" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_SSCMediumOfPassing" runat="server" class="width85" MaxLength="30"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_SSCMediumOfPassing" runat="server" ControlToValidate="txt_SSCMediumOfPassing"
                                                ErrorMessage="Please Enter SSC Medium of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>

                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:DropDownList ID="ddlSSCClass" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddlSSCClass" runat="server" ControlToValidate="ddlSSCClass"
                                                ErrorMessage="Please Select SSC Class" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="tr_hsc" runat="server" visible="false">
                                        <td align="left" valign="top" bgcolor="#FFFFFF">HSC/12<sup>th</sup>
                                            <asp:Label runat="server" ForeColor="Red" ID="lbl_HSC_star" Text="*" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtHSC" runat="server" class="width85" Text="HSC"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtHSC" runat="server" ControlToValidate="txtHSC"
                                                ErrorMessage="Please Enter HSC Course" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtHSCNameInstitute" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtHSCNameInstitute" runat="server" ControlToValidate="txtHSCNameInstitute"
                                                ErrorMessage="Please Enter HSC Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtHSCYearPassing" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtHSCYearPassing" runat="server" ControlToValidate="txtHSCYearPassing"
                                                ErrorMessage="Please Enter HSC Year of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtHSCSubject" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtHSCSubject" runat="server" ControlToValidate="txtHSCSubject"
                                                ErrorMessage="Please Enter HSC Subject" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtHSCPercentage" runat="server" class="width85" MaxLength="6" OnTextChanged="txtHSCPercentage_TextChanged"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtHSCPercentage"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txtHSCPercentage" />
                                            <asp:RequiredFieldValidator ID="rfv_txtHSCPercentage" runat="server" ControlToValidate="txtHSCPercentage"
                                                ErrorMessage="Please Enter HSC Percentage" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                            <asp:Label ID="lbl_HSC_eligible_msg" runat="server" Visible="false"></asp:Label>

                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_HSC_MediumOfPassing" runat="server" class="width85" MaxLength="30"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_HSC_MediumOfPassing" runat="server" ControlToValidate="txt_HSC_MediumOfPassing"
                                                ErrorMessage="Please Enter HSC Medium of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>

                                        </td>

                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:DropDownList ID="ddlHSCClass" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddlHSCClass" runat="server" ControlToValidate="ddlHSCClass"
                                                ErrorMessage="Please Select HSC Class" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="false" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="tr_ITI" runat="server" visible="false">
                                        <td align="left" valign="top" bgcolor="#FFFFFF">ITI
                                         <asp:Label runat="server" ForeColor="Red" ID="lbl_ITI_star" Text="*"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtITI" runat="server" class="width85" Text="ITI"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtITI" runat="server" ControlToValidate="txtITI"
                                                ErrorMessage="Please Enter ITI Course" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtITINameInstitute" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtITINameInstitute" runat="server" ControlToValidate="txtITINameInstitute"
                                                ErrorMessage="Please Enter ITI Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 80px">
                                            <asp:TextBox ID="txtITIYearPassing" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtITIYearPassing" runat="server" ControlToValidate="txtITIYearPassing"
                                                ErrorMessage="Please Enter ITI Year of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                            <asp:TextBox ID="txtITISubject" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtITISubject" runat="server" ControlToValidate="txtITISubject"
                                                ErrorMessage="Please Enter ITI Subject" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtITIPercentage" runat="server" class="width85" MaxLength="6" OnTextChanged="txtITIPercentage_TextChanged"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtITIPercentage"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txtITIPercentage" />
                                            <asp:RequiredFieldValidator ID="rfv_txtITIPercentage" runat="server" ControlToValidate="txtITIPercentage"
                                                ErrorMessage="Please Enter ITI Percentage" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>

                                            <asp:Label ID="lbl_ITI_eligible_msg" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ITI_MediumOfPassing" runat="server" class="width85" MaxLength="30"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_ITI_MediumOfPassing" runat="server" ControlToValidate="txt_ITI_MediumOfPassing"
                                                ErrorMessage="Please Enter ITI Medium of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>

                                        </td>

                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:DropDownList ID="ddlITIClass" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddlITIClass" runat="server" ControlToValidate="ddlITIClass"
                                                ErrorMessage="Please Select ITI Class" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="tr_Apprenticeship" runat="server" visible="false">
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Apprenticeship-NAC
                                         <asp:Label runat="server" ForeColor="Red" ID="lbl_Apprenticeship_star" Text="*"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:DropDownList ID="ddl_ApprenticeSpecialisedTrade" runat="server" class="width85"></asp:DropDownList>
                                            <asp:TextBox ID="txtApprentice" runat="server" class="width85" Visible="false"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_ddl_ApprenticeSpecialisedTrade" runat="server" ControlToValidate="ddl_ApprenticeSpecialisedTrade"
                                                ErrorMessage="Please Enter Apprentice Course" Display="Dynamic" SetFocusOnError="true" InitialValue="0"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtApprenticeNameInstitute" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtApprenticeNameInstitute" runat="server" ControlToValidate="txtApprenticeNameInstitute"
                                                ErrorMessage="Please Enter Apprentice Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtApprenticeYearPassing" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtApprenticeYearPassing" runat="server" ControlToValidate="txtApprenticeYearPassing"
                                                ErrorMessage="Please Enter Apprentice Year of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtApprenticeSubject" runat="server" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txtApprenticeSubject" runat="server" ControlToValidate="txtApprenticeSubject"
                                                ErrorMessage="Please Enter Apprentice Subject" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtApprenticePercentage" runat="server" class="width85" MaxLength="6" OnTextChanged="txtApprenticePercentage_TextChanged"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="txtApprenticePercentage"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txtApprenticePercentage" />
                                            <asp:RequiredFieldValidator ID="rfv_txtApprenticePercentage" runat="server" ControlToValidate="txtApprenticePercentage"
                                                ErrorMessage="Please Enter Apprentice Percentage" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                            <asp:Label ID="lbl_Apprentice_eligible_msg" runat="server" Visible="false"></asp:Label>
                                        </td>

                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ApprenticeMediumOfPassing" runat="server" class="width85" MaxLength="30"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_ApprenticeMediumOfPassing" runat="server" ControlToValidate="txt_ApprenticeMediumOfPassing"
                                                ErrorMessage="Please Enter Apprentice Medium of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>

                                        </td>

                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:DropDownList ID="ddlApprenticeClass" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddlApprenticeClass" runat="server" ControlToValidate="ddlApprenticeClass"
                                                ErrorMessage="Please Select Apprentice Class" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr id="tr_other" runat="server">
                                        <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 120px">Other
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtOtherCourse" runat="server" class="width85"></asp:TextBox>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtOtherNameInstitute" runat="server" class="width85"></asp:TextBox>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtOtherYearPassing" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtOtherSubject" runat="server" class="width85"></asp:TextBox>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txtOtherPercentage" runat="server" class="width85" MaxLength="6"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="txtOtherPercentage"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txtOtherPercentage" />
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Other_MediumOfPassing" runat="server" class="width85" MaxLength="30"></asp:TextBox>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                            <asp:DropDownList ID="ddlOtherClass" runat="server">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <br />
                            <div id="divDiploma" runat="server" visible="false">
                                <table id="tblDiploma" runat="server" visible="false" width="100%" cellpadding="10" cellspacing="0"
                                    bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="20%"><strong>Diploma   
                                            <asp:Label runat="server" ForeColor="Red" ID="lbl_Diploma_star" Text="*"></asp:Label></strong></td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="16%">
                                            <asp:TextBox ID="txt_DiplomaCourse_Name" runat="server" class="width170" placeholder="Diploma Course Name"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_DiplomaCourse_Name" runat="server" ControlToValidate="txt_DiplomaCourse_Name"
                                                ErrorMessage="Please Enter Diploma Course Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="16%">
                                            <asp:TextBox ID="txt_Diploma_Institute_name" runat="server" class="width170" placeholder="Name of Institute"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Institute_name" runat="server" ControlToValidate="txt_Diploma_Institute_name"
                                                ErrorMessage="Please Enter Diploma Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="12%">
                                            <asp:TextBox ID="txt_Diploma_YOP" runat="server" class="width170" autocomplete="off" placeholder="Year of Passing"
                                                onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_Diploma_YOP" runat="server" ControlToValidate="txt_Diploma_YOP"
                                                ErrorMessage="Please Enter Diploma Year of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="11%">
                                            <asp:TextBox ID="txt_Diploma_Agg_Perc" runat="server" class="width170" MaxLength="6" placeholder="Aggregate %" OnTextChanged="txt_Diploma_Agg_Perc_TextChanged"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txt_Diploma_Agg_Perc"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Agg_Perc" />
                                            <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Agg_Perc" runat="server" ControlToValidate="txt_Diploma_Agg_Perc"
                                                ErrorMessage="Please Enter Diploma Aggregate Percentage" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                            <asp:Label ID="lbl_Diploma_eligible_msg" runat="server" Visible="false"></asp:Label>
                                        </td>

                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="15%">
                                            <asp:TextBox ID="txt_Diploma_MediumOfPassing" runat="server" class="width130" MaxLength="30" placeholder="Medium of Passing"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_Diploma_MediumOfPassing" runat="server" ControlToValidate="txt_Diploma_MediumOfPassing"
                                                ErrorMessage="Please Enter Diploma Medium of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>

                                        <td width="10%">
                                            <asp:DropDownList ID="ddl_Diploma_Class" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddl_Diploma_Class" runat="server" ControlToValidate="ddl_Diploma_Class"
                                                ErrorMessage="Please Select Diploma Class" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td colspan="4"><strong>Select Semester :</strong>
                                            <asp:DropDownList ID="ddl_Diploma_Semester" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Diploma_Semester_SelectedIndexChanged">
                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                <asp:ListItem Value="4">4 Semester</asp:ListItem>
                                                <asp:ListItem Value="6">6 Semester</asp:ListItem>
                                                <asp:ListItem Value="8">8 Semester</asp:ListItem>
                                            </asp:DropDownList>
                                            <%-- <asp:RequiredFieldValidator ID="rfv_ddl_Diploma_Semester" runat="server" ControlToValidate="ddl_Diploma_Semester"
                                                ErrorMessage="Select Diploma Number of Semester" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="3"></td>
                                    </tr>
                                </table>
                                <table id="tblDiplomaFourSem" runat="server" visible="false" width="100%">
                                    <tr>
                                        <td colspan="7">
                                            <br />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="10%"></td>
                                        <td width="10%"></td>
                                        <td width="10%"><strong>Obtained Marks</strong>
                                        </td>
                                        <td width="10%"><strong>Out of Marks</strong>
                                        </td>
                                        <td width="10%"><strong>Percentage</strong>
                                        </td>
                                        <td width="25%"></td>
                                        <td width="25%"></td>
                                    </tr>
                                    <tr>

                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem1" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem1" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 1:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem1" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem1" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_ObtainedMark_Sem1" runat="server" ControlToValidate="txt_ObtainedMark_Sem1"
                                                ErrorMessage="Please Enter Obtained Mark Sem1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem1" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem1" />
                                            <%--     <asp:RequiredFieldValidator ID="rfv_txt_OutOf_Mark_Sem1" runat="server" ControlToValidate="txt_OutOf_Mark_Sem1"
                                                ErrorMessage="Please Enter Out Of Mark For Sem1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem1" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem1"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem1" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Percentage_Sem1" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem1"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>

                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem2" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem2" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 2:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem2" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem2" />
                                            <%--    <asp:RequiredFieldValidator ID="rfv_txt_ObtainedMark_Sem2" runat="server" ControlToValidate="txt_ObtainedMark_Sem2"
                                                ErrorMessage="Please Enter Obtained Mark Sem 2" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem2" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem2" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_OutOf_Mark_Sem2" runat="server" ControlToValidate="txt_OutOf_Mark_Sem2"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 2" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem2" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator7" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem2"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem2" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Percentage_Sem2" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem2"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 2" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem3" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem3" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 3:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem3" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem3" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_ObtainedMark_Sem3" runat="server" ControlToValidate="txt_ObtainedMark_Sem3"
                                                ErrorMessage="Please Enter Obtained Mark Sem 3" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem3" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem3" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_OutOf_Mark_Sem3" runat="server" ControlToValidate="txt_OutOf_Mark_Sem3"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 3" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem3" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator8" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem3"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem3" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Percentage_Sem3" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem3"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 3" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem4" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem4" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 4:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem4" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem4" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_ObtainedMark_Sem4" runat="server" ControlToValidate="txt_ObtainedMark_Sem4"
                                                ErrorMessage="Please Enter Obtained Mark Sem 1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem4" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem4" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_OutOf_Mark_Sem4" runat="server" ControlToValidate="txt_OutOf_Mark_Sem4"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 4" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem4" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator9" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem4"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem4" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Percentage_Sem4" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem4"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 4" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                </table>
                                <table id="tblDiplomaSixSem" runat="server" visible="false" width="100%">

                                    <tr>
                                        <td width="10%" align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem5" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem5" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td width="10%" align="left" valign="top" bgcolor="#FFFFFF">Semester 5:
                                        </td>
                                        <td width="10%" align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem5" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem5" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_ObtainedMark_Sem5" runat="server" ControlToValidate="txt_ObtainedMark_Sem5"
                                                ErrorMessage="Please Enter Obtained Mark Sem 5" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td width="10%" align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem5" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem5" />
                                            <%--   <asp:RequiredFieldValidator ID="rfv_txt_OutOf_Mark_Sem5" runat="server" ControlToValidate="txt_OutOf_Mark_Sem5"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 5" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td width="10%" align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem5" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator10" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem5"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender23" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem5" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Percentage_Sem5" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem5"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 5" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td width="25%"></td>
                                        <td width="25%"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem6" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem6" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 6:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem6" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem6" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_ObtainedMark_Sem6" runat="server" ControlToValidate="txt_ObtainedMark_Sem6"
                                                ErrorMessage="Please Enter Obtained Mark Sem 6" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem6" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem6" />
                                            <%--   <asp:RequiredFieldValidator ID="rfv_txt_OutOf_Mark_Sem6" runat="server" ControlToValidate="txt_OutOf_Mark_Sem6"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 6" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem6" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator11" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem6"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender24" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem6" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_Diploma_Percentage_Sem6" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem6"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 6" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>

                                    <tr id="Sem7" runat="server" visible="false">
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem7" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem7" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 7:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem7" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender50" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem7" />
                                            <%--   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_ObtainedMark_Sem7"
                                                ErrorMessage="Please Enter Obtained Mark Sem 7" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem7" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender51" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem7" />
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_OutOf_Mark_Sem7"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 7" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem7" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator21" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem7"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender52" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem7" />
                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem7"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 7" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>

                                    <tr id="Sem8" runat="server" visible="false">
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Diploma_Id_Sem8" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Diploma_Sem8" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 8:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_ObtainedMark_Sem8" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender53" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_ObtainedMark_Sem8" />
                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_ObtainedMark_Sem8"
                                                ErrorMessage="Please Enter Obtained Mark Sem 8" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_OutOf_Mark_Sem8" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender54" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_OutOf_Mark_Sem8" />
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_OutOf_Mark_Sem8"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 8" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_Diploma_Percentage_Sem8" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator22" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem8"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender55" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Diploma_Percentage_Sem8" />
                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_Diploma_Percentage_Sem8"
                                                ErrorMessage="Please Enter Diploma Percentage for Sem 8" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                </table>

                            </div>
                            <br />
                           <%-- <br />
                            <hr />
                            <br />--%>
                            <div id="divDegree" runat="server" visible="false">
                                <table id="tbl_Degree" runat="server" visible="false" width="100%" cellpadding="10" cellspacing="0"
                                    bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="18%">
                                            <strong>Degree 
                                                <asp:Label runat="server" ForeColor="Red" ID="lbl_Degree" Text="*"></asp:Label></strong>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="12%">
                                            <asp:DropDownList ID="ddl_Degree" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Degree_SelectedIndexChanged" class="width170"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddl_Degree" runat="server" ControlToValidate="ddl_Degree"
                                                ErrorMessage="Please Select Degree" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="12%">
                                            <asp:DropDownList ID="ddl_Specialization" runat="server" class="width130"></asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddl_Specialization" runat="server" ControlToValidate="ddl_Specialization"
                                                ErrorMessage="Please Select Degree Specialization" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="12%">
                                            <asp:TextBox ID="txt_Degree_Institute_Name" runat="server" class="width130" placeholder="Degree Institute Name"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_Degree_Institute_Name" runat="server" ControlToValidate="txt_Degree_Institute_Name"
                                                ErrorMessage="Please Enter Degree Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="12%">
                                            <asp:TextBox ID="txt_Degree_YOP" runat="server" class="width130" autocomplete="off" placeholder="Year of Passing"
                                                onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_Degree_YOP" runat="server" ControlToValidate="txt_Degree_YOP"
                                                ErrorMessage="Please Enter Degree Year of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="12%">
                                            <asp:TextBox ID="txt_Degree_Agg_Perc" runat="server" MaxLength="6" class="width130" placeholder="Aggregate %" OnTextChanged="txt_Degree_Agg_Perc_TextChanged"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator12" runat="server" ControlToValidate="txt_Degree_Agg_Perc"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender25" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_Degree_Agg_Perc" />
                                            <asp:RequiredFieldValidator ID="rfv_txt_Degree_Agg_Perc" runat="server" ControlToValidate="txt_Degree_Agg_Perc"
                                                ErrorMessage="Please Enter Degree Aggregate Percentage" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                            <asp:Label ID="lbl_Degree_eligible_msg" runat="server" Visible="false"></asp:Label>
                                        </td>

                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="12%">
                                            <asp:TextBox ID="txt_Degree_MediumOfPassing" runat="server" class="width130" MaxLength="30" placeholder="Medium Of Passing"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_Degree_MediumOfPassing" runat="server" ControlToValidate="txt_Degree_MediumOfPassing"
                                                ErrorMessage="Please Enter Degree Medium of Passing" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        </td>
                                        <td width="10%">
                                            <asp:DropDownList ID="ddl_Degree_Class" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_ddl_Degree_Class" runat="server" ControlToValidate="ddl_Degree_Class"
                                                ErrorMessage="Please Select Degree Class" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr runat="server" visible="false">
                                        <td colspan="4"><strong>Select Semester :</strong>
                                            <asp:DropDownList ID="ddl_Degree_Semester" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_Degree_Semester_SelectedIndexChanged">
                                                <asp:ListItem Value="0">Select</asp:ListItem>
                                                <asp:ListItem Value="6">6 Semester</asp:ListItem>
                                                <asp:ListItem Value="8">8 Semester</asp:ListItem>
                                            </asp:DropDownList>
                                            <%--<asp:RequiredFieldValidator ID="rfv_ddl_Degree_Semester" runat="server" ControlToValidate="ddl_Degree_Semester"
                                                ErrorMessage="Please Select Number of Semester" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE" InitialValue="0">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="4"></td>
                                    </tr>
                                </table>
                                <table id="tbl_DegreeSixSem" runat="server" visible="false" width="100%">
                                    <tr>
                                        <td colspan="7">
                                            <br />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="10%"></td>
                                        <td width="10%"></td>
                                        <td width="10%"><strong>Obtained Marks</strong>
                                        </td>
                                        <td width="10%"><strong>Out of Marks</strong>
                                        </td>
                                        <td width="10%"><strong>Percentage</strong>
                                        </td>
                                        <td width="25%"></td>
                                        <td width="25%"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem1" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem1" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 1:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem1" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender26" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem1" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem1" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem1"
                                                ErrorMessage="Please Enter Obtained Mark Sem 1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem1" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender27" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem1" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem1" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem1"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem1" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator13" runat="server" ControlToValidate="txt_DegreePercentage_Sem1"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender42" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem1" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem1" runat="server" ControlToValidate="txt_DegreePercentage_Sem1"
                                                ErrorMessage="Please Enter Percentage for Sem 1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem2" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem2" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 2:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem2" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender28" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem2" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem2" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem2"
                                                ErrorMessage="Please Enter Obtained Mark Sem 2" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem2" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender29" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem2" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem2" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem2"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 2" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem2" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator14" runat="server" ControlToValidate="txt_DegreePercentage_Sem2"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender43" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem2" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem2" runat="server" ControlToValidate="txt_DegreePercentage_Sem2"
                                                ErrorMessage="Please Enter Percentage for Sem 2" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem3" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem3" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 3:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem3" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender30" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem3" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem3" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem3"
                                                ErrorMessage="Please Enter Obtained Mark Sem 3" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem3" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender31" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem3" />
                                            <%--<asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem3" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem3"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 3" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem3" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator15" runat="server" ControlToValidate="txt_DegreePercentage_Sem3"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender44" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem3" />
                                            <%--<asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem3" runat="server" ControlToValidate="txt_DegreePercentage_Sem3"
                                                ErrorMessage="Please Enter Percentage for Sem 3" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem4" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem4" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 4:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem4" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender32" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem4" />
                                            <%--                                            <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem4" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem4"
                                                ErrorMessage="Please Enter Obtained Mark Sem 4" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem4" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender33" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem4" />
                                            <%--<asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem4" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem4"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 4" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem4" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator16" runat="server" ControlToValidate="txt_DegreePercentage_Sem4"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender45" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem4" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem4" runat="server" ControlToValidate="txt_DegreePercentage_Sem4"
                                                ErrorMessage="Please Enter Percentage for Sem 4" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem5" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem5" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 5:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem5" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender34" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem5" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem5" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem5"
                                                ErrorMessage="Please Enter Obtained Mark Sem 5" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem5" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender35" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem5" />
                                            <%--   <asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem5" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem5"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 5" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem5" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator17" runat="server" ControlToValidate="txt_DegreePercentage_Sem5"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender46" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem5" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem5" runat="server" ControlToValidate="txt_DegreePercentage_Sem5"
                                                ErrorMessage="Please Enter Percentage for Sem 5" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem6" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem6" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 6:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem6" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender36" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem6" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem6" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem6"
                                                ErrorMessage="Please Enter Obtained Mark Sem 6" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem6" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender37" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem6" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem6" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem6"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 6" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem6" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator18" runat="server" ControlToValidate="txt_DegreePercentage_Sem6"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender47" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem6" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem6" runat="server" ControlToValidate="txt_DegreePercentage_Sem6"
                                                ErrorMessage="Please Enter Percentage for Sem 6" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                </table>
                                <table id="tbl_DegreeEightSem" runat="server" visible="false" width="100%">
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="10%">
                                            <asp:Label ID="lbl_Degree_Id_Sem7" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem7" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="10%">Semester 7:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="10%">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem7" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender38" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem7" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem7" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem7"
                                                ErrorMessage="Please Enter Obtained Mark Sem 7" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="10%">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem7" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender39" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem7" />
                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem7"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 7" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF" width="10%">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem7" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator19" runat="server" ControlToValidate="txt_DegreePercentage_Sem7"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender48" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem7" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem7" runat="server" ControlToValidate="txt_DegreePercentage_Sem7"
                                                ErrorMessage="Please Enter Percentage for Sem 7" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td width="25%"></td>
                                        <td width="25%"></td>

                                    </tr>
                                    <tr>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:Label ID="lbl_Degree_Id_Sem8" runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Degree_Sem8" runat="server" Visible="false"></asp:Label>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">Semester 8:
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeObtainedMark_Sem8" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender40" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeObtainedMark_Sem8" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreeObtainedMark_Sem8" runat="server" ControlToValidate="txt_DegreeObtainedMark_Sem8"
                                                ErrorMessage="Please Enter Obtained Mark Sem 8" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreeOutOf_Mark_Sem8" runat="server" MaxLength="4" class="width170"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender41" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreeOutOf_Mark_Sem8" />
                                            <%--  <asp:RequiredFieldValidator ID="rfv_txt_DegreeOutOf_Mark_Sem8" runat="server" ControlToValidate="txt_DegreeOutOf_Mark_Sem8"
                                                ErrorMessage="Please Enter Out Of Mark For Sem 1" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td align="left" valign="top" bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_DegreePercentage_Sem8" runat="server" MaxLength="6" class="width170"></asp:TextBox>
                                            <asp:RangeValidator ID="RangeValidator20" runat="server" ControlToValidate="txt_DegreePercentage_Sem8"
                                                Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                                MinimumValue="0.00" Type="Double" SetFocusOnError="true">*</asp:RangeValidator>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender49" runat="server" FilterType="Numbers, Custom"
                                                ValidChars="." TargetControlID="txt_DegreePercentage_Sem8" />
                                            <%-- <asp:RequiredFieldValidator ID="rfv_txt_DegreePercentage_Sem8" runat="server" ControlToValidate="txt_DegreePercentage_Sem8"
                                                ErrorMessage="Please Enter Percentage for Sem 8" Display="Dynamic" SetFocusOnError="true"
                                                Enabled="true" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2"></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="98" align="left" valign="top">Academic related other information
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_edu_otherinfo" runat="server" cols="65" Rows="3" TextMode="MultiLine"
                                            onKeyUp="TextBoxMaxLength1(this, '', 500)" Width="485px"></asp:TextBox>
                                        <asp:RegularExpressionValidator runat='server' ID='RegularExpressionValidator3' ControlToValidate='txt_edu_otherinfo'
                                            ValidationExpression="(\s|.){0,500}$" ErrorMessage="Too Long Other Information">*</asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div>
                              <span style="font-size:medium;">   <b> NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span> <br/> <br/>
                        </div>
                        <asp:Button ID="btn_PreviousEducation" runat="server" Text="Previous" CssClass="button"
                            OnClick="btn_PreviousEducation_Click" />
                        <asp:Button ID="btnSaveEducation" runat="server" Text="Save" CssClass="button" OnClick="btnSaveEducation_Click"
                            ValidationGroup="SAVE" />
                    </div>
                    <div id="divWorkExperience" runat="server" visible="false">
                        <asp:UpdatePanel ID="updatepanel3" runat="server">
                            <ContentTemplate>
                                <table width="100%" border="0" cellspacing="0" cellpadding="10" class="colored-table"
                                    style="border-collapse: collapse; margin-top: 30px;">
                                    <tr>
                                        <th align="left" width="80%">Minimum Post Qualification Experience Required :
                                            <asp:Label ID="lblTotalExperienceRequred" runat="server"></asp:Label>
                                        </th>
                                        <th width="20%">
                                            <asp:Label ID="lblExperience_eligibilityOverAll" runat="server" Visible="true"></asp:Label>
                                        </th>
                                    </tr>
                                </table>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <div id="div_MdlEmployee_Work_Exp" runat="server" class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px; margin-left: 10px;">
                            <div class="accordian-content" style="border: 0; padding: 0; margin: 20px 0px 20px 10px;">
                                <label style="font-size: 15px;">Shipbuilding / MDL Experience</label><br />

                                <asp:CheckBox ID="chkFresher_MDL" runat="server" OnCheckedChanged="chkFresher_MDL_CheckedChanged"
                                    AutoPostBack="true" />
                                <label>Tick mark the checkbox in case you dont have any experience</label>
                            </div>
                            <asp:UpdatePanel ID="updatepanel2" runat="server">
                                <ContentTemplate>
                                    <table width="100%" border="0" cellspacing="0" cellpadding="10" class="colored-table"
                                        style="border-collapse: collapse;">
                                        <tr>
                                            <th align="left" width="80%">Total Post Qualification Experience <span style="font-size: larger">( MDL/ Shipbuilding Experience)</span>
                                            </th>
                                            <th width="20%">
                                                <asp:Label ID="lblExperience_eligibilityMDL" runat="server" Visible="false"></asp:Label>
                                            </th>
                                        </tr>
                                    </table>
                                    <table width="100%" border="1" cellspacing="0" cellpadding="10" class="colored-table"
                                        style="border-collapse: collapse;">
                                        <tr>
											<td width="20%">Total Experience
											</td>
											<td width="30%">
												<asp:HiddenField ID="hfDaysMDL" runat="server" />
												<asp:Label ID="lblTotalDurationMDL" runat="server"></asp:Label>
												<asp:Label ID="lblFresherMDL" runat="server" Text="0 Year" Visible="false"></asp:Label>
												<br />
											</td>
											 <td width="20%">Total MDL Experience
											 </td>
											 <td width="30%">
												 <asp:HiddenField ID="hfDaysMDLLeft" runat="server" />
												 <asp:Label ID="lblTotalDurationMDLLeft" runat="server"></asp:Label>
												 <asp:Label ID="Label2" runat="server" Text="0 Year" Visible="false"></asp:Label>
												 <br />
											 </td>
										</tr>
                                    </table>



                                    <asp:GridView ID="Gv_MdlEmployee" runat="server" ShowFooter="true" AutoGenerateColumns="false"
                                        Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                        Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_MdlEmployee_RowDataBound" >
                                        <Columns>
                                            <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                            <asp:TemplateField HeaderText="Sr.No.">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex + 1 %>
                                                    <asp:Label ID="lbl_Emp_Id" runat="server" Width="90%" Text='<%#Eval("Emp_Id") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lbl_reg_id" runat="server" Width="90%" Text='<%#Eval("reg_id") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Employee ID">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_EmployeeID" runat="server" Text='<%# Eval("MDL_EmployeeID") %>' placeholder="Employee ID" MaxLength="20"
                                                        Width="90%"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_txt_EmployeeID" runat="server" ErrorMessage="Please enter employee ID" ValidationGroup="NEXT"
                                                        Display="Dynamic" ControlToValidate="txt_EmployeeID">*</asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Organisation Name">
												<ItemTemplate>
													<asp:DropDownList ID="txtOrganisation" runat ="server" OnSelectedIndexChanged="txtOrganisation_SelectedIndexChanged" AutoPostBack="true" >
													</asp:DropDownList>
													<%--<asp:TextBox ID="txtdesignationother" runat="server" Width="90%" Text='<%# Eval("Designationother") %>' placeholder="Post Held"></asp:TextBox>--%>
													<asp:TextBox ID="txt_Trade" runat="server" Width="90%" Text='<%#Eval("Trade") %>' placeholder="Organisation Name" MaxLength="500" autocomplete="off"></asp:TextBox>
													<asp:RequiredFieldValidator ID="rfv_txt_Trade" runat="server" ErrorMessage="Please enter Trade" ValidationGroup="NEXT"
														Display="Dynamic" ControlToValidate="txt_Trade">*</asp:RequiredFieldValidator>
												</ItemTemplate>
												<ItemStyle HorizontalAlign="Center" Width="20%" />
											</asp:TemplateField>

                                            <asp:TemplateField HeaderText="Post Held">
                                                <ItemTemplate>
<%--                                                    added by rohit 24022023--%>
                                                    <asp:DropDownList ID="txt_Post_Held" OnSelectedIndexChanged="txt_Post_Held_SelectedIndexChanged" runat="server" AutoPostBack="true"></asp:DropDownList>

                                                    <asp:TextBox ID="txt_Post_Held_other" runat="server" Width="90%" Text='<%#Eval("txt_Post_Held_other") %>'  placeholder="Post Held" MaxLength="500" autocomplete="off"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_txt_Post_Held" runat="server" ErrorMessage="Please enter Post Held" ValidationGroup="NEXT"
                                                        Display="Dynamic" ControlToValidate="txt_Post_Held">*</asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Working From">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_Fromdate" runat="server" Width="90%" Text='<%#Eval("Fromdate") %>' AutoPostBack="true" OnTextChanged="txt_Fromdate_TextChanged" placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_txt_Fromdate" runat="server" ErrorMessage="Please enter from date"
                                                        Display="Dynamic" ControlToValidate="txt_Fromdate" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                                    <asp:RegularExpressionValidator ID="rev_txt_Fromdate" runat="server" ControlToValidate="txt_Fromdate"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                        Display="Dynamic"></asp:RegularExpressionValidator>

                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Working Till">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_Todate" runat="server"  Width="90%" Text='<%#Eval("Todate") %>' AutoPostBack="true" OnTextChanged="txt_Todate_TextChanged" placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_txt_Todate" runat="server" ErrorMessage="Please enter to date" ValidationGroup="NEXT"
                                                        Display="Dynamic" ControlToValidate="txt_Todate">*</asp:RequiredFieldValidator>

                                                    <asp:RegularExpressionValidator ID="rev_txt_Todate" runat="server" ControlToValidate="txt_Todate"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                                        Display="Dynamic"></asp:RegularExpressionValidator>

                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Duration">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_period_MDL_Experience" runat="server" Width="90%" Text='<%#Eval("Duration") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Remove/ Delete">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="IbtnRemove_MDL_Employee" ImageUrl="images/delete.png" runat="server"
                                                        ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("Emp_Id") %>'
                                                        OnClick="IbtnRemove_MDL_Employee_Click" ValidationGroup="vgMDL" />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                <FooterStyle HorizontalAlign="Right" />
                                                <FooterTemplate>
                                                    <asp:ImageButton ID="ImgAddNew_MDL_Employee" runat="server" ValidationGroup="vgMDL" ImageUrl="images/add1.jpg"
                                                        CssClass="flRight add" OnClick="ImgAddNew_MDL_Employee_Click" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

									<table width="100%" border="1" bordercolor="#CCCCCC" cellspacing="0" cellpadding="10"
										class="colored-table" style="border-collapse: collapse;">
										<tr runat="server" id="tr_lbl_age_relaxation">
											<td colspan="2" valign="middle">Age Relaxation Sought <span class="boldmaroon">
												<asp:Label ID="lbl_age_relaxation" runat="server">0</asp:Label>
											</span>
											</td>
										</tr>
									</table>

                                    <asp:HiddenField ID="hfCompYearsMDL" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <asp:Label ID="lblAgeRelaxation" runat="server" Visible="false"></asp:Label>
						
                        <div class="accordian-content" style="border: 0; padding: 0; margin: 20px 0px 20px 10px;">
                            <label style="font-size: 15px;">Other than Shipbuilding Experience</label><br />
                            <asp:CheckBox ID="chkFresher" runat="server" OnCheckedChanged="chkFresher_CheckedChanged"
                                AutoPostBack="true" />
                            <label>Tick mark the checkbox in case you dont have any experience</label>

                        </div>
                        <asp:UpdatePanel ID="updatepanel1" runat="server">
                            <ContentTemplate>
                                <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px; margin-left: 10px;">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="10" class="colored-table"
                                        style="border-collapse: collapse;">
                                        <tr>
                                            <th align="left" width="80%">Total Post Qualification Experience  <span style="font-size: larger">(Other than Shipbuilding)</span>
                                            </th>
                                            <th width="20%">
                                                <asp:Label ID="lblExperience_eligibility" runat="server" Visible="false"></asp:Label>
                                            </th>
                                        </tr>
                                    </table>
                                    <table width="100%" border="1" cellspacing="0" cellpadding="10" class="colored-table"
                                        style="border-collapse: collapse;">
                                        <tr>
                                            <td width="20%">Total Experience
                                            </td>
                                            <td width="80%">
                                                <asp:HiddenField ID="hfDays" runat="server" />
                                                <asp:Label ID="lblTotalDuration" runat="server"></asp:Label>
                                                <asp:Label ID="lblFresher" runat="server" Text="0 Year" Visible="false"></asp:Label>
                                                <br />
                                            </td>
                                        </tr>
                                    </table>

                                    <asp:GridView ID="GvExperienceDetails" runat="server" ShowFooter="true" AutoGenerateColumns="false"
                                        Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                        Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="GvExperienceDetails_RowDataBound">
                                        <Columns>
                                            <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                            <asp:TemplateField HeaderText="IS Current Employee">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkIsCurEmp" runat="server" OnCheckedChanged="chkIsCurEmp_CheckedChanged"
                                                        AutoPostBack="true" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="5%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Name of Organization">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblwork_experienceID" runat="server" Text='<%# Eval("work_experienceID") %>'
                                                        Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txtOrganizationName" runat="server" Width="90%" Text='<%# Eval("Company_Name") %>' placeholder="Name of Organization"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfv_txtOrganizationName" runat="server" ErrorMessage="Enter Name of Organization"
                                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtOrganizationName" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Post Held">
                                                <ItemTemplate>
                                                <%--    <asp:TextBox ID="txtdesignation" runat="server" Width="90%" Text='<%# Eval("Designation") %>' placeholder="Post Held"></asp:TextBox>--%>
                                                    <%--added by rohit 03-13-2023--%>
                                                    <asp:DropDownList ID="txtdesignation" runat ="server" OnSelectedIndexChanged="txtdesignation_SelectedIndexChanged" AutoPostBack="true" >
                                                    </asp:DropDownList>
                                                     <asp:TextBox ID="txtdesignationother" runat="server" Width="90%" Text='<%# Eval("Designationother") %>' placeholder="Post Held"></asp:TextBox>
                                                       <%--added by rohit 03-13-2023--%>
                                                    <asp:RequiredFieldValidator ID="rfv_txtdesignation" runat="server" ErrorMessage="Enter Name of Organization"
                                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txtdesignation" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Working From">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_From" runat="server" MaxLength="50" Width="100px" OnTextChanged="txt_From_TextChanged" autocomplete="off"
                                                        AutoPostBack="true" Text='<%# Eval("Working_From") %>' CssClass="gvdate" onkeyup="validCal(this)" placeholder="DD/MM/YYYY"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="RRV_txt_From" runat="server" ControlToValidate="txt_From"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                        Display="Dynamic" ValidationGroup="NEXT">*</asp:RegularExpressionValidator>
                                                    <asp:RequiredFieldValidator ID="rfv_from" runat="server" ErrorMessage="Enter From Date"
                                                        Display="Dynamic" SetFocusOnError="true" ControlToValidate="txt_From" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Working Till">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txt_To" runat="server" MaxLength="50" Width="100px" OnTextChanged="txt_To_TextChanged" placeholder="DD/MM/YYYY" AutoPostBack="true" Text='<%# Eval("Working_till") %>' CssClass="gvdate" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="REV_txt_To" runat="server" ControlToValidate="txt_To"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationGroup="NEXT" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                    <asp:RequiredFieldValidator ID="rfv_txt_To" runat="server" ErrorMessage="Enter Till Date"
                                                        ValidationGroup="NEXT" ControlToValidate="txt_To" Display="Dynamic" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Duration">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_period" runat="server" Width="90%" Text='<%#Eval("Duration") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Remove/ Delete">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="IbtnRemove" ImageUrl="images/delete.png" runat="server" ValidationGroup="vgExp"
                                                        ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("work_experienceID") %>'
                                                        OnClick="IbtnRemove_Click" />
                                                </ItemTemplate>
                                                <FooterStyle HorizontalAlign="Right" />
                                                <FooterTemplate>
                                                    <asp:ImageButton ID="ImgAddNew" runat="server" ValidationGroup="vgExp" ImageUrl="images/add1.jpg"
                                                        CssClass="flRight add" OnClick="ImgAddNew_Click" />
                                                </FooterTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                    <asp:HiddenField ID="hfCompYears" runat="server" />

                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:Button ID="btnPreviousEdu" runat="server" Text="Previous" CssClass="button"
                            OnClick="btnPreviousEdu_Click" />
                        <asp:Button ID="btn_nextEducation" runat="server" Text="Next" ValidationGroup="NEXT"
                            OnClick="btn_nextEducation_Click" CssClass="button" />
                        <br />
                        <br />
                        <asp:HiddenField ID="hf_Degree" runat="server" />
                        <asp:HiddenField ID="hf_Diploma" runat="server" />

                        <asp:HiddenField ID="hf_ITI" runat="server" />
                        <asp:HiddenField ID="hf_Apprenticeship" runat="server" />
                        <asp:HiddenField ID="hf_HSC" runat="server" />
                        <asp:HiddenField ID="hf_SSC" runat="server" />

                        <%------%>
                        <asp:HiddenField ID="hf_SSC_minper" runat="server" />
                        <asp:HiddenField ID="hf_HSC_minper" runat="server" />
                        <asp:HiddenField ID="hf_Graduation_minper" runat="server" />
                        <asp:HiddenField ID="hf_Diploma_minper" runat="server" />
                        <asp:HiddenField ID="hf_Apprentice_minper" runat="server" />
                        <asp:HiddenField ID="hf_ITI_minper" runat="server" />
                        <asp:HiddenField ID="hf_Is_MDL_Employee" runat="server" />

                    </div>
                </div>
            </div>
        </div>
        <style>
            .width130 {
                width: 130px;
            }
        </style>
</asp:Content>
