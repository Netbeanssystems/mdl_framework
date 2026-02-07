<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    AutoEventWireup="true" CodeFile="shortlist_for_final_merit_list.aspx.cs" Inherits="MDLJobPortal2016_control_shortlist_for_final_merit_list" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
        }
    </script>
    <script type="text/javascript">
        function SelectPICheckboxes1(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
            document.getElementById("<%=chkWrittenMarkApplicable.ClientID%>").checked = false;
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="title-grid">
        पिईएमई के लिए चयनित / Shortlist for PEME
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">पिईएमई के लिए चयनित / Shortlist for PEME</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category </strong><span class="star">*</span>
                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                            <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                            ErrorMessage="Please Select Category" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>जॉब सूची / Job List </strong><span class="star">*</span>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            OnSelectedIndexChanged="ddlJobList_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" runat="server" ControlToValidate="ddlJobList"
                            ErrorMessage="Please Select Job Title" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr id="tr_Excel" runat="server" visible="false">
                    <td colspan="2" align="right">
                        <asp:ImageButton ID="imgbtnShortlisted" runat="server" ToolTip="Export to Excel Shortlisted Candidate"
                            ImageUrl="~/MDLJobPortal/images/excel_icon_green.png" OnClick="imgbtnShortlisted_Click" />
                        <asp:ImageButton ID="imgbtnNotShortlisted" runat="server" ToolTip="Export to Excel Not Shortlisted Candidate"
                            ImageUrl="~/MDLJobPortal/images/excel_icon_red.png" OnClick="imgbtnNotShortlisted_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <strong>
                            <asp:CheckBox ID="chkWrittenMarkApplicable" runat="server" Text="लिखित परीक्षा मे अंक लागू / Written Test Marks Applicable"
                                OnCheckedChanged="chkWrittenMarkApplicable_CheckedChanged" AutoPostBack="true" /></strong>
                    </td>
                </tr>
                <tr id="trPaperI" runat="server" visible="false">
                    <td>
                        <strong>लिखित परीक्षा पेपर I मे प्राप्त अंक / Written Test Paper-I Marks <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtWrittenTestPaperIMarks" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtWrittenTestPaperIMarks" ValidationGroup="Manual"
                            ErrorMessage="Enter Written Test Paper-I Marks"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                            TargetControlID="txtWrittenTestPaperIMarks">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr id="trPaperII" runat="server" visible="false">
                    <td>
                        <strong>लिखित परीक्षा पेपर II मे प्राप्त अंक / Written Test Paper-II Marks <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtWrittenTestPaperIIMarks" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtWrittenTestPaperIIMarks" ValidationGroup="Manual"
                            ErrorMessage="Enter Written Test Paper-II Marks"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers"
                            TargetControlID="txtWrittenTestPaperIIMarks">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr id="trGrossTotal" runat="server" visible="false">
                    <td>
                        <strong>लिखित परीक्षा पेपर मे कुल  प्राप्त अंक / Written Test Gross Total Marks <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtWrittenTestGrossMarks" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtWrittenTestGrossMarks" ValidationGroup="Manual"
                            ErrorMessage="Enter Written Test Gross Total Marks"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                            TargetControlID="txtWrittenTestGrossMarks">
                        </cc1:FilteredTextBoxExtender>
                        &nbsp;&nbsp; <strong>Out of</strong>&nbsp;&nbsp;
                        <asp:TextBox ID="txtWrittenTestGrossOutofMarks" runat="server" MaxLength="3"></asp:TextBox>

                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtWrittenTestGrossOutofMarks" ValidationGroup="Manual"
                            ErrorMessage="Enter Total Marks"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers"
                            TargetControlID="txtWrittenTestGrossOutofMarks">
                        </cc1:FilteredTextBoxExtender>
                        <asp:CompareValidator ID="CompareValidator3" runat="server" ControlToValidate="txtWrittenTestGrossMarks"
                            ControlToCompare="txtWrittenTestGrossOutofMarks" Operator="LessThanEqual" Type="Integer"
                            ErrorMessage="The Gross Total Marks should be less than Out of Gross Total Marks"
                            SetFocusOnError="true" Display="Dynamic"></asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>व्यक्तिगत परीक्षा के लिए योग्यता अंक / Eligibility Personal Test Marks <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtPersonalTestMarks" onkeypress="validateKeypressAllNumber();" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtPersonalTestMarks" ValidationGroup="Manual"
                            ErrorMessage="Enter Eligibility Personal Test Marks"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers"
                            TargetControlID="txtPersonalTestMarks">
                        </cc1:FilteredTextBoxExtender>
                        &nbsp;&nbsp; <strong>Out of</strong>&nbsp;&nbsp;
                        <asp:TextBox ID="txtPersonalTestOutofMarks" runat="server" MaxLength="3" Text="100"
                            ReadOnly="true" Enabled="false"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers"
                            TargetControlID="txtPersonalTestOutofMarks">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnManual" runat="server" class="button" Text="मैनुअल / Manual" OnClick="btnManual_Click"
                            ValidationGroup="Manual" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
            </table>
            
            <table width="100%" class="whitetable">
                <tr id="trcategary" runat="server" visible="false">
                    <td>
                        <asp:Button ID="btnShortlistForFinal" runat="server" class="button" Text="पिईएमई के लिए चयन करे / Shortlist For PEME"
                            OnClick="btnShortlistForFinal_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnRejectForPEME" runat="server" class="button" Text="पिईएमई के लिए अस्वीकार करे / Reject For PEME"
                            OnClick="btnRejectForPEME_Click" />

                        &nbsp;&nbsp; &nbsp;&nbsp; Search By Category
                         <asp:DropDownList ID="ddlUserCategary" runat="server" OnSelectedIndexChanged="ddlUserCategary_SelectedIndexChanged"
                             AutoPostBack="True">
                             <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                             <asp:ListItem Value="General" Text="General"></asp:ListItem>
                             <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                             <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                             <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                             <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                         </asp:DropDownList>
                    </td>
                    <td>
                        <span class="download">
                            <asp:LinkButton ID="lbtnDownloadExcel" runat="server" OnClick="lbtnDownloadExcel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                    </td>
                </tr>
                <tr>
                    <td colspan="3"></td>
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="gvShortlisted_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlisted_list_RowDataBound">
                            <EmptyDataRowStyle Font-Bold="true" ForeColor="Red" />
                            <EmptyDataTemplate>
                                <div id="divgridError" runat="server" visible="true">
                                    <p id="error" class="info">
                                        <span class="info_inner">
                                            <asp:Label ID="lbl_divError" runat="server" Text="No Record Found....."></asp:Label>
                                        </span>
                                    </p>
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                        <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र.सं. / Sr.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग |  Name / Registration No. / Category / Gender">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                        </a>/
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>/
                                        <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>/
                                         <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Paper-I Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperImarks" runat="server" Text='<%#Eval("wt_paper1_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Paper-I Marks (50%)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperIPercentage" runat="server" Text='<%#Eval("wt_paper1_marksPer") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Paper-II Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperIImarks" runat="server" Text='<%#Eval("wt_paper2_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Paper-II Marks (50%)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperIIPercentage" runat="server" Text='<%#Eval("wt_paper2_marksPer") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_grossmarks" runat="server" Text='<%#Eval("wt_gross_total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gross Total Marks (50%)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_grossTotalPercentage" runat="server" Text='<%#Eval("wt_gross_marksPer") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_pi_marks" runat="server" Text='<%#Eval("PI_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PI Test Marks (15%)">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_PIPercentage" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Percentage ( WT + PI )">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_TotalMarks" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_OverallPercentage" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Shortlisted for PEME Exam">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_ShortlistedForFinal" runat="server" Text='<%#Eval("sh_final") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                        <asp:GridView ID="gvShortlistedPI" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlistedPI_RowDataBound" Visible="false">
                            <EmptyDataRowStyle Font-Bold="true" ForeColor="Red" />
                            <EmptyDataTemplate>
                                <div id="divgridError" runat="server" visible="true">
                                    <p id="error" class="info">
                                        <span class="info_inner">
                                            <asp:Label ID="lbl_divError" runat="server" Text="No Record Found....."></asp:Label>
                                        </span>
                                    </p>
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectPICheckboxes1(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                        <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या | Name / Registration No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                        </a>/<br />
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="लिंग / Gender">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="श्रेणी / Category">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पेपर I अंक / Paper-I Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperImarks" runat="server" Text='<%#Eval("wt_paper1_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पेपर II अंक / Paper-II Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperIImarks" runat="server" Text='<%#Eval("wt_paper2_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="कुल अंक / Gross Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_grossmarks" runat="server" Text='<%#Eval("wt_gross_total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पी.आई.अंक / PI Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_pi_marks" runat="server" Text='<%#Eval("PI_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="पिईएमई के लिए चयनित / Shortlisted for PEME Exam">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_ShortlistedForFinal" runat="server" Text='<%#Eval("sh_final") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
