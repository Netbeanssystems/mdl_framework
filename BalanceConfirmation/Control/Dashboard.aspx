<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="BalanceConfirmation_Control_Dashboard" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="content-grid accordian-wrapper master-pages">
                <label style="margin-top: 50px">Welcome Admin</label>
                <br />
                <br />
                <div>
                    <table>
                        <tr>
                            <td><a href="balance_confirmation_List.aspx"><strong>ALL VENDOR CONFIRMATION REPORT</strong></a></td>
                        </tr>
                        <tr>
                            <td><a href="Vendor_List.aspx"><strong>ALL VENDOR LIST</strong></a></td>
                        </tr>
                        <tr>
                            <td><a href="balance_confirmation_List.aspx"><strong>UPLOAD VENDOR BALANCE CONFIRMATION </strong></a></td>
                        </tr>
                    </table>
                </div>
                <div>
                    <br />
                    <div>
                        <div style="margin: 10px 0px 10px 0px">
                            <strong>Search Vendor Confirmation by Vendor Code</strong>
                        </div>
                        <table width="100%">
                            <tr width="100%" style="margin-bottom: 10px">
                                <td width="20%"><strong>Vendor Code </strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txt_Vendor_Code" MaxLength="12" onkeypress="validateKeypressAllNumber();" placeholder="Vendor Code" runat="server" Width="200px" autocomplete="off"></asp:TextBox></td>
                                <td width="20%">
                                    <asp:Button ID="btnSearch" runat="server" Text="Go  " CssClass="button" OnClick="btnSearch_Click" /></td>
                                <td width="30%"></td>
                            </tr>
                        </table>
                    </div>

                    <div id="div_grid" runat="server">
                        <br />
                        <table border="0" width="100%">
                            <tr width="100%">
                                <td width="20%">
                                    <label>Vendor Code </label>
                                </td>
                                <td width="80%">:<asp:Label ID="lbl_Vendor_Code" runat="server"></asp:Label></td>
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
                                        <label>MDL Vendor Email ID</label></strong>
                                </td>
                                <td>:<asp:Label ID="lbl_Mdl_VendorEmailID" runat="server"></asp:Label></td>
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
                            <tr>
                                <td>
                                    <label>Total No. of Balance Confirmation </label>
                                </td>
                                <td>:<asp:Label ID="lbl_count" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                        <br />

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
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" Width="14%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10%" />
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
                                    <HeaderStyle HorizontalAlign="Left" Width="13%" />
                                    <ItemStyle HorizontalAlign="Left" Width="13%" />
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
                                <asp:TemplateField HeaderText="Balance Confirmation Print ( In English )">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Balance_Id" runat="server" Text='<%#Eval("Balance_Id") %>' Visible="false"></asp:Label>
                                        <a id="hrefViewE" runat="server" target="_blank">Click Here for PRINT</a>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="13%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Balance Confirmation Print ( In Hindi )">
                                    <ItemTemplate>
                                        <a id="hrefViewH" runat="server" target="_blank">Click Here for PRINT</a>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="13%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="5%" />
                                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Off/On " ItemStyle-HorizontalAlign="Left">
                                    <ItemTemplate>
                                        <label class="switch">
                                            <asp:CheckBox ID="chk_on_off" runat="server" AutoPostBack="true" OnCheckedChanged="chk_on_off_CheckedChanged" />
                                            <span class="slider round"></span>
                                        </label>
                                        <asp:Label ID="lbl_EnableDisableSts" runat="server" Text='<%#Eval("EnableDisableSts") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="6%" />
                                    <ItemStyle HorizontalAlign="Left" Width="6%" />
                                </asp:TemplateField>

                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top"></td>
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
                    <div id="div_empty" runat="server" visible="false">
                        <asp:Label ID="Label1" runat="server" Style="color: red; font: bold 15px verdana;">No Record Found</asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <%-- <Triggers>
            <asp:PostBackTrigger ControlID="btn_Submit" />
        </Triggers>--%>
    </asp:UpdatePanel>

    <style>
        .switch {
            position: relative;
            display: inline-block;
            width: 60px;
            height: 34px;
        }

            .switch input {
                opacity: 0;
                width: 0;
                height: 0;
            }

        .slider {
            position: absolute;
            cursor: pointer;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            background-color: #ccc;
            -webkit-transition: .4s;
            transition: .4s;
        }

            .slider:before {
                position: absolute;
                content: "";
                height: 26px;
                width: 26px;
                left: 4px;
                bottom: 4px;
                background-color: white;
                -webkit-transition: .4s;
                transition: .4s;
            }

        input:checked + .slider {
            background-color: #2196F3;
        }

        input:focus + .slider {
            box-shadow: 0 0 1px #2196F3;
        }

        input:checked + .slider:before {
            -webkit-transform: translateX(26px);
            -ms-transform: translateX(26px);
            transform: translateX(26px);
        }

        /* Rounded sliders */
        .slider.round {
            border-radius: 34px;
        }

            .slider.round:before {
                border-radius: 50%;
            }
    </style>
</asp:Content>
