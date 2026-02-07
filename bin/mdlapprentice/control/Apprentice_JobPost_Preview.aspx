<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Apprentice_JobPost_Preview.aspx.cs" Inherits="MDLApprentice_control_Apprentice_JobPost_Preview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="title-grid">
        जॉब पोस्ट पूर्वावलोकन / Job Post Preview
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">मूल सूचना / Basic Information</h2>
        <div id="basic-info" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td width="50%" valign="top">जॉब खुलने तिथि / Date of Job Opening : <strong>
                        <asp:Label ID="lbl_job_post_date" runat="server" CssClass="width130" Width="45%"></asp:Label></strong>
                    </td>
                    <td width="50%" valign="top">जॉब बंद होने की अंतिम तिथि / Date of Job Closing : <strong>
                        <asp:Label ID="lbl_last_date_apply" runat="server" CssClass="width130" Width="45%"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td width="50%" valign="middle">जॉब पोस्ट का समय / Time of Job Post (24 Hr) : <strong>
                        <asp:Label ID="lbl_job_post_date_time" runat="server" Width="70px"></asp:Label></strong>
                    </td>
                    <td width="50%" valign="middle">जॉब समाप्ति का समय / Time of Job Closing (24 Hr) : <strong>
                        <asp:Label ID="lbl_last_date_apply_time" runat="server" Width="70px"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
            </table>
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td width="30%" valign="middle">विज्ञापन संदर्भ सं / Advertisement Reference No :
                    </td>
                    <td width="70%" valign="top"><strong>
                        <asp:Label ID="lbl_advertisement_no" runat="server" CssClass="width460"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="middle">समूह का नाम / Name of Group :
                    </td>
                    <td valign="top"><strong>
                        <asp:Label ID="lbl_GroupId" runat="server" CssClass="width460" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_GroupName" runat="server" CssClass="width460"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="top">पद का नाम / Name of Post :
                    </td>
                    <td valign="top"><strong>
                        <asp:Label ID="lbl_job_title" runat="server" CssClass="width460"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="top">पद का नाम (हिन्दी) / Name of Post (Hindi) :
                    </td>
                    <td valign="top"><strong>
                        <asp:Label ID="lbl_job_titleHindi" runat="server" CssClass="width460"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" height="10" style="padding: 0;">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td valign="top">अपेक्षित कार्य / Job Requirement :
                    </td>
                    <td valign="top"><strong>
                        <asp:Label ID="lbl_JobRequirement" runat="server" CssClass="width460"></asp:Label></strong>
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
                    <td valign="middle" width="20%">पद की कुल संख्या / Total No. of Post :
                    </td>
                    <td valign="top" width="80%"><strong>
                        <asp:Label ID="lbl_total_post" runat="server" CssClass="width50"></asp:Label></strong>
                    </td>
                </tr>
            </table>
            <table width="100%">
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
                                        <asp:CheckBox ID="chk_general" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_general_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_general_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_generalMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_general_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td bgcolor="#FFFFFF" width="20%">OBC(CL)
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_obccl" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_obccl_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_obccl_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_obcclMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_obccl_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td bgcolor="#FFFFFF" width="20%">OBC(NCL)
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_obcncl" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_obcncl_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_obcncl_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_obcnclMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_obcncl_fees" runat="server" class="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td bgcolor="#FFFFFF" width="20%">SC
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_sc" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_sc_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_sc_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_scMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_sc_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td bgcolor="#FFFFFF" width="20%">ST
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_st" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_st_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_st_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_stMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_st_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <%------%>
                                   <tr>
                                    <td bgcolor="#FFFFFF" width="20%">EWS
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_EWS" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_EWS_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_EWS_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_EWSMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_EWS_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                   <tr>
                                    <td bgcolor="#FFFFFF" width="20%">SEBC
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_SEBC" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_SEBC_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_SEBC_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_SEBCMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_SEBC_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <%------%>
                                <tr>
                                    <td bgcolor="#FFFFFF" width="20%">VH
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_vh" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_vh" runat="server" CssClass="width50" Text="0"></asp:Label>&nbsp;A
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_vh_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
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
                                        <asp:CheckBox ID="chk_hh" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_hh" runat="server" CssClass="width50" Text="0"></asp:Label>&nbsp;B
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_hh_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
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
                                        <asp:CheckBox ID="chk_oh" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_oh" runat="server" CssClass="width50" Text="0"></asp:Label>&nbsp;C
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_oh_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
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
                                        <asp:CheckBox ID="chk_pd" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_phy_dis_post" runat="server" CssClass="width50" Text="0"></asp:Label>&nbsp;A+B+C
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_phy_dis_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_phy_disMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_phy_dis_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="display: none;">
                                    <td bgcolor="#FFFFFF" width="20%">AFC
                                    </td>
                                    <td bgcolor="#FFFFFF" align="center">
                                        <asp:CheckBox ID="chk_afc" runat="server" name="chk_category" Enabled="false" />
                                    </td>
                                    <td bgcolor="#FFFFFF" class="post">
                                        <asp:Label ID="lbl_afc_post" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_afc_relaxation" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_afcMarks" runat="server" CssClass="width50" Text="0"></asp:Label>
                                    </td>
                                    <td bgcolor="#FFFFFF">
                                        <img src="../images/indian-rupees-symbol.jpg" width="23" height="16" style="vertical-align: middle"
                                            alt="" />
                                        <asp:Label ID="lbl_afc_fees" runat="server" CssClass="width130" Text="0"></asp:Label>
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
                                        <asp:Label ID="lblDivisionPosts" runat="server" Text="0" Width="160px" MaxLength="3"></asp:Label>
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
                                <td>आयु दिनांक तक माना जाएगा / Age to be reckoned as on : <strong>
                                    <asp:Label ID="lbl_age_limit_on" runat="server" CssClass="width130"></asp:Label></strong>
                                </td>
                                <td>न्यूनतम आयु सीमा / Lower Age limit : <strong>
                                    <asp:Label ID="lbl_age_min" runat="server" CssClass="width30 centerall" Text="18"></asp:Label></strong>
                                </td>
                            </tr>
                            <tr>
                                <td height="10"></td>
                            </tr>
                            <tr>
                                <td>अधिकतम आयु सीमा (छुट से पुर्व) / Upper Age limit (before relaxation) : <strong>
                                    <asp:Label ID="lbl_age_on" runat="server" CssClass="width30 centerall"></asp:Label></strong>
                                </td>
                                <td>अधिकतम आयु सीमा (छुट के पश्चात) / Upper Age limit after Age relaxation : <strong>
                                    <asp:Label ID="lbl_UpperAgelimit" runat="server" CssClass="width30 centerall"></asp:Label></strong>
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
                                <td align="left" valign="top">अन्य जानकारी / Other Information : <strong>
                                    <asp:Label ID="lbl_post_other_info" runat="server" CssClass="width460"></asp:Label></strong>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>
        <h2 data-id="education-qualifiction" class="accordian-heading">शैक्षिक योग्यता / Educational Qualification</h2>
        <div id="education-qualifiction" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td>अनिवार्य योग्यता हो तो चयन करे / Select if Mandatory Qualification
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isEight" runat="server" Text="आठ / VIII" Visible="false" Enabled="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isSSC" runat="server" Text="प्राथमिक शिक्षा / SSC" Visible="false" Enabled="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isITI" runat="server" Text="आईटीआई / I.T.I" Visible="false" Enabled="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isgraduate" runat="server" Text="स्नातक या डिप्लोमा / Graduate or Diploma" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isInstructor" runat="server" Text="प्रशिक्षक अनुबंध पर / Instructors On-contract" Visible="false" />
                        &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="chk_isExcellence" runat="server" Text="उत्कृष्टता केंद्र / Centre of Excellence " Visible="false" />
                        <br />
                        <br />
                    </td>
                </tr>
                <tr>
                    <td valign="top" id="td_Education" runat="server">
                        <strong>शिक्षा / Educations</strong><br />
                        <br />
                        <asp:GridView ID="gvEducation" Width="100%" CssClass="goodtable" runat="server" AutoGenerateColumns="false"
                            OnRowDataBound="gvEducation_RowDataBound">
                            <Columns>
                                <asp:TemplateField HeaderText="शिक्षा / Education">
                                    <HeaderStyle Width="25%" />
                                    <ItemStyle Width="25%" />
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk_Education" runat="server" Text='<%# Eval("Education_name") %>' Enabled="false" />
                                        <asp:Label ID="lbl_Education_id" runat="server" Text='<%# Eval("Education_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="विशिष्ठता / Trade">
                                    <HeaderStyle Width="25%" />
                                    <ItemTemplate>
                                        <asp:CheckBoxList ID="chklist_Trade" runat="server" Visible="false" Enabled="false">
                                        </asp:CheckBoxList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मोड / Mode">
                                    <HeaderStyle Width="30%" />
                                    <ItemTemplate>
                                        <asp:CheckBoxList ID="chklistMode" runat="server" Visible="false" Enabled="false">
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
                        <strong>अन्य जानकारी / Other Information</strong> :
                                    <br />
                        <br />
                        <asp:Label ID="lbl_edu_other_info" runat="server" CssClass="width460"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
        <h2 data-id="test-center" class="accordian-heading">परीक्षा केंद्र / Test Centers</h2>
        <div id="test-center" class="accordian-content">
            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                <tr>
                    <td valign="top">
                        <strong>परीक्षा केंद्र / Test Center</strong> :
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
                                        <asp:CheckBox ID="chk_test_center" runat="server" Text='<%# Eval("TestCenter_Name") %>' Enabled="false" />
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
                    <td width="30%" align="right" valign="top">वेतन / Stipend :
                                        <br />
                    </td>
                    <td width="70%" align="left" valign="top"><strong>
                        <asp:Label ID="lbl_Stipend" runat="server" CssClass="width460"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">कार्य विवरण / Job Description
                                        <br />
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:Label ID="lbl_job_description" runat="server" CssClass="width460"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">कार्य निर्देश  / Job Instructions
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:Label ID="lbl_JobInstructions" runat="server" CssClass="width460"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">कैसे आवेदन करे/सामान्य सूचना / How to apply/General information
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:Label ID="lbl_job_other_info" runat="server" CssClass="width460"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="30%" align="right" valign="top">
                        <span>दस्तावेज़  / Documents</span>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" Width="95%"
                            CellPadding="5">
                            <Columns>
                                <asp:TemplateField HeaderText="#">
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" Enabled="false" />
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
                        <asp:Label ID="lblGvBindDynamic" runat="server">Dynamic Field</asp:Label>
                        &nbsp; &nbsp;
                    </td>
                    <td width="70%" align="left" valign="top">
                        <div class="tablewrap">
                            <asp:GridView ID="GvBindDynamic" runat="server" AutoGenerateColumns="false"
                                Width="95%" class="classic-table">
                                <Columns>
                                    <asp:TemplateField HeaderText="English">
                                        <ItemTemplate>
                                            <asp:Label ID="lblDynamic_id" runat="server" Text='<%#Eval("Dynamic_id") %>' Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Dynamic_English" Text='<%#Eval("Dynamic_English") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Hindi">
                                        <ItemTemplate>
                                            <div class="pdfspoorty">
                                                <asp:Label ID="lbl_Dynamic_Hindi" Text='<%#Eval("Dynamic_Hindi") %>' runat="server"></asp:Label>
                                            </div>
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
                        <asp:Label ID="lblGvBindDocuments" runat="server">Internal Documents</asp:Label>
                    </td>
                    <td width="70%" align="left" valign="top">
                        <div class="tablewrap">
                            <asp:GridView ID="GvBindDocuments" runat="server" AutoGenerateColumns="false"
                                class="classic-table">
                                <Columns>
                                    <asp:TemplateField HeaderText="Internal Document Title">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Internal_Documents_id" runat="server" Text='<%#Eval("Internal_Documents_id") %>'
                                                Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_DocumentTitle" Text='<%#Eval("Internal_Documents_Name") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Internal Documemt File">
                                        <ItemTemplate>
                                            <div class="pdfspoorty">
                                                <a id="anc_Document_PDF" runat="server" target="_blank" href='<%# "~/writereaddata/Job_Post/" + Eval("Internal_Documents_PDF") %>'>
                                                    <asp:Label ID="lbl_Document_PDF" runat="server" Text='<%#Eval("Internal_Documents_PDF") %>'></asp:Label>
                                                </a>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <%--End Dynamic Document--%>
                <tr>
                    <td align="right" valign="top">विज्ञापन अपलोड करे / Upload Advertisement
                    </td>
                    <td align="left" valign="top">
                        <a id="anc_FileUpload1" runat="server" target="_blank">
                            <asp:Label ID="lbl_FileUpload1" runat="server"></asp:Label>
                        </a>
                    </td>
                </tr>
            </table>
        </div>
        <div align="center" class="submit-button-wrap">
            <asp:Button ID="btnEdit" runat="server" Text="जॉब पोस्ट एडिट करे / Edit Job Post" class="button"
                OnClick="btnEdit_Click" ValidationGroup="Preview" />
            <asp:Button ID="btnSaveNpostlater" runat="server" Text="बाद में पोस्ट करें / Save and Post Later" class="button"
                OnClick="btnSaveNpostlater_Click" />
            <asp:Button ID="btn_Submit" runat="server" Text="जॉब पोस्ट पुष्टि करें / Confirm Job Post" class="button"
                OnClick="btn_Submit_Click" />
        </div>
    </div>
</asp:Content>

