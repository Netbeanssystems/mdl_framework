<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NE-Job-Post.aspx.cs" Inherits="MDLJobPortal2016_NE_Job_Post" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Job Post :: Job Portal :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
 <script src="../../js/jquery-ui.min-13.2.js"></script>
    <script type="text/javascript" src="../../js/validation/Validation.js"></script>

    <script type="text/javascript" language="javascript">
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
    <script language="javascript" type="text/javascript">
        function CheckUncheckall(chk) {
            var chks = document.getElementById("tbl").getElementsByTagName("input");
            for (var i = 0; i < chks.length; i++) {
                if (chks[i].type == "checkbox") chks[i].checked = chk.checked;
            }
        }
        function CheckUncheckallTest(chk) {
            var chks = document.getElementById("gv_test_center").getElementsByTagName("input");
            for (var i = 0; i < chks.length; i++) {
                if (chks[i].type == "checkbox") chks[i].checked = chk.checked;
            }
        }

    </script>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_Submit").click(function (e) {
                var i = 0;
                $("#form1 input[type=text]").each(function () {
                    var p = $(this).val();
                    if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                        i = i + 1;
                        $(this).val('');
                    }
                });
                if (i > 0) {
                    alert("Html Tags not Allowed");
                    e.preventDefault();
                }
            });
        });
    </script>
    <script type="text/javascript">
        $('#txt_vh').blur(function () {
            var i = 0;
            if ($('#txt_vh').val() != '')
                i = i + parseInt($('#txt_vh').val());
            if ($('#txt_hh').val() != '')
                i = i + parseInt($('#txt_hh').val());
            if ($('#txt_oh').val() != '')
                i = i + parseInt($('#txt_oh').val());
            $('#txt_phy_dis_post').val(i);
        });
        $('#txt_hh').blur(function () {
            var i = 0;
            if ($('#txt_vh').val() != '')
                i = i + parseInt($('#txt_vh').val());
            if ($('#txt_hh').val() != '')
                i = i + parseInt($('#txt_hh').val());
            if ($('#txt_oh').val() != '')
                i = i + parseInt($('#txt_oh').val());
            $('#txt_phy_dis_post').val(i);
        });
        $('#txt_oh').blur(function () {
            var i = 0;
            if ($('#txt_vh').val() != '')
                i = i + parseInt($('#txt_vh').val());
            if ($('#txt_hh').val() != '')
                i = i + parseInt($('#txt_hh').val());
            if ($('#txt_oh').val() != '')
                i = i + parseInt($('#txt_oh').val());
            $('#txt_phy_dis_post').val(i);
        });
    </script>
    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }

        function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }
    </script>

    <script type="text/javascript">
        function DrivingTypeHide() {
            if (chk_Gate_reg.checked) {
                document.getElementById("tr_DrivingType").style.display = 'inline';
                ValidatorEnable(document.getElementById("rfv_rbtnDrivingType"), true);
            }
            else {
                document.getElementById("tr_DrivingType").style.display = 'none';
                ValidatorEnable(document.getElementById("rfv_rbtnDrivingType"), false);
            }
        }
    </script>
