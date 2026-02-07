<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    CodeFile="Registrations.aspx.cs" Inherits="MDLJobPortal2016_control_Registrations" %>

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
               पंजीकरण सूची / Registration List</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid;
                        padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">
                    सूची / List</h2>
                <div class="accordian-content">
                    <div>
                        <strong>के साथ खोजें / Search with : </strong>
                        <asp:DropDownList ID="ddlSearchWith" runat="server">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="1" Text="Unique Registration No"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Candidate Name"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Email ID"></asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtSearch" runat="server" Width="400px"></asp:TextBox>&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSearch" runat="server" Text="खोज / Search" CssClass="button" OnClick="btnSearch_Click" />
                    </div>
                    <br />
                    <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                        Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                    &nbsp;
                    <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                        Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                    &nbsp;
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                        Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                    <br />
                    <asp:GridView ID="gd_user_details_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                        AutoGenerateColumns="False" PageSize="20" AlternatingRowStyle-CssClass="odd"
                        OnRowCommand="gd_job_details_list_RowCommand" OnRowDataBound="gd_job_details_list_RowDataBound">
                        <EmptyDataRowStyle Font-Bold="true" ForeColor="Red" />
                        <EmptyDataTemplate>
                            <div id="divgridError" runat="server" visible="true">
                                <p id="error">
                                    <span>
                                        <asp:Label ID="lbl_divError" runat="server" Text="No Record Found....."></asp:Label>
                                    </span>
                                </p>
                            </div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="selectchk" runat="server" Visible="false" />
                                    <asp:Label ID="lblSrNo" runat="server" Text='<%# Eval("RowNumber")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="3%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="यूनीक् पंजीकरण सूची / Unique Registration Id">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_reg_Id" runat="server" Text='<%# Eval("reg_Id")%>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblUniqueRegId" runat="server" Text='<%# Eval("Unique_Reg_Id")%>'></asp:Label>
                                </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="उम्मेदवार का नाम / Candidate Name">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Candidate_Name" runat="server" Text='<%#Eval("salutation") + " " + Eval("first_name") + " " + Eval("middle_name") + " " + Eval("last_name")  %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="21%" />
                            </asp:TemplateField> 
                            <asp:TemplateField HeaderText="जन्म की तारीख / Date of Birth">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_date_of_birth" runat="server" Text='<%#Eval("date_of_birth") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="लिंग / Gender">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="प्राथमिक ईमेल / Primary Email">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_primary_email" runat="server" Text='<%#Eval("primary_email") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="वैकल्पिक ईमेल / Alternate Email">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_alternate_email" runat="server" Text='<%#Eval("alternate_email") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="मोबाइल नंबर / Mobile No">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_mobile_no" runat="server" Text='<%#Eval("mobile_no") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="वैकल्पिक मोबाइल नंबर / Alternate Mobile No">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_alternate_mobile_no" runat="server" Text='<%#Eval("alternate_mobile_no") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                 
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्थिति / Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                               
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="एडिट करे / Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CommandArgument='<%# Eval("reg_Id")%>'
                                        CommandName="Modify"> Edit</asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="8%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top" width="35%">
                                <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub marBot0" Visible="false"
                                    Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                                &nbsp;
                                <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub marBot0" Visible="false"
                                    Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                                &nbsp;
                                <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0" Visible="false"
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
