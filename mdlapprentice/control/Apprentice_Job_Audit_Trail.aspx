<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master" AutoEventWireup="true" CodeFile="Apprentice_Job_Audit_Trail.aspx.cs" Inherits="MDLApprentice_control_Apprentice_Job_Audit_Trail" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">जॉब ऑडिट ट्रेल / Job Audit Trail</div> 

            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>

            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">खोज / Search</h2>
                <div class="accordian-content" runat="server">
                    <table width="100%">
                        <tr>
                            <td valign="top">
                                <strong>द्वारा खोज / Search By:</strong>
                            </td>
                            <td valign="top"> 
                                <strong>जॉब शीर्षक से खोजें / Search By Job Title </strong>
                            </td>
                            <td valign="top"></td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <asp:DropDownList ID="ddlSearchBy" runat="server">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Add Job"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Preview Job"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Post Job"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Update Job"></asp:ListItem>
                                    <asp:ListItem Value="5" Text="Block Job"></asp:ListItem>
                                    <asp:ListItem Value="6" Text="Approve Job"></asp:ListItem>
                                    <asp:ListItem Value="7" Text="Delete Job"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txt_search" runat="server"></asp:TextBox>
                            </td>
                            <td valign="top">
                                <asp:Button ID="btn_search" runat="server" class="button" Text="खोज / Search" ValidationGroup="search" OnClick="btn_search_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="datetails" runat="server">
                    <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" PageSize="20" CssClass="table-list colored-table" BorderWidth="1px" AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_job_details_list_RowCommand" OnRowDataBound="gd_job_details_list_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderText="क्र.सं. / Sr.No" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="जॉब शीर्षक / Job Title" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Job_title" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="यूज़र आईडी / User ID" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_user_id" runat="server" Text='<%#Eval("user_id") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="कार्य / Action" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_action" runat="server" Text='<%#Eval("action") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="कार्रवाई की तिथि / Date of Action" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_doc" runat="server" Text='<%# string.Format("{0:dd/MM/yyyy} at {0:hh:mm tt}",Eval("doc")) %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top" width="30%">
                                <br />
                                <br />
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
