<%@ Page Title="Life Certificate List | Online Portal for Retired Employees" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Life_Certificate.aspx.cs" Inherits="OnlinePortal_Life_Certificate" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Life Certificate List
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <h2 data-id="basic-info" class="accordian-heading">Life Certificate List</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div>
                    <asp:GridView ID="gv_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                        AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gv_list_RowDataBound">
                        <EmptyDataTemplate>
                            <div>No Records Found</div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="Sr.No">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Sr_No" Visible="true" runat="server" Text='<%#Eval("Sr_No")%>'></asp:Label>
                                    <asp:Label ID="lblLife_certificate_ID" runat="server" Text='<%#Eval("Life_certificate_ID")%>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="5%" />
                                <ItemStyle HorizontalAlign="Left" Width="5%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Year">
                                <ItemTemplate>
                                    <asp:Label ID="lblLife_Certificate_File_name" runat="server" Text='<%#Eval("Life_Certificate_File_name")%>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblLife_Certificate_upload_year" runat="server" Text='<%#Eval("Life_Certificate_upload_year")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Life Certificate File">
                                <ItemTemplate>
                                    <a runat="server" target="_blank" id="a_Life_Certificate_File_name">Click Here To View </a>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="20%" />
                                <ItemStyle HorizontalAlign="Left" Width="20%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Life Certificate Approval Status by HR Dept">
                                <ItemTemplate>
                                    <asp:Label ID="lblApproval_msg" runat="server"></asp:Label>
                                    <asp:Label ID="lblApproval_sts" runat="server" Text='<%#Eval("Approval_sts")%>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblRemark" runat="server" Text='<%#Eval("Remark")%>' Visible="false"></asp:Label>
                                    <asp:Label ID="lblAdmin_approval_rejection_date" runat="server" Text='<%#Eval("Admin_approval_rejection_date")%>' Visible="false"></asp:Label>

                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="65%" />
                                <ItemStyle HorizontalAlign="Left" Width="65%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>

    <style>
        span.spn-text {
            font-size: large;
        }
    </style>
</asp:Content>

