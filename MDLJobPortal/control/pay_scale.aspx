<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="pay_scale.aspx.cs" Inherits="control_pay_scale" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script type="text/javascript">
        $(document).ready(function (e) {
            $("#btn_submit").click(function (e) {
                var i = 0;
                $("#form1 input[type=text]").each(function () {
                    var p = $(this).val();
                    if (p.match(/([\<])([^\>]{1,})*([\>])/i) != null) {
                        i = i + 1;
                        $(this).val('');
                    }
                });
                if (i > 0) {
                    alert("Html Tags not Allowed");
                    e.preventDefault();
                }
            });
        });
    </script>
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
            <div class="title-grid">वेतन मान / Pay Scale</div>
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td width="45%" valign="top">
                                <strong>ग्रेड का चयन करे  / Select Grade</strong> <span class="star">*</span><br />
                                <br />
                                <asp:DropDownList ID="ddl_grade" runat="server" Style="height: auto; padding: 4px;" Width="100%"
                                    OnSelectedIndexChanged="ddl_grade_SelectedIndexChanged">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfv_ddl_degree" runat="server" ValidationGroup="a"
                                    ErrorMessage="Please Select Grade" ControlToValidate="ddl_grade" InitialValue="0">*</asp:RequiredFieldValidator>
                                <br />
                                <span class="star"></span>
                                <asp:HiddenField ID="hf_Spe_id" runat="server" />
                            </td>
                            <td width="45%" align="left" valign="top">
                                <strong>वेतन मान  एंटर करे / Enter Pay Scale</strong> <span class="star">*</span><br />
                                <br />
                                <asp:TextBox ID="txt_pay_scale"  runat="server" MaxLength="20" class="width460"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="a" runat="server"
                                    ControlToValidate="txt_pay_scale" ErrorMessage="Please enter pay scale">*</asp:RequiredFieldValidator>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterMode="ValidChars"
                                    FilterType="Custom" ValidChars="0,1,2,3,4,5,6,7,8,9,-,%" Enabled="true" TargetControlID="txt_pay_scale">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td width="10%" align="left" valign="middle">
                                <asp:Button ID="btn_submit" class="button" runat="server" ValidationGroup="a" Text="Add"
                                    OnClick="btn_submit_Click" />
                                <asp:HiddenField ID="hf_pay_id" runat="server" />
                            </td>
                        </tr>

                    </table>
                </div>

                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="details" runat="server">
                    <asp:Button ID="btn_approve" runat="server" class="button-sub marTop0" CausesValidation="false"
                        Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                    &nbsp;
                            <asp:Button ID="btn_block" runat="server" class="button-sub marTop0" CausesValidation="false"
                                Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                    &nbsp;
                            <asp:Button ID="btn_delete" runat="server" class="button-sub marTop0" CausesValidation="false"
                                Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                    <br />
                    <asp:GridView ID="gd_pay_scale_list" runat="server" Width="100%" border="1" CellSpacing="0"
                        CellPadding="0" class="table-list colored-table" AutoGenerateColumns="false" AlternatingRowStyle-CssClass="odd"
                        OnRowDataBound="gd_pay_scale_list_RowDataBound" OnRowCommand="gd_pay_scale_list_RowCommand">
                        <Columns>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="id" Visible="false" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblid" runat="server" Text='<%# Eval("Expr1")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="क्र.सं. / Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField> 

                            <asp:TemplateField HeaderText="वेतनमान / Pay Scale" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_pay_scale" runat="server" Text='<%#Eval("Pay_scale") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ग्रेड / Grade" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Grade" runat="server" Text='<%#Eval("Grade_name") %>'></asp:Label>
                                    <asp:Label ID="lblgradeid" runat="server" Text='<%#Eval("Grade_id") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्थिति / Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Pay_scale_sts") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%--  <a href="pay_scale.aspx?id=<%# Eval("Id")%>">Edit</a>--%>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Expr1")%>'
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
                <asp:ValidationSummary ID="ValidationSummary1" ValidationGroup="a" runat="server"
                    ShowMessageBox="True" ShowSummary="False" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

