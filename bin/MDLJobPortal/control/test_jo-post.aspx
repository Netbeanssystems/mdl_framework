<%@ Page Language="C#" AutoEventWireup="true" CodeFile="test_jo-post.aspx.cs" Inherits="MDLJobPortal2016_control_test_jo_post" %>


<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Job Post :: Job Portal :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script src="../js/jqueryslidemenu.js" type="text/javascript"></script>
    <script src="../js/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../js/jquery.min.js"></script>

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
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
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

        $(document).ready(function () {
            $("#btn_Submit").click(function (e) {
                var i = 0;
                var total = $('#txt_total_post').val();
                $(".post input[type=text]").each(function () {
                    if ($(this).val() != '')
                        i = i + parseInt($(this).val());
                });
                if (i != total) {
                    alert("Invalid post distribution");
                    e.preventDefault();
                }

            });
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

        });
    </script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <script type="text/javascript">

        //<![CDATA[

        Sys.WebForms.PageRequestManager._initialize('ScriptManager1', document.getElementById('form1'));

        Sys.WebForms.PageRequestManager.getInstance()._updateControls([], [], [], 90);

        //]]>

</script>

    <style type="text/css">
        .style1 {
            width: 150px;
        }

        .style2 {
            height: 57px;
        }
    </style>

