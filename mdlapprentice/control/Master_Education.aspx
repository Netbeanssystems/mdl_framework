<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Master_Education.aspx.cs" Inherits="MDLApprentice_control_Master_Education" %>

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
            <div class="title-grid">
                शिक्षा / Education
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <%--<h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>--%>
                <div class="accordian-content" style="display:none;">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5" style="display:none;">
                        <tr>
                            <td width="30%" valign="top">
                                <strong>समूह का नाम चुनें / Select Group Name</strong><span class="star">*</span><br />
                                <br />
                                <asp:DropDownList ID="ddl_GroupName" runat="server" Style="padding: 4px; height: auto; color: #000;" Width="97%"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Add" ErrorMessage="Please Select Group name" ControlToValidate="ddl_GroupName" InitialValue="0"></asp:RequiredFieldValidator>
                            </td>
                            <td width="50%">
                                <strong>शिक्षा एंटर करे / Enter Education</strong> <span class="star">*</span><br />
                                <br />
                                <asp:TextBox ID="txt_Education" runat="server" MaxLength="50" class="width200" Width="80%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Add"
                                    ControlToValidate="txt_Education" SetFocusOnError="true" ErrorMessage="Please enter Education name"></asp:RequiredFieldValidator>
                            </td>
                            <td width="20%">
                                <asp:Button ID="btn_submit" class="button" runat="server" Text="Add" ValidationGroup="Add"
                                    OnClick="btn_submit_Click" />
                                <asp:HiddenField ID="hf_Edu_id" runat="server" />
                            </td>
                        </tr>
                    </table>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="datetails" runat="server">
                    <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="अनुमोदन  / Approve" OnClick="btn_approve_Click"  Visible="false"/>
                    &nbsp;
                    <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Block / Block" OnClick="btn_block_Click"  Visible="false"/>
                    &nbsp;
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="मिटाना / Delete" OnClick="btn_delete_Click"  Visible="false"/>
                    <br />
                    <asp:GridView ID="gd_Education_list" runat="server" Width="100%" border="1" CellSpacing="0"
                        CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd"
                        AutoGenerateColumns="false" OnRowDataBound="gd_Education_list_RowDataBound" OnRowCommand="gd_Education_list_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" Visible="false">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="id" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblid" runat="server" Text='<%# Eval("Education_Id")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="क्र.सं. / Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="समूह का नाम / Group Name" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_GroupId" runat="server" Text='<%#Eval("Group_Id") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lbl_GroupName" runat="server" Text='<%#Eval("Group_Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="शिक्षा नाम / Education Name" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Education_name" runat="server" Text='<%#Eval("Education_name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्थिति / Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>' Style="cursor: none;"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="एडिट  करे / Edit" ItemStyle-HorizontalAlign="Center" Visible="false">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Education_Id")%>'
                                        CommandName="Modify"> Edit</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top">
                                <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                    Text="अनुमोदन / Approve" OnClick="btn_approve_Click"  Visible="false"/>
                                &nbsp;
                                <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                    Text="ब्लॉक / Block" OnClick="btn_block_Click"  Visible="false"/>
                                &nbsp;
                                <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                    Text="मिटाना / Delete" OnClick="btn_delete_Click"  Visible="false"/>
                            </td>
                            <td align="right" valign="middle">
                                <div class="table_pagination">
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
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

