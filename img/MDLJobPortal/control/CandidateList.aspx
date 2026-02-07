<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CandidateList.aspx.cs" MasterPageFile="~/MDLJobPortal/control/Admin.master" Inherits="MDLJobPortal2016_control_CandidateList" %>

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
            <div class="title-grid">उम्मीदवार सूची / Candidate List</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="datetails" runat="server">
                    <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                        Text="अनुमोदन / Approve" OnClick="btn_approve_Click" />
                    &nbsp;
                            <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                                Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                    &nbsp;
                            <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                                Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                    &nbsp;
                                  <asp:DropDownList ID="ddlSearch" runat="server">
                                      <asp:ListItem Value="0">Select</asp:ListItem>
                                      <asp:ListItem Value="1">Candidate First Name</asp:ListItem>
                                      <asp:ListItem Value="2">Candidate Last Name</asp:ListItem>
                                      <asp:ListItem Value="3">Username</asp:ListItem>
                                      <asp:ListItem Value="4">Email Id</asp:ListItem>
                                      <asp:ListItem Value="5">Job Registration No</asp:ListItem>
                                  </asp:DropDownList>
                    &nbsp;
                            <asp:TextBox ID="txt_search" runat="server"></asp:TextBox>
                    &nbsp;
                            <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="खोज / Search" OnClick="btn_search_Click" />
                    <br />

                    <asp:GridView ID="gv_CandidateList" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                        AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gv_CandidateList_RowCommand"
                        OnRowDataBound="gv_CandidateList_RowDataBound">
                        <Columns>
                            <asp:TemplateField Visible="false">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate>
                                    <asp:Label ID="lblSr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                                      <asp:Label ID="lblid" runat="server" Text='<%# Eval("reg_id")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="3%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="यूजर नाम / पासवर्ड /Username /Password">
                                <ItemTemplate>
                                    <asp:Label ID="lblUnique_Reg_Id" Visible="true" runat="server" Text='<%#Eval("Unique_Reg_Id") %>'></asp:Label>
                                    <br />
                                    <asp:Label ID="lblpwd" Visible="true" runat="server" Text='<%#Eval("pwd") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="17%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="उम्मीदवार नाम / Candidate Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblCandidate_Name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>' Visible="true"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ईमेल आईडी / Email Id">
                                <ItemTemplate>
                                    <asp:Label ID="lblEmailId" Visible="true" runat="server" Text='<%#Eval("primary_email") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="20%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Applied Executive Job Count">
                                <ItemTemplate>
                                    <a id="hrefViewExeJob" runat="server" target="_blank">
                                        <asp:Label ID="lbl_ExeJobCount" runat="server" Text='<%#Eval("ExeJobCount") %>'></asp:Label></a>
                                    <asp:Label ID="lbl_Exemsg" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Applied Non Executive Job Count">
                                <ItemTemplate>
                                    <a id="hrefViewNEJob" runat="server" target="_blank">
                                        <asp:Label ID="lbl_NEJobCount" runat="server" Text='<%#Eval("NEJobCount") %>'></asp:Label></a>
                                      <asp:Label ID="lbl_NEmsg" runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="जन्म की तारीख / Date of Birth">
                                <ItemTemplate>
                                    <asp:Label ID="lblDate_of_birth" Visible="true" runat="server" Text='<%#Eval("date_of_birth") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="स्थिति / Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("status") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblpaging" runat="server">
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

