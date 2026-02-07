<%@ Page Language="C#" MasterPageFile="~/MDLApprentice/User.master" AutoEventWireup="true"
    CodeFile="Educational_details.aspx.cs" Inherits="MDLJobPortal2016_Educational_details"
    EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>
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
    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function pageLoad() {
            debugger;
            $('#ContentPlaceHolder1_txtgraduation_Passing').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                minDate: new Date(2009, 12, 1),
                maxDate: '0',
                yearRange: '1960:2050'
            });
            $('#ContentPlaceHolder1_txtSSC_Passing').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy',
                minDate: new Date(2009, 12, 1),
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
     <link rel="stylesheet" href="//code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css"/>
  <link rel="stylesheet" href="/resources/demos/style.css"/>
  <script src="https://code.jquery.com/jquery-3.6.0.js"></script>
  <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.js"></script>
    <link href="../MDLJobPortal/css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />
      <script>
          $(function () {
              $("#ContentPlaceHolder1_txtITI_Admission").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  dateFormat: "dd/mm/yy"
              });

              $("#ContentPlaceHolder1_txtITI_Passing").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  dateFormat: "dd/mm/yy"
              });
              $(".gvdate").datepicker({
                  changeMonth: true,
                  changeYear: true,
                  dateFormat: "dd/mm/yy"
              });
              $('#ContentPlaceHolder1_txtSSC_Passing').datepicker({
                  changeMonth: true,
                  changeYear: true,
                  maxDate: '0',
                  yearRange: '1960:2050'
              });
          });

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
	
	const tables =document.querySelectorAll('table');
	
	tables.forEach(table=> {
	table.removeAttribute('role');
	});
	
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
                    <%-- <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                    <li class="active" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>
                     <li class="active" id="liPaI" runat="server"><a id="ancPaI" runat="server">Parent Info</a></li>
                    <li id="liPS" runat="server"><a id="ancPS" runat="server">Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">Upload Documents</a></li>--%>

                    <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                    <li class="active" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>
                    <li id="liPaI" runat="server"><a id="ancPaI" runat="server">Parent Info</a></li>
                    <li id="liPS" runat="server"><a id="ancPS" runat="server">Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">Upload Documents</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages">
                    <div id="divEducationExperience" runat="server" class="content-grid accordian-wrapper master-pages">
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">

                            <div id="tr_InstructorPostApplied" runat="server" visible="false" class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                                <strong>Post Applied for:</strong></>                                    
                                        <asp:DropDownList ID="ddl_PostApplied" runat="server" Width="750px" OnSelectedIndexChanged="ddl_PostApplied_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                <asp:Label ID="lbl_postapplied" runat="server" Visible="false"></asp:Label>
                                <asp:RequiredFieldValidator ID="rfdddl_PostApplied" runat="server" ControlToValidate="ddl_PostApplied"
                                            ErrorMessage="Please select post applied for Instructor" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                            </div>
                            <table width="100%" border="1" bordercolor="#CCCCCC" cellpadding="10" cellspacing="0"
                                bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;" id="tbl_education" runat="server">
                                <caption>
                                    Educational Qualification
                                </caption>
                                <tr>
                                    <th colspan="10" align="left">
                                          Educational Qualification
                                        <asp:HiddenField ID="hfRequestString" runat="server" />
                                        <asp:Label ID="lblEducation_eligibility" runat="server"></asp:Label>
                                    </th>
                                </tr>
                                
                                <tr>
                                    <td width="15%" valign="top">
                                        <strong>Name of exam/ course</strong>
                                    </td>
                                    <td width="15%" valign="top">
                                        <strong>Name of Institute</strong>
                                    </td>
                                    <td width="15%" valign="top" id="td_admission" runat="server">
                                        <strong>Year of Admission</strong><br />
                                        <span class="smltxt">(DD/MM/YYYY)</span>
                                    </td>
                                    <td width="10%" valign="top">
                                        <strong>Year of Passing</strong><br />
                                        <span class="smltxt">(DD/MM/YYYY)</span>
                                    </td>                                    
                                    <td width="10%" valign="top" id="td_subject" runat="server" visible="false">
                                        <strong>Subject</strong>
                                    </td>
                                    <td width="10%" valign="top" id="td_obtainedmarks" runat="server" visible="false">
                                        <strong>Marks Obtained</strong>
                                    </td>
                                    <td width="10%" valign="top" id="td_totalmarks" runat="server" visible="false">
                                        <strong>Total Marks</strong>
                                    </td>
                                    <td width="10%" valign="top">
                                        <strong>% of Marks</strong>
                                    </td>
                                    <td width="10%" valign="top">
                                        <strong>
                                            <asp:Label ID="lbl_Course" runat="server" Text="Type of Course"></asp:Label></strong>
                                    </td>
                                    <td width="10%" valign="top">
                                        <strong>
                                            <asp:Label ID="lbl_class" runat="server" Text="Class / Div."></asp:Label></strong>
                                    </td>
                                    <td width="10%" valign="top" id="td_attempt" runat="server" visible="false">
                                        <strong>
                                            <asp:Label ID="lbl_attempt" runat="server" Text="Whether Passed in first attempt"></asp:Label></strong>
                                    </td>
                                    <td width="15%" valign="top" id="td_trade" runat="server">
                                        <strong>
                                            <asp:Label ID="lbl_trade" runat="server" Text="Trade Applied For"></asp:Label></strong>
                                    </td>
                                </tr>
                                <tr id="tr_VIII" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">VIII<sup>th</sup>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtVIII_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtVIII_Institute" runat="server" ControlToValidate="txtVIII_Institute"
                                                ErrorMessage="Please Enter VIII Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtVIII_Admission" runat="server" MaxLength="100" class="width85 gvdate"  autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtVIII_Admission" runat="server" ControlToValidate="txtVIII_Admission"
                                                ErrorMessage="Please Enter VIII Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtVIII_Passing" runat="server" autocomplete="off" class="width85 gvdate" ></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtVIII_Passing" runat="server" ControlToValidate="txtVIII_Passing"
                                            ErrorMessage="Please select VIII year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txtVIII_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>

                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtVIII_Marks" AutoPostBack="true" runat="server" MaxLength="3" OnTextChanged="txtVIII_Marks_textChange" class="width85"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtVIII_Marks" runat="server" ControlToValidate="txtVIII_Marks"
                                            ErrorMessage="Please Enter VIII Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:Label ID="lbl_txtVIII_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="percentageRangeValidator" runat="server" ControlToValidate="txtVIII_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="fte_txtSSCPerc" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtVIII_Marks" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlVIII_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:Label ID="lbl_VIIMode" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddlVIII_Mode" runat="server" ControlToValidate="ddlVIII_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlVIII_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_graduationGrade" runat="server" ControlToValidate="ddlVIII_graduationGrade"
                                            ErrorMessage="Please select Education grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="tdVIII_attempt" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlVIII_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlVIII_PassedAttempt" runat="server" ControlToValidate="ddlVIII_PassedAttempt"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="tdVIII_trade" runat="server">
                                        <asp:DropDownList ID="ddlVIII_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlVIII_Trade" runat="server" ControlToValidate="ddlVIII_Trade"
                                            ErrorMessage="Please Select SSC grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr id="tr_SSC" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">SSC
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtSSC_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtSSC_Institute" runat="server" ControlToValidate="txtSSC_Institute"
                                                ErrorMessage="Please Enter SSC Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td_sscadmission" runat="server">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtSSC_Admission" runat="server" MaxLength="100" class="width85 gvdate"  autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtSSC_Admission" runat="server" ControlToValidate="txtSSC_Admission"
                                                ErrorMessage="Please Enter SSC Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">

                                        <asp:TextBox ID="txtSSC_Passing" runat="server" autocomplete="off" class="width85 gvdate" ></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtSSC_Passing" runat="server" ControlToValidate="txtSSC_Passing"
                                            ErrorMessage="Please select SSC year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txtSSC_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_sscsubject" runat="server" visible="false">
                                        <asp:TextBox ID="txtSSC_Subject" runat="server" class="width85" AutoComplete="off"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtsscSubject" runat="server" ControlToValidate="txtSSC_Subject"
                                            ErrorMessage="Please Enter SSC subject" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                       
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_sscObtainedmarks" runat="server" visible="false">
                                        <asp:TextBox ID="txtSSC_obtainedMarks" runat="server" class="width85" AutoComplete="off" OnTextChanged="txtSSC_obtainedMarks_TextChanged" AutoPostBack="true"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtSSC_obtainedMarks" runat="server" ControlToValidate="txtSSC_obtainedMarks"
                                            ErrorMessage="Please Enter Marks obtained in SSC" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                          
                                        <asp:Label ID="lbl_sscobtainedmarks" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_sscTotalmarks" runat="server" visible="false">
                                        <asp:TextBox ID="txtSSC_TotalMarks" runat="server" class="width85" OnTextChanged="txtSSC_TotalMarks_TextChanged" AutoPostBack="true" AutoComplete="off"></asp:TextBox>                                        
                                        <asp:CompareValidator ID="cmv_txtSSC_TotalMarks" Operator="GreaterThanEqual" runat="server"   ValidationGroup="SAVE" ControlToValidate="txtSSC_TotalMarks"  
                                                                ControlToCompare="txtSSC_obtainedMarks" ErrorMessage="Total marks should be always greater than marks obtained." SetFocusOnError="true" Display="Dynamic">
                                            </asp:CompareValidator>
                                        <asp:Label ID="lblSSC_marks" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_txtSSC_TotalMarks" runat="server" ControlToValidate="txtSSC_TotalMarks"
                                            ErrorMessage="Please Enter total marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                       
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtSSC_Marks" runat="server" MaxLength="3" class="width85" enabled="false" AutoComplete="off" OnTextChanged="txtSSC_Marks_textChange" AutoPostBack="true"></asp:TextBox>
                                        <asp:Label ID="lbl_txtSSC_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:TextBox ID="txt_graduationSSC_Marks" runat="server" MaxLength="3" class="width85" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtgraduationSSC_Marks" runat="server" ControlToValidate="txt_graduationSSC_Marks"
                                            ErrorMessage="Please Enter SSC Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <%--<asp:TextBox ID="txtSSC_Marks" AutoPostBack="true" runat="server" MaxLength="3" OnTextChanged="txtSSC_Marks_textChange" class="width85"></asp:TextBox>
                                        <asp:TextBox ID="txt_graduationSSC_Marks" runat="server" MaxLength="3" class="width85" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtSSC_Marks" runat="server" ControlToValidate="txtSSC_Marks"
                                            ErrorMessage="Please Enter SSC Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        
                                        
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtSSC_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtSSC_Marks" />--%>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlSSC_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlSSC_Mode" runat="server" ControlToValidate="ddlSSC_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlSSC_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlSSC_graduationGrade" runat="server" ControlToValidate="ddlSSC_graduationGrade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="tdSSC_attempt" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlSSC_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlSSC_PassedAttempt" runat="server" ControlToValidate="ddlSSC_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="tdSSC_trade" runat="server">
                                        <asp:DropDownList ID="ddlSSC_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlSSC_Trade" runat="server" ControlToValidate="ddlSSC_Trade"
                                            ErrorMessage="Please Select SSC grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>                                    
                                </tr>
                                <tr id="tr_HSC" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">HSC
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtHSC_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtHSC_Institute" runat="server" ControlToValidate="txtHSC_Institute"
                                                ErrorMessage="Please Enter HSC Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td_HSCAdmission" runat="server">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtHSC_Admission" runat="server" MaxLength="100" class="width85 gvdate"  autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtHSC_Admission" runat="server" ControlToValidate="txtHSC_Admission"
                                                ErrorMessage="Please Enter HSC Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtHSC_Passing" runat="server" autocomplete="off" class="width85 gvdate" ></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtHSC_Passing" runat="server" ControlToValidate="txtHSC_Passing"
                                            ErrorMessage="Please select HSC year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="reg_txtHSC_Passing" runat="server" ControlToValidate="txtHSC_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_HSCSubject" runat="server" visible="false">
                                        <asp:TextBox ID="txtHSC_Subject" runat="server" class="width85" AutoComplete="off"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtHSC_Subject" runat="server" ControlToValidate="txtHSC_Subject"
                                            ErrorMessage="Please Enter HSC subject" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                       
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtHSC_Marks" runat="server" MaxLength="3" class="width85" AutoComplete="off"></asp:TextBox>
                                       
                                        <asp:RequiredFieldValidator ID="rfd_txtHSC_Marks" runat="server" ControlToValidate="txtHSC_Marks"
                                            ErrorMessage="Please Enter HSC Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:Label ID="lbl_txtHSC_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="RangeValidator7" runat="server" ControlToValidate="txtHSC_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtHSC_Marks" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlHSC_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlHSC_Mode" runat="server" ControlToValidate="ddlHSC_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlHSC_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlHSC_graduationGrade" runat="server" ControlToValidate="ddlHSC_graduationGrade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td3" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlHSC_PassedAttempt" runat="server" visible="false">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="ddlHSC_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td4" runat="server">
                                        <asp:DropDownList ID="ddlHSC_Trade" runat="server" Style="width: 100px;" Visible="false">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="ddlHSC_Trade"
                                            ErrorMessage="Please Select HSC grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>                                    
                                </tr>
                                <tr id="tr_ITI" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF"><asp:Label ID="lbl_ITI" runat="server" Text="ITI"></asp:Label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtITI_Institute" runat="server" MaxLength="100" class="width85" AutoComplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtITI_Institute" runat="server" ControlToValidate="txtITI_Institute"
                                                ErrorMessage="Please Enter ITI Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td_ITIAdmission" runat="server">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtITI_Admission" runat="server" MaxLength="100" class="width85 gvdate" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtITI_Admission" runat="server" ControlToValidate="txtITI_Admission"
                                                ErrorMessage="Please Enter ITI Name Institute" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtITI_Passing" runat="server" autocomplete="off" class="width85 gvdate" onkeyup="validCal(this)" ></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtITI_Passing" runat="server" ControlToValidate="txtITI_Passing"
                                            ErrorMessage="Please select ITI year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txtITI_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_ITISubject" runat="server" visible="false">
                                        <asp:TextBox ID="txt_ITISubject" runat="server" class="width85" AutoComplete="off"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtITISubject" runat="server" ControlToValidate="txt_ITISubject"
                                            ErrorMessage="Please Enter ITI subject" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                       
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_ITIObtainedmarks" runat="server" visible="false">
                                        <asp:TextBox ID="txtITI_obtainedMarks" runat="server" class="width85" AutoComplete="off" OnTextChanged="txtITI_obtainedMarks_TextChanged" AutoPostBack="true"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtITI_obtainedMarks" runat="server" ControlToValidate="txtITI_obtainedMarks"
                                            ErrorMessage="Please Enter Marks obtained in ITI" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>  
                                        <asp:Label ID="lbl_ITIobtainedmarks" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_ITITotalmarks" runat="server" visible="false">
                                        <asp:TextBox ID="txtITI_TotalMarks" runat="server" class="width85" OnTextChanged="txtITI_TotalMarks_TextChanged" AutoPostBack="true" AutoComplete="off"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtITI_TotalMarks" runat="server" ControlToValidate="txtITI_TotalMarks"
                                            ErrorMessage="Please Enter total marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator> 
                                        <asp:Label ID="lblITI_marks" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                                      <%--  <asp:CompareValidator ID="cmv_txtITI_TotalMarks" Operator="GreaterThanEqual" runat="server"   ValidationGroup="SAVE" ControlToValidate="txtITI_TotalMarks"  
                                       ControlToCompare="txtITI_obtainedMarks" ErrorMessage="Total marks should be always greater than marks obtained." SetFocusOnError="true" Display="Dynamic"></asp:CompareValidator>--%>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtITI_Marks" runat="server" MaxLength="3" class="width85" enabled="false" AutoComplete="off"></asp:TextBox>
                                        <asp:Label ID="lbl_txtITI_Marks_check_eligibility_Per" runat="server"></asp:Label>                                        
                                       <asp:TextBox ID="txtITI_otherMarks" runat="server" MaxLength="3" class="width85" Visible="false"></asp:TextBox>
                                        </td>
                                    <%--<td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtITI_Marks" runat="server" MaxLength="3" class="width85" OnTextChanged="txtITI_Marks_textChange" AutoPostBack="true"></asp:TextBox>
                                        <asp:TextBox ID="txtITI_otherMarks" runat="server" MaxLength="3" class="width85" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtITI_Marks" runat="server" ControlToValidate="txtITI_Marks"
                                            ErrorMessage="Please Enter ITI Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:Label ID="lbl_txtITI_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtITI_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtITI_Marks" />
                                    </td>--%>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlITI_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblITI_Mode" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddlITI_Mode" runat="server" ControlToValidate="ddlITI_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlITI_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlITI_graduationGrade" runat="server" ControlToValidate="ddlITI_graduationGrade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="tdITI_Attempt" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlITI_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlITI_PassedAttempt" runat="server" ControlToValidate="ddlITI_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="Select" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td_ITI_trade" runat="server">
                                        <asp:DropDownList ID="ddlITI_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlITI_Trade" runat="server" ControlToValidate="ddlITI_Trade"
                                            ErrorMessage="Please Select ITI grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="tdITI_Experience" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlITI_Experience" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlITI_Experience_SelectedIndexChanged">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlITI_Experience" runat="server" ControlToValidate="ddlITI_Experience"
                                            ErrorMessage="Please select experience" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="Select" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="tdITI_ExpYears" runat="server" visible="false">
                                        <asp:TextBox ID="txtITI_ExperienceYears" runat="server" class="width85"></asp:TextBox>                                       
                                        <asp:RequiredFieldValidator ID="rfd_ITI_ExperienceYears" runat="server" ControlToValidate="txtITI_ExperienceYears"
                                            ErrorMessage="Please Enter ITI Experience" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false" InitialValue="0">*</asp:RequiredFieldValidator>  
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtITI_ExperienceYears" />                                     
                                    </td>
                                </tr>
                                <tr id="tr_Diploma" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">                                        
                                       <asp:Label runat="server" ID="lbl_Diploma"></asp:Label>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtDiploma_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtDiploma_Institute" runat="server" ControlToValidate="txtDiploma_Institute"
                                                ErrorMessage="Please Enter Diploma Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td_DiplomaAdmission" runat="server">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtDiploma_Admission" runat="server" MaxLength="100" class="width85 gvdate"  autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtDiploma_Admission" runat="server" ControlToValidate="txtDiploma_Admission"
                                                ErrorMessage="Please Enter Admission date." Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtDiploma_Passing" runat="server" autocomplete="off" class="width85 gvdate"> </asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtDiploma_Passing" runat="server" ControlToValidate="txtDiploma_Passing"
                                            ErrorMessage="Please select Diploma year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ControlToValidate="txtDiploma_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_diplomaSubject" runat="server" visible="false">
                                        <asp:TextBox ID="txt_DiplomaSubject" runat="server" class="width85"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txt_DiplomaSubject" runat="server" ControlToValidate="txt_DiplomaSubject"
                                            ErrorMessage="Please Enter Diploma subject" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                       
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtDiploma_Marks" runat="server" MaxLength="3" class="width85" OnTextChanged="txtDiploma_Marks_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtDiploma_Marks" runat="server" ControlToValidate="txtDiploma_Marks"
                                            ErrorMessage="Please Enter Diploma Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:Label ID="lbl_txtDiploma_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="RangeValidator6" runat="server" ControlToValidate="txtDiploma_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtDiploma_Marks" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlDiploma_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblDiploma_Mode" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddlDiploma_Mode" runat="server" ControlToValidate="ddlDiploma_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlDiploma_Grade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlDiploma_Grade" runat="server" ControlToValidate="ddlDiploma_Grade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_DiplomaPassedAttempt" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlDiploma_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlDiploma_PassedAttempt" runat="server" ControlToValidate="ddlDiploma_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="tdDiploma_Trade" runat="server">
                                        <asp:DropDownList ID="ddlDiploma_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                         <asp:Label ID="lblDiploma_Trade" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddlDiploma_Trade" runat="server" ControlToValidate="ddlDiploma_Trade"
                                            ErrorMessage="Please Select Diploma grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_DiplomaExperience" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlDiploma_Experience" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDiploma_Experience_SelectedIndexChanged"> 
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlDiploma_Experience" runat="server" ControlToValidate="ddlDiploma_Experience"
                                            ErrorMessage="Please select Experience" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="Select" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_DiplomaExpYears" runat="server" visible="false">
                                        <asp:TextBox ID="txtDiploma_ExpYears" runat="server" class="width85"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtDiploma_ExpYears" runat="server" ControlToValidate="txtDiploma_ExpYears"
                                            ErrorMessage="Please Enter Diploma Experience" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false" InitialValue="0">*</asp:RequiredFieldValidator>   
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtDiploma_ExpYears" />                                        
                                    </td>
                                </tr>
                                <tr id="tr_graduation" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddl_graduation" runat="server" Style="width: 100px;" OnSelectedIndexChanged="ddl_graduation_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Graduation" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="Diploma" Value="5"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="lbl_GraduationEducationId" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblGraduation" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddl_graduation" runat="server" ControlToValidate="ddl_graduation"
                                            ErrorMessage="Please select exam" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtgraduation_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtgaduation_Institute" runat="server" ControlToValidate="txtgraduation_Institute"
                                                ErrorMessage="Please Enter Graduation Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="td_GradAdmission" runat="server">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtgraduation_Admission" runat="server" MaxLength="100" class="width85 gvdate"  autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtgraduation_Admission" runat="server" ControlToValidate="txtgraduation_Admission"
                                                ErrorMessage="Please Enter Admission date." Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
