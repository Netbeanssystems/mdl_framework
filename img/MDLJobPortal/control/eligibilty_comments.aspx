<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" CodeFile="eligibilty_comments.aspx.cs" Inherits="MDLJobPortal2016_control_eligibilty_comments" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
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
    <style type="text/css">
        .ajax__calendar {
            z-index: 9999000 !important;
        }
    </style>
    <style type="text/css">
        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 350px;
            height: 300px;
        }
    </style>

    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                पात्रता टिप्पणी / Eligibility Comments
            </div>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:HiddenField ID="hf_chk1" runat="server" />
                <asp:HiddenField ID="hf_chk" runat="server" />
                <asp:HiddenField ID="hf_id" runat="server" />
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">फ़िल्टर / Filter</h2>
                <div class="accordian-content" id="filter_details" runat="server">
                    <table width="100%">
                        <tr>
                            <td valign="top">
                                <strong>योग्यता के अनुसार फिल्टर / Filter By Status:</strong><br />
                                <br />
                                <asp:DropDownList ID="ddlsearchbyAcceptanceStatus" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Rejected Candidate"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Accepted Candidate"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Shortlisted Candidate For Written Test"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Shortlisted Candidate For Personal Interview"></asp:ListItem>
                                    <asp:ListItem Value="5" Text="Physical Disability Candidate"></asp:ListItem>
                                    <asp:ListItem Value="6" Text="Male Candidate"></asp:ListItem>
                                    <asp:ListItem Value="7" Text="Female Candidate"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <strong>श्रेणी के अनुसार फिल्टर / Filter By Category:</strong><br />
                                <br />
                                <asp:DropDownList ID="ddlcategory" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                    <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                    <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                    <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <strong>तिथि से / From Date:</strong><br />
                                <br />
                                <asp:TextBox ID="txtFrom_date" runat="server" Width="92%"></asp:TextBox>
                                <br />
                                <span class="smltxt">(DD/MM/YYYY)</span>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txtFrom_date"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ValidationGroup="search" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtFrom_date"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                            </td>
                            <td valign="top">
                                <strong>तिथि तक / To Date: </strong>
                                <br />
                                <br />
                                <asp:TextBox ID="txtTo_date" runat="server" Width="92%"></asp:TextBox>
                                <br />
                                <span class="smltxt">(DD/MM/YYYY)</span>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtTo_date"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ValidationGroup="search" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtTo_date"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Button ID="btn_submit" runat="server" class="button" Text="खोज / Search" ValidationGroup="search"
                                    OnClick="btn_submit_Click" />
                            </td>
                        </tr>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ValidationGroup="search" ShowSummary="false" HeaderText="Please fill data in correct format" />
                    </table>
                </div>
                <asp:Panel ID="Panel1" runat="server">
                    <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                    <div class="accordian-content" id="datetails" runat="server">
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="right" colspan="2">
                                    <strong>

                                        <asp:LinkButton ID="lbtnback" runat="server" class="jobdiscription" OnClick="lbtnback_Click">वापस / Back To Job List</asp:LinkButton>
                                    </strong>
                                </td>
                            </tr>
                            <tr>
                                <td width="24%" valign="top">&nbsp; &nbsp;
                                    <asp:Button ID="btn_Final_reject" runat="server" CausesValidation="false" class="button-sub marTop0"
                                        Text="Reject" OnClick="btn_Final_reject_Click" />
                                </td>
                                <td width="24%" valign="top" style="display:none">&nbsp; &nbsp;
                                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                                        Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                                </td>
                         
                                <td align="right" width="15%" valign="middle">
                                    <span class="download" id="spn_downloadExcel" runat="server">
                                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <asp:GridView ID="gd_job_response_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table" PageSize="100"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_job_response_list_RowDataBound"
                            OnRowCommand="gd_job_response_list_RowCommand" AllowSorting="True">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" />
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("IsCompleted") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र. सं. / Sr.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग | Name / Registration No. / Category / Gender">
                                    <ItemTemplate>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>' Visible="false"></asp:Label>
                                        </a>/
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                        /
                                        <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                        /<asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="25%" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मा. सं. की संवीक्षा टिप्पणिया / HR Scrutiny Comments">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHrScrutinyComments" runat="server" Text='<%#Eval("comment") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मा.सं./प्रशासन द्वारा तकनीकी संवीक्षा टिप्पणिया / Technical Scrutiny Comments By HR/Admin">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTechnicalScrutinyComments" runat="server" Text='<%#Eval("technical_comment") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="मा.सं. प्रशासन द्वारा मानक टिप्पणिया / Standard Comments By HR/Admin">
                                    <ItemTemplate>
                                        <asp:Label ID="lblstdComment_name" runat="server" Text='<%#Eval("stdComment_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="तकनीकी पैनल की तहत/अंतगर्त तकनीकी संवीक्षा टिप्पणिया / TechnicalScrutinyComments By Technical Panal">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltechComment" runat="server" Text='<%#Eval("techComment") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="तकनीकी पैनल के अंतर्गत मानक टिप्पणियाँ  / Standard Comments By Tech Panal">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltechStandard_comment" runat="server" Text='<%#Eval("techStandard_comment") %>'></asp:Label>
                                        <asp:Label ID="lblTechStandardText" runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Reject Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Final_reject_sts" runat="server" Text='<%#Eval("Final_reject_sts") %>'></asp:Label>
                                        <asp:Label ID="lbl_Final_reject_date" runat="server" Text='<%#Eval("Final_reject_date") %>' Visible="false"></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Reject Candidate">
                                    <ItemTemplate>
                                        <asp:Button ID="btn_rejectCandidate" runat="server" CommandArgument='<%#Eval("reg_Id") %>' OnClick="btn_rejectCandidate_Click" class="button" Text="Reject" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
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

                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top" width="26%">&nbsp; &nbsp;
                                    <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub" Visible="false"
                                        Text="Delete" OnClick="btn_delete_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>

