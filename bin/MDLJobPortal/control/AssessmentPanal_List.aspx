<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="AssessmentPanal_List.aspx.cs" Inherits="MDLJobPortal_control_AssessmentPanal_List" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">पैनल सूची (आकलन) / Panal List (Assessment)</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content">

                    <asp:TextBox ID="txt_search" runat="server"></asp:TextBox>
                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txt_search"
                        WatermarkText="Technical Panal Name">
                    </cc1:TextBoxWatermarkExtender>
                    &nbsp;
                            <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                Text="खोज / Search" OnClick="btn_search_Click" />
                    <br />
                    <asp:GridView ID="gv_Assign_Job_List" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                        AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gv_Assign_Job_List_RowCommand">
                        <EmptyDataTemplate>
                            <label>No Records Found</label>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="क्र.सं. / Sr.No">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="3%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="जॉब नाम / Job Title" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Job_title" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                                    <asp:Label ID="lblid" runat="server" Text='<%# Eval("Id")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" Width="27%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="तकनीकी पैनल नाम / Technical Panal Name" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Employee_name" runat="server" Text='<%#Eval("Panal_Employee_name") %>'></asp:Label>
                                </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" Width="60%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="एडिट करे / Edit" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CommandArgument='<%# Eval("Id")%>'
                                        CommandName="Modify"> Edit</asp:LinkButton>
                                </ItemTemplate>
                                 <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top" width="35%"></td>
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
