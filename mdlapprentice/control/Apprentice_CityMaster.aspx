<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Apprentice_CityMaster.aspx.cs" Inherits="MDLApprentice_control_Apprentice_CityMaster" %>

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
    <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">City Master</div>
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
                                    <td width="12%" align="right" valign="middle">
                                        <strong>State</strong> <span class="star">*</span>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlStateMaster" runat="server">
                                        </asp:DropDownList>
                                       <asp:RequiredFieldValidator ID="rfv_ddlStateMaster" runat="server" ControlToValidate="ddlStateMaster" ValidationGroup="a"
                                                        Display="Dynamic" InitialValue="0" ErrorMessage="Select State">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        <strong>Enter City</strong> <span class="star">*</span>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txt_city" runat="server" MaxLength="50" class="width460" Width="97%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfv_txt_city" runat="server" ValidationGroup="a"
                                            ControlToValidate="txt_city" ErrorMessage="Please enter City name">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td>
                                        <asp:Button ID="btn_submit" class="button" runat="server" Text="Add" ValidationGroup="a"
                                            OnClick="btn_submit_Click" />
                                        <asp:HiddenField ID="hf_id" runat="server" />
                                    </td>
                                 </tr>
                            </table>
                        </div>

                            <h2 data-id="basic-info" class="accordian-heading">Search</h2>
                        <div  class="accordian-content">
                               <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr>
                                    <td>
                                         <asp:TextBox ID="txt_Search_City" runat="server" placeholder="Search City" MaxLength="50" class="width460" Width="97%"></asp:TextBox>
                                    </td>
                                    <td>
                                         <asp:TextBox ID="txt_Search_State" runat="server" placeholder="Search State" MaxLength="50" class="width460" Width="97%"></asp:TextBox>
                                    </td>
                                    <td>
                                         <asp:Button ID="btn_Search" class="button" runat="server" Text="Search"
                                            OnClick="btn_Search_Click" />
                                    </td>
                                </tr>

                               </table>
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
                                Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                            <br />
                           <asp:Label ID="lblRowCount" runat="server" Visible="false"></asp:Label>
                            <br />
                              <br />

                            <asp:GridView ID="gd_degree_list" runat="server" Width="100%" border="1" CellSpacing="0"
                                CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                                OnRowDataBound="gd_degree_list_RowDataBound" OnRowCommand="gd_degree_list_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                               <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="City Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_City_Name" runat="server" Text='<%#Eval("City_Name") %>'></asp:Label>
                                            <asp:Label ID="lblid" runat="server" Text='<%# Eval("City_id")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblState_id" runat="server" Text='<%# Eval("State_id")%>' Visible="false"></asp:Label>

                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="राज्य नाम / State Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_state_name" runat="server" Text='<%#Eval("state_name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="स्थिति / Status" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("City_status") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("City_id")%>'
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
                </div>
            </div>
</asp:Content>

