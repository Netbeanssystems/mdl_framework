<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="Search.aspx.cs" Inherits="control_Search" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemainsearch" runat="server">
        <ContentTemplate>
            <div class="title-grid">Search Candidate</div>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:HiddenField ID="hf_id" runat="server" />
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <asp:Panel ID="panel1" runat="server">
                    <h2 data-id="basic-info" class="accordian-heading">Search</h2>
                    <div class="accordian-content" id="Fieldset1" runat="server">
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td width="45%" valign="top">
                                    <strong>Search Candidates By</strong> <span class="star">*</span><br />
                                    <br />
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="ddlsearchby" runat="server" InitialValue="Select" ValidationGroup="a" Width="98%" Style="padding: 4px; height: auto;">
                                                <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                                <asp:ListItem Value="Applicant Name" Text="Applicant Name"></asp:ListItem>
                                                <asp:ListItem Value="Registration Number" Text="Registration Number"></asp:ListItem>
                                                <asp:ListItem Value="Email-Id" Text="Email-Id"></asp:ListItem>
                                                <asp:ListItem Value="Candidate Category" Text="Candidate Category"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvddlsearchby" runat="server" ControlToValidate="ddlsearchby" ValidationGroup="a"
                                                Display="Dynamic" InitialValue="Select" ErrorMessage="Select Searching option">*</asp:RequiredFieldValidator>
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="ddlsearchby" EventName="SelectedIndexChanged" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </td>
                                <td width="45%" align="left" valign="top">
                                    <strong>Enter Details</strong> <span class="star">*</span><br />
                                    <br />
                                    <asp:TextBox ID="txt_search" runat="server" MaxLength="50" class="width460" Width="97%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="a" ControlToValidate="txt_search" ErrorMessage="Please enter candidate detail">*</asp:RequiredFieldValidator>
                                </td>
                                <td align="left" valign="middle" width="10%">
                                    <asp:Button ID="btn_submit" class="button" runat="server" Text="Search" ValidationGroup="a" OnClick="btn_submit_Click" Style="margin-top: 13px;" />
                                    <asp:HiddenField ID="hf_search_id" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                </asp:Panel>
                <asp:Panel ID="panel2" runat="server">
                    <div align="center">
                        <asp:Label ID="Label1" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                        <br />
                        <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                    </div>
                    <h2 data-id="basic-info" class="accordian-heading">List</h2>
                    <div class="accordian-content" id="Fieldset2" runat="server">
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td>
                                    <asp:Button ID="btn_pdf" runat="server" class="button-sub" OnClick="btn_pdf_Click" Style="float: left;" Text="Save as PDF" /></td>
                                <td align="right">
                                    <strong>Email Template:</strong>

                                    <asp:DropDownList ID="ddl_email_template" runat="server">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator_email_template" runat="server" ControlToValidate="ddl_email_template"
                                        ErrorMessage="Select Email Template" InitialValue="0" ValidationGroup="email_template">*</asp:RequiredFieldValidator>&nbsp;&nbsp;&nbsp;
                                        <asp:Button ID="btn_email_template" Text="Submit" runat="server" ValidationGroup="email_template"
                                            class="button-sub" OnClick="btn_email_template_Click" />
                                </td>
                            </tr>
                        </table>
                        <asp:GridView ID="gd_search_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_search_list_RowCommand"
                            OnRowDataBound="gd_search_list_RowDataBound" AllowSorting="True" OnSorting="gd_search_list_Sorting">
                            <Columns>
                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="id" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Candidate Full Name" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbl_search_name" runat="server" Text='<%#Eval("Candidate_full_name") %>'
                                            CommandArgument='<%#Eval("Id") %>' CommandName="View"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Registration Number" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_reg_no" runat="server" Text='<%#Eval("Job_apply_id") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Job Title" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_job_title" runat="server" Text='<%#Eval("Job_Title") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    SortExpression="Candidate_category">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_can_category" runat="server" Text='<%#Eval("Candidate_category") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gender" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("Candidate_gender") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email-Id" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Email_id" runat="server" Text='<%#Eval("Com_email") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email-Validation" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Validate" runat="server" Text='<%#Eval("Validate") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="dob" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldob" runat="server" Text='<%# Eval("Candidatedob")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Accept/Reject" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_reject_sts" runat="server" Visible="false" Text='<%#Eval("IsReject") %>'></asp:Label>
                                        <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/icon_deactive.png"
                                            CommandArgument='<%#Eval("Id") %>' CommandName="Action" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td>
                                    <asp:Button ID="btn_pdf1" Text="Save as PDF" runat="server" class="button-sub" Style="float: left;"
                                        OnClick="btn_pdf_Click" />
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
                    </div>
                </asp:Panel>
            </div>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

