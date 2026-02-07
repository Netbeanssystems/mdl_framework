<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="NE-Job-Preview.aspx.cs" Inherits="MDLJobPortal2016_control_NE_Job_Preview" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script type="text/javascript">
        function PrintDiv() {
            var contents = document.getElementById("dvContents").innerHTML;
            var frame1 = document.createElement('iframe');
            frame1.name = "frame1";
            frame1.style.position = "absolute";
            frame1.style.top = "-1000000px";
            document.body.appendChild(frame1);
            var frameDoc = frame1.contentWindow ? frame1.contentWindow : frame1.contentDocument.document ? frame1.contentDocument.document : frame1.contentDocument;
            frameDoc.document.open();

            frameDoc.document.write(contents);

            frameDoc.document.close();
            setTimeout(function () {
                window.frames["frame1"].focus();
                window.frames["frame1"].print();
                document.body.removeChild(frame1);
            }, 500);
            return false;
        }
    </script>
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

    <div id="dvContents">
        <div id="main-content">
            <div id="main-content-inner">
                <div class="title-grid">
                    Job Post
                </div>
                <div>
                    <center>
                            <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
                            <br />
                            <asp:HiddenField ID="hf_chk" runat="server" />
                        </center>
                </div>
                <div class="content-grid master-pages">
                    <h2 data-id="basic-info" class="accordian-heading">मूल सूचना/ Basic Information</h2>
                    <div id="basic-info" class="border-box">
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td>
                                    <table width="100%" cellpadding="0" cellspacing="0">
                                        <tr>
                                            <td width="33.33%" valign="top">जॉब खुलने तिथि / Date of Job Opening : <strong>
                                                <asp:Label ID="txt_job_post_date" runat="server" class="width130" Width="45%"></asp:Label></strong>
                                            </td>
                                            <td width="33.33%" valign="top">जॉब बंद होने की अंतिम तिथि / Date of Job Closing : <strong>
                                                <asp:Label ID="txt_last_date_apply" runat="server" class="width130" Width="45%"></asp:Label></strong>
                                            </td>
                                            <td width="33.33%" valign="top">साक्षात्कार की तिथि / Date of Interview : <strong>
                                                <asp:Label ID="txt_date_interview" runat="server" class="width130" Width="45%"></asp:Label></strong>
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
                                            <td width="36%" valign="middle">जॉब पोस्ट का समय / Job Post Date Time (24 Hr) : <strong>&nbsp;
                                                    <asp:Label ID="txt_job_post_date_time" runat="server"></asp:Label>
                                                &nbsp;(HH:MM)</strong>
                                            </td>
                                            <td width="50%" valign="middle">जॉब समाप्ति का समय / Time of Job Closing (24 Hr) : <strong>&nbsp;
                                                    <asp:Label ID="txt_last_date_apply_time" runat="server"></asp:Label>
                                                &nbsp;(HH:MM)</strong>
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
                                            <td valign="middle">विज्ञापन संदर्भ सं / Advertisement Reference No :
                                            </td>
                                            <td valign="top">
                                                <strong>
                                                    <asp:Label ID="txt_advertisement_no" runat="server" MaxLength="245" class="width460"></asp:Label></strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top">पद का नाम / Name of Post :
                                            </td>
                                            <td valign="top">
                                                <strong>
                                                    <asp:Label ID="txt_job_title" runat="server" MaxLength="990" class="width460"></asp:Label></strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top">पद का नाम (हिन्दी / Name of Post (Hindi)
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="txt_job_titleHindi" runat="server" MaxLength="990" class="width460"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top">अपेक्षित कार्य / Job Requirement :
                                            </td>
                                            <td valign="top">
                                                <strong>
                                                    <asp:Label ID="txt_job_overview" runat="server" class="width460" cols="45" onKeyUp="TextBoxMaxLength1(this, '', 1990)"
                                                        Rows="5" TextMode="MultiLine" MaxLength="1990"></asp:Label></strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" height="10" style="padding: 0;">&nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="middle">पद की कुल संख्या / Total No. of Post :
                                            </td>
                                            <td valign="top">
                                                <strong>
                                                    <asp:Label ID="txt_total_post" runat="server" class="width50" MaxLength="3"></asp:Label></strong>
                                            </td>
                                        </tr>

                                        <tr id="trchkPWd" runat="server">
                                            <td valign="middle">केवल दिव्यांग उम्मीदवारों के लिए / Exclusively For Pwd Candidate<span class="star">*</span>
                                            </td>
                                            <td valign="top">
                                                <asp:CheckBox ID="chkExclusivePwd" runat="server" Enabled="false" />
                                            </td>
                                        </tr>
                                        <tr id="trExclusivelyPwdCategary" runat="server" visible="false">
                                            <td valign="middle">पीडब्ल्यूडी श्रेणी /Pwd Categary<span class="star">*</span>
                                            </td>
                                            <td valign="top">
                                                <asp:CheckBoxList ID="chklistExclusivelyPwdCategary" runat="server" Enabled="false">
                                                    <asp:ListItem Value="VH" Text="VH"></asp:ListItem>
                                                    <asp:ListItem Value="HH" Text="HH"></asp:ListItem>
                                                    <asp:ListItem Value="OH" Text="OH"></asp:ListItem>
                                                </asp:CheckBoxList>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td colspan="2" height="20" style="padding: 0;">&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <h2 class="accordian-heading">पद की योग्यता-कार्य अनुभव, वर्ग, उम्र / Qualifying Requirements-Work Experience, Category, Age</h2>
                    <div id="post-qualifiction" class="border-box">
                        <table width="100%">
                            <tbody>

                                <tr>
                                    <td>
                                        <table id="tbl" width="100%" border="1" cellpadding="8" cellspacing="0" class="colored-table"
                                            style="border-collapse: collapse;">
                                            <thead>
                                                <tr>
                                                    <th width="20%">
                                                        <strong>कसौटी / Criteria</strong><br />
                                                        &nbsp;
                                                    </th>
                                                    <th width="12%" align="center">
                                                        <strong>केवल पद के लिए / Post Only For
                                                            <br />
                                                            (ALL)</strong><br />
                                                        <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:CheckUncheckall(this);"
                                                            Enabled="false" />
                                                    </th>
                                                    <th width="22%">
                                                        <strong>पद की संख्या / No. of Post</strong><br />
                                                        &nbsp;
                                                    </th>
                                                    <th width="22%">
                                                        <strong>आयु मे छुट  Age Relaxation</strong><br />
                                                        &nbsp;
                                                    </th>
                                                    <th width="24%">
                                                        <strong>शुल्क / Fees</strong><br />
                                                        &nbsp;
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>General</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_general" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_general_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_general_relaxation" runat="server" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_general_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>SC</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_sc" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_sc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_sc_relaxation" runat="server" class="width50" Text="5"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_sc_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>OBC(NCL)</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_obc" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_obc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_obc_relaxation" runat="server" class="width50" Text="3"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_obc_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>MDL</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_mdl" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_mdl_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_mdl_relaxation" runat="server" class="width50" Text="5"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_mdl_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>ST</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_st" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_st_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_st_relaxation" runat="server" class="width50" Text="5"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_st_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>Ex-serviceman</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_ex_sm" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_Exserviceman_post" MaxLength="3" runat="server" class="width50"
                                                            Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_Exserviceman_relaxation" runat="server" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_Exserviceman_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <%------%>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>Ex-MDL Apprentice</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_Ex_MDL_Apprentice" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_Ex_MDL_Apprentice_Post" MaxLength="3" runat="server" class="width50"
                                                            Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_Ex_MDL_Apprentice_Age_Relax" runat="server" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_Ex_MDL_Apprentice_Fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>Ex-MDL Employee</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_Ex_MDL_Employee" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_Ex_MDL_Employee_Post" MaxLength="3" runat="server" class="width50"
                                                            Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_Ex_MDL_Employee_Age_Relax" runat="server" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_Ex_MDL_Employee_Fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>EWS Category</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_EWS_category" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_EWS_category_post" MaxLength="3" runat="server" class="width50"
                                                            Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_EWS_category_Age_Relax" runat="server" class="width50" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_EWS_category_Age_Fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                                <%------%>


                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>VH</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_vh" runat="server" OnCheckedChanged="chk_vh_CheckedChanged"
                                                            name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_vh" runat="server" class="width50" MaxLength="6" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_vh_relaxation" runat="server" class="width50" MaxLength="6" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>HH</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_hh" runat="server" OnCheckedChanged="chk_hh_CheckedChanged"
                                                            name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_hh" runat="server" class="width50" MaxLength="6" Text="0"></asp:Label>
                                                        B
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_hh_relaxation" runat="server" class="width50" MaxLength="6" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>OH</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_oh" runat="server" OnCheckedChanged="chk_oh_CheckedChanged"
                                                            name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF" class="post">
                                                        <asp:Label ID="txt_oh" runat="server" class="width50" MaxLength="6" Text="0"></asp:Label>
                                                        C
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_oh_relaxation" runat="server" class="width50" MaxLength="6" Text="0"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td bgcolor="#FFFFFF" width="20%">
                                                        <strong>Physical Disability</strong>
                                                    </td>
                                                    <td bgcolor="#FFFFFF" align="center">
                                                        <asp:CheckBox ID="chk_pd" runat="server" name="chk_category" Enabled="false" />
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_phy_dis_post" runat="server" ReadOnly="True" class="width50" Text="0"></asp:Label>
                                                        A+B+C
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <asp:Label ID="txt_phy_dis_relaxation" runat="server" class="width50" Text="13"></asp:Label>
                                                    </td>
                                                    <td bgcolor="#FFFFFF">
                                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                            alt="" />
                                                        <asp:Label ID="txt_phy_dis_fees" runat="server" class="width130" Text="0"></asp:Label>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="20" bgcolor="#ffffff">&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td width="100%" valign="top">
                                        <strong>प्रभाग की आवश्यकता / Requirement for Division</strong><br />
                                        <br />
                                        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                            <ContentTemplate>
                                                <asp:GridView ID="gvDivision" Width="100%" Class="colored-table" CellPadding="8"
                                                    runat="server" AutoGenerateColumns="False">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="विभाजन / Division">
                                                            <HeaderStyle Width="70%" />
                                                            <ItemStyle Width="70%" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDivision" runat="server" Text='<%#Eval("division_name") %>'></asp:Label>
                                                                <asp:Label ID="lblDivisionId" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="पोस्ट की संख्या / No.of Post">
                                                            <HeaderStyle Width="30%" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="txtDivisionPosts" runat="server" Text="0" Width="160px">
                                                                </asp:Label>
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
                                                    <td>आयु दिनांक तक माना जाएगा / Age to be reckoned as on &nbsp;&nbsp; - &nbsp;&nbsp; <strong>
                                                        <asp:Label ID="txt_age_limit_on" runat="server" class="width130"></asp:Label></strong>
                                                        &nbsp;&nbsp;<span class="smltxt">(DD/MM/YYYY)</span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;कार्य अनुभव तक माना जाएगा / Experience
                                                        to be reckoned as on: &nbsp;&nbsp; - &nbsp;&nbsp; <strong>
                                                            <asp:Label ID="txtExperience_Reckoned" runat="server" class="width130"></asp:Label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td valign="middle">कार्य अनुभव / Work Experience &nbsp;&nbsp;-&nbsp;&nbsp; &nbsp;&nbsp;न्यूनतम / min <strong>
                                                        <asp:Label ID="txt_experience_min" runat="server" class="width50"></asp:Label></strong>
                                                        &nbsp;&nbsp;&nbsp;<asp:Label ID="lblmaxnexp" runat="server" Text="अधिकतम / max"></asp:Label>
                                                        <strong>
                                                            <asp:Label ID="txt_exprience_max" runat="server" class="width50"></asp:Label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="chk_Is_MDL_Exp_required" runat="server" Text="Is MDL Experience Mandatory" Enabled="false" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>न्यूनतम आयु सीमा / Lower Age limit &nbsp;&nbsp; - &nbsp;&nbsp; <strong>
                                                        <asp:Label ID="txt_age_min" runat="server" class="width30 centerall" Text="18"></asp:Label></strong>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; अधिकतम आयु सीमा (छुट से पुर्व) / Upper Age limit (before relaxation) &nbsp;&nbsp;
                                                        - &nbsp;&nbsp; <strong>
                                                            <asp:Label ID="txt_age_on" runat="server" class="width30 centerall"></asp:Label></strong>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;अधिकतम आयु सीमा (छुट के पश्चात) / Upper Age limit after Age relaxation &nbsp;&nbsp;
                                                        - &nbsp;&nbsp; <strong>
                                                            <asp:Label ID="txtUpperAgelimit" runat="server" class="width30 centerall"></asp:Label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>&nbsp;
                                                    </td>
                                                </tr>
                                                <tr runat="server" visible="true">
                                                    <td>ड्राइविंग लाइसेंस संख्या अनिवार्य है तो चयन करे / Select if Driving License is Mandatory&nbsp;&nbsp;&nbsp;<strong><asp:CheckBox
                                                        ID="chk_Gate_reg" runat="server" Enabled="false" /></strong>
                                                    </td>
                                                </tr>

                                                <tr align="left" id="tr_DrivingType" runat="server" style="display: none">
                                                    <td valign="top">ड्राइविंग लाइसेंस प्रकार चुनें / Select Driving Licence Type. 
                                                    </td>
                                                    <td>
                                                        <asp:RadioButtonList ID="rbtnDrivingType" runat="server" RepeatDirection="Horizontal" Enabled="false">
                                                            <asp:ListItem Value="HMV">HMV</asp:ListItem>
                                                            <asp:ListItem Value="LMV">LMV</asp:ListItem>
                                                            <asp:ListItem Value="Both">Both</asp:ListItem>
                                                        </asp:RadioButtonList>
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
                                                        <strong>
                                                            <asp:Label ID="txt_post_other_info" runat="server" TextMode="MultiLine" class="width460"
                                                                onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5"></asp:Label></strong>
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
                    <div id="education-qualifiction" class="border-box">
                        <%--                   <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td>अनिवार्य योग्यता हो तो चयन करे / Select if Mandatory Qualification&nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isSSC" runat="server"
                                    Text="प्राथमिक शिक्षा / SSC" Enabled="false" />
                                    &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isHSC" runat="server" Text="उच्च माध्यमिक / HSC" Enabled="false" />
                                    &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isGraduation" runat="server" Text="डिग्री / Degree"
                                        Enabled="false" Visible="true" />
                                    &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isPostGraduation" runat="server" Text="Post Graduation"
                                        Enabled="false" Visible="false" />
                                    &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isDiploma" runat="server" Text="डिप्लोमा / Diploma"
                                        Enabled="false" Visible="true" />
                                    &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_Apprentice" runat="server" Enabled="false" Text="अपरेंटिस / Apprentice"
                                        Visible="true" /><br />
                                    &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_ITI" runat="server" Text="आई टी आई / ITI" Enabled="false"
                                        Visible="true" />
                                    <br />
                                    <br />
                                </td>
                            </tr>
                            </table>--%>
                        <br />

                        <table width="100%" border="1" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="30%"><strong>Mandatory Qualification </strong></td>
                                <td colspan="2"><strong>Minimum Percentage </strong></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_isSSC" runat="server" Text="प्राथमिक शिक्षा / SSC" Enabled="false" /></td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_SSC_minper" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_isHSC" runat="server" Text="उच्च माध्यमिक / HSC" Enabled="false" /></td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_HSC_minper" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_isGraduation" runat="server" Text="डिग्री / Degree" Visible="true" Enabled="false" />
                                    <asp:CheckBox ID="chk_isPostGraduation" runat="server" Text="स्नातकोत्तर / Post Graduation" Visible="false" />
                                </td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_Graduation_minper" runat="server" Enabled="false"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_isDiploma" runat="server" Text="डिप्लोमा / Diploma" Visible="true" Enabled="false" /></td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_Diploma_minper" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_Apprentice" runat="server" Text="अपरेंटिस / Apprentice" Visible="true" Enabled="false" /></td>
                                <td>
                                    <asp:TextBox ID="txt_Apprentice_minper" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                                <td>
                                    <label style="font-weight: bold">Specialized Trade   </label>
                                    <asp:CheckBoxList ID="chklist_ApprenticeSpecialisedTrade" runat="server" Enabled="false"></asp:CheckBoxList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chk_ITI" runat="server" Text="आई टी आई / ITI" Visible="true" Enabled="false" /></td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_ITI_minper" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                              <tr>
                                <td>
                                    <asp:CheckBox ID="chk_NAC" runat="server" Text="राष्ट्रीय शिक्षुता प्रमाणपत्र / <br/> National Apprenticeship Certificate" Visible="true" Enabled="false" /></td>
                                <td colspan="2">
                                    <asp:TextBox ID="txt_NAC_minper" runat="server" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="trDegree" runat="server" visible="true">
                                <td valign="top">
                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="gv_job" Width="100%" CellPadding="5" Class="colored-table" runat="server"
                                                AutoGenerateColumns="False" OnRowDataBound="gv_job_RowDataBound">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="पाठ्यक्रम / Course">
                                                        <HeaderStyle Width="25.667%" />
                                                        <ItemStyle Width="25.667%" />
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chk_degree" runat="server" Text='<%# Eval("Degree_name") %>' AutoPostBack="True"
                                                                OnCheckedChanged="chk_degree_CheckedChanged" Enabled="false" />
                                                            <asp:Label ID="lbl_degree_id" runat="server" Text='<%# Eval("Id") %>' Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="विशिष्ठता / Specialization">
                                                        <HeaderStyle Width="14.667%" />
                                                        <ItemTemplate>
                                                            <asp:CheckBoxList ID="chklist_spec" runat="server" Visible="false" Enabled="false">
                                                            </asp:CheckBoxList>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Course Duration" Visible="false">
                                                        <HeaderStyle Width="14.667%" />
                                                        <ItemStyle Width="14.667%" />
                                                        <ItemTemplate>
                                                            <asp:Label ID="txt_degree_duration" Visible="false" Width="50px" runat="server" Text='<%# Eval("Degree_Duration") %>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Minimum Marks in Percentage" Visible="false">
                                                        <HeaderStyle Width="16.667%" />
                                                        <ItemTemplate>
                                                            <!--Added textbox txt_percentage_min-->
                                                            <!--added by umang patel to reslove issue no. 'o'-->
                                                            <asp:Label ID="txt_percentage_min" runat="server" Visible="false" Width="160px">
                                                            </asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Mode" Visible="false">
                                                        <HeaderStyle Width="13.667%" />
                                                        <ItemTemplate>
                                                            <asp:CheckBoxList ID="chklist_Mode" runat="server" Visible="false" Enabled="false" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Experience to be reckoned from" Visible="false">
                                                        <HeaderStyle Width="14.667%" />
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkExp" Visible="false" runat="server" Enabled="false" />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Additional Document" Visible="false">
                                                        <HeaderStyle Width="10%" />
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chkAdditionalDoc" Text='<%# Eval("Degree_name") %>' Visible="false"
                                                                runat="server" Enabled="false" />
                                                            <asp:Label ID="lblAdditionalDoc" runat="server" Text="Document" Visible="false"></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Left" />
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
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
                                    <asp:Label ID="txt_edu_other_info" runat="server" TextMode="MultiLine" class="width460"
                                        onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td height="20">&nbsp;
                                </td>
                            </tr>
                        </table>
                    </div>
                    <%-- New Code --%>
                    <h2 data-id="test-center" class="accordian-heading">परीक्षा केंद्र / Test Centers</h2>
                    <div id="test-center" class="border-box">
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td valign="top">
                                    <strong>परीक्षा केंद्र / Test Center</strong> &nbsp;&nbsp; - &nbsp;&nbsp;<br />
                                    <br />
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="gv_test_center" Width="30%" CellPadding="5" runat="server" AutoGenerateColumns="False">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Test Center City">
                                                        <HeaderStyle Width="40%" HorizontalAlign="Left" />
                                                        <ItemStyle Width="40%" />
                                                        <HeaderTemplate>
                                                            <asp:CheckBox ID="chkAllTest" runat="server" onclick="javascript:CheckUncheckallTest(this);"
                                                                Enabled="false" />
                                                            (ALL)
                                                        </HeaderTemplate>
                                                        <ItemTemplate>
                                                            <asp:CheckBox ID="chk_test_center" runat="server" Text='<%# Eval("city_name") %>'
                                                                AutoPostBack="True" Enabled="false" />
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
                    <h2 data-id="job-desc" class="accordian-heading">कार्य विवरण / Job Description</h2>
                    <div id="job-desc" class="border-box">
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="150" align="right" valign="middle">ग्रेड / Grade
                                </td>
                                <td width="150" align="left" valign="top">
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddl_grade" runat="server" class="width130" AutoPostBack="True"
                                                OnSelectedIndexChanged="ddl_grade_SelectedIndexChanged" Enabled="false">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator_grade" runat="server" ControlToValidate="ddl_grade"
                                                ErrorMessage="Select grade" InitialValue="0">*</asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddl_grade" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </td>
                                <td width="150" align="right" valign="middle">वेतन मान / Pay Scale
                                </td>
                                <td width="150" align="left" valign="top">
                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddl_pay_scale" class="width130" runat="server" Enabled="false">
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
                                <td align="right" valign="top">कार्य विवरण / Job Description
                                    <br />
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <asp:Label ID="txt_job_description" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr id="trContract" runat="server">
                                <td align="right" valign="middle" class="style2">कार्य अनुबंध / Contract Job
                                    <label for="checkbox">
                                    </label>
                                </td>
                                <td colspan="4" align="left" valign="middle" class="style2">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:CheckBox ID="chkduration" runat="server" AutoPostBack="True" OnCheckedChanged="chkduration_CheckedChanged"
                                                Enabled="false" />
                                            &nbsp;&nbsp;
                                            <asp:Label ID="lbl_duration" runat="server" Text="Duration" Visible="false"></asp:Label>
                                            <asp:Label ID="txt_duration" runat="server" class="width130" MaxLength="50" Visible="False"></asp:Label>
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
                                <td align="right" valign="top">अपेक्षित कार्य / Job Requirement &nbsp; - &nbsp;
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <asp:Label ID="txt_job_requirement" runat="server" TextMode="MultiLine" class="width460"
                                        onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">कार्य निर्देश / Job Instructions &nbsp; - &nbsp;
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <asp:Label ID="txtJobInstructions" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">कैसे आवेदन करे/सामान्य सूचना / How to apply/General information &nbsp; - &nbsp;
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <asp:Label ID="txt_job_other_info" runat="server" TextMode="MultiLine" class="width460"
                                        onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">विज्ञापन अपलोड करे / Upload Advertisement &nbsp; - &nbsp;
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <strong>
                                        <asp:FileUpload ID="FileUpload1" Visible="false" runat="server" />
                                        <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ControlToValidate="FileUpload1"
                                            ValidationExpression="^.*\.((d|D)(o|O)(c|C)|(d|D)(o|O)(c|C)(x|X)|(p|P)(d|D)(f|F))$"
                                            ErrorMessage="Invalid File Format Uploaded. Please Upload .doc, .docx or .pdf files only.">*</asp:RegularExpressionValidator>
                                        <asp:LinkButton ID="lbtn_remove" runat="server" Visible="false" OnClick="lbtn_remove_Click">Remove</asp:LinkButton>
                                        <asp:Label ID="lbl_uploadname" runat="server" Text="" Visible="false"></asp:Label></strong>
                                </td>
                            </tr>

                            <tr>
                                <td align="right" valign="top">दस्तावेज़ / Documents &nbsp; - &nbsp;
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <asp:GridView ID="gvDocuments" runat="server" Width="50%" CellPadding="5" Class="colored-table"
                                        AutoGenerateColumns="false">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#">
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="selectchk" runat="server" Enabled="false" />
                                                    <asp:Label ID="lbl_document_Id" Text='<%# Eval("Id") %>' Visible="false" runat="server"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="दस्तावेज़ का नाम / Document Name">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_document_name" Text='<%# Eval("document_name") %>' runat="server"></asp:Label>
                                                </ItemTemplate>
                                                <HeaderStyle HorizontalAlign="Center" />
                                                <ItemStyle HorizontalAlign="Left" Width="90%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>

                            <tr>
                                <td align="right" valign="top">
                                    <asp:Label ID="lblgvDynamicFieldsPreview" runat="server" Visible="false">  Dynamic Field &nbsp; - &nbsp;</asp:Label>
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <div class="tablewrap">
                                        <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                            <ContentTemplate>
                                                <asp:GridView ID="gvDynamicFields" runat="server" AutoGenerateColumns="false" Visible="false"
                                                    class="classic-table">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="English">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDynamic_id" runat="server" Text='<%#Eval("Dynamic_id") %>' Visible="false"></asp:Label>
                                                                <asp:TextBox ID="txtDynamic_English" Text='<%#Eval("Dynamic_English") %>' runat="server"
                                                                    Enabled="false"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Hindi">
                                                            <ItemTemplate>
                                                                <div class="pdfspoorty">
                                                                    <%-- <asp:Label ID="lblDynamic_Hindi" runat="server" Text='<%#Eval("Dynamic_Hindi") %>'></asp:Label>--%>
                                                                    <%-- <asp:Label ID="Label1" runat="server" Text='<%#Eval("Dynamic_Hindi") %>'></asp:Label>--%>
                                                                    <asp:TextBox ID="lblDynamic_Hindi" Text='<%#Eval("Dynamic_Hindi") %>' runat="server"
                                                                        Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Remove" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Dynamic_id") %>'
                                                                    ImageUrl="../images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                                    OnClick="imgbtndelete_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </td>
                            </tr>

                            <tr>
                                <td align="right" valign="top">
                                    <asp:Label ID="lblGvBindDocumentsPreview" runat="server" Visible="false">आंतरिक दस्तावेज़ / Internal Documents &nbsp; - &nbsp;</asp:Label>
                                </td>
                                <td colspan="5" align="left" valign="top">
                                    <div class="tablewrap">
                                        <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                            <ContentTemplate>
                                                <asp:GridView ID="GvBindDocuments" runat="server" AutoGenerateColumns="false" Visible="false"
                                                    class="classic-table">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="आंतरिक दस्तावेज़ का नाम / Internal Document Title">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblInternal_Documents_id" runat="server" Text='<%#Eval("Internal_Documents_id") %>'
                                                                    Visible="false"></asp:Label>
                                                                <asp:TextBox ID="txtDocumentTitle" Text='<%#Eval("Internal_Documents_Name") %>' runat="server"
                                                                    Enabled="false"></asp:TextBox>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="आंतरिक दस्तावेज़ फ़ाइल / Internal Documemt File">
                                                            <ItemTemplate>
                                                                <div class="pdfspoorty">
                                                                    <%--  <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Internal_Documents_PDF") %>'></asp:Label>--%>
                                                                    <asp:TextBox ID="lblDocument_PDF" Text='<%#Eval("Internal_Documents_PDF") %>' runat="server"
                                                                        Enabled="false"></asp:TextBox>
                                                                </div>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Remove" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Internal_Documents_id") %>'
                                                                    ImageUrl="../images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                                    OnClick="imgbtndelete_Click" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </td>
                            </tr>

                        </table>
                    </div>
                    <div align="center" class="submit-button-wrap">
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                        <asp:Button ID="btn_Submit" runat="server" Text="जॉब पोस्ट पुष्टि करें / Confirm Job Post" class="button"
                            OnClick="btn_Submit_Click" />
                        &nbsp;
                        <asp:Button ID="btnEdit" runat="server" Text="जॉब पोस्ट एडिट करे / Edit Job Post" class="button" OnClick="btn_Edit_Click" />
                        &nbsp;
                        <asp:Button ID="btnSaveNpostlater" runat="server" Text="बाद में पोस्ट करें / Save and Post Later" class="button"
                            OnClick="btnSaveNpostlater_Click" />
                        &nbsp;
                        <input type="button" onclick="PrintDiv();" value="Print" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

