<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Apprentice_FinalShortlistCandidate.aspx.cs" Inherits="MDLApprentice_control_Apprentice_FinalShortlistCandidate" %>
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
        }
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="title-grid">
        अंतिम चयन/ Final Shortlist
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">अंतिम चयन/ Final Shortlist</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top">
                        <strong>जॉब सूची / Job List </strong><span class="star">*</span>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" runat="server" ControlToValidate="ddlJobList"
                            ErrorMessage="Please Select Job Title" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr id="tr_Excel" runat="server" visible="false">
                    <td colspan="2" align="right"></td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2"></td>
                </tr>
                <tr>
                    <td>
                        <strong>लिखित परीक्षा मे प्राप्त अंक / Written Test Marks </strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtWrittenTestPaperIMarks" runat="server" MaxLength="3"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                            TargetControlID="txtWrittenTestPaperIMarks">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>मेडिकल परीक्षा के अंक / Medical Exam Marks</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtMedicalExamMarks" runat="server" MaxLength="3"></asp:TextBox>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers"
                            TargetControlID="txtMedicalExamMarks">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td><strong>Search By Category</strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlUserCategary" runat="server" Width="165px">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            <asp:ListItem Value="General" Text="General"></asp:ListItem>
                            <asp:ListItem Value="OBC(CL)" Text="OBC(CL)"></asp:ListItem>
                            <asp:ListItem Value="OBC(NCL)" Text="OBC(NCL)"></asp:ListItem>
                            <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                            <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                            <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                            <asp:ListItem Value="SEBC" Text="SEBC"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td><strong>Search By Shortlist</strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlShortlist" runat="server" Width="165px">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Shortlisted"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Not Shortlisted"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Rejected by Admin"></asp:ListItem>
                            <asp:ListItem Value="4" Text="ALL"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btnManual" runat="server" class="button" Text="Search" OnClick="btnManual_Click"
                            ValidationGroup="Manual" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
            </table>
            <hr />

            <table width="100%" class="whitetable" id="trcategary" runat="server" visible="false">
                <tr>
                    <td>
                        <asp:Button ID="btnShortlistForFinal" runat="server" class="button" Text="अंतिम चयन करे / Final Shortlist"
                            OnClick="btnShortlistForFinal_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnRejectForFinal" runat="server" class="button" Text="अंतिम अस्वीकार करे / Final Reject"
                            OnClick="btnRejectForFinal_Click" />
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
                        <asp:GridView ID="gvShortlisted" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlisted_RowDataBound" Visible="false">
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
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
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
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग |  Name / Registration No. / Category / Gender">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>' Visible="false"></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank" class="button"></a>
                                        <br />
                                        /<asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                        /<asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                        /<asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="लिखित परीक्षा मे प्राप्त अंक / Written Test Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperImarks" runat="server" Text='<%#Eval("wt_paper1_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मेडिकल परीक्षा के अंक / Medical Exam Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_MedicalExamMark" runat="server" Text='<%#Eval("MedicalExamMark") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मेडिकल परीक्षा की स्थिति / Medical Exam Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_MedicalExamSts" runat="server" Text='<%#Eval("MedicalExamSts") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="दस्तावेज़ सत्यापन की स्थिति / Document Verification status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Document_Verification_sts" runat="server" Text='<%#Eval("Document_Verification_sts") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="Trade Allocated">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Trade_sts" runat="server" Text='<%#Eval("Trade_sts") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_TradeName" runat="server" Text='<%#Eval("TradeName") %>'></asp:Label>
                                        
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="अंतिम शॉर्टलिस्ट स्थिति / Final shortlist status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_sh_final" runat="server" Text='<%#Eval("sh_final") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_ShortlistedForFinal" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="13%" />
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


