<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NE-Job_post_list.aspx.cs" MasterPageFile="~/MDLJobPortal/control/Admin.master" Inherits="MDLJobPortal2016_control_NE_Job_post_list" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">जॉब्स सूची / Job List</div>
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
                            <asp:TextBox ID="txt_search" runat="server"></asp:TextBox>
                            &nbsp;
                            <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="खोज / Search" OnClick="btn_search_Click" />

                            <br />
                            <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table" PageSize="20"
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
                                    <asp:TemplateField HeaderText="भुगतान स्थिति / Payment Status" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <a id="hrefPayment" runat="server">View </a>
                                            <asp:Label ID="lblPayment" runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="प्रतिक्रिया / Response" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblResponse_Count" runat="server" Text='<%#Eval("Response_Count") %>' Visible="false"></asp:Label>
                                            <asp:LinkButton ID="lbtn_response" runat="server" Text='<%#Eval("Response_Count") %>' CommandArgument='<%#Eval("Id") %>'
                                                CommandName='<%#Eval("Job_title") %>' OnClick="lbtn_response_Click" Visible="true"></asp:LinkButton>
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
                                    <asp:TemplateField HeaderText="Call letter<br />(Written Test/ Personal Interview)" Visible="false" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Call_letter" runat="server" CommandArgument='<%# Eval("Id")%>'
                                                CommandName="Action">Upload Call letter</asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="पात्रता टिप्पणी / Eligibility Comments" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_EligibilityComments" runat="server" CommandArgument='<%# Eval("Id")%>'
                                                CommandName="EligibilityComments"> View</asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="आंतरिक दस्तावेज़ / Internal Documents" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Internal_Documents" runat="server" CommandArgument='<%# Eval("Id")%>'
                                                CommandName="InternalDocument"> View Document</asp:LinkButton>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="विज्ञापन / Advertisement" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <a id="hrefJobAdvertisement" runat="server" target="_blank">Job Advertisement</a>
                                            <asp:Label ID="lblUpload_file_name" runat="server" Text='<%#Eval("Upload_file_name") %>'
                                                Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Instructions for PI" Visible="true" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <a id="href_Instruction_File_name" runat="server" target="_blank" visible="false">View</a>
                                            <asp:Label ID="lbl_Instruction_File_name" runat="server" Text='<%#Eval("Instruction_File_name") %>'
                                                Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                                </Columns>
                                <AlternatingRowStyle CssClass="odd" />
                            </asp:GridView>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top" width="35%">
                                        <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                                        &nbsp;
                                        <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                            Text="मिटाना / Delete" OnClick="btn_delete_Click" />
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



