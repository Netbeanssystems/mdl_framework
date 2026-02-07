<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" CodeFile="technical_panal_List.aspx.cs" Inherits="MDLJobPortal2016_control_technical_panal_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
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
                        <div class="title-grid">तकनीकी पैनल सूची / Technical Panal List</div>
                        <div class="content-grid accordian-wrapper master-pages">
                            <div align="center">
                                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                                <br />
                                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                            </div>
                            <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                            <div class="accordian-content" id="datetails" runat="server">
                                <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0"
                                    Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                                &nbsp;
                            <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                                &nbsp;
                            <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                                &nbsp;
                            <asp:DropDownList ID="ddlSearch" runat="server">
                                <asp:ListItem Value="0">Select</asp:ListItem>
                                <asp:ListItem Value="1">Name</asp:ListItem>
                                <asp:ListItem Value="2">Login Categary.</asp:ListItem>
                            </asp:DropDownList>
                                &nbsp;
                            <asp:TextBox ID="txt_search" runat="server"></asp:TextBox>
                                &nbsp;
                            <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="खोज / Search" OnClick="btn_search_Click" />
                                <br />
                                <asp:GridView ID="gv_Technical_panal_List" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gv_Technical_panal_List_RowCommand"
                                    OnRowDataBound="gv_Technical_panal_List_RowDataBound">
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
                                        <asp:TemplateField HeaderText="नाम / Name" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Employee_name" runat="server" Text='<%#Eval("Employee_name") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="लॉगिन कटेगरी / Login Categary" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Categary_name" runat="server" Text='<%#Eval("Login_cat") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="कर्मचारी आयडी / Employee Id " HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Employee_Id" runat="server" Text='<%#Eval("Employee_Id") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="ईमेल आईडी / Email Id" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Email_Id" runat="server" Text='<%#Eval("Email_Id") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="यूजर का नाम / User Name" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_User_name" runat="server" Text='<%#Eval("Username") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>

<%--                                        <asp:TemplateField HeaderText="पासवर्ड / Password" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_password" runat="server" Text='<%#Eval("Password_login") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="स्थिति  / Status" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Login_sts") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>


                                        <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Center">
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
            </ContentTemplate>
        </asp:UpdatePanel>
</asp:Content>
