<%@ Page Title="Specialized Trade Master:Job Portal :: Mazagon Dock Limited" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="Specialized_Trade_Master.aspx.cs" Inherits="MDLJobPortal_control_Specialized_Trade_Master" %>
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
            <br />
                    <div class="title-grid">Specialized Trade</div>
                    <div align="center">
                        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                        <br />
                        <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                    </div>
                    <div class="content-grid accordian-wrapper master-pages">
                        <h2 data-id="basic-info" class="accordian-heading">Add</h2>
                        <div class="accordian-content">
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td width="40%" align="right" valign="middle">
                                        <strong>Enter Specialized Trade</strong> <span class="star">*</span>
                                    </td>
                                    <td width="50%" align="left" valign="top">
                                        <asp:TextBox ID="txt_Specialized_Trade" runat="server" MaxLength="50" class="width460" Width="97%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_txt_Specialized_Trade" runat="server" ValidationGroup="a"
                                            ControlToValidate="txt_Specialized_Trade" ErrorMessage="Please enter Specialized Trade">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td align="left" valign="top" width="10%">
                                        <asp:Button ID="btn_submit" class="button" runat="server" Text="Add" ValidationGroup="a"
                                            OnClick="btn_submit_Click" />
                                        <asp:HiddenField ID="hf_deg_id" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <h2 data-id="basic-info" class="accordian-heading">List</h2>
                        <div class="accordian-content" id="datetails" runat="server">
                            <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                            &nbsp;
                            <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                            &nbsp;
                            <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                            <br />
                            <asp:GridView ID="gv_list_list" runat="server" Width="100%" border="1" CellSpacing="0"
                                CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                                OnRowDataBound="gv_list_list_RowDataBound" OnRowCommand="gv_list_list_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Std Comment Id" Visible="false">
                                        <ItemTemplate>
                                            <asp:Label ID="lblid" runat="server" Text='<%# Eval("Trade_Id")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Specialized Trade" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lblApprentice_TradeName" runat="server" Text='<%#Eval("Apprentice_TradeName") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Trade_Id")%>'
                                                CommandName="Modify"> Edit</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top">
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
                                        <div class="table_pagination" style="margin-top: 10px;">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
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
                        <asp:ValidationSummary ID="ValidationSummary1" ValidationGroup="a" runat="server"
                            ShowMessageBox="True" ShowSummary="False" />
                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


