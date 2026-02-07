<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/User.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="BalanceConfirmation_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="container">
        <div align="center">
            <br />
            <h2>
                <label>BALANCE CONFIRMATION SYSTEM– VENDOR REPORT</label></h2>
        </div>
        <div>
            <table width="50%" border="0">
                <tr width="100%">
                    <td width="20%">
                        <label>Vendor Code </label>
                    </td>
                    <td width="90%">:<asp:Label ID="lbl_Vendor_Code" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        <label>Vendor Name </label>
                    </td>
                    <td>:<asp:Label ID="lbl_Vendor_Name" runat="server"></asp:Label></td>
                </tr>
                <tr runat="server" visible="false">
                    <td>
                        <label>PAN No </label>
                    </td>
                    <td>:<asp:Label ID="lbl_PAN_No" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td>
                        <strong>
                            <label>Vendor Email Id</label></strong>
                    </td>
                    <td>:<asp:Label ID="lbl_VendorEmailId" runat="server"></asp:Label></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                    </td>
                </tr>
            </table>
        </div>
        <div>
            <asp:GridView ID="gv_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                AutoGenerateColumns="False" PageSize="1000" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gv_list_RowDataBound">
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
                    <asp:TemplateField HeaderText="Sr.No.">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="3%" />
                        <ItemStyle HorizontalAlign="Center" Width="3%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Vendor Code">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Vendor_Code" runat="server" Text='<%# Eval("Vendor_Code")%>'></asp:Label>
                            <asp:Label ID="lbl_EnableDisableSts" runat="server" Text='<%#Eval("EnableDisableSts") %>' Visible="false"></asp:Label>
                            <asp:Label ID="lbl_Balance_Id" runat="server" Text='<%#Eval("Balance_Id") %>' Visible="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="As On Date <br/>(DD.MM.YYYY)">
                        <ItemTemplate>
                            <asp:Label ID="lbl_As_On_Date" runat="server" Text='<%# Eval("As_On_Date")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="10%" />
                        <ItemStyle HorizontalAlign="Left" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Balance Amount in Rs">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Balance_Amount" runat="server" Text='<%#Eval("Balance_Amount") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="14%" />
                        <ItemStyle HorizontalAlign="Left" Width="14%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Credit / Debit">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Credit_Debit" runat="server" Text='<%#Eval("Credit_Debit") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="13%" />
                        <ItemStyle HorizontalAlign="Left" Width="13%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Run Date <br/>(DD.MM.YYYY)">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Run_Date" runat="server" Text='<%#Eval("Run_Date") %>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="10%" />
                        <ItemStyle HorizontalAlign="Left" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Balance Confirmation Print </br>(In English)">
                        <ItemTemplate>
                            <a id="hrefViewE" runat="server" target="_blank">Click Here for PRINT</a>
                            <asp:Label ID="lbl_EnableDisable_E_sts" Text="NA" runat="server" Visible="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="19%" />
                        <ItemStyle HorizontalAlign="Center" Width="19%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Balance Confirmation Print </br>(In Hindi)">
                        <ItemTemplate>
                            <a id="hrefViewH" runat="server" target="_blank">Click Here for PRINT</a>
                            <asp:Label ID="lbl_EnableDisable_H_sts" Text="NA" runat="server" Visible="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="19%" />
                        <ItemStyle HorizontalAlign="Center" Width="19%" />
                    </asp:TemplateField>
                </Columns>
                <AlternatingRowStyle CssClass="odd" />
            </asp:GridView>
            <div id="div_Pagination" runat="server">
                <table role="presentation" width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top" width="35%"></td>
                        <td align="right" valign="middle">
                            <div class="table_pagination">
                                <table role="presentation" border="0" cellspacing="0" cellpadding="0">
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
    </div>
</asp:Content>

