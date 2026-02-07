<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="Duplicate_Records.aspx.cs" Inherits="control_Duplicate_Records" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
        <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            // Added as ASPX uses SPAN for checkbox

            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;

            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    //elm[i].click();

                    if (elm[i].checked != xState)
                        elm[i].click();
                    //elm[i].checked=xState;

                }
        }
    </script>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">Duplicate Record List</div>
                    <div align="center">
                        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                        <br />
                        <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                    </div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <h2 data-id="basic-info" class="accordian-heading">Search</h2>
                        <div class="accordian-content" id="Fieldset1" runat="server">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="20%" valign="middle">
                                        <strong>Enter Registration Number</strong> <span class="star">*</span>
                                    </td>
                                    <td width="70%" align="left" valign="middle">
                                        <asp:TextBox ID="txt_search" runat="server" MaxLength="50" class="width460" Width="97%"></asp:TextBox>
                                        <br />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="a" Display="Dynamic"
                                            ControlToValidate="txt_search" ErrorMessage="Please Enter Registration Number"></asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="middle" width="10%">
                                        <asp:Button ID="btn_submit" class="button" runat="server" Text="Search"
                                            ValidationGroup="a" OnClick="btn_submit_Click" />
                                        <asp:HiddenField ID="hf_search_id" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <h2 data-id="basic-info" class="accordian-heading">Search</h2>
                        <div class="accordian-content" id="datetails" runat="server">
                            <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table" BorderWidth="1px"
                                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_job_details_list_RowCommand"
                                OnRowDataBound="gd_job_details_list_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblid" runat="server" Text='<%# Eval("Id")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Job Title" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Job_title" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Registration Number" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Job_apply_id" runat="server" Text='<%#Eval("Job_apply_id") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Candidate Full Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_full_name" runat="server" Text='<%#Eval("Candidate_full_name") %>'
                                                CommandArgument='<%#Eval("Id") %>' CommandName="View"></asp:LinkButton>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Email" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Com_email" runat="server" Text='<%#Eval("Com_email") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Gender" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Candidate_gender" runat="server" Text='<%#Eval("Candidate_gender") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date of Birth" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Candidate_DOB" runat="server" Text='<%# string.Format("{0:dd/MM/yyyy}",Eval("Candidate_DOB")) %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Candidate_category" runat="server" Text='<%#Eval("Candidate_category") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Apply_sts") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Delete" runat="server" class="button-sub" CommandArgument='<%# Eval("Id")%>'
                                                CommandName="Delete1" OnClientClick="return confirm('Are you sure you want to Delete this Applicant?');">Delete</asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <AlternatingRowStyle CssClass="odd" />
                            </asp:GridView>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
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
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
