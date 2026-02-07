<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    AutoEventWireup="true" CodeFile="Candidate_details.aspx.cs" Inherits="MDLJobPortal2016_control_Candidate_details" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
            Candidate Details
            </div>
            <br>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid;
                    padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            </div>
            <div>
                <div id="DivJob" runat="server">
                    <table width="50%">
                        <tr>
                            <td valign="top" align="left">
                                <strong>Job:</strong>
                            </td>
                            <td valign="top" align="left">
                                <strong>
                                    <asp:Label ID="lbl_title" runat="server"></asp:Label></strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>Current Status: </strong>
                            </td>
                            <td align="left">
                                <strong>
                                    <asp:Label ID="lblJobsts" runat="server"></asp:Label>
                                    <asp:Label ID="lbljoblastdate" runat="server" Visible="true"></asp:Label></strong>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div id="divGridview" runat="server">
                <div class="content-grid accordian-wrapper master-pages">
                    <asp:Panel ID="Panel1" runat="server">
                        <h2 data-id="basic-info" class="accordian-heading">
                            Candidate List</h2>
                        <div class="accordian-content" id="datetails" runat="server">
                            <asp:GridView ID="gd_job_response_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <%# Container.DataItemIndex + 1 %>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Candidate Full Name" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Job Registration Number" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Gender" HeaderStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Category" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left"
                                        SortExpression="Candidate_category">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                </Columns>
                                <AlternatingRowStyle CssClass="odd" />
                            </asp:GridView>
                            <div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
