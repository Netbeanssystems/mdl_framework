<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Apprentice_JobPost.aspx.cs" 
     Inherits="MDLApprentice_control_Apprentice_JobPost" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    <style type="text/css">
        #gvDynamicField iframe {
            width: 98% !important;
            height: 120px !important;
        }

        #gvDynamicField input {
            width: 98% !important;
        }

        .goodtable td {
            word-break: break-all;
        }

            .goodtable td select {
                width: 95%;
            }
    </style>
    <script type="text/javascript">
        $(function () {
            $("#<%=txt_job_post_date.ClientID %>").datepicker({
                changeMonth: true,
                changeYear: true,
				dateFormat: "dd/mm/yy",
                yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                onSelect: function (selected) {
                    $("#<%=txt_last_date_apply.ClientID %>").datepicker("option", "minDate", selected)
                }
            });
        });
            $(function () {
                $("#<%=txt_last_date_apply.ClientID %>").datepicker({
                    changeMonth: true,
                    changeYear: true,
					dateFormat: "dd/mm/yy",
                    yearRange: '2000:<%= DateTime.Now.Year + 2 %>',
                    onSelect: function (selected) {
                        $("#<%=txt_job_post_date.ClientID %>").datepicker("option", "maxDate", selected)
                    }
                });
            });
                $(function () {
                    $("#<%=txt_age_limit_on.ClientID %>").datepicker({
                        changeMonth: true,
                        changeYear: true,
						dateFormat: "dd/mm/yy",
                        yearRange: '2000:<%= DateTime.Now.Year + 2 %>'
                    });
                });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("input").attr("autocomplete", "off");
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
    </script>
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div style="text-align: center">
        <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
    </div>
    <div class="title-grid">
        जॉब पोस्ट / Job Post
    </div>
    <div class="hidden-fields">
        <strong>
            <asp:HiddenField ID="hf_chk" runat="server" />
            <asp:HiddenField ID="hf_Course" runat="server" Value="NA" />
        </strong>
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">मूल सूचना / Basic Information</h2>
        <div id="basic-info" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td width="50%" valign="top">जॉब खुलने तिथि / Date of Job Opening<span class="star">*</span>
                        <asp:TextBox ID="txt_job_post_date" runat="server" class="width130" Width="45%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_job_post_date"
                            ErrorMessage="Please Enter Job post date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_job_post_date"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RegularExpressionValidator>
                    </td>
                    <td width="50%" valign="top">जॉब बंद होने की अंतिम तिथि / Date of Job Closing<span class="star">*</span>
                        <asp:TextBox ID="txt_last_date_apply" runat="server" class="width130" Width="45%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_last_date_apply"
                            ErrorMessage="Please Enter Last date to apply" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_last_date_apply"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td width="50%" valign="middle">जॉब पोस्ट का समय / Time of Job Post<span class="star">*</span> (24 Hr)
                                    <asp:TextBox ID="txt_job_post_date_time" runat="server" Width="70px" MaxLength="5"></asp:TextBox>
                        (HH:MM)
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txt_job_post_date_time"
                                        ErrorMessage="Please Enter Time of Job Post" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_job_post_date_time"
                            ErrorMessage="Time format in HH:MM(TwentyFourHour)" ValidationExpression="^(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2})$"
                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RegularExpressionValidator>
                        <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" TargetControlID="txt_job_post_date_time"
                            Mask="99:99" MaskType="Time" InputDirection="LeftToRight" UserTimeFormat="TwentyFourHour">
                        </cc1:MaskedEditExtender>
                    </td>
                    <td width="50%" valign="middle">जॉब समाप्ति का समय / Time of Job Closing<span class="star">*</span> (24 Hr)
                                     <asp:TextBox ID="txt_last_date_apply_time" runat="server" Width="70px" MaxLength="5"></asp:TextBox>
                        (HH:MM)
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txt_last_date_apply_time"
                                        ErrorMessage="Please Enter Last date to apply time" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_last_date_apply_time"
                            ErrorMessage="Time format in HH:MM" ValidationExpression="^(20|21|22|23|[01]\d|\d)(([:][0-5]\d){1,2})$"
                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RegularExpressionValidator>
                        <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" TargetControlID="txt_last_date_apply_time"
                            Mask="99:99" MaskType="Time" InputDirection="LeftToRight" UserTimeFormat="TwentyFourHour">
                        </cc1:MaskedEditExtender>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
            </table>
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td width="30%" valign="middle">विज्ञापन संदर्भ सं / Advertisement Reference No<span class="star">*</span>
                    </td>
                    <td width="70%" valign="top">
                        <asp:TextBox ID="txt_advertisement_no" runat="server" MaxLength="245" class="width460" onkeyup="ValidateInput(this);"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_advertisement_no"
                            ErrorMessage="Please Enter Advertisement No" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="middle">समूह का नाम / Name of Group<span class="star">*</span>
                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="ddl_GroupName" runat="server" Style="width: 460px;" OnSelectedIndexChanged="ddl_GroupName_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="ddl_GroupName" InitialValue="0"
                            ErrorMessage="Please Select Name of Group" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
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
                        <asp:TextBox ID="txt_job_title" runat="server" MaxLength="990" class="width460" onkeyup="ValidateInput(this);"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_job_title"
                            ErrorMessage="Pleaase Enter Name of Post" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="top">पद का नाम (हिन्दी) / Name of Post (Hindi)
                    </td>
                    <td valign="top">
                        <FCKeditorV2:FCKeditor ID="txt_job_titleHindi" runat="server" BasePath="../../control/fckeditor/"
                            SkinPath="skins/office2007/" FontNames="Aadrisfo" Width="500" Height="150">
                        </FCKeditorV2:FCKeditor>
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
                        <asp:TextBox ID="txt_JobRequirement" runat="server" class="width460" cols="45" onKeyUp="TextBoxMaxLength1(this, '', 1990)"
                            Rows="5" TextMode="MultiLine" MaxLength="1990"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_JobRequirement"
                            ErrorMessage="Please Enter Job Requirement" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>

            </table>
        </div>
        <h2 data-id="post-qualifiction" class="accordian-heading">पद की योग्यता, वर्ग, उम्र / Qualifying Requirements, Category, Age</h2>
        <div id="post-qualifiction" class="accordian-content">
            <table width="100%">
                <tr>
                    <td valign="middle" width="20%">पद की कुल संख्या / Total No. of Post<span class="star">*</span>
                    </td>
                    <td valign="top" width="80%">
                        <asp:TextBox ID="txt_total_post" runat="server" class="width50" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txt_total_post"
                            ErrorMessage="Please Enter Total post of job" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars"
                            FilterType="Numbers" Enabled="true" TargetControlID="txt_total_post">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
            </table>
            <table width="100%">
                <tbody>

                    <tr>
                        <td>
                            <table id="tbl" width="100%" class="goodtable">
                                <thead>
                                    <tr>
                                        <td width="20%">
                                            <strong>कसौटी / Criteria</strong>&nbsp;
                                        </td>
                                        <td width="14%" align="center">
                                            <strong>केवल पद के लिए / Post Only For
                                                <br />
                                                (ALL)</strong><br />
                                            <asp:CheckBox ID="chkAll" runat="server" onclick="javascript:CheckUncheckall(this);" />
                                        </td>
                                        <td width="15%">
                                            <strong>पद की संख्या / No. of Post</strong>&nbsp;
                                        </td>
                                        <td width="16%">
                                            <strong>आयु मे छुट / Age Relaxation</strong>&nbsp;
                                        </td>
                                        <td width="15%">
                                            <strong>न्यूनतम प्रतिशत / Minimum Marks in Percentage</strong>&nbsp;
                                        </td>
                                        <td width="20%">
                                            <strong>शुल्क / Fees</strong>&nbsp;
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
                                            <asp:TextBox ID="txt_generalmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_generalmarks">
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
                                        <td bgcolor="#FFFFFF" width="20%">OBC(CL)
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_obccl" runat="server" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_obccl_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_obccl_post" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_obccl_post">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_obccl_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_obccl_relaxation" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_obccl_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_obcclmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_obcclmarks">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                alt="" />
                                            <asp:TextBox ID="txt_obccl_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_obccl_fees" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_obccl_fees">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td bgcolor="#FFFFFF" width="20%">OBC(NCL)
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_obcncl" runat="server" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_obcncl_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_obcncl_post" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_obcncl_post">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_obcncl_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_obcncl_relaxation" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_obcncl_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_obcnclmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_obcnclmarks">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                alt="" />
                                            <asp:TextBox ID="txt_obcncl_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_obcncl_fees" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_obcncl_fees">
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
                                            <asp:TextBox ID="txt_sc_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_sc_relaxation" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_sc_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_scmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_scmarks">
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
                                            <asp:TextBox ID="txt_st_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_st_relaxation" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_st_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_stmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_stmarks">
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
                                    <%------%>
                                        <tr>
                                        <td bgcolor="#FFFFFF" width="20%">EWS
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_EWS" runat="server" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_EWS_Post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_EWS_Post">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_EWS_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_EWS_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_EWSmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_EWSmarks">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                alt="" />
                                            <asp:TextBox ID="txt_EWS_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_EWS_fees">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>
                                        <tr>
                                        <td bgcolor="#FFFFFF" width="20%">SEBC
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_SEBC" runat="server" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_SEBC_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_SEBC_post">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_SEBC_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_SEBC_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_SEBCmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender23" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_SEBCmarks">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                alt="" />
                                            <asp:TextBox ID="txt_SEBC_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender24" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_SEBC_fees">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                    </tr>

                                    <%------%>

                                    <tr>
                                        <td bgcolor="#FFFFFF" width="20%">VH
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_vh" runat="server" OnCheckedChanged="chk_PhyCat_CheckedChanged"
                                                AutoPostBack="true" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_vh" runat="server" class="width50" MaxLength="6" Text="0" OnTextChanged="txt_PhyCat_OnTextChanged"
                                                AutoPostBack="true"></asp:TextBox>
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
                                        <td bgcolor="#FFFFFF">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td bgcolor="#FFFFFF" width="20%">HH
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_hh" runat="server" OnCheckedChanged="chk_PhyCat_CheckedChanged"
                                                AutoPostBack="true" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_hh" runat="server" class="width50" MaxLength="6" Text="0" OnTextChanged="txt_PhyCat_OnTextChanged"
                                                AutoPostBack="true"></asp:TextBox>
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
                                        <td bgcolor="#FFFFFF">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td bgcolor="#FFFFFF" width="20%">OH
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_oh" runat="server" OnCheckedChanged="chk_PhyCat_CheckedChanged"
                                                AutoPostBack="true" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_oh" runat="server" class="width50" MaxLength="6" Text="0" OnTextChanged="txt_PhyCat_OnTextChanged"
                                                AutoPostBack="true"></asp:TextBox>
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
                                            <asp:TextBox ID="txt_phy_dis_relaxation" runat="server" class="width50" Text="0"
                                                MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_phy_dis_relaxation" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_phy_dis_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_phydismarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_phydismarks">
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
                                    <tr style="display: none;">
                                        <td bgcolor="#FFFFFF" width="20%">AFC
                                        </td>
                                        <td bgcolor="#FFFFFF" align="center">
                                            <asp:CheckBox ID="chk_afc" runat="server" name="chk_category" />
                                        </td>
                                        <td bgcolor="#FFFFFF" class="post">
                                            <asp:TextBox ID="txt_afc_post" runat="server" MaxLength="3" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_afc_post" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_afc_post">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_afc_relaxation" runat="server" class="width50" Text="0" MaxLength="2"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_afc_relaxation" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_afc_relaxation">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <asp:TextBox ID="txt_afcmarks" runat="server" MaxLength="2" class="width50" Text="0"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" TargetControlID="txt_afcmarks">
                                            </cc1:FilteredTextBoxExtender>
                                        </td>
                                        <td bgcolor="#FFFFFF">
                                            <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                                alt="" />
                                            <asp:TextBox ID="txt_afc_fees" runat="server" class="width130" Text="0" MaxLength="5"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="fte_txt_afc_fees" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txt_afc_fees">
                                            </cc1:FilteredTextBoxExtender>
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
                        <td width="100%" valign="top">प्रभाग की आवश्यकता / Requirement for Division<span class="star">*</span><br />
                            <br />
                            <asp:GridView ID="gvDivision" CssClass="goodtable" CellPadding="10" Width="100%" runat="server" AutoGenerateColumns="False">
                                <Columns>
                                    <asp:TemplateField HeaderText="विभाजन / Division">
                                        <HeaderStyle Width="80%" />
                                        <ItemStyle Width="80%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblDivision" runat="server" Text='<%#Eval("Trade_Name") %>'></asp:Label>
                                            <asp:Label ID="lblDivisionId" runat="server" Text='<%# Eval("Trade_Id") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="पोस्ट की संख्या / No. of Post">
                                        <HeaderStyle Width="20%" />
                                        <ItemStyle Width="20%" />
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtDivisionPosts" runat="server" Text="0" Width="160px" MaxLength="3">
                                            </asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ControlToValidate="txtDivisionPosts"
                                                ErrorMessage="Please Enter Division Posts" Display="Dynamic"
                                                SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                                            <cc1:FilteredTextBoxExtender ID="fte_txtDivisionPosts" runat="server" FilterMode="ValidChars"
                                                FilterType="Numbers" Enabled="true" TargetControlID="txtDivisionPosts">
                                            </cc1:FilteredTextBoxExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td height="20" bgcolor="#ffffff">&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td>&nbsp;
                                    </td>
                                </tr>
                                <tr>
                                    <td>आयु दिनांक तक माना जाएगा / Age to be reckoned as on <span class="star">*</span>
                                        <asp:TextBox ID="txt_age_limit_on" runat="server" placeholder="DD/MM/YYYY" class="width130"></asp:TextBox><span
                                            class="smltxt"> </span>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_age_limit_on"
                                            ErrorMessage="Please Select Age limit as on date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_age_limit_on"
                                            ErrorMessage="Age reckoned Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RegularExpressionValidator>
                                    </td>
                                    <td>न्यूनतम आयु सीमा / Lower Age limit <span class="star">*</span>
                                        <asp:TextBox ID="txt_age_min" runat="server" class="width30 centerall" Text="18"
                                            MaxLength="2"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txt_age_min"
                                            ErrorMessage="Please Enter Minimum age limit on date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txt_age_min">
                                        </cc1:FilteredTextBoxExtender>
                                        <asp:CompareValidator ID="CompareValidator2" runat="server" ControlToCompare="txt_age_on"
                                            ControlToValidate="txt_age_min" ErrorMessage="Valid mininum & maximum age" Operator="LessThanEqual">*</asp:CompareValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10"></td>
                                </tr>
                                <tr>
                                    <td>अधिकतम आयु सीमा (छुट से पुर्व) / Upper Age limit (before relaxation) <span class="star">*</span>
                                        <asp:TextBox ID="txt_age_on" runat="server" class="width30 centerall" MaxLength="2"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfdAgelimit" runat="server" ControlToValidate="txt_age_on"
                                            ErrorMessage="Please Enter Maximum age limit on date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="rfdAge" runat="server" FilterMode="ValidChars" FilterType="Numbers"
                                            Enabled="true" TargetControlID="txt_age_on">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                    <td>अधिकतम आयु सीमा (छुट के पश्चात) / Upper Age limit after Age relaxation <span class="star">*</span>
                                        <asp:TextBox ID="txtUpperAgelimit" runat="server" class="width30 centerall" MaxLength="2"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtUpperAgelimit"
                                            ErrorMessage="Please Enter Minimum age limit on date" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterMode="ValidChars"
                                            FilterType="Numbers" Enabled="true" TargetControlID="txtUpperAgelimit">
                                        </cc1:FilteredTextBoxExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td height="10">&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table width="100%">
                                <tr>
                                    <td align="left" valign="top">अन्य जानकारी / Other Information
                                                        <asp:TextBox ID="txt_post_other_info" runat="server" TextMode="MultiLine" class="width460"
                                                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="60" Rows="5"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
        <h2 data-id="education-qualifiction" class="accordian-heading">शैक्षिक योग्यता / Educational Qualification</h2>
        <div id="education-qualifiction" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td>अनिवार्य योग्यता हो तो चयन करे / Select if Mandatory Qualification
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isEight" runat="server" Text="आठ / VIII" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isSSC" runat="server" Text="प्राथमिक शिक्षा / SSC" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isITI" runat="server" Text="आईटीआई / I.T.I" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isgraduate" runat="server" Text="स्नातक या डिप्लोमा / Graduate or Diploma" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isInstructor" runat="server" Text="प्रशिक्षक अनुबंध पर / Instructors On-contract" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isExcellence" runat="server" Text="उत्कृष्टता केंद्र / Centre of Excellence " Visible="false" />
                        <br />
                        <br />
                    </td>
                </tr>
                <tr>
                    <td valign="top" id="td_Education" runat="server">
                        <strong>शिक्षा / Educations</strong><span class="star">*</span><br />
                        <br />
                        <asp:GridView ID="gvEducation" Width="100%" CssClass="goodtable" runat="server" AutoGenerateColumns="False"
                            OnRowDataBound="gvEducation_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="शिक्षा / Education">
                                    <HeaderStyle Width="25%" />
                                    <ItemStyle Width="25%" />
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_Education" runat="server" Text='<%# Eval("Education_name") %>' AutoPostBack="True"
                                            OnCheckedChanged="chk_Education_CheckedChanged"/>
                                        <asp:Label ID="lbl_Education_id" runat="server" Text='<%# Eval("Education_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="विशिष्ठता / Trade">
                                    <HeaderStyle Width="25%" />
                                    <ItemTemplate>
                                        <asp:CheckBoxList ID="chklist_Trade" runat="server" Visible="false">
                                        </asp:CheckBoxList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मोड / Mode">
                                    <HeaderStyle Width="30%" />
                                    <ItemTemplate>
                                        <asp:CheckBoxList ID="chklistMode" runat="server" Visible="false">
                                        </asp:CheckBoxList>
                                    </ItemTemplate>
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
                        <asp:TextBox ID="txt_edu_other_info" runat="server" TextMode="MultiLine" class="width460"
                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
        <h2 data-id="test-center" class="accordian-heading">परीक्षा केंद्र / Test Centers</h2>
        <div id="test-center" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td valign="top">
                        <strong>परीक्षा केंद्र / Test Center</strong>
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top">
                        <asp:GridView ID="gvTest_center" CssClass="goodtable" CellPadding="10" Width="100%" runat="server" AutoGenerateColumns="False">
                            <Columns>
                                <asp:TemplateField HeaderText="Test Center City">
                                    <HeaderStyle Width="40%" HorizontalAlign="Left" />
                                    <ItemStyle Width="40%" />
                                    <HeaderTemplate>
                                        Test Center City
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_test_center" runat="server" Text='<%# Eval("TestCenter_Name") %>' />
                                        <asp:Label ID="lbl_test_center_id" runat="server" Text='<%# Eval("TestCenter_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <h2 data-id="job-desc" class="accordian-heading">कार्य विवरण / Job Description</h2>
        <div id="job-desc" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="10" class="goodtable">
                <tr>
                    <td width="30%" align="right" valign="top">वेतन / Stipend
                                        <br />
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:TextBox ID="txt_Stipend" runat="server" MaxLength="20" class="width460"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">कार्य विवरण / Job Description
                                        <br />
                        <p style="color: #cc1919">
                            (Enter information such as probation period/Description of duties/Pay and allowances/Leave)
                        </p>
                        <span class="star">*</span>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:TextBox ID="txt_job_description" runat="server" TextMode="MultiLine" class="width460"
                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="990"
                            Width="95%"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txt_job_description"
                            ErrorMessage="Please Enter job description" Display="Dynamic" SetFocusOnError="true" ValidationGroup="Preview">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">कार्य निर्देश  / Job Instructions
                    </td>
                    <td width="70%" align="left" valign="top">
                        <FCKeditorV2:FCKeditor ID="txtJobInstructions" runat="server" BasePath="../../control/fckeditor/"
                            Height="300px" SkinPath="skins/office2007/" Width="96.5%">
                        </FCKeditorV2:FCKeditor>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">कैसे आवेदन करे/सामान्य सूचना / How to apply/General information
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:TextBox ID="txt_job_other_info" runat="server" TextMode="MultiLine" class="width460"
                            onKeyUp="TextBoxMaxLength1(this, '', 1990)" cols="45" Rows="5" MaxLength="1990"
                            Width="95%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">
                        <span>दस्तावेज़  / Documents</span><span class="star">*</span>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" Width="95%"
                            CellPadding="5">
                            <Columns>
                                <asp:TemplateField HeaderText="#">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                        <asp:Label ID="lbl_document_Id" Text='<%# Eval("Document_Id") %>' Visible="false" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Document Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_document_name" Text='<%# Eval("Document_Name") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Left" Width="95%" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <%--Dynamic Field--%>
                <tr style="display: none;">
                    <td width="30%" align="right" valign="top">
                        <asp:Label ID="lblNumbsersField" runat="server">आप अधिकतम पाँच फिल्ड बना सकते है / You Can Create Maximum Five Field</asp:Label>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:TextBox ID="txtNumbsersField" runat="server" MaxLength="2" />
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" FilterMode="ValidChars"
                            FilterType="Numbers" Enabled="true" TargetControlID="txtNumbsersField">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td width="30%" align="right" valign="top"></td>
                    <td width="70%" align="left" valign="top">
                        <asp:Button ID="btnGenerateRowField" runat="server" OnClick="GenerateRowsField" Text="Generate Rows Fields"
                            ValidationGroup="Field" />
                    </td>
                </tr>
                <tr style="display: none;">
                    <td width="30%" align="right" valign="top">
                        <asp:Label ID="lblgvDynamicField" runat="server" Visible="false"> Dynamic Field</asp:Label>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <div class="tablewrap">
                            <asp:GridView ID="gvDynamicField" runat="server" AutoGenerateColumns="false" class="classic-table">
                                <Columns>
                                    <asp:TemplateField HeaderText="English">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtTitleEnglish" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Hindi">
                                        <ItemTemplate>
                                            <FCKeditorV2:FCKeditor ID="txtTitleHindi" runat="server" BasePath="../../control/fckeditor/"
                                                SkinPath="skins/office2007/" FontNames="Aadrisfo">
                                            </FCKeditorV2:FCKeditor>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr style="display: none;">
                    <td width="30%" align="right" valign="top">
                        <asp:Label ID="lblGvBindDynamic" runat="server" Visible="false">Dynamic Field</asp:Label>
                        &nbsp; &nbsp;
                    </td>
                    <td width="70%" align="left" valign="top">
                        <div class="tablewrap">
                            <asp:GridView ID="GvBindDynamic" runat="server" AutoGenerateColumns="false" Visible="false"
                                Width="95%" class="classic-table">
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
                                                <asp:TextBox ID="txtDynamic_Hindi" Text='<%#Eval("Dynamic_Hindi") %>' runat="server"
                                                    Enabled="false"></asp:TextBox>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remove" Visible="true">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Dynamic_id") %>'
                                                ImageUrl="../images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this Field?')"
                                                OnClick="imgbtndeleteDynamicField_Click" ToolTip="Delete" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <%--End Dynamic Field--%>
                <%--Dynamic Document--%>
                <tr>
                    <td width="30%" align="right" valign="top">
                        <asp:Label ID="lblNumbsers" runat="server"> आवश्यकता के अनुसार दस्तावेज़ की संख्या एंटर  करे / Enter Numbers of documents you want </asp:Label>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:TextBox ID="txtNumbsers" runat="server" MaxLength="2" />
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" FilterMode="ValidChars"
                            FilterType="Numbers" Enabled="true" TargetControlID="txtNumbsers">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td align="right" valign="top"></td>
                    <td align="left" valign="top">
                        <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows"
                            ValidationGroup="Document" />
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">
                        <asp:Label ID="lblgvInternalDocument" runat="server" Visible="false">Internal Documents</asp:Label>
                    </td>
                    <td width="70%">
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
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Files with multiple dots are not allowed!"
                                                ValidationGroup="Preview" ValidationExpression="^[^.]+([.]doc|[.]DOC|[.]docx|[.]DOCX|[.]|[.]PDF|[.]pdf)$" ControlToValidate="fuTitleFile"></asp:RegularExpressionValidator>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">
                        <asp:Label ID="lblGvBindDocuments" runat="server" Visible="false">Internal Documents</asp:Label>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <div class="tablewrap">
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
                                                <a id="anc_Document_PDF" runat="server" target="_blank" href='<%# "~/writereaddata/Job_Post/" + Eval("Internal_Documents_PDF") %>'>
                                                    <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Internal_Documents_PDF") %>'
                                                        Enabled="false"></asp:Label>
                                                </a>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remove">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Internal_Documents_id") %>'
                                                ImageUrl="../images/delete.png" OnClientClick="javascript:return confirm('Are you sure you want to remove this Document?')"
                                                OnClick="imgbtndelete_Click" ToolTip="Delete" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <%--End Dynamic Document--%>
                <tr>
                    <td align="right" valign="top">विज्ञापन अपलोड करे / Upload Advertisement<span class="star">*</span>
                    </td>
                    <td align="left" valign="top">
                        <asp:FileUpload ID="FileUpload1" onChange="return validatefile(this);" runat="server" />
                        <asp:ImageButton ID="lbtn_remove" runat="server" ImageUrl="../images/delete.png"
                            OnClientClick="javascript:return confirm('Are you sure you want to remove this File?')"
                            OnClick="lbtn_remove_Click" ToolTip="Dlelete" Visible="false" />
                        <a id="anc_FileUpload1" runat="server" target="_blank">
                            <asp:Label ID="lbl_FileUpload1" runat="server" Visible="false"></asp:Label>
                        </a>
                        <br />
                        <asp:RequiredFieldValidator ID="rfv_FileUpload1" runat="server" ControlToValidate="FileUpload1"
                            Display="Dynamic" SetFocusOnError="true" ErrorMessage="Please Upload Advertisement file" ValidationGroup="Preview"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Files with multiple dots are not allowed!"
                            ValidationGroup="Preview" ValidationExpression="^[^.]+([.]PDF|[.]pdf)$" ControlToValidate="FileUpload1"></asp:RegularExpressionValidator>
                        <br />
                        <span style="color: #cc1919">Files of max 4 MB PDF allowed</span>
                    </td>
                </tr>
            </table>
        </div>
        <div align="center" class="submit-button-wrap">
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                ShowSummary="false" HeaderText="Below fields are mandatory to process your application" ValidationGroup="Preview" />
            <%--<asp:Button ID="btn_Submit" runat="server" Text="प्रिव्यू जॉब पोस्ट / Preview Job Post" class="button"
                            OnClick="btn_Submit_Click" />--%>
            <asp:Button ID="btnPreview" runat="server" Text="प्रिव्यू जॉब पोस्ट / Preview Job Post" class="button"
                OnClick="btn_Preview_Click" ValidationGroup="Preview" />
        </div>
    </div>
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
            if ($('input[id$=hf_Course]').val() != 'NA') {
                if ($('input[id$=hf_Course]').val() == '0') { $('.accordian-wrapper > h2.accordian-heading:eq(0)').click(); }
                else if ($('input[id$=hf_Course]').val() == '1') { $('.accordian-wrapper > h2.accordian-heading:eq(1)').click(); }
                else if ($('input[id$=hf_Course]').val() == '2') { $('.accordian-wrapper > h2.accordian-heading:eq(2)').click(); }
                else if ($('input[id$=hf_Course]').val() == '3') { $('.accordian-wrapper > h2.accordian-heading:eq(3)').click(); }
                else if ($('input[id$=hf_Course]').val() == '4') { $('.accordian-wrapper > h2.accordian-heading:eq(4)').click(); }
            }
            else {
                $('.accordian-wrapper > h2.accordian-heading:eq(0)').click();
            }
        });
    </script>
</asp:Content>
