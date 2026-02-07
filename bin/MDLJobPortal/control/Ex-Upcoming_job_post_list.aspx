<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" CodeFile="Ex-Upcoming_job_post_list.aspx.cs" Inherits="MDLJobPortal2016_control_Ex_Upcoming_job_post_list" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">
                        <br />
                        अधिकारियों का आनेवाला पद / Executive Upcoming Jobs</div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <div align="center">
                            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                            <br />
                            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                        </div>
                        <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                        <div class="accordian-content" id="datetails" runat="server">
                            <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                            &nbsp;
                            <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                            &nbsp;
                            <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="खोज / Delete" OnClick="btn_delete_Click" />
                            &nbsp;
                               <asp:Button ID="btn_PostJobs" runat="server" CausesValidation="false" class="button-sub marTop0"
                                   Text="जॉब्स पोस्ट / Post Job" OnClick="btn_PostJobs_Click" />
                            &nbsp;
                            <asp:TextBox ID="txt_search" runat="server"></asp:TextBox>
                            &nbsp;
                            <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="खोज / Search" OnClick="btn_search_Click" />
                            <br />
                            <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_job_details_list_RowCommand"
                                OnRowDataBound="gd_job_details_list_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk" runat="server" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="क्र.सं. / Sr.No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="विज्ञापन संदर्भ संख्या / Advertisement Reference No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAdvertisement_no" runat="server" Text='<%#Eval("Advertisement_no") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    
                                    <asp:TemplateField HeaderText="जॉब टाइटल / Job Title" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Job_title" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="उपलब्ध पद / Post Available" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Total_post" runat="server" Text='<%#Eval("Total_post") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="जॉब पोस्टिंग तिथि / Job Posting Date" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Job_post_date" runat="server" Text='<%#Eval("Job_post_date") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="आवेदन करने की अंतिम तिथि / Last Date to Apply" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Last_date_apply" runat="server" Text='<%#Eval("Last_date_apply") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="स्थिति / Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Job_sts") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="एडिट / Edit" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Edit" runat="server" CommandArgument='<%# Eval("Id")%>'
                                                CommandName="Modify"> Edit</asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <AlternatingRowStyle CssClass="odd" />
                            </asp:GridView>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top" width="50%">
                                        <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_PostJobs1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="जॉब्स पोस्ट / Post Job" OnClick="btn_PostJobs_Click" />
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
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
