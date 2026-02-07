<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    AutoEventWireup="true" CodeFile="shortlist_forPI.aspx.cs" Inherits="MDLJobPortal2016_control_shortlist_forPI" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script language="javascript" type="text/javascript">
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
    <div class="title-grid">
    व्यक्तिगत साक्षात्कार के लिए चयनित / Shortlist for Personal Interview
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">व्यक्तिगत साक्षात्कार के लिए चयनित / Shortlist for Personal Interview</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category: </strong>

                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                            <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                            SetFocusOnError="true" Display="Dynamic" ErrorMessage="Please Select Category"
                            ForeColor="Red" InitialValue="0" ValidationGroup="Search"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>जॉब सूची / Job List : </strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            OnSelectedIndexChanged="ddlJobList_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" runat="server" ControlToValidate="ddlJobList"
                            SetFocusOnError="true" Display="Dynamic" ErrorMessage="Please Select Job" ForeColor="Red"
                            InitialValue="0" ValidationGroup="Search"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr id="tr_Excel" runat="server" visible="false">
                    <td>&nbsp;</td>
                    <td align="left">
                        <br/>
                        <asp:LinkButton ID="lbtnBriefProfile" runat="server" OnClick="lbtnBriefProfile_OnClick" Cssclass="button" Style="vertical-align:top; margin-top:3px;">Brief Profile</asp:LinkButton>
                        <asp:LinkButton ID="lbtnAssessmentSheet" runat="server" OnClick="lbtnAssessmentSheet_OnClick" Cssclass="button" Style="vertical-align:top; margin-top:3px;">Assessment Sheet</asp:LinkButton>
                         <asp:LinkButton ID="lbtnAttendanceSheet" runat="server" OnClick="lbtnAttendanceSheet_Click" Cssclass="button" Style="vertical-align:top; margin-top:3px;">Attendance Sheet</asp:LinkButton>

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
                    <td>
                        <strong>पेपर I  के लिए आवश्यक अंक / Eligibility in Paper-I Marks :</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEligibilityPaperI" onkeypress="validateKeypressAllNumber();" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtEligibilityPaperI" runat="server" ControlToValidate="txtEligibilityPaperI"
                            SetFocusOnError="true" Display="Dynamic" ErrorMessage="Please Enter Paper-I Marks"
                            ForeColor="Red" ValidationGroup="Search"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                            TargetControlID="txtEligibilityPaperI">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong> पेपर II के लिए आवश्यक अंक / Eligibility in Paper-II Marks :</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEligibilityPaperII" onkeypress="validateKeypressAllNumber();" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtEligibilityPaperII" runat="server" ControlToValidate="txtEligibilityPaperII"
                            SetFocusOnError="true" Display="Dynamic" ErrorMessage="Please Enter Paper-II Marks"
                            ForeColor="Red" ValidationGroup="Search"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers"
                            TargetControlID="txtEligibilityPaperII">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>कुल आवश्यक अंक / Eligibility in Gross Total :</strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEligibilityGrossTotal" onkeypress="validateKeypressAllNumber();" runat="server" MaxLength="3"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtEligibilityGrossTotal" runat="server" ControlToValidate="txtEligibilityGrossTotal"
                            SetFocusOnError="true" Display="Dynamic" ErrorMessage="Please Enter Gross Total Marks"
                            ForeColor="Red" ValidationGroup="Search"></asp:RequiredFieldValidator>
                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers"
                            TargetControlID="txtEligibilityGrossTotal">
                        </cc1:FilteredTextBoxExtender>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnSearch" runat="server" class="button" Text="जमा करें / Search" OnClick="btnSearch_Click"
                            ValidationGroup="Search" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr id="trcategary" runat="server" visible="false">
                    <td>
                        <asp:Button ID="btnShortlistForPI" runat="server" class="button" Text="Shortlist For PI"
                            OnClick="btnShortlistForPI_Click" />
                           <asp:Button ID="btnRejectForPI" runat="server" class="button" Text="Reject For PI"
                            OnClick="btnRejectedForPI_Click" />
                    </td>
                    <td>Search By Category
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
                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="gvShortlisted_WT_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table" PageSize="20" 
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlisted_WT_list_RowDataBound">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                        <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted" runat="server" Visible="false" Text='<%# Eval("IsCompleted")%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate>
                                       <asp:Label ID="lblSr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                                         <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग |  Name / Registration No. / Category / Gender" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                        </a>/
                                         <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>/
                                         <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>/
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="ईमेल आईडी / Email ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Email_ID" runat="server" Text='<%#Eval("primary_email") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Written Test Paper-I Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperI_marks" runat="server" Text='<%#Eval("wt_paper1_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Written Test Paper-II Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_paperII_marks" runat="server" Text='<%#Eval("wt_paper2_marks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Written Test Gross Total Marks">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_wt_grosstotal_marks" runat="server" Text='<%#Eval("wt_gross_total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="व्यक्तिगत साक्षात्कार के लिए चयनित / Shortlisted PI">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_ShortlistedPI" runat="server" Text='<%#Eval("sh_PI") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PI Date & Time">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPI_date" runat="server" Text='<%#Eval("PI_date") %>'></asp:Label><br />
                                        <asp:Label ID="lblPI_time" runat="server" Text='<%#Eval("PI_time") %>'></asp:Label><br />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="PI Venue">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPI_City" runat="server" Text='<%#Eval("PI_City") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_venue" runat="server" Text='<%#Eval("PI_venue") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_street1" runat="server" Text='<%#Eval("PI_street1") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                         <table id="tblPaging" runat="server" visible="false" width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top" width="30%">
                                <br />
                                <br />
                            </td>
                            <td align="right" valign="middle">
                                <div class="table_pagination">
                                    <table border="0" cellspacing="0" cellpadding="0">
                                        <tr>
                                            <td>
                                                <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                                    OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                                <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                                    OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton>
                                            </td>
                                            <td>
                                                <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                    OnItemDataBound="dlPaging_ItemDataBound">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                            CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                    OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                    OnClick="lbtnLast_Click">Last</asp:LinkButton>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>