</head>
<body>
    <script type="text/javascript">
        $(function () {
            $("#<%=txt_job_post_date.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                onSelect: function (selected) {
                    $("#<%=txt_last_date_apply.ClientID %>").datepicker("option", "minDate", selected)
                }
            });
        });
        $(function () {
            $("#<%=txt_last_date_apply.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                onSelect: function (selected) {
                    $("#<%=txt_job_post_date.ClientID %>").datepicker("option", "maxDate", selected)
                }
            });
        });
        $(function () {
            $("#<%=txt_date_interview.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>'
            });
        });
        $(function () {
            $("#<%=txt_age_limit_on.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>'
            });
        });
        $(function () {
            $("#<%=txtExperience_Reckoned.ClientID %>").datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>'
            });
        });
    </script>
    <script type="text/javascript">
        function ValidateCheckBoxList(sender, args) {
            var checkBoxList = document.getElementById("<%=chklistExclusivelyPwdCategary.ClientID %>");
            var checkboxes = checkBoxList.getElementsByTagName("input");
            var isValid = false;
            for (var i = 0; i < checkboxes.length; i++) {
                if (checkboxes[i].checked) {
                    isValid = true;
                    break;
                }
            }
            args.IsValid = isValid;
        }
    </script>
    <script type="text/javascript">
        function ValidateDocumentCheckBox(sender, args) {
            var gridData = document.getElementById("gvDocuments");
            var isValid = false;
            if (gridData.rows.length > 0) {
                for (var i = 0; i < gridData.getElementsByTagName("input").length; i++) {
                    var node = gridData.getElementsByTagName("input")[i];
                    if (node != null && node.type == "checkbox" && node.checked) {
                        isValid = true;
                        break;
                    }
                }
            }
            if (isValid == false) {
                $('.accordian-wrapper > h2.accordian-heading:eq(4)').click();
            }
            args.IsValid = isValid;
        }

        function ValidateTestCenterCheckBox(sender, args) {
            var gridData = document.getElementById("gv_test_center");
            var isValid = false;
            if (gridData.rows.length > 0) {
                for (var i = 0; i < gridData.getElementsByTagName("input").length; i++) {
                    var node = gridData.getElementsByTagName("input")[i];
                    if (node != null && node.type == "checkbox" && node.checked) {
                        isValid = true;
                        break;
                    }
                }
            }
            if (isValid == false) {
                $('.accordian-wrapper > h2.accordian-heading:eq(3)').click();
            }
            args.IsValid = isValid;
        }
    </script>
    <form id="form1" runat="server">
        <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server" EnableHistory="true"
            EnablePartialRendering="true" EnablePageMethods="true">
        </cc1:ToolkitScriptManager>
        <!--#include file="../inc/header-control.asp" -->
        <div id="nav">
            <div id="myslidemenu" class="jqueryslidemenu">
                <ul>
                    <div id="divTech" runat="server">
                        <li><a href="job_post_list.aspx">होम / Home</a>
                            <ul>
                                <li><a href="job_post_list.aspx">सूची / List</a>
                                    <ul>
                                        <li><a href="job_post_list.aspx">अधिकारी / Executive</a></li>
                                        <li><a href="NE-Job_post_list.aspx">कर्मचारी / Non-Executive</a></li>
                                    </ul>
                                </li>
                            </ul>
                        </li>
                    </div>
                    <div id="divJobs" runat="server">
                        <div id="divEx" runat="server" visible="false">
                            <li><a href="job_post_list.aspx">होम / Home</a>
                                <ul>
                                    <li><a href="job_post_list.aspx">सूची / List</a>
                                    </li>
                                    <li><a href="Ex-Upcoming_job_post_list.aspx">आगामी जॉब्स / Upcoming Jobs</a>
                                    </li>
                                    <li><a href="job_post.aspx">जोड़े / Add</a>
                                    </li>
                                </ul>
                            </li>
                        </div>
                        <div id="divNE" runat="server" visible="false">
                            <li><a href="job_post_list.aspx">होम / Home</a>
                                <ul>
                                    <li><a href="NE-Job_post_list.aspx">सूची / List</a>
                                    </li>
                                    <li><a href="NE-Upcoming_Job_post_list.aspx">आगामी जॉब्स / Upcoming Jobs</a>
                                    </li>
                                    <li><a href="NE-Job-Post.aspx">जोड़े / Add</a>
                                    </li>
                                </ul>
                            </li>

                        </div>
                        <div id="divAll" runat="server" visible="false">
                            <li><a href="job_post_list.aspx">होम / Home</a>
                                <ul>
                                    <li><a href="job_post_list.aspx">सूची / List</a>
                                        <ul>
                                            <li><a href="job_post_list.aspx">अधिकारी / Executive</a></li>
                                            <li><a href="NE-Job_post_list.aspx">कर्मचारी / Non-Executive</a></li>
                                        </ul>

                                    </li>
                                    <li><a href="job_post_list.aspx">आगामी जॉब्स / Upcoming Jobs</a>
                                        <ul>
                                            <li><a href="Ex-Upcoming_job_post_list.aspx">Executive</a></li>
                                            <li><a href="NE-Upcoming_Job_post_list.aspx">Non-Executive</a></li>
                                        </ul>

                                    </li>
                                    <li><a href="job_post.aspx">Add</a>
                                        <ul>
                                            <li><a href="job_post.aspx">अधिकारी / Executive</a></li>
                                            <li><a href="NE-Job-Post.aspx">कर्मचारी / Non-Executive</a></li>
                                        </ul>
                                    </li>
                                </ul>
                            </li>
                        </div>
                        <li><a href="shortlist_candidates.aspx">चयन / Selection</a>
                            <ul>
                                <li><a href="shortlist_candidates.aspx">चयनित उम्मीदवार / Shortlist Candidate</a></li>
                                <li><a href="upload_data.aspx">डाटा अपलोड करे / Upload Data</a></li>
                                <li><a href="shortlist_forPI.aspx">व्यक्तिगत साक्षात्कार के लिए चयनित / Shortlist for
                                PI</a></li>
                                <li><a href="shortlist_for_final_merit_list.aspx">पिईएमई के लिए चयनित / Shortlist for
                                PEME</a></li>
                                <li><a href="pemeList.aspx">पिईएमई दस्तावेज़ का सत्यापन करे / Verify PEME Document</a></li>
                                <li><a href="final_merit_list.aspx">अंतिम चयनित सूची / Shortlist For Final Merit List</a></li>
                                <li><a href="travelling_alloance_list.aspx">यात्रा भत्ता का दावा सूची / Travelling Alloance List</a></li>
                                <li><a href="verify_attestation_form.aspx">सत्यापन फॉर्म को सत्यापित करें / Verify Attestation Form</a></li>
                                <li><a href="joining_candidate.aspx">जॉइनिंग उम्मीदवारों की सूची / Joining Candidates List</a></li>


                            </ul>
                        </li>
                        <li><a href="Assign_Job.aspx">निर्धारित कार्य / Assign Job </a>
                            <ul>
                                <li><a href="Assign_Job.aspx">निर्धारित कार्य / Assign Job </a>
                                    <ul>
                                        <li><a href="Assign_Job.aspx">जोड़े / Add</a></li>
                                        <li><a href="Assign_Job_List.aspx">सूची / List</a></li>
                                    </ul>
                                </li>
                                <li><a href="technical_panal.aspx">तकनीकी पैनल / Technical Panal </a>
                                    <ul>
                                        <li><a href="technical_panal.aspx">जोड़े / Add</a></li>
                                        <li><a href="technical_panal_List.aspx">सूची / List</a></li>
                                    </ul>
                                </li>
                                <li><a href="Add_AssessmentPanal.aspx">पैनल(आकलन) / Panal(Assessment)</a>
                                    <ul>
                                        <li><a href="Add_AssessmentPanal.aspx">जोड़े / Add</a></li>
                                        <li><a href="AssessmentPanal_List.aspx">सूची / List</a></li>
                                    </ul>
                                </li>
                                <li><a href=" Add_Instruction.aspx">अनुदेश जोड़े / Add Instructions </a></li>
                                <li><a href=" Unlock_Login.aspx">Unlock Candidate Login </a></li>
                                <li><a href=" Fill_Payment_Details.aspx">Update Payment Details </a></li>
                                <li><a href="Add_JobNotification.aspx">Jobs Notification</a>
                                    <ul>
                                        <li><a href="Add_JobNotification.aspx">जोड़े / Add</a></li>
                                        <li><a href="JobNotificationList.aspx">सूची / List</a></li>
                                    </ul>
                                </li>
                            </ul>
                        </li>

                        <li><a href="#">मास्टर्स / Masters</a>
                            <ul>
                                <li><a href="degree.aspx">डिग्री / Degree</a></li>
                                <li><a href="specialization.aspx">विशिष्टता / specialization</a></li>
                                <%-- <li><a href="grade.aspx">ग्रेड / Grade</a></li>--%>
                                <li><a href="pay_scale.aspx">वेतनमान / Pay Scale</a></li>
                                <%--    <li><a href="Remark.aspx">टिप्पणी / Remark</a></li>--%>
                                <li><a href="Email_template.aspx">टेंप्लेट ईमेल करे /Email Template</a></li>
                                <%--     <li><a href="test_centers.aspx">परीक्षा केंद्र / Test Center</a></li>--%>
                                <li><a href="domicile_state.aspx">राज्य / State</a></li>
                                <li><a href="CityMaster.aspx">City</a></li>
                                <li><a href="division.aspx">प्रभाग / Divisions</a></li>
                                <li><a href="States.aspx">निवासी राज्य / Domicile State</a></li>
                                <li><a href="std_Comments.aspx">टिप्पणी / Comments</a></li>
                                <li><a href="loginCategary.aspx">लॉगिन श्रेणी / Login Categary</a></li>
                                <li><a href="Specialized_Trade_Master.aspx">Specialized Trade</a></li>
                            </ul>
                        </li>
                        <li><a href="#">ऑडीट ट्रेल / Audit Trail</a>
                            <ul>
                                <li><a href="Registrations.aspx">पंजीकरण / Registrations</a></li>
                                <li><a href="CandidateList.aspx">उम्मेदवार सूची / Candidate List</a></li>
                                <li><a href="SendRemainder.aspx">Send Remainder</a></li>
                                <li><a href="Job_Audit_Trail.aspx">जॉब्स / Job</a></li>
                                <li><a href="Candidate_Audit_Trail.aspx">उम्मीदवार / Candidate</a></li>
                                <li><a href="job_statistics.aspx">जॉब स्टटिस्टिक्स / Job Statistics</a></li>
                                <li><a href="job_post_report.aspx">जॉब पोस्ट रिपोर्ट / Job Post Report</a></li>
                                <li><a href="UploadNotice.aspx">सूचना अपलोड करे / Upload Notice</a>
                                    <ul>
                                        <li><a href="UploadNotice.aspx">जोड़े / Add</a></li>
                                        <li><a href="UploadNoticeList.aspx">सूची / List</a></li>
                                    </ul>
                                </li>
                            </ul>
                        </li>
                    </div>
                    <div id="divlogout" runat="server">
                        <li><a href="#">कार्य / Action</a>
                            <ul>

                                <li><a href="change_password.aspx" class="logout" style="cursor: pointer">पासवर्ड परिवर्तन
                                / Change Password</a></li>
                                <li><a href="logout.aspx" class="logout" style="cursor: pointer">लॉग आउट / Logout</a></li>
                            </ul>
                        </li>
                    </div>
                </ul>
                <div class="clear">
                </div>
            </div>
        </div>

        <div style="text-align: center">
            <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
        </div>
        <%--    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>--%>
        <div id="divForm" runat="server">
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">
                        जॉब पोस्ट / Job Post
                    </div>
                    <div>
                        <center>
                            <asp:HiddenField ID="hf_chk" runat="server" />
                        </center>
                    </div>
                    <div class="hidden-fields">
                        <strong>
                            <asp:HiddenField ID="hf_Course" runat="server" Value="NA" />
                        </strong>
                    </div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <h2 data-id="basic-info" class="accordian-heading">मूल सूचना / Basic Information</h2>
                        <div id="basic-info" class="accordian-content">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td>
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td width="33.33%" valign="top">जॉब खुलने तिथि / Date of Job Opening<span class="star">*</span>
                                                    <asp:TextBox ID="txt_job_post_date" runat="server" onkeypress="return false;" class="width130" Width="45%"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_job_post_date"
                                                        ErrorMessage="Job post date">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_job_post_date"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                </td>
                                                <td width="33.33%" valign="top">जॉब बंद होने की अंतिम तिथि / Date of Job Closing<span class="star">*</span>
                                                    <asp:TextBox ID="txt_last_date_apply" runat="server" onkeypress="return false;" class="width130" Width="45%"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_last_date_apply"
                                                        ErrorMessage="Last date to apply">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_last_date_apply"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                </td>
                                                <td width="33.33%" valign="top">साक्षात्कार की तिथि / Date of Interview
                                                <asp:TextBox ID="txt_date_interview" runat="server" onkeypress="return false;" class="width130" Width="45%"></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_date_interview"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10" style="padding: 0;">&nbsp;
                                    </td>
                                </tr>
                                <%--New Code Start Here--%>
                                <tr>
                                    <td>
                                        <table width="80%" cellpadding="0" cellspacing="0">
                                            <tr>
                                                <td width="50%" valign="middle">जॉब पोस्ट का समय / Job Post Date Time<span class="star">*</span> (24 Hr)
                                                <asp:TextBox ID="txt_job_post_date_time" runat="server" Width="70px" MaxLength="5"></asp:TextBox>
                                                    (HH:MM)
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txt_job_post_date_time"
                                                    ErrorMessage="Job post date time">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_job_post_date_time"
                                                        ErrorMessage="Time format in HH:MM" ValidationExpression="^(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2})$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers, Custom" ValidChars=":" Enabled="true" TargetControlID="txt_job_post_date_time">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td width="50%" valign="middle">जॉब समाप्ति का समय / Time of Job Closing<span class="star">*</span> (24 Hr)
                                                <asp:TextBox ID="txt_last_date_apply_time" runat="server" Width="70px" MaxLength="5"></asp:TextBox>
                                                    (HH:MM)
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txt_last_date_apply_time"
                                                    ErrorMessage="Last date to apply time">*</asp:RequiredFieldValidator>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_last_date_apply_time"
                                                        ErrorMessage="Time format in HH:MM" ValidationExpression="^(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2})$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers, Custom" ValidChars=":" Enabled="true" TargetControlID="txt_last_date_apply_time">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <%--New Code End Here--%>
                                <tr>
                                    <td height="10" style="padding: 0;">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <table width="100%" cellpadding="0" cellspacing="0">
                                            <tr>

                                                <td valign="middle">विज्ञापन संदर्भ सं / Advertisement Reference No<span class="star">*</span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txt_advertisement_no" onkeypress="validateKeypressAlpha();" runat="server" MaxLength="245" class="width460"></asp:TextBox>
                                                    <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator32" runat="server" ControlToValidate="txt_advertisement_no"
                                                        ErrorMessage="Advertisement No" Text="*"></asp:RequiredFieldValidator>--%>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top">पद का नाम / Name of Post<span class="star">*</span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txt_job_title" onkeypress="validateKeypressAlpha();" runat="server" MaxLength="990" class="width460" onkeyup="ValidateInput(this);"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_job_title"
                                                        ErrorMessage="Job title">*</asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top">पद का नाम (हिन्दी) Name of Post (Hindi) <span class="star">*</span>
                                                </td>
                                                <td valign="top">
                                                    <FCKeditorV2:FCKeditor ID="txt_job_titleHindi" runat="server" BasePath="../../control/fckeditor/"
                                                        SkinPath="skins/office2007/" FontNames="Aadrisfo" Width="500" Height="150">
                                                    </FCKeditorV2:FCKeditor>
                                                    <asp:CustomValidator ID="CustomValidator3" runat="server"
                                                        ErrorMessage=" Name of Post (Hindi)" Display="Dynamic" ClientValidationFunction="ValidateFCKEditorNamePostHindi">*</asp:CustomValidator>

                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="top">अपेक्षित कार्य / Job Requirement<span class="star">*</span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txt_job_overview" onkeypress="validateKeypressAlpha();" runat="server" class="width460" cols="45" onKeyUp="TextBoxMaxLength1(this, '', 1990)"
                                                        Rows="5" TextMode="MultiLine" MaxLength="1990"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_job_overview"
                                                        ErrorMessage="Job overview">*</asp:RequiredFieldValidator>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="middle">पद की कुल संख्या / Total No. of Post<span class="star">*</span>
                                                </td>
                                                <td valign="top">
                                                    <asp:TextBox ID="txt_total_post" runat="server" class="width50" MaxLength="3"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txt_total_post"
                                                        ErrorMessage="Total post of job">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_total_post">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td valign="middle">केवल दिव्यांग उम्मीदवारों के लिए / Exclusively For Pwd Candidate
                                                </td>
                                                <td valign="top">
                                                    <asp:CheckBox ID="chkExclusivePwd" runat="server" AutoPostBack="true" OnCheckedChanged="chkExclusivePwd_OnCheckedChanged" />
                                                </td>
                                            </tr>
                                            <tr id="trExclusivelyPwdCategary" runat="server" visible="false">
                                                <td valign="middle">पीडब्ल्यूडी श्रेणी / Pwd Categary<span class="star">*</span>
                                                </td>
                                                <td valign="top">
                                                    <asp:CheckBoxList ID="chklistExclusivelyPwdCategary" runat="server">
                                                        <asp:ListItem Value="VH" Text="VH"></asp:ListItem>
                                                        <asp:ListItem Value="HH" Text="HH"></asp:ListItem>
                                                        <asp:ListItem Value="OH" Text="OH"></asp:ListItem>
                                                    </asp:CheckBoxList>
                                                    <asp:CustomValidator ID="CustomValidator1" ErrorMessage="Please select at least One Pwd Categary."
                                                        ClientValidationFunction="ValidateCheckBoxList" runat="server">*</asp:CustomValidator>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <h2 data-id="post-qualifiction" class="accordian-heading">पद की योग्यता-कार्य अनुभव, वर्ग, उम्र / Qualifying Requirements-Work Experience, Category, Age</h2>
                        <div id="post-qualifiction" class="accordian-content">
                            <table width="100%">
                                <tbody>

                                    <tr>
                                        <td>
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <contenttemplate>
                                                    <table id="tbl" width="100%" border="1" cellpadding="5" cellspacing="0" class="goodtable">
                                                        <thead>
                                                            <tr>
                                                                <td width="20%">
                                                                    <strong>कसौटी / Criteria</strong><br />
                                                                    &nbsp;
                                                                </td>
                                                                <td width="12%" align="center">
                                                                    <strong>केवल पद के लिए / Post Only For
                                                            <br />
                                                                        (ALL)</strong><br />
                                                                    <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:CheckUncheckall(this);" />
                                                                </td>
                                                                <td width="22%">
                                                                    <strong>पद की संख्या / No. of Post</strong><br />
                                                                    &nbsp;
                                                                </td>
                                                                <td width="22%">
                                                                    <strong>आयु मे छुट / Age Relaxation</strong><br />
                                                                    &nbsp;
                                                                </td>
                                                                <td width="24%">
                                                                    <strong>शुल्क / Fees</strong><br />
                                                                    &nbsp;
                                                                </td>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">General
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_general" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_general_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_general_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_general_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_general_relaxation" runat="server" class="width50" Text="0"
                                                                        MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_general_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_general_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_general_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_general_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">SC
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_sc" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_sc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="ftetxt_sc_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_sc_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_sc_relaxation" runat="server" class="width50" Text="5" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_sc_relaxation" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_sc_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_sc_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_sc_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_sc_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">OBC(NCL)
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_obc" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_obc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_obc_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_obc_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_obc_relaxation" runat="server" class="width50" Text="3" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_obc_relaxation" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_obc_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_obc_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_obc_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_obc_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">MDL
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_mdl" runat="server" Enabled="false" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_mdl_post" runat="server" Enabled="false" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_mdl_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_mdl_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_mdl_relaxation" runat="server" Enabled="false" class="width50" Text="5" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_mdl_relaxation" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_mdl_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_mdl_fees" runat="server" Enabled="false" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_mdl_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_mdl_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">ST
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_st" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_st_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_st_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_st_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_st_relaxation" runat="server" class="width50" Text="5" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_st_relaxation" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_st_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_st_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_st_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_st_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">Ex-serviceman
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_ex_sm" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_Exserviceman_post" MaxLength="3" runat="server" class="width50"
                                                                        Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_Exserviceman_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Exserviceman_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_Exserviceman_relaxation" runat="server" class="width50" Text="0"
                                                                        MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_Exserviceman_relaxation" runat="server"
                                                                        FilterMode="ValidChars" FilterType="Numbers" Enabled="true" TargetControlID="txt_Exserviceman_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_Exserviceman_fees" runat="server" class="width130" Text="0"
                                                                        MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_Exserviceman_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Exserviceman_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">Ex-MDL Apprentice
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_Ex_MDL_Apprentice" Enabled="false" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_Ex_MDL_Apprentice_Post" Enabled="false" runat="server" MaxLength="3" class="width50"
                                                                        Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Ex_MDL_Apprentice_Post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_Ex_MDL_Apprentice_Age_Relax" Enabled="false" runat="server" class="width50"
                                                                        Text="5" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Ex_MDL_Apprentice_Age_Relax">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_Ex_MDL_Apprentice_Fees" Enabled="false" runat="server" class="width130" Text="0"
                                                                        MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Ex_MDL_Apprentice_Fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">Ex-MDL Employee
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_Ex_MDL_Employee" Enabled="false" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_Ex_MDL_Employee_Post" Enabled="false" runat="server" MaxLength="3" class="width50"
                                                                        Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Ex_MDL_Employee_Post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_Ex_MDL_Employee_Age_Relax" Enabled="false" runat="server" class="width50" Text="5"
                                                                        MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Ex_MDL_Employee_Age_Relax">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_Ex_MDL_Employee_Fees" Enabled="false" runat="server" class="width130" Text="0"
                                                                        MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Ex_MDL_Employee_Fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>

                                                            <%------%>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">EWS Category
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_EWS_category" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_EWS_category_post" runat="server" MaxLength="3" class="width50"
                                                                        Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender26" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_EWS_category_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_EWS_category_Age_Relax" runat="server" class="width50" Text="5"
                                                                        MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender27" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_EWS_category_Age_Relax">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_EWS_category_Age_Fees" runat="server" class="width130" Text="0"
                                                                        MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender28" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_EWS_category_Age_Fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                            <%------%>

                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">VH
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_vh" runat="server" OnCheckedChanged="chk_vh_CheckedChanged" AutoPostBack="true"
                                                                        name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_vh" runat="server" class="width50" MaxLength="6" Text="0" OnTextChanged="txt_vh_OnTextChanged" AutoPostBack="true"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_vh" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_vh">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                    A
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_vh_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_vh_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">HH
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_hh" runat="server" OnCheckedChanged="chk_hh_CheckedChanged" AutoPostBack="true"
                                                                        name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_hh" runat="server" class="width50" MaxLength="6" Text="0" OnTextChanged="txt_hh_OnTextChanged" AutoPostBack="true"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_hh" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_hh">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                    B
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_hh_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_hh_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">OH
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_oh" runat="server" OnCheckedChanged="chk_oh_CheckedChanged" AutoPostBack="true"
                                                                        name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF" class="post">
                                                                    <asp:TextBox ID="txt_oh" runat="server" class="width50" MaxLength="6" Text="0" OnTextChanged="txt_oh_OnTextChanged" AutoPostBack="true"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_oh" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_oh">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                    C
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_oh_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_oh_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">&nbsp;
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td bgcolor="#FFFFFF" width="20%">Physical Disability
                                                                </td>
                                                                <td bgcolor="#FFFFFF" align="center">
                                                                    <asp:CheckBox ID="chk_pd" runat="server" name="chk_category" />
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_phy_dis_post" runat="server" ReadOnly="True" class="width50"
                                                                        Text="0"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_phy_dis_post" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_phy_dis_post">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                    A+B+C
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <asp:TextBox ID="txt_phy_dis_relaxation" runat="server" class="width50" Text="13"
                                                                        MaxLength="2"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_phy_dis_relaxation" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_phy_dis_relaxation">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                                <td bgcolor="#FFFFFF">
                                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                                        alt="" />
                                                                    <asp:TextBox ID="txt_phy_dis_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_phy_dis_fees" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_phy_dis_fees">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </contenttemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="20" bgcolor="#ffffff">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="top">प्रभाग की आवश्यकता / Requirement for Division<span class="star">*</span><br />
                                            <br />
                                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                                <contenttemplate>
                                                    <asp:GridView ID="gvDivision" Width="100%" runat="server" AutoGenerateColumns="False">
                                                        <columns>
                                                            <asp:TemplateField HeaderText="विभाजन / Division">
                                                                <headerstyle width="40%" />
                                                                <itemstyle width="40%" />
                                                                <itemtemplate>
                                                                    <asp:Label ID="lblDivision" runat="server" Text='<%#Eval("division_name") %>'></asp:Label>
                                                                    <asp:Label ID="lblDivisionId" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                                </itemtemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="पोस्ट की संख्या / No. of Post">
                                                                <headerstyle width="40%" />
                                                                <itemtemplate>
                                                                    <asp:TextBox ID="txtDivisionPosts" runat="server" Text="0" Width="160px" MaxLength="3">
                                                                    </asp:TextBox>
                                                                    <cc1:FilteredTextBoxExtender ID="fte_txtDivisionPosts" runat="server" FilterMode="ValidChars"
                                                                        FilterType="Numbers" Enabled="true" TargetControlID="txtDivisionPosts">
                                                                    </cc1:FilteredTextBoxExtender>
                                                                </itemtemplate>
                                                            </asp:TemplateField>
                                                        </columns>
                                                    </asp:GridView>
                                                </contenttemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <table width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>आयु दिनांक तक माना जाएगा / Age to be reckoned as on <span class="star">*</span>
                                                            <asp:TextBox ID="txt_age_limit_on" runat="server" class="width130"></asp:TextBox><span
                                                                class="smltxt">(DD/MM/YYYY)</span>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_age_limit_on"
                                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                                Display="Dynamic">*</asp:RegularExpressionValidator>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_age_limit_on"
                                                                ErrorMessage="Age limit as on date">*</asp:RequiredFieldValidator>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;कार्य अनुभव तक माना जाएगा / Experience to be reckoned as on: <span class="star">*</span>
                                                            <asp:TextBox ID="txtExperience_Reckoned" runat="server" class="width130"></asp:TextBox><span
                                                                class="smltxt">(DD/MM/YYYY)</span>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtExperience_Reckoned"
                                                                ErrorMessage="Please enter experience  to be reckoned as on">*</asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>

                                                    <tr>
                                                        <td valign="middle">कार्य अनुभव / Work Experience<span class="star">*</span> &nbsp;&nbsp;न्यूनतम / min<span class="star">*</span>
                                                            <asp:TextBox ID="txt_experience_min" runat="server" class="width50" MaxLength="2"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="txt_experience_min"
                                                                ErrorMessage="Minimum experience">*</asp:RequiredFieldValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterMode="ValidChars"
                                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_experience_min">
                                                            </cc1:FilteredTextBoxExtender>
                                                            &nbsp;&nbsp;&nbsp;अधिकतम /max
                                        <asp:TextBox ID="txt_exprience_max" runat="server" class="width50" MaxLength="2"></asp:TextBox>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterMode="ValidChars"
                                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_exprience_max">
                                                            </cc1:FilteredTextBoxExtender>
                                                            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_experience_min"
                                                                ControlToValidate="txt_exprience_max" ErrorMessage="Please enter minimum & maximum experience in year"
                                                                Operator="GreaterThanEqual" Type="Double">*</asp:CompareValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:CheckBox ID="chk_Is_MDL_Exp_required" runat="server" Text="Is MDL Experience Mandatory" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>न्यूनतम आयु सीमा / Lower Age limit <span class="star">*</span>
                                                            <asp:TextBox ID="txt_age_min" runat="server" class="width30 centerall" Text="18"
                                                                MaxLength="2"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txt_age_min"
                                                                ErrorMessage="Minimum age limit on date">*</asp:RequiredFieldValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars"
                                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_age_min">
                                                            </cc1:FilteredTextBoxExtender>
                                                            <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_age_on"
                                                                ControlToValidate="txt_age_min" ErrorMessage="Valid mininum & maximum age" Operator="LessThanEqual">*</asp:CompareValidator>
                                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; अधिकतम आयु सीमा (छुट से पुर्व) /Upper Age limit (before relaxation) <span class="star">*</span>
                                                            <asp:TextBox ID="txt_age_on" runat="server" class="width30 centerall" MaxLength="2"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="rfdAgelimit" runat="server" ControlToValidate="txt_age_on"
                                                                ErrorMessage="Maximum age limit on date">*</asp:RequiredFieldValidator>
                                                            <cc1:FilteredTextBoxExtender ID="rfdAge" runat="server" FilterMode="ValidChars" FilterType="Numbers"
                                                                Enabled="true" TargetControlID="txt_age_on">
                                                            </cc1:FilteredTextBoxExtender>
                                                            <br />
                                                            अधिकतम आयु सीमा (छुट के पश्चात) / Upper Age limit after Age relaxation <span class="star">*</span>
                                                            <asp:TextBox ID="txtUpperAgelimit" runat="server" class="width30 centerall" MaxLength="2"></asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtUpperAgelimit"
                                                                ErrorMessage="Minimum age limit on date">*</asp:RequiredFieldValidator>
                                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars"
                                                                FilterType="Numbers" Enabled="true" TargetControlID="txtUpperAgelimit">
                                                            </cc1:FilteredTextBoxExtender>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>ड्राइविंग लाइसेंस  संख्या अनिवार्य है तो चयन करे / Select if Driving License is Mandatory&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_Gate_reg" runat="server" onclick="DrivingTypeHide()" />
                                                        </td>
                                                    </tr>
                                                    <tr align="left" id="tr_DrivingType" runat="server" style="display: none">
                                                        <td valign="top">ड्राइविंग लाइसेंस प्रकार चुनें / Select Driving Licence Type. 
                                                        </td>
                                                        <td>
                                                            <asp:RadioButtonList ID="rbtnDrivingType" runat="server" RepeatDirection="Horizontal">
                                                                <asp:ListItem Value="HMV">HMV</asp:ListItem>
                                                                <asp:ListItem Value="LMV">LMV</asp:ListItem>
                                                                <asp:ListItem Value="Both">Both</asp:ListItem>
                                                            </asp:RadioButtonList>
                                                            <asp:RequiredFieldValidator ID="rfv_rbtnDrivingType" runat="server" ControlToValidate="rbtnDrivingType" Enabled="false"
                                                                Display="Dynamic" ErrorMessage="Select Driving Licence Type">*</asp:RequiredFieldValidator>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <table width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td width="145" align="left" valign="top">अन्य जानकारी / Other Information
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txt_post_other_info" onkeypress="validateKeypressAlpha();" runat="server" TextMode="MultiLine" class="width460"
                                                                onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <h2 data-id="education-qualifiction" class="accordian-heading">शैक्षिक योग्यता / Educational Qualification</h2>
                        <div id="education-qualifiction" class="accordian-content">

                            <label>
                                Note : Enter Minimum percenrage for Mandatory Qualification.<br />
                                <br />
                            </label>
                            <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="30%"><strong>Mandatory Qualification </strong></td>
                                    <td colspan="2"><strong>Minimum Percentage
                                        <br />
                                        <br />
                                    </strong></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chk_isSSC" runat="server" Text="प्राथमिक शिक्षा / SSC" /></td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txt_SSC_minper" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_SSC_minper">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chk_isHSC" runat="server" Text="उच्च माध्यमिक / HSC" /></td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txt_HSC_minper" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_HSC_minper">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chk_isGraduation" runat="server" Text="डिग्री / Degree" Visible="true" />
                                        <asp:CheckBox ID="chk_isPost_Graduation" runat="server" Text="स्नातकोत्तर / Post Graduation" Visible="false" />
                                    </td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txt_Graduation_minper" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_Graduation_minper">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chk_isDiploma" runat="server" Text="डिप्लोमा / Diploma" Visible="true" /></td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txt_Diploma_minper" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender23" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_Diploma_minper">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chk_Apprentice" runat="server" Text="अपरेंटिस / Apprentice" Visible="true" /></td>
                                    <td>

                                        <asp:TextBox ID="txt_Apprentice_minper" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender24" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_Apprentice_minper">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td>
                                        <label style="font-weight: bold">Specialized Trade   </label>
                                        <asp:CheckBoxList ID="chklist_ApprenticeSpecialisedTrade" runat="server"></asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:CheckBox ID="chk_ITI" runat="server" Text="आई टी आई / ITI" Visible="true" /></td>
                                    <td colspan="2">
                                        <asp:TextBox ID="txt_ITI_minper" runat="server" MaxLength="2"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender25" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_ITI_minper">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr id="trDegree" runat="server" visible="true">
                                    <td valign="top">
                                        <asp:GridView ID="gv_job" Width="100%" runat="server" class="goodtable" AutoGenerateColumns="False"
                                            OnRowDataBound="gv_job_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="पाठ्यक्रम / Course">
                                                    <HeaderStyle Width="25.667%" />
                                                    <ItemStyle Width="25.667%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk_degree" runat="server" Text='<%# Eval("Degree_name") %>' AutoPostBack="True"
                                                            OnCheckedChanged="chk_degree_CheckedChanged" />
                                                        <asp:Label ID="lbl_degree_id" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="विशिष्ठता / Specialization">
                                                    <HeaderStyle Width="14.667%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBoxList ID="chklist_spec" runat="server" Visible="false">
                                                        </asp:CheckBoxList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Course Duration" Visible="false">
                                                    <HeaderStyle Width="14.667%" />
                                                    <ItemStyle Width="14.667%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBoxList ID="chk_DegreeDuration" Visible="false" runat="server" RepeatDirection="Horizontal">
                                                            <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                                            <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                                            <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                                            <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                                            <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                                        </asp:CheckBoxList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Minimum Marks in Percentage" Visible="false">
                                                    <HeaderStyle Width="16.667%" />
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txt_percentage_min" runat="server" Visible="false" Width="160px">
                                                        </asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender1" runat="server" TargetControlID="txt_percentage_min"
                                                            WatermarkText="Min. Percentage Required">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mode" Visible="false">
                                                    <HeaderStyle Width="13.667%" />
                                                    <ItemTemplate>
                                                        <%--<asp:DropDownList ID="ddlMode" Visible="false" runat="server" Width="100px"></asp:DropDownList>--%>
                                                        <asp:CheckBoxList ID="chklistMode" runat="server" Visible="false">
                                                        </asp:CheckBoxList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Experience to be reckoned from" Visible="false">
                                                    <HeaderStyle Width="14.667%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkExp" Visible="false" runat="server" />
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Center" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Additional Document" Visible="false">
                                                    <HeaderStyle Width="10%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkAdditionalDoc" runat="server" Text='<%# Eval("Degree_name") %>'
                                                            Visible="false" />
                                                        <asp:Label ID="lblAdditionalDoc" runat="server" Text="Document" Visible="false"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <strong>अन्य जानकारी / Other Information</strong><br />
                                        <br />
                                        <asp:TextBox ID="txt_edu_other_info" onkeypress="validateKeypressAlpha();" runat="server" TextMode="MultiLine" class="width460"
                                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <%-- New Code --%>
                        <h2 data-id="test-center" class="accordian-heading">परीक्षा केंद्र / Test Centers</h2>
                        <div id="test-center" class="accordian-content">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td valign="top">
                                        <strong>परीक्षा केंद्र / Test Center</strong>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="left" valign="top">
                                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                            <contenttemplate>
                                                <asp:GridView ID="gv_test_center" CssClass="goodtable" Width="40%" runat="server" AutoGenerateColumns="False"
                                                    CellPadding="5">
                                                    <columns>
                                                        <asp:TemplateField HeaderText="Test Center City">
                                                            <headerstyle width="40%" horizontalalign="Left" />
                                                            <itemstyle width="40%" />
                                                            <headertemplate>
                                                                <%--<asp:CheckBox ID="chkAllTest" runat="server" onclick="javascript:CheckUncheckallTest(this);" />
                                                                (ALL)--%>  Test Center City
                                                            </headertemplate>
                                                            <itemtemplate>
                                                                <asp:CheckBox ID="chk_test_center" runat="server" Text='<%# Eval("city_name") %>' />
                                                                <asp:Label ID="lbl_test_center_id" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                            </itemtemplate>
                                                        </asp:TemplateField>
                                                    </columns>
                                                </asp:GridView>
                                            </contenttemplate>
                                        </asp:UpdatePanel>
                                        <%--<asp:CustomValidator ID="CustomValidator3" ErrorMessage="Please select at least One Test Center."
                                            ClientValidationFunction="ValidateTestCenterCheckBox" runat="server">*</asp:CustomValidator>--%>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <%-- New Code End --%>
                        <h2 data-id="job-desc" class="accordian-heading">कार्य विवरण / Job Description</h2>
                        <div id="job-desc" class="accordian-content">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="150" align="right" valign="middle">ग्रेड / Grade<span class="star">*</span>
                                    </td>
                                    <td width="150" align="left" valign="top">
                                        <%--    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                            <ContentTemplate>--%>
                                        <asp:DropDownList ID="ddl_grade" runat="server" class="width130" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddl_grade_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator_grade" runat="server" ControlToValidate="ddl_grade"
                                            ErrorMessage="Select grade" InitialValue="0">*</asp:RequiredFieldValidator>
                                        <%-- </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="ddl_grade" EventName="SelectedIndexChanged" />
                                            </Triggers>
                                        </asp:UpdatePanel>--%>
                                    </td>
                                    <td width="150" align="right" valign="middle">वेतन मान / Pay Scale
                                    </td>
                                    <td width="150" align="left" valign="top">
                                        <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                            <contenttemplate>
                                                <asp:DropDownList ID="ddl_pay_scale" class="width130" runat="server">
                                                </asp:DropDownList>
                                            </contenttemplate>
                                            <triggers>
                                                <asp:PostBackTrigger ControlID="ddl_pay_scale" />
                                            </triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td width="150" align="right" valign="middle">&nbsp;
                                    </td>
                                    <td width="150" align="left" valign="top">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">कार्य विवरण / Job Description
                                    <br />
                                        <p style="color: #cc1919">
                                            (Enter information such as probation period/Description of duties/Pay and allowances/Leave)
                                        </p>
                                        <span class="star">*</span>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:TextBox ID="txt_job_description" onkeypress="validateKeypressAlpha();" runat="server" TextMode="MultiLine" class="width460"
                                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="990"
                                            Width="95%"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txt_job_description"
                                            ErrorMessage="Enter job description">*</asp:RequiredFieldValidator>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="middle" class="style2">कार्य अनुबंध / Contract Job
                                    <label for="checkbox">
                                    </label>
                                    </td>
                                    <td colspan="4" align="left" valign="middle" class="style2">
                                        <asp:CheckBox ID="chkduration" runat="server" AutoPostBack="True" OnCheckedChanged="chkduration_CheckedChanged" />
                                        &nbsp;&nbsp;
                                            <asp:Label ID="lbl_duration" runat="server" Text="Duration" Visible="false"></asp:Label>
                                        <asp:TextBox ID="txt_duration" runat="server" class="width130" MaxLength="50" Visible="False"></asp:TextBox>
                                    </td>
                                    <td align="left" valign="top" class="style2">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">अपेक्षित कार्य / Job Requirement<span class="star">*</span>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:TextBox ID="txt_job_requirement" onkeypress="validateKeypressAlpha();" runat="server" TextMode="MultiLine" class="width460"
                                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"
                                            Width="95%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="txt_job_requirement"
                                            ErrorMessage="Job requirement">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">कार्य निर्देश / Job Instructions<span class="star">*</span>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <FCKeditorV2:FCKeditor ID="txtJobInstructions" runat="server" BasePath="../../control/fckeditor/"
                                            Height="300px" SkinPath="skins/office2007/" Width="96.5%">
                                        </FCKeditorV2:FCKeditor>
                                        <asp:CustomValidator ID="CustomValidator4" ErrorMessage="Job Instructions."
                                            ClientValidationFunction="ValidateInstructions" runat="server">*</asp:CustomValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <p style="color: #cc1919">
                                            कैसे आवेदन करे/सामान्य सूचना / How to apply/General information
                                        </p>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:TextBox ID="txt_job_other_info" onkeypress="validateKeypressAlpha();" runat="server" TextMode="MultiLine" class="width460"
                                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"
                                            Width="95%"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <span>दस्तावेज़ / Documents</span>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" Width="95%"
                                            CellPadding="5">
                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="selectchk" runat="server" />
                                                        <asp:Label ID="lbl_document_Id" Text='<%# Eval("Id") %>' Visible="false" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="दस्तावेज़ का नाम / Document Name">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_document_name" Text='<%# Eval("document_name") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" />
                                                    <ItemStyle HorizontalAlign="Left" Width="95%" />
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:CustomValidator ID="CustomValidator2" ErrorMessage="Please select at least One Document."
                                            ClientValidationFunction="ValidateDocumentCheckBox" runat="server">*</asp:CustomValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <asp:Label ID="lblGvBindDynamic" runat="server" Visible="false">Dynamic Field</asp:Label>
                                        &nbsp; &nbsp;
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <div class="tablewrap">
                                            <asp:GridView ID="GvBindDynamic" runat="server" AutoGenerateColumns="false" Visible="false"
                                                Width="95%" class="classic-table">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="English">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDynamic_id" runat="server" Text='<%#Eval("Dynamic_id") %>' Visible="false"></asp:Label>
                                                            <asp:TextBox ID="txtDynamic_English" onkeypress="validateKeypressAlpha();" Text='<%#Eval("Dynamic_English") %>' runat="server"
                                                                Enabled="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Hindi">
                                                        <ItemTemplate>
                                                            <div class="pdfspoorty">
                                                                <%--   <asp:Label ID="lblDynamic_Hindi" runat="server" Text='<%#Eval("Dynamic_Hindi") %>'></asp:Label>--%>
                                                                <asp:TextBox ID="txtDynamic_Hindi" Text='<%#Eval("Dynamic_Hindi") %>' runat="server"
                                                                    Enabled="false"></asp:TextBox>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remove" Visible="true">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Dynamic_id") %>'
                                                                ImageUrl="../images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                                OnClick="imgbtndeleteDynamicField_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <asp:Label ID="lblgvDynamicField" runat="server" Visible="false"> Dynamic Field</asp:Label>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <div class="tablewrap">
                                            <asp:GridView ID="gvDynamicField" runat="server" AutoGenerateColumns="false" class="classic-table">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="English">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtTitleEnglish" onkeypress="validateKeypressAlpha();" runat="server" Width="100%"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Hindi">
                                                        <ItemTemplate>
                                                            <%-- <asp:TextBox ID="txtTitleHindi" runat="server"></asp:TextBox>--%>
                                                            <FCKeditorV2:FCKeditor ID="txtTitleHindi" runat="server" BasePath="../../control/fckeditor/"
                                                                SkinPath="skins/office2007/" Height="130px" FontNames="Aadrisfo">
                                                            </FCKeditorV2:FCKeditor>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <asp:Label ID="lblNumbsersField" runat="server">आप अधिकतम पाँच फिल्ड बना सकते है / You Can Create Maximum Five Field</asp:Label>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:TextBox ID="txtNumbsersField" runat="server" MaxLength="2" />
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txtNumbsersField">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top"></td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:Button ID="btnGenerateRowField" runat="server" OnClick="GenerateRowsField" Text="Generate Rows Fields"
                                            ValidationGroup="aa" />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <asp:Label ID="lblGvBindDocuments" runat="server" Visible="false">Internal Documents</asp:Label>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <div class="tablewrap">
                                            <%-- <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                        <ContentTemplate>--%>
                                            <asp:GridView ID="GvBindDocuments" runat="server" AutoGenerateColumns="false" Visible="false"
                                                class="classic-table">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Internal Document Title">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblInternal_Documents_id" runat="server" Text='<%#Eval("Internal_Documents_id") %>'
                                                                Visible="false"></asp:Label>
                                                            <asp:TextBox ID="txtDocumentTitle" Text='<%#Eval("Internal_Documents_Name") %>' runat="server"
                                                                Enabled="false"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Internal Documemt File">
                                                        <ItemTemplate>
                                                            <div class="pdfspoorty">
                                                                <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Internal_Documents_PDF") %>'
                                                                    Enabled="false"></asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remove">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Internal_Documents_id") %>'
                                                                ImageUrl="../images/delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove this Document?')"
                                                                OnClick="imgbtndelete_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <asp:Label ID="lblgvInternalDocument" runat="server" Visible="false">Internal Documents</asp:Label>
                                    </td>
                                    <td>
                                        <div class="tablewrap">
                                            <asp:GridView ID="gvInternalDocument" runat="server" AutoGenerateColumns="false"
                                                class="classic-table">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Internal Document Title">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Internal Documemt File">
                                                        <ItemTemplate>
                                                            <asp:FileUpload ID="fuTitleFile" runat="server" />

                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Invalid File!"
                                                                ValidationGroup="aa" ValidationExpression="^[^.]+([.]doc|[.]DOC|[.]docx|[.]DOCX|[.]|[.]PDF|[.]pdf)$" ControlToValidate="fuTitleFile"></asp:RegularExpressionValidator>

                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">
                                        <asp:Label ID="lblNumbsers" runat="server">आवश्यकता के अनुसार दस्तावेज़ की संख्या एंटर  करे / Enter Numbers of documents you want </asp:Label>
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:TextBox ID="txtNumbsers" runat="server" MaxLength="2" />
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txtNumbsers">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top"></td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows"
                                            ValidationGroup="aa" />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" valign="top">विज्ञापन अपलोड करे / Upload Advertisement
                                    </td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:FileUpload ID="FileUpload1" onChange="return validatefile(this);" runat="server" />
                                        <asp:RequiredFieldValidator ID="rfv_FileUpload1" runat="server" ControlToValidate="FileUpload1"
                                            Display="Dynamic" SetFocusOnError="true" ErrorMessage="Please Upload Advertisement file"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Files with multiple dots are not allowed!"
                                            ValidationGroup="aa" ValidationExpression="^[^.]+([.]PDF|[.]pdf)$" ControlToValidate="FileUpload1"></asp:RegularExpressionValidator>
                                        <asp:LinkButton ID="lbtn_remove" runat="server" Visible="false" OnClick="lbtn_remove_Click">Remove</asp:LinkButton>
                                        <asp:Label ID="lbl_uploadname" runat="server" Text="" Visible="false"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center" valign="top">
                                        <span style="color: #cc1919">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        Files of max 2 MB with extension / PDF allowed</span>
                                    </td>
                                    <td colspan="2" align="center" valign="top"></td>
                                </tr>
                            </table>
                        </div>
                        <div align="center" class="submit-button-wrap">
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                            <asp:Button ID="btn_Submit" runat="server" Text="प्रिव्यू जॉब पोस्ट / Preview Job Post" class="button"
                                OnClick="btn_Submit_Click" />
                            <asp:Button ID="btnPreview" runat="server" Text="प्रिव्यू जॉब पोस्ट / Preview Job Post" class="button"
                                Visible="false" OnClick="btn_Preview_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <%-- </ContentTemplate>
            </asp:UpdatePanel>--%>
        <!--#include file="../inc/footer.asp" -->
    </form>
    <script type="text/javascript">
        $(document).ready(function () {
            $('.accordian-wrapper > h2.accordian-heading').each(function () {
                $(this).click(function () {
                    if ($(this).next('.accordian-content').hasClass('active')) {
                        $(this).removeClass('active');
                        $(this).next('.accordian-content').slideUp("slow").removeClass('active');
                    }
                    else {
                        $('.accordian-wrapper > h2.accordian-heading').removeClass('active');
                        $('.accordian-wrapper > .accordian-content').slideUp("slow").removeClass('active');
                        $(this).next('.accordian-content').slideDown("slow").addClass('active');
                        $(this).addClass('active');
                    }
                });
            });
            if ($('input#hf_Course').val() != 'NA') {
                if ($('input#hf_Course').val() == '1') { $('.accordian-wrapper > h2.accordian-heading:eq(2)').click(); }
                else if ($('input#hf_Course').val() == '2') { $('.accordian-wrapper > h2.accordian-heading:eq(4)').click(); }
                else if ($('input#hf_Course').val() == '3') { $('.accordian-wrapper > h2.accordian-heading:eq(4)').click(); }
                else if ($('input#hf_Course').val() == '5') { $('.accordian-wrapper > h2.accordian-heading:eq(1)').click(); }
            }
            else {
                $('.accordian-wrapper > h2.accordian-heading:eq(0)').click();
            }
        });
    </script>



    <script type="text/javascript">
        function validatefile() {
            var sFile = document.getElementById("<%=FileUpload1.ClientID%>").value;

            if (sFile.indexOf('.', sFile.indexOf('.') + 1) != -1) {
                alert("Multiple dot not allowed in Filename");
                document.getElementById("<%=FileUpload1.ClientID%>").value = "";
                return false;
            }

            var aFile = sFile.split(".");
            if (aFile.length > 1) {
                sName = aFile[0];
                sExt = aFile[aFile.length - 1].toLowerCase();
                var filext = sExt.substring(sExt.lastIndexOf(".") + 1);
                if (filext == "pdf" || filext == "PDF") {
                    var file_size = $('#<%=FileUpload1.ClientID%>')[0].files[0].size;
                    if (file_size > 2000000) {
                        alert("Maximum file size limit is 2 MB.");
                        document.getElementById("<%=FileUpload1.ClientID%>").value = "";
                        return false;
                    }
                }
                else {
                    alert("Only .pdf' formats are allowed.");
                    document.getElementById("<%=FileUpload1.ClientID%>").value = "";
                    return false;
                }
            }
        }
        function ValidateFCKEditorNamePostHindi(source, args) {
            var fckEditorClientID = document.getElementById('<%=txt_job_titleHindi.ClientID%>');
            args.IsValid = FCKeditorAPI.GetInstance(fckEditorClientID.id).GetXHTML(true) != "";
        }
        function ValidateInstructions(source, args) {
            var fckEditorClientID = document.getElementById('<%=txtJobInstructions.ClientID%>');
            args.IsValid = FCKeditorAPI.GetInstance(fckEditorClientID.id).GetXHTML(true) != "";
        }
    </script>
</body>
</html>
