<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Master_Trades.aspx.cs" Inherits="MDLApprentice_control_Master_Trades" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">विशिष्टता  / Trades</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">जोड़े / Add</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td width="30%" valign="top">
                                <strong>शिक्षा का चयन / Select Education</strong><span class="star">*</span><br />
                                <br />
                                <asp:DropDownList ID="ddl_Education" runat="server" Style="padding: 4px; height: auto; color: #000;" Width="97%"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="Add" ErrorMessage="Please Select Education" ControlToValidate="ddl_Education" InitialValue="0"></asp:RequiredFieldValidator>
                                <asp:HiddenField ID="hfEducationId" runat="server" />
                                <asp:HiddenField ID="hfTradeId" runat="server" />
                            </td>
                            <td width="30%" align="left" valign="top">
                                <strong>विशिष्टता एंटर करे / Enter Trade</strong><span class="star">*</span>
                                <br />
                                <br />
                                <asp:TextBox ID="txt_Trade" runat="server" MaxLength="200" class="width460" Width="97%"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="Add" ErrorMessage="Please enter Trade" ControlToValidate="txt_Trade"></asp:RequiredFieldValidator><br />
                            </td>
                            <td width="30%" align="left" valign="top">
                                <strong>विशिष्टता का अवधि / Trade Duration</strong><span class="star">*</span>
                                <br />
                                <br />
                                <asp:DropDownList ID="ddl_TradeDuration" runat="server" Style="padding: 4px; height: auto; color: #000;" Width="97%">
                                    <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="1 Year & 3 Months"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="3"></asp:ListItem>

                                </asp:DropDownList>
                            </td>
                            <td align="left" width="10%" valign="middle">
                                <asp:Button ID="btn_submit" class="button" runat="server" ValidationGroup="Add" Text="Add" OnClick="btn_submit_Click" />
                                <asp:Button ID="btn_update" class="button" runat="server" ValidationGroup="Add" Text="Update" OnClick="btn_update_Click" Visible="false" />
                            </td>
                        </tr>
                    </table>
                </div>

                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="details" runat="server">
                    <asp:Button ID="btn_approve" runat="server" class="button-sub marTop0" CausesValidation="false"
                        Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                    &nbsp;
                <asp:Button ID="btn_block" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                    &nbsp;
                <asp:Button ID="btn_delete" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                    <br />
                    <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1"
                        CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                        OnRowDataBound="gd_trade_list_RowDataBound" OnRowCommand="gd_trade_list_RowCommand">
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
                                    <asp:Label ID="lblid" runat="server" Text='<%# Eval("Trade_Id")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="क्र.सं. / Sr.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate><%# Container.DataItemIndex + 1 %> </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="शिक्षा का नाम / Trade Name" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblEduid" runat="server" Text='<%# Eval("Education_Id")%>' Visible="false"></asp:Label>
                                    <asp:Label ID="lbl_Education_name" runat="server" Text='<%#Eval("Education_name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="विशिष्टता का नाम / Trade Name" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Trade_name" runat="server" Text='<%#Eval("Trade_Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="विशिष्टता का अवधि / Trade Duration" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_TradeDuration" runat="server" Text='<%#Eval("Trade_Duration") %>'></asp:Label>
                                    <asp:Label ID="lbl_TradeDurationText" runat="server" Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्थिति / Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>' Style="cursor: none;"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Trade_Id") + ";" + Eval("Education_Id") %>'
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
                                                    OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton></td>
                                            <td>
                                                <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                    OnItemDataBound="dlPaging_ItemDataBound" Height="16px">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                            CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:DataList></td>
                                            <td>
                                                <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                    OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                    OnClick="lbtnLast_Click">Last</asp:LinkButton></td>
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