<%--  <asp:TextBox ID="TextBox1" runat="server" autocomplete="off" class="width85 gvdate" ></asp:TextBox>--%>
                                        <asp:TextBox  ID="txtgraduation_Passing" runat="server" autocomplete="off" min="10/01/2023" class="width85 gvdate" OnTextChanged="txtgraduation_Passing_TextChanged" Autopostback="true" ></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtgraduation_Passing" runat="server" ControlToValidate="txtgraduation_Passing"
                                            ErrorMessage="Please select Graduation year of passing date" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ControlToValidate="txtgraduation_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">DATE NOT WELL FROMERT</asp:RegularExpressionValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_GradSubject" runat="server" visible="false">
                                        <asp:TextBox ID="txt_gradSubject" runat="server" class="width85"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txt_gradSubject" runat="server" ControlToValidate="txt_gradSubject"
                                            ErrorMessage="Please Enter Graduation/Diploma subject" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>                                       
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtgraduation_Marks" runat="server" MaxLength="3" class="width85" OnTextChanged="txtgraduation_Marks_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtgraduation_Marks" runat="server" ControlToValidate="txtgraduation_Marks"
                                            ErrorMessage="Please Enter Graduation Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txt_excGraduationMarks" runat="server" MaxLength="3" class="width85" Visible="false"></asp:TextBox>
                                        <asp:Label ID="lbl_txtgraduation_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="RangeValidator5" runat="server" ControlToValidate="txtgraduation_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtgraduation_Marks" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlgraduation_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblGraduation_mode" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddlgraduation_Mode" runat="server" ControlToValidate="ddlgraduation_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlgraduation_Grade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlgraduation_Grade" runat="server" ControlToValidate="ddlgraduation_Grade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_GradAttempt" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlGraduation_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlGraduation_PassedAttempt" runat="server" ControlToValidate="ddlGraduation_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" id="tdGraduaction_trade" runat="server">
                                        <asp:DropDownList ID="ddlGraduation_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblGraduation_trade" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfd_ddlGraduation_Trade" runat="server" ControlToValidate="ddlGraduation_Trade"
                                            ErrorMessage="Please Select Graduation grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_GradExperience" runat="server" visible="false">
                                        <asp:DropDownList ID="ddlGraduation_Experience" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlGraduation_Experience_SelectedIndexChanged">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlGraduation_Experience" runat="server" ControlToValidate="ddlGraduation_Experience"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="Select" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11" id="td_GradExpYears" runat="server" visible="false">
                                        <asp:TextBox ID="txtGraduation_ExpYears" runat="server" class="width85"></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfd_txtGraduation_ExpYears" runat="server" ControlToValidate="txtGraduation_ExpYears"
                                            ErrorMessage="Please Enter Graduation/Diploma Experience" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false" InitialValue="0">*</asp:RequiredFieldValidator>   
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtGraduation_ExpYears" />                                        
                                    </td>
                                </tr>                                
                                <%--<tr id="tr_Instructor" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">Instructor on Contract
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtInstructor_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtInstructor_Institute" runat="server" ControlToValidate="txtInstructor_Institute"
                                                ErrorMessage="Please Enter Instructor Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtInstructor_Admission" runat="server" MaxLength="100" class="width85 gvdate" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtInstructor_Admission" runat="server" ControlToValidate="txtInstructor_Admission"
                                                ErrorMessage="Please Enter Admission date." Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtInstructor_Passing" runat="server" autocomplete="off" class="width85 gvdate" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtInstructor_Passing" runat="server" ControlToValidate="txtInstructor_Passing"
                                            ErrorMessage="Please select year of passing" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtInstructor_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtInstructor_Marks" runat="server" MaxLength="3" class="width85" OnTextChanged="txtInstructor_Marks_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtInstructor_Marks" runat="server" ControlToValidate="txtInstructor_Marks"
                                            ErrorMessage="Please Enter Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:Label ID="lbl_txtInstructor_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="RangeValidator7" runat="server" ControlToValidate="txtInstructor_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtInstructor_Marks" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlInstructor_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlInstructor_Mode" runat="server" ControlToValidate="ddlInstructor_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlInstructor_Grade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlInstructor_Grade" runat="server" ControlToValidate="ddlInstructor_Grade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                   <%-- <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlInstructor_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlInstructor_PassedAttempt" runat="server" ControlToValidate="ddlInstructor_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddlInstructor_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlInstructor_Trade" runat="server" ControlToValidate="ddlInstructor_Trade"
                                            ErrorMessage="Please Select grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>--%>
                                <%--<tr id="tr_Excellence" runat="server" visible="false">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">Center of Excellence
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtExcellence_Institute" runat="server" MaxLength="100" class="width85"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtExcellence_Institute" runat="server" ControlToValidate="txtExcellence_Institute"
                                                ErrorMessage="Please Enter Excellence Institute Name" Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txtExcellence_Admission" runat="server" MaxLength="100" class="width85 gvdate" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfd_txtExcellence_Admission" runat="server" ControlToValidate="txtExcellence_Admission"
                                                ErrorMessage="Please Enter Admission date." Display="Dynamic" SetFocusOnError="true"
                                                ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txtExcellence_Passing" runat="server" autocomplete="off" class="width85 gvdate" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtExcellence_Passing" runat="server" ControlToValidate="txtExcellence_Passing"
                                            ErrorMessage="Please select year of passing" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator10" runat="server" ControlToValidate="txtExcellence_Passing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>
                
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txtExcellence_Marks" runat="server" MaxLength="3" class="width85" OnTextChanged="txtExcellence_Marks_TextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfd_txtExcellence_Marks" runat="server" ControlToValidate="txtExcellence_Marks"
                                            ErrorMessage="Please Enter Marks" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:Label ID="lbl_txtExcellence_Marks_check_eligibility_Per" runat="server"></asp:Label>
                                        <asp:RangeValidator ID="RangeValidator8" runat="server" ControlToValidate="txtExcellence_Marks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers, Custom"
                                            ValidChars="." TargetControlID="txtExcellence_Marks" />
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlExcellence_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlExcellence_Mode" runat="server" ControlToValidate="ddlExcellence_Mode"
                                            ErrorMessage="Please select Mode" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlExcellence_Grade" runat="server">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlExcellence_Grade" runat="server" ControlToValidate="ddlExcellence_Grade"
                                            ErrorMessage="Please select Degree grade" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlExcellence_PassedAttempt" runat="server">
                                            <asp:ListItem Value="Select">Select</asp:ListItem>
                                            <asp:ListItem Value="Yes">Yes</asp:ListItem>
                                            <asp:ListItem Value="No">No</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlExcellence_PassedAttempt" runat="server" ControlToValidate="ddlExcellence_PassedAttempt"
                                            ErrorMessage="Please select Passed Attempt" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" Enabled="false" ValidationGroup="SAVE">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:DropDownList ID="ddlExcellence_Trade" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfd_ddlExcellence_Trade" runat="server" ControlToValidate="ddlExcellence_Trade"
                                            ErrorMessage="Please Select grade/division" Display="Dynamic" SetFocusOnError="true"
                                            InitialValue="0" ValidationGroup="SAVE" Enabled="false">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>--%>
                            </table>
                        </div>
                    </div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                            <table width="100%" border="1" bordercolor="#CCCCCC" cellpadding="10" cellspacing="0"
                                bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                                <caption>Additional Educational Qualification (If Any)</caption>

                                <tr>
                                    <th colspan="8" align="left">Additional Educational Qualification (If Any)
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                    </th>
                                </tr>
                                <tr>
                                    <td width="20%" valign="top">
                                        <strong>Exam Passed</strong>
                                    </td>
                                    <td width="20%" valign="top">
                                        <strong>Name of Institute</strong>
                                    </td>
                                    <td width="15%" valign="top">
                                        <strong>Passing Date</strong><br />
                                        <span class="smltxt">(DD/MM/YYYY)</span>
                                    </td>

                                    <td width="10%" valign="top">
                                        <strong>% of Marks</strong>
                                    </td>
                                    <td width="10%" valign="top">
                                        <strong>Type of Course</strong>
                                    </td>
                                    <td width="15%" valign="top">
                                        <strong>Class / Div</strong>
                                    </td>
                                    <td width="20%" valign="top">
                                        <strong>Subject / Trade</strong>
                                    </td>
                                </tr>
                                <tr id="tr1" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txt_AddExam" runat="server" MaxLength="100" class="width130"></asp:TextBox>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txt_AddInstitute" runat="server" MaxLength="100" class="width170"></asp:TextBox>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txt_AddPassing" runat="server" autocomplete="off" class="width130 gvdate" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_AddPassing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>

                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txt_AddMarks" class="width50" MaxLength="3" runat="server"></asp:TextBox>

                                        <asp:RangeValidator ID="RangeValidator3" runat="server" ControlToValidate="txt_AddMarks"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_Mode" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlAddExam1_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txt_AddTrade" class="width130" MaxLength="20" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr id="tr2" runat="server">
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txt_AddExam2" runat="server" MaxLength="100" class="width130"></asp:TextBox>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <span class="smltxt">
                                            <asp:TextBox ID="txt_AddInstitute2" runat="server" MaxLength="100" class="width170"></asp:TextBox>
                                        </span>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" style="margin-left: 40px">
                                        <asp:TextBox ID="txt_AddPassing2" runat="server" autocomplete="off" class="width130 gvdate" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_AddPassing"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                    </td>

                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:TextBox ID="txt_AddMarks2" class="width50" MaxLength="3" runat="server"></asp:TextBox>
                                        <asp:RangeValidator ID="RangeValidator4" runat="server" ControlToValidate="txt_AddMarks2"
                                            Display="Dynamic" ValidationGroup="SAVE" ErrorMessage="Invalid Percentage" MaximumValue="100.00"
                                            MinimumValue="0.00" Type="Double">*</asp:RangeValidator>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddl_Mode2" runat="server" Style="width: 100px;">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF" class="style11">
                                        <asp:DropDownList ID="ddlAddExam2_graduationGrade" runat="server">
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:TextBox ID="txt_AddTrade2" class="width130" MaxLength="20" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <div class="clear">
                        <br />
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="98" align="left" valign="top">Academic related other information
                                </td>
                                <td>
                                    <asp:TextBox ID="txt_edu_otherinfo" runat="server" cols="65" Rows="3" TextMode="MultiLine"
                                        Width="485px"></asp:TextBox>
                                    <asp:RegularExpressionValidator runat='server' ID='RegularExpressionValidator3' ControlToValidate='txt_edu_otherinfo'
                                        ValidationExpression="(\s|.){0,500}$" ErrorMessage="Too Long Other Information"
                                        ValidationGroup="SAVE">*</asp:RegularExpressionValidator>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <asp:Button ID="btn_PreviousEducation" runat="server" Text="Previous" CssClass="button"
                            OnClick="btn_PreviousJob_Click" />
                        <asp:Button ID="btnSaveEducation" runat="server" Text="Next" CssClass="button" OnClick="btnSaveEducation_Click"
                            ValidationGroup="SAVE" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