</head>
<body>

    <form id="form1" runat="server">
         
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server" EnableHistory="true" EnablePartialRendering="true" EnablePageMethods="true">
    </cc1:ToolkitScriptManager>
    <%if (hf_chk.Value.ToString() != "JobStatistics")
        {
    %><!--#include file="../inc/header-control.asp" -->
    <!--#include file="../inc/menu-control.asp" -->
    <%
        }%>
    
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                Job Post</div>
            <div>
                <center>
                    <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
                    <br />
                    <asp:HiddenField ID="hf_chk" runat="server" />
                </center>
            </div>
            <div class="hidden-fields">
            	<strong><asp:HiddenField ID="hf_Course" runat="server" Value="NA" /></strong>
            </div>
            <div class="content-grid accordian-wrapper">
                <h2 data-id="basic-info" class="accordian-heading">Basic Information</h2>
                <div id="basic-info" class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                        	<td>
                            	<table width="100%" cellpadding="0" cellspacing="0">
                                	<tr>
                                    	<td width="33.33%" valign="top">
                                            Date of Job Opening<span class="star">*</span>
                                            <asp:TextBox ID="txt_job_post_date" runat="server" class="width130" Width="45%"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_job_post_date"
                                                ErrorMessage="Job post date">*</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_job_post_date"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic">*</asp:RegularExpressionValidator>
                                            <cc1:CalendarExtender ID="txt_job_post_date_ID" runat="server" TargetControlID="txt_job_post_date"
                                                Format="dd/MM/yyyy">
                                            </cc1:CalendarExtender>
                                        </td>
                                        <td width="33.33%" valign="top">
                                            Date of Job Closing<span class="star">*</span>
                                            <asp:TextBox ID="txt_last_date_apply" runat="server" class="width130" Width="45%"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_last_date_apply"
                                                ErrorMessage="Last date to apply">*</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_last_date_apply"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic">*</asp:RegularExpressionValidator>
                                            <cc1:CalendarExtender ID="txt_last_date_apply_id" runat="server" TargetControlID="txt_last_date_apply"
                                                Format="dd/MM/yyyy">
                                            </cc1:CalendarExtender>
                                        </td>
                                        <td width="33.33%" valign="top">
                                            Date of Interview
                                            <asp:TextBox ID="txt_date_interview" runat="server" class="width130" Width="45%"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="txt_date_interview"
                                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                Display="Dynamic">*</asp:RegularExpressionValidator>
                                            <cc1:CalendarExtender ID="txt_date_interview_id" runat="server" TargetControlID="txt_date_interview"
                                                Format="dd/MM/yyyy">
                                            </cc1:CalendarExtender>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                        	<td height="10" style="padding:0;">&nbsp;</td>
                        </tr>
                        <%--New Code Start Here--%>
                        <tr>
                        	<td>
                            	<table width="80%" cellpadding="0" cellspacing="0">
                                	<tr>
                                        <td width="50%" valign="middle">
                                            Job Post Date Time<span class="star">*</span> (24 Hr)
                                            <asp:TextBox ID="txt_job_post_date_time" runat="server" Width="70px"></asp:TextBox> (HH:MM)
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txt_job_post_date_time"
                                                ErrorMessage="Job post date time">*</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_job_post_date_time"
                                                ErrorMessage="Time format in HH:MM" ValidationExpression="^(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2})$"
                                                Display="Dynamic">*</asp:RegularExpressionValidator>
                                        </td>
                                        <td width="50%" valign="middle">
                                            Time of Job Closing<span class="star">*</span> (24 Hr)
                                            <asp:TextBox ID="txt_last_date_apply_time" runat="server" Width="70px"></asp:TextBox> (HH:MM)
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txt_last_date_apply_time"
                                                ErrorMessage="Last date to apply time">*</asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_last_date_apply_time"
                                                ErrorMessage="Time format in HH:MM" ValidationExpression="^(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2})$"
                                                Display="Dynamic">*</asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <%--New Code End Here--%>
                        <tr>
                        	<td height="10" style="padding:0;">&nbsp;</td>
                        </tr>
                        <tr>
                        	<td>
                            	<table width="100%" cellpadding="0" cellspacing="0">
                                	<tr>
                                        <td valign="middle">
                                            Advertisement Reference No<span class="star">*</span>
                                        </td>
                                        <td valign="top">
                                            <asp:TextBox ID="txt_advertisement_no" runat="server" MaxLength="245" class="width460"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_advertisement_no"
                                                ErrorMessage="Advertisement No" Text="*"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" height="10" style="padding:0;">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            Name of Post<span class="star">*</span>
                                        </td>
                                        <td valign="top">
                                            <asp:TextBox ID="txt_job_title" runat="server" MaxLength="990" class="width460"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_job_title"
                                                ErrorMessage="Job title">*</asp:RequiredFieldValidator>
                                        </td>
									</tr>
                                    <tr>
                                        <td colspan="2" height="10" style="padding:0;">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td valign="top">
                                            Job Requirement<span class="star">*</span>
                                        </td>
                                        <td valign="top">                                        
                                            <asp:TextBox ID="txt_job_overview" runat="server" class="width460" cols="45" onKeyUp="TextBoxMaxLength1(this, '', 1990)"
                                                Rows="5" TextMode="MultiLine" MaxLength="1990"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_job_overview"
                                                ErrorMessage="Job overview">*</asp:RequiredFieldValidator>
                                        </td>
									</tr>
                                    <tr>
                                        <td colspan="2" height="10" style="padding:0;">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td valign="middle">
                                        	Total No. of Post<span class="star">*</span>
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
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
                
                <h2 data-id="post-qualifiction" class="accordian-heading">Post Qualification</h2>
                <div id="post-qualifiction" class="accordian-content">
                    <table width="100%">
                        <tbody>
                            <tr>
                                <td valign="middle">
                                  Work Experience<span class="star">*</span>
                                    &nbsp;&nbsp;min<span class="star">*</span>
                                    <asp:TextBox ID="txt_experience_min" runat="server" class="width50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="txt_experience_min"
                                        ErrorMessage="Minimum experience">*</asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterMode="ValidChars"
                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_experience_min">
                                    </cc1:FilteredTextBoxExtender>
                                    &nbsp;&nbsp;&nbsp;max
                                    <asp:TextBox ID="txt_exprience_max" runat="server" class="width50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterMode="ValidChars"
                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_exprience_max">
                                    </cc1:FilteredTextBoxExtender>
                                    <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txt_experience_min"
                                        ControlToValidate="txt_exprience_max" ErrorMessage="Please enter minimum & maximum experience in year"
                                        Operator="GreaterThanEqual" Type="Double">*</asp:CompareValidator>
                                </td>                  
                            </tr>                
                            <tr>
                                <td>
                                    <table id="tbl" width="100%" border="1" cellpadding="5" cellspacing="0" style="border-collapse:collapse;">
                                        <thead>
                                            <tr>
                                                <td width="20%"><strong>Criteria</strong><br/ >&nbsp;</td>
                                                <td width="12%" align="center"><strong>Post Only For <br />(ALL)</strong><br />
                                                    <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:CheckUncheckall(this);"/></td>
                                                <td width="22%"><strong>No. of Post</strong><br/ >&nbsp;</td>
                                                <td width="22%"><strong>Age Relaxation</strong><br/ >&nbsp;</td>
                                                <td width="24%"><strong>Fees</strong><br/ >&nbsp;</td>	
                                            </tr>                                    
                                        </thead>
                                        <tbody>
                                            <tr>
                                        <td bgcolor="#FFFFFF" width="20%">
                                            General
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_general" runat="server" name="chk_category"/>
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_general_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_general_post" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_general_post">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_general_relaxation" runat="server" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterMode="ValidChars"
                                                FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_general_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                alt="" />
                                            <asp:TextBox ID="txt_general_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_general_fees" runat="server" FilterMode="ValidChars"
                                                FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_general_fees">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    SC
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_sc" runat="server" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_sc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="ftetxt_sc_post" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_sc_post">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <asp:TextBox ID="txt_sc_relaxation" runat="server" class="width50" Text="5"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_sc_relaxation" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_sc_relaxation">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                        alt="" />
                                                    <asp:TextBox ID="txt_sc_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_sc_fees" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_sc_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    OBC(NCL)
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_obc" runat="server" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_obc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_obc_post" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_obc_post">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <asp:TextBox ID="txt_obc_relaxation" runat="server" class="width50" Text="3"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_obc_relaxation" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_obc_relaxation">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                        alt="" />
                                                    <asp:TextBox ID="txt_obc_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_obc_fees" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_obc_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    MDL
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_mdl" runat="server" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_mdl_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_mdl_post" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_mdl_post">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <asp:TextBox ID="txt_mdl_relaxation" runat="server" class="width50" Text="5"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_mdl_relaxation" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_mdl_relaxation">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                        alt="" />
                                                    <asp:TextBox ID="txt_mdl_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_mdl_fees" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_mdl_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    ST
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_st" runat="server" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_st_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_st_post" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_st_post">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <asp:TextBox ID="txt_st_relaxation" runat="server" class="width50" Text="5"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_st_relaxation" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_st_relaxation">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                        alt="" />
                                                    <asp:TextBox ID="txt_st_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_st_fees" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_st_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    Ex-serviceman
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_ex_sm" runat="server" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_Exserviceman_post" MaxLength="3" runat="server" class="width50"
                                                        Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_Exserviceman_post" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_Exserviceman_post">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <asp:TextBox ID="txt_Exserviceman_relaxation" runat="server" class="width50" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_Exserviceman_relaxation" runat="server"
                                                        FilterMode="ValidChars" FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,."
                                                        Enabled="true" TargetControlID="txt_Exserviceman_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                        alt="" />
                                                    <asp:TextBox ID="txt_Exserviceman_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_Exserviceman_fees" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_Exserviceman_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    VH
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_vh" runat="server" 
                                                        oncheckedchanged="chk_vh_CheckedChanged" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_vh" runat="server" class="width50" MaxLength="6" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_vh" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_vh">
                                                    </cc1:FilteredTextBoxExtender>
                                                    A
                                                </td>
                                                <td bgcolor="#FFFFFF">&nbsp;
                                                    
                                                </td>
                                                <td bgcolor="#FFFFFF">&nbsp;
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    HH
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_hh" runat="server" 
                                                        oncheckedchanged="chk_hh_CheckedChanged" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_hh" runat="server" class="width50" MaxLength="6" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_hh" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_hh">
                                                    </cc1:FilteredTextBoxExtender>
                                                    B
                                                </td>
                                                <td bgcolor="#FFFFFF">&nbsp;
                                                    
                                                </td>
                                                <td bgcolor="#FFFFFF">&nbsp;
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    OH
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_oh" runat="server" 
                                                        oncheckedchanged="chk_oh_CheckedChanged" name="chk_category"/>
                                                </td>
                                                <td bgcolor="#FFFFFF" class="post">
                                                    <asp:TextBox ID="txt_oh" runat="server" class="width50" MaxLength="6" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_oh" runat="server" FilterMode="ValidChars"
                                                        FilterType="Numbers" Enabled="true" TargetControlID="txt_oh">
                                                    </cc1:FilteredTextBoxExtender>
                                                    C
                                                </td>
                                                <td bgcolor="#FFFFFF">&nbsp;
                                                    
                                                </td>
                                                <td bgcolor="#FFFFFF">&nbsp;
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td bgcolor="#FFFFFF" width="20%">
                                                    Physical Disability
                                                </td>
                                                <td bgcolor="#FFFFFF" align="center">
                                                    <asp:CheckBox ID="chk_pd" runat="server" name="chk_category"/>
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
                                                    <asp:TextBox ID="txt_phy_dis_relaxation" runat="server" class="width50" Text="13"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_phy_dis_relaxation" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_phy_dis_relaxation">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                                <td bgcolor="#FFFFFF">
                                                    <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                        alt="" />
                                                    <asp:TextBox ID="txt_phy_dis_fees" runat="server" class="width130" Text="0"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="fte_txt_phy_dis_fees" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_phy_dis_fees">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="20" bgcolor="#ffffff">&nbsp;</td>
                            </tr>
                            <tr>
                                <td width="100%" valign="top">
                                    Requirement for Division<span class="star">*</span><br /><br />
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="gvDivision" Width="100%" runat="server" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Division">
                                                        <HeaderStyle Width="40%" />
                                                        <ItemStyle Width="40%" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDivision" runat="server" Text='<%#Eval("division_name") %>'></asp:Label>
                                                            <asp:Label ID="lblDivisionId" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="No. of Post">
                                                        <HeaderStyle Width="40%" />
                                                        <ItemTemplate>
                                                              <asp:TextBox ID="txtDivisionPosts" runat="server" Text="0" Width="160px">
                                                            </asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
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
                                                <td>
                                                    Age to be reckoned as on <span class="star">*</span>
                                                    <asp:TextBox ID="txt_age_limit_on" runat="server" class="width130"></asp:TextBox><span class="smltxt">(DD/MM/YYYY)</span>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_age_limit_on"
                                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                                        Display="Dynamic">*</asp:RegularExpressionValidator>
                                                    <cc1:CalendarExtender ID="txt_age_limit_on_id" runat="server" TargetControlID="txt_age_limit_on"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_age_limit_on"
                                                        ErrorMessage="Age limit as on date">*</asp:RequiredFieldValidator>
                                            
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Experience to be reckoned as on:  <span class="star">*</span>
                                                    <asp:TextBox ID="txtExperience_Reckoned" runat="server" class="width130"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtExperience_Reckoned"
                                                        ErrorMessage="Please enter experience  to be reckoned as on">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_age_on">
                                                    </cc1:FilteredTextBoxExtender>
                                                     <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtExperience_Reckoned"
                                                        Format="dd/MM/yyyy">
                                                    </cc1:CalendarExtender>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>&nbsp;
                                                    
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    Lower Age limit <span class="star">*</span>
                                                    <asp:TextBox ID="txt_age_min" runat="server" class="width30 centerall" Text="18"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txt_age_min"
                                                        ErrorMessage="Minimum age limit on date">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_age_min">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_age_on"
                                                        ControlToValidate="txt_age_min" ErrorMessage="Valid mininum & maximum age" Operator="LessThanEqual">*</asp:CompareValidator> 
                                                      &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                       Upper Age limit (before relaxation) <span class="star">*</span>
                                                    <asp:TextBox ID="txt_age_on" runat="server" class="width30 centerall"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="rfdAgelimit" runat="server" ControlToValidate="txt_age_on"
                                                        ErrorMessage="Maximum age limit on date">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="rfdAge" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txt_age_on">
                                                    </cc1:FilteredTextBoxExtender>
                                                  
                                                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Upper Age limit after Age relaxation <span class="star">*</span>
                                                    <asp:TextBox ID="txtUpperAgelimit" runat="server" class="width30 centerall"></asp:TextBox>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtUpperAgelimit"
                                                        ErrorMessage="Minimum age limit on date">*</asp:RequiredFieldValidator>
                                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars"
                                                        FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,." Enabled="true" TargetControlID="txtUpperAgelimit">
                                                    </cc1:FilteredTextBoxExtender>
                                                </td>
                                            </tr>                            
                                            <tr>
                                                <td>&nbsp;
                                                    
                                                </td>
                                            </tr>                            
                                            <tr runat="server" visible="false">
                                                <td>
                                                   Select if GATE Registration No. is Mandatory&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_Gate_reg" runat="server" />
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
                                                <td width="145" align="left" valign="top">
                                                    Other Information
                                                </td>
                                                <td>
                                                    <asp:TextBox ID="txt_post_other_info" runat="server" TextMode="MultiLine" class="width460"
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
                    
                <h2 data-id="education-qualifiction" class="accordian-heading">Educational Qualification</h2>
                <div id="education-qualifiction" class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td>Select if Mandatory Qualification&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isSSC" runat="server" Text="SSC" />
                                &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isHSC" runat="server" Text="HSC"/>
                                &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isGraduation" runat="server" Text="Graduation"/>
                                <br /><br />
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>Degree</strong><span class="star">*</span><br /><br />
                               <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                    <ContentTemplate>--%>
                                        <asp:GridView ID="gv_job" Width="100%" runat="server" AutoGenerateColumns="False"
                                            OnRowDataBound="gv_job_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Course">
                                                    <HeaderStyle Width="25.667%" />
                                                    <ItemStyle Width="25.667%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk_degree" runat="server" Text='<%# Eval("Degree_name") %>' AutoPostBack="True"
                                                            OnCheckedChanged="chk_degree_CheckedChanged" />
                                                        <asp:Label ID="lbl_degree_id" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Specialization">
                                                    <HeaderStyle Width="14.667%" />
                                                    <ItemTemplate>
                                                        <asp:CheckBoxList ID="chklist_spec" runat="server" Visible="false">
                                                        </asp:CheckBoxList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField HeaderText="Course Duration">
                                                    <HeaderStyle Width="14.667%" />
                                                    <ItemStyle Width="14.667%" />
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txt_degree_duration" Visible="false" Width="50px" runat="server" Text='<%# Eval("Degree_Duration") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Minimum Marks in Percentage">
                                                    <HeaderStyle Width="16.667%" />
                                                    <ItemTemplate>
                                                    <!--Added textbox txt_percentage_min-->
                                                    <!--added by umang patel to reslove issue no. 'o'-->
                                                        <asp:TextBox ID="txt_percentage_min" runat="server" Visible="false" Width="160px">
                                                        </asp:TextBox>
                                                        <cc1:TextBoxWatermarkExtender ID="textboxwatermarkextender1" runat="server" TargetControlID="txt_percentage_min"
                                                        WatermarkText="Min. Percentage Required">
                                                        </cc1:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                 </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Mode">
                                                    <HeaderStyle Width="13.667%" />
                                                    <ItemTemplate>
                                                    <asp:DropDownList ID="ddlMode" Visible="false" runat="server" Width="100px"></asp:DropDownList>
                                                    </ItemTemplate>
                                                 </asp:TemplateField>
                                                     <asp:TemplateField HeaderText="Experience to be reckoned from">
                                                    <HeaderStyle Width="14.667%" />
                                                    <ItemTemplate>
                                                    <asp:CheckBox ID="chkExp"  Visible="false" runat="server" />
                                                    </ItemTemplate>
                                                         <ItemStyle HorizontalAlign="Center" />
                                                 </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                 <%--   </ContentTemplate>
                                </asp:UpdatePanel>          --%>                   
                            </td>
                        </tr>
                        <tr>
                            <td height="10">&nbsp;</td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>Other Information</strong><br /><br />                            
                                <asp:TextBox ID="txt_edu_other_info" runat="server" TextMode="MultiLine" class="width460"
                                    onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </div>

               <%-- New Code --%>
                <h2 data-id="test-center" class="accordian-heading">Test Centers</h2>
                <div id="test-center" class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td valign="top">
                                <strong>Test Center</strong><span class="star">*</span>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="left" valign="top">
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:GridView ID="gv_test_center" Width="40%" runat="server" AutoGenerateColumns="False" Cellpadding="5">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Test Center City">
                                                    <HeaderStyle Width="40%" HorizontalAlign="Left" />
                                                    <ItemStyle Width="40%" />
                                                    <HeaderTemplate>
                                                        <!--Test Center City<br />-->
                                                        <asp:CheckBox ID="chkAllTest" runat="server" onclick="javascript:CheckUncheckallTest(this);"/> (ALL)
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chk_test_center" runat="server" Text='<%# Eval("city_name") %>' AutoPostBack="True" />
                                                        <asp:Label ID="lbl_test_center_id" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>                             
                            </td>
                        </tr>
                    </table>
                </div>

                <%-- New Code End --%>

                <h2 data-id="job-desc" class="accordian-heading">Job Description</h2>
                <div id="job-desc" class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td width="150" align="right" valign="middle">
                                Grade<span class="star">*</span>
                            </td>
                            <td width="150" align="left" valign="top">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddl_grade" runat="server" class="width130" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddl_grade_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator_grade" runat="server" ControlToValidate="ddl_grade"
                                            ErrorMessage="Select grade" InitialValue="0">*</asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddl_grade" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td width="150" align="right" valign="middle">
                                Pay Scale
                            </td>
                            <td width="150" align="left" valign="top">
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddl_pay_scale" class="width130" runat="server">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="ddl_pay_scale" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td width="150" align="right" valign="middle">&nbsp;
                                
                            </td>
                            <td width="150" align="left" valign="top">&nbsp;
                                
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                Job Description
                                <br />
                                <p style="color: #cc1919">
                                    (Enter information such as probation period/Description of duties/Pay and allowances/Leave)</p>
                                <span class="star">*</span>
                            </td>
                            <td colspan="5" align="left" valign="top">
                                <asp:TextBox ID="txt_job_description" runat="server" TextMode="MultiLine" class="width460"
                                    onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="990" Width="95%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txt_job_description"
                                    ErrorMessage="Enter job description">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle" class="style2">
                                Contract Job
                                <label for="checkbox">
                                </label>
                            </td>
                            <td colspan="4" align="left" valign="middle" class="style2">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkduration" runat="server" AutoPostBack="True" OnCheckedChanged="chkduration_CheckedChanged" />
                                        &nbsp;&nbsp;
                                        <asp:Label ID="lbl_duration" runat="server" Text="Duration" Visible="false"></asp:Label>
                                        <asp:TextBox ID="txt_duration" runat="server" class="width130" MaxLength="50" Visible="False"></asp:TextBox>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="chkduration" EventName="CheckedChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                    <ContentTemplate>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="chkduration" EventName="CheckedChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td align="left" valign="top" class="style2">&nbsp;
                                
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                Job Requirement<span class="star">*</span>
                            </td>
                            <td colspan="5" align="left" valign="top">
                                <asp:TextBox ID="txt_job_requirement" runat="server" TextMode="MultiLine" class="width460"
                                    onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990" Width="95%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="txt_job_requirement"
                                    ErrorMessage="Job requirement">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>

                        <tr>
                            <td align="right" valign="top">
                                Job Instructions<span class="star">*</span>
                            </td>
                            
                            <td colspan="5" align="left" valign="top">
                                 <FCKeditorV2:FCKeditor ID="txtJobInstructions" runat="server" BasePath="../../control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/" Width="96.5%">
                                </FCKeditorV2:FCKeditor>
                            </td>
                        </tr>



                        <tr>
                            <td align="right" valign="top">
                                <p style="color: #cc1919">
                                    How to apply/General information</p>
                            </td>
                            <td colspan="5" align="left" valign="top">
                                <asp:TextBox ID="txt_job_other_info" runat="server" TextMode="MultiLine" class="width460"
                                    onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990" Width="95%"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="top">
                                Upload Advertisement
                            </td>
                            <td colspan="5" align="left" valign="top">
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ControlToValidate="FileUpload1"
                                    ValidationExpression="^.*\.((d|D)(o|O)(c|C)|(d|D)(o|O)(c|C)(x|X)|(p|P)(d|D)(f|F))$"
                                    ErrorMessage="Invalid File Format Uploaded. Please Upload .doc, .docx or .pdf files only.">*</asp:RegularExpressionValidator>
                                <asp:LinkButton ID="lbtn_remove" runat="server" Visible="false" OnClick="lbtn_remove_Click">Remove</asp:LinkButton>
                                <asp:Label ID="lbl_uploadname" runat="server" Text="" Visible="false"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" valign="top">
                                <span style="color: #cc1919">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    Files of max 4 MB with extension DOC / DOCX / PDF allowed</span>
                            </td>
                            <td colspan="2" align="center" valign="top">
                            </td>
                        </tr>

                        <tr>

                            <td  align="right" valign="top">
                                <span> 
                                   Documents</span>
                            </td>
                            <td colspan="5" align="left" valign="top">
                                <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" Width="95%" Cellpadding="5">
                                   <Columns>
                                       <asp:TemplateField HeaderText="#">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Left" Width="5%" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="selectchk" runat="server" />
                                            <asp:Label ID="lbl_document_Id" Text='<%# Eval("Id") %>' Visible="false" runat="server"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_document_name" Text='<%# Eval("document_name") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Left" Width="95%" />
                                    </asp:TemplateField>
                                   </Columns>

                               </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </div>

                <div align="center" class="submit-button-wrap">
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                        ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                    <asp:Button ID="btn_Submit" runat="server" Text="Preview Job Post" class="button"
                        OnClick="btn_Submit_Click" />

                    <asp:Button ID="btnPreview" runat="server" Text="Preview Job Post" class="button" Visible="false"
                        OnClick="btn_Preview_Click" />

                </div>
            </div>
        </div>
    </div>
    <!--#include file="../inc/footer.asp" -->
    </form>
<script type="text/javascript">
$(document).ready(function(){
	$('.accordian-wrapper > h2.accordian-heading').each(function(){
		$(this).click(function(){
			if($(this).next('.accordian-content').hasClass('active')){
				$(this).removeClass('active');
				$(this).next('.accordian-content').slideUp("slow").removeClass('active');
			}
			else{
				$('.accordian-wrapper > h2.accordian-heading').removeClass('active');
				$('.accordian-wrapper > .accordian-content').slideUp("slow").removeClass('active');
				$(this).next('.accordian-content').slideDown("slow").addClass('active');
				$(this).addClass('active');
			}
		});
	});
	if($('input#hf_Course').val() != 'NA' ){
		$('.accordian-wrapper > h2.accordian-heading:eq(2)').click();
	}
	else{
		$('.accordian-wrapper > h2.accordian-heading:eq(0)').click();	
	}
});
</script>
</body>
</html>
