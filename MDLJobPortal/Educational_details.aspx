<%@ Page Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="Educational_details.aspx.cs" Inherits="MDLJobPortal2016_Educational_details" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <%-- <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>--%>
 <script type="text/javascript" src="js/jquery.min.js"></script>
<!-- <script src="../../js/jquery-ui.min-13.2.js"></script> -->
      <script type="text/javascript" src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js" integrity="sha256-lSjKY0/srUM9BE3dPm+c4fBo1dky2v27Gdjm2uoZaL0=" crossorigin="anonymous"></script> 
    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function pageLoad() {
            var ssc = $('#<%= txtSSCYOP.ClientID %>');
            $(ssc).datepicker({
                changeMonth: true,
                changeYear: true,
                //maxDate: '0',
				maxDate: new Date('2025-03-01'),
                dateFormat: 'dd/mm/yy',
                yearRange: '1960:2050'
            });

            var hsc = $('#<%= txtHSCYOP.ClientID %>');
            $(hsc).datepicker({
                changeMonth: true,
                changeYear: true,
                //maxDate: '0',
				maxDate: new Date('2025-03-01'),
                dateFormat: 'dd/mm/yy',
                yearRange: '1960:2050'
            });

            var diploma = $('#<%= txtdiplomaYOP.ClientID %>');
            $(diploma).datepicker({
                changeMonth: true,
                changeYear: true,
               // maxDate: '0',
				maxDate: new Date('2025-03-01'),
                dateFormat: 'dd/mm/yy',
                yearRange: '1960:2050'
            });

            var degree = $('#<%= txtDegreeYOP.ClientID %>');
            $(degree).datepicker({
                changeMonth: true,
                changeYear: true,
               // maxDate: '0',
				maxDate: new Date('2025-03-01'),
                dateFormat: 'dd/mm/yy',
                yearRange: '1960:2050'
            });

            var pgdegree = $('#<%= txtPGYOP.ClientID %>');
            $(pgdegree).datepicker({
                changeMonth: true,
                changeYear: true,
               // maxDate: '0',
				maxDate: new Date('2025-03-01'),
                dateFormat: 'dd/mm/yy',
                yearRange: '1960:2050'
            });

            var other = $('#<%= txtOthersYOP.ClientID %>');
            $(other).datepicker({
                changeMonth: true,
                changeYear: true,
               // maxDate: '0',
				maxDate: new Date('2025-03-01'),
                dateFormat: 'dd/mm/yy',
                yearRange: '1960:2050'
            });

            $('.gvdate').datepicker({
                changeMonth: true,
                changeYear: true,
                //maxDate: new Date($('#ContentPlaceHolder1_hdndate').val()),//Added by akash 24/08/2023
				maxDate: new Date('2025-03-01'),
                yearRange: '1960:2050',
                dateFormat: 'dd/mm/yy'//Added by akash 24/08/2023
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
	
	<script>
	
	document.addEventListener('DOMContentLoaded',(event)=>{
	
	const element =document.getElementById('edutable');
	if (element){
		element.removeAttribute('role');
	}
	});
	
	</script>
    <title>Edit Profile::Job Application Status:: Job Portal :: Mazagon Dock Limited</title>
    <div id="main-content">
        <div id="main-content-inner">
            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div class="title-grid">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="completed"><a id="ancPI" runat="server">व्यक्तिगत सूचना /
                        <br />
                        Personal Information</a></li>
                    <li class="active" id="liEQ" runat="server"><a id="ancEQ" runat="server">शैक्षिक योग्यता /
                        <br />
                        Educational
                        Qualification</a></li>
                    <li id="liWE" runat="server"><a id="ancWE" runat="server">कार्य अनुभव /<br />
                        Work Experience</a></li>
                    <li id="liPS" runat="server"><a id="ancPS" runat="server">फोटो एवं हस्ताक्षर अपलोड करें /
                        <br />
                        Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">दस्तावेज अपलोड करें /
                        <br />
                        Upload Documents</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages">
                    <div id="divEducationExperience" runat="server">
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <table width="100%" id="edutable" border="1" bordercolor="#CCCCCC" cellpadding="10" cellspacing="0"
                                bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                                  <caption  align="left">शैक्षिक योग्यता / Educational Qualification
                                        <asp:HiddenField ID="hfRequestString" runat="server" />
                                    </caption>
                                <tr>
                                  
                                    <th colspan="8">
                                        <asp:Label ID="lblEducation_eligibility" runat="server"></asp:Label>
                                    </th>
                                </tr>
                                <tr>
                                    <th scope="col"  width="15%" valign="top">
                                      <strong>परीक्षा कोर्स का नाम /<br />
                                            Name of exam course</strong>
                                    </th>
                                    <th scope="col"  width="15%" valign="top">
                                        <strong>संस्था का नाम /<br />
                                            Name of Institute</strong>
                                    </th>
                                    <th scope="col"  width="10%" valign="top">
                                        <strong>डिग्री / Degree</strong>
                                    </th>
                                    <th scope="col"  width="10%" valign="top">
                                        <strong>विशिष्टता / Specialization</strong>
                                    </th>
                                    <th scope="col"  width="10%" valign="top">
                                        <strong>कोर्स की अवधि / Course Duration</strong>
                                    </th>
                                    <th scope="col"  width="15%" valign="top">
                                        <strong>उत्तीर्ण होने की तिथि  / Passing Date</strong><br />
                                        <span class="smltxt">(DD/MM/YYYY)</span>
                                    </th>
                                    <th scope="col"  width="10%" valign="top">
                                        <strong>%</strong>
                                    </th>
                                    <th scope="col"  width="10%" valign="top">
                                        <strong>ग्रेड / Grade</strong>
                                    </th>
                                    <th scope="col"  width="15%" valign="top">
                                        <strong>कोर्स का प्रकार / Type of Course</strong>
                                    </th>
                                </tr>
                                <tr id="tr_ssc" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                       <label for="ContentPlaceHolder1_txtSSCNameInstitute" id="examcourse">   SSC/10<sup>th</sup></label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtSSCNameInstitute" runat="server" MaxLength="100" class="width85" aria-describedby="examcourse"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvSSCNameInstitute" runat="server" ControlToValidate="txtSSCNameInstitute"
                                                ErrorMessage="Please Enter SSC Name Institute" Display="Dynamic" SetFocusOnError="true" 
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtSSCDegree" runat="server" MaxLength="100" Text="SSC"  aria-describedby="examcourse"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvSSCDegree" runat="server" ControlToValidate="txtSSCDegree"
                                                ErrorMessage="Please Enter SSC Degree" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:Label ID="lbl_SSCSpec" runat="server" class="width85" Width="120" Text="NA"></asp:Label>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_SSCCourseDuration" runat="server" Text="1"></asp:Label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtSSCYOP" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvSSCYOP" runat="server" ControlToValidate="txtSSCYOP"
                                            ErrorMessage="Please select SSC year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revSSCYOP" runat="server" ControlToValidate="txtSSCYOP"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtSSCPerc" class="width50" MaxLength="5" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvSSCPerc" runat="server" ControlToValidate="txtSSCPerc"
                                            ErrorMessage="Please Enter SSC percentage" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="percentageRangeValidator" runat="server" ControlToValidate="txtSSCPerc"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtSSCPerc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtSSCPerc" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_SSCGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvSSCGrade" runat="server" ControlToValidate="ddl_SSCGrade"
                                            ErrorMessage="Please Select SSC grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_SSCType" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvSSCType" runat="server" ControlToValidate="ddl_SSCType"
                                            ErrorMessage="Please Select SSC Type of Course" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_hsc" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF"><label for="ContentPlaceHolder1_txtHSCNameInstitute" id="HSClbl">HSC/12<sup>th</sup></label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtHSCNameInstitute" runat="server" aria-describedby="HSClbl" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvHSCNameInstitute" runat="server" ControlToValidate="txtHSCNameInstitute"
                                                ErrorMessage="Please Enter HSC Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtHSCDegree" runat="server" Text="HSC" aria-describedby="HSClbl"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvHSCDegree" runat="server" ControlToValidate="txtHSCDegree"
                                                ErrorMessage="Please Enter HSC Degree Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:Label ID="lbl_HSCSpec" runat="server" class="width85" Width="120" Text="NA"></asp:Label>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_HSCCourseDuration" runat="server" class="width50" Text="1"></asp:Label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtHSCYOP" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvHSCYOP" runat="server" ControlToValidate="txtHSCYOP"
                                            ErrorMessage="Please select HSC year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revHSCYOP" runat="server" ControlToValidate="txtHSCYOP"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtHSCPerc" class="width50" MaxLength="5" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvHSCPerc" runat="server" ControlToValidate="txtHSCPerc"
                                            ErrorMessage="Please Enter HSC percentage" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtHSCPerc"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtHSCPerc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtHSCPerc" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_HSCGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvHSCGrade" runat="server" ControlToValidate="ddl_HSCGrade"
                                            ErrorMessage="Please Select HSC Grade" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" InitialValue="0" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_HSCType" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvHSCType" runat="server" ControlToValidate="ddl_HSCType"
                                            ErrorMessage="Please Select HSC Type of Course" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" InitialValue="0" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_diploma" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF"><label for="ContentPlaceHolder1_txtDiplomaNameInstitute" id="Diplomalbl">Diploma</label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtDiplomaNameInstitute" runat="server" MaxLength="100" class="width85" aria-describedby="Diplomalbl"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvDiplomaNameInstitute" runat="server" ControlToValidate="txtDiplomaNameInstitute"
                                                ErrorMessage="Please Enter Diploma Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txt_diplomaDegree" runat="server" aria-describedby="Diplomalbl"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvdiplomaDegree" runat="server" ControlToValidate="txt_diplomaDegree"
                                                ErrorMessage="Please Enter Diploma Degree" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:Label ID="lbl_diplomaSpec" runat="server" class="width85" Width="120" Text="NA"></asp:Label>
                                            &nbsp;</span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddldiplomaCourseDuration" runat="server">
                                            <asp:ListItem Value="0" Text="select"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvdiplomaCourseDuration" runat="server" ControlToValidate="ddldiplomaCourseDuration"
                                            ErrorMessage="Please Select Diploma Duration" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false" InitialValue="0">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtdiplomaYOP" runat="server" autocomplete="off" class="width85"
                                            onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvdiplomaYOP" runat="server" ControlToValidate="txtdiplomaYOP"
                                            ErrorMessage="Please Enter Diploma year of passing Date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revdiplomaYOP" runat="server" ControlToValidate="txtdiplomaYOP"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtDiplomaPerc" runat="server" class="width50" MaxLength="5"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvDiplomaPerc" runat="server" ControlToValidate="txtDiplomaPerc"
                                            ErrorMessage="Please Enter Diploma Percentage" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtDiplomaPerc"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtDiplomaPerc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtDiplomaPerc" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_DiplomaGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvDiplomaGrade" runat="server" ControlToValidate="ddl_DiplomaGrade"
                                            ErrorMessage="Please Select Diploma Grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_DiplomaType" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvDiplomaType" runat="server" ControlToValidate="ddl_DiplomaType"
                                            ErrorMessage="Please Select Diploma course type" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_graduation" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF"><label for="ContentPlaceHolder1_txtUGNameInstitute" id="DegreeLBL"> Degree</label>
                                        <asp:HiddenField ID="hfIsDegree" runat="server" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtUGNameInstitute" runat="server" MaxLength="100" class="width85" aria-describedby="DegreeLBL"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvUGNameInstitute" runat="server" ControlToValidate="txtUGNameInstitute"
                                                ErrorMessage="Please Enter Degree Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:DropDownList ID="ddlUGDegree" aria-describedby="DegreeLBL" runat="server" AutoPostBack="True" Width="160"
                                                onchange="javascript: setTimeout('__doPostBack(\'ddlUGDegree\',\'\')', 0); form1.submit();"
                                                OnSelectedIndexChanged="ddlUGDegree_SelectedIndexChanged" Style="position: static">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvUGDegree" runat="server" ControlToValidate="ddlUGDegree"
                                                ErrorMessage="Please select Degree" Display="Dynamic" SetFocusOnError="true"
                                                InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 80px">
                                        <asp:DropDownList ID="ddlUGSpec" runat="server" Width="120">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvUGSpec" runat="server" ControlToValidate="ddlUGSpec"
                                            ErrorMessage="Please select Degree Specialization" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:Label ID="lbl_DegreeCourseDuration" runat="server" class="width50" Visible="false"></asp:Label>
                                        <asp:DropDownList ID="ddlDegreeCourseDuration" runat="server">
                                            <asp:ListItem Value="0" Text="select"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvddlDegreeCourseDuration" runat="server" ControlToValidate="ddlDegreeCourseDuration"
                                            ErrorMessage="Please Select Degree Duration" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false" InitialValue="0">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtDegreeYOP" runat="server" autocomplete="off" class="width85"
                                            onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvDegreeYOP" runat="server" ControlToValidate="txtDegreeYOP"
                                            ErrorMessage="Please select Degree year of passing Date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revDegreeYOP" runat="server" ControlToValidate="txtDegreeYOP"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtUGPerc" class="width50" MaxLength="5" runat="server"></asp:TextBox>
                                        <asp:Label ID="lbl_UG_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvUGPerc" runat="server" ControlToValidate="txtUGPerc"
                                            ErrorMessage="Please Enter Degree percentage" Display="Dynamic" SetFocusOnError="true"
                                            Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="txtUGPerc"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtUGPerc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtUGPerc" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvgraduationGrade" runat="server" ControlToValidate="ddl_graduationGrade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_GraduationType" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvGraduationType" runat="server" ControlToValidate="ddl_GraduationType"
                                            ErrorMessage="Please select Degree Type fo course" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_post_graduation" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF"><label for="ContentPlaceHolder1_txtPGNameInstitute" id="PostGraduation">Post Graduation</label>
                                        <asp:HiddenField ID="hfIsPostGraduation" runat="server" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtPGNameInstitute" runat="server" MaxLength="100" class="width85" aria-describedby="PostGraduation"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvPGNameInstitute" runat="server" ControlToValidate="txtPGNameInstitute"
                                                ErrorMessage="Please Enter Post Graduation Institute Name" Display="Dynamic"
                                                SetFocusOnError="true" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:DropDownList ID="ddlPGDegree" runat="server" aria-describedby="PostGraduation" AutoPostBack="True" onchange="javascript: setTimeout('__doPostBack(\'ddlPGDegree\',\'\')', 0); form1.submit();"
                                                OnSelectedIndexChanged="ddlPGDegree_SelectedIndexChanged" Style="position: static">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvPGDegree" runat="server" ControlToValidate="ddlPGDegree"
                                                ErrorMessage="Please Select Post Graduation Degree" Display="Dynamic" SetFocusOnError="true"
                                                InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:DropDownList ID="ddlPGSpec" runat="server" aria-describedby="PostGraduation" Width="120">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvPGSpec" runat="server" ControlToValidate="ddlPGSpec"
                                                ErrorMessage="Please Select Post Graduation Specialization" Display="Dynamic"
                                                SetFocusOnError="true" InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_PGCourseDuration" runat="server" aria-describedby="PostGraduation" Visible="false"></asp:Label>
                                        <asp:DropDownList ID="ddlPGCourseDuration" aria-describedby="PostGraduation" runat="server">
                                            <asp:ListItem Value="0" Text="select"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvddlPGCourseDuration" runat="server" ControlToValidate="ddlPGCourseDuration"
                                            ErrorMessage="Please Select Post Graduation Duration" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false" InitialValue="0">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtPGYOP" runat="server" autocomplete="off" class="width85" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvPGYOP" runat="server" ControlToValidate="txtPGYOP"
                                            ErrorMessage="Please Enter Post Graduation year of passing Date" Display="Dynamic"
                                            SetFocusOnError="true" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revPGYOP" runat="server" ControlToValidate="txtPGYOP"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtPGPerc" class="width50" MaxLength="5" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvPGPerc" runat="server" ControlToValidate="txtPGPerc"
                                            ErrorMessage="Please Enter Post Graduation Percentage" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txtPGPerc"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <asp:Label ID="lbl_PGCheckEligibility_Per" runat="server"></asp:Label>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtPGPerc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtPGPerc" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_PG_Grade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvPG_Grade" runat="server" ControlToValidate="ddl_PG_Grade"
                                            ErrorMessage="Please Select Post Graduation Grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_PGType" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvPGType" runat="server" ControlToValidate="ddl_PGType"
                                            ErrorMessage="Please Select Post Graduation course type" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_other" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 120px">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtOthersexam" runat="server" MaxLength="255" class="width85"></asp:TextBox>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtOtherNameInstitute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtOthersDegree" runat="server" MaxLength="255"></asp:TextBox>
                                            &nbsp;</span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtOthersSpec" runat="server" MaxLength="255" Width="120" class="width85"></asp:TextBox>
                                            &nbsp;</span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddlOthersCourseDuration" runat="server">
                                            <asp:ListItem Value="0" Text="select"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txtOthersYOP" runat="server" autocomplete="off" MaxLength="20" class="width85"
                                            onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="rev_txtOthersYOP" runat="server" ControlToValidate="txtOthersYOP"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtOther_perc" runat="server" class="width50" MaxLength="5"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="txtOther_perc"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtOther_perc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtOther_perc" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_OtherGrade" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_OtherType" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <caption>शिक्षा संबंधित अन्य जानकारी / Academic related other information</caption>
                                <tr>
                                    <td width="35%"><label for="ContentPlaceHolder1_txt_edu_otherinfo">शिक्षा संबंधित अन्य जानकारी / Academic related other information</label>
                                    </td>
                                    <td width="65%">
                                        <asp:TextBox ID="txt_edu_otherinfo" onkeypress="validateKeypressCustom();" runat="server" cols="65" Rows="3" TextMode="MultiLine"
                                            onKeyUp="TextBoxMaxLength1(this, '', 500)" Width="485px"></asp:TextBox>
                                        <asp:RegularExpressionValidator runat='server' ID='RegularExpressionValidator3' ControlToValidate='txt_edu_otherinfo'
                                            ValidationExpression="(\s|.){0,500}$" ErrorMessage="Too Long Other Information"
                                            ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                            </table>
                        </div>
                      
                        <%--  <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowSummary="false"
                            ValidationGroup="SAVE" ShowMessageBox="true" />--%>
                        <asp:Button ID="btn_PreviousEducation" runat="server" Text="पिछला / Previous" CssClass="button"
                            OnClick="btn_PreviousJob_Click" />
                        <asp:Button ID="btnSaveEducation" runat="server" Text="जमा करें / Save" CssClass="button" OnClick="btnSaveEducation_Click"
                            ValidationGroup="SAVE" />
                    </div>
                    <div id="divWorkExperience" runat="server" visible="false">
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <asp:CheckBox ID="chkFresher" runat="server" Text="&nbsp;&nbsp;कोई अनुभव नहीं / No Experience" OnCheckedChanged="chkFresher_CheckedChanged"
                                AutoPostBack="true" />
                        </div>
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <table width="100%" border="0" cellspacing="0" cellpadding="10" class="colored-table"
                                style="border-collapse: collapse;">
                                <tr>
                                    <th align="left" width="80%">कार्य अनुभव / Work Experience
                                    </th>
                                    <th width="20%">
                                        <asp:Label ID="lblExperience_eligibility" runat="server"></asp:Label>
                                    </th>
                                </tr>
                            </table>
                            <table width="100%" border="1" cellspacing="0" cellpadding="10" class="colored-table"
                                style="border-collapse: collapse;">
                                <tr>
                                    <td width="20%">कुल पद शैक्षिक अनुभव / Total Post Qualification Experience
                                    </td>
                                    <td width="45%">
                                        <asp:HiddenField ID="hfDays" runat="server" />
                                        <asp:Label ID="lblTotalDuration" runat="server"></asp:Label>
                                        <asp:Label ID="lblFresher" runat="server" Text="Fresher" Visible="false"></asp:Label>
                                        <br />
                                    </td>
                                    <td width="15%">कुल अनुभव / Total Experience
                                    </td>
                                    <td width="20%">
                                        <asp:HiddenField ID="hfAllDays" runat="server" />
                                        <asp:Label ID="lblAllExperienceDuration" runat="server"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                             <asp:HiddenField ID="hdndate" runat="server" /> <%--added by Akash 24/08/2023--%>
                            <asp:GridView ID="GvExperienceDetails" runat="server" ShowFooter="true" AutoGenerateColumns="false"
                                Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="GvExperienceDetails_RowDataBound">
                                <Columns>
                                    <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                    <asp:TemplateField HeaderText="क्या वर्तमान कर्मचारी हैं / IS Current Employee">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkIsCurEmp" runat="server" OnCheckedChanged="chkIsCurEmp_CheckedChanged"
                                                AutoPostBack="true" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="कंपनी का नाम / Company Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblwork_experienceID" runat="server" Text='<%# Eval("work_experienceID") %>'
                                                Visible="false"></asp:Label>
                                            <asp:TextBox ID="txt_company_name" onkeypress="validateKeypressAlpha();" runat="server" Text='<%# Eval("Company_Name") %>'
                                                Width="90%"></asp:TextBox>

                                            <asp:RequiredFieldValidator ID="rfv_txt_company_name" runat="server" ControlToValidate="txt_company_name"
                                                ErrorMessage="Enter Company Name" Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="कंपनी का पता / Company Address">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_company_Address"  onkeypress="validateKeypressCustom();" runat="server" Width="90%" Text='<%# Eval("Company_Address") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_company_Address" runat="server" ControlToValidate="txt_company_Address"
                                                ErrorMessage="Enter Company Address" Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="कंपनी का प्रकार / Type of Company">
                                        <ItemTemplate>
                                            <asp:DropDownList ID="ddl_companyType" runat="server" Width="90%" CssClass="select small"
                                                OnSelectedIndexChanged="ddl_companyType_SelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ControlToValidate="ddl_companyType" CssClass="ErrorMsg"
                                                ErrorMessage='Select Company Type.' ID="RFEddl_companyType" InitialValue="0"
                                                runat="server" Display="Dynamic" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="पद / Designation">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_designation" onkeypress="validateKeypressAlpha();" runat="server" Width="90%" Text='<%# Eval("Designation") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_designation" runat="server" ControlToValidate="txt_designation"
                                                ErrorMessage="Enter Designation" Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="से कार्यरत / Working From">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_From" runat="server" autocomplete="off" MaxLength="50" Width="85px"
                                                onchange="javascript: setTimeout('__doPostBack(\'txt_From\',\'\')', 0); form1.submit();"
                                                OnTextChanged="txt_From_TextChanged" Style="position: static" AutoPostBack="true"
                                                Text='<%# Eval("Working_From") %>' CssClass="gvdate" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvFrom" runat="server" ControlToValidate="txt_From"
                                                ErrorMessage="Enter From Date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                            <%--     <asp:RegularExpressionValidator ID="revFrom" runat="server" ControlToValidate="txt_From"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RegularExpressionValidator>--%>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="तक कार्यरत / Working Till">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_To" runat="server" autocomplete="off" MaxLength="50" Width="85px"
                                                OnTextChanged="txt_To_TextChanged" onchange="javascript: setTimeout('__doPostBack(\'txt_To\',\'\')', 0); form1.submit();"
                                                Style="position: static" AutoPostBack="true" Text='<%# Eval("Working_till") %>'
                                                CssClass="gvdate" onkeyup="validCal(this)"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvTo" runat="server" ControlToValidate="txt_To"
                                                ErrorMessage="Enter To Date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="अवधि / Duration">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_period" runat="server" Width="90%" Text='<%#Eval("Duration") %>'></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="जॉब प्रोफाइल / Job Profile">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txt_job_profile" onkeypress="validateKeypressAlpha();" runat="server" MaxLength="50" Width="90%" Text='<%#Eval("Job_Profile") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfv_txt_job_profile" runat="server" ControlToValidate="txt_job_profile"
                                                ErrorMessage="Enter Job Profile" Display="Dynamic" SetFocusOnError="true" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="अतिरिक्त सूचना / Additional Info">
                                        <ItemTemplate>
                                            <asp:Label ID="lblTurnOverType" runat="server"></asp:Label>
                                            <asp:TextBox ID="txt_turn_Over" onkeypress="validateKeypressCustom();" runat="server" Width="90%" MaxLength="12" Text='<%#Eval("Turn_Over") %>'></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvturn_Over" runat="server" ControlToValidate="txt_turn_Over"
                                                ErrorMessage="Please Enter Pay Scale" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="हटाये/मिटाये / Remove/ Delete">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="IbtnRemove" ImageUrl="images/delete.png" runat="server" ValidationGroup="vgExp"
                                                ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("work_experienceID") %>'
                                                OnClick="IbtnRemove_Click" />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        <FooterStyle HorizontalAlign="Right" />
                                        <FooterTemplate>
                                            <asp:ImageButton ID="ImgAddNew" runat="server" ValidationGroup="vgExp" ImageUrl="images/add1.jpg"
                                                CssClass="flRight add" OnClick="ImgAddNew_Click" />
                                        </FooterTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                                <asp:HiddenField ID="hfCompYearsMDL" runat="server" />
                        </div>
                        <asp:Button ID="btnPreviousEdu" runat="server" Text="पिछला / Previous" CssClass="button"
                            OnClick="btnPreviousEdu_Click" />
                        <asp:Button ID="btnSaveWorkExp" runat="server" Text="अगला / Next" ValidationGroup="NEXT"
                            OnClick="btnSaveWorkExp_Click" CssClass="button" />
                        <br />
                        <br />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
